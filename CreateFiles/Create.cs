using System.Text.RegularExpressions;

namespace CreateFiles
{
    internal class Create
    {
        //[GeneratedRegex("^(\\d+(?:-\\d+)?)")]
        private static Regex FileNameRegex() => new Regex("^(\\d+(?:-\\d+)?)");

        internal static void FilesWithContent(string postFolder,string v1, string v2)
        {
            v1 = Path.Combine(postFolder, v1);
            v2 = Path.Combine(postFolder, v2);

            string[] readedLinesFilesList = File.ReadAllLines(v1);
            string readedLinesFileContent = File.ReadAllText(v2);

            foreach (string line in readedLinesFilesList)
            {
                // Assign the match result to a variable to avoid CS0201
                string matchValue = FileNameRegex().Match(line).Groups[1].Value;

                string safeFileName = string.Concat(
    line.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)
);
                safeFileName = string.Format("csharp-spec-p1/csharp-spec-p1-{0}.{1}", safeFileName, ".md");

                File.WriteAllText(safeFileName, 
                    string.Format(readedLinesFileContent,
                    matchValue,
                    line,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    ));
                Console.WriteLine(line);
            }
        }
    }
}