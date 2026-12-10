using CafeFlow.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using CafeFlow.Business.Services;
using CafeFlow.Business.Patterns.FactoryMethod;
using CafeFlow.Business.Patterns.Observer;
using CafeFlow.DataAccess.Seed;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();

// CafeFlowContext'i Dependency Injection sistemine kaydediyoruz.
// UseSqlServer: EF Core'a "SQL Server kullan" der.
// GetConnectionString("DefaultConnection"): appsettings.json'daki
// baðlantý adresini okur (adý birebir ayný olmalý).
builder.Services.AddDbContext<CafeFlowContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



// Servis kaydý: biri ICategoryService isterse CategoryService ver.
// AddScoped: her web isteði için bir tane üretilir, istek bitince atýlýr
// (DbContext ile ayný yaþam süresi olmalý).
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// Sipariþ servisleri
builder.Services.AddScoped<IOrderValidationService, OrderValidationService>(); // Chain of Responsibility
builder.Services.AddScoped<OrderCreatorSelector>();                              // Factory Method seçici
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<IOrderStatusService, OrderStatusService>(); // State + Observer
builder.Services.AddScoped<IOrderQueryService, OrderQueryService>();

// Observer: her gözlemci IOrderObserver olarak kaydedilir.
// Yayýncý (OrderEventPublisher) hepsini liste olarak alýp olayý sýrayla iletir.
builder.Services.AddScoped<IOrderObserver, KitchenObserver>();
builder.Services.AddScoped<IOrderObserver, CashierObserver>();
builder.Services.AddScoped<IOrderObserver, CustomerNotificationObserver>();
builder.Services.AddScoped<IOrderEventPublisher, OrderEventPublisher>();

// Oturum (Session): sepeti sunucuda tutmak için.
// AddDistributedMemoryCache: oturum verisi sunucu belleðinde saklanýr.
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);   // 2 saat iþlem yoksa sepet silinir
    options.Cookie.HttpOnly = true;                // JavaScript çerezi okuyamasýn
    options.Cookie.IsEssential = true;             // onay beklemeden çalýþsýn
});

var app = builder.Build();



// Uygulama baþlarken baþlangýç verisini ekle (tablolar boþsa).
// Scope: DbContext "kapsam" (scope) içinde yaþar, iþimiz bitince atýlýr.
using (var scope = app.Services.CreateScope())
{
    // DI sisteminden CafeFlowContext'i istiyoruz.
    var context = scope.ServiceProvider.GetRequiredService<CafeFlowContext>();
    await DbSeeder.SeedAsync(context);
}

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

// Oturumu etkinleþtir. UseRouting'den sonra, endpoint'lerden (MapControllerRoute) önce olmalý.
app.UseSession();

app.UseAuthorization();

// Area rotasý: /Admin/Category/Index gibi adresleri Admin area'sýna yönlendirir.
// {area:exists} = adreste yazan area gerçekten varsa bu kural çalýþýr.
// Bu kural "default" rotadan ÖNCE gelmeli, yoksa admin adresleri yakalanmaz.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();