using Common.Mediator.Interfaces;
using Common.Mediator.Realisations;
using UserSheduler.Application.Configurations;
using UserSheduler.Application.Extensions;
using UserSheduler.Infrastructure.Extensions;
using UserSheduler.Jobs;
using UserSheduler.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen();
builder.Services
    .AddScoped<IMediator, Mediator>()
    .AddHostedService<WorkSheduler>()
    .AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices()
    .Configure<ShedulerConfiguration>(
        builder.Configuration.GetSection(ShedulerConfiguration.SectionName));

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
