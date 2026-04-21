namespace Tema8_Ej05
{
    partial class FormPrincipal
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
            this.btnGestionProyectos = new System.Windows.Forms.Button();
            this.btnGestionProfesionales = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.btnAnalisis = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGestionProyectos
            // 
            this.btnGestionProyectos.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionProyectos.Location = new System.Drawing.Point(132, 223);
            this.btnGestionProyectos.Name = "btnGestionProyectos";
            this.btnGestionProyectos.Size = new System.Drawing.Size(177, 74);
            this.btnGestionProyectos.TabIndex = 1;
            this.btnGestionProyectos.Text = "Gestión Proyectos";
            this.btnGestionProyectos.UseVisualStyleBackColor = true;
            this.btnGestionProyectos.Click += new System.EventHandler(this.btnGestionProyectos_Click);
            // 
            // btnGestionProfesionales
            // 
            this.btnGestionProfesionales.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGestionProfesionales.Location = new System.Drawing.Point(132, 103);
            this.btnGestionProfesionales.Name = "btnGestionProfesionales";
            this.btnGestionProfesionales.Size = new System.Drawing.Size(177, 74);
            this.btnGestionProfesionales.TabIndex = 2;
            this.btnGestionProfesionales.Text = "Gestión Profesionales";
            this.btnGestionProfesionales.UseVisualStyleBackColor = true;
            this.btnGestionProfesionales.Click += new System.EventHandler(this.btnGestionProfesionales_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Cursor = System.Windows.Forms.Cursors.No;
            this.label7.Font = new System.Drawing.Font("DynaPuff SemiBold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(129, 40);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(180, 27);
            this.label7.TabIndex = 27;
            this.label7.Text = "MENÚ PRINCIPAL";
            // 
            // btnAnalisis
            // 
            this.btnAnalisis.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalisis.Location = new System.Drawing.Point(132, 340);
            this.btnAnalisis.Name = "btnAnalisis";
            this.btnAnalisis.Size = new System.Drawing.Size(177, 74);
            this.btnAnalisis.TabIndex = 28;
            this.btnAnalisis.Text = "Análisis";
            this.btnAnalisis.UseVisualStyleBackColor = true;
            this.btnAnalisis.Click += new System.EventHandler(this.btnAnalisis_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(134, 467);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 74);
            this.button1.TabIndex = 29;
            this.button1.Text = "Autorrelleno";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe Print", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Red;
            this.button2.Location = new System.Drawing.Point(155, 589);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(125, 50);
            this.button2.TabIndex = 30;
            this.button2.Text = "SALIR";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Tema8_Ej05.Properties.Resources.rm373batch15_bg_11;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(444, 664);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnAnalisis);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnGestionProfesionales);
            this.Controls.Add(this.btnGestionProyectos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú Principal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnGestionProyectos;
        private System.Windows.Forms.Button btnGestionProfesionales;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnAnalisis;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

