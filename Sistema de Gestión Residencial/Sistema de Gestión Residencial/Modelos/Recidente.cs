namespace ProyectoResidencial.Models
{
    public enum TipoOcupacion
    {
        Propietario,
        Residente,
        Airbnb
    }

    public class Residente
    {
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string CUI { get; set; }
        public string Telefono { get; set; }
        public char Sexo { get; set; }
        public string Celular { get; set; }
        public TipoOcupacion TipoOcupacion { get; set; }

        
        public Residente() { }

     
        public Residente(string nombres, string apellidos, string cui,
                         string telefono, char sexo, string celular, TipoOcupacion tipo) 
        {
            Nombres = nombres;
            Apellidos = apellidos;
            CUI = cui;
            Telefono = telefono;
            Sexo = sexo;
            Celular = celular;
            TipoOcupacion = tipo;
        }

       
        public string ObtenerNombreCompleto()
        {
            return $"{Nombres} {Apellidos}";
        }


        public string ObtenerTipoOcupacion()
        {
            return TipoOcupacion.ToString();
        }

        
        public override string ToString()
        {
            return $"Nombre: {ObtenerNombreCompleto()}\n" +
                   $"CUI: {CUI}\n" +
                   $"Teléfono: {Telefono}\n" +
                   $"Celular: {Celular}\n" +
                   $"Sexo: {Sexo}\n" +
                   $"Tipo: {ObtenerTipoOcupacion()}";
        }
    }
}
