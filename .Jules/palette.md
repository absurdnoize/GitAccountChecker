## 2024-06-19 - Ensure WinForms TextBoxes have Accessibility Mapping
**Learning:** In WinForms, adjacent Label elements are not automatically associated with the related input (unlike HTML's `<label for="...">`). Screen readers may read the text box out of context if `AccessibleName` is not explicitly set on the `TextBox`.
**Action:** Always map the text from the adjacent visual `Label` directly to the `TextBox.AccessibleName` property, and utilize the `PlaceholderText` property to provide a format hint for improved accessibility when modifying WinForms UI components.
