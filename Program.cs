using Microsoft.AspNetCore.Authentication;
using BloomCare.Data;
using BloomCare.Repositories;
using BloomCare.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(o => {
    o.Conventions.AuthorizeFolder("/");
    o.Conventions.AllowAnonymousToPage("/Login");
    o.Conventions.AuthorizeFolder("/Users", "Admin");
    o.Conventions.AuthorizeFolder("/AuditLogs", "Admin");
}).AddMvcOptions(o=>o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes=true);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => {
    o.LoginPath = "/Login"; o.AccessDeniedPath = "/Denied";
    o.Cookie.HttpOnly = true; o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    o.ExpireTimeSpan = TimeSpan.FromHours(8); o.SlidingExpiration = true;
    o.Events.OnValidatePrincipal = async ctx => {
        var repo = ctx.HttpContext.RequestServices.GetRequiredService<UserRepository>();
        if (!long.TryParse(ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id) ||
            repo.Get(id) is not { } u || !u.Bool("active") || u.Str("role") != ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ||
            u.Str("security_stamp") != ctx.Principal?.FindFirst("security_stamp")?.Value) {
            ctx.RejectPrincipal(); await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    };
});
builder.Services.AddAuthorization(o => o.AddPolicy("Admin", p => p.RequireRole("ADMIN")));
var dbPath = Environment.GetEnvironmentVariable("BLOOMCARE_DB") ?? builder.Configuration["Database:Path"] ?? "Database/bloomcare.db";
if (!Path.IsPathRooted(dbPath)) dbPath = Path.Combine(builder.Environment.ContentRootPath, dbPath);
builder.Services.AddSingleton(new Database(dbPath));
builder.Services.AddSingleton<DatabaseSeeder>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<ServiceRepository>();
builder.Services.AddScoped<StaffRepository>();
builder.Services.AddScoped<AppointmentRepository>();
builder.Services.AddScoped<InvoiceRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<AuditLogRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<BillingService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<AuditService>();
var app = builder.Build();
app.Services.GetRequiredService<DatabaseSeeder>().Initialize(app.Environment.IsDevelopment());
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.Use(async (ctx, next) => {
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Referrer-Policy"] = "same-origin";
    ctx.Response.Headers["Cache-Control"] = "no-store";
    await next();
});
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
