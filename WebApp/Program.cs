using Repository.Config;
using Repository.Persistence.Concrete;
using Repository.Persistence.Contract;
using Service.Concrete;
using Service.Contract;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Repository
builder.Services.AddScoped<IProductsRepository, ProductsRepository>();
builder.Services.AddScoped<IRecipientRepository,RecipientRepository>();
builder.Services.AddScoped<IUserRepository,UserRepository>();
// Service
builder.Services.AddScoped<IProductsService, ProductsService>();
builder.Services.AddScoped<IRecipientService, RecipientService>();
builder.Services.AddScoped<IUserService, UserService>();
// Add SQL Connection Config
builder.Services.AddSingleton<ISQLConnectionConfig>(sp => new SQLConnectionConfig(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5500", "http://127.0.0.1:5500")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(); 
}

app.UseHttpsRedirection();

app.UseCors("Frontend");   // before UseAuthorization and MapControllers

app.UseAuthorization();

app.MapControllers();

app.Run();
