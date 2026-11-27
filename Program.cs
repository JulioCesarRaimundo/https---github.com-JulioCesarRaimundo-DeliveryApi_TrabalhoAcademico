using DeliveryApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Um único "banco em memória" compartilhado por todos os controllers
builder.Services.AddSingleton<BancoEmMemoria>();

// Libera chamadas vindas de sites de teste de API (CORS)
builder.Services.AddCors(opcoes =>
{
    opcoes.AddDefaultPolicy(politica =>
        politica.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();
app.MapControllers();

app.Run();
