# Open Elysium compatibility: Crowbar entry point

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
