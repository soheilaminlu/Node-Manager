using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobCreator.Dtos;
using JobCreator.Models;

namespace JobCreator.Services;

public class JobService : IJobService
{
    public Task<bool> CreateJob(CancellationToken stoppingToken)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteJobById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyCollection<JobDto>> GetAllJobs()
    {
        throw new NotImplementedException();
    }

    public Task<JobModel> GetJobById(int id)
    {
        throw new NotImplementedException();
    }
}
