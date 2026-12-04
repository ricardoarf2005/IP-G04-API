using AssetLog.Api.Data;
using AssetLog.Api.Models;
using AssetLog.Api.Models.Enums;
using AssetLog.Api.Repositories.UserRepository;
using AssetLog.Api.Repositories.EquipmentRepository;
using AssetLog.Api.Repositories.OrderRepository;
using AssetLog.Api.Repositories.TrackingRepository;
using AssetLog.Api.Services.UserService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using System.Text.Json.Serialization;
using AssetLog.Api.Services.EquipmentService;
using AssetLog.Api.Services.OrderService;
using AssetLog.Api.Services.TrackingService;
using AssetLog.Api.Services.EmailService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ITrackingRepository, TrackingRepository>();
builder.Services.AddScoped<ITrackingService, TrackingService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IEquipmentRepository, EquipmentRepository>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ItManager", policy =>
        policy.RequireRole(RoleEnum.MANAGER.ToString())
              .RequireClaim("department", DepartmentEnum.IT.ToString()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Cola apenas o token (sem 'Bearer ')."
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();


    async Task SeedUser(string name, string email, RoleEnum role, DepartmentEnum dept, TypeOfContractEnum contract)
    {
        if (await context.Users.AnyAsync(u => u.Email == email)) return;
        context.Users.Add(new User
        {
            Name = name,
            Email = email,
            Role = role,
            Department = dept,
            TypeOfContract = contract,
            IsActive = true,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123")
        });
    }

    await SeedUser("admin", "admin@example.com", RoleEnum.MANAGER, DepartmentEnum.IT, TypeOfContractEnum.PERMANENT);
    await SeedUser("Ricardo Fernandes", "ricardo_fernandes@natixis.com", RoleEnum.EMPLOYEE, DepartmentEnum.HR, TypeOfContractEnum.PERMANENT);
    await SeedUser("Beatriz Neves", "beatriz_neves@natixis.com", RoleEnum.MANAGER, DepartmentEnum.IT, TypeOfContractEnum.PERMANENT);
    await SeedUser("Joana Araújo", "joana_araujo@natixis.com", RoleEnum.EMPLOYEE, DepartmentEnum.IT, TypeOfContractEnum.PERMANENT);
    await SeedUser("Francisca Andrade", "francisca_andrade@natixis.com", RoleEnum.TRAINEE, DepartmentEnum.DEV, TypeOfContractEnum.TEMPORARY);
    await context.SaveChangesAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();