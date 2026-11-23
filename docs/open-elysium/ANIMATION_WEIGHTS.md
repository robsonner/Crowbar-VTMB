# VTMB per-animation bone weight export

Stage 01, 2026-11-23. This is a project authoring contract using existing
`$weightlist` and `$animation ... weightlist ...` syntax. It does not establish
the syntax used by Troika's original internal tools.

The leading field in each 32-byte animation/bone record is a float32 weight,
followed by seven signed record-relative channel offsets. Crowbar reads that
field as `Single` and exports it independently of channel presence. A positive
weight with absent channels is retained; zero weight is not inferred from an
empty channel table.

For each clip containing any weight other than 1, QC receives a named weight
list with an explicit entry for every bone and a named `$animation` referring
to the clip SMD. Sequences reference that declaration in the existing blend
grid order, preserving different masks on different grid members. Generated
clip names avoid sequence-name collisions. Float weights use round-trip decimal
formatting. All-ones clips retain the existing SMD-reference export path.

```qc
$weightlist "vtmb_weights_0" {
    "root_joint" 0
    "upper_joint" 0.25
}
$animation "vtmb_clip_0" "example_anims/clip.smd" fps 30 weightlist "vtmb_weights_0"
$sequence "gesture" "vtmb_clip_0"
```

The paired compiler implementation is on the SDK's
`fix/open-elysium-compatibility` branch. It supports dynamically sized weight
lists and entries, serializes each clip's resolved weights, and retains keyed
channels for every strictly positive VTMB weight. The accepted authoring domain
is finite, nonnegative float32; no normalization or clamping is performed.
Values above 1 are preserved, not endorsed as safe animation authoring choices.
Negative/nonfinite source weights fail QC export with an explicit diagnostic.

Verification: Release/x86 .NET Framework 4.8 build; two synthetic 24-bone rigs,
renamed/reordered bones, 20 clips and 19 lists, differing masks in a 2x2 blend
grid, zero/positive/fractional weights, sparse/bind-channel seed, independent raw
weight and selected local-pose comparisons, and original Jack decompilation.
Stage fixture/report root outside this repository:
`F:\GAME DEV\VTMB-SDK-2013-mine\tools\open_elysium\01-animation-weights\`.

Evidence for retail semantics is attributed to Open Elysium's reconstructed
source and recorded exact claims, accepted for this stage by explicit user
authorization; no new Ghidra verification is claimed. Complete contract,
paired revision references and remaining acceptance are in sibling SDK
`docs/open-elysium/handoffs/01.md` and `ANIMATION_WEIGHTS_CONTRACT.md`.
Runtime layer/game acceptance is pending. Autolayers are outside stage 01.
