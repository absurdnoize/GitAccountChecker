## 2026-06-15 - Accessible TextBox Defaults in WinForms
**Learning:** WinForms TextBox controls do not natively announce their adjacent visual Labels to screen readers, and empty states can leave users confused about expected formats.
**Action:** Always map the adjacent visual Label text to the `TextBox.AccessibleName` property and utilize the `PlaceholderText` property (available in .NET Core/5+) to provide format hints natively without requiring third-party libraries or custom paint logic.
