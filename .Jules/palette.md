## 2024-06-06 - WinForms Accessibility Attributes
**Learning:** Discovered that WinForms `TextBox` controls have a built-in `AccessibleName` property that needs to be explicitly mapped to adjacent visual labels for screen readers to announce fields correctly, alongside utilizing `PlaceholderText` for input formatting hints.
**Action:** When generating WinForms input layouts dynamically via helper methods (like `AddField`), explicitly map the string parameter for the label to the `AccessibleName` property of the input control.
