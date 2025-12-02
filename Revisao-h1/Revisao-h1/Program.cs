using PapaiNoel.Application;
using PapaiNoel.Data;
using PapaiNoel.Application;
using PapaiNoel.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
  builder.Services.AddDbContext<PapaiNoelDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddScoped<ICartinhaRepository, CartinhaRepositoryEf>();
builder.Services.AddScoped<CartinhaService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();