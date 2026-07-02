## 2026-07-02 - WinForms Textbox Accessibility Mapping
**Learning:** In WinForms applications, setting adjacent visual Labels is insufficient for screen readers; the visual label text must be explicitly mapped to the `TextBox.AccessibleName` property. Additionally, using `PlaceholderText` provides vital context within the input control itself.
**Action:** When adding or modifying `TextBox` controls in WinForms, always assign an `AccessibleName` (matching the visual label) and provide a descriptive `PlaceholderText`.
