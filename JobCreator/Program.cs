using JobCreator.Configs;
using JobCreator.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
.Configure<SettingsModel>(builder.Configuration.GetSection(SettingsModel.SectionName))
.AddJobRepository()
.AddJobServices()
.AddJobDbContext();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
try
{
    using (var scope = app.Services.CreateScope())
    {
        var service = scope.ServiceProvider.GetRequiredService<SqlitePreStart>();
        await service.Run();
    }
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine("Fatal Error {Exception}", ex.Message);
    throw;
}



