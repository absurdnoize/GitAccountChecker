## 2024-05-24 - Accessibility and Placeholders in WinForms Dialogs
**Learning:** Adding `AccessibleName` and `PlaceholderText` directly to `TextBox` controls inside dynamically generated dialogs in WinForms is a low-effort, high-impact way to improve both screen-reader accessibility and visual hints for format expectations without changing layout.
**Action:** When creating text input fields in WinForms, always map the visual label to `AccessibleName` and use `PlaceholderText` for examples.
