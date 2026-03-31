using InterviewMVC.Data;
using InterviewMVC.Repository.Implementation;
using InterviewMVC.Repository.Interface;
using InterviewMVC.Services.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ✅ Kestrel Config (Port fix)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5194);
});

// ✅ DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ✅ Dependency Injection
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<PasswordService>();

// ✅ Controllers + JSON Fix
builder.Services.AddControllers()
    .AddNewtonsoftJson(opt =>
        opt.SerializerSettings.ReferenceLoopHandling =
            Newtonsoft.Json.ReferenceLoopHandling.Ignore
    );

// ✅ Swagger (Production + Dev both)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SMS API",
        Version = "v1"
    });
});

// ✅ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        b => b.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// ✅ Swagger always ON
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "SMS API V1");
    c.RoutePrefix = "swagger";
});

// ❌ HTTPS off (for now)
//// app.UseHttpsRedirection();

// ✅ Middleware
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.Run();