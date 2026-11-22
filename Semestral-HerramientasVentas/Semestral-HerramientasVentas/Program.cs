using HerramientasVentas.Data;
using HerramientasVentas.Events;
using HerramientasVentas.Middleware;
using HerramientasVentas.Services;
using Microsoft.OpenApi;   // si usas Swashbuckle 6.6.2, cambia a: Microsoft.OpenApi.Models

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IHerramientaRepository, SqlHerramientaRepository>();
builder.Services.AddSingleton<IHerramientaService, HerramientaService>();
builder.Services.AddSingleton<HerramientaEventosLogger>();
builder.Services.AddControllers();

// CORS: permite que el HTML llame a la API aunque esté en otro origen
builder.Services.AddCors(o => o.AddPolicy("Todo",
    p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

// SWAGGER: registro del generador
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Ventas de Herramientas",
        Version = "v1",
        Description = "CRUD de herramientas con marca, tipo y precio."
    });

    var xml = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
    if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

var app = builder.Build();

var servicio = app.Services.GetRequiredService<IHerramientaService>();
app.Services.GetRequiredService<HerramientaEventosLogger>().Suscribir(servicio);

app.UseMiddleware<ExceptionMiddleware>();

// SWAGGER: página en /swagger y JSON en /swagger/v1/swagger.json
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Herramientas v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("Todo");        // CORS
app.UseDefaultFiles();      // HTML: usa wwwroot/index.html como página de inicio
app.UseStaticFiles();       // HTML: permite servir archivos de wwwroot
app.MapControllers();

app.Run();