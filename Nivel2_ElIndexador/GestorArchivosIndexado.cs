using System.Text;
using System.IO;
using System.Collections.Generic;

namespace Nivel2_ElIndexador
{
    public class GestorArchivosIndexado
    {
        private readonly string _pathDatos = "datos_ciudadanos.dat";
        private readonly string _pathIndex = "datos_ciudadanos.idx";
        private Dictionary<int, int> indice = new Dictionary<int, int>();

        public GestorArchivosIndexado()
        {
            CargarIndice();
        }

        private void CargarIndice()
        {
            if (!File.Exists(_pathIndex)) return;
            using var reader = new BinaryReader(File.Open(_pathIndex, FileMode.Open));
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                int id = reader.ReadInt32();
                int posicion = reader.ReadInt32();
                indice[id] = posicion;
            }
        }

        public void GuardarCiudadano(Ciudadano c)
        {
            int posicion = 0;
            if (File.Exists(_pathDatos))
            {
                posicion = (int)(new FileInfo(_pathDatos).Length / Ciudadano.Size);
            }

            // Guardar en Datos
            using (var fs = new FileStream(_pathDatos, FileMode.OpenOrCreate, FileAccess.Write))
            {
                long offset = (long)posicion * Ciudadano.Size; // Offset = n * Tamaño
                fs.Seek(offset, SeekOrigin.Begin);
                using var writer = new BinaryWriter(fs, Encoding.UTF8, true);
                writer.Write(c.Id);
                writer.Write(c.Nombre.PadRight(50).ToCharArray());
                writer.Write(c.Edad);
            }

            // Guardar en Índice
            indice[c.Id] = posicion;
            using (var indexWriter = new BinaryWriter(File.Open(_pathIndex, FileMode.Append)))
            {
                indexWriter.Write(c.Id);
                indexWriter.Write(posicion);
            }
        }

        public Ciudadano? BuscarPorId(int id)
        {
            if (!indice.ContainsKey(id)) return null;

            int posicion = indice[id];
            using var fs = new FileStream(_pathDatos, FileMode.Open, FileAccess.Read);
            fs.Seek((long)posicion * Ciudadano.Size, SeekOrigin.Begin);

            using var reader = new BinaryReader(fs, Encoding.UTF8, true);
            return new Ciudadano(reader.ReadInt32(), new string(reader.ReadChars(50)).TrimEnd(), reader.ReadInt32());
        }
    }
}