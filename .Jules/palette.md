## 2026-06-07 - WinForms TextBox Accessibility
**Learning:** When modifying WinForms UI components in this project, explicitly mapping the text of adjacent visual Labels to the `TextBox.AccessibleName` property drastically improves screen reader context.
**Action:** Always set the `AccessibleName` property for text inputs without native linked labels and utilize the `PlaceholderText` property to provide format hints for improved accessibility.
