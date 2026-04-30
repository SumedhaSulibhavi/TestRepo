using Microsoft.EntityFrameworkCore;
using StudentmanagementWebAPI.Model;
using StudentManagementWebAPI.Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<WorkItemDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WorkItemConnectionString")));

builder.Services.AddDbContext<UserItemDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("UserItemConnectionString")));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
