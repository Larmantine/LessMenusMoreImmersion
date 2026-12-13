# Retrospective: S1 brawl rules and companion stance

## Task
First slice of 1.8 "Faces": fists, clubs or steel for street brawls, and whether companions join.

## Skills
- grill-me: helped. HARNESS NO, GRILL-ME YES. Its conversation-callback question shaped the design: benching runs from the mission tick only.
- joker (in the review brief): helped. Found duplicated bookkeeping and a swallowed exception.
- catwoman: helped. Five findings settled in the plan (S4 to S8); one stays open for the in-game check.
- batman: in the review brief; found nothing beyond joker.
- robin, alfred: not triggered.

## What went wrong
- The Codex review did not run. `scripts/run_agent.py` exited 0 and printed "tokens: unknown" while the run had failed with "model not supported". Evidence: `artifacts/agent-runs/20261208T181833Z-63136-S1-brawl-01-codex.out`. The failure was only visible in the raw file.
- The coder widened one rule: under steel it armed every unarmed fighter, the player included. It reported the choice honestly. The review caught it. Evidence: plan S4.
- The coder's tests followed the step 7 list and missed four stated behaviours. Evidence: plan S8.
- The plan gave `comeBack` a per-agent signature while `FightBench.ComeBack` restores everyone. The coder had to bridge it. Evidence: plan S5. The planner's spec was wrong, not the coder.

## Process check
- Work, reading or an investigation that was not needed or was repeated: no.
- An instruction that caused wrong or unexpected behavior: yes. The plan's `comeBack` signature (above).
- A missing instruction or project fact that caused trouble: yes. No working Codex model name is recorded anywhere.
- A repeated review or handoff that added no value: no.
- Omitted with judgment: the post-step gatekeeper. Reason: an independent review had just compared the whole diff with the spec; a second fresh agent would only restate the mode. Planner's own verdict: MATCHED. The medium finding was fixed without a second full review because the fix is 12 lines with three new checks.

## Where the fix belongs
- script `scripts/run_agent.py`: exit non-zero and print the error when the worker reports `turn.failed` or returns no message. Owner to approve (kit script).
- docs `docs/RULES.md` roles: name the Codex model the account accepts, or name the fallback reviewer. Owner to decide.
- brief practice: a coder brief ends with "list every place you went beyond the plan". It worked here; keep it.
- spec practice: when a plan names a delegate, give its exact signature and say whether it acts on one agent or all.

## Stats
Planner Fable (tokens unknown). Gatekeeper Haiku 54k. Coder Sonnet 105k, 25 tool calls, 4 minutes. Reviewer Opus 85k. Codex: failed, 0 useful tokens. Iterations: 2 (one review round). Final R1: 0 errors, 32 warnings, 54 checks.

## Developer notes
