using Serilog;
using Serilog.Ui.MsSqlServerProvider;
using Serilog.Ui.Web;
using System.Reflection;
using XL.ZJ.ConnectFour.API.Hubs;

try // Add this try/catch around the whole program
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure simplified Serilog first
    Log.Logger = new LoggerConfiguration()
        .WriteTo.Console()
        .CreateLogger();

    //Get and Set the connection string with error handling
    try
    {
        builder.Services.AddDbContextPool<ConnectFourEntities>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectFourConnection"));
        });
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error configuring database");
    }

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy", builder =>
        {
            builder
                .WithOrigins(
                    "https://localhost:7245",
                    "https://bigprojectapi-300088297.azurewebsites.net"
                )
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        });
    });

    builder.Services.AddSignalR()
        .AddJsonProtocol(options =>
        {
            options.PayloadSerializerOptions.PropertyNamingPolicy = null;
        });

    // Add services to the container.
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = null;
            options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        });

    builder.Services.AddEndpointsApiExplorer();

    try
    {
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "ConnectFour API",
                Version = "v1",
                Contact = new Microsoft.OpenApi.Models.OpenApiContact
                {
                    Name = "Xue Lee",
                    Email = "xue.lee4460@fvtc.edu",
                    Url = new Uri("https://www.fvtc.edu")
                }
            });

            try
            {
                var xmlfile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlpath = Path.Combine(AppContext.BaseDirectory, xmlfile);
                if (File.Exists(xmlpath))
                {
                    c.IncludeXmlComments(xmlpath);
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "XML documentation could not be loaded");
            }
        });
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error configuring Swagger");
    }

    // Configure authentication services
    builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
    builder.Services.AddScoped<IPlayerService, PlayerService>();

    builder.Services
        .AddLogging(c => c.AddDebug())
        .AddLogging(c => c.AddSerilog())
        .AddLogging(c => c.AddConsole());

    // Removing EventLog which doesn't work in Azure
    // .AddLogging(c => c.AddEventLog())

    // Skip Serilog UI for now to get the app running

    var app = builder.Build();

    app.Logger.LogWarning("Connect Four API Starting...");

    // Always enable Swagger in any environment for troubleshooting
    app.UseSwagger();
    app.UseSwaggerUI();

    app.UseMiddleware<JwtMiddleware>();
    app.UseHttpsRedirection();
    app.UseRouting();
    app.UseCors("CorsPolicy");
    app.UseAuthorization();

    // Modern endpoint routing
    app.MapControllers();
    app.MapHub<ConnectFourHub>("/connectfourhub");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }