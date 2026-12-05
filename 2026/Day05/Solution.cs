namespace AdventOfCode.Y2026.Day05;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Text;

[ProblemName("Rhythmic Factory")]
class Solution : Solver {

    enum ButtonTypes
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }
    
    record Button(
        ButtonTypes Type,
        int Number = 0,
        string Digits = "",
        string Replacement = "");

    /// <summary>
    /// Total number of values reachable in three presses.
    /// </summary>
    public object PartOne(string input) {
        List<Button> buttons = Parse(input);

        HashSet<int> result = FindAllValues(
            buttons,
            maxPresses: 3);

        return result.Sum(x => x);
    }

    /// <summary>
    /// Total number of values reachable with any number of presses, bound to up to 4 digits.
    /// </summary>
    public object PartTwo(string input) {
        List<Button> buttons = Parse(input);

        HashSet<int> result = FindAllValues(
            buttons,
            maxDisplayValue: 9999);

        return result.Sum(x => x);
    }
    
    private static List<Button> Parse(string input) {
        return Regex.Matches(input, @"\[([^\]]+)\]")
            .Select(match => ParseButton(match.Groups[1].Value.Trim()))
            .ToList();
    }

    /// <summary>
    /// Parses a single button label (the text between the brackets).
    /// </summary>
    private static Button ParseButton(string label) {
        if (label == "oct")  return new Button(ButtonTypes.Octal);
        if (label == "bksp") return new Button(ButtonTypes.Backspace);

        if (label.StartsWith('*')) {
            return new Button(ButtonTypes.Multiply, Number: int.Parse(label[1..]));
        }
        if (label.StartsWith('/')) {
            return new Button(ButtonTypes.Divide, Number: int.Parse(label[1..]));
        }

        int arrowIndex = label.IndexOf("->", StringComparison.Ordinal);
        if (arrowIndex >= 0) {
            return new Button(
                ButtonTypes.Replace,
                Digits: label[..arrowIndex],
                Replacement: label[(arrowIndex + 2)..]);
        }

        // Anything else is a plain number button that appends its digits.
        return new Button(ButtonTypes.Append, Digits: label);
    }

    /// <summary>
    /// Breadth-first search over display values, starting from 0.
    /// </summary>
    private static HashSet<int> FindAllValues(
        IReadOnlyList<Button> buttons,
        int maxPresses = int.MaxValue,
        int? maxDisplayValue = null) 
    {
        HashSet<int> hits = new() { 0 };
        List<int> current = new() { 0 };

        for (int p = 0; p < maxPresses && current.Count > 0; p++) 
        {
            List<int> next = new();

            foreach (int currentValue in current) 
            {
                foreach (Button button in buttons) 
                {
                    int? result = PressButton(button, currentValue);

                    if (result is null || 
                        result > maxDisplayValue)
                        continue;

                    // If the result is not already hit add to the next set
                    if (hits.Add(result.Value)) 
                        next.Add(result.Value);
                }
            }

            current = next;
        }

        return hits;
    }

    #region --- Button Behaviours ---

    /// <summary>
    /// Applies one button press to the displayed value.
    /// Returns null if the button cannot be applied (e.g. division by zero).
    /// </summary>
    static int? PressButton(Button button, int displayedValue) {
        return button.Type switch {
            ButtonTypes.Append => AppendDigits(displayedValue, button.Digits),
            ButtonTypes.Multiply => displayedValue * button.Number,
            ButtonTypes.Divide => button.Number == 0 ? null : displayedValue / button.Number,
            ButtonTypes.Replace => ReplaceDigits(displayedValue, button.Digits, button.Replacement),
            ButtonTypes.Octal => ToOctalDigits(displayedValue),
            ButtonTypes.Backspace => RemoveLastDigit(displayedValue),
            _ => throw new ArgumentOutOfRangeException(nameof(button), button.Type, "Unknown button")
        };
    }
    
    private static int AppendDigits(int displayedValue, string digitsToAppend) {
        return displayedValue == 0
            ? int.Parse(digitsToAppend)
            : int.Parse(displayedValue + digitsToAppend);
    }

    private static int ReplaceDigits(int displayedValue, string target, string replacement) {
        string replaced = displayedValue.ToString().Replace(target, replacement);
        return replaced.Length == 0 ? 0 : int.Parse(replaced);
    }

    /// <summary>
    /// Returns the base-8 representation of the input number.
    /// </summary>
    private static int ToOctalDigits(int value) {
        if (value == 0) return 0;

        StringBuilder octalDigits = new();
        int remaining = value;
        while (remaining > 0) {
            octalDigits.Insert(0, (char)('0' + remaining % 8));
            remaining /= 8;
        }
        return int.Parse(octalDigits.ToString());
    }

    private static int RemoveLastDigit(int value) {
        string digits = value.ToString();
        return digits.Length <= 1 ? 0 : int.Parse(digits[..^1]);
    }
    
    #endregion
}