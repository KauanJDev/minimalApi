using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using minimalApi.Domain.DTOs;
using minimalApi.Domain.Entities;
using minimalApi.Domain.Enuns;
using minimalApi.Domain.ModelViews;
using minimalApi.Domain.Services;
using minimalApi.Infraestructure.DB;
using minimalApi.Infraestructure.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

#region Builder
var builder = WebApplication.CreateSlimBuilder(args);


var key = builder.Configuration.GetSection("Jwt").ToString();
if (string.IsNullOrEmpty(key))
    key = "123456";

builder.Services.AddAuthentication(option => {
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IVeicleService, VeicleService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});
builder.Services.Configure<RouteOptions>(options =>
      options.SetParameterPolicy<RegexInlineRouteConstraint>("regex"));

var app = builder.Build();
#endregion

#region Home
app.MapGet("/", () => Results.Json(new Home())).WithTags("Home");
#endregion

#region Admins
string GenKey(Admin admin)
{
    if(string.IsNullOrEmpty(key))
        return string.Empty;

    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

    var claim = new List<Claim>()
    {
        new Claim("Email", admin.Email),
        new Claim("Perfil", admin.Perfil),
        new Claim(ClaimTypes.Role, admin.Perfil)
    };

    var token = new JwtSecurityToken(
        claims: claim,
        expires: DateTime.Now.AddDays(1),
        signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}

app.MapGet("/admin", ([FromQuery] int? page, IAdminService adminService) =>
{
    var adms = new List<AdminModelView>();
    var admins= adminService.All(page);

    foreach (var admin in admins)
    {
        adms.Add(new AdminModelView
        {
            Id = admin.Id,
            Perfil = admin.Perfil,
            Email = admin.Email
        });
    }

    return Results.Ok(adms);
}).RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
.WithTags("Admin");

app.MapGet("/admin/{id}", ([FromRoute] int id, IAdminService adminService) =>
{
    var admin = adminService.Get(id);

    if (admin == null)
        return Results.NotFound();

    return Results.Ok(new AdminModelView
    {
        Id = admin.Id,
        Perfil = admin.Perfil,
        Email = admin.Email
    });

})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
.WithTags("Admin");

app.MapPost("/login", ([FromBody]LoginDTO loginDTO, IAdminService adminService) =>
{
    var adm = adminService.Login(loginDTO);
    if (adm != null)
    {
        string token = GenKey(adm);
        return Results.Ok(new AdminLogged
        {
            Email = adm.Email,
            Perfil = adm.Perfil,
            Token = token
        });
    }
    else
        return Results.Unauthorized();
}).WithTags("Admin");

app.MapPost("/admin", ([FromBody] AdminDTO adminDTO, IAdminService adminService) =>
{
    var validationResults = new ValidationError
    {
        Messages = new List<string>()
    };

    if (adminDTO.Perfil == null)
    {
        validationResults.Messages.Add("Username is required.");
    }
    if (string.IsNullOrWhiteSpace(adminDTO.Password))
    {
        validationResults.Messages.Add("Password is required.");
    }
    if (string.IsNullOrWhiteSpace(adminDTO.Email) || !adminDTO.Email.Contains("@"))
    {
        validationResults.Messages.Add("A valid Email is required.");
    }
    if (validationResults.Messages.Count > 0)
    {
        return Results.BadRequest(validationResults);
    }
    var admin = new Admin
    {
        Perfil = adminDTO.Perfil.ToString() ?? Perfil.Edit.ToString(),
        Password = adminDTO.Password,
        Email = adminDTO.Email
    };

    adminService.Create(admin);

    return Results.Created($"/admin/{admin.Id}", new AdminModelView
    {
        Id = admin.Id,
        Perfil = admin.Perfil,
        Email = admin.Email
    });

})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
.WithTags("Admin");
#endregion

#region Veicles
static ValidationError validationDTO(VeicleDTO veicleDTO)
{
    var validationResults = new ValidationError
    {
        Messages = new List<string>()  
    };

    if (string.IsNullOrWhiteSpace(veicleDTO.Name))
    {
        validationResults.Messages.Add("Name is required.");
    }
    if (string.IsNullOrWhiteSpace(veicleDTO.Mark))
    {
        validationResults.Messages.Add("Mark is required.");
    }
    if (veicleDTO.Year <= 1950)
    {
        validationResults.Messages.Add("Year must be greater than 1950.");
    }
    return validationResults;
}

app.MapPost("/veicles", ([FromBody]VeicleDTO veicleDTO, IVeicleService veicleService) =>
{
    var validationResults = validationDTO(veicleDTO);

    if (validationResults.Messages.Count > 0)
    {
        return Results.BadRequest(validationResults);
    }

    var veicle = new Veicle
    {
        Name = veicleDTO.Name,
        Mark = veicleDTO.Mark,
        Year = veicleDTO.Year
    };
    veicleService.Create(veicle);
    return Results.Created($"/veicles/{veicle.Id}", veicle);
})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute { Roles = "Adm,Edit" })
.WithTags("Veicles");

app.MapGet("/veicles", ([FromQuery]int? page, IVeicleService veicleService) =>
{
    var veicles = veicleService.All(page);

    return Results.Ok(veicles);
}).RequireAuthorization().WithTags("Veicles");

app.MapGet("/veicles/{id}", ([FromRoute] int id, IVeicleService veicleService) =>
{
    var veicles = veicleService.Get(id);

    if (veicles == null)
        return Results.NotFound();

    return Results.Ok(veicles);

})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute { Roles = "Adm,Edit" })
.WithTags("Veicles");

app.MapPut("/veicles/{id}", ([FromRoute] int id, VeicleDTO veicleDTO, IVeicleService veicleService) =>
{   
    var veicles = veicleService.Get(id);

    if (veicles == null)
        return Results.NotFound();

    var validationResults = validationDTO(veicleDTO);
    if (validationResults.Messages.Count > 0)
    {
        return Results.BadRequest(validationResults);
    }


    veicles.Name = veicleDTO.Name;
    veicles.Mark = veicleDTO.Mark;
    veicles.Year = veicleDTO.Year;
    veicleService.Update(veicles);
    return Results.Ok(veicles);

})
.RequireAuthorization()
.RequireAuthorization(new AuthorizeAttribute { Roles = "Adm,Edit" })
.WithTags("Veicles");

app.MapDelete("/veicles/{id}", ([FromRoute] int id, IVeicleService veicleService) =>
{
    var veicles = veicleService.Get(id);

    if (veicles == null)
        return Results.NotFound();

    veicleService.Delete(veicles);

    return Results.NoContent();

}).RequireAuthorization().WithTags("Veicles");
#endregion

#region App
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.Run();

public partial class Program { }

#endregion