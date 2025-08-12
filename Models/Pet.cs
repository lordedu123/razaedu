using System;

namespace razaedu.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Tamaño { get; set; }
        public double Peso { get; set; }
        public string Categoria { get; set; } // raza real
        public string ImagenUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

