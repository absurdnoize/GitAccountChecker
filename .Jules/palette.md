## 2026-07-05 - WinForms Input Accessibility
**Learning:** In WinForms, adjacent label text doesn't automatically provide screen-reader context to TextBoxes. The `AccessibleName` property must be explicitly set.
**Action:** Always map visual label text or purpose to `TextBox.AccessibleName` and use `PlaceholderText` for format hints.
