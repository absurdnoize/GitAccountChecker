## 2024-06-18 - Accessible TextBoxes
**Learning:** TextBoxes that lack explicit focus indicators and rely on adjacent visual Labels are not screen-reader friendly without `AccessibleName`. Using `PlaceholderText` alongside it provides a necessary hint without relying solely on external labels.
**Action:** When adding TextBoxes to standard Form layouts, always assign `AccessibleName` using the associated Label string and utilize `PlaceholderText` to demonstrate expected input format.
