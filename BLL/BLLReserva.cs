using System;
using System.Collections.Generic;
using System.Linq;
using BE;
using DAL;

namespace BLL
{
    public class BLLReserva
    {
        private readonly DALReserva _dal = new();

        public List<BEReserva> Listar() => _dal.Listar();

        public List<BEReserva> ListarPorTemporada(int temporadaId) => _dal.ListarPorTemporada(temporadaId);

        public void Agregar(BEReserva reserva)
        {
            if (reserva.Departamento != 1 && reserva.Departamento != 2)
                throw new ArgumentException("El departamento debe ser 1 o 2.");

            if (reserva.FechaSalida.Date <= reserva.FechaEntrada.Date)
                throw new ArgumentException("La fecha de salida debe ser posterior a la fecha de entrada.");

            if (reserva.PrecioFinal < 0 || reserva.Sena < 0)
                throw new ArgumentException("El precio final y la seña no pueden ser negativos.");

            if (reserva.Sena > reserva.PrecioFinal)
                throw new ArgumentException("La seña no puede superar el precio final.");

            if (string.IsNullOrWhiteSpace(reserva.DniCliente) || string.IsNullOrWhiteSpace(reserva.NombreCliente))
                throw new ArgumentException("Debe seleccionar un cliente válido.");

            reserva.DiasTotales = (reserva.FechaSalida.Date - reserva.FechaEntrada.Date).Days;

            var existentes = _dal.ListarPorTemporada(reserva.TemporadaId)
                .Where(r => r.Departamento == reserva.Departamento);

            foreach (var r in existentes)
            {
                if (reserva.FechaEntrada.Date < r.FechaSalida.Date && r.FechaEntrada.Date < reserva.FechaSalida.Date)
                {
                    throw new InvalidOperationException(
                        $"El Departamento {reserva.Departamento} ya está ocupado del {r.FechaEntrada:dd/MM/yyyy} al {r.FechaSalida:dd/MM/yyyy} ({r.NombreCliente}).");
                }
            }

            _dal.Agregar(reserva);
        }

        public void Eliminar(int id) => _dal.Eliminar(id);

        public HashSet<DateTime> ObtenerDiasOcupados(int temporadaId, int departamento, int anio, int mes)
        {
            var ocupados = new HashSet<DateTime>();
            var reservas = _dal.ListarPorTemporada(temporadaId)
                .Where(r => r.Departamento == departamento);

            foreach (var r in reservas)
            {
                for (var d = r.FechaEntrada.Date; d < r.FechaSalida.Date; d = d.AddDays(1))
                {
                    if (d.Year == anio && d.Month == mes)
                        ocupados.Add(d);
                }
            }
            return ocupados;
        }
    }
}
