using Azure.Storage.Blobs;
using DealHome.BLL.Interfaces;
using DealHome.BLL.Services;
using DealHome.DAL;
using DealHome.DAL.Interfaces;
using DealHome.DAL.Repositories;
using DealHome.PL.MVC.Configurations;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DealHomeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAutoMapper(cfg => cfg.AddProfile(typeof(AutoMapperConfiguration)));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IPictureService, PictureService>();
builder.Services.AddSingleton(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("AzureBlobStorage");
    return new BlobServiceClient(connectionString);
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/User/Login";
        options.LogoutPath = "/User/Logout";
        options.AccessDeniedPath = "/User/Login";
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");  

app.MapControllerRoute(
    name: "register",
    pattern: "register",
    defaults: new { controller = "User", action = "Register" });

app.MapControllerRoute(
    name: "login",
    pattern: "login",
    defaults: new { controller = "User", action = "Login" });

app.MapControllerRoute(
    name: "profile",
    pattern: "profile",
    defaults: new { controller = "User", action = "Profile" });

app.MapControllerRoute(
    name: "user-details",
    pattern: "users/{id:int}",
    defaults: new { controller = "User", action = "Details" });

app.MapControllerRoute(
    name: "products",
    pattern: "products",
    defaults: new { controller = "Product", action = "Index" });

app.MapControllerRoute(
    name: "product-create",
    pattern: "products/create",
    defaults: new { controller = "Product", action = "Create" });

app.MapControllerRoute(
    name: "product-details",
    pattern: "products/{id:int}",
    defaults: new { controller = "Product", action = "Details" });

app.MapControllerRoute(
    name: "product-edit",
    pattern: "products/{id:int}/edit",
    defaults: new { controller = "Product", action = "Edit" });

app.MapControllerRoute(
    name: "product-delete",
    pattern: "products/{id:int}/delete",
    defaults: new { controller = "Product", action = "Delete" });

app.MapControllerRoute(
    name: "checkout",
    pattern: "checkout/{productId:int?}",
    defaults: new { controller = "Sale", action = "Checkout" });

app.MapControllerRoute(
    name: "categories",
    pattern: "categories",
    defaults: new { controller = "Category", action = "Index" });

app.MapControllerRoute(
    name: "category-create",
    pattern: "categories/create",
    defaults: new { controller = "Category", action = "Create" });

app.MapControllerRoute(
    name: "category-details",
    pattern: "categories/{id:int}",
    defaults: new { controller = "Category", action = "Details" });

app.MapControllerRoute(
    name: "category-edit",
    pattern: "categories/{id:int}/edit",
    defaults: new { controller = "Category", action = "Edit" });

app.MapControllerRoute(
    name: "category-delete",
    pattern: "categories/{id:int}/delete",
    defaults: new { controller = "Category", action = "Delete" });

app.Run();
