using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace MusicPortal.TagHelpers
{
    [HtmlTargetElement("sort-link")]
    public class SortLinkTagHelper : TagHelper
    {
        private readonly IUrlHelperFactory _urlHelperFactory;

        public SortLinkTagHelper(IUrlHelperFactory urlHelperFactory)
        {
            _urlHelperFactory = urlHelperFactory;
        }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public string Action { get; set; } = string.Empty;
        public string Sort { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public int? GenreId { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var urlHelper = _urlHelperFactory.GetUrlHelper(ViewContext);

            output.TagName = "a";
            output.Attributes.SetAttribute("class","btn btn-outline-secondary me-1");
            output.Attributes.SetAttribute("href", urlHelper.Action(Action, new
            {
                sort = Sort,
                genreId = GenreId
            }));

        }
    }
}

