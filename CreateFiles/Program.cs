namespace CreateFiles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //string postFolder = "csharp-spec-p1";
            //Create.FilesWithContent(postFolder,"FilesList.txt", "FileContent.txt");
            Create.FilesWithContentV2("dot-net","FilesList.txt", "FileContent.txt");
        }
    }
}
