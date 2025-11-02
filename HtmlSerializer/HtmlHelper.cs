using System;
using System.IO;
using System.Text.Json;

namespace HtmlSerializer
{
    /// <summary>
    /// מחלקת עזר לטעינת רשימות התגיות של HTML מתוך קבצי JSON.
    /// ממומשת בתבנית Singleton כך שתיטען רק פעם אחת.
    /// </summary>
    public sealed class HtmlHelper
    {
        public string[] AllTags { get; private set; } = Array.Empty<string>();
        public string[] VoidTags { get; private set; } = Array.Empty<string>();

        // מימוש Singleton — instance יחיד בכל האפליקציה
        private static readonly Lazy<HtmlHelper> _lazy = new(() => new HtmlHelper());
        public static HtmlHelper Instance => _lazy.Value;

        private HtmlHelper()
        {
            try
            {
                // נאתר את הנתיב לקבצי ה־JSON שממוקמים בתיקיית הפרויקט
                var basePath = AppContext.BaseDirectory;
                var allTagsPath = Path.Combine(basePath, "HtmlTags.json");
                var voidTagsPath = Path.Combine(basePath, "HtmlVoidTags.json");


                if (File.Exists(allTagsPath))
                {
                    var json = File.ReadAllText(allTagsPath);
                    AllTags = JsonSerializer.Deserialize<string[]>(json) ?? Array.Empty<string>();
                }

                if (File.Exists(voidTagsPath))
                {
                    var json = File.ReadAllText(voidTagsPath);
                    VoidTags = JsonSerializer.Deserialize<string[]>(json) ?? Array.Empty<string>();
                }
            }
            catch
            {
                // במקרה של שגיאה – נשאר עם מערכים ריקים
            }
        }

        // בדיקה אם תגית קיימת ברשימת כל התגיות
        public bool IsKnownTag(string tag)
        {
            return !string.IsNullOrEmpty(tag) &&
                   Array.Exists(AllTags, t => t.Equals(tag, StringComparison.OrdinalIgnoreCase));
        }

        // בדיקה אם תגית היא self-closing (לא דורשת תגית סגירה)
        public bool IsVoidTag(string tag)
        {
            return !string.IsNullOrEmpty(tag) &&
                   Array.Exists(VoidTags, t => t.Equals(tag, StringComparison.OrdinalIgnoreCase));
        }
    }
}
