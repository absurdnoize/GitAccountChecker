## 2024-06-18 - WinForms TextBoxes Missing AccessibleName and PlaceholderText
**Learning:** TextBoxes in this app lack explicit `AccessibleName` properties matching their adjacent visual Labels, which impairs screen reader support. Furthermore, `PlaceholderText` is missing, depriving users of format hints.
**Action:** When creating or modifying TextBoxes, always explicitly set `AccessibleName` to match the visual Label and use `PlaceholderText` to provide format hints like "e.g. Work" or "e.g. jane@example.com".
