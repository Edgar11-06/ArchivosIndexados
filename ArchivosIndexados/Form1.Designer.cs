namespace ArchivosIndexados
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxOperaciones = new GroupBox();
            groupBoxBusqueda = new GroupBox();
            btnBuscar = new Button();
            txtBuscarID = new TextBox();
            lblBuscarID = new Label();
            btnRenombrar = new Button();
            btnCopiar = new Button();
            btnMover = new Button();
            btnEliminarArchivo = new Button();
            btnPropiedades = new Button();
            btnAbrir = new Button();
            btnCrear = new Button();
            groupBoxDatos = new GroupBox();
            btnEliminarFila = new Button();
            btnGuardar = new Button();
            btnAgregarFila = new Button();
            dgvDatos = new DataGridView();
            lblRutaArchivo = new Label();
            groupBoxPropiedades = new GroupBox();
            dgvPropiedades = new DataGridView();
            Propiedad = new DataGridViewTextBoxColumn();
            Valor = new DataGridViewTextBoxColumn();
            groupBoxEntrada = new GroupBox();
            btnModificar = new Button();
            dtpFecha = new DateTimePicker();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            txtID = new TextBox();
            lblFecha = new Label();
            lblDescripcion = new Label();
            lblNombre = new Label();
            lblID = new Label();
            groupBoxOperaciones.SuspendLayout();
            groupBoxBusqueda.SuspendLayout();
            groupBoxDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            groupBoxPropiedades.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            groupBoxEntrada.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxOperaciones
            // 
            groupBoxOperaciones.Controls.Add(groupBoxBusqueda);
            groupBoxOperaciones.Controls.Add(btnRenombrar);
            groupBoxOperaciones.Controls.Add(btnCopiar);
            groupBoxOperaciones.Controls.Add(btnMover);
            groupBoxOperaciones.Controls.Add(btnEliminarArchivo);
            groupBoxOperaciones.Controls.Add(btnPropiedades);
            groupBoxOperaciones.Controls.Add(btnAbrir);
            groupBoxOperaciones.Controls.Add(btnCrear);
            groupBoxOperaciones.Location = new Point(14, 16);
            groupBoxOperaciones.Margin = new Padding(3, 4, 3, 4);
            groupBoxOperaciones.Name = "groupBoxOperaciones";
            groupBoxOperaciones.Padding = new Padding(3, 4, 3, 4);
            groupBoxOperaciones.Size = new Size(229, 520);
            groupBoxOperaciones.TabIndex = 0;
            groupBoxOperaciones.TabStop = false;
            groupBoxOperaciones.Text = "Operaciones de Archivo";
            // 
            // groupBoxBusqueda
            // 
            groupBoxBusqueda.Controls.Add(btnBuscar);
            groupBoxBusqueda.Controls.Add(txtBuscarID);
            groupBoxBusqueda.Controls.Add(lblBuscarID);
            groupBoxBusqueda.Location = new Point(17, 380);
            groupBoxBusqueda.Margin = new Padding(3, 4, 3, 4);
            groupBoxBusqueda.Name = "groupBoxBusqueda";
            groupBoxBusqueda.Padding = new Padding(3, 4, 3, 4);
            groupBoxBusqueda.Size = new Size(194, 125);
            groupBoxBusqueda.TabIndex = 7;
            groupBoxBusqueda.TabStop = false;
            groupBoxBusqueda.Text = "Búsqueda";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(11, 76);
            btnBuscar.Margin = new Padding(3, 4, 3, 4);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(170, 35);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar por ID";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscarID
            // 
            txtBuscarID.Location = new Point(52, 37);
            txtBuscarID.Margin = new Padding(3, 4, 3, 4);
            txtBuscarID.Name = "txtBuscarID";
            txtBuscarID.Size = new Size(129, 27);
            txtBuscarID.TabIndex = 1;
            txtBuscarID.KeyPress += txtBuscarID_KeyPress;
            // 
            // lblBuscarID
            // 
            lblBuscarID.AutoSize = true;
            lblBuscarID.Location = new Point(11, 41);
            lblBuscarID.Name = "lblBuscarID";
            lblBuscarID.Size = new Size(27, 20);
            lblBuscarID.TabIndex = 0;
            lblBuscarID.Text = "ID:";
            // 
            // btnRenombrar
            // 
            btnRenombrar.Location = new Point(17, 313);
            btnRenombrar.Margin = new Padding(3, 4, 3, 4);
            btnRenombrar.Name = "btnRenombrar";
            btnRenombrar.Size = new Size(194, 40);
            btnRenombrar.TabIndex = 6;
            btnRenombrar.Text = "Renombrar Archivo";
            btnRenombrar.UseVisualStyleBackColor = true;
            btnRenombrar.Click += btnRenombrar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(17, 265);
            btnCopiar.Margin = new Padding(3, 4, 3, 4);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(194, 40);
            btnCopiar.TabIndex = 5;
            btnCopiar.Text = "Copiar Archivo";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnMover
            // 
            btnMover.Location = new Point(17, 217);
            btnMover.Margin = new Padding(3, 4, 3, 4);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(194, 40);
            btnMover.TabIndex = 4;
            btnMover.Text = "Mover Archivo";
            btnMover.UseVisualStyleBackColor = true;
            btnMover.Click += btnMover_Click;
            // 
            // btnEliminarArchivo
            // 
            btnEliminarArchivo.Location = new Point(17, 169);
            btnEliminarArchivo.Margin = new Padding(3, 4, 3, 4);
            btnEliminarArchivo.Name = "btnEliminarArchivo";
            btnEliminarArchivo.Size = new Size(194, 40);
            btnEliminarArchivo.TabIndex = 3;
            btnEliminarArchivo.Text = "Eliminar Archivo";
            btnEliminarArchivo.UseVisualStyleBackColor = true;
            btnEliminarArchivo.Click += btnEliminarArchivo_Click;
            // 
            // btnPropiedades
            // 
            btnPropiedades.Location = new Point(17, 121);
            btnPropiedades.Margin = new Padding(3, 4, 3, 4);
            btnPropiedades.Name = "btnPropiedades";
            btnPropiedades.Size = new Size(194, 40);
            btnPropiedades.TabIndex = 2;
            btnPropiedades.Text = "Ver Propiedades";
            btnPropiedades.UseVisualStyleBackColor = true;
            btnPropiedades.Click += btnPropiedades_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(17, 73);
            btnAbrir.Margin = new Padding(3, 4, 3, 4);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(194, 40);
            btnAbrir.TabIndex = 1;
            btnAbrir.Text = "Abrir Archivo";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(17, 25);
            btnCrear.Margin = new Padding(3, 4, 3, 4);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(194, 40);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "Crear Archivo";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // groupBoxDatos
            // 
            groupBoxDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxDatos.Controls.Add(btnEliminarFila);
            groupBoxDatos.Controls.Add(btnGuardar);
            groupBoxDatos.Controls.Add(btnAgregarFila);
            groupBoxDatos.Controls.Add(dgvDatos);
            groupBoxDatos.Location = new Point(249, 217);
            groupBoxDatos.Margin = new Padding(3, 4, 3, 4);
            groupBoxDatos.Name = "groupBoxDatos";
            groupBoxDatos.Padding = new Padding(3, 4, 3, 4);
            groupBoxDatos.Size = new Size(766, 305);
            groupBoxDatos.TabIndex = 1;
            groupBoxDatos.TabStop = false;
            groupBoxDatos.Text = "Datos del Archivo";
            // 
            // btnEliminarFila
            // 
            btnEliminarFila.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEliminarFila.Location = new Point(178, 252);
            btnEliminarFila.Margin = new Padding(3, 4, 3, 4);
            btnEliminarFila.Name = "btnEliminarFila";
            btnEliminarFila.Size = new Size(126, 40);
            btnEliminarFila.TabIndex = 3;
            btnEliminarFila.Text = "Eliminar Fila";
            btnEliminarFila.UseVisualStyleBackColor = true;
            btnEliminarFila.Click += btnEliminarFila_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGuardar.Location = new Point(346, 252);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 40);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar Cambios";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnAgregarFila
            // 
            btnAgregarFila.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAgregarFila.Location = new Point(10, 252);
            btnAgregarFila.Margin = new Padding(3, 4, 3, 4);
            btnAgregarFila.Name = "btnAgregarFila";
            btnAgregarFila.Size = new Size(137, 40);
            btnAgregarFila.TabIndex = 1;
            btnAgregarFila.Text = "Agregar Registro";
            btnAgregarFila.UseVisualStyleBackColor = true;
            btnAgregarFila.Click += btnAgregarFila_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(10, 29);
            dgvDatos.Margin = new Padding(3, 4, 3, 4);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(749, 215);
            dgvDatos.TabIndex = 0;
            dgvDatos.CellDoubleClick += dgvDatos_CellDoubleClick;
            // 
            // lblRutaArchivo
            // 
            lblRutaArchivo.AutoSize = true;
            lblRutaArchivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRutaArchivo.Location = new Point(249, 20);
            lblRutaArchivo.Name = "lblRutaArchivo";
            lblRutaArchivo.Size = new Size(170, 20);
            lblRutaArchivo.TabIndex = 2;
            lblRutaArchivo.Text = "Ningún archivo abierto";
            // 
            // groupBoxPropiedades
            // 
            groupBoxPropiedades.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxPropiedades.Controls.Add(dgvPropiedades);
            groupBoxPropiedades.Location = new Point(249, 531);
            groupBoxPropiedades.Margin = new Padding(3, 4, 3, 4);
            groupBoxPropiedades.Name = "groupBoxPropiedades";
            groupBoxPropiedades.Padding = new Padding(3, 4, 3, 4);
            groupBoxPropiedades.Size = new Size(766, 200);
            groupBoxPropiedades.TabIndex = 3;
            groupBoxPropiedades.TabStop = false;
            groupBoxPropiedades.Text = "Propiedades del Archivo";
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.AllowUserToAddRows = false;
            dgvPropiedades.AllowUserToDeleteRows = false;
            dgvPropiedades.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Columns.AddRange(new DataGridViewColumn[] { Propiedad, Valor });
            dgvPropiedades.Location = new Point(10, 29);
            dgvPropiedades.Margin = new Padding(3, 4, 3, 4);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.ReadOnly = true;
            dgvPropiedades.RowHeadersWidth = 51;
            dgvPropiedades.Size = new Size(749, 163);
            dgvPropiedades.TabIndex = 0;
            // 
            // Propiedad
            // 
            Propiedad.HeaderText = "Propiedad";
            Propiedad.MinimumWidth = 6;
            Propiedad.Name = "Propiedad";
            Propiedad.ReadOnly = true;
            Propiedad.Width = 200;
            // 
            // Valor
            // 
            Valor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Valor.HeaderText = "Valor";
            Valor.MinimumWidth = 6;
            Valor.Name = "Valor";
            Valor.ReadOnly = true;
            // 
            // groupBoxEntrada
            // 
            groupBoxEntrada.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxEntrada.Controls.Add(btnModificar);
            groupBoxEntrada.Controls.Add(dtpFecha);
            groupBoxEntrada.Controls.Add(txtDescripcion);
            groupBoxEntrada.Controls.Add(txtNombre);
            groupBoxEntrada.Controls.Add(txtID);
            groupBoxEntrada.Controls.Add(lblFecha);
            groupBoxEntrada.Controls.Add(lblDescripcion);
            groupBoxEntrada.Controls.Add(lblNombre);
            groupBoxEntrada.Controls.Add(lblID);
            groupBoxEntrada.Location = new Point(249, 49);
            groupBoxEntrada.Margin = new Padding(3, 4, 3, 4);
            groupBoxEntrada.Name = "groupBoxEntrada";
            groupBoxEntrada.Padding = new Padding(3, 4, 3, 4);
            groupBoxEntrada.Size = new Size(766, 160);
            groupBoxEntrada.TabIndex = 4;
            groupBoxEntrada.TabStop = false;
            groupBoxEntrada.Text = "Entrada de Datos";
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(575, 105);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(172, 35);
            btnModificar.TabIndex = 8;
            btnModificar.Text = "Modificar Registro";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(479, 105);
            dtpFecha.Margin = new Padding(3, 4, 3, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(89, 27);
            dtpFecha.TabIndex = 7;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(105, 105);
            txtDescripcion.Margin = new Padding(3, 4, 3, 4);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(268, 27);
            txtDescripcion.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(479, 56);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(268, 27);
            txtNombre.TabIndex = 5;
            // 
            // txtID
            // 
            txtID.Location = new Point(105, 56);
            txtID.Margin = new Padding(3, 4, 3, 4);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(114, 27);
            txtID.TabIndex = 4;
            txtID.TabStop = false;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(418, 109);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(17, 109);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(90, 20);
            lblDescripcion.TabIndex = 2;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(405, 60);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre:";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(17, 60);
            lblID.Name = "lblID";
            lblID.Size = new Size(27, 20);
            lblID.TabIndex = 0;
            lblID.Text = "ID:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 747);
            Controls.Add(groupBoxEntrada);
            Controls.Add(groupBoxPropiedades);
            Controls.Add(lblRutaArchivo);
            Controls.Add(groupBoxDatos);
            Controls.Add(groupBoxOperaciones);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1044, 783);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestor de Archivos Indexados";
            groupBoxOperaciones.ResumeLayout(false);
            groupBoxBusqueda.ResumeLayout(false);
            groupBoxBusqueda.PerformLayout();
            groupBoxDatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            groupBoxPropiedades.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            groupBoxEntrada.ResumeLayout(false);
            groupBoxEntrada.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxOperaciones;
        private Button btnCrear;
        private Button btnAbrir;
        private Button btnPropiedades;
        private Button btnEliminarArchivo;
        private Button btnMover;
        private Button btnCopiar;
        private Button btnRenombrar;
        private GroupBox groupBoxDatos;
        private DataGridView dgvDatos;
        private Button btnAgregarFila;
        private Button btnGuardar;
        private Button btnEliminarFila;
        private Label lblRutaArchivo;
        private GroupBox groupBoxPropiedades;
        private DataGridView dgvPropiedades;
        private DataGridViewTextBoxColumn Propiedad;
        private DataGridViewTextBoxColumn Valor;
        private GroupBox groupBoxEntrada;
        private Label lblID;
        private Label lblNombre;
        private Label lblDescripcion;
        private Label lblFecha;
        private TextBox txtID;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private DateTimePicker dtpFecha;
        private GroupBox groupBoxBusqueda;
        private Button btnBuscar;
        private TextBox txtBuscarID;
        private Label lblBuscarID;
        private Button btnModificar;
    }
}
