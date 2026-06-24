## 2026-06-24 - WinForms Accessibility Mapping
**Learning:** The equivalent of ARIA labels in C# WinForms is the `AccessibleName` property on UI controls like `TextBox`. It is critical to map adjacent label text to this property, as WinForms does not automatically associate labels with inputs for screen readers.
**Action:** Always assign `AccessibleName` to `TextBox` controls when created programmatically, matching the text of their corresponding `Label`.
