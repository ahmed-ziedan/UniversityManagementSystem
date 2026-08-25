using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace UniversityManagementSystem.Extensions
{
    public static class HtmlHelperExtensions
    {
        // variant: "success" | "danger" | "warning" | "muted"
        public static IHtmlContent Stamp(this IHtmlHelper html, string text, string variant)
        {
            var cssClass = variant switch
            {
                "success" => "stamp-success",
                "danger" => "stamp-danger",
                "warning" => "stamp-warning",
                _ => "stamp-muted"
            };

            return new HtmlString($"<span class=\"stamp {cssClass}\">{text}</span>");
        }
    }
}