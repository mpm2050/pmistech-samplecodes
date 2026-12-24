
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using YamlDotNetSorting.Models;

namespace YamlDotNetSorting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //LoopAllFiles(@"D:\MPM-2026\blogs\PMmeBlog\content\posts\Uncategory\uncat-p01");
            //LoopAllFiles(@"D:\MPM-2026\blogs\PMmeBlog\content\posts\jallikattu-pathakaigal");
            //LoopAllFiles(@"D:\MPM-2026\blogs\PMmeBlog\content\posts\tamilarin_elutchi_2016\tamil_elutchi-part1-ஜல்லிக்கட்டு");
            //LoopAllFiles(@"D:\MPM-2026\blogs\PMmeBlog\content\posts\beckoning_the_devil");
            //LoopAllFiles(@"D:\MPM-2026\blogs\PMmeBlog\content\posts");
            //LoopAllFiles<YAMLModelPMisTech>(@"D:\MPM-2026\blogs\pmistech\content\posts");
            LoopAllFiles<YAMLModelPMsBlog>(@"D:\MPM-2026\blogs\PMmeBlog\content\posts");
        }
        static void LoopAllFiles<T>(string folderFullPath) where T : IYAMLModelBase, new()
        {
            foreach (var FilePath in Directory.GetFiles(folderFullPath,
                "*.md",
                SearchOption.AllDirectories))
            {
                sortedYAML3<T>(FilePath);
                //sortedYAML3<YAMLModelPMsBlog>(FilePath);
                Console.WriteLine($"Processed: {FilePath}");
            }
        }

        static DateTime postDate = new DateTime(2006, 10, 01);

        private static void sortedYAML3<T>(string fileFullPath) where T : IYAMLModelBase, new()
        {
            // Extract YAML front matter and Markdown body
            var content = File.ReadAllText(fileFullPath);
            var parts = content.Split(
                new[] { "---" },
                3,
                StringSplitOptions.None
            );

            if (parts.Length < 3)
                return;

            string yamlContent = parts[1].Trim();
            string markdownContent = parts[2];


            //var yamlContent = ExtractYaml(markdownContent);

            //var deserializer = new DeserializerBuilder().Build();
            var deserializer = new DeserializerBuilder()
                 .IgnoreUnmatchedProperties()
    //.WithNamingConvention(UnderscoredNamingConvention.Instance)  // see height_in_inches in sample yml 
    .Build();
            //var data = deserializer.Deserialize<Dictionary<string, object?>>(yamlContent)
            //    ?? new Dictionary<string, object?>();

            //IYAMLModelBase data = deserializer.Deserialize<YAMLModelPMisTech>(yamlContent)
            //  ?? new YAMLModelPMisTech();
            IYAMLModelBase data = deserializer.Deserialize<T>(yamlContent)
              ?? new T();

            if (data.Description == null || data.Description.Length == 0)
            {
                data.Description = $"இங்கு நாம் {data.Subtitle} பற்றி அறிவோம்";
            }

            data.Date = postDate.ToString("yyyy-MM-dd HH:mm:ss");//2026-12-12 00:59:08

            postDate = postDate.AddHours(87);

            if (data.Tags == null || data.Tags.Count == 0)
            {
                data.Tags = new List<string>();
                data.Tags.Add("NoTags");
            }
            //if (data.draft == null)// || data.draft.Length == 0)
            //{
            //    data.Subtitle = data.Title;
            //}

            if (data.Subtitle == null || data.Subtitle.Length == 0)
            {
                data.Subtitle = data.Title;
            }

            if (data.Categories == null || data.Categories.Count == 0)
            {
                data.Categories = new List<string>();
                data.Chapters.Add("Uncategory");
            }
            else if (data.Chapters == null || data.Chapters.Count == 0)
            {

                data.Chapters = new List<string>();
                foreach (var category in data.Categories)
                {
                    data.Chapters.Add(category);
                    break;
                }
            }
            else if (data.Chapters.Count > 1)
            {
                //Only one chapter avail
                var dataChaptersNew = data.Chapters;
                data.Chapters = new List<string>();
                data.Chapters.Add(dataChaptersNew[0]);


            }

            var serializer = new SerializerBuilder()
                .WithIndentedSequences()
                .Build();
            //var result = serializer.Serialize(data);

            string newYaml = serializer.Serialize(data);

            // Rebuild Markdown
            string newContent =
                "---\r\n" +
                newYaml +
                "---" +
                markdownContent;

            // Replace original file
            File.WriteAllText(fileFullPath, newContent);

            Console.WriteLine(newYaml);
        }

//        private static void sortedYAML2(string fileFullPath)
//        {
//            var markdownContent = File.ReadAllText(fileFullPath);
//            var yamlContent = ExtractYaml(markdownContent);

//            var deserializer = new DeserializerBuilder().Build();
//            var data = deserializer.Deserialize<Dictionary<string, object?>>(yamlContent)
//                ?? new Dictionary<string, object?>();

//            var defaultYamlParams = new Dictionary<string, object?>
//            {
//                ["url"] = string.Empty,
//                ["title"] = string.Empty,
//                ["subtitle"] = string.Empty,
//                ["chapters"] = new List<string>(),
//                ["description"] = string.Empty,
//                ["categories"] = new List<string>(),
//                ["tags"] = new List<string>(),
//                ["date"] = null,
//                ["bannerinline"] = false,
//                ["fmContentType"] = string.Empty
//            };

//            foreach (var defaultParam in defaultYamlParams)
//            {
//                data.TryAdd(defaultParam.Key, defaultParam.Value);
//            }

//            string[] fieldOrder =
//            [
//                "url",
//        "title",
//        "subtitle",
//        "chapters",
//        "description",
//        "categories",
//        "tags",
//        "date",
//        "bannerinline",
//        "fmContentType"
//            ];

//            var sortedData = data
//                .OrderBy(item =>
//                {
//                    var index = Array.IndexOf(fieldOrder, item.Key);
//                    return index < 0 ? int.MaxValue : index;
//                })
//                .ToDictionary(item => item.Key, item => item.Value);

//            var serializer = new SerializerBuilder().Build();
//            var result = serializer.Serialize(sortedData);

//            Console.WriteLine(result);
//        }
//        static void sortedYAML(string fileFullPath)
//        {



//            //            string yaml = @"
//            //chapters:
//            //  - Uncategory
//            //date: 2011-05-28 04:29:52
//            //description:
//            //categories:
//            //  - கட்டுரைகள்
//            //title: Dot NET
//            //subtitle: Introduction
//            //";
//            var yammdContentl = File.ReadAllText(fileFullPath);
//            var yamlContent = ExtractYaml(yammdContentl);



//            // Deserialize
//            var deserializer = new DeserializerBuilder().Build();

//            var data = deserializer.Deserialize<Dictionary<string, object>>(yamlContent);

//            // Define custom order
//            string[] fieldOrder = {
//"url"
//,"title"
//,"subtitle"
//,"chapters"
//,"description"
//,"categories"
//,"tags"
//,"date"
//,"bannerinline"
//,"fmContentType"
//};

//            // Sort fields
//            var sortedData = data
//                .OrderBy(x =>
//                {
//                    int index = Array.IndexOf(fieldOrder, x.Key);
//                    return index < 0 ? int.MaxValue : index;
//                })
//                .ToDictionary(x => x.Key, x => x.Value);

//            // Serialize
//            var serializer = new SerializerBuilder().Build();

//            string result = serializer.Serialize(sortedData);

//            Console.WriteLine(result);
//        }

        private static string ExtractYaml(string markdownContent)
        {
            ArgumentNullException.ThrowIfNull(markdownContent);

            using var reader = new StringReader(markdownContent);

            var firstLine = reader.ReadLine()?.TrimStart('\uFEFF');

            //if (firstLine != "---")
            //{
            //    throw new FormatException(
            //        "The Markdown file must start with YAML front matter delimited by '---'.");
            //}

            var yamlLines = new List<string>();
            string? line;

            while ((line = reader.ReadLine()) is not null)
            {
                if (line is "---" or "...")
                {
                    return string.Join(Environment.NewLine, yamlLines);
                }

                yamlLines.Add(line);
            }

            throw new FormatException(
                "The YAML front matter does not have a closing delimiter.");
        }

      
    }
}
