using OfficeOpenXml;
using StudentManagementSystem.Repositories;
using StudentManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// EPPlus 8 License
ExcelPackage.License.SetNonCommercialPersonal("Bablu Kumar");

// Add services to container
builder.Services.AddControllersWithViews();

// Register Repository and Service
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

var app = builder.Build();

// Configure pipeline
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
    pattern: "{controller=Student}/{action=Index}/{id?}");

app.Run();