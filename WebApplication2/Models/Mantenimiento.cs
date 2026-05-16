using System;

namespace WebApplication2.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }

        public int MaquinaId { get; set; }

        public DateTime Fecha { get; set; }

        public string? Tecnico { get; set; }

        public string? Observacion { get; set; }

        public Maquina? Maquina { get; set; }
    }
}