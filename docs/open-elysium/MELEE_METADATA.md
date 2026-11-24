# Native v2531 sequence melee metadata

Acceptance update (2026-11-24): the user confirms that the corrected knife
works after the compiler's contact-bone usage repair and requests local commits.
The reported heavy-attack failure is closed within that retest scope; pending
statements below are historical. No further Crowbar code change was required
for usage derivation from the correctly exported contact identities.

## Contract and evidence

`vtmbmelee 1 { ... }` is a project QC extension, not recovered Troika syntax.
It belongs inside a `$sequence` block and requires `-vtmb`. Crowbar exports
authored names, local geometry and scalar values. It does not export the
process-local activity IDs produced by the game loader.

The schema is corroborated by bounded reads of original male `fists`, `knife`,
`sledgehammer` and `move_and_ranged` models, plus independent authored fixtures.
Consumer semantics come from Open Elysium reconstructed source at
`7548cc5ee6f847cb27780e60b3feda554de65f8d`, not a new executable analysis.
Source verdicts were read, not rerun. Vampire is not a wholly accepted module.
See the stage handoff and workspace `tools/open_elysium/03-melee/` reports.

## Disk schema

Sequence stride remains 764 bytes. All offsets below are byte offsets.

| Sequence offset | Representation | Contract |
| --- | --- | --- |
| 692, 696 | Two int32 bit patterns | `words`; retained without assigning gameplay meaning. OE's rank filter reads +696; no new stat policy is implemented. |
| 700 / 704 | int32 count / relative offset | Array of six float32 values per 24-byte box, relative to this sequence |
| 708 / 712 | int32 count / relative offset | Array of 188-byte contacts, relative to this sequence |
| 716 / 720 | Two float32 | Reach range, preserved without clamping |
| 724 | int32 bit pattern | Button mask, including its sign bit |
| 728 / 736 | int32 | Loader-owned dodge/block activity IDs; writer initializes -1 |
| 732 / 740 | int32 relative string offset | Dodge/block activity names, relative to this sequence; negative means absent |
| 744 / 748 | int32 relative string offset | Successor/alternate sequence labels; negative means absent |
| 752 / 756 / 760 | Three float32 | Combo start/end/hold values, including authored sentinels |

| Contact offset | Representation | Contract |
| --- | --- | --- |
| 0 / 4 | Two float32 | Contact cycle window |
| 8 | int32 | Bone index in declaring model, authored as a bone name and resolved against the final skeleton |
| 12..35 | Six float32 | Two bone-local segment endpoints |
| 36 | int32 | Raw authored marker; no new gameplay interpretation |
| 40..55 | Four int32 | Signed bucket counts; absolute magnitude is 0..4, from the fixed layout |
| 56..119 | Sixteen int32 | Loader-owned reaction IDs; initialized -1, never copied from a loaded model |
| 120..183 | Sixteen int32 | Active reaction-name offsets, relative to the contact record itself |
| 184..187 | Four bytes | Authored marker bytes, retained as 0..255 without inventing meanings for reserved bytes |

Each bucket's active names retain order, duplicates and count sign. Inactive
name slots are zeroed and inactive runtime IDs are -1; padding/cache bytes are
not portable authored state. No sorting, generated reactions or bone fallbacks
are performed. Names are printable ASCII without quotes, below the existing
1024-byte QC token limit. Empty present names and absent names are distinct.
Strings may share storage; bounded readers allow valid backward relative
references. Zero-count table offsets are ignored.

The explicit version-1 raw-field policy retains only `words` (+692/+696), the
contact marker (+36) and the four contact bytes. This is not an opaque copy of
the metadata tail. All pointers/offsets are rebuilt and every contact bone is
resolved from its name. A wholly zero 72-byte metadata tail from older
workspace compilers represents absent metadata and exports no extension.
Ordinary QC without this extension retains the prior zero-tail output.

## Canonical QC grammar

Fields are required in the order shown. `box` and `contact` entries then repeat
in authored order. A second `vtmbmelee` block, unknown version/field, invalid
count/byte, non-finite number or nonnegative absence sentinel is an error.
Numeric float32 text is emitted with round-trip invariant formatting. Negative
or reversed range/window/box values are preserved rather than normalized.

```qc
$sequence "attack" "attack_clip" {
    vtmbmelee 1 {
        words 0 -1
        range 0 72
        buttons 1
        combo 0.25 0.75 0.9
        name 0 present "ACT_DODGE_EXAMPLE"
        name 1 absent -1
        name 2 present "attack_followup"
        name 3 absent -1
        box -8 -10 -4 72 10 24
        contact {
            window 0.3 0.6
            bone "weapon_joint"
            segment 0 0 0 12 0 0
            marker -1
            bytes 255 255 255 0
            bucket 0 -1 "ACT_KNOCKBACK_EXAMPLE"
            bucket 1 0
            bucket 2 0
            bucket 3 0
        }
    }
}
```

Name slots 0/1 are activity names resolved by the game registry; slots 2/3 are
sequence labels looked up by the runtime, potentially across include models.
The compiler must not require these names to be declared locally. It neither
assigns portable activity IDs nor changes weapon activity-selection policy.
Bone names must exist in the declaring model's compiled skeleton.

## Reconstructed-source consumers

- `decomp/public/studio_activity.h` and `src_main/public/studio.h` provide
  independent contact/box and metadata-layout leads.
- `decomp/vampire/src/units/u268.cpp::FUN_10427a70` resolves contact bucket and
  dodge/block names. `FUN_10427df0` reads the selection rank at +696.
- `decomp/vampire/src/dlls/BaseCombatCharacter.cpp::MeleeSwingStep`
  (`0x10343020`) consumes contact windows and bone-local endpoints;
  `ChooseMeleeAttackSequence` (`0x10347180`) reads range/button/box metadata.
- In the same file, `GetKnockbackActivity` (`0x103449b0`) consumes bucket IDs;
  `FUN_10345480` and `FUN_103454c0` look up successor labels.
- `decomp/vampire/src/dlls/player.cpp::IsInComboWindow` (`0x10160dc0`) reads
  +752/+756, and `decomp/vampire/src/CBasePlayer/10161200.cpp::vfunc412`
  reads +760 on its gated path.

These are implemented source bodies, not merely declarations. They do not
establish complete runtime acceptance or explain every raw marker.

## Known boundary

2026-11-24 update: the inherited selection-bit loss below is resolved offline
by stage 01B's selection-mask follow-up. See the sibling compiler repository's
`docs/open-elysium/handoffs/01b-selection-flags.md` and workspace
`tools/open_elysium/01b-selection-flags/RESULTS.json`. Fresh full flags and all
knife melee fields match. Knife gameplay remains pending. The paragraph below
records the original stage 03 boundary.

Melee fields round-trip on the audited `knife` bank, but four sequences already
lose the separately authored sequence selection bit `0x200` under the prior
0x17 behavior-flag contract. Crowbar warns about it. This stage records that
inherited limitation without broadening the behavior-flag parser. Do not claim
whole-bank or knife gameplay equivalence from the melee comparison alone.
Game hit timing, reach, reactions and combo continuation still require tests.
