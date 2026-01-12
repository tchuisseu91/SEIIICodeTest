using FluentValidation;
using SEIIICodeTest.API.Application.Services;
using SEIIICodeTest.API.Application.Services.Contracts;
using SEIIICodeTest.API.Infrastructure.Context;
using SEIIICodeTest.API.Infrastructure.Extensions;
using SEIIICodeTest.API.Infrastructure.Middleware;
using SEIIICodeTest.API.Infrastructure.Repository;
using SEIIICodeTest.API.Infrastructure.Repository.Contracts;
using SEIIICodeTest.API.Infrastructure.Seeding.Contracts;

var builder = WebApplication.CreateBuilder(args);

// Add Application Context (seeded from Data/*.json) to the container.
builder.Services.AddAppContextInMemoryFromData();

// Add Services + Repos  to the container.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICbsaRankingService, CbsaRankingService>();

builder.Services.AddScoped<ICbsaRankingRepository, CbsaRankingRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddControllers();
builder.Services.AddLogging();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandling();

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
