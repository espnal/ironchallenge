using System;
using System.Collections.Generic;
using System.Text;

public static class KeyPadConvert
{
    public static string OldPhonePad(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";

        // I’m using a Dictionary because I need a fast way to map
        // each digit (2–9) to its possible letters.
        // Example: 2 -> "ABC", 3 -> "DEF".
        // A dictionary gives O(1) access instead of writing many if/else.
        var keypad = new Dictionary<char, string>
        {
            { '2', "ABC" },
            { '3', "DEF" },
            { '4', "GHI" },
            { '5', "JKL" },
            { '6', "MNO" },
            { '7', "PQRS" },
            { '8', "TUV" },
            { '9', "WXYZ" }
        };

        // I use StringBuilder for the final result because strings in C#
        // are immutable. Concatenating in a loop would create many copies,
        // so StringBuilder is more efficient for building the output.
        var result = new StringBuilder();

        // I also use another StringBuilder called "current"
        // to store a sequence of repeated key presses
        // before I decide which letter it represents.
        var current = new StringBuilder();

        // Go through each character of the input ("4433555 555666#")
        foreach (char c in input)
        {
            if (c == '#')
            {
                // '#' means "send".
                // If something is still in current, convert it and append it.
                if (current.Length > 0)
                {
                    result.Append(MapToLetter(current.ToString(), keypad));
                }
                // End input here
                break;
            }
            else if (c == '*')
            {
                // '*' works like backspace.
                // If I’m typing a sequence, just clear it.
                if (current.Length > 0)
                {
                    current.Clear();
                }
                // If nothing in current, remove the last letter from the result.
                else if (result.Length > 0)
                {
                    result.Remove(result.Length - 1, 1);
                }
            }
            else if (c == ' ')
            {
                // Space means "pause".
                // Finish the current sequence and convert it to a letter.
                if (current.Length > 0)
                {
                    result.Append(MapToLetter(current.ToString(), keypad));
                    current.Clear();
                }
            }
            else if (Char.IsDigit(c))
            {
                // If the digit is different from the current one,
                // commit the current sequence and start a new one.
                if (current.Length > 0 && current[0] != c)
                {
                    result.Append(MapToLetter(current.ToString(), keypad));
                    current.Clear();
                }
                // Add this digit to the sequence (e.g. "22" or "777").
                current.Append(c);
            }
        }

        // Return the final text message.
        return result.ToString();
    }

    // Helper method: takes a sequence of key presses (like "22" or "7777")
    // and converts it into the correct letter using the keypad dictionary.
    private static char MapToLetter(string sequence, Dictionary<char, string> keypad)
    {
        char key = sequence[0]; // Example: '2'
        if (!keypad.ContainsKey(key)) return '?'; // If not found, return placeholder

        string letters = keypad[key]; // Example: "ABC"
        // The index depends on how many times the key was pressed.
        // "2" (len=1) -> index 0 -> 'A'
        // "22" (len=2) -> index 1 -> 'B'
        // Use modulo (%) to cycle around if pressed too many times.
        int index = (sequence.Length - 1) % letters.Length;

        return letters[index];
    }
}
