## 2024-10-24 - Screen Reader A11y in Dynamic UI Generation
**Learning:** When programmatically building UI layouts without a designer (e.g. `AddRow` helper in `AccountDialog`), adjacent text labels do not implicitly associate with text boxes for screen readers in WinForms. Without explicitly setting `AccessibleName` to match the generated visual label, screen reader users receive unlabelled inputs.
**Action:** Update dynamically generated inputs to automatically assign their `AccessibleName` property from the paired visual label text.
