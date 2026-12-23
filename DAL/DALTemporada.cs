using System.Collections.Generic;
using System.Linq;
using BE;

namespace DAL
{
    public class DALTemporada
    {
        public List<BETemporada> Listar()
        {
            return DALXmlContext.Cargar().Temporadas
                .OrderByDescending(t => t.AnioFin)
                .ThenByDescending(t => t.Id)
                .ToList();
        }

        public void Agregar(BETemporada temporada)
        {
            var db = DALXmlContext.Cargar();
            temporada.Id = db.Temporadas.Any() ? db.Temporadas.Max(t => t.Id) + 1 : 1;
            db.Temporadas.Add(temporada);
            DALXmlContext.Guardar(db);
        }

        public void Eliminar(int id)
        {
            var db = DALXmlContext.Cargar();
            db.Temporadas.RemoveAll(t => t.Id == id);
            db.Reservas.RemoveAll(r => r.TemporadaId == id);
            DALXmlContext.Guardar(db);
        }
    }
}
