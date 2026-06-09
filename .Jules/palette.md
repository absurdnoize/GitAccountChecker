## 2026-06-09 - WinForms Screen Reader Label Disconnects
**Learning:** In WinForms, visual proximity of a Label to a TextBox does not automatically associate them for screen readers like the HTML `<label for="...">` tag does.
**Action:** When creating forms programmatically, always explicitly set the `AccessibleName` property on input controls to match their visual labels, and utilize `PlaceholderText` for additional format hints.
