var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="UTF-8" />
  <title>Actividad 02 - Ejecución en .NET</title>
  <style>
    body { font-family: Arial, sans-serif; margin: 24px; background: #f4f6f9; color: #1e293b; }
    .card { background: #fff; border: 1px solid #cbd5e1; border-radius: 8px; padding: 16px; margin-bottom: 16px; }
    button { padding: 8px 14px; border: 0; border-radius: 6px; background: #0f766e; color: #fff; cursor: pointer; font-weight: bold; }
    button:hover { background: #115e59; }
    pre { background: #0f172a; color: #e2e8f0; padding: 12px; border-radius: 6px; overflow-x: auto; }
  </style>
</head>
<body>
  <h1>Actividad 02 – Patrones de Diseño en .NET (Web)</h1>

  <div class="card">
    <h2>Caso 1: Singleton (Configuración de la farmacia)</h2>
    <button onclick="ejecutar('caso1')">Ejecutar Caso 1</button>
    <pre id="out-caso1">Haz clic en "Ejecutar Caso 1"...</pre>
  </div>

  <div class="card">
    <h2>Caso 2: Factory Method (Avisos del consultorio)</h2>
    <button onclick="ejecutar('caso2')">Ejecutar Caso 2</button>
    <pre id="out-caso2">Haz clic en "Ejecutar Caso 2"...</pre>
  </div>

  <div class="card">
    <h2>Caso 3: Observer (Stock de la ferretería)</h2>
    <button onclick="ejecutar('caso3')">Ejecutar Caso 3</button>
    <pre id="out-caso3">Haz clic en "Ejecutar Caso 3"...</pre>
  </div>

  <script>
    async function ejecutar(caso) {
      const res = await fetch(`/api/${caso}`);
      const texto = await res.text();
      document.getElementById(`out-${caso}`).textContent = texto;
    }
  </script>
</body>
</html>
""", "text/html"));

app.MapGet("/api/caso1", () =>
{
    var sb = new System.Text.StringBuilder();
    var ventas = new ModuloVentasCaso1();
    var reportes = new ModuloReportesCaso1();
    var administracion = new ModuloAdministracionCaso1();

    administracion.CambiarImpuesto(0.15m);
    sb.AppendLine($"Lecturas de disco realizadas: {ConfiguracionCaso1.LecturasDisco}");
    sb.AppendLine(reportes.Encabezado());
    sb.AppendLine(ventas.TotalConImpuesto(100m).ToString("0.00"));
    return Results.Text(sb.ToString());
});

app.MapGet("/api/caso2", () =>
{
    var sb = new System.Text.StringBuilder();
    void Log(string m) => sb.AppendLine(m);

    var servicio = new ServicioCitasCaso2(new FabricaNotificadorCaso2(), Log);
    servicio.ConfirmarCita("Ana Rojas", "ana@correo.com", "correo");
    servicio.ConfirmarCita("Luis Vaca", "70012345", "sms");
    servicio.CancelarCita("Marta Suárez", "76054321", "whatsapp");
    servicio.ConfirmarCita("Pedro Justiniano", "pedro_j", "telegram");

    try
    {
        servicio.ConfirmarCita("Carlos Paz", "carlos_p", "paloma");
    }
    catch (ArgumentException ex)
    {
        sb.AppendLine($"[Error] {ex.Message}");
    }

    return Results.Text(sb.ToString());
});

app.MapGet("/api/caso3", () =>
{
    var sb = new System.Text.StringBuilder();
    void Log(string m) => sb.AppendLine(m);

    var cemento = new ProductoCaso3("Cemento 50 kg", stock: 12, stockMinimo: 10, Log);
    var compras = new AreaComprasCaso3(Log);
    var panel = new PanelGerenteCaso3(Log);
    var bitacora = new BitacoraCaso3(Log);
    var proveedor = new NotificadorProveedorCaso3("proveedor@cementera.com", Log);

    cemento.Suscribir(compras);
    cemento.Suscribir(panel);
    cemento.Suscribir(bitacora);
    cemento.Suscribir(proveedor);

    sb.AppendLine("--- Venta 1 (stock baja a 11) ---");
    cemento.Vender(1);

    sb.AppendLine("--- Venta 2 (stock baja a 8, alerta con todos) ---");
    cemento.Vender(3);

    cemento.Desuscribir(panel);
    sb.AppendLine("--- Venta 3 (stock baja a 5, sin panel del gerente) ---");
    cemento.Vender(3);

    return Results.Text(sb.ToString());
});

app.Run();

// ================= CASO 1: SINGLETON =================
public sealed class ConfiguracionCaso1
{
    private static readonly Lazy<ConfiguracionCaso1> _instancia = new(() => new ConfiguracionCaso1());
    public static int LecturasDisco { get; private set; }
    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    private ConfiguracionCaso1() { LecturasDisco++; }
    public static ConfiguracionCaso1 Instancia => _instancia.Value;
}

public class ModuloVentasCaso1
{
    private readonly ConfiguracionCaso1 config = ConfiguracionCaso1.Instancia;
    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportesCaso1
{
    private readonly ConfiguracionCaso1 config = ConfiguracionCaso1.Instancia;
    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracionCaso1
{
    private readonly ConfiguracionCaso1 config = ConfiguracionCaso1.Instancia;
    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}

// ================= CASO 2: FACTORY METHOD =================
public interface INotificadorCanalCaso2
{
    void Enviar(string contacto, string mensaje, Action<string> log);
}

public class NotificadorCorreoCaso2 : INotificadorCanalCaso2
{
    public void Enviar(string contacto, string mensaje, Action<string> log)
    {
        log("Conectando al servidor de correo...");
        log($"Correo a {contacto}: {mensaje}");
    }
}

public class NotificadorSmsCaso2 : INotificadorCanalCaso2
{
    public void Enviar(string contacto, string mensaje, Action<string> log)
    {
        string corto = mensaje.Length > 40 ? mensaje[..40] : mensaje;
        log($"SMS a {contacto}: {corto}");
    }
}

public class NotificadorWhatsAppCaso2 : INotificadorCanalCaso2
{
    public void Enviar(string contacto, string mensaje, Action<string> log)
        => log($"WhatsApp a +591{contacto}: {mensaje}");
}

public class NotificadorTelegramCaso2 : INotificadorCanalCaso2
{
    public void Enviar(string contacto, string mensaje, Action<string> log)
        => log($"Telegram a @{contacto}: {mensaje}");
}

public abstract class CreadorNotificadorCaso2
{
    public abstract INotificadorCanalCaso2 CrearNotificador(string canal);
}

public class FabricaNotificadorCaso2 : CreadorNotificadorCaso2
{
    public override INotificadorCanalCaso2 CrearNotificador(string canal) => canal?.ToLowerInvariant() switch
    {
        "correo" => new NotificadorCorreoCaso2(),
        "sms" => new NotificadorSmsCaso2(),
        "whatsapp" => new NotificadorWhatsAppCaso2(),
        "telegram" => new NotificadorTelegramCaso2(),
        _ => throw new ArgumentException($"El canal '{canal}' no existe.")
    };
}

public class ServicioCitasCaso2(CreadorNotificadorCaso2 fabrica, Action<string> log)
{
    public void ConfirmarCita(string paciente, string contacto, string canal)
        => fabrica.CrearNotificador(canal).Enviar(contacto, $"Estimado/a {paciente}, su cita fue confirmada.", log);

    public void CancelarCita(string paciente, string contacto, string canal)
        => fabrica.CrearNotificador(canal).Enviar(contacto, $"Estimado/a {paciente}, su cita fue cancelada.", log);
}

// ================= CASO 3: OBSERVER =================
public interface IObservadorStockCaso3
{
    void Actualizar(string producto, int stock);
}

public class AreaComprasCaso3(Action<string> log) : IObservadorStockCaso3
{
    public void Actualizar(string producto, int stock)
        => log($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerenteCaso3(Action<string> log) : IObservadorStockCaso3
{
    public void Actualizar(string producto, int stock)
        => log($"[Panel] Alerta: {producto} con stock {stock}");
}

public class BitacoraCaso3(Action<string> log) : IObservadorStockCaso3
{
    public void Actualizar(string producto, int stock)
        => log($"[Bitácora] {DateTime.Now:HH:mm} Stock bajo de {producto}: {stock}");
}

public class NotificadorProveedorCaso3(string correo, Action<string> log) : IObservadorStockCaso3
{
    public void Actualizar(string producto, int stock)
        => log($"[Proveedor -> {correo}] Solicitud para '{producto}' (stock: {stock})");
}

public class ProductoCaso3(string nombre, int stock, int stockMinimo, Action<string> log)
{
    private readonly List<IObservadorStockCaso3> _obs = [];
    public string Nombre { get; } = nombre;
    public int Stock { get; private set; } = stock;
    public int StockMinimo { get; } = stockMinimo;

    public void Suscribir(IObservadorStockCaso3 o) { if (!_obs.Contains(o)) _obs.Add(o); }
    public void Desuscribir(IObservadorStockCaso3 o) => _obs.Remove(o);

    public void Vender(int cantidad)
    {
        Stock -= cantidad;
        if (Stock < StockMinimo)
            foreach (var o in _obs) o.Actualizar(Nombre, Stock);
    }
}
