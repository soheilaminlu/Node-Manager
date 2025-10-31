
using JobCreator.Dtos;
using JobCreator.Models;

namespace JobCreator.Services;

public interface IJobService
{
    Task<bool> CreateJob(CancellationToken stoppingToken);
    Task<bool> DeleteJobById(int id);
    Task<IReadOnlyCollection<JobDto>> GetAllJobs();
    Task<JobModel> GetJobById(int id);
}
