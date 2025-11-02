using System;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var serializer = new HtmlSerializer();
            var root = await serializer.LoadAndParseAsync("https://booking.com");

            var selector = Selector.Parse("div");
            var elements = root.FindBySelector(selector);

            Console.WriteLine($"נמצאו {elements.Count} אלמנטים מסוג <div>");
            foreach (var el in elements.Take(5))
                Console.WriteLine(el);
        }
    }
}
