using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TransientTest;

HostApplicationBuilder builder = Host.CreateApplicationBuilder();

builder.Services.AddScoped<ISub, Sub>();
builder.Services.AddTransient<IMain, Main>();

IHost host = builder.Build();
host.Services.GetRequiredService<IMain>().Test();