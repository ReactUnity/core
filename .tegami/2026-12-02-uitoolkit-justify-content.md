---
packages:
  upm:com.reactunity.core:
    type: patch
  npm:@reactunity/renderer:
    type: patch
---

### `justify-content` works on UIToolkit again

Since 0.24.0, every `justify-content` value on UIToolkit landed one step off: `center` laid out as
`flex-end`, `end` and `flex-end` as `space-between`, and so on. Yoga's upgrade added an `Auto` member
at the front of its justify enum, and UIToolkit was casting that enum to its own `Justify` by number.
The two are now matched by name. UGUI was not affected.
