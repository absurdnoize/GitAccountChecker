## 2024-05-19 - Adding AccessibleName and PlaceholderText in WinForms TextBoxes
**Learning:** In C# WinForms applications, visual labels adjacent to text inputs are not automatically associated with the input fields by screen readers. Furthermore, inline format hints are essential for input usability.
**Action:** When adding or modifying WinForms input fields (`TextBox`), always map the text of adjacent visual labels to the `TextBox.AccessibleName` property, and utilize the `TextBox.PlaceholderText` property to provide clear format hints for improved accessibility and usability.
