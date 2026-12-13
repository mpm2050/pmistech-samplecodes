namespace CreateFiles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //string postFolder = "csharp-spec-p1";
            //Create.FilesWithContent(postFolder,"FilesList.txt", "FileContent.txt");
            //Create.FilesWithContentV2("dot-net","FilesList.txt", "FileContent.txt");
            Create.FilesWithContentV2("rabbitmq", "FilesList.txt", "FileContent.txt");
            OrganiseFiles("rabbitmq");
        }

        static void OrganiseFiles(string sourceDirectory)
        {
            Console.WriteLine("Hello, World!");


             sourceDirectory = @"rabbitmq";

            foreach (string sourceFile in Directory.EnumerateFiles(sourceDirectory, "*.md"))
            {
                string fileName = Path.GetFileName(sourceFile);
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                string[] nameParts = fileNameWithoutExtension.Split('-');

                if (nameParts.Length < 3)
                {
                    continue;
                }

                string subDirectoryName = $"{nameParts[0]}-{nameParts[1]}";
                string subDirectoryPath = Path.Combine(sourceDirectory, subDirectoryName);

                Directory.CreateDirectory(subDirectoryPath);

                string destinationFile = Path.Combine(subDirectoryPath, fileName);

                if (!File.Exists(destinationFile))
                {
                    File.Move(sourceFile, destinationFile);
                    Console.WriteLine($"Moved: {fileName} -> {subDirectoryName}");
                }
            }
        }
    }
}
