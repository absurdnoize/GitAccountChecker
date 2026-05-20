## 2024-05-14 - WinForms TextBox Accessibility
**Learning:** In WinForms applications, adjacent descriptive Labels aren't inherently linked to TextBoxes for screen readers (unlike HTML `label for="..."`). TextBoxes can lack semantic meaning if the `AccessibleName` is not explicitly set.
**Action:** Always set the `AccessibleName` property on TextBoxes in forms to match the text of the preceding visual Label. Use `PlaceholderText` as supplementary hinting where appropriate, though `AccessibleName` is primary for screen readers.
