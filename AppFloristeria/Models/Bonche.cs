using System;
using System.Collections.Generic;
using System.Text;

namespace AppFloristeria.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; }
        public string Cosechador { get; set; }
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; }

        public string VariedadNombre { get; set; }

        public string Texto => VariedadNombre + " | " + LongitudCm + " cm | " + Tallos + " tallos | Bloque "
                               + Bloque + " | " + Cosechador
                               + (Rechazado ? " | RECHAZADO: " + CausaRechazo : "");
    }
}
