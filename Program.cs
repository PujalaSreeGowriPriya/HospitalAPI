using HospitalAPI.Data;
using HospitalAPI.Middlewares;
using HospitalAPI.Repositories;
using HospitalAPI.Repositories.Implementations;
using HospitalAPI.Repositories.Interfaces;
using HospitalAPI.Services;
using HospitalAPI.Services.Implementations;
using HospitalAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);


// ✅ Register DBHelper
builder.Services.AddSingleton<DBhelper>();

// ✅ Register Repository
builder.Services.AddScoped<IPatientService, PatientServices>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorService, DoctorServices>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IAppointmentService, AppointmentServices>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IReportsServices, ReportsServices>();
builder.Services.AddScoped<IReportsRepository, ReportsRepository>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();
