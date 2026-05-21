## 2024-05-21 - WinForms TextBox Accessibility
**Learning:** WinForms TextBoxes require explicit `AccessibleName` mapping for screen readers, since adjacent visual Labels do not auto-associate like HTML's `for` attribute. Using `PlaceholderText` provides a good hint for expected formats in forms.
**Action:** When creating or modifying WinForms UI components, explicitly map the text of adjacent visual Labels to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property.
