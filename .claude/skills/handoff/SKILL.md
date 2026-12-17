---
name: handoff
description: Write a session handoff to .claude/handoff.md — six one-liners (goal, current state, active files, changes made, what failed, next step) that the next session reads at startup. Use when Hamid says "handoff", "write a handoff", "save session state", or types "/handoff".
---

# Handoff

Write `.claude/handoff.md` so the next session can pick up where this one stopped. A `SessionStart` hook in `.claude/settings.local.json` prints the file into context at the start of every session.

## Commands

- `/handoff goal <text>` — set this session's goal (usually at the start).
- `/handoff` — write the end-of-session handoff.

## `/handoff goal <text>`

1. In `.claude/handoff.md`, replace only line 1 with `1. **Goal:** <text>`. Leave every other line as it is. If the file does not exist, create it from the template with lines 2–6 empty.
2. Confirm the new goal to Hamid in one line.

## `/handoff`

1. Review this session: what Hamid asked for, what was done, what broke, what is left. Check `git status` / `git diff --stat` for the files actually touched.
2. Decide whether the goal was met. The goal is the one set with `/handoff goal` this session; if none was set, the goal carried over from the previous handoff; if neither exists, the goal is what Hamid asked for this session.
   - If it is clearly met or clearly not met, go on.
   - If you are not sure, ask Hamid whether it was met before writing anything.
3. Write the Goal line:
   - Met: `1. **Goal:** <text> — met`
   - Not met: `1. **Goal:** <text> — not met, carried over` so the next session inherits it.
4. Overwrite `.claude/handoff.md` (do not append — it holds the latest session only) using the template below.
5. Show Hamid the six lines in chat.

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

When the handoff appears in context at startup, treat it as background: mention the goal and next step in one line only if Hamid's first message relates to it. A goal marked `not met, carried over` is this session's goal until Hamid sets a new one with `/handoff goal`. It is a snapshot — verify any file or state it names before relying on it.
