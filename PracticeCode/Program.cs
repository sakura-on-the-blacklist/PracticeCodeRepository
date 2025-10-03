using Microsoft.EntityFrameworkCore;
using PracticeCode.Models;
using PracticeCode.Repository;
using PracticeCode.Services;

var builder = WebApplication.CreateBuilder(args);


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PracticeCodeDBContext>(options =>
    options.UseSqlServer(connectionString));

// Register repository and service
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
