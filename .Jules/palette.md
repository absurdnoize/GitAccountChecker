## 2025-02-24 - Explicit Screen Reader Associations in WinForms
**Learning:** In WinForms, adjacent visual labels do not automatically announce themselves for `TextBox`es like HTML `<label for="...">`. You must explicitly set the `AccessibleName` property to the label's text so screen readers can identify the input, and you should utilize `PlaceholderText` to provide format hints.
**Action:** Always map the text of adjacent visual Labels to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property when creating or modifying WinForms UI components.
