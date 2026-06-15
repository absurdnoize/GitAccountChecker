## 2024-05-18 - WinForms Text Input Accessibility
**Learning:** WinForms TextBoxes generated dynamically (like in `AccountEditDialog`) lack semantic connection to their adjacent descriptive labels, hindering screen-reader navigation. Furthermore, without placeholders, formatting expectations for fields like 'Email' or 'Name' aren't immediately clear.
**Action:** When dynamically constructing input forms in WinForms, pass placeholder text as an argument and map the visible label string to the `TextBox.AccessibleName` property alongside setting `TextBox.PlaceholderText`.
