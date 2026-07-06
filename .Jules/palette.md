## 2026-07-06 - Map visual labels to AccessibleName
**Learning:** In WinForms applications, screen readers may not automatically associate adjacent visual Labels with TextBoxes unless explicitly linked. Additionally, TextBoxes missing PlaceholderText can lack context for formatting.
**Action:** When adding or modifying TextBoxes, always explicitly set the `AccessibleName` property to match the adjacent visual label, and utilize `PlaceholderText` to provide hints.
