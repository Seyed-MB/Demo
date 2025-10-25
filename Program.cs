var builder = WebApplication.CreateBuilder(args);

// فعال‌سازی HSTS فقط برای محیط Production
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

builder.Services.AddControllers();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// فقط HTTPS مجاز است، HTTP کاملاً reject می‌شود
app.Use(async (context, next) =>
{
    if (!context.Request.IsHttps)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsJsonAsync(new
        {
            error = "لطفاً از اتصال امن HTTPS استفاده کنید."
        });
        return;
    }
    await next();
});

app.UseAuthorization();
app.MapControllers();
app.Run();
