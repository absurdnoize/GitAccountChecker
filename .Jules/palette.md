## 2026-06-01 - WinForms Accessibility and Placeholders
**Learning:** In WinForms applications, programmatically generating text inputs without explicit accessibility attributes hides them from screen readers. Placeholders and AccessibleNames must be explicitly set to ensure a usable and accessible experience.
**Action:** When generating TextBoxes programmatically, always bind the `AccessibleName` to the logical label of the input, and use the `PlaceholderText` property for contextual hints (e.g., 'e.g. Jane Doe').
