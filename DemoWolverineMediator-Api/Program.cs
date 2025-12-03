using DemoWolverineMediator_Api.Features;
using Wolverine;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseWolverine(opts =>
{
    //opts.UsePostgresqlTransport("host=localhost;database=wolverine_demo;username=demo_user;password=demo_password");
    //opts.PersistMessagesWithPostgresql("host=localhost;database=wolverine_demo;username=demo_user;password=demo_password");
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddScoped<TextWriter>(sp => Console.Out);



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();




app.Run();
