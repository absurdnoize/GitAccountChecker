## 2024-05-18 - WinForms TableLayoutPanel Accessibility
**Learning:** TextBoxes placed inside a `TableLayoutPanel` in WinForms do not automatically associate with adjacent `Label` controls for screen reader accessibility, unlike HTML `<label for="...">`.
**Action:** When programmatically generating form rows (e.g., in a `TableLayoutPanel`), explicitly set the `TextBox.AccessibleName` property to match the visually adjacent label, and use `PlaceholderText` to provide format hints.
