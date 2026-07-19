namespace AuditorioCongresoGuido;

public sealed class Asistente
{
    public int NumeroLlegada { get; }
    public string Cedula { get; }
    public string Nombre { get; }
    public int Registrador { get; }
    public DateTime HoraRegistro { get; }
    public int? NumeroAsiento { get; private set; }

    public Asistente(
        int numeroLlegada,
        string cedula,
        string nombre,
        int registrador)
    {
        NumeroLlegada = numeroLlegada;
        Cedula = cedula;
        Nombre = nombre;
        Registrador = registrador;
        HoraRegistro = DateTime.Now;
    }

    public void AsignarAsiento(int numeroAsiento)
    {
        NumeroAsiento = numeroAsiento;
    }

    public override string ToString()
    {
        string estado = NumeroAsiento.HasValue
            ? $"Asiento asignado: {NumeroAsiento.Value:000}"
            : "Estado: en espera";

        return $"Llegada: {NumeroLlegada:000} | " +
               $"Cédula: {Cedula} | " +
               $"Nombre: {Nombre} | " +
               $"Registrador: {Registrador} | " +
               estado;
    }
}
