# Crowbar-VTMB release notes

## v0.74-vtmb.8 - 2026-12-23

- Read 44-byte `mstudiomovement_t` piecewise root-motion records from v2531 animation descriptors.
- Restore piecewise root translation and yaw rotation (`LZR`) into decompiled animation SMDs (`AdjustPositionAndRotationByPiecewiseMovement`), skipping non-monotonic records and clearing partial data on read errors.
- Export `walkframe <endframe> <axes...>` directives into `$animation` QC blocks for multi-frame clips with recognized motion flags.
- Remove committed `.sha256` files from the repository and ignore `*.sha256`.

Use `studiomdl-vtmb 0.2.7` (or the matching Open Elysium `studiomdl`) to recompile piecewise `walkframe` root motion cleanly.

## v0.74-vtmb.7 - 2026-12-15

- Use short temporary filenames for QC and physics SMD exports to reduce path length while retaining atomic replacement.
- Handle legacy sequences, empty bodygroup variants and zero-bone clips. Preserve identical skin families and export cloth from compressed vertices.
- Preserve explicit ragdoll parents and independent roots. QC reports omitted solids that have no matching bone.

Use studiomdl-vtmb 0.2.6 for the new `$vtmbjointparent` directive. An empty parent name declares an independent physics root.

## v0.74-vtmb.6 - 2026-12-07

This release improves preservation of VTMB animation, melee and bone metadata during decompilation, corrects flex exports, and strengthens validation of malformed model data.

### Changes since v0.74-vtmb.5

- Preserve per-animation bone weights used to control which bones an animation affects.
- Preserve sequence animation events, including their cycle, type and options.
- Preserve clip and sequence behavior flags independently, including sequence selection flags.
- Export ordered autolayer references so the updated compiler can reconstruct layered animations.
- Preserve authored melee metadata, including contact geometry, reaction names, attack ranges, buttons and combo fields.
- Export authored bone usage through `$vtmbboneusage` for the updated compiler's include-model workflow.
- Validate flex records and correctly accumulate multiple VTA contributions affecting the same vertex.
- Strengthen MDL/VTX geometry range validation and report QC export failures instead of treating incomplete exports as successful.
- Update the application version and Windows assembly metadata to `v0.74-vtmb.6` / `0.74.6.0`.

### Compatibility and updating your models

- **An updated native `studiomdl_vtmb` compiler is required** to recompile the new QC extensions. Older compilers may reject these commands or fail to preserve the corresponding behavior.
- Decompile the **original model** again into a new folder, then compile the newly exported sources with the matching updated compiler.
- Previously exported files do not receive these corrections automatically. Keep authored changes separately when re-exporting.
- Existing UV, skinning, bone-rotation, PHY and VCLOTH corrections remain included.

### Installation

Download and extract **Crowbar-VTMB_v0.74-vtmb.6.zip** into a writable folder, then run **CrowbarVTMB.exe**. Requires Windows and **.NET Framework 4.8**.

The compiler and Blender add-on are distributed separately.

### Validation and limitations

The Release/x86 build targeting .NET Framework 4.8 completed successfully. Targeted metadata and round-trip checks were performed during development. Selected male/Glock and melee workflows have user-reported in-game acceptance with the paired compiler.

This does not establish exhaustive coverage of every weapon, skeleton, animation combination or LOD. Complete facial deformation fidelity and arbitrary-model compatibility are not claimed.

**Full changelog:** https://github.com/robsonner/Crowbar-VTMB/compare/v0.74-vtmb.5...v0.74-vtmb.6

## v0.74-vtmb.5 — 2026-11-14

Fix texture coordinate preservation in VTMB SMD exports.

### Changes since v0.74-vtmb.4

- Preserve UV coordinates outside [0, 1] in v2531 reference and LOD SMD exports. Removing per-corner wrapping prevents changes to texture interpolation and tiling, including the reported refrigerator door distortion.
- Update the application version and Windows assembly metadata to `v0.74-vtmb.5` / `0.74.5.0`.

### Migration and validation

Decompile the original MDL into a new folder and recompile the new sources. Previously exported SMD files already contain altered UVs and are not repaired automatically. Source/model-data comparison confirms the old export corruption; viewer/game acceptance of the corrected round trip remains pending.

## v0.74-vtmb.4 — 2026-11-13

Preserve explicit VTMB bone rotation spaces in QC and simplify REF/VCLOTH file pairing.

### Changes since v0.74-vtmb.3

- Export `$vtmbbonerotation "bone_name" "model"` for each source MDL bone carrying flag bit `0x02`. Bone identity and flags come directly from the model; no bone-name or position heuristic is used. SMD animation rotations remain parent-local.
- Stop emitting obsolete `reference_smd` and unused `source_model` metadata in VCLOTH. QC model/source directives define compiler file binding; geometry, skeleton and cloth binding validation remains required.
- Add bone-rotation documentation and update the VCLOTH format documentation.
- Update the application version and Windows assembly metadata to `v0.74-vtmb.4` / `0.74.4.0`.

### Compatibility and migration

- New QC exports containing `$vtmbbonerotation` require an updated native `studiomdl_vtmb` compiler supporting this command. Older compilers may reject it.
- Use the updated VTMB Cloth add-on (0.10.3) for the current metadata-free VCLOTH workflow. Keep each REF SMD and VCLOTH in the same folder with the same filename stem; rename both together.
- Decompile an original MDL into a new folder to obtain these changes. A rotation flag already lost in a previously malformed MDL cannot be recovered automatically. Keep authored sources separately when re-exporting.

### Validation scope

The paired compiler's explicit-rotation correction has user-reported in-game acceptance for a fitted Christof replacement. This is a specific compiler case, not exhaustive validation of Crowbar round trips. Full Blender export/game acceptance for the latest pairing and metadata changes remains pending. Existing toolchain limitations still apply.

## v0.74-vtmb.3 — 2026-11-03

Crowbar-VTMB release addressing unskinned vertex formats, packed flexes, and PHY collision export reliability.

### Changes since v0.74-vtmb.2

- Decode v2531 unskinned vertex formats, packed flexes, and header fields from the game's code (PR #1).
- Resolve PHY hull bone index -1 for models using an explicit solid reference pose by matching unambiguous identity-bind root bones.
- Safely stage and atomically replace physics SMD files to prevent empty or corrupted outputs on export errors.
- Ignore non-terminal tree nodes during PHY triangle export and throw if no valid collision triangles are produced.
- Infer QC $rootbone for unbound single-solid models and omit empty $rootbone directives.

## v0.74-vtmb.2 — 2026-11-02

Crowbar-VTMB is a community fork of ZeqMacaw's Crowbar for Vampire: The
Masquerade – Bloodlines (MDL v2531). This release improves source preservation
and adds cloth export for the updated native VTMB authoring toolchain.

### Changes since v0.74-vtmb.1

- Preserve up to four Type 0 skinning influences in REF/LOD SMD and VCLOTH
  exports, including the implicit fourth weight. The paired compiler correction
  resolved the user-tested Jeanette skinning issue.
- Preserve eye mesh-to-eyeball material bindings from the model instead of
  guessing left/right assignments from texture names. The QC correction fixed
  Jeanette's white eyes in the user's game test.
- Read explicit PHY solid origin/angles and use them for v2531 collision SMD
  export. The paired compiler/decompiler correction resolved the user-tested
  Sheriff collision placement issue. Files without those fields retain the
  previous MDL bind conversion.
- Export AxisInterp procedural rules as .vhb and reference that filename in QC.
- Export preserved cloth simulation data as a version 1 .vcloth sidecar attached
  to the existing REF mesh. No duplicate cloth mesh or artificial cloth rig is
  required by the current export workflow.
- Export collision capsules as a separate, rigged *_CAPSULES.smd helper using
  real bones, with matching QC commands for the updated VTMB compiler.
- Include the VTMB physics-chain, cloth-capsule and model-flag export work added
  since the previous release.

### Installation and migration

Extract the ZIP into a writable folder and run CrowbarVTMB.exe. Windows with
.NET Framework 4.8 is required. Runtime dependencies are included. Personal
settings, game-derived assets, the compiler and the Blender add-on are excluded.

Decompile the ORIGINAL MDL with its VTX and optional PHY companions into a new
folder. Existing exported SMD/QC/VCLOTH files do not receive fixes automatically.
Keep authored geometry and capsule changes separately when re-exporting.

Custom VTMB commands and VCLOTH require the matching updated studiomdl_vtmb
compiler. Capsule SMDs are helpers, not render meshes; use the compiler's capsule
helper support. See VTMB_VCLOTH.md and VTMB_CAPSULE_PREVIEWS.md for details.

### Validation and limitations

Release/x86 build targets .NET Framework 4.8. Selected Jeanette skinning/eye,
Sheriff PHY and cloth/capsule workflows have user-reported in-game acceptance.
This is not exhaustive coverage of arbitrary models, render paths or LODs.

Facial vertex deformation encoding still requires investigation; full facial
fidelity is not claimed. Complex animation ownership masks, autolayers and melee
metadata preservation remain open work in the paired toolchain. Complete Type
1/2 decoding and lossless reproduction of every v2531 feature are not claimed.
Current preserved-cloth authoring is scoped to LOD0. These changes do not include
an engine solver preview or automatic capsule generation.

### Credits and license

Original Crowbar: ZeqMacaw. VTMB fork: robsonner.
License: Creative Commons Attribution-ShareAlike 3.0 Unported; see LICENSE.txt.
Repository: https://github.com/robsonner/Crowbar-VTMB
The original Crowbar author does not endorse or support this fork. Report issues
to the fork repository. No game-derived model or texture files are distributed.

### Previous release

v0.74-vtmb.1 introduced this fork's VTMB decompilation workflow. Its original
release notes remain in that tag's source history; the scope above supersedes
older blanket claims of complete format or facial-animation support.
