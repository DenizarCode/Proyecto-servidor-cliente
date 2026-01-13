using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;
using System.Text.Json; 
using System.IO;
using CapaGrafica;

namespace Projecto_Portafolio
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
            label2.Text = "";
        }


        private TcpListener servidor;
        private bool servidorActivo = false;


        private async void BtnInicarServidor_ClickAsync(object sender, EventArgs e)
        {

            if (!servidorActivo)
            {
                servidorActivo = true;
                BtnInicarServidor.Text = "Servidor activo...";
                label2.Text = "Servidor iniciado...";
                label2.ForeColor = Color.Green;

                servidor = new TcpListener(IPAddress.Any, 5000);
                servidor.Start();

                await Task.Run(() => EscucharClientes());
            }



        }


        private void EscucharClientes()
        {
            while (servidorActivo)
            {
                try
                {
                    var cliente = servidor.AcceptTcpClient();
                    var stream = cliente.GetStream();
                    var reader = new StreamReader(stream);
                    var writer = new StreamWriter(stream);

                    string json = reader.ReadLine();
                    Invoke(new Action(() =>
                    {
                        txtLog.AppendText("📥 JSON recibido: " + json + "\r\n");
                    }));


                    // Usamos JsonDocument solo para leer el tipo
                    using var doc = JsonDocument.Parse(json);
                    string tipo = doc.RootElement.GetProperty("Tipo").GetString();

                    switch (tipo)
                    {
                        case "registrar_Categoria":
                            try
                            {
                                var mensaje = JsonSerializer.Deserialize<MensajeConEntidad>(json);
                                var categoria = mensaje.Contenido;

                                var datos = new CapaDatos.DatosCategoria();
                                datos.AgregarCategoria(categoria);

                                writer.WriteLine("ok");
                                writer.Flush();

                                Invoke(new Action(() =>
                                {
                                    txtLog.AppendText($"📤 Categoría registrada: {categoria.Nombre}\r\n");
                                }));
                            }
                            catch (Exception ex)
                            {
                                writer.WriteLine("error");
                                writer.Flush();

                                Invoke(new Action(() =>
                                {
                                    txtLog.AppendText("❌ Error al registrar categoría: " + ex.Message + "\r\n");
                                }));
                            }
                            break;

                        case "solicitar_categorias":
                            try
                            {
                                var datos = new CapaDatos.DatosCategoria();
                                var lista = datos.ObtenerCategoria();

                                string respuestaJson = JsonSerializer.Serialize(lista);
                                writer.WriteLine(respuestaJson);
                                writer.Flush();

                                Invoke(new Action(() =>
                                {
                                    txtLog.AppendText("📤 Categorías enviadas al cliente\r\n");
                                }));
                            }
                            catch (Exception ex)
                            {
                                writer.WriteLine("error");
                                writer.Flush();

                                Invoke(new Action(() =>
                                {
                                    txtLog.AppendText("❌ Error al enviar categorías: " + ex.Message + "\r\n");
                                }));
                            }
                            break;

                        case "validar_Cliente":
                            try
                            {
                                var mensaje = JsonSerializer.Deserialize<Mensaje>(json);
                                string nombre = mensaje.Contenido;

                                var datos = new CapaDatos.DatosCategoria();
                                bool existe = datos.ClienteExiste(nombre);

                                string respuesta = existe ? "Aprobado" : "negado";
                                string respuestaJson = JsonSerializer.Serialize(respuesta);

                                writer.WriteLine(respuestaJson);
                                writer.Flush();
                            }
                            catch (Exception ex)
                            {
                                writer.WriteLine("error");
                                writer.Flush();
                                Invoke(new Action(() =>
                                {
                                    txtLog.AppendText("❌ Error al validar cliente: " + ex.Message + "\r\n");
                                }));
                            }
                            break;

                        case "saludo":
                            writer.WriteLine("👋 Hola desde el servidor");
                            writer.Flush();
                            break;

                        default:
                            writer.WriteLine("❌ Tipo de mensaje no reconocido");
                            writer.Flush();
                            break;
                    }

                    writer.Flush();
                    cliente.Close();
                }
                catch (Exception ex)
                {
                    Invoke(new Action(() =>
                    {
                        Invoke(new Action(() => txtLog.AppendText("❌ Error general: " + ex.Message + "\r\n")));
                    }));
                }
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Registrar_Tipos_Videojuegos Ventana_Tipos = new Registrar_Tipos_Videojuegos();

            Ventana_Tipos.StartPosition = FormStartPosition.CenterScreen;
            Ventana_Tipos.Show();

        }


        private void BtnConsultarClientes_Click(object sender, EventArgs e)
        {

            ConsultarClientes Ventana_Tipos = new ConsultarClientes();

            Ventana_Tipos.StartPosition = FormStartPosition.CenterScreen;
            Ventana_Tipos.Show();

        }

        private void ApagarServidor_Click(object sender, EventArgs e)
        {
            BtnInicarServidor.Text = "Servidor Apagado_...";
            label2.Text = "Servidor Apagado...";
            label2.ForeColor = Color.Red;
        }
    }






}

