namespace ProyectoResidencial.Views
{
    using ProyectoResidencial.Controllers;
    using ProyectoResidencial.Models;
    using System;
    using System.Collections.Generic;

    public class MenuConsola
    {
        private ComplexoController controlador;

        public MenuConsola()
        {
            controlador = new ComplexoController();
        }

        public void MostrarMenuPrincipal()
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║   SISTEMA DE GESTIÓN RESIDENCIAL 'LAS TORRES'   ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");

                Console.WriteLine("┌─ FASE 1: OPERACIONES BÁSICAS ─────────────────┐");
                Console.WriteLine("│ 1. Registrar ocupante                          │");
                Console.WriteLine("│ 2. Consultar por ubicación                     │");
                Console.WriteLine("└────────────────────────────────────────────────┘\n");

                Console.WriteLine("┌─ FASE 2: BÚSQUEDAS Y FILTROS ──────────────────┐");
                Console.WriteLine("│ 3. Buscar por nombre/apellido                  │");
                Console.WriteLine("│ 4. Listar por tipo de ocupación                │");
                Console.WriteLine("│ 5. Ver estadísticas por tipo                   │");
                Console.WriteLine("└────────────────────────────────────────────────┘\n");

                Console.WriteLine("┌─ FASE 3: GESTIÓN Y LOGÍSTICA ──────────────────┐");
                Console.WriteLine("│ 6. Reporte de ocupación total                  │");
                Console.WriteLine("│ 7. Trasladar residente (mudanza)               │");
                Console.WriteLine("│ 8. Datos de emergencia                         │");
                Console.WriteLine("│ 9. Eliminar residente                          │");
                Console.WriteLine("└────────────────────────────────────────────────┘\n");

                Console.WriteLine("┌─ SALIR ────────────────────────────────────────┐");
                Console.WriteLine("│ 0. Salir del sistema                           │");
                Console.WriteLine("└────────────────────────────────────────────────┘\n");

                Console.Write("Seleccione una opción (0-9): ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarOcupante();
                        break;
                    case "2":
                        ConsultarPorUbicacion();
                        break;
                    case "3":
                        BuscarPorNombre();
                        break;
                    case "4":
                        ListarPorTipo();
                        break;
                    case "5":
                        controlador.MostrarEstadisticasPorTipo();
                        break;
                    case "6":
                        controlador.GenerarReporteOcupacion();
                        break;
                    case "7":
                        MudarResidente();
                        break;
                    case "8":
                        DatosEmergencia();
                        break;
                    case "9":
                        EliminarResidente();
                        break;
                    case "0":
                        salir = true;
                        Console.WriteLine("\n Gracias por usar el sistema. ¡Hasta pronto!");
                        break;
                    default:
                        Console.WriteLine("\n Opción inválida. Intente de nuevo.");
                        break;
                }

                if (!salir && opcion != "0")
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        // ====================

        private void RegistrarOcupante()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║      REGISTRAR NUEVO OCUPANTE          ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            
            Console.Write("Torre (1-2): ");
            int torre = LeerEntero() - 1;

            Console.Write("Nivel (1-10): ");
            int nivel = LeerEntero() - 1;

            Console.Write("Apartamento (1-4): ");
            int apartamento = LeerEntero() - 1;

           
            Console.Write("Nombres: ");
            string nombres = Console.ReadLine();

            Console.Write("Apellidos: ");
            string apellidos = Console.ReadLine();

            Console.Write("CUI: ");
            string cui = Console.ReadLine();

            Console.Write("Teléfono (casa): ");
            string telefono = Console.ReadLine();

            Console.Write("Sexo (M/F): ");
            char sexo = char.ToUpper(Console.ReadLine()[0]);

            Console.Write("Celular: ");
            string celular = Console.ReadLine();

            Console.WriteLine("\nTipo de Ocupación:");
            Console.WriteLine("1. Propietario");
            Console.WriteLine("2. Residente (Inquilino)");
            Console.WriteLine("3. Airbnb");
            Console.Write("Seleccione (1-3): ");
            int tipoOpcion = LeerEntero();

            TipoOcupacion tipo = tipoOpcion == 1 ? TipoOcupacion.Propietario :
                                 tipoOpcion == 2 ? TipoOcupacion.Residente :
                                 TipoOcupacion.Airbnb;

            Residente residente = new Residente(nombres, apellidos, cui, telefono, sexo, celular, tipo);
            controlador.RegistrarResidente(torre, nivel, apartamento, residente);
        }

        private void ConsultarPorUbicacion()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║      CONSULTAR POR UBICACIÓN           ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            Console.Write("Torre (1-2): ");
            int torre = LeerEntero() - 1;

            Console.Write("Nivel (1-10): ");
            int nivel = LeerEntero() - 1;

            Console.Write("Apartamento (1-4): ");
            int apartamento = LeerEntero() - 1;

            Residente residente = controlador.ConsultarPorUbicacion(torre, nivel, apartamento);

            if (residente != null)
            {
                Console.WriteLine("\n╔════════════════════════════════════════╗");
                Console.WriteLine("║         INFORMACIÓN DEL RESIDENTE      ║");
                Console.WriteLine("╚════════════════════════════════════════╝\n");
                Console.WriteLine(residente.ToString());
            }
        }

        private void BuscarPorNombre()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║    BUSCAR POR NOMBRE/APELLIDO          ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            Console.Write("Ingrese nombre o apellido a buscar: ");
            string nombre = Console.ReadLine();

            var resultados = controlador.BuscarPorNombre(nombre);

            if (resultados.Count == 0)
            {
                Console.WriteLine("\n No se encontraron resultados.");
            }
            else
            {
                Console.WriteLine($"\n Se encontraron {resultados.Count} resultado(s):\n");
                foreach (var (residente, ubicacion) in resultados)
                {
                    Console.WriteLine($" {ubicacion}");
                    Console.WriteLine($"   {residente.ObtenerNombreCompleto()} - {residente.ObtenerTipoOcupacion()}");
                    Console.WriteLine($"   Celular: {residente.Celular}\n");
                }
            }
        }

        private void ListarPorTipo()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║    LISTAR POR TIPO DE OCUPACIÓN        ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            Console.WriteLine("Seleccione tipo:");
            Console.WriteLine("1. Propietarios");
            Console.WriteLine("2. Residentes (Inquilinos)");
            Console.WriteLine("3. Airbnb");
            Console.Write("Opción (1-3): ");
            int opcion = LeerEntero();

            TipoOcupacion tipo = opcion == 1 ? TipoOcupacion.Propietario :
                                 opcion == 2 ? TipoOcupacion.Residente :
                                 TipoOcupacion.Airbnb;

            var resultados = controlador.ObtenerPorTipoOcupacion(tipo);

            if (resultados.Count == 0)
            {
                Console.WriteLine($"\n No hay {tipo}s registrados.");
            }
            else
            {
                Console.WriteLine($"\n {resultados.Count} {tipo}(s) encontrado(s):\n");
                foreach (var (residente, ubicacion) in resultados)
                {
                    Console.WriteLine($" {ubicacion}");
                    Console.WriteLine($"   {residente.ObtenerNombreCompleto()}");
                    Console.WriteLine($"   Celular: {residente.Celular}\n");
                }
            }
        }

        private void MudarResidente()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║     TRASLADAR RESIDENTE (MUDANZA)      ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            Console.WriteLine("--- UBICACIÓN DE ORIGEN ---");
            Console.Write("Torre (1-2): ");
            int torrOrigen = LeerEntero() - 1;

            Console.Write("Nivel (1-10): ");
            int nivelOrigen = LeerEntero() - 1;

            Console.Write("Apartamento (1-4): ");
            int apartOrigen = LeerEntero() - 1;

            Console.WriteLine("\n--- UBICACIÓN DE DESTINO ---");
            Console.Write("Torre (1-2): ");
            int torrDestino = LeerEntero() - 1;

            Console.Write("Nivel (1-10): ");
            int nivelDestino = LeerEntero() - 1;

            Console.Write("Apartamento (1-4): ");
            int apartDestino = LeerEntero() - 1;

            controlador.MudarResidente(torrOrigen, nivelOrigen, apartOrigen,
                                       torrDestino, nivelDestino, apartDestino);
        }

        private void DatosEmergencia()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║         DATOS DE EMERGENCIA            ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            Console.Write("Torre (1-2): ");
            int torre = LeerEntero() - 1;

            Console.Write("Nivel (1-10): ");
            int nivel = LeerEntero() - 1;

            Console.Write("Apartamento (1-4): ");
            int apartamento = LeerEntero() - 1;

            controlador.ObtenerDatosEmergencia(torre, nivel, apartamento);
        }

        private void EliminarResidente()
        {
            Console.Clear();
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║         ELIMINAR RESIDENTE             ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            Console.Write("Torre (1-2): ");
            int torre = LeerEntero() - 1;

            Console.Write("Nivel (1-10): ");
            int nivel = LeerEntero() - 1;

            Console.Write("Apartamento (1-4): ");
            int apartamento = LeerEntero() - 1;

            Console.Write("\n  ¿Está seguro? (S/N): ");
            if (Console.ReadLine().ToUpper() == "S")
            {
                controlador.EliminarResidente(torre, nivel, apartamento);
            }
            else
            {
                Console.WriteLine(" Operación cancelada.");
            }
        }

        

        private int LeerEntero()
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int resultado))
                {
                    return resultado;
                }
                Console.Write(" Ingrese un número válido: ");
            }
        }
    }
}