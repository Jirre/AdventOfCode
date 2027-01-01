using System;

namespace Shared.Parsing;

public static class StringExtensions
{
    private static readonly string[] LINE_SEPARATOR = new[] {"\r\n", "\n"};

    public static string[] Lines(this string input) =>
        input.Split(LINE_SEPARATOR, StringSplitOptions.RemoveEmptyEntries);
}
