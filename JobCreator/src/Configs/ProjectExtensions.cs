using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobCreator.Database;
using JobCreator.Repository;
using JobCreator.Services;
using Microsoft.EntityFrameworkCore;

namespace JobCreator.Configs;

public static class ProjectExtensions
{
  public static IServiceCollection AddJobServices(this IServiceCollection services)
  {
    return services
    .AddScoped<IJobService, JobService>();
  }
  public static IServiceCollection AddJobRepository(this IServiceCollection services)
  {
    return services
    .AddScoped<IJobRepository, JobRepository>();
  }
  public static IServiceCollection AddJobDbContext(this IServiceCollection services)
  {
    return services
    .AddDbContext<ApplicationDbContext>(options =>
    {
      options.UseSqlite();
    });
  }
}
