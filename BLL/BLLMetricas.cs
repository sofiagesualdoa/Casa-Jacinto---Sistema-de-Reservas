using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BE;
using DAL;

namespace BLL
{
    public class MetricaTemporada
    {
        public string Temporada { get; set; } = string.Empty;
        public int CantidadReservas { get; set; }
        public decimal TotalRecaudado { get; set; }
        public decimal TotalSenas { get; set; }
        public decimal Depto1Recaudado { get; set; }
        public decimal Depto2Recaudado { get; set; }
    }

    public class MetricaMes
    {
        public string Temporada { get; set; } = string.Empty;
        public string Mes { get; set; } = string.Empty;
        public int CantidadReservas { get; set; }
        public decimal TotalRecaudado { get; set; }
    }

    public class BLLMetricas
    {
        private readonly DALTemporada _dalTemporada = new();
        private readonly DALReserva _dalReserva = new();

        public List<MetricaTemporada> ObtenerMetricasPorTemporada()
        {
            var temporadas = _dalTemporada.Listar();
            var reservas = _dalReserva.Listar();

            return temporadas.Select(t =>
            {
                var resTemp = reservas.Where(r => r.TemporadaId == t.Id).ToList();
                return new MetricaTemporada
                {
                    Temporada = t.Nombre,
                    CantidadReservas = resTemp.Count,
                    TotalRecaudado = resTemp.Sum(r => r.PrecioFinal),
                    TotalSenas = resTemp.Sum(r => r.Sena),
                    Depto1Recaudado = resTemp.Where(r => r.Departamento == 1).Sum(r => r.PrecioFinal),
                    Depto2Recaudado = resTemp.Where(r => r.Departamento == 2).Sum(r => r.PrecioFinal)
                };
            }).ToList();
        }

        public List<MetricaMes> ObtenerMetricasPorMes(int? temporadaId = null)
        {
            var temporadas = _dalTemporada.Listar();
            if (temporadaId.HasValue)
                temporadas = temporadas.Where(t => t.Id == temporadaId.Value).ToList();

            var reservas = _dalReserva.Listar();
            var cultura = new CultureInfo("es-AR");
            var resultado = new List<MetricaMes>();

            foreach (var t in temporadas)
            {
                var resTemp = reservas.Where(r => r.TemporadaId == t.Id);
                var grupos = resTemp
                    .GroupBy(r => new { r.FechaEntrada.Year, r.FechaEntrada.Month })
                    .OrderBy(g => g.Key.Year)
                    .ThenBy(g => g.Key.Month);

                foreach (var g in grupos)
                {
                    string nombreMes = cultura.DateTimeFormat.GetMonthName(g.Key.Month);
                    nombreMes = char.ToUpper(nombreMes[0]) + nombreMes.Substring(1) + " " + g.Key.Year;

                    resultado.Add(new MetricaMes
                    {
                        Temporada = t.Nombre,
                        Mes = nombreMes,
                        CantidadReservas = g.Count(),
                        TotalRecaudado = g.Sum(r => r.PrecioFinal)
                    });
                }
            }

            return resultado;
        }
    }
}
