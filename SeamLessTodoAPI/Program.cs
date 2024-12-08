using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SeamLessTodoAPI;
using SeamLessTodoAPI.Migrations;
using SeamLessTodoAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Add configuration for DbContext with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddLogging(logging =>
{
    logging.ClearProviders();
    logging.AddConsole();
    logging.AddDebug();
    logging.AddEventSourceLogger();
});

// Register Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddTransient<AppStartUpTask>();
builder.Services.AddTransient<IExternalService, ExternalService>();
builder.Services.AddHttpClient<IExternalService, ExternalService>();
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));
builder.Services.AddTransient<ITodoService, TodoService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ExternalApis"));
builder.Services.AddControllers();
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Execute the startup task
using (var scope = app.Services.CreateScope())
{
    var startupTask = scope.ServiceProvider.GetRequiredService<AppStartUpTask>();
    await startupTask.RunAsync();
}

app.Run();
