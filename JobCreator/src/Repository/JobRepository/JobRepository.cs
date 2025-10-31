using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobCreator.Dtos;
using JobCreator.Models;

namespace JobCreator.Repository;

public class JobRepository : IJobRepository
{
    public bool isDone { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public bool isCancelled { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public bool isScheduled { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public Task<bool> AddJob(JobDto job)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteJob(int id)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyCollection<Task<JobModel>> GetAllJobs()
    {
        throw new NotImplementedException();
    }

    public Task<JobModel> GetJobById(int job)
    {
        throw new NotImplementedException();
    }

    public Task<JobModel> GetJobsByType(Type type)
    {
        throw new NotImplementedException();
    }
}
