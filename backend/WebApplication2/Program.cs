
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication2.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


//builder.Services.AddScoped<JwtService>();

// JWT Authentication
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    //.AddJwtBearer(options =>
//    //{
//    //    options.TokenValidationParameters = new TokenValidationParameters
//    //    {
//    //        ValidateIssuer = true,
//    //        ValidateAudience = true,
//    //        ValidateLifetime = true,
//    //        ValidateIssuerSigningKey = true,
//    //        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "RationPortal",
//    //        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "RationPortalUsers",
//    //        IssuerSigningKey = new SymmetricSecurityKey(
//    //            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ??
//    //            "YourSuperSecretKeyMinimum32Characters!!"))
//    //    };
//    //});

//builder.Services.AddAuthorization();


//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAll",
//        builder => builder
//            .AllowAnyOrigin()
//            .AllowAnyMethod()
//            .AllowAnyHeader());
//});



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()
        );
    });

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
