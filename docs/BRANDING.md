# QPA Brand and Interface Guidelines

## Brand promise
QPA should feel like a natural Windows utility: calm, precise, restrained, and dependable.
It must not look like a legacy Visual Basic form or a web dashboard squeezed into a window.

## Product identity
- Product name: Qaem Print Assistant
- Short name: QPA
- Publisher: Qaem System
- Tagline: Print smarter. Not harder.
- UI language: English only.

## Mark and icon
The QPA mark is a minimal geometric Q with a subtle sheet/print reference. Keep the
silhouette recognisable at small sizes. Do not add tiny lines, gradients, shadows,
illustrations, or decorative details that disappear at 16–32 px.

Use the SVG master assets in assets/brand/ as the source of truth. Derive PNG/ICO and
Windows package icon variants from these vectors at build time. Do not resize a raster
icon repeatedly.

## Colour
- Deep blue: #173451
- Primary ink: #1B3858
- Accent blue: #1686B8 / #59B8E5
- Neutral surfaces should follow Windows theme resources rather than hard-coded
  large colour blocks.
- Use accent colour sparingly for primary action, focus, selection, and status.

## Typography
Use the system UI typeface appropriate to Windows (Segoe UI family) and preserve
native text rendering. Use clear hierarchy and restrained weights.

## Controls and iconography
- Microsoft Fluent UI System Icons, primarily Regular.
- Filled variants only for selected/active states where they improve clarity.
- Consistent 16/20/24 px icon sizing and optical alignment.
- Functional tooltips for icon-only controls.
- Native focus, hover, pressed, disabled, and high-contrast states.
- Avoid ornamental button outlines and oversized rounded cards.

## Layout
- Compact dialog, not maximised by default.
- Main actions: print destination, page preview, image list, and a small tool strip.
- Advanced enhancement and batch controls are revealed only when requested.
- Keep spacing, separators, and control density consistent with Windows 11 conventions.
- Support Windows light and dark themes; do not make a theme selector mandatory.

## Accessibility
Keyboard access, visible focus, meaningful names for icon-only controls, scalable text,
and high-contrast mode must be considered during implementation.
