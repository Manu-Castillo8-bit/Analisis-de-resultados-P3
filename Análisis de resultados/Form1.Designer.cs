namespace Análisis_de_resultados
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
            this.Regresar = new System.Windows.Forms.Button();
            this.buscar1 = new System.Windows.Forms.Button();
            this.modificar1 = new System.Windows.Forms.Button();
            this.textedad1 = new System.Windows.Forms.TextBox();
            this.textapel1 = new System.Windows.Forms.TextBox();
            this.textnom1 = new System.Windows.Forms.TextBox();
            this.textcod1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPrerequisitos1 = new System.Windows.Forms.TextBox();
            this.txtUV1 = new System.Windows.Forms.TextBox();
            this.txtMateria1 = new System.Windows.Forms.TextBox();
            this.codMateria1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.buscar = new System.Windows.Forms.Button();
            this.alumno = new System.Windows.Forms.RadioButton();
            this.materia = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // Regresar
            // 
            this.Regresar.Location = new System.Drawing.Point(607, 121);
            this.Regresar.Name = "Regresar";
            this.Regresar.Size = new System.Drawing.Size(75, 23);
            this.Regresar.TabIndex = 18;
            this.Regresar.Text = "Regresar";
            this.Regresar.UseVisualStyleBackColor = true;
            this.Regresar.Click += new System.EventHandler(this.Regresar_Click);
            // 
            // buscar1
            // 
            this.buscar1.Location = new System.Drawing.Point(581, -125);
            this.buscar1.Name = "buscar1";
            this.buscar1.Size = new System.Drawing.Size(75, 23);
            this.buscar1.TabIndex = 17;
            this.buscar1.Text = "Buscar";
            this.buscar1.UseVisualStyleBackColor = true;
            this.buscar1.Click += new System.EventHandler(this.buscar1_Click);
            // 
            // modificar1
            // 
            this.modificar1.Location = new System.Drawing.Point(581, -73);
            this.modificar1.Name = "modificar1";
            this.modificar1.Size = new System.Drawing.Size(75, 23);
            this.modificar1.TabIndex = 16;
            this.modificar1.Text = "Modificar";
            this.modificar1.UseVisualStyleBackColor = true;
            this.modificar1.Click += new System.EventHandler(this.modificar1_Click);
            // 
            // textedad1
            // 
            this.textedad1.Location = new System.Drawing.Point(124, 199);
            this.textedad1.Name = "textedad1";
            this.textedad1.Size = new System.Drawing.Size(100, 20);
            this.textedad1.TabIndex = 12;
            // 
            // textapel1
            // 
            this.textapel1.Location = new System.Drawing.Point(124, 147);
            this.textapel1.Name = "textapel1";
            this.textapel1.Size = new System.Drawing.Size(100, 20);
            this.textapel1.TabIndex = 13;
            // 
            // textnom1
            // 
            this.textnom1.Location = new System.Drawing.Point(124, 105);
            this.textnom1.Name = "textnom1";
            this.textnom1.Size = new System.Drawing.Size(100, 20);
            this.textnom1.TabIndex = 14;
            // 
            // textcod1
            // 
            this.textcod1.Location = new System.Drawing.Point(124, 65);
            this.textcod1.Name = "textcod1";
            this.textcod1.Size = new System.Drawing.Size(100, 20);
            this.textcod1.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 202);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Edad";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Apellido";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Nombre";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Código";
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(124, 239);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(100, 20);
            this.txtDireccion.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 242);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Dirección";
            // 
            // txtPrerequisitos1
            // 
            this.txtPrerequisitos1.Location = new System.Drawing.Point(401, 202);
            this.txtPrerequisitos1.Name = "txtPrerequisitos1";
            this.txtPrerequisitos1.Size = new System.Drawing.Size(100, 20);
            this.txtPrerequisitos1.TabIndex = 43;
            // 
            // txtUV1
            // 
            this.txtUV1.Location = new System.Drawing.Point(401, 157);
            this.txtUV1.Name = "txtUV1";
            this.txtUV1.Size = new System.Drawing.Size(100, 20);
            this.txtUV1.TabIndex = 44;
            // 
            // txtMateria1
            // 
            this.txtMateria1.Location = new System.Drawing.Point(401, 108);
            this.txtMateria1.Name = "txtMateria1";
            this.txtMateria1.Size = new System.Drawing.Size(100, 20);
            this.txtMateria1.TabIndex = 45;
            // 
            // codMateria1
            // 
            this.codMateria1.Location = new System.Drawing.Point(401, 68);
            this.codMateria1.Name = "codMateria1";
            this.codMateria1.Size = new System.Drawing.Size(100, 20);
            this.codMateria1.TabIndex = 46;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(303, 205);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 42;
            this.label6.Text = "Prerequisitos";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(303, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(22, 13);
            this.label7.TabIndex = 41;
            this.label7.Text = "UV";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(303, 111);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(42, 13);
            this.label8.TabIndex = 40;
            this.label8.Text = "Materia";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(303, 68);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 13);
            this.label9.TabIndex = 39;
            this.label9.Text = "Código de materia";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(121, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 13);
            this.label10.TabIndex = 47;
            this.label10.Text = "ALUMNO";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(398, 31);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(55, 13);
            this.label11.TabIndex = 48;
            this.label11.Text = "MATERIA";
            // 
            // buscar
            // 
            this.buscar.Location = new System.Drawing.Point(607, 55);
            this.buscar.Name = "buscar";
            this.buscar.Size = new System.Drawing.Size(75, 23);
            this.buscar.TabIndex = 49;
            this.buscar.Text = "Buscar";
            this.buscar.UseVisualStyleBackColor = true;
            this.buscar.Click += new System.EventHandler(this.buscar_Click);
            // 
            // alumno
            // 
            this.alumno.AutoSize = true;
            this.alumno.Location = new System.Drawing.Point(61, 31);
            this.alumno.Name = "alumno";
            this.alumno.Size = new System.Drawing.Size(14, 13);
            this.alumno.TabIndex = 50;
            this.alumno.TabStop = true;
            this.alumno.UseVisualStyleBackColor = true;
            this.alumno.CheckedChanged += new System.EventHandler(this.alumno_CheckedChanged);
            // 
            // materia
            // 
            this.materia.AutoSize = true;
            this.materia.Location = new System.Drawing.Point(356, 31);
            this.materia.Name = "materia";
            this.materia.Size = new System.Drawing.Size(14, 13);
            this.materia.TabIndex = 51;
            this.materia.TabStop = true;
            this.materia.UseVisualStyleBackColor = true;
            this.materia.CheckedChanged += new System.EventHandler(this.materia_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(713, 313);
            this.Controls.Add(this.materia);
            this.Controls.Add(this.alumno);
            this.Controls.Add(this.buscar);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtPrerequisitos1);
            this.Controls.Add(this.txtUV1);
            this.Controls.Add(this.txtMateria1);
            this.Controls.Add(this.codMateria1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Regresar);
            this.Controls.Add(this.buscar1);
            this.Controls.Add(this.modificar1);
            this.Controls.Add(this.textedad1);
            this.Controls.Add(this.textapel1);
            this.Controls.Add(this.textnom1);
            this.Controls.Add(this.textcod1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Regresar;
        private System.Windows.Forms.Button buscar1;
        private System.Windows.Forms.Button modificar1;
        private System.Windows.Forms.TextBox textedad1;
        private System.Windows.Forms.TextBox textapel1;
        private System.Windows.Forms.TextBox textnom1;
        private System.Windows.Forms.TextBox textcod1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPrerequisitos1;
        private System.Windows.Forms.TextBox txtUV1;
        private System.Windows.Forms.TextBox txtMateria1;
        private System.Windows.Forms.TextBox codMateria1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button buscar;
        private System.Windows.Forms.RadioButton alumno;
        private System.Windows.Forms.RadioButton materia;
    }
}

