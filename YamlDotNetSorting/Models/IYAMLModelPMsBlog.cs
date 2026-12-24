namespace YamlDotNetSorting.Models
{
    internal interface IYAMLModelPMsBlog: IYAMLModelBase
    {
        List<string> Characters { get; set; }
        string Location{ get; set; }
    }
}