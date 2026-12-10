// --- Ejecución y prueba del cambio requerido ---
var ventas = new ModuloVentas();
var reportes = new ModuloReportes();
var administracion = new ModuloAdministracion();

administracion.CambiarImpuesto(0.15m);

Console.WriteLine(reportes.Encabezado());
Console.WriteLine(ventas.TotalConImpuesto(100m));

// --- Implementación del patrón Singleton ---
public sealed class Configuracion
{
    private static readonly Lazy<Configuracion> _instancia =
        new Lazy<Configuracion>(() => new Configuracion());

    public string Sucursal { get; set; } = "Central";
    public decimal Impuesto { get; set; } = 0.13m;

    private Configuracion()
    {
        Console.WriteLine("Leyendo configuración del disco...");
    }

    public static Configuracion Instancia => _instancia.Value;
}

public class ModuloVentas
{
    private readonly Configuracion config = Configuracion.Instancia;

    public decimal TotalConImpuesto(decimal importe) => importe * (1 + config.Impuesto);
}

public class ModuloReportes
{
    private readonly Configuracion config = Configuracion.Instancia;

    public string Encabezado() => $"Sucursal {config.Sucursal} - impuesto {config.Impuesto:P0}";
}

public class ModuloAdministracion
{
    private readonly Configuracion config = Configuracion.Instancia;

    public void CambiarImpuesto(decimal nuevo) => config.Impuesto = nuevo;
}
