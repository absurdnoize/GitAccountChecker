## 2026-06-26 - WinForms TextBox Accessibility
**Learning:** In WinForms applications, adjacent visual Labels do not automatically map to input fields for screen readers. Inputs lack descriptive context by default.
**Action:** When adding or modifying TextBoxes, explicitly map the label text to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property to provide format hints and improve accessibility.
