## 2024-06-25 - TextBox Accessibility in WinForms
**Learning:** Discovered an accessibility issue pattern in the app's WinForms components where TextBoxes were missing explicit `AccessibleName` bindings to their corresponding adjacent Labels, and lacked `PlaceholderText` for format guidance. This hinders screen reader compatibility and user intuition.
**Action:** When adding or modifying TextBoxes, always set `AccessibleName` to match the corresponding Label's text and provide a helpful `PlaceholderText`.
