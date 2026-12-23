using System.Collections.Generic;
using System.Linq;
using BE;

namespace DAL
{
    public class DALReserva
    {
        public List<BEReserva> Listar()
        {
            return DALXmlContext.Cargar().Reservas
                .OrderBy(r => r.FechaEntrada)
                .ToList();
        }

        public List<BEReserva> ListarPorTemporada(int temporadaId)
        {
            return DALXmlContext.Cargar().Reservas
                .Where(r => r.TemporadaId == temporadaId)
                .OrderBy(r => r.Departamento)
                .ThenBy(r => r.FechaEntrada)
                .ToList();
        }

        public void Agregar(BEReserva reserva)
        {
            var db = DALXmlContext.Cargar();
            reserva.Id = db.Reservas.Any() ? db.Reservas.Max(r => r.Id) + 1 : 1;
            db.Reservas.Add(reserva);
            DALXmlContext.Guardar(db);
        }

        public void Eliminar(int id)
        {
            var db = DALXmlContext.Cargar();
            db.Reservas.RemoveAll(r => r.Id == id);
            DALXmlContext.Guardar(db);
        }
    }
}
