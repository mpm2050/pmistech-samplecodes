namespace OrganiseBlogFiles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            string sourceDirectory = @"D:\MPM-2026\blogs\PMisTECH\content\posts\dot_net_all";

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
