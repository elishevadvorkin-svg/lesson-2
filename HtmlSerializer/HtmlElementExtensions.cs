using System;
using System.Collections.Generic;
using System.Linq;

namespace HtmlSerializer
{
    /// <summary>
    /// פונקציות הרחבה לעבודה עם HtmlElement:
    ///  - Descendants() – מחזירה את כל הצאצאים של אלמנט
    ///  - Ancestors() – מחזירה את כל האבות שלו
    ///  - FindBySelector() – חיפוש לפי CSS Selector
    /// </summary>
    public static class HtmlElementExtensions
    {
        /// <summary>
        /// ריצה על כל הצאצאים של האלמנט (מכל הדורות)
        /// בצורה איטרטיבית כדי למנוע StackOverflow.
        /// </summary>
        public static IEnumerable<HtmlElement> Descendants(this HtmlElement element)
        {
            if (element == null)
                yield break;

            var queue = new Queue<HtmlElement>();
            queue.Enqueue(element);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                foreach (var child in current.Children)
                {
                    yield return child;
                    queue.Enqueue(child);
                }
            }
        }

        /// <summary>
        /// ריצה על כל האבות של האלמנט (מכל הדורות למעלה)
        /// </summary>
        public static IEnumerable<HtmlElement> Ancestors(this HtmlElement element)
        {
            var current = element.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

        /// <summary>
        /// חיפוש אלמנטים בעץ לפי Selector היררכי.
        /// </summary>
        public static List<HtmlElement> FindBySelector(this HtmlElement root, Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            SearchRecursive(root, selector, results);
            return results.ToList();
        }

        private static void SearchRecursive(HtmlElement current, Selector selector, HashSet<HtmlElement> results)
        {
            if (current == null || selector == null)
                return;

            // כל הצאצאים של הנוכחי (כולל דורות עמוקים)
            var descendants = current.Descendants();

            // סינון לפי תנאי הסלקטור הנוכחי
            var matched = descendants.Where(el => MatchesSelector(el, selector)).ToList();

            if (selector.Child == null)
            {
                foreach (var el in matched)
                    results.Add(el);
            }
            else
            {
                // ריקורסיה על הבן של הסלקטור
                foreach (var el in matched)
                    SearchRecursive(el, selector.Child, results);
            }
        }

        private static bool MatchesSelector(HtmlElement el, Selector selector)
        {
            if (!string.IsNullOrEmpty(selector.TagName) &&
                !string.Equals(el.Name, selector.TagName, StringComparison.OrdinalIgnoreCase))
                return false;

            if (!string.IsNullOrEmpty(selector.Id) &&
                !string.Equals(el.Id, selector.Id, StringComparison.OrdinalIgnoreCase))
                return false;

            if (selector.Classes.Any() &&
                !selector.Classes.All(c => el.Classes.Contains(c)))
                return false;

            return true;
        }
    }
}
