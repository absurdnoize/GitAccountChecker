## 2026-06-10 - Missing AccessibleName in WinForms Custom Form Fields
**Learning:** In WinForms applications where labels are rendered visually adjacent to text boxes via layout panels but aren't strictly associated, screen readers will fail to identify the input intent.
**Action:** Always map the text of adjacent visual Labels to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property to provide format hints. This ensures inputs are fully accessible to screen reader technologies and user intent is clear.
