using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using DAL;

namespace BLL
{
    public class BLLTemporada
    {
        private readonly DALTemporada _dal = new();

        public List<BETemporada> Listar() => _dal.Listar();

        public BETemporada Agregar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la temporada es obligatorio (ej: 2027).");

            var nombreLimpio = nombre.Trim();
            if (_dal.Listar().Any(t => t.Nombre.Equals(nombreLimpio, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"La temporada '{nombreLimpio}' ya existe.");

            int anioFin = int.TryParse(nombreLimpio, out int parsed) && parsed >= 2000 && parsed <= 2100
                ? parsed
                : DateTime.Now.Year + 1;

            var temporada = new BETemporada
            {
                Nombre = nombreLimpio,
                AnioFin = anioFin
            };
            _dal.Agregar(temporada);
            return temporada;
        }

        public void Eliminar(int id) => _dal.Eliminar(id);

        public static List<(int Anio, int Mes, string NombreMes)> ObtenerMesesTemporada(BETemporada temporada)
        {
            return new List<(int, int, string)>
            {
                (temporada.AnioFin - 1, 12, $"Diciembre {temporada.AnioFin - 1}"),
                (temporada.AnioFin, 1, $"Enero {temporada.AnioFin}"),
                (temporada.AnioFin, 2, $"Febrero {temporada.AnioFin}"),
                (temporada.AnioFin, 3, $"Marzo {temporada.AnioFin}")
            };
        }
    }
}
