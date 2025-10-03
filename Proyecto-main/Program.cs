using Microsoft.EntityFrameworkCore;
using Proyecto_main.Data; // importa tu DbContext

var builder = WebApplication.CreateBuilder(args);

// Configurar Kestrel para escuchar en el puerto 5000
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000);
});

// 🔹 Agregar DbContext con MariaDB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(11, 0, 3)) // cambia si tu MariaDB es otra versión
    )
);

// Agregar servicios de controllers
builder.Services.AddControllers();

var app = builder.Build();

// Mapear controllers
app.MapControllers();

app.Run();
