using System;

namespace BE
{
    [Serializable]
    public class BETemporada
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int AnioFin { get; set; } = DateTime.Now.Year + 1;

        public override string ToString() => $"Temporada {Nombre}";
    }
}
