using Emp.Web.Clients;
using Emp.Web.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<IEmployeeHttp, EmployeeHttp>("Employee", client =>
{
    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("EMP_API")!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("Correlation-ID", Guid.CreateVersion7().ToString());
});

builder.Services.AddHttpClient<IDepartmentHttp, DepartmentHttp>("Department",client =>
{
    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("EMP_API")!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("Correlation-ID", Guid.CreateVersion7().ToString());
});

builder.Services.AddHttpClient<IOccupationHttp, OccupationHttp>("Occupation",client =>
{
    client.BaseAddress = new Uri(Environment.GetEnvironmentVariable("EMP_API")!);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.DefaultRequestHeaders.Add("Correlation-ID", Guid.CreateVersion7().ToString());
});

builder.Services.AddScoped<IEmployeeHttp, EmployeeHttp>();
builder.Services.AddScoped<IDepartmentHttp, DepartmentHttp>();
builder.Services.AddScoped<IOccupationHttp, OccupationHttp>();

var app = builder.Build();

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
        "default",
        "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


await app.RunAsync();