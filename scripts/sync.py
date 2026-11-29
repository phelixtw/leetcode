#!/usr/bin/env python3
"""Sync accepted LeetCode C# solutions into this repo, one commit per problem."""
from __future__ import annotations

import argparse
import json
import os
import re
import subprocess
import sys
import time
import urllib.error
import urllib.request
from dataclasses import dataclass
import secrets
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
BASE = "https://leetcode.com"
USER_AGENT = "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36"
FILE_RE = re.compile(r"^(\d+)\.([a-z0-9-]+)\.cs$")


@dataclass(frozen=True)
class Problem:
    id: int
    slug: str
    title: str

    @property
    def filename(self) -> str:
        return f"{self.id}.{self.slug}.cs"


@dataclass(frozen=True)
class Submission:
    id: int
    timestamp: int
    code: str


def render_file(p: Problem, code: str) -> str:
    body = code.replace("\r\n", "\n").rstrip()
    return (f"/*\n * @lc app=leetcode id={p.id} lang=csharp\n *\n * [{p.id}] {p.title}\n */\n\n"
            f"// @lc code=start\n{body}\n// @lc code=end\n\n")


def load_session() -> str:
    if os.environ.get("LEETCODE_SESSION"):
        return os.environ["LEETCODE_SESSION"]
    env = ROOT / ".env"
    if env.exists():
        for line in env.read_text().splitlines():
            key, sep, value = line.strip().partition("=")
            if sep and key.strip() == "LEETCODE_SESSION":
                return value.strip().strip("'\"")
    sys.exit("LEETCODE_SESSION not found in the environment or .env")


class LeetCode:
    def __init__(self, session: str):
        self.session = session
        # The homepage answers scripted clients with 403; Django's CSRF check only
        # needs the cookie and header tokens to match, so mint our own.
        self.csrf = secrets.token_hex(16)

    @staticmethod
    def _open(req):
        try:
            return urllib.request.urlopen(req, timeout=30)
        except urllib.error.HTTPError as e:
            sys.exit(f"LeetCode request failed: HTTP {e.code} {req.full_url}")

    def query(self, query: str, variables: dict | None = None) -> dict:
        time.sleep(0.3)
        req = urllib.request.Request(BASE + "/graphql/", method="POST",
                                     data=json.dumps({"query": query, "variables": variables or {}}).encode(),
                                     headers={"Content-Type": "application/json", "User-Agent": USER_AGENT,
                                              "Referer": BASE, "x-csrftoken": self.csrf,
                                              "Cookie": f"LEETCODE_SESSION={self.session}; csrftoken={self.csrf}"})
        with self._open(req) as resp:
            payload = json.load(resp)
        if payload.get("errors"):
            raise RuntimeError(payload["errors"][0].get("message", "GraphQL error"))
        return payload["data"]


def check_signed_in(lc: LeetCode) -> str:
    status = lc.query("query{userStatus{isSignedIn username}}")["userStatus"]
    if not status["isSignedIn"]:
        sys.exit("Not signed in to LeetCode; refresh LEETCODE_SESSION in .env")
    return status["username"]


def fetch_solved(lc: LeetCode) -> list[Problem]:
    q = ("query($f:QuestionListFilterInput,$skip:Int){questionList(categorySlug:\"\",limit:100,skip:$skip,filters:$f)"
         "{totalNum data{questionFrontendId title titleSlug}}}")
    problems, skip = [], 0
    while True:
        page = lc.query(q, {"f": {"status": "AC"}, "skip": skip})["questionList"]
        problems += [Problem(int(d["questionFrontendId"]), d["titleSlug"], d["title"]) for d in page["data"]]
        skip += 100
        if skip >= page["totalNum"]:
            return problems


def latest_csharp_ac(lc: LeetCode, slug: str) -> tuple[int, int] | None:
    q = "query($s:String!){questionSubmissionList(offset:0,limit:20,questionSlug:$s,status:10){submissions{id lang timestamp}}}"
    subs = lc.query(q, {"s": slug})["questionSubmissionList"]["submissions"]
    cs = sorted((int(s["timestamp"]), int(s["id"])) for s in subs if s["lang"] == "csharp")
    return (cs[-1][1], cs[-1][0]) if cs else None


def fetch_submission(lc: LeetCode, sub_id: int, timestamp: int) -> Submission:
    q = "query($id:Int!){submissionDetails(submissionId:$id){code lang{name} timestamp}}"
    return Submission(sub_id, timestamp, lc.query(q, {"id": sub_id})["submissionDetails"]["code"])


def git(*args: str, env: dict | None = None) -> str:
    return subprocess.run(["git", *args], cwd=ROOT, check=True, capture_output=True, text=True,
                          env={**os.environ, **(env or {})}).stdout.strip()


def tracked_problems() -> dict[int, str]:
    return {int(m[1]): name for name in git("ls-files", "*.cs").splitlines() if (m := FILE_RE.match(name))}


def main() -> None:
    try:
        run()
    except RuntimeError as e:
        sys.exit(f"LeetCode GraphQL error: {e}")


def run() -> None:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--dry-run", action="store_true", help="fetch and print what would happen, write nothing")
    ap.add_argument("--push", action="store_true", help="git push origin main if commits were made")
    args = ap.parse_args()

    if not args.dry_run and git("status", "--porcelain", "--untracked-files=no"):
        sys.exit("Working tree has uncommitted changes to tracked files; commit or stash them first")

    lc = LeetCode(load_session())
    print(f"Signed in as {check_signed_in(lc)}")
    solved = {p.id: p for p in fetch_solved(lc)}
    local = tracked_problems()

    new, newer, skipped = [], [], []
    for p in solved.values():
        latest = latest_csharp_ac(lc, p.slug)
        if latest is None:
            skipped.append(f"{p.id}. {p.title} (no C# submission)")
        elif p.id in local:
            if latest[1] > int(git("log", "-1", "--format=%ct", "--", local[p.id]) or 0):
                newer.append(f"{p.id}. {p.title}")
        elif (ROOT / p.filename).exists():
            skipped.append(f"{p.id}. {p.title} (untracked {p.filename}; commit or delete it)")
        else:
            new.append((p, latest))

    commits = 0
    for p, (sub_id, ts) in sorted(new, key=lambda item: item[1][1]):
        if args.dry_run:
            print(f"would add {p.filename}")
            continue
        sub = fetch_submission(lc, sub_id, ts)
        (ROOT / p.filename).write_text(render_file(p, sub.code))
        git("add", p.filename)
        date = f"{sub.timestamp} {time.strftime('%z', time.localtime(sub.timestamp))}"
        git("commit", "-q", "-m", f"Solve {p.id}. {p.title}", env={"GIT_AUTHOR_DATE": date})
        commits += 1
        print(f"added {p.filename}")

    print(f"\nAdded: {len(new)}")
    print(f"Newer on LeetCode ({len(newer)}):", *[f"  {s}" for s in newer], sep="\n")
    print(f"Skipped ({len(skipped)}):", *[f"  {s}" for s in skipped], sep="\n")
    if args.push and commits and not args.dry_run:
        git("push", "-q", "origin", "main")
        print(f"Pushed {commits} commit(s)")


if __name__ == "__main__":
    main()
