public class Laptop : IDispositivoElectronico
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public bool EstaEncendido { get; set; }
    public int NivelBateria { get; set; }

    public Laptop(string marca, string modelo, bool estaEncendido, int nivelBateria)
    {
        Marca = marca;
        Modelo = modelo;
        EstaEncendido = estaEncendido;
        NivelBateria = nivelBateria;
    }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine($"La laptop {Marca} {Modelo} ha sido encendida.");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine($"La laptop {Marca} {Modelo} ha sido apagada.");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "Encendida" : "Apagada";

        Console.WriteLine("Estado de la Laptop:");
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Estado: {estado}");
        Console.WriteLine($"Nivel de batería: {NivelBateria}%");
        Console.WriteLine();
    }
}