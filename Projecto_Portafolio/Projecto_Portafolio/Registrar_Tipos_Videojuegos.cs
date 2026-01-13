using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;
using CapaLogica;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


// -------------------------------------------------------------------------------------------




// ===========================================================================================




namespace CapaGrafica
{
    public partial class Registrar_Tipos_Videojuegos : Form
    {

        public Registrar_Tipos_Videojuegos()
        {
            InitializeComponent();
            RecargarTabla();

            BtnEliminarCategoria.Enabled = false;
            BtnEditar.Enabled = false;
            TxtID.Enabled = false;

        }

      

        #region Botón Guardar
        private void BtnGuardarTipo_Click(object sender, EventArgs e)
        {


            ClsCategoriaVideojuegos ClaseCategoria = new ClsCategoriaVideojuegos
            {
                Nombre = TxtNombreCategoria.Text,
                Descripcion = TxtDescripcionCategoria.Text
            };

            var datos = new CapaDatos.DatosCategoria();

            datos.AgregarCategoria(ClaseCategoria);

        }





        #endregion

   

        private void BtnEliminarCategoria_Click(object sender, EventArgs e)
        {

            ClsCategoriaVideojuegos ClaseCategoria = new ClsCategoriaVideojuegos();

            string textoInt = TxtID.Text;
            int Id = int.Parse(textoInt);

            var datosCategoria = new CapaDatos.DatosCategoria();
            datosCategoria.BorrarCategoria(Id);
            RecargarTabla();


        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            ClsCategoriaVideojuegos ClaseCategoria = new ClsCategoriaVideojuegos
            {
                Nombre = TxtNombreCategoria.Text,
                Descripcion = TxtDescripcionCategoria.Text
            };

            string texto = TxtID.Text;
            int id = int.Parse(texto);

            var datos = new CapaDatos.DatosCategoria();

            datos.EditarCategoria(ClaseCategoria, id);
            RecargarTabla();

        }

        private void TablaCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegura que no sea el encabezado
            {
                DataGridViewRow fila = TablaCategorias.Rows[e.RowIndex];

                TxtID.Text = fila.Cells["Id"].Value.ToString();
                TxtNombreCategoria.Text = fila.Cells["Nombre"].Value.ToString();
                TxtDescripcionCategoria.Text = fila.Cells["Descripcion"].Value.ToString();

            }
        }

  

        private void AjustesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            BtnGuardarTipo.Enabled = true;
            BtnEliminarCategoria.Enabled = false;
            BtnEditar.Enabled = false;
            TxtID.Enabled = false;
            TxtNombreCategoria.Enabled = true;
            TxtDescripcionCategoria.Enabled = true;
        }

        private void borrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BtnEliminarCategoria.Enabled = true;
            BtnGuardarTipo.Enabled = false;
            BtnEditar.Enabled = false;
            TxtID.Enabled = true;
            TxtNombreCategoria.Enabled = false; 
            TxtDescripcionCategoria.Enabled = false;

        }

        private void editarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            BtnEditar.Enabled = true;
            BtnEliminarCategoria.Enabled = false;
            BtnGuardarTipo.Enabled = false;
            TxtID.Enabled = false;
            TxtNombreCategoria.Enabled = true;
            TxtDescripcionCategoria.Enabled = true;

        }





        public void RecargarTabla()
        {

            var datosCategoria = new CapaDatos.DatosCategoria();

            List<ClsCategoriaVideojuegos> listaVideojuegos = datosCategoria.ObtenerCategoria();

            TablaCategorias.DataSource = listaVideojuegos;





        }









    }
}
