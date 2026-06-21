## 2024-05-24 - Dynamic UI Accessibility Mapping
**Learning:** When building dynamic UI layouts in WinForms, standard Labels are not automatically associated with adjacent TextBoxes by screen readers, unlike some modern web frameworks. Explicitly setting `AccessibleName` and utilizing `PlaceholderText` provides crucial context for assistive technologies without altering visual constraints.
**Action:** Always map the text of adjacent visual Labels directly to the `TextBox.AccessibleName` property when dynamically creating input fields to ensure proper accessibility.
