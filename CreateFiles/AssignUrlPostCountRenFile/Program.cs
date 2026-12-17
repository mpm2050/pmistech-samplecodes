using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AssignUrlPostCountRenFile
{
    internal class Program
    {
        private static void RenameFileEqUrlCount(
             string parentFolder,
             int defaultCount)
        {
            var regex = new Regex(
                """
                ^\s*url\s*:\s*"?(?<url>[^"\r\n]+)"?\s*$
                """,
                RegexOptions.Multiline | RegexOptions.CultureInvariant);

            foreach (var filePath in Directory.GetFiles(parentFolder, "*.md"))
            {
                var fileContent = File.ReadAllText(filePath);
                var match = regex.Match(fileContent);

                if (!match.Success)
                {
                    continue;
                }

                var url = match.Groups["url"].Value.Trim('/');
                
                string result = defaultCount.ToString("D4");
                var newFileName = $"uncat-p1-{result}.md";
                var urlContent = $"uncat-p1-{result}";
                var newfileContent = fileContent.Replace(url, urlContent);
                var newFilePath = Path.Combine(parentFolder,"uncat-p01", newFileName);

                if (string.Equals(filePath, newFilePath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (File.Exists(newFilePath))
                {
                    Console.WriteLine($"Skipped: {newFileName} already exists.");
                    continue;
                }

                //File.Move(filePath, newFilePath);
                File.WriteAllText($"{newFilePath}", newfileContent);

                Console.WriteLine($"Renamed: {Path.GetFileName(filePath)}");
                Console.WriteLine($"To: {newFileName}");

                defaultCount++;
            }
        }

        private static void Main(string[] args)
        {
            RenameFileEqUrlCount(
               @"D:\MPM-2026\blogs\PMmeBlog\content\posts\Uncategory",
               1);
        }
    }
}
