using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Langosta.Models
{
    public class LangostaAhumada
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Se requiere la cantidad")]        
        public int Cantidad { get; set; }
        public double TotalPagar { get; set; }

        public LangostaAhumada()
        {

        }

        public double CalcularPrecio(int platos)
        {
            this.Cantidad = platos;

            if (this.Cantidad > 300)
            { this.TotalPagar = this.Cantidad * 75; }
            else if (this.Cantidad > 200)
            { this.TotalPagar = this.Cantidad * 85; }
            else
            { this.TotalPagar = this.Cantidad * 95; }

            return this.TotalPagar;
        }
    }
}