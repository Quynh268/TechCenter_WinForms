using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions; // Tìm kiếm, lọc, hoặc thay thế chuỗi theo mẫu

namespace TechCenter_main.Utils
{
    public static class StringHelper
    {
        public static string ToCurrency(decimal amount)
        {
            return string.Format(new CultureInfo("vi-VN"), "{0:N0} VND", amount);
        }

        // Xóa tag HTML
        public static string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var result = new StringBuilder(input.Length);
            bool insideTag = false;

            foreach (char c in input)
            {
                if (c == '<') insideTag = true;
                else if (c == '>') insideTag = false;
                else if (!insideTag) result.Append(c);
            }

            return result.ToString().Trim();
        }

        // Viết hoa chữ cái đầu
        public static string ToTitleCase(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return char.ToUpper(input[0]) + input.Substring(1);
        }

        // Giới hạn ký tự hiển thị
        public static string Shorten(string input, int maxLength)
        {
            string clean = StripHtml(input);
            if (clean.Length <= maxLength)
                return clean;
            return clean.Substring(0, maxLength) + "...";
        }

        public static string WrapHtml(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "<p></p>";

            // Nếu đã có tag HTML thì không wrap nữa
            if (text.TrimStart().StartsWith("<"))
                return text;

            return $"<p>{text}</p>";
        }

        public static string RemoveUnicode(string text)
        {
            string normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            return sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
        }


    }
}