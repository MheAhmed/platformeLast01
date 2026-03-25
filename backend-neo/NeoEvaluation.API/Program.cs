using NeoEvaluation.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NeoEvaluation.API.Data;
using System.Text;
using SendGrid.Extensions.DependencyInjection;
using SendGrid;

var builder = WebApplication.CreateBuilder(args);

// --- SERVICES ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injection SendGrid CORRECTE
builder.Services.AddSendGrid(options => {
    options.ApiKey = builder.Configuration["SendGridSettings:ApiKey"];
});
builder.Services.AddScoped<IEmailService, SendGridEmailService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options => {
    options.AddPolicy("VueCorsPolicy", policy => {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

var app = builder.Build();

// --- MIDDLEWARE ---
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("VueCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// --- SEED & MIGRATION ---
using (var scope = app.Services.CreateScope()) {
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // COMMENTER CETTE LIGNE si tu as l'erreur "la relation existe déjà"
    // context.Database.Migrate(); 

    var admin = context.Utilisateurs.FirstOrDefault(u => u.Email == "admin@evaluatech.tn");
    if (admin != null) {
        admin.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Admin123");
        context.SaveChanges();
    }
}

app.Run();