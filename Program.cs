using TaskApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração da Política CORS para Desenvolvimento
// Esta política permite que qualquer frontend consuma a API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// --- Serviços (Add...) ---
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

// Usando banco de dados em memória para demonstração
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TasksDb"));

builder.Services.AddSwaggerGen();  // <-- funciona com 6.6.2

var app = builder.Build();

// --- Pipeline (Use...) ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();        // <-- Habilita a interface do Swagger
}

app.UseHttpsRedirection();

// Habilita a política CORS. Deve vir antes de app.MapControllers()
app.UseCors("AllowAll");

// *** Aqui adicionamos as rotas do MVC ***
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Mantém suas rotas de API funcionando automaticamente:
app.MapControllers();

app.Run();