using System;

namespace BE
{
    [Serializable]
    public class BEReserva
    {
        public int Id { get; set; }
        public int TemporadaId { get; set; }
        public int Departamento { get; set; } // 1 o 2
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int DiasTotales { get; set; }
        public decimal PrecioFinal { get; set; }
        public decimal Sena { get; set; }
        public string DniCliente { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
    }
}
