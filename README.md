This project implements a method `OldPhonePad` that converts sequences of key presses into text, simulating the behavior of old mobile phones:

- Each number (2–9) maps to multiple letters.
- Pressing a number multiple times cycles through its letters.
- A pause (space) allows typing multiple letters from the same key in sequence.
- `*` acts as a backspace.
- `#` signals the end of the input.

---

## Keypad Mapping

| Key | Letters |
| --- | ------- |
| 2   | ABC     |
| 3   | DEF     |
| 4   | GHI     |
| 5   | JKL     |
| 6   | MNO     |
| 7   | PQRS    |
| 8   | TUV     |
| 9   | WXYZ    |

Special keys:

- `*` → Backspace (delete last character)
- `#` → Send (end of input)
- `" "` → Pause (needed to type two letters from the same button in sequence)

---

## Features

- Handles repeated key presses and cycles letters correctly.
- Supports backspace functionality with `*`.
- Supports input pauses with spaces.
- Returns the final string when `#` is encountered.
- Efficiently uses `StringBuilder` for memory-friendly concatenation.
- Separates concerns with a `MapToLetter` helper method.

---

## Examples

```csharp
OldPhonePad("33#");                 // Output: "E"
OldPhonePad("227*#");               // Output: "B"
OldPhonePad("4433555 555666#");     // Output: "HELLO"
OldPhonePad("8 88777444666*664#");  // Output: "???"
```
