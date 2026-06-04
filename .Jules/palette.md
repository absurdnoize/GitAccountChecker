## 2024-06-05 - Added AccessibleName and PlaceholderText to TextBox controls
**Learning:** WinForms application lacked proper accessibility attributes for TextBox inputs, missing contextual screen reader support and visual format hints.
**Action:** Assign `AccessibleName` equal to the neighboring label text and use `PlaceholderText` to give clear, accessible context for text inputs in WinForms.
