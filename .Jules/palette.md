## 2026-06-02 - WinForms TextBox Accessibility
**Learning:** WinForms TextBoxes require explicit mapping of adjacent visual Label text to the 'AccessibleName' property for screen readers. In addition, providing format hints via 'PlaceholderText' improves the UX of forms significantly.
**Action:** When creating forms in WinForms, always map the text of the associated visual label to 'AccessibleName' and utilize 'PlaceholderText' for input fields.
