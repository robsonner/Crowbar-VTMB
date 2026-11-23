# VTMB sequence event export

The v2531 reader retains ordered sequence-relative event records: float32 cycle,
int32 ID, int32 type and a 64-byte options field (76-byte stride). Counts,
offsets, complete record spans and finite cycles are validated before export.
Repeated IDs and shared tables are allowed. The options value ends at the first
NUL; bytes after it are padding, not authored text. All 64 bytes are retained
when no NUL occurs. Bytes are mapped one-to-one, independently of UTF-8 decoding.

Crowbar emits standard `{ event ID FRAME "OPTIONS" }` only when the integer
frame reconstructs the exact float32 cycle using the first blend member's
frame count, type is zero, and the options token is safely representable by the
legacy QC parser. A one-frame clip uses frame zero only for cycle zero.

Otherwise it emits `{ vtmbevent ID CYCLE TYPE "HEX_OPTIONS" }`. This is an
explicit project extension supported by the paired compiler's `-vtmb` mode,
not recovered Troika syntax. Cycle uses round-trip float32 decimal formatting;
options use two hex digits per meaningful byte, up to 64 bytes. An empty hex
string represents empty options. IDs and type are signed decimal int32 values.
Type is preserved as data; the exporter does not interpret runtime consumers.
It never sorts events or rounds fractional cycles to integer frames.

Examples:

```qc
$sequence "gesture" "gesture.smd" {
    { event 42 2 "two words" }
    { vtmbevent 42 0.123456791 0 "71756F74652022616E64222074657874" }
}
```

The original male move_and_ranged bank exports all 246 events using standard
syntax and round-trips with zero cycle error using the existing compiler.
Synthetic tests additionally cover fractional cycles, type 19, repeated IDs,
empty/quoted/non-ASCII options, nonmonotonic ordering and one-frame clips.
Malformed table and nonfinite cycle tests call the production reader directly.
Evidence: workspace `tools/open_elysium/01c-animation-events/`.

The user confirmed on 2026-11-23 that firing now works after this repair.
This is scoped runtime acceptance of the reported firing failure; weapon,
view mode and exact installed asset hashes were not supplied. It does not
establish which event ID creates a projectile or damage.

DELTA/POST/SNAP, autolayers and melee metadata remain separate work. No release
is implied. See the paired SDK `docs/open-elysium/handoffs/01c.md`.
