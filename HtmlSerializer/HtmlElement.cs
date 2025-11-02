using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HtmlSerializer
{
    public class HtmlElement
    {
        public string Name { get; set; } = string.Empty;   // tag name e.g. div
        public string Id { get; set; } = string.Empty;
        public Dictionary<string, string> Attributes { get; } = new();
        public List<string> Classes { get; } = new();
        public string InnerHtml { get; set; } = string.Empty;

        public HtmlElement? Parent { get; set; }
        public List<HtmlElement> Children { get; } = new();

        public void AddChild(HtmlElement child)
        {
            child.Parent = this;
            Children.Add(child);
        }

        public override string ToString()
        {
            var idPart = string.IsNullOrEmpty(Id) ? "" : $"#{Id}";
            var classes = Classes.Count > 0 ? $".{string.Join('.', Classes)}" : "";
            return $"<{Name}{idPart}{classes}> ({Children.Count} children)";
        }
    }

}
