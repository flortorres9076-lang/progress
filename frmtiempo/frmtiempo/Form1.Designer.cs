namespace frmtiempo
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.btnioc = new System.Windows.Forms.Button();
            this.btnd = new System.Windows.Forms.Button();
            this.txtcontador = new System.Windows.Forms.TextBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(103, 188);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Contador";
            // 
            // btnioc
            // 
            this.btnioc.Location = new System.Drawing.Point(106, 302);
            this.btnioc.Name = "btnioc";
            this.btnioc.Size = new System.Drawing.Size(154, 34);
            this.btnioc.TabIndex = 1;
            this.btnioc.Text = "Iniciar o Continuar";
            this.btnioc.UseVisualStyleBackColor = true;
            this.btnioc.Click += new System.EventHandler(this.btnioc_Click);
            // 
            // btnd
            // 
            this.btnd.Location = new System.Drawing.Point(325, 302);
            this.btnd.Name = "btnd";
            this.btnd.Size = new System.Drawing.Size(154, 34);
            this.btnd.TabIndex = 2;
            this.btnd.Text = "Detener";
            this.btnd.UseVisualStyleBackColor = true;
            this.btnd.Click += new System.EventHandler(this.btnd_Click);
            // 
            // txtcontador
            // 
            this.txtcontador.BackColor = System.Drawing.SystemColors.Menu;
            this.txtcontador.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcontador.Location = new System.Drawing.Point(232, 182);
            this.txtcontador.Name = "txtcontador";
            this.txtcontador.ReadOnly = true;
            this.txtcontador.Size = new System.Drawing.Size(151, 34);
            this.txtcontador.TabIndex = 3;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(106, 36);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(440, 33);
            this.progressBar1.TabIndex = 4;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(685, 450);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.txtcontador);
            this.Controls.Add(this.btnd);
            this.Controls.Add(this.btnioc);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "frm_tiempo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnioc;
        private System.Windows.Forms.Button btnd;
        private System.Windows.Forms.TextBox txtcontador;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Timer timer1;
    }
}

