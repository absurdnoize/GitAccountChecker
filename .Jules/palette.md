## 2024-05-24 - WinForms Accessibility Attributes
**Learning:** WinForms TextBox controls lack native mapping from adjacent Label controls for screen readers. Placeholders are also frequently missing, reducing context.
**Action:** When creating text fields, always explicitly set `AccessibleName` matching the visual label and utilize `PlaceholderText` to provide format hints.
