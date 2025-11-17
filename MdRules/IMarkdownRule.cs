using Md2Html;

namespace Md2Html.MdRules
{
    interface IMarkdownRule {
        string Apply(string text);
    }
}