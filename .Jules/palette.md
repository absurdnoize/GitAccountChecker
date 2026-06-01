## 2024-05-18 - Missing AccessibleName for Screen Readers in WinForms Custom Layouts
**Learning:** When using custom WinForms layouts (e.g. `TableLayoutPanel` with adjacent `Label` and `TextBox`), screen readers often cannot associate the label text with the text box automatically as they would in HTML. This results in the input missing its accessible name.
**Action:** When modifying WinForms UI components, explicitly set the `TextBox.AccessibleName` property to match the adjacent visual label text, and consistently utilize `PlaceholderText` for format hints to improve accessibility.
