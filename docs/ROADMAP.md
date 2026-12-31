# QPA Roadmap

This roadmap distinguishes implemented preview functionality from work still required for a public production release.

## Phase 0 — Product foundation
- [x] Public project identity, repository and product documentation.
- [x] Windows x64 preview build and installer pipeline.
- [x] Free-to-use distribution policy; no activation or paid editions.
- [ ] Complete public-facing Persian and English documentation.

## Phase 1 — Printing MVP
- [x] Native Windows desktop shell and compact print workspace.
- [x] File Explorer multi-image entry point.
- [x] Thumbnails, live page preview and page ordering.
- [x] A4 defaults, printer selection and printable-area-aware composition.
- [x] Single image, multi-up and basic placement.
- [x] Physical print and Save as PDF workflows.
- [x] Undo/redo and non-destructive transforms.
- [ ] Full Windows and physical-printer compatibility test matrix.

## Phase 2 — Image tools
- [x] Document and Photo preparation tools in the current preview.
- [x] Crop, rotate, perspective correction and border cleanup.
- [x] Brightness, contrast, grayscale, background and shadow cleanup.
- [x] Batch effects with selected/all/per-image overrides.
- [ ] Additional validation across low-memory and high-resolution inputs.

## Phase 3 — Free public release and updates
- [x] Remove paid activation, trials and account requirements from the product policy.
- [x] Add an in-app stable-release update check, installer download and SHA-256 verification flow to the development branch.
- [x] Add stable version-tag publishing to the Windows build pipeline.
- [ ] Publish the first stable version tag after the Windows manual test matrix passes.
- [ ] Test upgrade from an installed previous preview/stable version and verify settings preservation.
- [ ] Consider Windows Authenticode signing for stronger publisher identity.
- [ ] Publish privacy, support and accessibility statements.

## Phase 4 — Professional product workflows
- [ ] Professional settings centre with Persian RTL and English LTR.
- [ ] Print Readiness Inspector with page-level warnings and safe fixes.
- [ ] Smart Job Recipes with preview, save, edit and apply.
- [ ] Improved template gallery and reusable print layouts.
- [ ] User-selectable native Windows print dialog integration.

## Phase 5 — Quality and ecosystem
- [ ] Stable regression suite for page geometry and image processing.
- [ ] Automated tests for release metadata, version comparison and update checksum handling.
- [ ] Accessibility and keyboard-only testing.
- [ ] Optional, consent-based diagnostics that never upload print contents.
