## 2026-05-24 - Account Dialog Accessibility
**Learning:** In C# WinForms, text boxes often rely on adjacent labels for visual context, which screen readers might miss. `AccessibleName` and `PlaceholderText` properties in `TextBox` help bridge this gap.
**Action:** When creating text boxes dynamically with adjacent labels, explicitly map the label text to the `AccessibleName` property and provide clear `PlaceholderText` examples.
