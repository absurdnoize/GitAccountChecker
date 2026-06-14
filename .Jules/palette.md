## 2024-06-15 - WinForms Placeholder and AccessibleName Mapping
**Learning:** In WinForms without a robust dedicated UI framework wrapper, textboxes paired with visual labels often lack inherent programmatic association for screen readers. Placeholders are also often underutilized but provide critical format hints.
**Action:** When adding or editing WinForms TextBoxes, explicitly set `AccessibleName` to match the visual label, and use `PlaceholderText` for format hints like 'e.g. user@domain.com'.
