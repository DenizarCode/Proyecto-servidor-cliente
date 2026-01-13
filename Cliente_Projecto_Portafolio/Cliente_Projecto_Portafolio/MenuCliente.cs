using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;
using CapaEntidades;
using System.Text.Json;
using System.Collections.Generic;



namespace Cliente_Projecto_Portafolio
{
    public partial class MenuCliente : Form
    {
        public MenuCliente()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {


            try
            {
                var cliente = new TcpClient("127.0.0.1", 5000); // IP del servidor
                var stream = cliente.GetStream();
                var writer = new StreamWriter(stream);
                var reader = new StreamReader(stream);

                var mensaje = new Mensaje
                {
                    Tipo = txtTipo.Text,
                    Contenido = txtContenido.Text
                };

                string json = JsonSerializer.Serialize(mensaje);
                writer.WriteLine(json);
                writer.Flush();

                string respuesta = reader.ReadLine();
                txtRespuesta.Text = "🟢 Respuesta: " + respuesta;

                cliente.Close();
            }
            catch (Exception ex)
            {
                txtRespuesta.Text = "❌ Error: " + ex.Message;
            }




        }

        private void BtnLLenarTabla_Click(object sender, EventArgs e)
        {
            LlenarTabla();

        }


        public void LlenarTabla()
        {


            try
            {
                var cliente = new TcpClient("127.0.0.1", 5000);
                var stream = cliente.GetStream();
                var writer = new StreamWriter(stream);
                var reader = new StreamReader(stream);

                // Envia un mensaje simple solicitando categorias
                var mensaje = new { Tipo = "solicitar_categorias", Contenido = "" };
                string json = JsonSerializer.Serialize(mensaje);
                writer.WriteLine(json);
                writer.Flush();

                // Recibe la respuesta (una lista de Categorias en JSON)
                string respuestaJson = reader.ReadLine();
                var categorias = JsonSerializer.Deserialize<List<ClsCategoriaVideojuegos>>(respuestaJson);

                // Muestra en el DataGridView
                TablaCategorias.DataSource = categorias;

                cliente.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }



        }

     

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegura que no sea el encabezado
            {
                DataGridViewRow fila = TablaCategorias.Rows[e.RowIndex];

                TxtNombreCategoria.Text = fila.Cells["Nombre"].Value.ToString();
                TxtDescripcionCategoria.Text = fila.Cells["Descripcion"].Value.ToString();

            }
        }

  



   

        private void BtnRegistrarJuego_Click(object sender, EventArgs e)
        {


            var cliente = new TcpClient("127.0.0.1", 5000);
            var stream = cliente.GetStream();
            var writer = new StreamWriter(stream);
            var reader = new StreamReader(stream);


            var claseCategoria = new ClsCategoriaVideojuegos()
            {

                Nombre = TxtNombreCategoria.Text,
                Descripcion = TxtDescripcionCategoria.Text


            };


            var entidad = new CapaEntidades.MensajeConEntidad();

            entidad.Tipo = "registrar_Categoria";
            entidad.Contenido = claseCategoria;

          
            string json = JsonSerializer.Serialize(entidad);


            MessageBox.Show("📤 JSON enviado:\n" + json);


            writer.WriteLine(json);
            writer.Flush();


            cliente.Close();






        }
    }

}







