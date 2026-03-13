var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. Register HttpClientFactory
builder.Services.AddHttpClient("RideOnApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7091/api/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// 2. Add Cookie Authentication (to store JWT securely)
builder.Services.AddAuthentication("RideOnCookie")
    .AddCookie("RideOnCookie", options =>
    {
        options.Cookie.Name = "RideOn.Auth";
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<RideOn_Web.Services.ApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
