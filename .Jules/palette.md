## 2024-05-15 - WinForms TextBox Accessibility
**Learning:** When building WinForms UI dynamically or using layout panels, screen readers often fail to associate visual labels with their corresponding input fields unless explicitly instructed.
**Action:** Always map the text of adjacent visual Labels to the `TextBox.AccessibleName` property, and utilize the `PlaceholderText` property to provide format hints. This ensures a more accessible and intuitive experience for all users.
