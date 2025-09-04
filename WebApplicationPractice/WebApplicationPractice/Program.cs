using Serilog;
using LibraryManagementActivity.Data;
using LibraryManagementActivity.Views;
using Microsoft.EntityFrameworkCore;
using LibraryManagementActivity.Repositories;



var builder = WebApplication.CreateBuilder(args);

//Register services and config
builder.Services.AddScoped<ILibraryUserService, LibraryUserService>();
builder.Services.AddScoped<ILibraryBookService, LibraryBookService>();  

builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);


//adding logger 
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger(); 
builder.Host.UseSerilog();


//add db configuration
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite("Data Source=library.db"));


//adding repos to inject those in services so that use them to connect to db
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Swagger setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
