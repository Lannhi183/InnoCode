using InnoCode.Controllers;
using InnoCode.Data;
using InnoCode.Repositories;
using InnoCode.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var openAiApiKey = builder.Configuration["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI API key not found.");

var connection = builder.Configuration.GetConnectionString("InnoCodeDb") ?? throw new InvalidOperationException("No connection string 'InnoCodeDb' found.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connection));

// Register the repository as a scoped service
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register the controllers as scoped services
builder.Services.AddScoped<NewController>();
builder.Services.AddScoped<SchoolInfoController>();

// Register the OpenAIService as a scoped service
builder.Services.AddScoped<OpenAIService>(provider =>
{
    var newController = provider.GetRequiredService<NewController>();
    var schoolController = provider.GetRequiredService<SchoolInfoController>();
    return new OpenAIService(openAiApiKey, newController, schoolController);
});

var app = builder.Build();

// Create a scope to get the required services for seeding the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var configuration = services.GetRequiredService<IConfiguration>();
    try
    {
        DbInitializer.Initialize(services, configuration);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred initialize the DB.");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Use CORS policy
app.UseCors("AllowAllOrigins");

app.MapControllers();

app.Run();