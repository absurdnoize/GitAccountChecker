## 2024-06-08 - Explicit Text to Accessibility Mapping in WinForms
**Learning:** Screen readers do not automatically associate visual labels in WinForms (like `Label` controls placed near `TextBox` controls) with the actual inputs unless explicitly linked.
**Action:** When adding inputs, explicitly map the adjacent label's text to the input's `AccessibleName` property and utilize `PlaceholderText` to provide format hints.
