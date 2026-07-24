using HealthCare.Api;
using HealthCare.Api.MiddleWare.CustomMiddleWare;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddApiService(builder.Configuration,builder.Environment);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseCustomMiddleWare();
