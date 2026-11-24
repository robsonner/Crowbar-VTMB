# VTMB behavior flag export

Acceptance update (2026-11-24): following the paired compiler's melee usage
repair, the user confirms that the corrected knife works and authorizes local
commits. Earlier pending/uncommitted statements below record historical states.
No broader gameplay acceptance or publication is implied.

Crowbar emits explicit `$animation` declarations for every v2531 clip, with
independent `vtmbanimflags` metadata; sequences reference those clips and carry
`vtmbseqflags`. Clip mask 0x17 covers LOOPING, SNAP, DELTA and POST. Sequence
mask 0x317 additionally preserves caller-gated selection bits 0x100 and 0x200.
The masks are separate for export and unsupported-bit warnings. Weight lists
remain complete for non-all-one masks, and aliases/blend grids retain their
original clip association. Unknown bits generate a visible QC warning.

The 2026-11-24 stage 01B follow-up resolves four original knife sequences losing
0x200 under the old shared 0x17 contract. OE implemented Vampire 10427df0 and
Client 100797e0 bodies gate 0x100 and 0x200 using distinct caller controls; this
is reconstructed-source evidence, not new binary/game verification. Neither
bit is admitted in animation descriptors. No general Valve name is assigned.
Fresh full-word, sample/mask/event/grid/layer and melee checks pass for knife,
both ranged banks and two renamed/reordered authored rigs. Eight invalid QC
cases reject. Exact knife MDL parity against stage 03 differs only in checksum
and four flag words. No game acceptance or stage 04 work is claimed.

Full contract and evidence: compiler repository
`docs/open-elysium/ANIMATION_BEHAVIOR_FLAGS.md`,
`docs/open-elysium/handoffs/01b-selection-flags.md` and workspace
`tools/open_elysium/01b-selection-flags/RESULTS.json`. Changes remain uncommitted.

These project-defined options require the paired updated compiler in `-vtmb`
mode. They serialize already-authored flags without subtracting a reference,
repairing loop endpoints or conflating sequence and clip flag words. Ordinary
legacy commands remain available for authoring new transformations; they are
not used to re-author decoded samples automatically.

The full contract, source attribution, exact test evidence and remaining
runtime acceptance are in the sibling SDK checkout:
`docs/open-elysium/ANIMATION_BEHAVIOR_FLAGS.md` and `handoffs/01b.md`.
The verified event export from stage 01C, ordered autolayers from stage 02 and
versioned melee metadata from stage 03 remain intact.
