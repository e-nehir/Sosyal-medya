using hak_bill.Absract;
using hak_bill.Concare;
using hak_dal.Concore;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore; // Eklenen using ifadesi

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<HakDb>(options =>
    options.UseSqlServer(@"Data Source=DESKTOP-FUSUN26\NEHIR; Initial Catalog=HakDb; User ID=sa; Password=."));


builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUnicOfWork, UnicOfWork>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
   name: "default",
   pattern: "{controller=Home}/{action=Index}/{id?}")
   .WithStaticAssets();

app.Run();
