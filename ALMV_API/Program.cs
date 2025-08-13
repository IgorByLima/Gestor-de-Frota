using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentValidation;
using ALMV_API.Infra.Data.Context;
using ALMV_API.Domain.Entities;
using ALMV_API.Domain.DTO.Usuario;
using ALMV_API.Domain.Util;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(config =>
{
    config.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ALMV API",
        Version = "v1",
        Description = "API para gerenciamento da base de dados"
    });

    config.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = @"<b>JWT Autorização</b> <br/> 
                          Digite 'Bearer' [espaço] e em seguida colar seu token na caixa de texto abaixo.
                          <br/> <br/>
                          <b>Exemplo:</b> 'bearer 123456abcdefg...'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    config.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});


builder.Services.AddDbContext<ALMV_API_Context>();

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "AL.MV",
            ValidAudience = "AL.MV",
            IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                "{4ea4267e-eeae-4a10-8a05-8c237c13cb55}"))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Administrador", policy => policy.RequireRole("Administrador"));
    options.AddPolicy("Funcionario", policy => policy.RequireRole("Funcionario", "Administrador"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

app.UseCors(x => x
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin()
    );

#region controller usuário
app.MapPost("usuario/adcionar", (ALMV_API_Context context, UsuarioAdicionarDTO usuarioDto) =>
{
    var resultado = new UsuarioAdicionarValidatorDTO().Validate(usuarioDto);

    if (!resultado.IsValid) return Results.BadRequest(resultado.Errors.Select(error => error.ErrorMessage));

    var usuario = new Usuario
    {
        Nome = usuarioDto.Nome,
        Senha = usuarioDto.Senha.ToMD5(), //criar classe .md5 de criptografia
        Perfil = usuarioDto.Perfil,
        Login = usuarioDto.Login,
        Status = usuarioDto.StatusUsuario,
    };


    context.UsuarioSet.Add(usuario);
    context.SaveChanges();
    return Results.Created("Created", "Usuário Cadastrado com sucesso");
})
    //.RequireAuthorization()
    .WithTags("Usuário");

app.MapGet("usuario/listar", (ALMV_API_Context context) =>
{
    var listaUsuarios = context.UsuarioSet
.Select(p => new
{
    Id = p.Id,
    Login = p.Login,
    Nome = p.Nome,
    Perfil = p.Perfil,
    Status = p.Status
})
.ToList();

    return Results.Ok(listaUsuarios);
})
    //.RequireAuthorization()
    .WithTags("Usuário");

app.MapGet("usuario/listar-ativos", (ALMV_API_Context context) =>
{
    var ListaUsuariosAtivos = context.UsuarioSet
    .Where(p => ((int)p.Status) == 1)
    .Select(p => new
    {
        Id = p.Id,
        Login = p.Login,
        Nome = p.Nome,
        Perfil = p.Perfil,


    }).ToList();
    return Results.Ok(ListaUsuariosAtivos.AsEnumerable());
})
    //.RequireAuthorization()
    .WithTags("Usuário");



#endregion