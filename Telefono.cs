public class Telefono : IDispositivoElectronico
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public bool EstaEncendido { get; set; }

    public Telefono(string marca, string modelo, bool estaEncendido)
    {
        Marca = marca;
        Modelo = modelo;
        EstaEncendido = estaEncendido;
    }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine($"El teléfono {Marca} {Modelo} ha sido encendido.");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine($"El teléfono {Marca} {Modelo} ha sido apagado.");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "Encendido" : "Apagado";

        Console.WriteLine("Estado del Teléfono:");
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Estado: {estado}");
        Console.WriteLine();
    }
}