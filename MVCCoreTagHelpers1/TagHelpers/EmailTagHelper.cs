using Microsoft.AspNetCore.Razor.TagHelpers;
namespace MVCCoreTagHelpers1.TagHelpers
{
    public class EmailTagHelper:TagHelper
    {
        public string MailTo { get; set; }
        public string DomainName { get; set; }
        public string TargetAddress { get; set; }
        public string InnerText { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "a";
            string Address="";
            if (!String.IsNullOrEmpty(TargetAddress))
                Address = $"mailto:{TargetAddress}";
            else
                Address = $"mailto:{MailTo}@{DomainName}";
            output.Attributes.SetAttribute("href", Address);

            if (!String.IsNullOrEmpty(InnerText))
                output.Content.SetContent(InnerText);
            else if (!String.IsNullOrEmpty(TargetAddress))
                output.Content.SetContent(TargetAddress);
            else
                output.Content.SetContent($"{MailTo}@{DomainName}");
        }

    }
}
