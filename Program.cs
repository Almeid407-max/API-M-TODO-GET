using ExoApi.Contexts;
using ExoApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Conexão com o banco
string connectionString = builder.Configuration.GetConnectionString("ExoApiDatabase")!;

builder.Services.AddDbContext<ExoContext>(options => 
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// 2. Adiciona os controladores
builder.Services.AddControllers();

// 3. Injeção de dependência dos repositórios
builder.Services.AddTransient<ProjetoRepository>();
builder.Services.AddTransient<UsuarioRepository>();

var app = builder.Build();

// 4. Mapeamento simplificado (Forma correta para .NET moderno)
app.MapControllers();

app.Run();