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

namespace Cliente_Projecto_Portafolio
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void BtnIniciarSesion_Click(object sender, EventArgs e)
        {


            try
            {
                var cliente = new TcpClient("127.0.0.1", 5000);
                var stream = cliente.GetStream();
                var writer = new StreamWriter(stream);
                var reader = new StreamReader(stream);

                // Envia un mensaje simple solicitando categorias
                var mensaje = new { Tipo = "validar_Cliente", Contenido = txtNombre.Text.Trim() };
                string json = JsonSerializer.Serialize(mensaje);
                writer.WriteLine(json);
                writer.Flush();

                // Recibe la respuesta (una lista de Categorias en JSON)
                string respuestaJson = reader.ReadLine();
                var categorias = JsonSerializer.Deserialize<string>(respuestaJson);


                if (categorias == "Aprobado")
                {
                    var ventanaMenuCliente = new MenuCliente();

                    ventanaMenuCliente.StartPosition = FormStartPosition.CenterScreen;
                    ventanaMenuCliente.Show();
                    this.Hide();
                    // BtnRegistrarJuego.Enabled = true;

                    MessageBox.Show("truecito: ");

                }
                else
                {
                   // BtnRegistrarJuego.Enabled = false;

                    MessageBox.Show("Falsito: Usuario no registrado");
                }



                cliente.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error: " + ex.Message);
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            var ventanaRegistrarUsuario = new RegistrarUsuario();

            ventanaRegistrarUsuario.StartPosition = FormStartPosition.CenterScreen;
            ventanaRegistrarUsuario.Show();

        }
    }
}
