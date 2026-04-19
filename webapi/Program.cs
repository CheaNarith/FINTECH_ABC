using DotNetEnv;
using FINTECH.Connection;
using FINTECH.Session;
using FINTECH_PROJECT.Core.Filters;
using FINTECH_PROJECT.Services;
using FINTECH.Report;

Env.Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ExceptionFilter>();
    options.Filters.Add<SessionFilter>();
})
.AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null); // prevent it auto change name to small letter
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});
builder.Services
    .AddHttpContextAccessor()
    .AddHttpClient()
    .AddConnectionX(options =>
    {
        options.EnableCredential = true;
        options.EnableDomainHost = true;
        options.CredentialKey = "x-cred";
    })
    .AddSessionX(options => options.Timeout = Env.GetInt("ExpireTimeout", 1440))
    .AddReportX();
builder.Services.AddScoped<MessageService>();
var app = builder.Build();
app.UseStaticFiles();
// app.MapGet("/", () => Env.GetString("Provider"));
app.UseCors();
app.MapControllers();
app.MapFallbackToFile("index.html");
app.UseHttpsRedirection(); //?
app.Run();
