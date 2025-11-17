namespace Md2Html.MdRules
{
    class BoldRule : IMarkdownRule
    {
        public string Apply(string text)
        {
            text = ReplaceFirst(text, "**", "<strong>");
            text = ReplaceFirst(text, "**", "</strong>");
            return text;
        }

        private string ReplaceFirst(string text, string search, string replace)
        {
            int pos = text.IndexOf(search);
            if (pos < 0) return text;
            return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
        }
    }
}