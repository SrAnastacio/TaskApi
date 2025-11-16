using TaskApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- Serviços (Add...) ---
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TasksDb"));

builder.Services.AddSwaggerGen();  // <-- funciona com 6.6.2

var app = builder.Build();

// --- Pipeline (Use...) ---
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();           // <-- Habilita /openapi/v1.json
    app.UseSwagger();
    app.UseSwaggerUI();        // <-- Habilita a interface do Swagger
    
}

app.UseHttpsRedirection();

// *** Aqui adicionamos as rotas do MVC ***
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Mantém suas rotas de API funcionando automaticamente:
app.MapControllers();

app.Run();


// A ordem correta é:

// ✔ 1️⃣ criar o builder
// ✔ 2️⃣ adicionar serviços
// ✔ 3️⃣ buildar o app
// ✔ 4️⃣ configurar o pipeline
// ✔ 5️⃣ Mapear rotas MVC + API
// ✔ 6️⃣ rodar