using TestBackgroundServices.AsynchronousProcesses.Impl;
using TestBackgroundServices.AsynchronousProcesses;
using TestBackgroundServices.Enums;
using TestBackgroundServices.SynchronousProcesses;
using TestBackgroundServices.SynchronousProcesses.impl;
using TestBackgroundServices.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddKeyedScoped<ISynchronousProcessService, SynchronousStockLoadProcessService>(ProcessType.SynchronousStockLoad);
builder.Services.AddKeyedScoped<ISynchronousProcessService, SynchronousRateLoadProcessService>(ProcessType.SynchronousRateLoad);
builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
builder.Services.AddHostedService<BackgroundWorker>();
builder.Services.AddScoped<IProcessScheduler, ProcessScheduler>();
builder.Services.AddScoped<IExplicitComputationLaunchService, ExplicitComputationLaunchService>();
builder.Services.AddSingleton<IServiceScopeFactory>(sp => sp.GetRequiredService<IServiceScopeFactory>());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
