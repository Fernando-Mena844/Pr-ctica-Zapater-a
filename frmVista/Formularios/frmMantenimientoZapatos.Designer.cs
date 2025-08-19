namespace Vistas
{
    partial class frmMantenimientoZapatos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tbMantenimentoZapatos = new System.Windows.Forms.TabControl();
            this.frmtbRegistrarZapatos = new System.Windows.Forms.TabPage();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnAñadirImagen = new System.Windows.Forms.Button();
            this.gbProductos = new System.Windows.Forms.GroupBox();
            this.btnLimpiarRegistros = new System.Windows.Forms.Button();
            this.dgvRegistrarZapatos = new System.Windows.Forms.DataGridView();
            this.gbInfoZapato = new System.Windows.Forms.GroupBox();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.dtpFechaRegistro = new System.Windows.Forms.DateTimePicker();
            this.txtPrecioZapato = new System.Windows.Forms.TextBox();
            this.txtNombreZapato = new System.Windows.Forms.TextBox();
            this.lblCategoriaZapato = new System.Windows.Forms.Label();
            this.lblFechaRegistroZapato = new System.Windows.Forms.Label();
            this.lblPreicioZapato = new System.Windows.Forms.Label();
            this.lblNombreZapato = new System.Windows.Forms.Label();
            this.frmtbActualizarInformacion = new System.Windows.Forms.TabPage();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.btnActualizarInformacion = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnLimpiarActualizaciones = new System.Windows.Forms.Button();
            this.dgvActualizarZapatos = new System.Windows.Forms.DataGridView();
            this.gbInformacionZapato = new System.Windows.Forms.GroupBox();
            this.cmbCategoriaActualizada = new System.Windows.Forms.ComboBox();
            this.dtpRegistroActualizado = new System.Windows.Forms.DateTimePicker();
            this.txtPrecioActualizado = new System.Windows.Forms.TextBox();
            this.txtZapatoActualizado = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblZapato = new System.Windows.Forms.Label();
            this.tbMantenimentoZapatos.SuspendLayout();
            this.frmtbRegistrarZapatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gbProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrarZapatos)).BeginInit();
            this.gbInfoZapato.SuspendLayout();
            this.frmtbActualizarInformacion.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizarZapatos)).BeginInit();
            this.gbInformacionZapato.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbMantenimentoZapatos
            // 
            this.tbMantenimentoZapatos.Controls.Add(this.frmtbRegistrarZapatos);
            this.tbMantenimentoZapatos.Controls.Add(this.frmtbActualizarInformacion);
            this.tbMantenimentoZapatos.Location = new System.Drawing.Point(12, 12);
            this.tbMantenimentoZapatos.Name = "tbMantenimentoZapatos";
            this.tbMantenimentoZapatos.SelectedIndex = 0;
            this.tbMantenimentoZapatos.Size = new System.Drawing.Size(895, 527);
            this.tbMantenimentoZapatos.TabIndex = 0;
            // 
            // frmtbRegistrarZapatos
            // 
            this.frmtbRegistrarZapatos.Controls.Add(this.pictureBox1);
            this.frmtbRegistrarZapatos.Controls.Add(this.btnEliminar);
            this.frmtbRegistrarZapatos.Controls.Add(this.btnRegistrar);
            this.frmtbRegistrarZapatos.Controls.Add(this.btnAñadirImagen);
            this.frmtbRegistrarZapatos.Controls.Add(this.gbProductos);
            this.frmtbRegistrarZapatos.Controls.Add(this.gbInfoZapato);
            this.frmtbRegistrarZapatos.Location = new System.Drawing.Point(4, 22);
            this.frmtbRegistrarZapatos.Name = "frmtbRegistrarZapatos";
            this.frmtbRegistrarZapatos.Padding = new System.Windows.Forms.Padding(3);
            this.frmtbRegistrarZapatos.Size = new System.Drawing.Size(887, 501);
            this.frmtbRegistrarZapatos.TabIndex = 0;
            this.frmtbRegistrarZapatos.Text = "Registrar zapatos";
            this.frmtbRegistrarZapatos.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(658, 15);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(187, 137);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(658, 243);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(187, 26);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(658, 206);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(187, 26);
            this.btnRegistrar.TabIndex = 2;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // btnAñadirImagen
            // 
            this.btnAñadirImagen.Location = new System.Drawing.Point(658, 174);
            this.btnAñadirImagen.Name = "btnAñadirImagen";
            this.btnAñadirImagen.Size = new System.Drawing.Size(187, 26);
            this.btnAñadirImagen.TabIndex = 2;
            this.btnAñadirImagen.Text = "Añadir imagen";
            this.btnAñadirImagen.UseVisualStyleBackColor = true;
            // 
            // gbProductos
            // 
            this.gbProductos.Controls.Add(this.btnLimpiarRegistros);
            this.gbProductos.Controls.Add(this.dgvRegistrarZapatos);
            this.gbProductos.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold);
            this.gbProductos.Location = new System.Drawing.Point(24, 275);
            this.gbProductos.Name = "gbProductos";
            this.gbProductos.Size = new System.Drawing.Size(840, 201);
            this.gbProductos.TabIndex = 1;
            this.gbProductos.TabStop = false;
            this.gbProductos.Text = "Productos del almacen";
            // 
            // btnLimpiarRegistros
            // 
            this.btnLimpiarRegistros.Location = new System.Drawing.Point(190, -7);
            this.btnLimpiarRegistros.Name = "btnLimpiarRegistros";
            this.btnLimpiarRegistros.Size = new System.Drawing.Size(402, 26);
            this.btnLimpiarRegistros.TabIndex = 4;
            this.btnLimpiarRegistros.Text = "Limpiar campos";
            this.btnLimpiarRegistros.UseVisualStyleBackColor = true;
            this.btnLimpiarRegistros.Click += new System.EventHandler(this.btnLimpiarRegistros_Click);
            // 
            // dgvRegistrarZapatos
            // 
            this.dgvRegistrarZapatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistrarZapatos.Location = new System.Drawing.Point(7, 25);
            this.dgvRegistrarZapatos.Name = "dgvRegistrarZapatos";
            this.dgvRegistrarZapatos.Size = new System.Drawing.Size(814, 170);
            this.dgvRegistrarZapatos.TabIndex = 0;
            this.dgvRegistrarZapatos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRegistrarZapatos_CellDoubleClick);
            // 
            // gbInfoZapato
            // 
            this.gbInfoZapato.Controls.Add(this.cmbCategoria);
            this.gbInfoZapato.Controls.Add(this.dtpFechaRegistro);
            this.gbInfoZapato.Controls.Add(this.txtPrecioZapato);
            this.gbInfoZapato.Controls.Add(this.txtNombreZapato);
            this.gbInfoZapato.Controls.Add(this.lblCategoriaZapato);
            this.gbInfoZapato.Controls.Add(this.lblFechaRegistroZapato);
            this.gbInfoZapato.Controls.Add(this.lblPreicioZapato);
            this.gbInfoZapato.Controls.Add(this.lblNombreZapato);
            this.gbInfoZapato.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInfoZapato.Location = new System.Drawing.Point(24, 15);
            this.gbInfoZapato.Name = "gbInfoZapato";
            this.gbInfoZapato.Size = new System.Drawing.Size(592, 234);
            this.gbInfoZapato.TabIndex = 0;
            this.gbInfoZapato.TabStop = false;
            this.gbInfoZapato.Text = "Información del zapato";
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.Location = new System.Drawing.Point(244, 159);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(325, 26);
            this.cmbCategoria.TabIndex = 5;
            // 
            // dtpFechaRegistro
            // 
            this.dtpFechaRegistro.Location = new System.Drawing.Point(244, 112);
            this.dtpFechaRegistro.Name = "dtpFechaRegistro";
            this.dtpFechaRegistro.Size = new System.Drawing.Size(325, 25);
            this.dtpFechaRegistro.TabIndex = 4;
            // 
            // txtPrecioZapato
            // 
            this.txtPrecioZapato.Location = new System.Drawing.Point(244, 76);
            this.txtPrecioZapato.Name = "txtPrecioZapato";
            this.txtPrecioZapato.Size = new System.Drawing.Size(325, 25);
            this.txtPrecioZapato.TabIndex = 3;
            // 
            // txtNombreZapato
            // 
            this.txtNombreZapato.Location = new System.Drawing.Point(244, 32);
            this.txtNombreZapato.Name = "txtNombreZapato";
            this.txtNombreZapato.Size = new System.Drawing.Size(325, 25);
            this.txtNombreZapato.TabIndex = 3;
            // 
            // lblCategoriaZapato
            // 
            this.lblCategoriaZapato.AutoSize = true;
            this.lblCategoriaZapato.Location = new System.Drawing.Point(30, 163);
            this.lblCategoriaZapato.Name = "lblCategoriaZapato";
            this.lblCategoriaZapato.Size = new System.Drawing.Size(80, 18);
            this.lblCategoriaZapato.TabIndex = 2;
            this.lblCategoriaZapato.Text = "Categoría";
            // 
            // lblFechaRegistroZapato
            // 
            this.lblFechaRegistroZapato.AutoSize = true;
            this.lblFechaRegistroZapato.Location = new System.Drawing.Point(24, 115);
            this.lblFechaRegistroZapato.Name = "lblFechaRegistroZapato";
            this.lblFechaRegistroZapato.Size = new System.Drawing.Size(144, 18);
            this.lblFechaRegistroZapato.TabIndex = 1;
            this.lblFechaRegistroZapato.Text = "Fecha de registro";
            // 
            // lblPreicioZapato
            // 
            this.lblPreicioZapato.AutoSize = true;
            this.lblPreicioZapato.Location = new System.Drawing.Point(27, 76);
            this.lblPreicioZapato.Name = "lblPreicioZapato";
            this.lblPreicioZapato.Size = new System.Drawing.Size(64, 18);
            this.lblPreicioZapato.TabIndex = 1;
            this.lblPreicioZapato.Text = "Precio:";
            // 
            // lblNombreZapato
            // 
            this.lblNombreZapato.AutoSize = true;
            this.lblNombreZapato.Location = new System.Drawing.Point(24, 35);
            this.lblNombreZapato.Name = "lblNombreZapato";
            this.lblNombreZapato.Size = new System.Drawing.Size(152, 18);
            this.lblNombreZapato.TabIndex = 0;
            this.lblNombreZapato.Text = "Nombre del zapato:";
            // 
            // frmtbActualizarInformacion
            // 
            this.frmtbActualizarInformacion.Controls.Add(this.txtBuscar);
            this.frmtbActualizarInformacion.Controls.Add(this.lblBuscar);
            this.frmtbActualizarInformacion.Controls.Add(this.btnActualizarInformacion);
            this.frmtbActualizarInformacion.Controls.Add(this.btnBuscar);
            this.frmtbActualizarInformacion.Controls.Add(this.groupBox1);
            this.frmtbActualizarInformacion.Controls.Add(this.gbInformacionZapato);
            this.frmtbActualizarInformacion.Location = new System.Drawing.Point(4, 22);
            this.frmtbActualizarInformacion.Name = "frmtbActualizarInformacion";
            this.frmtbActualizarInformacion.Padding = new System.Windows.Forms.Padding(3);
            this.frmtbActualizarInformacion.Size = new System.Drawing.Size(887, 501);
            this.frmtbActualizarInformacion.TabIndex = 1;
            this.frmtbActualizarInformacion.Text = "Actulizar información";
            this.frmtbActualizarInformacion.UseVisualStyleBackColor = true;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(645, 54);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(220, 20);
            this.txtBuscar.TabIndex = 6;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(648, 30);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(40, 13);
            this.lblBuscar.TabIndex = 6;
            this.lblBuscar.Text = "Buscar";
            // 
            // btnActualizarInformacion
            // 
            this.btnActualizarInformacion.Location = new System.Drawing.Point(642, 223);
            this.btnActualizarInformacion.Name = "btnActualizarInformacion";
            this.btnActualizarInformacion.Size = new System.Drawing.Size(187, 26);
            this.btnActualizarInformacion.TabIndex = 4;
            this.btnActualizarInformacion.Text = "Actualizar registro";
            this.btnActualizarInformacion.UseVisualStyleBackColor = true;
            this.btnActualizarInformacion.Click += new System.EventHandler(this.btnActualizarInformacion_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(779, 89);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(86, 33);
            this.btnBuscar.TabIndex = 5;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnLimpiarActualizaciones);
            this.groupBox1.Controls.Add(this.dgvActualizarZapatos);
            this.groupBox1.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(25, 277);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(840, 201);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Productos del almacen";
            // 
            // btnLimpiarActualizaciones
            // 
            this.btnLimpiarActualizaciones.Location = new System.Drawing.Point(190, 0);
            this.btnLimpiarActualizaciones.Name = "btnLimpiarActualizaciones";
            this.btnLimpiarActualizaciones.Size = new System.Drawing.Size(402, 26);
            this.btnLimpiarActualizaciones.TabIndex = 7;
            this.btnLimpiarActualizaciones.Text = "Limpiar campos";
            this.btnLimpiarActualizaciones.UseVisualStyleBackColor = true;
            this.btnLimpiarActualizaciones.Click += new System.EventHandler(this.btnLimpiarActualizaciones_Click);
            // 
            // dgvActualizarZapatos
            // 
            this.dgvActualizarZapatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActualizarZapatos.Location = new System.Drawing.Point(18, 25);
            this.dgvActualizarZapatos.Name = "dgvActualizarZapatos";
            this.dgvActualizarZapatos.Size = new System.Drawing.Size(807, 159);
            this.dgvActualizarZapatos.TabIndex = 0;
            this.dgvActualizarZapatos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvActualizarZapatos_CellDoubleClick);
            this.dgvActualizarZapatos.DoubleClick += new System.EventHandler(this.dgvActualizarZapatos_DoubleClick);
            // 
            // gbInformacionZapato
            // 
            this.gbInformacionZapato.Controls.Add(this.cmbCategoriaActualizada);
            this.gbInformacionZapato.Controls.Add(this.dtpRegistroActualizado);
            this.gbInformacionZapato.Controls.Add(this.txtPrecioActualizado);
            this.gbInformacionZapato.Controls.Add(this.txtZapatoActualizado);
            this.gbInformacionZapato.Controls.Add(this.lblCategoria);
            this.gbInformacionZapato.Controls.Add(this.lblFecha);
            this.gbInformacionZapato.Controls.Add(this.lblPrecio);
            this.gbInformacionZapato.Controls.Add(this.lblZapato);
            this.gbInformacionZapato.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInformacionZapato.Location = new System.Drawing.Point(25, 17);
            this.gbInformacionZapato.Name = "gbInformacionZapato";
            this.gbInformacionZapato.Size = new System.Drawing.Size(592, 234);
            this.gbInformacionZapato.TabIndex = 2;
            this.gbInformacionZapato.TabStop = false;
            this.gbInformacionZapato.Text = "Información del zapato";
            // 
            // cmbCategoriaActualizada
            // 
            this.cmbCategoriaActualizada.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoriaActualizada.FormattingEnabled = true;
            this.cmbCategoriaActualizada.Location = new System.Drawing.Point(244, 159);
            this.cmbCategoriaActualizada.Name = "cmbCategoriaActualizada";
            this.cmbCategoriaActualizada.Size = new System.Drawing.Size(325, 26);
            this.cmbCategoriaActualizada.TabIndex = 5;
            // 
            // dtpRegistroActualizado
            // 
            this.dtpRegistroActualizado.Location = new System.Drawing.Point(244, 112);
            this.dtpRegistroActualizado.Name = "dtpRegistroActualizado";
            this.dtpRegistroActualizado.Size = new System.Drawing.Size(325, 25);
            this.dtpRegistroActualizado.TabIndex = 4;
            // 
            // txtPrecioActualizado
            // 
            this.txtPrecioActualizado.Location = new System.Drawing.Point(244, 76);
            this.txtPrecioActualizado.Name = "txtPrecioActualizado";
            this.txtPrecioActualizado.Size = new System.Drawing.Size(325, 25);
            this.txtPrecioActualizado.TabIndex = 3;
            // 
            // txtZapatoActualizado
            // 
            this.txtZapatoActualizado.Location = new System.Drawing.Point(244, 32);
            this.txtZapatoActualizado.Name = "txtZapatoActualizado";
            this.txtZapatoActualizado.Size = new System.Drawing.Size(325, 25);
            this.txtZapatoActualizado.TabIndex = 3;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(30, 163);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(80, 18);
            this.lblCategoria.TabIndex = 2;
            this.lblCategoria.Text = "Categoría";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(24, 115);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(144, 18);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha de registro";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(27, 76);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(64, 18);
            this.lblPrecio.TabIndex = 1;
            this.lblPrecio.Text = "Precio:";
            // 
            // lblZapato
            // 
            this.lblZapato.AutoSize = true;
            this.lblZapato.Location = new System.Drawing.Point(24, 35);
            this.lblZapato.Name = "lblZapato";
            this.lblZapato.Size = new System.Drawing.Size(152, 18);
            this.lblZapato.TabIndex = 0;
            this.lblZapato.Text = "Nombre del zapato:";
            // 
            // frmMantenimientoZapatos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 551);
            this.Controls.Add(this.tbMantenimentoZapatos);
            this.Name = "frmMantenimientoZapatos";
            this.Text = "frmControlador";
            this.Load += new System.EventHandler(this.frmMantenimientoZapatos_Load);
            this.tbMantenimentoZapatos.ResumeLayout(false);
            this.frmtbRegistrarZapatos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gbProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrarZapatos)).EndInit();
            this.gbInfoZapato.ResumeLayout(false);
            this.gbInfoZapato.PerformLayout();
            this.frmtbActualizarInformacion.ResumeLayout(false);
            this.frmtbActualizarInformacion.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizarZapatos)).EndInit();
            this.gbInformacionZapato.ResumeLayout(false);
            this.gbInformacionZapato.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbMantenimentoZapatos;
        private System.Windows.Forms.TabPage frmtbRegistrarZapatos;
        private System.Windows.Forms.GroupBox gbInfoZapato;
        private System.Windows.Forms.TabPage frmtbActualizarInformacion;
        private System.Windows.Forms.GroupBox gbProductos;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.DateTimePicker dtpFechaRegistro;
        private System.Windows.Forms.TextBox txtPrecioZapato;
        private System.Windows.Forms.TextBox txtNombreZapato;
        private System.Windows.Forms.Label lblCategoriaZapato;
        private System.Windows.Forms.Label lblFechaRegistroZapato;
        private System.Windows.Forms.Label lblPreicioZapato;
        private System.Windows.Forms.Label lblNombreZapato;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbInformacionZapato;
        private System.Windows.Forms.ComboBox cmbCategoriaActualizada;
        private System.Windows.Forms.DateTimePicker dtpRegistroActualizado;
        private System.Windows.Forms.TextBox txtPrecioActualizado;
        private System.Windows.Forms.TextBox txtZapatoActualizado;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblZapato;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnAñadirImagen;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Button btnActualizarInformacion;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvRegistrarZapatos;
        private System.Windows.Forms.DataGridView dgvActualizarZapatos;
        private System.Windows.Forms.Button btnLimpiarRegistros;
        private System.Windows.Forms.Button btnLimpiarActualizaciones;
    }
}