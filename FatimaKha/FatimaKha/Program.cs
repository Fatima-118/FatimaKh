using FatimaKha.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);



// ÇÖíİí åĞÇ ãÄŞÊÇğ
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine("=== Runtime DefaultConnection: " + conn);

// ÅÖÇİÉ DbContext ãÚ ÇáÇÊÕÇá ÈŞÇÚÏÉ ÇáÈíÇäÇÊ
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ÅÖÇİÉ ÏÚã MVC ãÚ Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ÇÓÊÏÚÇÁ DbInitializer áÊÚÈÆÉ ŞÇÚÏÉ ÇáÈíÇäÇÊ ÚäÏ ÇáÊÔÛíá
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<SchoolContext>();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the database.");
    }
}

// Middleware áÅÙåÇÑ ÇáÃÎØÇÁ ÃËäÇÁ ÇáÊØæíÑ
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // ÕİÍÉ ÃÎØÇÁ ÊİÕíáíÉ ÃËäÇÁ ÇáÊØæíÑ
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// ÅÚÏÇÏ ÇáãÓÇÑÇÊ ÇáÇİÊÑÇÖíÉ áÜ MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();