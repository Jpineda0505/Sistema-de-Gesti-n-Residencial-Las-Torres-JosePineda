using ProyectoResidencial.Views;

class Program
{
    static void Main(string[] args)
    {
        // Configurar la consola
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        MenuConsola menu = new MenuConsola();
        menu.MostrarMenuPrincipal();
    }
}