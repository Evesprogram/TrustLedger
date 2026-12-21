using Microsoft.EntityFrameworkCore;
using TrustLedger.Infrastructure.Data;
using TrustLedger.Core.Scoring;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<TrustLedgerDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TrustLedger")));

builder.Services.AddSingleton<ScoringService>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));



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
