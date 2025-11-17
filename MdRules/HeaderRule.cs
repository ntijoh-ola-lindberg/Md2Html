namespace Md2Html.MdRules
{
    class HeaderRule : IMarkdownRule
    {
        public string Apply(string text)
        {
            if (text.StartsWith("## "))
                return "<h2>" + text.Substring(3) + "</h2>";
            if (text.StartsWith("# "))
                return "<h1>" + text.Substring(2) + "</h1>";
            return text;
        }
    }
}