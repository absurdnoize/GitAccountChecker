## 2024-05-24 - WinForms TextBox Accessibility
**Learning:** In WinForms, TextBoxes placed next to Labels are not automatically associated for screen readers. This leads to missing context for visually impaired users.
**Action:** Explicitly map the text of adjacent visual Labels to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property to provide format hints for improved accessibility.
