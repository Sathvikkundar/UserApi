using Microsoft.AspNetCore.Mvc;
using UserApi.Models;
using UserApi.Services;
using UserApi.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<UserService>();
var app = builder.Build();

app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<AuthMiddleware>();

app.MapGet("/", () => "User API is running...");

app.MapGet("/users", (UserService service) => Results.Ok(service.GetAll()));

app.MapGet("/users/{id}", (string id, UserService service) => {
    var user = service.GetById(id);
    return user is not null ? Results.Ok(user) : Results.NotFound("User not found");
});

app.MapPost("/users", (User user, UserService service) => {
    if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Email))
        return Results.BadRequest("Name and Email are required.");
    var created = service.Create(user);
    return Results.Created($"/users/{created.Id}", created);
});

app.MapPut("/users/{id}", (string id, User updatedUser, UserService service) => {
    if (string.IsNullOrEmpty(updatedUser.Name) || string.IsNullOrEmpty(updatedUser.Email))
        return Results.BadRequest("Name and Email are required.");

    var result = service.Update(id, updatedUser);
    return result ? Results.Ok(updatedUser) : Results.NotFound("User not found");
});

app.MapDelete("/users/{id}", (string id, UserService service) => {
    var result = service.Delete(id);
    return result ? Results.Ok("User deleted") : Results.NotFound("User not found");
});

app.Run();