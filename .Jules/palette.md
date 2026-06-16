## 2024-05-24 - Accessibility and Format Hints in WinForms
**Learning:** WinForms TextBox controls lack built-in screen reader context when paired with visual Labels. Additionally, users benefit from format hints (like 'e.g. name@example.com' for emails).
**Action:** Always set the `TextBox.AccessibleName` property to match adjacent labels and utilize `PlaceholderText` for format hints when creating or modifying input fields in WinForms to improve accessibility and UX.
