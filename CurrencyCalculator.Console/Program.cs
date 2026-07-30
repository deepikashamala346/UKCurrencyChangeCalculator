using CurrencyCalculator.Application.Interfaces;
using CurrencyCalculator.Application.Services;
using CurrencyCalculator.Console;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<IInputValidator, InputValidator>();
services.AddSingleton<IChangeCalculator, ChangeCalculator>();
services.AddSingleton<IOutputFormatter, OutputFormatter>();

services.AddSingleton<App>();

var provider = services.BuildServiceProvider();
var app = provider.GetRequiredService<App>();

app.Run();