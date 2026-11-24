# Open Elysium compatibility: Crowbar entry point

## Stage 03: melee metadata

Implemented with scoped user acceptance (2026-11-24). The user reports that
the result looks good and authorized committing the changes. Exact tested
weapon/model hashes and a per-action checklist were not supplied; broader
melee acceptance and the known knife limitation remain separate. Bounded melee
readers and explicit `vtmbmelee 1` export now retain contact geometry, ordered
reaction names, range/buttons, combo fields and raw authored markers. See
[MELEE_METADATA.md](MELEE_METADATA.md) and the compiler repository's canonical
`docs/open-elysium/handoffs/03.md`. Both product builds pass; targeted metadata
round trips pass on male fists, knife, sledgehammer and move_and_ranged plus
two authored rigs. The prior behavior-flag contract still drops selection bit
0x200 from four knife sequences; that whole-bank check correctly fails and is
recorded separately. The agent did not run the game or deploy files. Local
commits are authorized; no push or publication is authorized.

## Male/Glock runtime follow-up

Acceptance update, 2026-11-23: the user confirms that the corrected male/Glock
result now looks good in game. The reported visual regression is closed within
that retest's scope; broader weapon/female/include acceptance is not implied.
Compiler acceptance record: `74b1af5`. Earlier failed/pending text below records
the diagnostic state before this confirmation. Crowbar remains audit-no-change.

The user reported failed running/weapon poses after stage 02. The confirmed
game-test command used the installed SDK 3.00 **stage 01B** compiler, SHA-256
`3908f077a86af9f05b3e226795374d6650adeef42d1f699db132d3540bf3bf38`.
The exact exported QC already contains all ordered local autolayers; its
relevant SMD rotations independently match the original bank. Compiling the
same unchanged input in isolation with that old executable succeeds but drops
all 345 layers. The current stage 02 XP compiler preserves every layer and
passes the targeted pose/flags/events/weights/clip-identity regression checks.

Crowbar status for this regression: **audit-no-change**. No new export fix or
build is required. The existing exporter must be paired with the current
compiler; successful model compilation alone does not prove layer preservation.
The corrected model was produced only in the workspace test directory. No
installed SDK/game file was replaced and runtime acceptance remains failed /
awaiting corrected-output retest.

Canonical trace, evidence and handoff:
`Unofical-SDK-source-fork/docs/open-elysium/handoffs/02-runtime-regression.md`.
Compiler documentation commit: `3c24ea4`. Workspace reports and reproducible
checks: `tools/open_elysium/02-autolayers/runtime-regression/RESULTS.json`.
Source evidence is attributed to reconstructed OE source/recorded verdicts,
separately from bounded MDL/VPK/QC/SMD reads and Python-double pose checks.
No executable analysis or stage 03/05 implementation was performed.

## Original planning entry

Prepared: 2026-11-23. This branch is `fix/open-elysium-compatibility`, created from Crowbar `master` at `ba9177f9303ee752f4f0af5b41ad86f0211f3b2d` (v0.74-vtmb.5). The paired SDK branch has the same name and starts at `6cab4d12fe778fd6400f36888508aa55f4cab4c3` (0.2.4).

The canonical plan and complete agent context are in the sibling compiler checkout:

`F:\GAME DEV\VTMB-SDK-2013-mine\Unofical-SDK-source-fork\docs\open-elysium\OPEN_ELYSIUM_COMPATIBILITY_PLAN.md`

Do not start from this navigation file alone. Read the canonical README, the selected stage brief, mandatory shared readings and the preceding handoff. If the compiler checkout is unavailable, request that context; do not reconstruct missing stage requirements from memory.

| Stage / agent | Single issue | Canonical brief filename |
| --- | --- | --- |
| 01 | Per-animation bone weights / ownership | `01-animation-weights.md` |
| 02 | Autolayer references | `02-autolayers.md` |
| 03 | Sequence melee metadata | `03-melee.md` |
| 04 | Flex encoding correctness | `04-flex.md` |
| 05 | Include-model bone and pose remapping | `05-include-remapping.md` |
| 06 | Cloth/rigid boundary gap (KP-001) | `06-cloth-boundary.md` |
| 07 | Retail engine model limits | `07-engine-limits.md` |

One agent executes one stage. Run stages sequentially, and edit/build one component at a time. Immediately stop and report to the user after every compilation attempt before any further work. Always build Crowbar with `/p:TargetFrameworkVersion=v4.8`, Release/x86, as specified in the canonical README. New executable semantics require Ghidra MCP under the workspace instructions; external source assertions alone are not independent verification. Do not run Open Elysium binary-analysis harnesses as a substitute.

Open Elysium reference checkout: `F:\GAME DEV\vtmb-decomp-github\open-elysium`, pinned review revision `7548cc5ee6f847cb27780e60b3feda554de65f8d`. Keep it read-only and do not copy/publish its private reconstructed code. No push, release or merge to master is part of this plan.

Preserve existing four-influence skinning, explicit bone rotation export, PHY pose, UV and VCLOTH fixes. The three pre-existing untracked `.zip.sha256` files for releases vtmb.3, vtmb.4 and vtmb.5 are unrelated; leave them untouched.

No implementation, build or runtime acceptance has been performed by creating these branches and planning documents. Stage owners update the canonical `STATUS.md` and create `handoffs/NN.md` using its template, including paired repository commits and exact evidence paths.
