namespace Veterinaria_3196324_20070401
{
    partial class FrmConsulta_3196324_20070401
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpBuscar = new System.Windows.Forms.GroupBox();
            this.lblBuscarId = new System.Windows.Forms.Label();
            this.txtBuscarId = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.grpDetalle = new System.Windows.Forms.GroupBox();
            this.lblDetNombreDueno = new System.Windows.Forms.Label();
            this.txtDetNombreDueno = new System.Windows.Forms.TextBox();
            this.lblDetTelefono = new System.Windows.Forms.Label();
            this.txtDetTelefono = new System.Windows.Forms.TextBox();
            this.lblDetCorreo = new System.Windows.Forms.Label();
            this.txtDetCorreo = new System.Windows.Forms.TextBox();
            this.lblDetNombreMascota = new System.Windows.Forms.Label();
            this.txtDetNombreMascota = new System.Windows.Forms.TextBox();
            this.lblDetEspecie = new System.Windows.Forms.Label();
            this.txtDetEspecie = new System.Windows.Forms.TextBox();
            this.lblDetRaza = new System.Windows.Forms.Label();
            this.txtDetRaza = new System.Windows.Forms.TextBox();
            this.lblDetColor = new System.Windows.Forms.Label();
            this.txtDetColor = new System.Windows.Forms.TextBox();
            this.lblDetPeso = new System.Windows.Forms.Label();
            this.txtDetPeso = new System.Windows.Forms.TextBox();
            this.dgvMascotas = new System.Windows.Forms.DataGridView();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grpBuscar.SuspendLayout();
            this.grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMascotas)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBuscar
            // 
            this.grpBuscar.BackColor = System.Drawing.Color.DarkSalmon;
            this.grpBuscar.Controls.Add(this.lblBuscarId);
            this.grpBuscar.Controls.Add(this.txtBuscarId);
            this.grpBuscar.Controls.Add(this.btnBuscar);
            this.grpBuscar.Font = new System.Drawing.Font("Book Antiqua", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBuscar.ForeColor = System.Drawing.Color.Black;
            this.grpBuscar.Location = new System.Drawing.Point(12, 78);
            this.grpBuscar.Name = "grpBuscar";
            this.grpBuscar.Size = new System.Drawing.Size(881, 72);
            this.grpBuscar.TabIndex = 3;
            this.grpBuscar.TabStop = false;
            this.grpBuscar.Text = "Buscar por ID";
            // 
            // lblBuscarId
            // 
            this.lblBuscarId.AutoSize = true;
            this.lblBuscarId.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscarId.Location = new System.Drawing.Point(8, 37);
            this.lblBuscarId.Name = "lblBuscarId";
            this.lblBuscarId.Size = new System.Drawing.Size(33, 21);
            this.lblBuscarId.TabIndex = 0;
            this.lblBuscarId.Text = "ID:";
            // 
            // txtBuscarId
            // 
            this.txtBuscarId.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarId.Location = new System.Drawing.Point(51, 34);
            this.txtBuscarId.Name = "txtBuscarId";
            this.txtBuscarId.Size = new System.Drawing.Size(111, 27);
            this.txtBuscarId.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.BackColor = System.Drawing.Color.Sienna;
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(197, 30);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(114, 28);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = false;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // grpDetalle
            // 
            this.grpDetalle.BackColor = System.Drawing.Color.DarkSalmon;
            this.grpDetalle.Controls.Add(this.lblDetNombreDueno);
            this.grpDetalle.Controls.Add(this.txtDetNombreDueno);
            this.grpDetalle.Controls.Add(this.lblDetTelefono);
            this.grpDetalle.Controls.Add(this.txtDetTelefono);
            this.grpDetalle.Controls.Add(this.lblDetCorreo);
            this.grpDetalle.Controls.Add(this.txtDetCorreo);
            this.grpDetalle.Controls.Add(this.lblDetNombreMascota);
            this.grpDetalle.Controls.Add(this.txtDetNombreMascota);
            this.grpDetalle.Controls.Add(this.lblDetEspecie);
            this.grpDetalle.Controls.Add(this.txtDetEspecie);
            this.grpDetalle.Controls.Add(this.lblDetRaza);
            this.grpDetalle.Controls.Add(this.txtDetRaza);
            this.grpDetalle.Controls.Add(this.lblDetColor);
            this.grpDetalle.Controls.Add(this.txtDetColor);
            this.grpDetalle.Controls.Add(this.lblDetPeso);
            this.grpDetalle.Controls.Add(this.txtDetPeso);
            this.grpDetalle.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDetalle.ForeColor = System.Drawing.Color.Black;
            this.grpDetalle.Location = new System.Drawing.Point(12, 159);
            this.grpDetalle.Name = "grpDetalle";
            this.grpDetalle.Size = new System.Drawing.Size(881, 120);
            this.grpDetalle.TabIndex = 4;
            this.grpDetalle.TabStop = false;
            this.grpDetalle.Text = "Detalle del Registro Encontrado";
            // 
            // lblDetNombreDueno
            // 
            this.lblDetNombreDueno.AutoSize = true;
            this.lblDetNombreDueno.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetNombreDueno.Location = new System.Drawing.Point(8, 30);
            this.lblDetNombreDueno.Name = "lblDetNombreDueno";
            this.lblDetNombreDueno.Size = new System.Drawing.Size(64, 21);
            this.lblDetNombreDueno.TabIndex = 0;
            this.lblDetNombreDueno.Text = "Dueño:";
            // 
            // txtDetNombreDueno
            // 
            this.txtDetNombreDueno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetNombreDueno.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetNombreDueno.Location = new System.Drawing.Point(78, 27);
            this.txtDetNombreDueno.Name = "txtDetNombreDueno";
            this.txtDetNombreDueno.ReadOnly = true;
            this.txtDetNombreDueno.Size = new System.Drawing.Size(150, 27);
            this.txtDetNombreDueno.TabIndex = 1;
            // 
            // lblDetTelefono
            // 
            this.lblDetTelefono.AutoSize = true;
            this.lblDetTelefono.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetTelefono.Location = new System.Drawing.Point(231, 30);
            this.lblDetTelefono.Name = "lblDetTelefono";
            this.lblDetTelefono.Size = new System.Drawing.Size(80, 21);
            this.lblDetTelefono.TabIndex = 2;
            this.lblDetTelefono.Text = "Teléfono:";
            // 
            // txtDetTelefono
            // 
            this.txtDetTelefono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetTelefono.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetTelefono.Location = new System.Drawing.Point(311, 27);
            this.txtDetTelefono.Name = "txtDetTelefono";
            this.txtDetTelefono.ReadOnly = true;
            this.txtDetTelefono.Size = new System.Drawing.Size(124, 27);
            this.txtDetTelefono.TabIndex = 3;
            // 
            // lblDetCorreo
            // 
            this.lblDetCorreo.AutoSize = true;
            this.lblDetCorreo.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetCorreo.Location = new System.Drawing.Point(441, 30);
            this.lblDetCorreo.Name = "lblDetCorreo";
            this.lblDetCorreo.Size = new System.Drawing.Size(64, 21);
            this.lblDetCorreo.TabIndex = 4;
            this.lblDetCorreo.Text = "Correo:";
            // 
            // txtDetCorreo
            // 
            this.txtDetCorreo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetCorreo.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetCorreo.Location = new System.Drawing.Point(511, 27);
            this.txtDetCorreo.Name = "txtDetCorreo";
            this.txtDetCorreo.ReadOnly = true;
            this.txtDetCorreo.Size = new System.Drawing.Size(196, 27);
            this.txtDetCorreo.TabIndex = 5;
            // 
            // lblDetNombreMascota
            // 
            this.lblDetNombreMascota.AutoSize = true;
            this.lblDetNombreMascota.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetNombreMascota.Location = new System.Drawing.Point(8, 75);
            this.lblDetNombreMascota.Name = "lblDetNombreMascota";
            this.lblDetNombreMascota.Size = new System.Drawing.Size(74, 21);
            this.lblDetNombreMascota.TabIndex = 6;
            this.lblDetNombreMascota.Text = "Mascota:";
            // 
            // txtDetNombreMascota
            // 
            this.txtDetNombreMascota.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetNombreMascota.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetNombreMascota.Location = new System.Drawing.Point(88, 72);
            this.txtDetNombreMascota.Name = "txtDetNombreMascota";
            this.txtDetNombreMascota.ReadOnly = true;
            this.txtDetNombreMascota.Size = new System.Drawing.Size(150, 27);
            this.txtDetNombreMascota.TabIndex = 7;
            // 
            // lblDetEspecie
            // 
            this.lblDetEspecie.AutoSize = true;
            this.lblDetEspecie.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetEspecie.Location = new System.Drawing.Point(244, 75);
            this.lblDetEspecie.Name = "lblDetEspecie";
            this.lblDetEspecie.Size = new System.Drawing.Size(69, 21);
            this.lblDetEspecie.TabIndex = 8;
            this.lblDetEspecie.Text = "Especie:";
            // 
            // txtDetEspecie
            // 
            this.txtDetEspecie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetEspecie.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetEspecie.Location = new System.Drawing.Point(319, 72);
            this.txtDetEspecie.Name = "txtDetEspecie";
            this.txtDetEspecie.ReadOnly = true;
            this.txtDetEspecie.Size = new System.Drawing.Size(110, 27);
            this.txtDetEspecie.TabIndex = 9;
            // 
            // lblDetRaza
            // 
            this.lblDetRaza.AutoSize = true;
            this.lblDetRaza.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetRaza.Location = new System.Drawing.Point(441, 75);
            this.lblDetRaza.Name = "lblDetRaza";
            this.lblDetRaza.Size = new System.Drawing.Size(50, 21);
            this.lblDetRaza.TabIndex = 10;
            this.lblDetRaza.Text = "Raza:";
            // 
            // txtDetRaza
            // 
            this.txtDetRaza.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetRaza.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetRaza.Location = new System.Drawing.Point(491, 72);
            this.txtDetRaza.Name = "txtDetRaza";
            this.txtDetRaza.ReadOnly = true;
            this.txtDetRaza.Size = new System.Drawing.Size(110, 27);
            this.txtDetRaza.TabIndex = 11;
            // 
            // lblDetColor
            // 
            this.lblDetColor.AutoSize = true;
            this.lblDetColor.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetColor.Location = new System.Drawing.Point(607, 75);
            this.lblDetColor.Name = "lblDetColor";
            this.lblDetColor.Size = new System.Drawing.Size(55, 21);
            this.lblDetColor.TabIndex = 12;
            this.lblDetColor.Text = "Color:";
            // 
            // txtDetColor
            // 
            this.txtDetColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetColor.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetColor.Location = new System.Drawing.Point(666, 72);
            this.txtDetColor.Name = "txtDetColor";
            this.txtDetColor.ReadOnly = true;
            this.txtDetColor.Size = new System.Drawing.Size(90, 27);
            this.txtDetColor.TabIndex = 13;
            // 
            // lblDetPeso
            // 
            this.lblDetPeso.AutoSize = true;
            this.lblDetPeso.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetPeso.Location = new System.Drawing.Point(745, 33);
            this.lblDetPeso.Name = "lblDetPeso";
            this.lblDetPeso.Size = new System.Drawing.Size(48, 21);
            this.lblDetPeso.TabIndex = 14;
            this.lblDetPeso.Text = "Peso:";
            // 
            // txtDetPeso
            // 
            this.txtDetPeso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.txtDetPeso.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetPeso.Location = new System.Drawing.Point(805, 33);
            this.txtDetPeso.Name = "txtDetPeso";
            this.txtDetPeso.ReadOnly = true;
            this.txtDetPeso.Size = new System.Drawing.Size(70, 27);
            this.txtDetPeso.TabIndex = 15;
            // 
            // dgvMascotas
            // 
            this.dgvMascotas.AllowUserToAddRows = false;
            this.dgvMascotas.AllowUserToDeleteRows = false;
            this.dgvMascotas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMascotas.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(120)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMascotas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvMascotas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMascotas.EnableHeadersVisualStyles = false;
            this.dgvMascotas.Location = new System.Drawing.Point(36, 285);
            this.dgvMascotas.Name = "dgvMascotas";
            this.dgvMascotas.ReadOnly = true;
            this.dgvMascotas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMascotas.Size = new System.Drawing.Size(820, 167);
            this.dgvMascotas.TabIndex = 5;
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.Sienna;
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActualizar.ForeColor = System.Drawing.Color.White;
            this.btnActualizar.Location = new System.Drawing.Point(40, 19);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(122, 28);
            this.btnActualizar.TabIndex = 3;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Sienna;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(201, 19);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(122, 28);
            this.btnEliminar.TabIndex = 6;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.Sienna;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(369, 19);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(136, 28);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.Color.Sienna;
            this.btnRegresar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegresar.FlatAppearance.BorderSize = 0;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegresar.ForeColor = System.Drawing.Color.White;
            this.btnRegresar.Location = new System.Drawing.Point(552, 19);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(122, 28);
            this.btnRegresar.TabIndex = 8;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Sienna;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.FlatAppearance.BorderSize = 0;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Book Antiqua", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(722, 19);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(122, 28);
            this.btnSalir.TabIndex = 9;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.DarkSalmon;
            this.label1.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(154, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(555, 32);
            this.label1.TabIndex = 11;
            this.label1.Text = "FORMULARIO DE CONSULTAS DE MASCOTAS";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.DarkSalmon;
            this.groupBox1.Controls.Add(this.btnSalir);
            this.groupBox1.Controls.Add(this.btnActualizar);
            this.groupBox1.Controls.Add(this.btnEliminar);
            this.groupBox1.Controls.Add(this.btnRegresar);
            this.groupBox1.Controls.Add(this.btnLimpiar);
            this.groupBox1.Location = new System.Drawing.Point(12, 462);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(881, 60);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            // 
            // FrmConsulta_3196324_20070401
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(905, 532);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvMascotas);
            this.Controls.Add(this.grpDetalle);
            this.Controls.Add(this.grpBuscar);
            this.Name = "FrmConsulta_3196324_20070401";
            this.Text = "FrmConsulta";
            this.Load += new System.EventHandler(this.FrmConsulta_3196324_20070401_Load);
            this.grpBuscar.ResumeLayout(false);
            this.grpBuscar.PerformLayout();
            this.grpDetalle.ResumeLayout(false);
            this.grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMascotas)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBuscar;
        private System.Windows.Forms.Label lblBuscarId;
        private System.Windows.Forms.TextBox txtBuscarId;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.Label lblDetNombreDueno;
        private System.Windows.Forms.TextBox txtDetNombreDueno;
        private System.Windows.Forms.Label lblDetTelefono;
        private System.Windows.Forms.TextBox txtDetTelefono;
        private System.Windows.Forms.Label lblDetCorreo;
        private System.Windows.Forms.TextBox txtDetCorreo;
        private System.Windows.Forms.Label lblDetNombreMascota;
        private System.Windows.Forms.TextBox txtDetNombreMascota;
        private System.Windows.Forms.Label lblDetEspecie;
        private System.Windows.Forms.TextBox txtDetEspecie;
        private System.Windows.Forms.Label lblDetRaza;
        private System.Windows.Forms.TextBox txtDetRaza;
        private System.Windows.Forms.Label lblDetColor;
        private System.Windows.Forms.TextBox txtDetColor;
        private System.Windows.Forms.Label lblDetPeso;
        private System.Windows.Forms.TextBox txtDetPeso;
        private System.Windows.Forms.DataGridView dgvMascotas;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}