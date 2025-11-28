using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ECommerceAPI.Data;
using ECommerceAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ===============================================
// 1️⃣ VERİTABANI AYARLARI (InMemory - Geliştirme için)
// ===============================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("ECommerceDb"));

// ===============================================
// 2️⃣ SERVİSLER
// ===============================================
builder.Services.AddScoped<IAuthService, AuthService>();

// ===============================================
// 3️⃣ JWT AUTHENTİCATİON AYARLARI (Kapıdaki Güvenlik!)
// ===============================================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Token'ı kimin ürettiğini doğrula
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        
        // Token'ın kime yönelik olduğunu doğrula
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        
        // Token'ın imzasını doğrula (En önemli kısım!)
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
        
        // Token'ın süresinin dolup dolmadığını kontrol et
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // Süre toleransı yok
    };
});

builder.Services.AddAuthorization();

// ===============================================
// 4️⃣ CONTROLLER'LAR
// ===============================================
builder.Services.AddControllers();

// ===============================================
// 5️⃣ SWAGGER/OpenAPI (JWT Token desteği ile)
// ===============================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "E-Ticaret API",
        Version = "v1",
        Description = "JWT Authentication ile güvenli E-Ticaret Backend API'si"
    });
    
    // Swagger'da JWT Token girişi için ayar
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT Token'ınızı buraya girin."
    });
    
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ===============================================
// 6️⃣ VERİTABANINI BAŞLAT (Seed Data için)
// ===============================================
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// ===============================================
// 7️⃣ MİDDLEWARE PİPELİNE
// ===============================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "E-Ticaret API v1");
        c.RoutePrefix = string.Empty; // Ana sayfada Swagger açılsın
    });
}

// Sıralama önemli! Önce Authentication, sonra Authorization
app.UseAuthentication(); // Kim olduğunu doğrula
app.UseAuthorization();  // Ne yapabileceğini kontrol et

app.MapControllers();

Console.WriteLine("🚀 E-Ticaret API başlatıldı!");
Console.WriteLine("📚 Swagger: http://localhost:5000");
Console.WriteLine("🔐 Varsayılan Admin: admin / admin123");

app.Run();
