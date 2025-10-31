
namespace JobCreator.Repository;
using JobCreator.Dtos;
using JobCreator.Models;

public interface IJobRepository
{
	Task<bool> AddJob(JobDto job);

	Task<bool> DeleteJob(int id);

	IReadOnlyCollection<Task<JobModel>> GetAllJobs();

	Task<JobModel> GetJobById(int job);

	Task<JobModel> GetJobsByType(Type type);

}

