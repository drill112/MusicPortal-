using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using MusicPortal.ViewModels;

namespace MusicPortal.TagHelpers
{
    [HtmlTargetElement("pagination")]
    public class PaginationTagHelper : TagHelper
    {
        private readonly IUrlHelperFactory _urlHelperFactory;

        public PaginationTagHelper(IUrlHelperFactory urlHelperFactory)
        {
            _urlHelperFactory = urlHelperFactory;
        }

        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = null!;

        public PagedResult<object> Model { get; set; } = null!;
        public string Action { get; set; } = string.Empty;
        public string? Sort { get; set; }
        public int? GenreId { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var urlHelper = _urlHelperFactory.GetUrlHelper(ViewContext);

            output.TagName = "nav";
            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination justify-content-center");

            void AddPage(int page, string text, bool active = false)
            {
                var li = new TagBuilder("li");
                li.AddCssClass("page-item");
                if (active) li.AddCssClass("active");

                var a = new TagBuilder("a");
                a.AddCssClass("page-link");
                a.InnerHtml.Append(text);
                a.Attributes["href"] = urlHelper.Action(Action, new
                {
                    page,
                    sort = Sort,
                    genreId = GenreId
                });

                li.InnerHtml.AppendHtml(a);
                ul.InnerHtml.AppendHtml(li);
            }

            if (Model.PageNumber > 1)
                AddPage(Model.PageNumber - 1, "←");

            for (int i = 1; i <= Model.TotalPages; i++)
                AddPage(i, i.ToString(), i == Model.PageNumber);

            if (Model.PageNumber < Model.TotalPages)
                AddPage(Model.PageNumber + 1, "→");

            output.Content.AppendHtml(ul);
        }
    }
}

