## 2026-06-27 - AccessibleNames in Dynamic WinForms TextBoxes
**Learning:** When dynamically generating `TextBox` controls in WinForms adjacent to `Label`s, the screen reader does not automatically associate them unless `TextBox.AccessibleName` is explicitly mapped to the `Label` text. Also learned we can add context via `PlaceholderText`.
**Action:** Always manually map `AccessibleName` to `Label` text and provide `PlaceholderText` for dynamically created WinForms inputs.
