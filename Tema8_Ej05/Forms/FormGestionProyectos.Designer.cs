namespace Tema8_Ej05
{
    partial class FormGestionProyectos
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
            this.btnAsignarProfesionales = new System.Windows.Forms.Button();
            this.btbListarProyectos = new System.Windows.Forms.Button();
            this.btnListaParticipantes = new System.Windows.Forms.Button();
            this.btnCrearProyecto = new System.Windows.Forms.Button();
            this.lstBoxProyectos = new System.Windows.Forms.ListBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbProyecto = new System.Windows.Forms.ComboBox();
            this.cmbProfesional = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnVolver = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAsignarProfesionales
            // 
            this.btnAsignarProfesionales.Font = new System.Drawing.Font("Segoe Print", 10F, System.Drawing.FontStyle.Bold);
            this.btnAsignarProfesionales.ForeColor = System.Drawing.Color.Black;
            this.btnAsignarProfesionales.Location = new System.Drawing.Point(250, 387);
            this.btnAsignarProfesionales.Name = "btnAsignarProfesionales";
            this.btnAsignarProfesionales.Size = new System.Drawing.Size(154, 61);
            this.btnAsignarProfesionales.TabIndex = 9;
            this.btnAsignarProfesionales.Text = "Asignar profesional al proyecto";
            this.btnAsignarProfesionales.UseVisualStyleBackColor = true;
            this.btnAsignarProfesionales.Click += new System.EventHandler(this.btnAsignarProfesionales_Click);
            // 
            // btbListarProyectos
            // 
            this.btbListarProyectos.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btbListarProyectos.Location = new System.Drawing.Point(137, 516);
            this.btbListarProyectos.Name = "btbListarProyectos";
            this.btbListarProyectos.Size = new System.Drawing.Size(180, 48);
            this.btbListarProyectos.TabIndex = 8;
            this.btbListarProyectos.Text = "Lista de Proyectos";
            this.btbListarProyectos.UseVisualStyleBackColor = true;
            this.btbListarProyectos.Click += new System.EventHandler(this.btbListarProyectos_Click);
            // 
            // btnListaParticipantes
            // 
            this.btnListaParticipantes.Font = new System.Drawing.Font("Segoe Print", 10F, System.Drawing.FontStyle.Bold);
            this.btnListaParticipantes.Location = new System.Drawing.Point(250, 307);
            this.btnListaParticipantes.Name = "btnListaParticipantes";
            this.btnListaParticipantes.Size = new System.Drawing.Size(154, 59);
            this.btnListaParticipantes.TabIndex = 7;
            this.btnListaParticipantes.Text = "Ver participantes de un proyecto";
            this.btnListaParticipantes.UseVisualStyleBackColor = true;
            this.btnListaParticipantes.Click += new System.EventHandler(this.btnListaParticipantes_Click);
            // 
            // btnCrearProyecto
            // 
            this.btnCrearProyecto.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnCrearProyecto.Location = new System.Drawing.Point(137, 196);
            this.btnCrearProyecto.Name = "btnCrearProyecto";
            this.btnCrearProyecto.Size = new System.Drawing.Size(180, 46);
            this.btnCrearProyecto.TabIndex = 6;
            this.btnCrearProyecto.Text = "Crear Proyecto";
            this.btnCrearProyecto.UseVisualStyleBackColor = true;
            this.btnCrearProyecto.Click += new System.EventHandler(this.btnCrearProyecto_Click);
            // 
            // lstBoxProyectos
            // 
            this.lstBoxProyectos.FormattingEnabled = true;
            this.lstBoxProyectos.Location = new System.Drawing.Point(419, 196);
            this.lstBoxProyectos.Name = "lstBoxProyectos";
            this.lstBoxProyectos.Size = new System.Drawing.Size(427, 368);
            this.lstBoxProyectos.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("DynaPuff SemiBold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(340, 120);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(259, 27);
            this.label7.TabIndex = 28;
            this.label7.Text = "GESTIÓN DE PROYECTOS";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.cmbProyecto);
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(31, 284);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(202, 82);
            this.groupBox2.TabIndex = 29;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Selecciona el proyecto";
            // 
            // cmbProyecto
            // 
            this.cmbProyecto.FormattingEnabled = true;
            this.cmbProyecto.Location = new System.Drawing.Point(25, 37);
            this.cmbProyecto.Name = "cmbProyecto";
            this.cmbProyecto.Size = new System.Drawing.Size(153, 21);
            this.cmbProyecto.TabIndex = 5;
            this.cmbProyecto.SelectedIndexChanged += new System.EventHandler(this.cmbTipoProfesional_SelectedIndexChanged);
            // 
            // cmbProfesional
            // 
            this.cmbProfesional.FormattingEnabled = true;
            this.cmbProfesional.Location = new System.Drawing.Point(25, 38);
            this.cmbProfesional.Name = "cmbProfesional";
            this.cmbProfesional.Size = new System.Drawing.Size(153, 21);
            this.cmbProfesional.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.cmbProfesional);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(31, 387);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(202, 82);
            this.groupBox1.TabIndex = 30;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Selecciona el profesional";
            // 
            // btnVolver
            // 
            this.btnVolver.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.btnVolver.ForeColor = System.Drawing.Color.Red;
            this.btnVolver.Location = new System.Drawing.Point(754, 577);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(104, 41);
            this.btnVolver.TabIndex = 41;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // FormGestionProyectos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.BackgroundImage = global::Tema8_Ej05.Properties.Resources.light_blue_3d_abstract_wave_pattern;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(871, 684);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnAsignarProfesionales);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnListaParticipantes);
            this.Controls.Add(this.btbListarProyectos);
            this.Controls.Add(this.btnCrearProyecto);
            this.Controls.Add(this.lstBoxProyectos);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormGestionProyectos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión Proyectos";
            this.Load += new System.EventHandler(this.FormGestionProyectos_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAsignarProfesionales;
        private System.Windows.Forms.Button btbListarProyectos;
        private System.Windows.Forms.Button btnListaParticipantes;
        private System.Windows.Forms.Button btnCrearProyecto;
        private System.Windows.Forms.ListBox lstBoxProyectos;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmbProfesional;
        private System.Windows.Forms.ComboBox cmbProyecto;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnVolver;
    }
}