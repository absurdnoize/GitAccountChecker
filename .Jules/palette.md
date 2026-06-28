## 2025-01-20 - Adding AccessibleName and PlaceholderText to TextBox in WinForms
**Learning:** Found that WinForms TextBox components need their adjacent labels explicitly mapped to the `AccessibleName` property to support screen readers effectively, alongside using `PlaceholderText` for helpful hints.
**Action:** Always ensure that TextBoxes in custom dialog layouts include `AccessibleName` matching their visual label, and use `PlaceholderText` where context-specific examples help users.
