namespace ProyectoResidencial.Controllers
{
    using ProyectoResidencial.Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ComplexoController
    {
        
        private Residente[,,] complejo;

        public ComplexoController()
        {
            
            complejo = new Residente[2, 10, 4];
        }

       
        
        public bool RegistrarResidente(int torre, int nivel, int apartamento, Residente residente)
        {
            
            if (!ValidarCoordenadas(torre, nivel, apartamento))
            {
                Console.WriteLine(" Coordenadas inválidas.");
                return false;
            }

            
            if (complejo[torre, nivel, apartamento] != null)
            {
                Console.WriteLine(" El apartamento ya está ocupado.");
                return false;
            }

            complejo[torre, nivel, apartamento] = residente;
            Console.WriteLine(" Residente registrado exitosamente.");
            return true;
        }

        
        public Residente ConsultarPorUbicacion(int torre, int nivel, int apartamento)
        {
            if (!ValidarCoordenadas(torre, nivel, apartamento))
            {
                Console.WriteLine(" Coordenadas inválidas.");
                return null;
            }

            Residente residente = complejo[torre, nivel, apartamento];

            if (residente == null)
            {
                Console.WriteLine(" Este apartamento está vacío.");
                return null;
            }

            return residente;
        }

        
        public List<(Residente residente, string ubicacion)> BuscarPorNombre(string nombre)
        {
            var resultados = new List<(Residente, string)>();

            for (int t = 0; t < 2; t++)
            {
                for (int n = 0; n < 10; n++)
                {
                    for (int a = 0; a < 4; a++)
                    {
                        Residente res = complejo[t, n, a];
                        if (res != null)
                        {
                            string nombreCompleto = res.ObtenerNombreCompleto().ToLower();
                            string busqueda = nombre.ToLower();

                            if (nombreCompleto.Contains(busqueda))
                            {
                                string ubicacion = $"Torre {t + 1}, Nivel {n + 1}, Apto {a + 1}";
                                resultados.Add((res, ubicacion));
                            }
                        }
                    }
                }
            }

            return resultados;
        }

        
        public List<(Residente residente, string ubicacion)> ObtenerPorTipoOcupacion(TipoOcupacion tipo)
        {
            var resultados = new List<(Residente, string)>();

            for (int t = 0; t < 2; t++)
            {
                for (int n = 0; n < 10; n++)
                {
                    for (int a = 0; a < 4; a++)
                    {
                        Residente res = complejo[t, n, a];
                        if (res != null && res.TipoOcupacion == tipo)
                        {
                            string ubicacion = $"Torre {t + 1}, Nivel {n + 1}, Apto {a + 1}";
                            resultados.Add((res, ubicacion));
                        }
                    }
                }
            }

            return resultados;
        }

       

        
        public void GenerarReporteOcupacion()
        {
            int totalApartamentos = 2 * 10 * 4; 
            int ocupados = 0;

            for (int t = 0; t < 2; t++)
            {
                for (int n = 0; n < 10; n++)
                {
                    for (int a = 0; a < 4; a++)
                    {
                        if (complejo[t, n, a] != null)
                            ocupados++;
                    }
                }
            }

            int vacios = totalApartamentos - ocupados;
            double porcentajeOcupacion = (ocupados * 100.0) / totalApartamentos;

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║     REPORTE DE OCUPACIÓN - LAS TORRES ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine($"Total de apartamentos: {totalApartamentos}");
            Console.WriteLine($"Apartamentos ocupados: {ocupados}");
            Console.WriteLine($"Apartamentos vacíos: {vacios}");
            Console.WriteLine($"Porcentaje de ocupación: {porcentajeOcupacion:F2}%");
            Console.WriteLine();
        }

      
        public void MostrarEstadisticasPorTipo()
        {
            int propietarios = ObtenerPorTipoOcupacion(TipoOcupacion.Propietario).Count;
            int residentes = ObtenerPorTipoOcupacion(TipoOcupacion.Residente).Count;
            int airbnb = ObtenerPorTipoOcupacion(TipoOcupacion.Airbnb).Count;
            int total = propietarios + residentes + airbnb;

            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║  ESTADÍSTICAS POR TIPO DE OCUPACIÓN   ║");
            Console.WriteLine("╚══════════════════════════════════════╝");

            if (total > 0)
            {
                Console.WriteLine($"Propietarios: {propietarios} ({(propietarios * 100.0 / total):F2}%)");
                Console.WriteLine($"Residentes: {residentes} ({(residentes * 100.0 / total):F2}%)");
                Console.WriteLine($"Airbnb: {airbnb} ({(airbnb * 100.0 / total):F2}%)");
            }
            else
            {
                Console.WriteLine("No hay residentes registrados.");
            }
            Console.WriteLine();
        }

        
        public bool MudarResidente(int torrOrigen, int nivelOrigen, int apartOrigen,
                                    int torrDestino, int nivelDestino, int apartDestino)
        {
            
            if (!ValidarCoordenadas(torrOrigen, nivelOrigen, apartOrigen) ||
                !ValidarCoordenadas(torrDestino, nivelDestino, apartDestino))
            {
                Console.WriteLine(" Coordenadas inválidas.");
                return false;
            }

            
            if (complejo[torrOrigen, nivelOrigen, apartOrigen] == null)
            {
                Console.WriteLine(" No hay residente en el apartamento de origen.");
                return false;
            }

            
            if (complejo[torrDestino, nivelDestino, apartDestino] != null)
            {
                Console.WriteLine(" El apartamento destino ya está ocupado.");
                return false;
            }

            
            complejo[torrDestino, nivelDestino, apartDestino] = complejo[torrOrigen, nivelOrigen, apartOrigen];
            complejo[torrOrigen, nivelOrigen, apartOrigen] = null;

            Console.WriteLine(" Mudanza realizada exitosamente.");
            return true;
        }

        
        public void ObtenerDatosEmergencia(int torre, int nivel, int apartamento)
        {
            Residente residente = ConsultarPorUbicacion(torre, nivel, apartamento);

            if (residente != null)
            {
                Console.WriteLine("\n╔══════════════════════════════════════╗");
                Console.WriteLine("║         DATOS DE EMERGENCIA           ║");
                Console.WriteLine("╚══════════════════════════════════════╝");
                Console.WriteLine($"Nombre: {residente.ObtenerNombreCompleto()}");
                Console.WriteLine($"Teléfono (casa): {residente.Telefono}");
                Console.WriteLine($"Celular: {residente.Celular}");
                Console.WriteLine();
            }
        }

        
        private bool ValidarCoordenadas(int torre, int nivel, int apartamento)
        {
            
            return torre >= 0 && torre < 2 &&
                   nivel >= 0 && nivel < 10 &&
                   apartamento >= 0 && apartamento < 4;
        }

        
        public string ObtenerNombreTorre(int torre)
        {
            return torre == 0 ? "Torre A" : "Torre B";
        }

        
        public bool EliminarResidente(int torre, int nivel, int apartamento)
        {
            if (!ValidarCoordenadas(torre, nivel, apartamento))
            {
                Console.WriteLine(" Coordenadas inválidas.");
                return false;
            }

            if (complejo[torre, nivel, apartamento] == null)
            {
                Console.WriteLine(" El apartamento ya está vacío.");
                return false;
            }

            complejo[torre, nivel, apartamento] = null;
            Console.WriteLine(" Residente eliminado. Apartamento liberado.");
            return true;
        }
    }
}