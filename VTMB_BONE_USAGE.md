# VTMB authored bone usage

For v2531, QC export emits `$vtmbboneusage "bone_name" 0xNNNN` for every disk
bone, including zero usage and models without includes. Only `flags & 0xFFFC`
is exported. Procedural bit 0x01 and explicit rotation bit 0x02 keep their own
authoring paths; no full flag word or process cache is serialized as a directive.

This is a native-compiler extension introduced by stage 05, not Troika syntax.
Use the paired compiler supporting it. It replaces synthesized usage for that
bone, resolved by name; required physics/melee usage is added afterward. Older
QC files without the directive retain the compiler's existing behavior. A fresh
decompile is necessary to recover usage already missing from an older QC.

Include order and local pose descriptor order remain unchanged. Runtime include
resolvers, sequence ranges, pose maps and 56-byte bone-map records are loader
state, not QC authoring data. Disk usage is different: the reconstructed loader
ORs donor usage into its matching host bone and ancestors. Dropping it from a
leaf animation bank changes the input to that operation.

The original female move_and_ranged bank previously lost 21 flag words and now
retains all 60. Independent data tests and a native compile pass; general shared
bank gameplay compatibility remains unconfirmed. Full contract, field table,
source provenance and limitations are in the paired compiler checkout's
`docs/open-elysium/INCLUDE_REMAPPING.md` and `handoffs/05.md`.
