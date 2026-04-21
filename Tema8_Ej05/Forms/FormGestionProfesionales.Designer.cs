namespace Tema8_Ej05
{
    partial class FormGestionProfesionales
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
            this.lstBoxProfesionales = new System.Windows.Forms.ListBox();
            this.btnAnyadirProfesionales = new System.Windows.Forms.Button();
            this.btnListarPorTipo = new System.Windows.Forms.Button();
            this.btnListar = new System.Windows.Forms.Button();
            this.btnEliminarPorDni = new System.Windows.Forms.Button();
            this.cmbTipoProfesional = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnVolver = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstBoxProfesionales
            // 
            this.lstBoxProfesionales.FormattingEnabled = true;
            this.lstBoxProfesionales.Location = new System.Drawing.Point(306, 227);
            this.lstBoxProfesionales.Name = "lstBoxProfesionales";
            this.lstBoxProfesionales.Size = new System.Drawing.Size(556, 264);
            this.lstBoxProfesionales.TabIndex = 0;
            // 
            // btnAnyadirProfesionales
            // 
            this.btnAnyadirProfesionales.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnAnyadirProfesionales.ForeColor = System.Drawing.Color.Black;
            this.btnAnyadirProfesionales.Location = new System.Drawing.Point(23, 118);
            this.btnAnyadirProfesionales.Name = "btnAnyadirProfesionales";
            this.btnAnyadirProfesionales.Size = new System.Drawing.Size(195, 36);
            this.btnAnyadirProfesionales.TabIndex = 1;
            this.btnAnyadirProfesionales.Text = "Añadir Profesionales";
            this.btnAnyadirProfesionales.UseVisualStyleBackColor = true;
            this.btnAnyadirProfesionales.Click += new System.EventHandler(this.btnAnyadirProfesionales_Click);
            // 
            // btnListarPorTipo
            // 
            this.btnListarPorTipo.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnListarPorTipo.ForeColor = System.Drawing.Color.Black;
            this.btnListarPorTipo.Location = new System.Drawing.Point(23, 184);
            this.btnListarPorTipo.Name = "btnListarPorTipo";
            this.btnListarPorTipo.Size = new System.Drawing.Size(192, 36);
            this.btnListarPorTipo.TabIndex = 2;
            this.btnListarPorTipo.Text = "Listar por tipo";
            this.btnListarPorTipo.UseVisualStyleBackColor = true;
            this.btnListarPorTipo.Click += new System.EventHandler(this.btnListarPorTipo_Click);
            // 
            // btnListar
            // 
            this.btnListar.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnListar.ForeColor = System.Drawing.Color.Black;
            this.btnListar.Location = new System.Drawing.Point(47, 180);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(165, 40);
            this.btnListar.TabIndex = 3;
            this.btnListar.Text = "Listar Todos";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btbListar_Click);
            // 
            // btnEliminarPorDni
            // 
            this.btnEliminarPorDni.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnEliminarPorDni.ForeColor = System.Drawing.Color.Black;
            this.btnEliminarPorDni.Location = new System.Drawing.Point(47, 109);
            this.btnEliminarPorDni.Name = "btnEliminarPorDni";
            this.btnEliminarPorDni.Size = new System.Drawing.Size(165, 41);
            this.btnEliminarPorDni.TabIndex = 4;
            this.btnEliminarPorDni.Text = "Eliminar por DNI";
            this.btnEliminarPorDni.UseVisualStyleBackColor = true;
            this.btnEliminarPorDni.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // cmbTipoProfesional
            // 
            this.cmbTipoProfesional.FormattingEnabled = true;
            this.cmbTipoProfesional.Items.AddRange(new object[] {
            "Diseñador",
            "Desarrollador",
            "Redactor"});
            this.cmbTipoProfesional.Location = new System.Drawing.Point(57, 73);
            this.cmbTipoProfesional.Name = "cmbTipoProfesional";
            this.cmbTipoProfesional.Size = new System.Drawing.Size(121, 21);
            this.cmbTipoProfesional.TabIndex = 5;
            this.cmbTipoProfesional.SelectedIndexChanged += new System.EventHandler(this.cmbTipoProfesional_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(14, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 15);
            this.label1.TabIndex = 7;
            this.label1.Text = "Seleccione el tipo de profesional: ";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btnListarPorTipo);
            this.groupBox2.Controls.Add(this.btnAnyadirProfesionales);
            this.groupBox2.Controls.Add(this.cmbTipoProfesional);
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(21, 227);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(246, 257);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Gestión de profesionales";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("DynaPuff SemiBold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(422, 150);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(300, 27);
            this.label7.TabIndex = 28;
            this.label7.Text = "GESTIÓN DE PROFESIONALES";
            // 
            // btnEliminar
            // 
            this.btnEliminar.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.Black;
            this.btnEliminar.Location = new System.Drawing.Point(47, 42);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(165, 41);
            this.btnEliminar.TabIndex = 29;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btnListar);
            this.groupBox1.Controls.Add(this.btnEliminarPorDni);
            this.groupBox1.Controls.Add(this.btnEliminar);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(902, 231);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(265, 253);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Gestión de la lista";
            // 
            // btnVolver
            // 
            this.btnVolver.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnVolver.ForeColor = System.Drawing.Color.Red;
            this.btnVolver.Location = new System.Drawing.Point(1186, 492);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(104, 41);
            this.btnVolver.TabIndex = 41;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // FormGestionProfesionales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OliveDrab;
            this.BackgroundImage = global::Tema8_Ej05.Properties.Resources.light_blue_3d_abstract_wave_pattern;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1307, 668);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lstBoxProfesionales);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormGestionProfesionales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GestionProfesionales";
            this.Load += new System.EventHandler(this.FormGestionProfesionales_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstBoxProfesionales;
        private System.Windows.Forms.Button btnAnyadirProfesionales;
        private System.Windows.Forms.Button btnListarPorTipo;
        private System.Windows.Forms.Button btnListar;
        private System.Windows.Forms.Button btnEliminarPorDni;
        private System.Windows.Forms.ComboBox cmbTipoProfesional;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnVolver;
    }
}