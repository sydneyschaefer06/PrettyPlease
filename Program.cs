using PrettyPlease.Models;
using PrettyPlease.Services;

var builder = WebApplication.CreateBuilder(args);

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

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Test for Sprint 1
Wishlist wishlist = new Wishlist();
wishlist.Name = "Christmas Wishlist";

wishlist.Items.Add(new WishlistItem { Name = "Perfume", Price = 95 });
wishlist.Items.Add(new WishlistItem { Name = "Sweater", Price = 60 });

WishlistService service = new WishlistService();
service.AddWishlist(wishlist);

Console.WriteLine(wishlist.Name);
Console.WriteLine("Total: $" + wishlist.GetTotal());

app.Run();