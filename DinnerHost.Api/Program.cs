using DinnerHost.Api;
using DinnerHost.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

{
    builder.Services.Dependencies(builder.Configuration);
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

{
    app.UseMiddleware<HarrorHandlingMiddleware>();
    app.UseHttpsRedirection();
}

app.Run();