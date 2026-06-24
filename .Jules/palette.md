## 2026-06-24 - Accessible Forms
**Learning:** WinForms TextBoxes generated dynamically adjacent to Labels need explicit `AccessibleName` set to match the Label's text for screen readers. Using `PlaceholderText` provides a secondary visual format hint that improves overall accessibility.
**Action:** Always set `AccessibleName` and `PlaceholderText` when creating standalone or dynamically generated WinForms input controls without direct labeling relationships.
