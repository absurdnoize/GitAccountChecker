## 2026-05-30 - WinForms Screen Reader Accessibility
**Learning:** In WinForms, unlike HTML labels with the `for` attribute, visual Label controls do not automatically associate with input fields for screen readers. This leaves TextBoxes inaccessible.
**Action:** Always explicitly set the `AccessibleName` property on WinForms input controls (like TextBox) to match their adjacent visual label text, and optionally use `PlaceholderText` for format hints.
