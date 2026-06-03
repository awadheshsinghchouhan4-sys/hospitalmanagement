using hospitalmanagement.Data;
using hospitalmanagement.Repositories;
using hospitalmanagement.Repositories.Interfaces;
using hospitalmanagement.Services;
using hospitalmanagement.Services.Interfaces;
using hospitalmanagement.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IPatientService, PatientService>();

// Doctor
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IDoctorService, DoctorService>();

// Appointment
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// Reports
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();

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

app.UseAuthorization();

// FIX 1: Request logging middleware (global, no modification to individual endpoints)
app.UseMiddleware<RequestLoggingMiddleware>();

// Global exception handler
app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();
