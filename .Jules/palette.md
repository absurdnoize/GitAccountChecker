## 2024-03-24 - WinForms TextBox Accessibility and Hints
**Learning:** In Windows Forms applications, adjacent visual labels aren't automatically associated with inputs by screen readers. Additionally, providing format hints via placeholder text improves both accessibility and general UX by clarifying expected input without cluttering the UI.
**Action:** When adding or modifying TextBox controls in WinForms, explicitly map the adjacent label text to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property to provide format hints.
