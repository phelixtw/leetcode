---
name: sync-leetcode
description: Pull accepted LeetCode C# solutions into this repo, commit each one, update the README table, and push. Use when the user says 「同步 LeetCode」, 「sync leetcode」, or 「我又寫完一題」.
---

# Sync LeetCode

1. Check that the cookie is present without reading it: `grep -q '^LEETCODE_SESSION=' .env`. Never print, cat, or repeat the value. If the check fails, ask the user to add `LEETCODE_SESSION=<cookie>` to `.env` themselves, and stop.
2. Run `python3 scripts/sync.py --push` from the repo root.
3. Report in 繁體中文, from the script's summary:
   - the problems added (one commit each), and whether the push happened;
   - the problems under "Newer on LeetCode" (a newer accepted C# submission exists; the local file was left alone);
   - the skipped problems and why.
4. If the script says it is not signed in, the csrftoken is missing, or a request got HTTP 401/403, tell the user the cookie has likely expired and that they need to copy a fresh `LEETCODE_SESSION` from the browser into `.env` themselves. Do not try to fetch or edit the cookie.
5. If the script refuses because of uncommitted changes, show `git status --short` and ask the user how to handle them.
