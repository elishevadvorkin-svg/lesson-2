using System;
using System.Collections.Generic;
using System.Linq;

namespace HtmlSerializer
{
    /// <summary>
    /// מייצג סלקטור של CSS (למשל: div#main.content)
    /// כולל תמיכה בהיררכיה בין סלקטורים (Parent/Child)
    /// </summary>
    public class Selector
    {
        public string? TagName { get; set; }
        public string? Id { get; set; }
        public List<string> Classes { get; set; } = new();

        public Selector? Parent { get; set; }
        public Selector? Child { get; set; }

        /// <summary>
        /// פונקציה סטטית הממירה מחרוזת שאילתה לאובייקט Selector היררכי.
        /// לדוגמה:
        /// "div #main .content"
        /// </summary>
        public static Selector Parse(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentException("Query cannot be empty.", nameof(query));

            var parts = query.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector? root = null;
            Selector? current = null;

            foreach (var part in parts)
            {
                var selector = ParseSingle(part);

                if (root == null)
                {
                    root = selector;
                    current = root;
                }
                else
                {
                    current!.Child = selector;
                    selector.Parent = current;
                    current = selector;
                }
            }

            return root!;
        }

        /// <summary>
        /// ממיר חלק יחיד של selector (ללא רווחים) כמו: div#main.content
        /// לאובייקט Selector אחד.
        /// </summary>
        private static Selector ParseSingle(string part)
        {
            var selector = new Selector();
            var current = "";
            var mode = 't'; // t = tag, # = id, . = class

            foreach (var ch in part)
            {
                if (ch == '#')
                {
                    AddCurrent(selector, mode, current);
                    mode = '#';
                    current = "";
                }
                else if (ch == '.')
                {
                    AddCurrent(selector, mode, current);
                    mode = '.';
                    current = "";
                }
                else
                {
                    current += ch;
                }
            }
            AddCurrent(selector, mode, current);

            return selector;
        }

        private static void AddCurrent(Selector sel, char mode, string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            switch (mode)
            {
                case 't':
                    // בדיקה אם זה שם תגית חוקית
                    if (HtmlHelper.Instance.IsKnownTag(text))
                        sel.TagName = text.ToLower();
                    break;

                case '#':
                    sel.Id = text;
                    break;

                case '.':
                    sel.Classes.Add(text);
                    break;
            }
        }

        public override string ToString()
        {
            var tag = TagName ?? "*";
            var id = string.IsNullOrEmpty(Id) ? "" : $"#{Id}";
            var cls = Classes.Count > 0 ? "." + string.Join('.', Classes) : "";
            return $"{tag}{id}{cls}";
        }
    }
}

