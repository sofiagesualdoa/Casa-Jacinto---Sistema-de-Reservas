using System;
using System.IO;
using System.Xml.Serialization;
using BE;

namespace DAL
{
    public static class DALXmlContext
    {
        private static readonly string FilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "CasaJacintoDatos.xml");

        private static readonly object _lock = new();

        public static string RutaArchivo => FilePath;

        public static BEXmlDatabase Cargar()
        {
            lock (_lock)
            {
                if (!File.Exists(FilePath))
                {
                    var nueva = new BEXmlDatabase();
                    Guardar(nueva);
                    return nueva;
                }

                var serializer = new XmlSerializer(typeof(BEXmlDatabase));
                using var stream = File.OpenRead(FilePath);
                return (BEXmlDatabase?)serializer.Deserialize(stream) ?? new BEXmlDatabase();
            }
        }

        public static void Guardar(BEXmlDatabase db)
        {
            lock (_lock)
            {
                var serializer = new XmlSerializer(typeof(BEXmlDatabase));
                using var stream = File.Create(FilePath);
                serializer.Serialize(stream, db);
            }
        }
    }
}
