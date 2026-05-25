## 2024-05-24 - Accessibility in WinForms Labels and TextBoxes
**Learning:** WinForms does not automatically associate a visual Label control with an adjacent TextBox for screen readers. Using the `AccessibleName` property on the TextBox and setting it to the label's text provides proper screen reader association.
**Action:** When creating form fields dynamically or without explicit label linking in WinForms, always set the `AccessibleName` property on the input control to match its corresponding label text. Additionally, use `PlaceholderText` to provide format hints.
