class Program
{
    static void Main()
    {
        TestRunner.RunTests(ConvertMarkdown);
    }

    // 🧩 Students edit this method
    static string ConvertMarkdown(string md)
    {
        string html = md;

        // Example conversions to start with
        if (html.StartsWith("## "))
            html = "<h2>" + html.Substring(3) + "</h2>";
        else if (html.StartsWith("# "))
            html = "<h1>" + html.Substring(2) + "</h1>";

        html = ReplaceFirst(html, "**", "<strong>");
        html = ReplaceFirst(html, "**", "</strong>");
        html = ReplaceFirst(html, "_", "<em>");
        html = ReplaceFirst(html, "_", "</em>");

        return html;
    }

    static string ReplaceFirst(string text, string search, string replace)
{
    int pos = text.IndexOf(search);
    if (pos < 0)
        return text;
    return text.Substring(0, pos) + replace + text.Substring(pos + search.Length);
}
}