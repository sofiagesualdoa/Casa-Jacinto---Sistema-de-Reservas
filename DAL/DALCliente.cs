using System.Collections.Generic;
using System.Linq;
using BE;

namespace DAL
{
    public class DALCliente
    {
        public List<BECliente> Listar()
        {
            return DALXmlContext.Cargar().Clientes
                .OrderBy(c => c.NombreCompleto)
                .ToList();
        }

        public BECliente? BuscarPorDni(string dni)
        {
            var normalizado = dni.Trim();
            return DALXmlContext.Cargar().Clientes
                .FirstOrDefault(c => c.DNI.Trim() == normalizado);
        }

        public void Agregar(BECliente cliente)
        {
            var db = DALXmlContext.Cargar();
            cliente.Id = db.Clientes.Any() ? db.Clientes.Max(c => c.Id) + 1 : 1;
            db.Clientes.Add(cliente);
            DALXmlContext.Guardar(db);
        }

        public void Modificar(BECliente cliente)
        {
            var db = DALXmlContext.Cargar();
            var existente = db.Clientes.FirstOrDefault(c => c.Id == cliente.Id);
            if (existente != null)
            {
                existente.DNI = cliente.DNI;
                existente.NombreCompleto = cliente.NombreCompleto;
                existente.Telefono = cliente.Telefono;
                existente.Comentario = cliente.Comentario;
                DALXmlContext.Guardar(db);
            }
        }

        public void Eliminar(int id)
        {
            var db = DALXmlContext.Cargar();
            db.Clientes.RemoveAll(c => c.Id == id);
            DALXmlContext.Guardar(db);
        }
    }
}
