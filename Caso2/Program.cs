// --- Ejecución y prueba del cambio requerido ---
var servicio = new ServicioCitas(new FabricaNotificador());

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
    Console.WriteLine($"[Error] {ex.Message}");
}

// --- Implementación del patrón Factory Method ---
public interface INotificadorCanal
{
    void Enviar(string contacto, string mensaje);
}

public class NotificadorCorreo : INotificadorCanal
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine("Conectando al servidor de correo...");
        Console.WriteLine($"Correo a {contacto}: {mensaje}");
    }
}

public class NotificadorSms : INotificadorCanal
{
    public void Enviar(string contacto, string mensaje)
    {
        string corto = mensaje.Length > 40 ? mensaje.Substring(0, 40) : mensaje;
        Console.WriteLine($"SMS a {contacto}: {corto}");
    }
}

public class NotificadorWhatsApp : INotificadorCanal
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine($"WhatsApp a +591{contacto}: {mensaje}");
    }
}

public class NotificadorTelegram : INotificadorCanal
{
    public void Enviar(string contacto, string mensaje)
    {
        Console.WriteLine($"Telegram a @{contacto}: {mensaje}");
    }
}

public abstract class CreadorNotificador
{
    public abstract INotificadorCanal CrearNotificador(string canal);
}

public class FabricaNotificador : CreadorNotificador
{
    public override INotificadorCanal CrearNotificador(string canal)
    {
        return canal?.ToLowerInvariant() switch
        {
            "correo" => new NotificadorCorreo(),
            "sms" => new NotificadorSms(),
            "whatsapp" => new NotificadorWhatsApp(),
            "telegram" => new NotificadorTelegram(),
            _ => throw new ArgumentException($"El canal de notificación '{canal}' no existe o no está soportado.")
        };
    }
}

public class ServicioCitas
{
    private readonly CreadorNotificador _fabrica;

    public ServicioCitas(CreadorNotificador fabrica)
    {
        _fabrica = fabrica;
    }

    public void ConfirmarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue confirmada.";
        INotificadorCanal notificador = _fabrica.CrearNotificador(canal);
        notificador.Enviar(contacto, mensaje);
    }

    public void CancelarCita(string paciente, string contacto, string canal)
    {
        string mensaje = $"Estimado/a {paciente}, su cita fue cancelada.";
        INotificadorCanal notificador = _fabrica.CrearNotificador(canal);
        notificador.Enviar(contacto, mensaje);
    }
}
