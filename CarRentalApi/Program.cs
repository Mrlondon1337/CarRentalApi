using CarRentalApi.Repositories;
using CarRentalApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Путь к JSON-файлу
string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "requests.json");
string? directoryPath = Path.GetDirectoryName(jsonFilePath);
if (!string.IsNullOrEmpty(directoryPath))
    Directory.CreateDirectory(directoryPath);

builder.Services.AddSingleton<IRequestRepository>(new JsonRequestRepository(jsonFilePath));
builder.Services.AddScoped<IRequestService, RequestService>();

// CORS для клиента
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();