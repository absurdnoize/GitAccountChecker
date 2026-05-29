## 2024-10-24 - WinForms AccessibleNames
**Learning:** WinForms TextBoxes lack native `aria-label` equivalents unless explicitly assigned via the `AccessibleName` property, meaning screen readers may skip associated adjacent label controls by default.
**Action:** When adding or modifying TextBoxes in WinForms dialogs, always populate `AccessibleName` (usually mirroring the visible label text) and utilize `PlaceholderText` for input formatting hints.
