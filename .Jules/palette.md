## 2024-03-24 - WinForms Explicit AccessibleName Mapping
**Learning:** Unlike web forms where adjacent labels can be associated using `for`/`id`, WinForms controls require explicit `AccessibleName` mapping for adjacent visual labels to be properly announced by screen readers. Additionally, utilizing `PlaceholderText` provides necessary cognitive format hints.
**Action:** When creating or modifying WinForms inputs, always map the adjacent label text to the control's `AccessibleName` property and utilize `PlaceholderText` for format examples.
