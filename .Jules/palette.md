## 2026-06-27 - WinForms TextBox Accessibility and UX

**Learning:** In WinForms, adjacent visual `Label` controls are not implicitly associated with `TextBox` controls for screen readers. Explicitly setting the `AccessibleName` property on the `TextBox` to match the label text is necessary for accessibility. Also, `PlaceholderText` provides helpful inline formatting hints for inputs.

**Action:** Mapped the `AccessibleName` of text inputs to their respective labels and added descriptive `PlaceholderText` to all text inputs within `AccountEditDialog` to improve accessibility and provide inline context for the required data formats.