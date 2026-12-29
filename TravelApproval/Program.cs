using Microsoft.EntityFrameworkCore;
using TravelApprovalSystem.Repository;
using TravelApprovalSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<TravelApprovalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services for dependency injection
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TravelRequestService>();
builder.Services.AddScoped<ApprovalService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<ExceptionLogService>();
builder.Services.AddScoped<AuditTrailService>();

// add these two lines for Swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// keep your existing line (if it is custom/other lib)
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();      // provided by Swashbuckle
    app.UseSwaggerUI();    // provided by Swashbuckle
}

app.UseHttpsRedirection();

app.UseCors(cors => cors
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
            );

app.UseAuthorization();

app.MapControllers();

app.Run();
