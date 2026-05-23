## 2024-05-18 - WinForms AccessibleName Pattern
**Learning:** WinForms does not automatically associate visual adjacent `Label` controls with input `TextBox` controls for screen readers. Explicitly setting `AccessibleName` equal to the `Label` text is a vital accessibility pattern for dynamically built forms.
**Action:** When creating textboxes, set their `AccessibleName` to explicitly map their purpose based on their label, and combine this with `PlaceholderText` for additional user guidance.
