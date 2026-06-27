using WebApplication3.Services;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ConexionContext>(options =>
    options.UseMySQL(
        builder.Configuration.GetConnectionString("MySqlConnection")
    )
);


builder.Services.AddControllersWithViews();

builder.Services.AddScoped<AuthService>();

builder.Services.AddSession();


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}"
);


// ACTIVAR API
app.MapControllers();


app.Run();