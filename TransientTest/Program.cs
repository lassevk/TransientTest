using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TransientTest;

var builder = Host.CreateApplicationBuilder();

builder.Services.AddScoped<ISub, Sub>();
builder.Services.AddTransient<IMain, Main>();

var host = builder.Build();
host.Services.GetRequiredService<IMain>().Test();