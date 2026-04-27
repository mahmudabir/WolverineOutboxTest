using JasperFx;
using JasperFx.CodeGeneration;
using JasperFx.CodeGeneration.Model;
using JasperFx.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using WebApp.DataAccess;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Postgresql;
using Wolverine.RabbitMQ;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

string? databaseConnectionString = builder.Configuration.GetConnectionString("PostgreSQL");
builder.Services.AddDbContext<AppDbContext>(opts => opts.UseNpgsql(databaseConnectionString));

builder.Host.UseWolverine(opts =>
{
    var codeGen = opts.CodeGeneration;
    codeGen.TypeLoadMode = TypeLoadMode.Dynamic;
    var programAssembly = typeof(Program).Assembly;
    opts.ApplicationAssembly = programAssembly;
    
    opts.UnknownMessageBehavior = UnknownMessageBehavior.DeadLetterQueue;
    
    opts.ServiceLocationPolicy = ServiceLocationPolicy.NotAllowed;
    opts.CodeGeneration.AlwaysUseServiceLocationFor<AppDbContext>();

    string? rabbitMqUri = builder.Configuration.GetConnectionString("RabbitMQ");

    opts.UseRabbitMq(new Uri(rabbitMqUri!))
           .AutoProvision()
           .UseConventionalRouting();

    opts.Policies.DisableConventionalLocalRouting();

    opts.PersistMessagesWithPostgresql(databaseConnectionString!);

    opts.UseEntityFrameworkCoreTransactions();
    opts.Policies.AutoApplyTransactions();

    opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
    opts.Policies.UseDurableInboxOnAllListeners();

    // Special configuration for Development environment only
    if (builder.Environment.IsDevelopment())
    {
        opts.Durability.Mode = DurabilityMode.Solo;
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunJasperFxCommands(args);
