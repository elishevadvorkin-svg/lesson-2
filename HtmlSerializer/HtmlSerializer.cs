using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    /// <summary>
    /// אחראי על הורדת HTML מכתובת אינטרנט,
    /// פירוק התוכן לפי תגיות,
    /// ובנייה של עץ HtmlElement.
    /// </summary>
    public class HtmlSerializer
    {
        private static readonly HttpClient _httpClient = new(); // שימוש חוזר ב-HttpClient

        /// <summary>
        /// טוען דף אינטרנט לפי כתובת ומחזיר את תוכן ה-HTML כמחרוזת.
        /// </summary>
        public async Task<string> LoadAsync(string url)
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        /// <summary>
        /// מפרק מחרוזת HTML לרשימת "טוקנים" של תגיות וטקסט.
        /// </summary>
        private List<string> Tokenize(string html)
        {
            var tokens = new List<string>();
            var tagRegex = new Regex("<[^>]*>", RegexOptions.Singleline);
            int lastIndex = 0;

            foreach (Match m in tagRegex.Matches(html))
            {
                // טקסט בין תגיות
                if (m.Index > lastIndex)
                {
                    var text = html.Substring(lastIndex, m.Index - lastIndex).Trim();
                    if (!string.IsNullOrEmpty(text))
                        tokens.Add(text);
                }

                // תגית עצמה
                var tag = m.Value.Trim();
                if (tag.Length >= 2)
                    tokens.Add(tag.Substring(1, tag.Length - 2).Trim());

                lastIndex = m.Index + m.Length;
            }

            // טקסט אחרי התגית האחרונה
            if (lastIndex < html.Length)
            {
                var rest = html.Substring(lastIndex).Trim();
                if (!string.IsNullOrEmpty(rest))
                    tokens.Add(rest);
            }

            return tokens;
        }

        // Regex לחילוץ Attributes
        private static readonly Regex _attrRegex =
            new(@"([^\s=]+)(?:\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s"">]+)))?",
                RegexOptions.Compiled);

        private Dictionary<string, string> ParseAttributes(string attrsText)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in _attrRegex.Matches(attrsText))
            {
                var name = m.Groups[1].Value;
                string value = "";
                if (m.Groups[2].Success) value = m.Groups[2].Value;
                else if (m.Groups[3].Success) value = m.Groups[3].Value;
                else if (m.Groups[4].Success) value = m.Groups[4].Value;
                dict[name] = value;
            }
            return dict;
        }

        /// <summary>
        /// ממיר HTML לעץ HtmlElement.
        /// </summary>
        public HtmlElement Parse(string html)
        {
            var tokens = Tokenize(html);
            var root = new HtmlElement { Name = "root" };
            var current = root;

            foreach (var token in tokens)
            {
                if (string.IsNullOrWhiteSpace(token)) continue;

                // תגית סוגרת </div>
                if (token.StartsWith("/"))
                {
                    var tagName = token.Substring(1).Split(' ')[0];
                    var ancestor = current;
                    while (ancestor != null &&
                           !string.Equals(ancestor.Name, tagName, StringComparison.OrdinalIgnoreCase))
                    {
                        ancestor = ancestor.Parent;
                    }

                    if (ancestor?.Parent != null)
                        current = ancestor.Parent;

                    continue;
                }

                // התעלמות מתגיות !DOCTYPE וכדומה
                if (token.StartsWith("!") || token.StartsWith("?"))
                    continue;

                // בדיקה אם זה טקסט פנימי
                var firstWord = token.Split(' ')[0];
                if (!HtmlHelper.Instance.IsKnownTag(firstWord))
                {
                    if (!string.IsNullOrEmpty(current.InnerHtml))
                        current.InnerHtml += " ";
                    current.InnerHtml += token.Trim();
                    continue;
                }

                // תגית פתיחה
                var isSelfClosing = token.EndsWith("/");
                var tokenClean = isSelfClosing ? token[..^1].TrimEnd() : token;

                var parts = tokenClean.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                var tagNameCandidate = parts[0];
                var attrsPart = parts.Length > 1 ? parts[1] : "";

                var el = new HtmlElement { Name = tagNameCandidate };

                // ניתוח Attributes
                if (!string.IsNullOrEmpty(attrsPart))
                {
                    var attrs = ParseAttributes(attrsPart);
                    foreach (var kv in attrs)
                    {
                        el.Attributes[kv.Key] = kv.Value;

                        if (kv.Key.Equals("id", StringComparison.OrdinalIgnoreCase))
                            el.Id = kv.Value;

                        if (kv.Key.Equals("class", StringComparison.OrdinalIgnoreCase))
                        {
                            var classes = kv.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            foreach (var c in classes)
                                el.Classes.Add(c);
                        }
                    }
                }

                // אם תגית סוגרת את עצמה או Void tag
                if (isSelfClosing || HtmlHelper.Instance.IsVoidTag(tagNameCandidate))
                {
                    current.AddChild(el);
                }
                else
                {
                    current.AddChild(el);
                    current = el;
                }
            }

            return root;
        }

        /// <summary>
        /// פונקציה עזר: טוענת HTML מ-URL ובונה עץ אלמנטים.
        /// </summary>
        public async Task<HtmlElement> LoadAndParseAsync(string url)
        {
            var html = await LoadAsync(url);
            return Parse(html);
        }
    }
}

