using Hak;
using hak_bill.Absract;
using hak_bill.Concare;
using hak_dal.concoret;
using Microsoft.EntityFrameworkCore;
using System.Runtime.ConstrainedExecution;
using static System.Net.WebRequestMethods;
public class Program
{


    //    // This is the main entry point for the application.  
    //    // It sets up the web application, configures services, and defines the request pipeline.  
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.  
        builder.Services.AddControllersWithViews();


        IServiceCollection serviceCollection = builder.Services.AddDbContext<SosyalDb>(options =>
               options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        // Bu satýrý düzeltin:
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
      builder.Services.AddHttpContextAccessor();
        builder.Services.AddSession(); 
     
        // Diðer servis eklemeleri...


        // Devamý...
        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(30);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        // Servis ekleme kýsmýnda

        // Middleware pipeline'da




        var app = builder.Build();
        app.UseSession();

        // Configure the HTTP request pipeline.  
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthorization();
      
        app.MapControllerRoute(
           name: "default",
           pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();

    }
}