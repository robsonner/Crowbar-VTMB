# VTMB ordered autolayer references

Stage 02 preserves native v2531 autolayers using the existing QC sequence option:

```qc
$sequence "base" "base_clip" {
    addlayer "aim"
    addlayer "recoil"
    addlayer "aim"
}
$sequence "aim" "aim_clip" { vtmbseqflags 0 }
$sequence "recoil" "recoil_clip" { vtmbseqflags 20 }
```

This is existing compiler syntax, not a new project directive or a claim about
original Troika syntax. Names resolve case-insensitively after all local
sequences are parsed. Forward references and nested acyclic graphs work.
Order and duplicates are preserved; there is no sorting or deduplication.
Missing targets and dependency cycles are fatal errors. Storage is dynamic,
replacing the unchecked eight-entry working array. Native entries contain no
layer flags, envelopes, pose parameters or ramps. In `-vtmb`, `blendlayer` and
later-Source `spline`, `xfade`, `fullweight`, `noblend`, `local`, `pose` layer
parameters are rejected rather than discarded. Standard sequence/animation
processing options remain independent of layer references.

## Disk contract

The sequence descriptor remains **764 bytes**. Signed int32 count and relative
index are at **+660/+664**. Each entry is one signed int32 local sequence ID,
resolved from its symbolic target using the final local sequence table.
The index is relative to the start of its owning descriptor. An empty table
has count/index zero on compiler output. Crowbar ignores the index for an empty
table. Nonempty tables require a nonzero index and a complete bounded span;
signed backward offsets are accepted when bounded. Negative counts/targets,
truncation, invalid spans and nonlocal targets are rejected. Repeated/shared
tables can be read without duplicate seek-log failures.

Layout assertions cover descriptor size, layer fields and adjacent weight-list
index at +668. The inherited compiler definition omitted the third fade word
at +620, placing layer fields four bytes early despite having the right total
size. It also declared nonexistent duplicate bounding boxes in the tail. Stage
02 corrects that declaration: entry node is int32 +624, IK count +656, weights
+668, pose keys +672, IK locks +676/+680, keyvalues +684/+688. Bytes +692..763
remain zero reserved metadata. This does not implement stage 03 melee metadata
or new fade authoring. The actual bbox remains +28/+40; its values are unchanged.

## Source attribution and include boundary

The user authorized Open Elysium source analysis without Ghidra or executable
matching/disassembly. OE revision `7548cc5ee6f847cb27780e60b3feda554de65f8d`
is reconstructed source, not recovered original Troika code. Its
`public/studio.h::mstudioautolayer_t` describes the four-byte entry and
`mstudioseqdesc_t::pAutolayer` supplies the descriptor-relative base.
`game_shared/bone_setup.cpp::CalcPoseSingle` visits entries in order,
recursively evaluates each at the same cycle/pose parameters and blends it
using the target's behavior flags and first-clip ownership mask.

The same routine dispatches sequence IDs beyond the current header's local
count through runtime include-group ranges and a resolver. After descending
into an included model, its local layer references use that model's own header.
Consequently local IDs are owner-model IDs, not parent-global IDs. The compiler
supports local references in a model that also declares includes. It does not
resolve `addlayer` names exclusively defined in an include library. Crowbar
rejects nonlocal layer IDs: a standalone MDL does not establish runtime assigned
include ranges or durable symbolic ownership. No include-remapping/runtime
acceptance is claimed; stage 05 remains separate.

OE's Engine CalcPoseSingle is an accepted **behavioral exception at 83.0%**,
not a byte-exact claim. Its recorded difftest covers synthetic bounded models,
include resolver stubs, masks, 0..4 ordered/nested acyclic layers and two x87
control words. Recursive calls and other callees bind to retail in that test,
so it compares the function's own work, not an entire reconstructed recursive
engine. We read its source/records; we did not execute the transplant harness.

## Verification and limits

Independent bounded reads authenticate both original shared banks: female
564 sequences / 674 clips / 340 layer references; male 602 / 722 / 345.
Fresh paired exports/rebuilds preserve every ordered list, complete flags,
clip bindings, per-clip weights and events. First/middle/last raw samples,
including 54/57 orphan clips, retain maximum rotation error 0.003368 degrees.

Independent synthetic QC/SMD fixtures cover zero/one/multiple/ten layers,
forward/nested references, meaningful duplicates and renamed/reordered tables.
Graph equality is checked separately from partial-body composition. The
Python-double source-contract oracle evaluates cycle zero / first blend cell;
it checks authored SMD rotations, unchanged zero-owned base bones and negative
controls for dropped layers, reversed order and deduplication. This does not
establish retail float-bit equivalence or continuous interpolation.

Evidence is under workspace `tools/open_elysium/02-autolayers/`, especially
`RESULTS.json`, `*_graph.json`, `*_regression_comparison.json`,
`*_composition.json`, `reader_tests.json` and `layout_checks.json`.
Runtime/game acceptance and actual Windows XP execution remain pending. No
installed game/SDK outputs were replaced. Earlier 01A dedicated acceptance,
general skinning/UV/PHY/VCLOTH and arbitrary-model campaigns are not completed
implicitly by these scoped animation tests.
