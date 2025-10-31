using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobCreator.Database;
using JobCreator.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JobCreator.Configs;

    public class SqlitePreStart
    {
    private readonly ILogger<SqlitePreStart> logger;
    private readonly IServiceProvider serviceProvider;
   
    public SqlitePreStart(ILogger<SqlitePreStart> logger , IServiceProvider serviceProvider)
    {
        this.logger = logger;
        this.serviceProvider = serviceProvider;
    }
    public async Task Run()
    {
        try
        {
            using var scope = this.serviceProvider.CreateScope();
            var dbService = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var connectionString = dbService.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentException("Cannot find any database source");
            var dataSource = connectionString.Split("Data Source=", StringSplitOptions.None).Last().Trim();
            if (!Directory.Exists(dataSource))
            {
                Directory.CreateDirectory(dataSource);
                this.logger.LogInformation("Create new Sqlite Database Source Directory");
            }
            var ensureCreate = await dbService.Database.EnsureCreatedAsync();
            if (!ensureCreate)
            {
                throw new ArgumentException("Cannot Create Database in your path");
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to Run PreStart sqlite service {Exception}", ex);
        }

    }
}
