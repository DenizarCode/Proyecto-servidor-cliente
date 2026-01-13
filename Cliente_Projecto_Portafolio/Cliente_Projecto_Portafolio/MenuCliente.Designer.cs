namespace Cliente_Projecto_Portafolio
{
    partial class MenuCliente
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
            this.button1 = new System.Windows.Forms.Button();
            this.TablaCategorias = new System.Windows.Forms.DataGridView();
            this.txtContenido = new System.Windows.Forms.TextBox();
            this.txtRespuesta = new System.Windows.Forms.TextBox();
            this.txtTipo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.BtnLLenarTabla = new System.Windows.Forms.Button();
            this.BtnRegistrarJuego = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.TxtDescripcionCategoria = new System.Windows.Forms.TextBox();
            this.TxtID = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.TxtNombreCategoria = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.TablaCategorias)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(233, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tipo";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(16, 181);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(143, 65);
            this.button1.TabIndex = 1;
            this.button1.Text = "Enviar Mensaje";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TablaCategorias
            // 
            this.TablaCategorias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TablaCategorias.Location = new System.Drawing.Point(16, 312);
            this.TablaCategorias.Name = "TablaCategorias";
            this.TablaCategorias.RowHeadersWidth = 62;
            this.TablaCategorias.Size = new System.Drawing.Size(587, 204);
            this.TablaCategorias.TabIndex = 2;
            this.TablaCategorias.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // txtContenido
            // 
            this.txtContenido.Location = new System.Drawing.Point(16, 132);
            this.txtContenido.Name = "txtContenido";
            this.txtContenido.Size = new System.Drawing.Size(143, 26);
            this.txtContenido.TabIndex = 4;
            // 
            // txtRespuesta
            // 
            this.txtRespuesta.Location = new System.Drawing.Point(460, 132);
            this.txtRespuesta.Name = "txtRespuesta";
            this.txtRespuesta.Size = new System.Drawing.Size(143, 26);
            this.txtRespuesta.TabIndex = 5;
            // 
            // txtTipo
            // 
            this.txtTipo.Location = new System.Drawing.Point(237, 132);
            this.txtTipo.Name = "txtTipo";
            this.txtTipo.Size = new System.Drawing.Size(143, 26);
            this.txtTipo.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Contenido";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(456, 95);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Respuesta";
            // 
            // BtnLLenarTabla
            // 
            this.BtnLLenarTabla.Location = new System.Drawing.Point(16, 270);
            this.BtnLLenarTabla.Name = "BtnLLenarTabla";
            this.BtnLLenarTabla.Size = new System.Drawing.Size(587, 45);
            this.BtnLLenarTabla.TabIndex = 9;
            this.BtnLLenarTabla.Text = "Llenar Tabla";
            this.BtnLLenarTabla.UseVisualStyleBackColor = true;
            this.BtnLLenarTabla.Click += new System.EventHandler(this.BtnLLenarTabla_Click);
            // 
            // BtnRegistrarJuego
            // 
            this.BtnRegistrarJuego.Location = new System.Drawing.Point(460, 181);
            this.BtnRegistrarJuego.Name = "BtnRegistrarJuego";
            this.BtnRegistrarJuego.Size = new System.Drawing.Size(143, 65);
            this.BtnRegistrarJuego.TabIndex = 10;
            this.BtnRegistrarJuego.Text = "Registrar juego ";
            this.BtnRegistrarJuego.UseVisualStyleBackColor = true;
            this.BtnRegistrarJuego.Click += new System.EventHandler(this.BtnRegistrarJuego_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "Descripcion:";
            // 
            // TxtDescripcionCategoria
            // 
            this.TxtDescripcionCategoria.Location = new System.Drawing.Point(16, 41);
            this.TxtDescripcionCategoria.Name = "TxtDescripcionCategoria";
            this.TxtDescripcionCategoria.Size = new System.Drawing.Size(143, 26);
            this.TxtDescripcionCategoria.TabIndex = 18;
            // 
            // TxtID
            // 
            this.TxtID.Location = new System.Drawing.Point(227, 41);
            this.TxtID.Name = "TxtID";
            this.TxtID.Size = new System.Drawing.Size(143, 26);
            this.TxtID.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(223, 18);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(30, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "ID:";
            // 
            // TxtNombreCategoria
            // 
            this.TxtNombreCategoria.Location = new System.Drawing.Point(460, 41);
            this.TxtNombreCategoria.Name = "TxtNombreCategoria";
            this.TxtNombreCategoria.Size = new System.Drawing.Size(143, 26);
            this.TxtNombreCategoria.TabIndex = 21;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(456, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Nombre";
            // 
            // MenuCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 548);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TxtNombreCategoria);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.TxtID);
            this.Controls.Add(this.TxtDescripcionCategoria);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.BtnRegistrarJuego);
            this.Controls.Add(this.BtnLLenarTabla);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTipo);
            this.Controls.Add(this.txtRespuesta);
            this.Controls.Add(this.txtContenido);
            this.Controls.Add(this.TablaCategorias);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Name = "MenuCliente";
            this.Text = "MenuCliente";
            ((System.ComponentModel.ISupportInitialize)(this.TablaCategorias)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView TablaCategorias;
        private System.Windows.Forms.TextBox txtContenido;
        private System.Windows.Forms.TextBox txtRespuesta;
        private System.Windows.Forms.TextBox txtTipo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BtnLLenarTabla;
        private System.Windows.Forms.Button BtnRegistrarJuego;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TxtDescripcionCategoria;
        private System.Windows.Forms.TextBox TxtID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox TxtNombreCategoria;
        private System.Windows.Forms.Label label4;
    }
}