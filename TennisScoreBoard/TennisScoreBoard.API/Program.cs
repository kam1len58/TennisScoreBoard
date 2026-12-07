using Microsoft.AspNetCore.Mvc;
using TennisScoreBoard.API.Middleware;
using TennisScoreBoard.BLL.Extensions;
using TennisScoreBoard.DAL.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var message = string.Join("; ", context.ModelState.Values
            .SelectMany(value => value.Errors)
            .Select(error => error.ErrorMessage));

        if (string.IsNullOrWhiteSpace(message))
            message = "Invalid request.";

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Bad request",
            Detail = message,
            Instance = context.HttpContext.Request.Path.Value
        };

        problem.Extensions["message"] = message;

        return new BadRequestObjectResult(problem);
    };
});

var connectionString = builder.Configuration.GetConnectionString("TennisScoreBoard");

builder.Services.AddDataAccess(connectionString);
builder.Services.AddBusinessLogic();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();
