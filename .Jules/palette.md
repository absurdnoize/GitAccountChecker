## 2024-06-23 - WinForms TableLayoutPanel Accessibility
**Learning:** In this project's WinForms components, visual Labels placed adjacent to TextBoxes in TableLayoutPanels are not automatically associated for screen readers.
**Action:** Always explicitly map the text of adjacent visual Labels to the `TextBox.AccessibleName` property and use `PlaceholderText` to provide format hints.
