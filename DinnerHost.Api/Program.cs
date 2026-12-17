using DinnerHost.Api;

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
    app.UseHttpsRedirection();
}

app.Run();