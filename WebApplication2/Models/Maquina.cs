namespace WebApplication2.Models
{
    public class Maquina
    {
        public int Id { get; set; }

        public string? CodigoQR { get; set; }

        public string? AssetID { get; set; }

        public string? AssetDescription { get; set; }

        public string? Sublocation { get; set; }

        public string? TipoLubricante { get; set; }

        public string? PuntosLubricacion { get; set; }

        public string? FrecuenciaLubricacion { get; set; }

        public string? ImagenLubricacion { get; set; }

        // PUNTO 1
        public string? Punto1 { get; set; }

        public string? Imagen1 { get; set; }

        public string? Instruccion1 { get; set; }

        // PUNTO 2
        public string? Punto2 { get; set; }

        public string? Imagen2 { get; set; }

        public string? Instruccion2 { get; set; }

        // PUNTO 3
        public string? Punto3 { get; set; }

        public string? Imagen3 { get; set; }

        public string? Instruccion3 { get; set; }
    }
}