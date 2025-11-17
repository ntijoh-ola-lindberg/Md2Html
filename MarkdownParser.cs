using Md2Html.MdRules;

namespace Md2Html
{
    class MarkdownParser
    {
        private readonly List<IMarkdownRule> _rules;

        public MarkdownParser()
        {
            _rules = new List<IMarkdownRule>
            {
                new HeaderRule(),
                new BoldRule(),
                new ItalicRule()
                
            };
        } 

        public string Convert(string markdown)
        {
            string result = markdown;
            foreach (var rule in _rules)
            {
                result = rule.Apply(result);
            }
            return result;
        }
    }
}