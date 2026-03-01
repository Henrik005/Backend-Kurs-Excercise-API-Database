using Backend_Kurs_Excercise_2.DTOs;
using Backend_Kurs_Excercise_2.Models;
using Backend_Kurs_Excercise_2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Ensure StudentService implements IStudentService
builder.Services.AddSingleton<IStudentService, StudentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/students", (IStudentService svc) => svc.GetAll());

app.MapGet("/students/{id:int}", (int id, IStudentService svc)
    => svc.GetById(id) is { } s ? Results.Ok(s) : Results.NotFound());


app.MapPost("/students", (StudentCreateDto dto, IStudentService svc) =>
{
    var student = svc.Create(dto.Name, dto.Age);
    return student is null ? Results.BadRequest() : Results.Ok(student);
});

app.MapPut("/students/{id:int}", (int id, StudentUpdateDto dto, IStudentService svc)
    => svc.Update(id, dto.Name, dto.Age) is { } s
        ? Results.Ok(s)
        : Results.NotFound());

app.MapPatch("/students/{id:int}", (int id, StudentUpdateDto dto, IStudentService svc)
    => svc.UpdateName(id, dto.Name) is { } s
        ? Results.Ok(s)
        : Results.NotFound());

app.MapDelete("/students/{id:int}", (int id, IStudentService svc)
    => svc.Delete(id) ? Results.Ok() : Results.NotFound());

app.Run();
