using ClinicaVitali.Services.MySql;
using ClinicaVitali.Services;
using ClinicaVitali.Services.Interfaces;
using ClinicaVitali.Auth;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var storageProvider = builder.Configuration["StorageProvider"] ?? "JSON";

if (storageProvider.Equals("MySQL", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<IPacienteService, MySqlPacienteService>();
    builder.Services.AddScoped<IMedicoService, MySqlMedicoService>();
    builder.Services.AddScoped<ICitaMedicaService, MySqlCitaMedicaService>();
}
else
{
    builder.Services.AddSingleton<IJsonStorageService, JsonStorageService>();
    builder.Services.AddScoped<IPacienteService, PacienteService>();
    builder.Services.AddScoped<IMedicoService, MedicoService>();
    builder.Services.AddScoped<ICitaMedicaService, CitaMedicaService>();
}
builder.Services.AddAuthentication("BasicAuthentication")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);
builder.Services.AddAuthorization();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Clínica Vitali API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
