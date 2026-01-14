using Microsoft.EntityFrameworkCore;
using DealHome.DAL;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Services;
using DealHome.DAL.Interfaces;
using DealHome.DAL.Repositories;
using DealHome.PL.API.Configuration;
using Azure.Storage.Blobs;
var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<DealHomeDbContext>(options => 
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAutoMapper(cfg => cfg.AddProfile(typeof(AutoMapperConfiguration)));

builder.Services.AddSingleton<IAzureBlobService, AzureBlobService>();
builder.Services.AddSingleton(x =>
    new BlobServiceClient(
        builder.Configuration.GetConnectionString("AzureBlobStorage")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

builder.Services.AddSingleton<IAzureBlobService, AzureBlobService>();
builder.Services.AddSingleton(x =>
    new BlobServiceClient(
        builder.Configuration.GetConnectionString("AzureBlobStorage")));

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IPictureService, PictureService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin()  // In produzione, usa .WithOrigins("http://tuo-dominio.com")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.Run();
