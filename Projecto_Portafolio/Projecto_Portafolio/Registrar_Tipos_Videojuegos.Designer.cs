namespace CapaGrafica
{
    partial class Registrar_Tipos_Videojuegos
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
            this.components = new System.ComponentModel.Container();
            this.BtnGuardarTipo = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TxtNombreCategoria = new System.Windows.Forms.TextBox();
            this.TxtDescripcionCategoria = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.labelRegistroExitoso = new System.Windows.Forms.Label();
            this.TablaCategorias = new System.Windows.Forms.DataGridView();
            this.BtnEditar = new System.Windows.Forms.Button();
            this.BtnEliminarCategoria = new System.Windows.Forms.Button();
            this.TxtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.AjustesToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.AjustesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.borrarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TablaCategorias)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnGuardarTipo
            // 
            this.BtnGuardarTipo.Location = new System.Drawing.Point(18, 266);
            this.BtnGuardarTipo.Name = "BtnGuardarTipo";
            this.BtnGuardarTipo.Size = new System.Drawing.Size(135, 32);
            this.BtnGuardarTipo.TabIndex = 0;
            this.BtnGuardarTipo.Text = "Guardar";
            this.BtnGuardarTipo.UseVisualStyleBackColor = true;
            this.BtnGuardarTipo.Click += new System.EventHandler(this.BtnGuardarTipo_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 149);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nombre: ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 216);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Descripcion:";
            // 
            // TxtNombreCategoria
            // 
            this.TxtNombreCategoria.Location = new System.Drawing.Point(116, 146);
            this.TxtNombreCategoria.Name = "TxtNombreCategoria";
            this.TxtNombreCategoria.Size = new System.Drawing.Size(301, 26);
            this.TxtNombreCategoria.TabIndex = 5;
            // 
            // TxtDescripcionCategoria
            // 
            this.TxtDescripcionCategoria.Location = new System.Drawing.Point(116, 210);
            this.TxtDescripcionCategoria.Name = "TxtDescripcionCategoria";
            this.TxtDescripcionCategoria.Size = new System.Drawing.Size(301, 26);
            this.TxtDescripcionCategoria.TabIndex = 6;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(164, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Categoria Registrada:";
            // 
            // labelRegistroExitoso
            // 
            this.labelRegistroExitoso.AutoSize = true;
            this.labelRegistroExitoso.Location = new System.Drawing.Point(12, 105);
            this.labelRegistroExitoso.Name = "labelRegistroExitoso";
            this.labelRegistroExitoso.Size = new System.Drawing.Size(99, 20);
            this.labelRegistroExitoso.TabIndex = 9;
            this.labelRegistroExitoso.Text = "label registro";
            // 
            // TablaCategorias
            // 
            this.TablaCategorias.AllowUserToAddRows = false;
            this.TablaCategorias.AllowUserToDeleteRows = false;
            this.TablaCategorias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TablaCategorias.Location = new System.Drawing.Point(527, 49);
            this.TablaCategorias.Name = "TablaCategorias";
            this.TablaCategorias.ReadOnly = true;
            this.TablaCategorias.RowHeadersWidth = 62;
            this.TablaCategorias.RowTemplate.Height = 28;
            this.TablaCategorias.Size = new System.Drawing.Size(464, 365);
            this.TablaCategorias.TabIndex = 10;
            this.TablaCategorias.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TablaCategorias_CellClick);
            // 
            // BtnEditar
            // 
            this.BtnEditar.Location = new System.Drawing.Point(282, 266);
            this.BtnEditar.Name = "BtnEditar";
            this.BtnEditar.Size = new System.Drawing.Size(135, 32);
            this.BtnEditar.TabIndex = 13;
            this.BtnEditar.Text = "Editar Categoria";
            this.BtnEditar.UseVisualStyleBackColor = true;
            this.BtnEditar.Click += new System.EventHandler(this.BtnEditar_Click);
            // 
            // BtnEliminarCategoria
            // 
            this.BtnEliminarCategoria.Location = new System.Drawing.Point(280, 358);
            this.BtnEliminarCategoria.Name = "BtnEliminarCategoria";
            this.BtnEliminarCategoria.Size = new System.Drawing.Size(137, 56);
            this.BtnEliminarCategoria.TabIndex = 14;
            this.BtnEliminarCategoria.Text = "Eliminar Categoria";
            this.BtnEliminarCategoria.UseVisualStyleBackColor = true;
            this.BtnEliminarCategoria.Click += new System.EventHandler(this.BtnEliminarCategoria_Click);
            // 
            // TxtID
            // 
            this.TxtID.Location = new System.Drawing.Point(18, 358);
            this.TxtID.Name = "TxtID";
            this.TxtID.Size = new System.Drawing.Size(137, 26);
            this.TxtID.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 335);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Id: ";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AjustesToolStripMenuItem1,
            this.AjustesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1003, 33);
            this.menuStrip1.TabIndex = 17;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // AjustesToolStripMenuItem1
            // 
            this.AjustesToolStripMenuItem1.Name = "AjustesToolStripMenuItem1";
            this.AjustesToolStripMenuItem1.Size = new System.Drawing.Size(92, 29);
            this.AjustesToolStripMenuItem1.Text = "Agregar";
            this.AjustesToolStripMenuItem1.Click += new System.EventHandler(this.AjustesToolStripMenuItem1_Click);
            // 
            // AjustesToolStripMenuItem
            // 
            this.AjustesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.borrarToolStripMenuItem,
            this.editarToolStripMenuItem2});
            this.AjustesToolStripMenuItem.Name = "AjustesToolStripMenuItem";
            this.AjustesToolStripMenuItem.Size = new System.Drawing.Size(85, 29);
            this.AjustesToolStripMenuItem.Text = "Ajustes";
            // 
            // borrarToolStripMenuItem
            // 
            this.borrarToolStripMenuItem.Name = "borrarToolStripMenuItem";
            this.borrarToolStripMenuItem.Size = new System.Drawing.Size(162, 34);
            this.borrarToolStripMenuItem.Text = "Borrar";
            this.borrarToolStripMenuItem.Click += new System.EventHandler(this.borrarToolStripMenuItem_Click);
            // 
            // editarToolStripMenuItem2
            // 
            this.editarToolStripMenuItem2.Name = "editarToolStripMenuItem2";
            this.editarToolStripMenuItem2.Size = new System.Drawing.Size(162, 34);
            this.editarToolStripMenuItem2.Text = "Editar";
            this.editarToolStripMenuItem2.Click += new System.EventHandler(this.editarToolStripMenuItem2_Click);
            // 
            // Registrar_Tipos_Videojuegos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 437);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TxtID);
            this.Controls.Add(this.BtnEliminarCategoria);
            this.Controls.Add(this.BtnEditar);
            this.Controls.Add(this.TablaCategorias);
            this.Controls.Add(this.labelRegistroExitoso);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.TxtDescripcionCategoria);
            this.Controls.Add(this.TxtNombreCategoria);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnGuardarTipo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Registrar_Tipos_Videojuegos";
            this.Text = "Registrar Categoria Videojuegos";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TablaCategorias)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnGuardarTipo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TxtNombreCategoria;
        private System.Windows.Forms.TextBox TxtDescripcionCategoria;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label labelRegistroExitoso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView TablaCategorias;
        private System.Windows.Forms.Button BtnEditar;
        private System.Windows.Forms.Button BtnEliminarCategoria;
        private System.Windows.Forms.TextBox TxtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem AjustesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AjustesToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem borrarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarToolStripMenuItem2;
    }
}