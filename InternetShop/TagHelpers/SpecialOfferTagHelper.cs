using Microsoft.AspNetCore.Razor.TagHelpers;

namespace InternetShop.TagHelpers
{
    [HtmlTargetElement("special-offer")]
    public class SpecialOfferTagHelper : TagHelper
    {
        public string Title { get; set; } = "Специальное предложение!";
        public string Description { get; set; } = "";
        public string ButtonText { get; set; } = "Перейти к покупкам";
        public string ButtonUrl { get; set; } = "/Home/Products";

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = null;
            output.Content.AppendHtml($@"
                <div class='row mt-4'>
                    <div class='col-12'>
                        <div class='card'>
                            <div class='card-header bg-success text-white'>
                                {Title}
                            </div>
                            <div class='card-body'>
                                <h5 class='card-title'>
                                    {Description}
                                </h5>
                                <a href='{ButtonUrl}' class='btn btn-primary'>{ButtonText}</a>
                            </div>
                        </div>
                    </div>
                </div>
            ");
        }
    }
}