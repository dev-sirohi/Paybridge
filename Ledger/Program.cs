using Microsoft.EntityFrameworkCore;
using Paybridge.Ledger;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<LedgerDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("LedgerDb"));
});

builder.Services.AddHealthChecks().AddDbContextCheck<LedgerDbContext>();

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseHttpsRedirection(); // nginx handles TLS in prod
}

app.MapHealthChecks("/health");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();