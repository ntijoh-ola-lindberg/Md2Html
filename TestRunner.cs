using System.Text.Json;

class TestRunner
{
    public static void RunTests(Func<string, string> convertMarkdown)
    {
        var tests = JsonSerializer.Deserialize<List<Test>>(File.ReadAllText("tests-commonmark-specs.json"));
        int passed = 0;

        foreach (var test in tests!)
        {
            var output = convertMarkdown(test.markdown);

            if (output == test.html)
            {
                Console.WriteLine($"✅ PASS: {test.markdown}");
                passed++;
            }
            else
            {
                Console.WriteLine($"❌ FAIL: {test.markdown.Trim()}\n");
                Console.WriteLine($"   Expected: {test.html.Trim()}");
                Console.WriteLine($"   Got:      {output.Trim()}\n");
            }
            Console.WriteLine($"- - - - - - - - - - - - - - - - - - - - - - - -\n");
        }

        Console.WriteLine($"📊 SUMMARY: {passed} / {tests!.Count} tests passed\n");
    }

    record Test(string markdown, string html);
}