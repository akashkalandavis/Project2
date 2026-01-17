using FluentValidation;
using AI_Workforce_HR_Assistant.Application_Layer.Interfaces;
using AI_Workforce_HR_Assistant.Application_Layer.Services;
using AI_Workforce_HR_Assistant.Application_Layer.Validators;
using Serilog;
using AI_Workforce_HR_Assistant.Repositories.ProjectsRepository;
using AI_Workforce_HR_Assistant.Repositories.AgentPromptsRepository;
using AI_Workforce_HR_Assistant.Repositories.SystemConfigurationsRepository;
using AI_Workforce_HR_Assistant.Repositories.ProjectJobDescriptionRepository;
using AI_Workforce_HR_Assistant.Services;
using AI_Workforce_HR_Assistant.Services.JobDescriptionsService;
using AI_Workforce_HR_Assistant.Repositories.FileRepository;
using AI_Workforce_HR_Assistant.StartupConfiguration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

//Configure CORS
builder.Services.AddCors(options =>
{
    List<string> origins = ["https://app-service-workforceai-uat-frontend-linux.azurewebsites.net"]; 
    if (builder.Environment.IsDevelopment())
        origins.Add("https://localhost:8080");

    options.AddPolicy("CorsPolicy", policy =>
    {
        var hostList = builder.Configuration["AllowedOrigins"];
        policy.WithOrigins(origins.ToArray())
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            //ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["AzureAd:Issuer"],
            ValidAudience = builder.Configuration["AzureAd:Audience"],
            //IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your_secret_key"))
        };
    });

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

Log.Information("Environment: " + builder.Environment.EnvironmentName);

// Services added to the DI container
builder.Services.AddControllers();
builder.Services.AddScoped<UsersService>();
builder.Services.AddSingleton<KeyVaultService>();
builder.Services.AddSingleton<CosmosDbService>();
builder.Services.AddSingleton<BlobStorageService>();
builder.Services.AddScoped<JobDescriptionsService>();
builder.Services.AddScoped<Workflow2_AdvancedCopilotCapabilitiesAssessmentService>();
builder.Services.AddScoped<Workflow3_WorkdayCapabilitiesAssessmentService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IFileRepository, FileRepository>();
builder.Services.AddScoped<IValidator<IFormFile>, CsvFileValidator>();
builder.Services.AddScoped<IProjectJobDescriptionRepository, ProjectJobDescriptionsRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<JobDescriptionTemplateRepository>();
builder.Services.AddScoped<JobDescriptionDownloadService>();
builder.Services.AddScoped<JobDescriptionInferenceAgents>();
builder.Services.AddScoped<JobDescriptionDetails>();
builder.Services.AddScoped<LLMEndpointRepository>();
builder.Services.AddScoped<AgentPromtsRepository>();
builder.Services.AddScoped<LLMInvocationService>();
builder.Services.AddSingleton<ConfigSettings>();

// Swagger documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


try
{
    var app = builder.Build();

    // Middleware Configureation

    app.UseCors("CorsPolicy");
    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseAuthorization();
    app.UseAuthentication();

    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapControllers();
    app.Run();
}

catch(Exception ex)
{
    Console.WriteLine("Startup crash: " + ex.Message);
}



