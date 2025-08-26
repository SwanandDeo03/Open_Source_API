using Microsoft.EntityFrameworkCore;
using OpenSourceApi.Data;
using SQLitePCL;


var builder = WebApplication.CreateBuilder(args);

// ✅ Fix SQLite initialization
Batteries.Init();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ProductsDb"));


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
