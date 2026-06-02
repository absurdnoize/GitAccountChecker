## 2024-05-18 - WinForms Layouts and Input Accessibility
**Learning:** In dynamically constructed WinForms layouts (e.g., TableLayoutPanel with adjacent Labels and TextBoxes), screen readers don't automatically associate visual labels with their input controls.
**Action:** When programmatically adding TextBoxes next to visual Labels, explicitly map the label text to the `TextBox.AccessibleName` property and utilize `PlaceholderText` to provide format hints for an improved, accessible experience.
