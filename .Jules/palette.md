## 2024-03-20 - Adding AccessibleName to WinForms TextBoxes
**Learning:** When building WinForms apps, setting `AccessibleName` directly on input controls like `TextBox` provides better screen reader context than relying solely on visually adjacent Label controls, which may not be automatically associated in all assistive technologies.
**Action:** Always map the text of adjacent visual Labels to the `TextBox.AccessibleName` property when creating inputs dynamically or statically in WinForms.
