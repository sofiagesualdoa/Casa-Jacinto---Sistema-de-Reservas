using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BE
{
    [Serializable]
    [XmlRoot("CasaJacintoDB")]
    public class BEXmlDatabase
    {
        public List<BECliente> Clientes { get; set; } = new();
        public List<BETemporada> Temporadas { get; set; } = new();
        public List<BEReserva> Reservas { get; set; } = new();
    }
}
