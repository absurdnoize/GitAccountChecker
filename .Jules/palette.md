## 2024-05-24 - Accessibility for WinForms Inputs
**Learning:** WinForms visual labels are not natively linked to adjacent input fields for screen readers. Setting `PlaceholderText` and `AccessibleName` properties in `TextBox` significantly improves accessibility and provides visual input format hints.
**Action:** When adding or modifying WinForms inputs, always set the `AccessibleName` property to the text of the adjacent visual label and utilize `PlaceholderText` to provide format hints.
