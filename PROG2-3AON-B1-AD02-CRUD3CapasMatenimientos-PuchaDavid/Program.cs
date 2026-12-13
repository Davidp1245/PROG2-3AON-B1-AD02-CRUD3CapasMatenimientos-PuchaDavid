var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Repositorios.MantenimientoRepositorio>();
builder.Services.AddScoped<PROG2_3AON_B1_AD02_CRUD3CapasMatenimientos_PuchaDavid.Servicios.MantenimientoServicio>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mantenimientos}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();