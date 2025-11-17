namespace Md2Html
{
    class Program
    {
        static void Main()
        {
            var parser = new MarkdownParser();
            TestRunner.RunTests(parser.Convert);
        }
    }
}
