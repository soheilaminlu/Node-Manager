using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobCreator.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JobCreator.Database;

public class ApplicationDbContext : DbContext
{
    private readonly IOptions<SettingsModel> settings;
    private string connectionString;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options , IOptions<SettingsModel> settings)
    : base(options)
    {
        this.settings = settings;
        this.connectionString = this.settings.Value.ConnectionStrings;
    }
    public DbSet<JobModel> Jobs { get; set; }
}
