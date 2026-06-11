## 2026-06-11 - WinForms Accessibility Labeling
**Learning:** In Windows Forms, visually adjacent `Label` controls do not automatically associate with input fields (like `TextBox`) for screen readers. This differs from web accessibility where `<label for="id">` works automatically.
**Action:** Always explicitly set the `AccessibleName` property on WinForms input controls to match the text of their visual label, and use `PlaceholderText` for format hints rather than relying on visual context alone.
