## 2024-05-24 - Dynamic WinForms Accessibility
**Learning:** WinForms dynamically generated `TextBox` elements without explicit `AccessibleName` properties are poorly read by screen readers, even when adjacent to `Label` controls. Adding `PlaceholderText` simultaneously provides visual formatting hints.
**Action:** When generating WinForms input controls, always populate `AccessibleName` using the adjacent label's text, and use `PlaceholderText` to provide immediate context before user interaction.
