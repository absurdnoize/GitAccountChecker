## 2024-05-15 - WinForms Input Accessibility
**Learning:** WinForms TextBoxes lack inherent accessibility context even when visually paired with labels; screen readers fail to announce their purpose, and users without screen readers benefit from format hints.
**Action:** Consistently map adjacent Label text to `TextBox.AccessibleName` and use `PlaceholderText` to provide clear format examples across all input dialogs.
