using MongoDBCRUDProject.Data;
using MongoDBCRUDProject.Repositories;
using MongoDBCRUDProject.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// MongoDB Configuration
var mongoSettings = builder.Configuration.GetSection("MongoDB");
var connectionString = mongoSettings.GetValue<string>("ConnectionString") ?? "mongodb://localhost:27017";
var databaseName = mongoSettings.GetValue<string>("DatabaseName") ?? "ProductDb";

// Register MongoDB Context
builder.Services.AddSingleton<IMongoDbContext>(sp =>
    new MongoDbContext(connectionString, databaseName));

// Register Repository
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Register Service
builder.Services.AddScoped<IProductService, ProductService>();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Product API",
        Version = "v1",
        Description = "MongoDB-based RESTful API for Product CRUD operations"
    });
});

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
