namespace P3U3242310348ED3A
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dgvDatosS = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtSueldo = new System.Windows.Forms.TextBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Controles = new System.Windows.Forms.GroupBox();
            this.btnElimInicio = new System.Windows.Forms.Button();
            this.btnElimFinal = new System.Windows.Forms.Button();
            this.btnAggFinal = new System.Windows.Forms.Button();
            this.btnAggInicio = new System.Windows.Forms.Button();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosS)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.Controles.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDatosS
            // 
            this.dgvDatosS.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dgvDatosS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatosS.Location = new System.Drawing.Point(356, 265);
            this.dgvDatosS.Name = "dgvDatosS";
            this.dgvDatosS.Size = new System.Drawing.Size(522, 261);
            this.dgvDatosS.TabIndex = 0;
            this.dgvDatosS.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDatosS_CellContentClick);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.txtSueldo);
            this.groupBox1.Controls.Add(this.dtpFecha);
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.txtCedula);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(23, 45);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(463, 196);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informacion del trabajador";
            // 
            // txtSueldo
            // 
            this.txtSueldo.Location = new System.Drawing.Point(110, 132);
            this.txtSueldo.Name = "txtSueldo";
            this.txtSueldo.Size = new System.Drawing.Size(100, 26);
            this.txtSueldo.TabIndex = 6;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(110, 99);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(347, 26);
            this.dtpFecha.TabIndex = 2;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(122, 63);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 26);
            this.txtNombre.TabIndex = 5;
            // 
            // txtCedula
            // 
            this.txtCedula.Location = new System.Drawing.Point(110, 30);
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(100, 26);
            this.txtCedula.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Sueldo : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fecha : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cedula :";
            // 
            // Controles
            // 
            this.Controles.BackColor = System.Drawing.Color.Transparent;
            this.Controles.Controls.Add(this.btnElimInicio);
            this.Controles.Controls.Add(this.btnElimFinal);
            this.Controles.Controls.Add(this.btnAggFinal);
            this.Controles.Controls.Add(this.btnAggInicio);
            this.Controles.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Controles.ForeColor = System.Drawing.Color.White;
            this.Controles.Location = new System.Drawing.Point(23, 256);
            this.Controles.Name = "Controles";
            this.Controles.Size = new System.Drawing.Size(311, 185);
            this.Controles.TabIndex = 2;
            this.Controles.TabStop = false;
            this.Controles.Text = "Controles Basicos";
            // 
            // btnElimInicio
            // 
            this.btnElimInicio.BackColor = System.Drawing.Color.White;
            this.btnElimInicio.FlatAppearance.BorderColor = System.Drawing.Color.RoyalBlue;
            this.btnElimInicio.FlatAppearance.BorderSize = 5;
            this.btnElimInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSkyBlue;
            this.btnElimInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElimInicio.ForeColor = System.Drawing.Color.Black;
            this.btnElimInicio.Location = new System.Drawing.Point(22, 99);
            this.btnElimInicio.Name = "btnElimInicio";
            this.btnElimInicio.Size = new System.Drawing.Size(131, 57);
            this.btnElimInicio.TabIndex = 3;
            this.btnElimInicio.Text = "Eliminar Inicio";
            this.btnElimInicio.UseVisualStyleBackColor = false;
            this.btnElimInicio.Click += new System.EventHandler(this.btnElimInicio_Click);
            // 
            // btnElimFinal
            // 
            this.btnElimFinal.BackColor = System.Drawing.Color.White;
            this.btnElimFinal.FlatAppearance.BorderColor = System.Drawing.Color.RoyalBlue;
            this.btnElimFinal.FlatAppearance.BorderSize = 5;
            this.btnElimFinal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSkyBlue;
            this.btnElimFinal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnElimFinal.ForeColor = System.Drawing.Color.Black;
            this.btnElimFinal.Location = new System.Drawing.Point(159, 99);
            this.btnElimFinal.Name = "btnElimFinal";
            this.btnElimFinal.Size = new System.Drawing.Size(130, 57);
            this.btnElimFinal.TabIndex = 2;
            this.btnElimFinal.Text = "Eliminar Final";
            this.btnElimFinal.UseVisualStyleBackColor = false;
            this.btnElimFinal.Click += new System.EventHandler(this.btnElimFinal_Click);
            // 
            // btnAggFinal
            // 
            this.btnAggFinal.BackColor = System.Drawing.Color.White;
            this.btnAggFinal.FlatAppearance.BorderColor = System.Drawing.Color.RoyalBlue;
            this.btnAggFinal.FlatAppearance.BorderSize = 5;
            this.btnAggFinal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSkyBlue;
            this.btnAggFinal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAggFinal.ForeColor = System.Drawing.Color.Black;
            this.btnAggFinal.Location = new System.Drawing.Point(159, 31);
            this.btnAggFinal.Name = "btnAggFinal";
            this.btnAggFinal.Size = new System.Drawing.Size(130, 57);
            this.btnAggFinal.TabIndex = 1;
            this.btnAggFinal.Text = "Agregar Final";
            this.btnAggFinal.UseVisualStyleBackColor = false;
            this.btnAggFinal.Click += new System.EventHandler(this.btnAggFinal_Click);
            // 
            // btnAggInicio
            // 
            this.btnAggInicio.BackColor = System.Drawing.Color.White;
            this.btnAggInicio.FlatAppearance.BorderColor = System.Drawing.Color.RoyalBlue;
            this.btnAggInicio.FlatAppearance.BorderSize = 5;
            this.btnAggInicio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSkyBlue;
            this.btnAggInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAggInicio.ForeColor = System.Drawing.Color.Black;
            this.btnAggInicio.Location = new System.Drawing.Point(22, 31);
            this.btnAggInicio.Name = "btnAggInicio";
            this.btnAggInicio.Size = new System.Drawing.Size(131, 57);
            this.btnAggInicio.TabIndex = 0;
            this.btnAggInicio.Text = "Agregar Inicio";
            this.btnAggInicio.UseVisualStyleBackColor = false;
            this.btnAggInicio.Click += new System.EventHandler(this.btnAggInicio_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1,
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(890, 25);
            this.toolStrip1.TabIndex = 3;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(280, 22);
            this.toolStripLabel1.Text = "Programa de Empleados | Cinepolis";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "toolStripButton1";
            this.toolStripButton1.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(504, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(374, 196);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(890, 556);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.Controles);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dgvDatosS);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatosS)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.Controles.ResumeLayout(false);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDatosS;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSueldo;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.GroupBox Controles;
        private System.Windows.Forms.Button btnAggInicio;
        private System.Windows.Forms.Button btnAggFinal;
        private System.Windows.Forms.Button btnElimInicio;
        private System.Windows.Forms.Button btnElimFinal;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

