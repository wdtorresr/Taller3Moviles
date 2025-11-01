using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana3Taller.Models;

public class Contacto
{
    public string TipoIdentificacion { get; set; } = "";
    public string Identificacion { get; set; } = "";
    public string Nombres { get; set; } = "";
    public string Apellidos { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string Correo { get; set; } = "";
    public decimal Salario { get; set; }

    public decimal AporteIess() => Math.Round(Salario * 0.0945m, 2);
}
