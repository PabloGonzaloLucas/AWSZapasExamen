using AWSZapasExamen.Data;
using AWSZapasExamen.Helpers;
using AWSZapasExamen.Models;
using AWSZapasExamen.Repositories;
using AWSZapasExamen.Services;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;


var builder = WebApplication.CreateBuilder(args);

string miSecret = await HelperSecretManager.GetSecretAsync();
KeysModel model = JsonConvert.DeserializeObject<KeysModel>(miSecret);
// Add services to the container.
string connectionString = builder.Configuration.GetConnectionString("AwsMysql");
builder.Services.AddTransient<RepositoryZapas>();
builder.Services.AddDbContext<ZapasContext>
    (opt => opt.UseMySQL(model.MySql));
builder.Services.AddAWSService<Amazon.S3.IAmazonS3>();
builder.Services.AddTransient<ServiceStorageS3>();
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


app.Run();
