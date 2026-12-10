// --- Ejecución y prueba del cambio requerido ---
var cemento = new Producto("Cemento 50 kg", stock: 12, stockMinimo: 10);
var compras = new AreaCompras();
var panel = new PanelGerente();
var bitacora = new Bitacora();
var proveedor = new NotificadorProveedor("proveedor@cementera.com");

cemento.Suscribir(compras);
cemento.Suscribir(panel);
cemento.Suscribir(bitacora);
cemento.Suscribir(proveedor);

Console.WriteLine("--- Primera venta (baja a 11, no supera mínimo) ---");
cemento.Vender(1);

Console.WriteLine("--- Segunda venta (baja a 8, dispara alertas con todos) ---");
cemento.Vender(3);

// El panel del gerente deja de recibir avisos en tiempo de ejecución
cemento.Desuscribir(panel);

Console.WriteLine("--- Tercera venta (baja a 5, sin alertas del panel del gerente) ---");
cemento.Vender(3);

// --- Implementación del patrón Observer ---
public interface IObservadorStock
{
    void Actualizar(string producto, int stock);
}

public class AreaCompras : IObservadorStock
{
    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Compras] Pedir reposición de {producto} (quedan {stock})");
}

public class PanelGerente : IObservadorStock
{
    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Panel] Alerta: {producto} con stock {stock}");
}

public class Bitacora : IObservadorStock
{
    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Bitácora] {DateTime.Now:HH:mm} Stock bajo de {producto}: {stock}");
}

public class NotificadorProveedor : IObservadorStock
{
    private readonly string _correoProveedor;

    public NotificadorProveedor(string correoProveedor)
    {
        _correoProveedor = correoProveedor;
    }

    public void Actualizar(string producto, int stock)
        => Console.WriteLine($"[Proveedor -> {_correoProveedor}] Solicitud de cotización/envío para '{producto}' (stock actual: {stock})");
}

public class Producto
{
    private readonly List<IObservadorStock> _observadores = new List<IObservadorStock>();

    public string Nombre { get; }
    public int Stock { get; private set; }
    public int StockMinimo { get; }

    public Producto(string nombre, int stock, int stockMinimo)
    {
        Nombre = nombre;
        Stock = stock;
        StockMinimo = stockMinimo;
    }

    public void Suscribir(IObservadorStock observador)
    {
        if (!_observadores.Contains(observador))
            _observadores.Add(observador);
    }

    public void Desuscribir(IObservadorStock observador)
    {
        _observadores.Remove(observador);
    }

    private void NotificarStockBajo()
    {
        foreach (var observador in _observadores)
        {
            observador.Actualizar(Nombre, Stock);
        }
    }

    public void Vender(int cantidad)
    {
        Stock -= cantidad;

        if (Stock < StockMinimo)
        {
            NotificarStockBajo();
        }
    }
}
