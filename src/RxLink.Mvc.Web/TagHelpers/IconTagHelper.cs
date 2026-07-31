using Microsoft.AspNetCore.Razor.TagHelpers;
using RxLink.Mvc.Web.Services;

namespace RxLink.Mvc.Web.TagHelpers;

/// <summary>
/// &lt;icon name="home" class="h-5 w-5" /&gt; — renderiza un ícono de Tabler en línea (ver IconRegistry).
/// </summary>
[HtmlTargetElement("icon")]
public sealed class IconTagHelper : TagHelper
{
    [HtmlAttributeName("name")]
    public string Name { get; set; } = IconRegistry.FallbackIcon;

    [HtmlAttributeName("size")]
    public int Size { get; set; } = 20;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "svg";
        output.TagMode = TagMode.StartTagAndEndTag;

        output.Attributes.SetAttribute("xmlns", "http://www.w3.org/2000/svg");
        output.Attributes.SetAttribute("viewBox", "0 0 24 24");
        output.Attributes.SetAttribute("width", Size);
        output.Attributes.SetAttribute("height", Size);
        output.Attributes.SetAttribute("aria-hidden", "true");

        var body = IconRegistry.Icons.TryGetValue(Name, out var svg)
            ? svg
            : IconRegistry.Icons[IconRegistry.FallbackIcon];

        output.Content.SetHtmlContent(body);
    }
}
