using System.Text.RegularExpressions;

namespace CreateFiles
{
    internal class Create
    {
        //var folder_name = "csharp-spec-p1";
        //var folder_name = "dot-net";

        private static Regex FileNameRegex() => new Regex("^(\\d+(?:-\\d+)?)");



        internal static void FilesWithContentV2(string postFolder, string v1, string v2)
        {
            ///
            ///01-000000 Introduction
            //01-010000 Hello world
            //01-020000 Program structure
            v1 = Path.Combine(postFolder, v1);
            v2 = Path.Combine(postFolder, v2);

            string[] readedLinesFilesList = File.ReadAllLines(v1);
            string readedLinesFileContent = File.ReadAllText(v2);

            foreach (string line in readedLinesFilesList)
            {
                // Assign the match result to a variable to avoid CS0201
                string[] matchValue = line.Split("\t");

                string url = matchValue[0].Trim();
                //string title = "Dot Net " + matchValue[1].Trim();
                string title = matchValue[1].Trim();
                string subtitle = string.Empty;

                if (matchValue.Length > 2)
                {
                    subtitle = matchValue[2].Trim();
                }


                Match match = Regex.Match(url, @"^.*-(\d+)$");

                if (match.Success)
                {
                    var postcountNumber = match.Groups[1].Value;

                    string safeFileName = string.Concat(
                    (url + "-" + subtitle).Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)
                    );


                    safeFileName = string.Format(postFolder + "/{0}.{1}", safeFileName, "md");

                    File.WriteAllText(safeFileName,
                        string.Format(readedLinesFileContent,
                        url,
                        title, postcountNumber + ": " + subtitle,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                        ));
                    Console.WriteLine(line);
                }
            }
        }
        internal static void FilesWithContent(string postFolder, string v1, string v2)
        {
            ///
            ///01-000000 Introduction
            //01-010000 Hello world
            //01-020000 Program structure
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
                safeFileName = string.Format(postFolder + "/csharp-spec-p1-{0}.{1}", safeFileName, "md");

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