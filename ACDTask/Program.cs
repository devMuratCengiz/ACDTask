using ACDTask.Business.Abstract.CarServices;
using ACDTask.Business.Abstract.UserServices;
using ACDTask.Business.Concrete.CarServices;
using ACDTask.Business.Concrete.UserServices;
using ACDTask.DAL.Abstract.CarRepositories;
using ACDTask.DAL.Abstract.UserRepositories;
using ACDTask.DAL.Concrete.CarRepositories;
using ACDTask.DAL.Concrete.UserRepository;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


string connectionString = builder.Configuration.GetConnectionString("SqlConnection");

builder.Services.AddSingleton(new SqlConnection(connectionString));

builder.Services.AddSingleton<ICarRepository>(provider =>
{
    return new CarRepository(connectionString);
});

builder.Services.AddSingleton<ICarService, CarService>();

builder.Services.AddSingleton<IUserRepository>(provider =>
{
    return new UserRepository(connectionString);
});

builder.Services.AddSingleton<IUserService, UserService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
