using XL.ZJ.ConnectFour.PL.Data;
using Microsoft.EntityFrameworkCore;
using XL.ZJ.ConnectFour.PL.Data;

var builder = WebApplication.CreateBuilder(args);

// Get and Set the connection string
builder.Services.AddDbContextPool<ConnectFourEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectFourConnection"), builder =>
    {
        builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
    }
));

var app = builder.Build();
app.Run();

