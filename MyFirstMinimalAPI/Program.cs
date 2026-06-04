var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World! I'm Leandro and that is my first Minimal API. " +
"I'm learning how to build it by a tutorial from Microsoft Learn website.");

app.Run();
