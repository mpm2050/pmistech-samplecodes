using YamlDotNet.Serialization;

namespace YamlDotNetSorting.Models
{
    internal interface IYAMLModelBase
    {
        string bannerinline { get; set; }
        List<string> Categories { get; set; }
        List<string> Chapters { get; set; }
        string Date { get; set; }
        string Lastmod { get; set; }

        string Description { get; set; }
        string fmContentType { get; set; }
        string Subtitle { get; set; }
        List<string> Tags { get; set; }
        string Title { get; set; }
        string Url { get; set; }
        bool draft { get; set; }
    }
}