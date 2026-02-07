using System.Text.RegularExpressions;

namespace SILED.API.Extensions;

public static class StringExtensions
{
    public static string ToSnakeCase(this string str)
    {
        if (string.IsNullOrEmpty(str)) return str;

        // 1. Вставляет '_' перед заглавными буквами
        // 2. Делает всю строку строчной
        return Regex.Replace(str, @"(\w)([A-Z])", "$1_$2")
            .ToLower();
    }
}