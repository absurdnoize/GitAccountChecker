## 2024-05-16 - WinForms TextBox Accessibility
**Learning:** In WinForms, adjacent visual labels are not automatically associated with `TextBox` controls for screen readers, unlike web forms where `id` and `for` attributes connect them. This leaves inputs without context.
**Action:** When creating or modifying `TextBox` components programmatically, explicitly set the `AccessibleName` property to the text of the adjacent visual label. Additionally, leverage the `PlaceholderText` property to provide inline format hints to improve the UX without adding extra visual clutter.
