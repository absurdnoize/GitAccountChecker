## 2024-06-16 - WinForms Screen Reader Accessibility for TextBoxes
**Learning:** When creating input fields (like TextBox) programmatically in WinForms, screen readers won't automatically read the adjacent visual Label. They rely on the `AccessibleName` property.
**Action:** Always map the text of the associated visual Label directly to the `AccessibleName` property of the `TextBox` to ensure screen readers correctly identify the input's purpose. Also, use `PlaceholderText` to provide hints.
