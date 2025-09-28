using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TP5_ejercicio1
{
    public class Filtros
    {
        public int? IdSucursal { get; set; }
        public string Provincia { get; set; }
        public string NombreSucursal { get; set; }
        public int? IdDesde { get; set; }
        public int? IdHasta { get; set; }
    }
}