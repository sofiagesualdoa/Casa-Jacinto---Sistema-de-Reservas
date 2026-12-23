using System;
using System.Collections.Generic;
using BE;
using DAL;

namespace BLL
{
    public class BLLCliente
    {
        private readonly DALCliente _dal = new();

        public List<BECliente> Listar() => _dal.Listar();

        public BECliente? BuscarPorDni(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni)) return null;
            return _dal.BuscarPorDni(dni);
        }

        public void Agregar(BECliente cliente)
        {
            Validar(cliente);
            if (_dal.BuscarPorDni(cliente.DNI) != null)
                throw new InvalidOperationException($"Ya existe un cliente registrado con el DNI {cliente.DNI}.");

            _dal.Agregar(cliente);
        }

        public void Modificar(BECliente cliente)
        {
            Validar(cliente);
            var existente = _dal.BuscarPorDni(cliente.DNI);
            if (existente != null && existente.Id != cliente.Id)
                throw new InvalidOperationException($"Ya existe otro cliente con el DNI {cliente.DNI}.");

            _dal.Modificar(cliente);
        }

        public void Eliminar(int id) => _dal.Eliminar(id);

        private static void Validar(BECliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.DNI))
                throw new ArgumentException("El DNI es obligatorio.");
            if (string.IsNullOrWhiteSpace(cliente.NombreCompleto))
                throw new ArgumentException("El nombre completo es obligatorio.");
        }
    }
}
