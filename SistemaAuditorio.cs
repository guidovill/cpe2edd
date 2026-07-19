using System.Diagnostics;
using System.Text;

namespace AuditorioCongresoGuido;

public sealed class SistemaAuditorio
{
    private const int CapacidadMaxima = 100;

    private readonly Queue<Asistente> colaRegistrador1 = new();
    private readonly Queue<Asistente> colaRegistrador2 = new();
    private readonly List<Asistente> asistentesIngresados = new();

    private readonly Stopwatch tiempoTotalPrograma = Stopwatch.StartNew();

    private int siguienteNumeroLlegada = 1;
    private int siguienteNumeroAsiento = 1;

    public double UltimoTiempoOperacionMs { get; private set; }

    public int TotalEnEspera =>
        colaRegistrador1.Count + colaRegistrador2.Count;

    public int TotalIngresados =>
        asistentesIngresados.Count;

    public int TotalRegistrados =>
        TotalEnEspera + TotalIngresados;

    public int AsientosDisponibles =>
        CapacidadMaxima - TotalRegistrados;

    public double TiempoTotalProgramaMs =>
        tiempoTotalPrograma.Elapsed.TotalMilliseconds;

    public bool RegistrarAsistente(
        string cedula,
        string nombre,
        int numeroRegistrador,
        out string mensaje)
    {
        Stopwatch tiempoOperacion = Stopwatch.StartNew();

        try
        {
            cedula = cedula.Trim();
            nombre = nombre.Trim();

            if (AsientosDisponibles <= 0)
            {
                mensaje = "No existen asientos disponibles. El auditorio está completo.";
                return false;
            }

            if (numeroRegistrador is not (1 or 2))
            {
                mensaje = "El registrador debe ser 1 o 2.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cedula))
            {
                mensaje = "La cédula no puede estar vacía.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                mensaje = "El nombre no puede estar vacío.";
                return false;
            }

            if (ExisteCedula(cedula))
            {
                mensaje = "Ya existe un asistente registrado con esa cédula.";
                return false;
            }

            Asistente asistente = new(
                siguienteNumeroLlegada,
                cedula,
                nombre,
                numeroRegistrador);

            siguienteNumeroLlegada++;

            if (numeroRegistrador == 1)
            {
                colaRegistrador1.Enqueue(asistente);
            }
            else
            {
                colaRegistrador2.Enqueue(asistente);
            }

            mensaje =
                $"Asistente registrado correctamente.\n" +
                $"Número general de llegada: {asistente.NumeroLlegada:000}\n" +
                $"Cola asignada: registrador {numeroRegistrador}.";

            return true;
        }
        finally
        {
            FinalizarMedicion(tiempoOperacion);
        }
    }

    public bool ProcesarSiguienteIngreso(out string mensaje)
    {
        Stopwatch tiempoOperacion = Stopwatch.StartNew();

        try
        {
            if (colaRegistrador1.Count == 0 &&
                colaRegistrador2.Count == 0)
            {
                mensaje = "No existen asistentes esperando para ingresar.";
                return false;
            }

            if (siguienteNumeroAsiento > CapacidadMaxima)
            {
                mensaje = "No existen asientos disponibles.";
                return false;
            }

            Queue<Asistente> colaSeleccionada;

            if (colaRegistrador1.Count == 0)
            {
                colaSeleccionada = colaRegistrador2;
            }
            else if (colaRegistrador2.Count == 0)
            {
                colaSeleccionada = colaRegistrador1;
            }
            else
            {
                Asistente primeroCola1 = colaRegistrador1.Peek();
                Asistente primeroCola2 = colaRegistrador2.Peek();

                colaSeleccionada =
                    primeroCola1.NumeroLlegada <= primeroCola2.NumeroLlegada
                        ? colaRegistrador1
                        : colaRegistrador2;
            }

            Asistente siguienteAsistente = colaSeleccionada.Dequeue();

            siguienteAsistente.AsignarAsiento(siguienteNumeroAsiento);
            siguienteNumeroAsiento++;

            asistentesIngresados.Add(siguienteAsistente);

            mensaje =
                $"Ingreso procesado correctamente.\n" +
                $"Asistente: {siguienteAsistente.Nombre}\n" +
                $"Número de llegada: {siguienteAsistente.NumeroLlegada:000}\n" +
                $"Asiento asignado: {siguienteAsistente.NumeroAsiento:000}\n" +
                $"Registrado por la persona: {siguienteAsistente.Registrador}.";

            return true;
        }
        finally
        {
            FinalizarMedicion(tiempoOperacion);
        }
    }

    public string VisualizarColas()
    {
        Stopwatch tiempoOperacion = Stopwatch.StartNew();

        try
        {
            StringBuilder resultado = new();

            resultado.AppendLine("==============================================");
            resultado.AppendLine("       ESTADO ACTUAL DE LAS DOS COLAS");
            resultado.AppendLine("==============================================");

            AgregarContenidoCola(
                resultado,
                "COLA DEL REGISTRADOR 1",
                colaRegistrador1);

            AgregarContenidoCola(
                resultado,
                "COLA DEL REGISTRADOR 2",
                colaRegistrador2);

            resultado.AppendLine("----------------------------------------------");
            resultado.AppendLine($"Total esperando: {TotalEnEspera}");
            resultado.AppendLine($"Total ingresados: {TotalIngresados}");
            resultado.AppendLine($"Asientos disponibles: {AsientosDisponibles}");
            resultado.AppendLine("==============================================");

            return resultado.ToString();
        }
        finally
        {
            FinalizarMedicion(tiempoOperacion);
        }
    }

    public string ConsultarPorCedula(string cedula)
    {
        Stopwatch tiempoOperacion = Stopwatch.StartNew();

        try
        {
            cedula = cedula.Trim();

            Asistente? encontrado = ObtenerTodosLosAsistentes()
                .FirstOrDefault(
                    asistente => asistente.Cedula.Equals(
                        cedula,
                        StringComparison.OrdinalIgnoreCase));

            if (encontrado is null)
            {
                return "No se encontró ningún asistente con esa cédula.";
            }

            return
                "ASISTENTE ENCONTRADO\n" +
                "----------------------------------------------\n" +
                encontrado;
        }
        finally
        {
            FinalizarMedicion(tiempoOperacion);
        }
    }

    public string GenerarReporteGeneral()
    {
        Stopwatch tiempoOperacion = Stopwatch.StartNew();

        try
        {
            StringBuilder reporte = new();

            reporte.AppendLine("==============================================");
            reporte.AppendLine("       REPORTE GENERAL DEL AUDITORIO");
            reporte.AppendLine("==============================================");
            reporte.AppendLine($"Capacidad máxima: {CapacidadMaxima}");
            reporte.AppendLine($"Total registrados: {TotalRegistrados}");
            reporte.AppendLine($"Total en espera: {TotalEnEspera}");
            reporte.AppendLine($"Total con asiento asignado: {TotalIngresados}");
            reporte.AppendLine($"Asientos disponibles: {AsientosDisponibles}");
            reporte.AppendLine();

            reporte.AppendLine("ASISTENTES CON ASIENTO ASIGNADO");
            reporte.AppendLine("----------------------------------------------");

            if (asistentesIngresados.Count == 0)
            {
                reporte.AppendLine("Todavía no se han asignado asientos.");
            }
            else
            {
                foreach (Asistente asistente in asistentesIngresados)
                {
                    reporte.AppendLine(asistente.ToString());
                }
            }

            reporte.AppendLine("----------------------------------------------");
            reporte.AppendLine(
                $"Tiempo total de ejecución: " +
                $"{TiempoTotalProgramaMs:F4} milisegundos");

            reporte.AppendLine("==============================================");

            return reporte.ToString();
        }
        finally
        {
            FinalizarMedicion(tiempoOperacion);
        }
    }

    private bool ExisteCedula(string cedula)
    {
        return ObtenerTodosLosAsistentes()
            .Any(
                asistente => asistente.Cedula.Equals(
                    cedula,
                    StringComparison.OrdinalIgnoreCase));
    }

    private IEnumerable<Asistente> ObtenerTodosLosAsistentes()
    {
        return colaRegistrador1
            .Concat(colaRegistrador2)
            .Concat(asistentesIngresados);
    }

    private static void AgregarContenidoCola(
        StringBuilder resultado,
        string titulo,
        Queue<Asistente> cola)
    {
        resultado.AppendLine();
        resultado.AppendLine(titulo);
        resultado.AppendLine("----------------------------------------------");

        if (cola.Count == 0)
        {
            resultado.AppendLine("La cola está vacía.");
            return;
        }

        foreach (Asistente asistente in cola)
        {
            resultado.AppendLine(asistente.ToString());
        }
    }

    private void FinalizarMedicion(Stopwatch tiempoOperacion)
    {
        tiempoOperacion.Stop();
        UltimoTiempoOperacionMs =
            tiempoOperacion.Elapsed.TotalMilliseconds;
    }
}
