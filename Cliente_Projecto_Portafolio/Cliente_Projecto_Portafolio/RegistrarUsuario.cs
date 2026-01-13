using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;

namespace Cliente_Projecto_Portafolio
{
    public partial class RegistrarUsuario : Form
    {
        public RegistrarUsuario()
        {
            InitializeComponent();
        }

        private void BtnIniciarSesion_Click(object sender, EventArgs e)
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
