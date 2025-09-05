using Financeiro.Core.Interfaces;
using Financeiro.Infrastructure;
using Financeiro.Infrastructure.Repositories;
using Financeiro.Services.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Financeiro.API.Validators;
using Financeiro.Core.DTOs;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// DI
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ITransacaoRepository, TransacaoRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<ITransacaoService, TransacaoService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();

// Controllers + FluentValidation
builder.Services.AddControllers()
    .AddNewtonsoftJson();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<TransacaoCreateDtoValidator>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware de erro simples
app.UseExceptionHandler(a => a.Run(async ctx =>
{
    ctx.Response.ContentType = "application/json";
    var problem = new { error = "Ocorreu um erro inesperado." };
    await ctx.Response.WriteAsJsonAsync(problem);
}));

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();

