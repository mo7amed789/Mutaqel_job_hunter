using MostaqlJobHunter.Models;

namespace MostaqlJobHunter.Providers;

public interface IProjectProvider
{
    Task<IReadOnlyList<ProjectModel>> GetLatestProjectsAsync();
}