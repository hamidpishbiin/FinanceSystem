---
name: handoff
description: Write a session handoff to .claude/handoff.md — six one-liners (goal, current state, active files, changes made, what failed, next step) that the next session reads at startup. Use when Hamid says "handoff", "write a handoff", "save session state", or types "/handoff".
---

# Handoff

Write `.claude/handoff.md` so the next session can pick up where this one stopped. A `SessionStart` hook in `.claude/settings.local.json` prints the file into context at the start of every session.

## Steps

1. Review this session: what Hamid asked for, what was done, what broke, what is left. Check `git status` / `git diff --stat` for the files actually touched.
2. Overwrite `.claude/handoff.md` (do not append — it holds the latest session only) using the template below.
3. Show Hamid the six lines in chat.

## Template

```markdown
# Handoff — <YYYY-MM-DD>

1. **Goal:** <one line>
2. **Current state:** <one line>
3. **Active files:** <comma-separated repo-relative paths>
4. **Changes made:** <one line>
5. **What failed:** <one line, or "Nothing">
6. **Next step:** <one line, or leave empty>

---

## Notes for Claude

<optional>
```

## Rules

- Each of the six points is **one line**. No sub-bullets, no paragraphs.
- **Next step** stays empty unless Hamid gave one or it was explicitly agreed in the session. Do not invent one.
- **What failed** covers failed builds/tests, rejected approaches, and dead ends — say why in a few words.
- **Notes for Claude** is optional and for Claude only: longer context worth keeping (decisions and their reasons, error messages, commands that worked). Omit the section entirely if the one-liners are enough. Don't repeat the one-liners in it.

## At session start

When the handoff appears in context at startup, treat it as background: mention the goal and next step in one line only if Hamid's first message relates to it. It is a snapshot — verify any file or state it names before relying on it.
