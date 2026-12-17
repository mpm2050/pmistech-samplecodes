using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using YamlDotNet.Serialization;
using System.Threading.Tasks;

namespace YamlDotNetSorting
{
    internal class YAMLModel
    {
        [YamlMember(Alias = "url", Order = 1)] public string Url { get; set; } = string.Empty;

        [YamlMember(Alias = "title", Order = 2)] public string Title { get; set; } = string.Empty;
        [YamlMember(Alias = "chapters", Order = 3)] public List<string> Chapters { get; set; } = new();

        [YamlMember(Alias = "subtitle", Order = 4)] public string Subtitle { get; set; } = string.Empty;
        [YamlMember(Alias = "description", Order = 5)] public string Description { get; set; } = string.Empty;

        [YamlMember(Alias = "categories", Order = 6)] public List<string> Categories { get; set; } = new();

        [YamlMember(Alias = "tags", Order = 7)] public List<string> Tags { get; set; } = new();
        [YamlMember(Alias = "date", Order = 8)] public string Date { get; set; } = string.Empty;

        [YamlMember(Alias = "bannerinline", Order = 9)] public string bannerinline { get; set; } = string.Empty;
        [YamlMember(Alias = "fmContentType", Order = 10)] public string fmContentType { get; set; } = "ThingBig_Content_TypeV2";
    }
}
