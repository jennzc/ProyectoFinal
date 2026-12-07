using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoFinal.CapaDatos
{
    public class Asignacion
    {
        public int AsignacionID { get; set; }
        public int ReparacionID { get; set; }
        public int TecnicoID { get; set; }
        public DateTime FechaAsignacion { get; set; }
    }
}