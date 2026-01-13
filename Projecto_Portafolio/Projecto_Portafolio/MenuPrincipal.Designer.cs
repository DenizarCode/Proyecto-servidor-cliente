namespace Projecto_Portafolio
{
    partial class MenuPrincipal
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
            this.label1 = new System.Windows.Forms.Label();
            this.BtnInicarServidor = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.BtnConsultarClientes = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.ApagarServidor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Servidor: ";
            // 
            // BtnInicarServidor
            // 
            this.BtnInicarServidor.Location = new System.Drawing.Point(16, 125);
            this.BtnInicarServidor.Name = "BtnInicarServidor";
            this.BtnInicarServidor.Size = new System.Drawing.Size(200, 51);
            this.BtnInicarServidor.TabIndex = 13;
            this.BtnInicarServidor.Text = "Iniciar Servidor";
            this.BtnInicarServidor.UseVisualStyleBackColor = true;
            this.BtnInicarServidor.Click += new System.EventHandler(this.BtnInicarServidor_ClickAsync);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(16, 63);
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(200, 26);
            this.txtLog.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(93, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 17;
            this.label2.Text = "label2";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(275, 31);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(194, 58);
            this.button1.TabIndex = 18;
            this.button1.Text = "Registrar y Consultar Categorias";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(275, 125);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(194, 60);
            this.button2.TabIndex = 19;
            this.button2.Text = "Registrar y Consultar Videojuegos";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(275, 224);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(194, 58);
            this.button3.TabIndex = 20;
            this.button3.Text = "Registrar y Consultar Administrador";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(515, 125);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(194, 60);
            this.button4.TabIndex = 21;
            this.button4.Text = "Consultar Alquileres";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // BtnConsultarClientes
            // 
            this.BtnConsultarClientes.Location = new System.Drawing.Point(515, 31);
            this.BtnConsultarClientes.Name = "BtnConsultarClientes";
            this.BtnConsultarClientes.Size = new System.Drawing.Size(194, 60);
            this.BtnConsultarClientes.TabIndex = 22;
            this.BtnConsultarClientes.Text = "Consultar Clientes";
            this.BtnConsultarClientes.UseVisualStyleBackColor = true;
            this.BtnConsultarClientes.Click += new System.EventHandler(this.BtnConsultarClientes_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(515, 224);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(194, 60);
            this.button6.TabIndex = 23;
            this.button6.Text = "Consultar Alquileres";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // ApagarServidor
            // 
            this.ApagarServidor.Location = new System.Drawing.Point(16, 207);
            this.ApagarServidor.Name = "ApagarServidor";
            this.ApagarServidor.Size = new System.Drawing.Size(200, 51);
            this.ApagarServidor.TabIndex = 24;
            this.ApagarServidor.Text = "Apagar Servidor";
            this.ApagarServidor.UseVisualStyleBackColor = true;
            this.ApagarServidor.Click += new System.EventHandler(this.ApagarServidor_Click);
            // 
            // MenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(737, 310);
            this.Controls.Add(this.ApagarServidor);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.BtnConsultarClientes);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.BtnInicarServidor);
            this.Controls.Add(this.label1);
            this.Name = "MenuPrincipal";
            this.Text = "MenuPrincipal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnInicarServidor;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button BtnConsultarClientes;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button ApagarServidor;
    }
}