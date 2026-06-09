## 2024-05-24 - WinForms AccessibleName on TextBoxes
**Learning:** WinForms does not automatically associate visual `Label` controls with adjacent `TextBox` inputs for screen readers like HTML`s `<label for="...">` does. If `AccessibleName` is not explicitly set on the input, screen readers often read it as just "Edit" or "Text Box" without context.
**Action:** When adding or modifying WinForms input fields (`TextBox`, `NumericUpDown`, etc.), explicitly map the text of the adjacent visual Label to the input`s `AccessibleName` property.
