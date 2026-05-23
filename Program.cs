class Program
{
    static void Main(string[] args)
    {
        Telefono telefono = new Telefono("Samsung", "Galaxy S23", false);
        Laptop laptop = new Laptop("Dell", "XPS 15", false, 85);

        Console.WriteLine("===== ESTADO INICIAL =====");
        telefono.MostrarEstado();
        laptop.MostrarEstado();

        Console.WriteLine("===== ENCENDIENDO DISPOSITIVOS =====");
        telefono.Encender();
        telefono.MostrarEstado();

        laptop.Encender();
        laptop.MostrarEstado();

        Console.WriteLine("===== APAGANDO DISPOSITIVOS =====");
        telefono.Apagar();
        telefono.MostrarEstado();

        laptop.Apagar();
        laptop.MostrarEstado();

        Console.WriteLine("Programa finalizado.");
    }
}
