using Microsoft.Extensions.DependencyInjection;
using LibraryManagementActivity;
using Microsoft.AspNetCore.Builder;



var builder = WebApplication.CreateBuilder(args);

//Register services and config
builder.Services.AddSingleton<ILibraryUserService, LibraryUserService>();
builder.Services.AddSingleton<ILibraryBookService, LibraryBookService>();  
builder.Services.AddControllers();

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
