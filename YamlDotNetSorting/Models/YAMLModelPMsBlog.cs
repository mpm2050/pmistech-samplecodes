using YamlDotNet.Serialization;

namespace YamlDotNetSorting.Models
{
    internal class YAMLModelPMsBlog : IYAMLModelPMsBlog
    {
        [YamlMember(Alias = "url", Order = 1)] public string Url { get; set; } = string.Empty;

        [YamlMember(Alias = "title", Order = 2)] public string Title { get; set; } = string.Empty;
        [YamlMember(Alias = "chapters", Order = 3)] public List<string> Chapters { get; set; } = new();

        [YamlMember(Alias = "subtitle", Order = 4)] public string Subtitle { get; set; } = string.Empty;
        [YamlMember(Alias = "description", Order = 5)] public string Description { get; set; } = string.Empty;
        [YamlMember(Alias = "characters", Order = 5)] public List<string> Characters { get; set; } = new();
        [YamlMember(Alias = "location", Order = 5)] public string Location { get; set; }
        [YamlMember(Alias = "categories", Order = 6)] public List<string> Categories { get; set; } = new();

        [YamlMember(Alias = "tags", Order = 7)] public List<string> Tags { get; set; } = new();
        [YamlMember(Alias = "date", Order = 8)] public string Date { get; set; } = string.Empty;
        [YamlMember(Alias = "lastmod", Order = 10)] public string Lastmod { get { return this.Date; } set { this.Date = value; } }
        [YamlMember(Alias = "bannerinline", Order = 11)] public string bannerinline { get; set; } = string.Empty;
        [YamlMember(Alias = "fmContentType", Order = 12)] public string fmContentType { get; set; } = "ThingBig_Content_TypeV2";
        [YamlMember(Alias = "draft", Order = 13)] public bool draft { get; set; } = true;
    }
}
