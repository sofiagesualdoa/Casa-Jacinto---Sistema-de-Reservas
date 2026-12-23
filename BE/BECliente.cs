using System;

namespace BE
{
    [Serializable]
    public class BECliente
    {
        public int Id { get; set; }
        public string DNI { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Comentario { get; set; } = string.Empty;

        public override string ToString() => $"{NombreCompleto} (DNI: {DNI})";
    }
}
