using System.Data;

namespace ArchivosIndexados
{
    public partial class Form1 : Form
    {
        private ArchivoIndexado? archivoIndexado;
        private string? rutaBase;
        private DataTable datosTabla;
        private bool modificado = false;

        public Form1()
        {
            InitializeComponent();
            InicializarDataTable();
            ActualizarIDAutomatico();
        }

        private void InicializarDataTable()
        {
            datosTabla = new DataTable();
            datosTabla.Columns.Add("ID", typeof(int));
            datosTabla.Columns.Add("Nombre", typeof(string));
            datosTabla.Columns.Add("Descripción", typeof(string));
            datosTabla.Columns.Add("Fecha", typeof(string));
            dgvDatos.DataSource = datosTabla;
            
            datosTabla.RowChanged += (s, e) => modificado = true;
            datosTabla.RowDeleted += (s, e) => modificado = true;
        }

        private void ActualizarIDAutomatico()
        {
            int nuevoId = 1;
            if (datosTabla.Rows.Count > 0)
            {
                nuevoId = datosTabla.AsEnumerable()
                    .Select(r => r.Field<int>("ID"))
                    .DefaultIfEmpty(0)
                    .Max() + 1;
            }
            txtID.Text = nuevoId.ToString();
        }

        private void LimpiarControlesEntrada()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            dtpFecha.Value = DateTime.Now;
            ActualizarIDAutomatico();
            txtNombre.Focus();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            using SaveFileDialog sfd = new()
            {
                Filter = "Archivo Indexado (*.dat)|*.dat",
                Title = "Crear Nuevo Archivo Indexado"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    rutaBase = Path.Combine(Path.GetDirectoryName(sfd.FileName)!, 
                                            Path.GetFileNameWithoutExtension(sfd.FileName));
                    archivoIndexado = new ArchivoIndexado(rutaBase);
                    archivoIndexado.Crear();
                    
                    lblRutaArchivo.Text = $"Archivo: {Path.GetFileName(rutaBase)}";
                    datosTabla.Clear();
                    modificado = false;
                    LimpiarControlesEntrada();
                    
                    MessageBox.Show("Archivo indexado creado exitosamente.\n" +
                                  $"Datos: {Path.GetFileName(archivoIndexado.RutaArchivoDatos)}\n" +
                                  $"Índice: {Path.GetFileName(archivoIndexado.RutaArchivoIndice)}", 
                                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al crear archivo: {ex.Message}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new()
            {
                Filter = "Archivo Indexado (*.dat)|*.dat",
                Title = "Abrir Archivo Indexado"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    rutaBase = Path.Combine(Path.GetDirectoryName(ofd.FileName)!, 
                                          Path.GetFileNameWithoutExtension(ofd.FileName));
                    archivoIndexado = new ArchivoIndexado(rutaBase);
                    archivoIndexado.Abrir();
                    
                    lblRutaArchivo.Text = $"Archivo: {Path.GetFileName(rutaBase)}";
                    CargarDatosDesdeArchivo();
                    modificado = false;
                    LimpiarControlesEntrada();
                    
                    MessageBox.Show("Archivo indexado abierto exitosamente.", "Éxito", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir archivo: {ex.Message}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CargarDatosDesdeArchivo()
        {
            if (archivoIndexado == null) return;

            datosTabla.Clear();
            List<Registro> registros = archivoIndexado.LeerTodos();

            foreach (Registro reg in registros)
            {
                datosTabla.Rows.Add(reg.ID, reg.Nombre, reg.Descripcion, reg.Fecha);
            }
        }

        private void btnAgregarFila_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("Debe abrir o crear un archivo primero.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                int id = Convert.ToInt32(txtID.Text);
                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                string fecha = dtpFecha.Value.ToString("dd/MM/yyyy");

                datosTabla.Rows.Add(id, nombre, descripcion, fecha);
                modificado = true;
                
                LimpiarControlesEntrada();
                
                MessageBox.Show("Registro agregado. No olvide guardar los cambios.", "Éxito", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar registro: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarFila_Click(object sender, EventArgs e)
        {
            if (dgvDatos.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "¿Está seguro de eliminar (marcar como inactivo) la(s) fila(s) seleccionada(s)?",
                    "Confirmar Eliminación Lógica", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        List<int> idsEliminados = new();
                        
                        // Recopilar IDs y eliminar del grid
                        foreach (DataGridViewRow row in dgvDatos.SelectedRows)
                        {
                            if (!row.IsNewRow && row.Cells["ID"].Value != null)
                            {
                                int id = Convert.ToInt32(row.Cells["ID"].Value);
                                idsEliminados.Add(id);
                            }
                        }

                        // Realizar eliminación lógica en el archivo
                        foreach (int id in idsEliminados)
                        {
                            archivoIndexado?.Eliminar(id); // Marca como inactivo
                        }

                        // Recargar datos para reflejar solo los activos
                        CargarDatosDesdeArchivo();
                        
                        modificado = false;
                        ActualizarIDAutomatico();
                        
                        MessageBox.Show($"Registro(s) marcado(s) como inactivo(s) (eliminación lógica).\n" +
                                      $"Total eliminados: {idsEliminados.Count}", 
                                      "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione al menos una fila para eliminar.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("No hay archivo abierto para guardar.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                foreach (DataRow row in datosTabla.Rows)
                {
                    Registro registro = new()
                    {
                        ID = Convert.ToInt32(row["ID"]),
                        Nombre = row["Nombre"]?.ToString() ?? "",
                        Descripcion = row["Descripción"]?.ToString() ?? "",
                        Fecha = row["Fecha"]?.ToString() ?? DateTime.Now.ToString("dd/MM/yyyy"),
                        Activo = true
                    };

                    if (archivoIndexado.Existe(registro.ID))
                    {
                        archivoIndexado.Actualizar(registro);
                    }
                    else
                    {
                        archivoIndexado.Insertar(registro);
                    }
                }

                modificado = false;
                MessageBox.Show("Cambios guardados exitosamente en el archivo indexado.", "Éxito", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminarArchivo_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("No hay archivo abierto para eliminar.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"¿Está seguro de eliminar el archivo indexado?\n" +
                $"Datos: {Path.GetFileName(archivoIndexado.RutaArchivoDatos)}\n" +
                $"Índice: {Path.GetFileName(archivoIndexado.RutaArchivoIndice)}",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    File.Delete(archivoIndexado.RutaArchivoDatos);
                    File.Delete(archivoIndexado.RutaArchivoIndice);
                    
                    datosTabla.Clear();
                    lblRutaArchivo.Text = "Ningún archivo abierto";
                    archivoIndexado = null;
                    rutaBase = null;
                    dgvPropiedades.Rows.Clear();
                    modificado = false;
                    LimpiarControlesEntrada();
                    
                    MessageBox.Show("Archivo indexado eliminado exitosamente.", "Éxito", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar archivo: {ex.Message}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("No hay archivo abierto para mover.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog sfd = new()
            {
                Filter = "Archivo Indexado (*.dat)|*.dat",
                Title = "Mover Archivo a Nueva Ubicación",
                FileName = Path.GetFileName(archivoIndexado.RutaArchivoDatos)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string nuevaRutaBase = Path.Combine(Path.GetDirectoryName(sfd.FileName)!,
                                                        Path.GetFileNameWithoutExtension(sfd.FileName));
                    
                    File.Move(archivoIndexado.RutaArchivoDatos, nuevaRutaBase + ".dat");
                    File.Move(archivoIndexado.RutaArchivoIndice, nuevaRutaBase + ".idx");
                    
                    rutaBase = nuevaRutaBase;
                    archivoIndexado = new ArchivoIndexado(rutaBase);
                    archivoIndexado.Abrir();
                    
                    lblRutaArchivo.Text = $"Archivo: {Path.GetFileName(rutaBase)}";
                    MessageBox.Show("Archivo indexado movido exitosamente.", "Éxito", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al mover archivo: {ex.Message}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("No hay archivo abierto para copiar.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog sfd = new()
            {
                Filter = "Archivo Indexado (*.dat)|*.dat",
                Title = "Copiar Archivo a Nueva Ubicación",
                FileName = Path.GetFileName(archivoIndexado.RutaArchivoDatos)
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string nuevaRutaBase = Path.Combine(Path.GetDirectoryName(sfd.FileName)!,
                                                        Path.GetFileNameWithoutExtension(sfd.FileName));
                    
                    File.Copy(archivoIndexado.RutaArchivoDatos, nuevaRutaBase + ".dat", true);
                    File.Copy(archivoIndexado.RutaArchivoIndice, nuevaRutaBase + ".idx", true);
                    
                    MessageBox.Show($"Archivo indexado copiado exitosamente a:\n{nuevaRutaBase}", 
                                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al copiar archivo: {ex.Message}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRenombrar_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("No hay archivo abierto para renombrar.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? nuevoNombre = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el nuevo nombre del archivo (sin extensión):",
                "Renombrar Archivo",
                Path.GetFileNameWithoutExtension(archivoIndexado.RutaArchivoDatos));

            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                try
                {
                    string? directorio = Path.GetDirectoryName(archivoIndexado.RutaArchivoDatos);
                    string nuevaRutaBase = Path.Combine(directorio!, nuevoNombre);

                    File.Move(archivoIndexado.RutaArchivoDatos, nuevaRutaBase + ".dat");
                    File.Move(archivoIndexado.RutaArchivoIndice, nuevaRutaBase + ".idx");
                    
                    rutaBase = nuevaRutaBase;
                    archivoIndexado = new ArchivoIndexado(rutaBase);
                    archivoIndexado.Abrir();
                    
                    lblRutaArchivo.Text = $"Archivo: {Path.GetFileName(rutaBase)}";
                    MessageBox.Show("Archivo indexado renombrado exitosamente.", "Éxito", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al renombrar archivo: {ex.Message}", "Error", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPropiedades_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("No hay archivo abierto para ver propiedades.", "Advertencia", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                FileInfo fileDatos = new(archivoIndexado.RutaArchivoDatos);
                FileInfo fileIndice = new(archivoIndexado.RutaArchivoIndice);
                int numRegistros = archivoIndexado.LeerTodos().Count;

                dgvPropiedades.Rows.Clear();
                dgvPropiedades.Rows.Add("Nombre Base", Path.GetFileNameWithoutExtension(rutaBase));
                dgvPropiedades.Rows.Add("Ruta Completa", rutaBase);
                dgvPropiedades.Rows.Add("Directorio", fileDatos.DirectoryName);
                dgvPropiedades.Rows.Add("--- ARCHIVO DE DATOS ---", "");
                dgvPropiedades.Rows.Add("Nombre Datos", fileDatos.Name);
                dgvPropiedades.Rows.Add("Tamaño Datos", $"{fileDatos.Length} bytes");
                dgvPropiedades.Rows.Add("--- ARCHIVO DE ÍNDICE ---", "");
                dgvPropiedades.Rows.Add("Nombre Índice", fileIndice.Name);
                dgvPropiedades.Rows.Add("Tamaño Índice", $"{fileIndice.Length} bytes");
                dgvPropiedades.Rows.Add("--- ESTADÍSTICAS ---", "");
                dgvPropiedades.Rows.Add("Registros Activos", numRegistros.ToString());
                dgvPropiedades.Rows.Add("Tamaño por Registro", $"{Registro.TAMANO_REGISTRO} bytes");
                dgvPropiedades.Rows.Add("Tamaño Índice por Registro", $"{IndiceRegistro.TAMANO_INDICE} bytes");
                dgvPropiedades.Rows.Add("Fecha Creación", fileDatos.CreationTime.ToString("dd/MM/yyyy HH:mm:ss"));
                dgvPropiedades.Rows.Add("Última Modificación", fileDatos.LastWriteTime.ToString("dd/MM/yyyy HH:mm:ss"));

                MessageBox.Show("Propiedades cargadas exitosamente.", "Éxito", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener propiedades: {ex.Message}", "Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDatos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar que no sea el encabezado
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvDatos.Rows[e.RowIndex];

                    // Cargar los datos en los controles
                    txtID.Text = row.Cells["ID"].Value?.ToString() ?? "";
                    txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                    txtDescripcion.Text = row.Cells["Descripción"].Value?.ToString() ?? "";
                    
                    // Cargar la fecha
                    string fechaStr = row.Cells["Fecha"].Value?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(fechaStr))
                    {
                        if (DateTime.TryParse(fechaStr, out DateTime fecha))
                        {
                            dtpFecha.Value = fecha;
                        }
                    }

                    // Enfocar el control de nombre para editar
                    txtNombre.Focus();
                    txtNombre.SelectAll();

                    // Cambiar el título del GroupBox para indicar modo edición
                    groupBoxEntrada.Text = "Entrada de Datos - EDITANDO ID: " + txtID.Text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cargar registro: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("Debe abrir o crear un archivo primero.", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("No hay un registro seleccionado para modificar.\n" +
                              "Haga doble clic en una fila del DataGridView para editarla.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre.", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            try
            {
                int id = Convert.ToInt32(txtID.Text);
                string nombre = txtNombre.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                string fecha = dtpFecha.Value.ToString("dd/MM/yyyy");

                // Buscar la fila en el DataGridView
                bool encontrado = false;
                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (row.Cells["ID"].Value != null &&
                        Convert.ToInt32(row.Cells["ID"].Value) == id)
                    {
                        // Actualizar la fila en el DataGridView
                        row.Cells["Nombre"].Value = nombre;
                        row.Cells["Descripción"].Value = descripcion;
                        row.Cells["Fecha"].Value = fecha;
                        encontrado = true;
                        break;
                    }
                }

                if (encontrado)
                {
                    modificado = true;
                    
                    // Restaurar el título del GroupBox
                    groupBoxEntrada.Text = "Entrada de Datos";
                    
                    // Limpiar controles
                    LimpiarControlesEntrada();
                    
                    MessageBox.Show("Registro modificado en el DataGridView.\n" +
                                  "No olvide guardar los cambios para persistir en el archivo.",
                                  "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró el registro en el DataGridView.",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar registro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (archivoIndexado == null)
            {
                MessageBox.Show("Debe abrir o crear un archivo primero.", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBuscarID.Text))
            {
                MessageBox.Show("Ingrese un ID para buscar.", "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBuscarID.Focus();
                return;
            }

            try
            {
                int idBuscado = Convert.ToInt32(txtBuscarID.Text);
                Registro? registro = archivoIndexado.Leer(idBuscado);

                if (registro != null)
                {
                    // Limpiar selección anterior
                    dgvDatos.ClearSelection();

                    // Buscar la fila en el DataGridView
                    bool encontrado = false;
                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        if (row.Cells["ID"].Value != null &&
                            Convert.ToInt32(row.Cells["ID"].Value) == idBuscado)
                        {
                            row.Selected = true;
                            dgvDatos.FirstDisplayedScrollingRowIndex = row.Index;
                            encontrado = true;

                            // Mostrar información en un mensaje
                            MessageBox.Show(
                                $"Registro encontrado:\n\n" +
                                $"ID: {registro.ID}\n" +
                                $"Nombre: {registro.Nombre}\n" +
                                $"Descripción: {registro.Descripcion}\n" +
                                $"Fecha: {registro.Fecha}\n\n" +
                                $"Haga doble clic en la fila para editarla.",
                                "Registro Encontrado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            break;
                        }
                    }

                    if (!encontrado)
                    {
                        MessageBox.Show($"El registro con ID {idBuscado} existe pero no está visible.",
                                      "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show($"No se encontró ningún registro con ID {idBuscado}.",
                                  "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtBuscarID.Clear();
                txtBuscarID.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("El ID debe ser un número entero válido.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBuscarID.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscarID_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, backspace y Enter
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Si presiona Enter, ejecutar búsqueda
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnBuscar_Click(sender, e);
                e.Handled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (modificado)
            {
                DialogResult result = MessageBox.Show(
                    "Hay cambios sin guardar. ¿Desea guardarlos antes de salir?",
                    "Cambios sin guardar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    btnGuardar_Click(this, EventArgs.Empty);
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }
    }
}
