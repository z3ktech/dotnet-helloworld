var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.MapGet("/", () => Results.Content($@"
<!DOCTYPE html>
<html>
<head>
  <title>Hello from .NET</title>
  <style>
    body {{ font-family: system-ui, sans-serif; max-width: 600px; margin: 50px auto; padding: 20px; }}
    h1 {{ color: #512bd4; }}
    .info {{ background: #f5f5f5; padding: 15px; border-radius: 8px; margin-top: 20px; }}
  </style>
</head>
<body>
  <h1>Hello from .NET!</h1>
  <p>This app is running on z3k.cloud</p>
  <div class=""info"">
    <p><strong>Timestamp:</strong> {DateTime.UtcNow:O}</p>
    <p><strong>.NET Version:</strong> {Environment.Version}</p>
    <p><strong>Platform:</strong> {Environment.OSVersion}</p>
  </div>
</body>
</html>
", "text/html"));

app.MapGet("/health", () => new { status = "healthy", timestamp = DateTime.UtcNow });

app.Run();
