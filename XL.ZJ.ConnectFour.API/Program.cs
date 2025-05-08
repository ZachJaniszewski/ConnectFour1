using Serilog;
using Serilog.Ui.MsSqlServerProvider;
using Serilog.Ui.Web;
using System.Reflection;
using XL.ZJ.ConnectFour.API.Hubs;

var builder = WebApplication.CreateBuilder(args);

//Get and Set the connection string
builder.Services.AddDbContextPool<ConnectFourEntities>(options =>
{
options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectFourConnection"));
//options.UseLazyLoadingProxies();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder
            .WithOrigins("https://localhost:7245") 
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
builder.Services.AddControllers();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
{
options.JsonSerializerOptions.PropertyNamingPolicy = null;
options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});

builder.Services.AddEndpointsApiExplorer();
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
var xmlfile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
var xmlpath = Path.Combine(AppContext.BaseDirectory, xmlfile);
c.IncludeXmlComments(xmlpath);
});

// Configure authentication services
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.AddScoped<IPlayerService, PlayerService>();

// Configure Serilog
var configSettings = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configSettings)
    .CreateLogger();

builder.Services
    .AddLogging(c => c.AddDebug())
    .AddLogging(c => c.AddSerilog())
    .AddLogging(c => c.AddEventLog())
    .AddLogging(c => c.AddConsole());

// Add Serilog UI services
var connection = builder.Configuration.GetConnectionString("ConnectFourConnection");
builder.Services.AddSerilogUi(options =>
{
options.UseSqlServer(connection, "Logs");
});

var app = builder.Build();

app.Logger.LogWarning("Connect Four API Starting...");

if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseMiddleware<JwtMiddleware>();

app.UseHttpsRedirection();
app.UseRouting();

// Use CORS (after UseRouting, before UseAuthorization)
app.UseCors("CorsPolicy");

app.UseAuthorization();

// Add Serilog UI middleware
app.UseSerilogUi(options =>
{
options.RoutePrefix = "logs";
});

app.UseEndpoints(endpoints =>
{
if (app.Environment.IsDevelopment())
endpoints.MapControllers().AllowAnonymous();
else
endpoints.MapControllers();

endpoints.MapHub<ConnectFourHub>("/connectfourhub");
});

app.Run();
public partial class Program { }