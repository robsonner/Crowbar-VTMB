# VTMB behavior flag export

Crowbar emits explicit `$animation` declarations for every v2531 clip, with
independent `vtmbanimflags` metadata; sequences reference those clips and carry
`vtmbseqflags`. Known mask 0x17 covers LOOPING, SNAP, DELTA and POST. Weight lists
remain complete for non-all-one masks, and aliases/blend grids retain their
original clip association. Unknown bits generate a visible QC warning.

These project-defined options require the paired updated compiler in `-vtmb`
mode. They serialize already-authored flags without subtracting a reference,
repairing loop endpoints or conflating sequence and clip flag words. Ordinary
legacy commands remain available for authoring new transformations; they are
not used to re-author decoded samples automatically.

The full contract, source attribution, exact test evidence and remaining
runtime acceptance are in the sibling SDK checkout:
`docs/open-elysium/ANIMATION_BEHAVIOR_FLAGS.md` and `handoffs/01b.md`.
The verified event export from stage 01C is retained unchanged. Autolayer export
is the next separate stage, not part of this change.
