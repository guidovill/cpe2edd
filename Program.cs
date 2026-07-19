using System.Text;
using AuditorioCongresoGuido;

Console.OutputEncoding = Encoding.UTF8;
Console.Title = "Sistema de asignación de asientos";

SistemaAuditorio sistema = new();
bool continuar = true;

while (continuar)
{
    Console.Clear();

    Console.WriteLine("==================================================");
    Console.WriteLine(" SISTEMA DE ASIGNACIÓN DE ASIENTOS DE AUDITORIO");
    Console.WriteLine("==================================================");
    Console.WriteLine("Capacidad máxima: 100 asientos");
    Console.WriteLine($"Registrados: {sistema.TotalRegistrados}");
    Console.WriteLine($"En espera: {sistema.TotalEnEspera}");
    Console.WriteLine($"Con asiento: {sistema.TotalIngresados}");
    Console.WriteLine($"Disponibles: {sistema.AsientosDisponibles}");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine("1. Registrar asistente");
    Console.WriteLine("2. Procesar siguiente ingreso");
    Console.WriteLine("3. Visualizar las dos colas");
    Console.WriteLine("4. Consultar asistente por cédula");
    Console.WriteLine("5. Mostrar reporte general");
    Console.WriteLine("0. Salir");
    Console.WriteLine("==================================================");

    int opcion = LeerEntero(
        "Seleccione una opción: ",
        0,
        5);

    Console.Clear();

    switch (opcion)
    {
        case 1:
            RegistrarAsistente(sistema);
            break;

        case 2:
            ProcesarIngreso(sistema);
            break;

        case 3:
            Console.WriteLine(sistema.VisualizarColas());
            MostrarTiempoOperacion(sistema);
            Pausar();
            break;

        case 4:
            ConsultarAsistente(sistema);
            break;

        case 5:
            Console.WriteLine(sistema.GenerarReporteGeneral());
            MostrarTiempoOperacion(sistema);
            Pausar();
            break;

        case 0:
            continuar = false;
            break;
    }
}

Console.Clear();
Console.WriteLine("==================================================");
Console.WriteLine("Programa finalizado correctamente.");
Console.WriteLine(
    $"Tiempo total de ejecución: " +
    $"{sistema.TiempoTotalProgramaMs:F4} milisegundos");
Console.WriteLine("==================================================");

static void RegistrarAsistente(SistemaAuditorio sistema)
{
    Console.WriteLine("REGISTRO DE ASISTENTE");
    Console.WriteLine("--------------------------------------------------");

    string cedula = LeerTexto("Ingrese la cédula: ");
    string nombre = LeerTexto("Ingrese el nombre completo: ");

    int registrador = LeerEntero(
        "Seleccione registrador 1 o 2: ",
        1,
        2);

    bool registrado = sistema.RegistrarAsistente(
        cedula,
        nombre,
        registrador,
        out string mensaje);

    Console.WriteLine();
    Console.WriteLine(
        registrado
            ? "REGISTRO EXITOSO"
            : "NO SE PUDO REALIZAR EL REGISTRO");

    Console.WriteLine(mensaje);
    MostrarTiempoOperacion(sistema);
    Pausar();
}

static void ProcesarIngreso(SistemaAuditorio sistema)
{
    Console.WriteLine("PROCESAR SIGUIENTE INGRESO");
    Console.WriteLine("--------------------------------------------------");

    bool procesado =
        sistema.ProcesarSiguienteIngreso(out string mensaje);

    Console.WriteLine(
        procesado
            ? "ASIENTO ASIGNADO"
            : "OPERACIÓN NO REALIZADA");

    Console.WriteLine(mensaje);
    MostrarTiempoOperacion(sistema);
    Pausar();
}

static void ConsultarAsistente(SistemaAuditorio sistema)
{
    Console.WriteLine("CONSULTA DE ASISTENTE");
    Console.WriteLine("--------------------------------------------------");

    string cedula = LeerTexto("Ingrese la cédula a consultar: ");

    Console.WriteLine();
    Console.WriteLine(sistema.ConsultarPorCedula(cedula));
    MostrarTiempoOperacion(sistema);
    Pausar();
}

static int LeerEntero(
    string mensaje,
    int valorMinimo,
    int valorMaximo)
{
    while (true)
    {
        Console.Write(mensaje);
        string? entrada = Console.ReadLine();

        if (int.TryParse(entrada, out int valor) &&
            valor >= valorMinimo &&
            valor <= valorMaximo)
        {
            return valor;
        }

        Console.WriteLine(
            $"Ingrese un número entre {valorMinimo} y {valorMaximo}.");
    }
}

static string LeerTexto(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        string texto = Console.ReadLine()?.Trim() ?? string.Empty;

        if (!string.IsNullOrWhiteSpace(texto))
        {
            return texto;
        }

        Console.WriteLine("Este campo no puede quedar vacío.");
    }
}

static void MostrarTiempoOperacion(SistemaAuditorio sistema)
{
    Console.WriteLine();
    Console.WriteLine(
        $"Tiempo de la operación: " +
        $"{sistema.UltimoTiempoOperacionMs:F4} milisegundos");
}

static void Pausar()
{
    Console.WriteLine();
    Console.WriteLine("Presione ENTER para continuar...");
    Console.ReadLine();
}
