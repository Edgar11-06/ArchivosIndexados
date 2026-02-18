using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchivosIndexados
{
    public class Registro
    {
        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        public const int TAMANO_REGISTRO = 256; // Longitud fija del registro

        public byte[] ToBytes()
        {
            byte[] buffer = new byte[TAMANO_REGISTRO];
            int offset = 0;

            // ID (4 bytes)
            BitConverter.GetBytes(ID).CopyTo(buffer, offset);
            offset += 4;

            // Nombre (50 bytes)
            byte[] nombreBytes = Encoding.UTF8.GetBytes(Nombre.PadRight(50).Substring(0, 50));
            nombreBytes.CopyTo(buffer, offset);
            offset += 50;

            // Descripción (100 bytes)
            byte[] descBytes = Encoding.UTF8.GetBytes(Descripcion.PadRight(100).Substring(0, 100));
            descBytes.CopyTo(buffer, offset);
            offset += 100;

            // Fecha (20 bytes)
            byte[] fechaBytes = Encoding.UTF8.GetBytes(Fecha.PadRight(20).Substring(0, 20));
            fechaBytes.CopyTo(buffer, offset);
            offset += 20;

            // Activo (1 byte)
            buffer[offset] = (byte)(Activo ? 1 : 0);

            return buffer;
        }

        public static Registro FromBytes(byte[] buffer)
        {
            int offset = 0;

            // ID
            int id = BitConverter.ToInt32(buffer, offset);
            offset += 4;

            // Nombre
            string nombre = Encoding.UTF8.GetString(buffer, offset, 50).Trim('\0').Trim();
            offset += 50;

            // Descripción
            string descripcion = Encoding.UTF8.GetString(buffer, offset, 100).Trim('\0').Trim();
            offset += 100;

            // Fecha
            string fecha = Encoding.UTF8.GetString(buffer, offset, 20).Trim('\0').Trim();
            offset += 20;

            // Activo
            bool activo = buffer[offset] == 1;

            return new Registro
            {
                ID = id,
                Nombre = nombre,
                Descripcion = descripcion,
                Fecha = fecha,
                Activo = activo
            };
        }
    }

    public class IndiceRegistro
    {
        public int Clave { get; set; }
        public long Posicion { get; set; }

        public const int TAMANO_INDICE = 12; // 4 bytes (int) + 8 bytes (long)

        public byte[] ToBytes()
        {
            byte[] buffer = new byte[TAMANO_INDICE];
            BitConverter.GetBytes(Clave).CopyTo(buffer, 0);
            BitConverter.GetBytes(Posicion).CopyTo(buffer, 4);
            return buffer;
        }

        public static IndiceRegistro FromBytes(byte[] buffer)
        {
            return new IndiceRegistro
            {
                Clave = BitConverter.ToInt32(buffer, 0),
                Posicion = BitConverter.ToInt64(buffer, 4)
            };
        }
    }

    public class ArchivoIndexado
    {
        private string archivoDatos;
        private string archivoIndice;
        private Dictionary<int, long> indice;

        public string RutaArchivoDatos => archivoDatos;
        public string RutaArchivoIndice => archivoIndice;

        public ArchivoIndexado(string rutaBase)
        {
            archivoDatos = rutaBase + ".dat";
            archivoIndice = rutaBase + ".idx";
            indice = new Dictionary<int, long>();
        }

        public void Crear()
        {
            File.WriteAllBytes(archivoDatos, Array.Empty<byte>());
            File.WriteAllBytes(archivoIndice, Array.Empty<byte>());
            indice.Clear();
        }

        public void Abrir()
        {
            if (!File.Exists(archivoDatos) || !File.Exists(archivoIndice))
                throw new FileNotFoundException("Los archivos de datos o índice no existen.");

            CargarIndice();
        }

        private void CargarIndice()
        {
            indice.Clear();
            byte[] buffer = File.ReadAllBytes(archivoIndice);
            
            for (int i = 0; i < buffer.Length; i += IndiceRegistro.TAMANO_INDICE)
            {
                byte[] indiceBytes = new byte[IndiceRegistro.TAMANO_INDICE];
                Array.Copy(buffer, i, indiceBytes, 0, IndiceRegistro.TAMANO_INDICE);
                IndiceRegistro indReg = IndiceRegistro.FromBytes(indiceBytes);
                indice[indReg.Clave] = indReg.Posicion;
            }
        }

        public void Insertar(Registro registro)
        {
            if (indice.ContainsKey(registro.ID))
                throw new InvalidOperationException($"Ya existe un registro con ID {registro.ID}");

            using FileStream fs = new(archivoDatos, FileMode.Append, FileAccess.Write);
            long posicion = fs.Position;
            byte[] datos = registro.ToBytes();
            fs.Write(datos, 0, datos.Length);

            indice[registro.ID] = posicion;
            ActualizarArchivoIndice();
        }

        public Registro? Leer(int id)
        {
            if (!indice.ContainsKey(id))
                return null;

            long posicion = indice[id];
            byte[] buffer = new byte[Registro.TAMANO_REGISTRO];

            using FileStream fs = new(archivoDatos, FileMode.Open, FileAccess.Read);
            fs.Seek(posicion, SeekOrigin.Begin);
            fs.Read(buffer, 0, buffer.Length);

            Registro registro = Registro.FromBytes(buffer);
            return registro.Activo ? registro : null;
        }

        public void Actualizar(Registro registro)
        {
            if (!indice.ContainsKey(registro.ID))
                throw new InvalidOperationException($"No existe un registro con ID {registro.ID}");

            long posicion = indice[registro.ID];
            byte[] datos = registro.ToBytes();

            using FileStream fs = new(archivoDatos, FileMode.Open, FileAccess.Write);
            fs.Seek(posicion, SeekOrigin.Begin);
            fs.Write(datos, 0, datos.Length);
        }

        public void Eliminar(int id)
        {
            Registro? registro = Leer(id);
            if (registro == null)
                throw new InvalidOperationException($"No existe un registro con ID {id}");

            registro.Activo = false;
            Actualizar(registro);
        }

        public List<Registro> LeerTodos()
        {
            List<Registro> registros = new();

            foreach (var kvp in indice)
            {
                Registro? reg = Leer(kvp.Key);
                if (reg != null && reg.Activo)
                    registros.Add(reg);
            }

            return registros.OrderBy(r => r.ID).ToList();
        }

        private void ActualizarArchivoIndice()
        {
            using FileStream fs = new(archivoIndice, FileMode.Create, FileAccess.Write);
            foreach (var kvp in indice.OrderBy(k => k.Key))
            {
                IndiceRegistro indReg = new() { Clave = kvp.Key, Posicion = kvp.Value };
                byte[] datos = indReg.ToBytes();
                fs.Write(datos, 0, datos.Length);
            }
        }

        public bool Existe(int id)
        {
            return indice.ContainsKey(id) && Leer(id) != null;
        }

        public void Reorganizar()
        {
            List<Registro> registrosActivos = LeerTodos();
            
            string tempDatos = archivoDatos + ".tmp";
            string tempIndice = archivoIndice + ".tmp";

            File.WriteAllBytes(tempDatos, Array.Empty<byte>());
            File.WriteAllBytes(tempIndice, Array.Empty<byte>());

            indice.Clear();

            using (FileStream fs = new(tempDatos, FileMode.Append, FileAccess.Write))
            {
                foreach (Registro reg in registrosActivos)
                {
                    long posicion = fs.Position;
                    byte[] datos = reg.ToBytes();
                    fs.Write(datos, 0, datos.Length);
                    indice[reg.ID] = posicion;
                }
            }

            File.Delete(archivoDatos);
            File.Delete(archivoIndice);
            File.Move(tempDatos, archivoDatos);

            using (FileStream fs = new(archivoIndice, FileMode.Create, FileAccess.Write))
            {
                foreach (var kvp in indice.OrderBy(k => k.Key))
                {
                    IndiceRegistro indReg = new() { Clave = kvp.Key, Posicion = kvp.Value };
                    byte[] datos = indReg.ToBytes();
                    fs.Write(datos, 0, datos.Length);
                }
            }
        }
    }
}
