using API.Data;
using API.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// builder.Services.AddOpenApi(); // we are not using this in this course
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddCors();

//////////////////////////////////////////////////////

var app = builder.Build();

// Configure the HTTP request pipeline. - middleware

// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

// app.UseHttpsRedirection(); // we are running our application over Https

// app.UseAuthorization(); // not going to use now

app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins(
    "http://localhost:4200","https://localhost:4200"
));

app.MapControllers();

app.Run();

/////////////////////////////////////////////////////////