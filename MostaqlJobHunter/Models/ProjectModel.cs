namespace MostaqlJobHunter.Models;

public class ProjectModel
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public string Description { get; set; } = "";
    public string Owner { get; set; } = "";
    public DateTime Published { get; set; }
}