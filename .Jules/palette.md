## 2024-05-24 - Accessibility on WinForms TextBoxes
**Learning:** WinForms does not have a native equivalent to HTML's `htmlFor` to link a Label to a TextBox for screen readers.
**Action:** Manually map the label's text string into the `AccessibleName` property of the `TextBox` to ensure screen readers read the label correctly.
