using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace A3.Models
{
    public class Libro
    {
        public int LibroId { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }

        // Inicializar con fecha actual por defecto
        public DateTime FechaPublicacion { get; set; } = DateTime.Now;

        [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser un número positivo")]
        public int Stock { get; set; }

        // ✅ AGREGAR: Precio del libro
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        // ✅ AGREGAR: Relación con ventas
        public virtual ICollection<Venta> Ventas { get; set; }
    }
}