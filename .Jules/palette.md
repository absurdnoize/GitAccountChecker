## 2026-06-19 - WinForms TextBox Accessibility
**Learning:** In WinForms, screen readers often don't properly associate simple visual Labels with adjacent TextBoxes. Also, PlaceholderText isn't always present on text inputs.
**Action:** Explicitly map the text of adjacent visual Labels to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property to provide format hints for improved accessibility and UX.
