namespace _3MLIDTS_JaredGil_09_cs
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
            this.btnConectar = new System.Windows.Forms.Button();
            this.lb3 = new System.Windows.Forms.Label();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.tbLimiteTemp = new System.Windows.Forms.TextBox();
            this.lbConexion = new System.Windows.Forms.Label();
            this.lbTemperatura = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(62, 265);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(99, 38);
            this.btnConectar.TabIndex = 0;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            // 
            // lb3
            // 
            this.lb3.AutoSize = true;
            this.lb3.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb3.Location = new System.Drawing.Point(474, 112);
            this.lb3.Name = "lb3";
            this.lb3.Size = new System.Drawing.Size(86, 36);
            this.lb3.TabIndex = 1;
            this.lb3.Text = "00.00";
            this.lb3.Click += new System.EventHandler(this.lb3_Click);
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Location = new System.Drawing.Point(221, 265);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(117, 38);
            this.btnDesconectar.TabIndex = 2;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click_1);
            // 
            // tbLimiteTemp
            // 
            this.tbLimiteTemp.Location = new System.Drawing.Point(62, 97);
            this.tbLimiteTemp.Name = "tbLimiteTemp";
            this.tbLimiteTemp.Size = new System.Drawing.Size(142, 22);
            this.tbLimiteTemp.TabIndex = 3;
            this.tbLimiteTemp.TextChanged += new System.EventHandler(this.tbLimiteTemp_TextChanged);
            // 
            // lbConexion
            // 
            this.lbConexion.AutoSize = true;
            this.lbConexion.Location = new System.Drawing.Point(59, 231);
            this.lbConexion.Name = "lbConexion";
            this.lbConexion.Size = new System.Drawing.Size(85, 16);
            this.lbConexion.TabIndex = 4;
            this.lbConexion.Text = "Sin Conexion";
            this.lbConexion.Click += new System.EventHandler(this.lbConexion_Click);
            // 
            // lbTemperatura
            // 
            this.lbTemperatura.AutoSize = true;
            this.lbTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTemperatura.Location = new System.Drawing.Point(56, 53);
            this.lbTemperatura.Name = "lbTemperatura";
            this.lbTemperatura.Size = new System.Drawing.Size(290, 32);
            this.lbTemperatura.TabIndex = 5;
            this.lbTemperatura.Text = "Limite de temperatura";
            this.lbTemperatura.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(477, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Temperatura:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1048, 357);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbTemperatura);
            this.Controls.Add(this.lbConexion);
            this.Controls.Add(this.tbLimiteTemp);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.lb3);
            this.Controls.Add(this.btnConectar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lb3;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.TextBox tbLimiteTemp;
        private System.Windows.Forms.Label lbConexion;
        private System.Windows.Forms.Label lbTemperatura;
        private System.Windows.Forms.Label label2;
    }
}

