using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Eje4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public string BuscarPalabra(string ruta, string cadena)//Excepciones archvios, comparar cadena no palabra.  
        {
            int cont = 0;
            try
            {
                using (StreamReader sr = new StreamReader(ruta))
                {
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        for (int i = 0; i <= linea.Length - cadena.Length; i++)
                        {
                            
                            if (linea.Substring(i, cadena.Length).Equals(cadena))
                            {
                                cont++;
                            }
                        }
                        
                    }
                }
            } catch (IOException e)
            {

            }
            return $"La palabra '{cadena}' aparece {cont} veces en {ruta}";

        }

        public string BuscarPosicion(string ruta, string cadena)
        {
            int posPalabra = 0;

            try
            {
                using (StreamReader sr = new StreamReader(ruta))
                {
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        posPalabra++;
                        string[] palabras = linea.Split(' ');
                        foreach (var palabra in palabras)
                        {
                            if (palabra == cadena)
                            {
                                return $"La palabra '{cadena}' aparece por primera vez en la linea {posPalabra}";
                            }

                        }
                    }
                    return "-1";
                }
            } catch (IOException ex)
            {

            }
            return "-1";
        }

        public async Task<string> BusquedaHttp(string url)
        {
            try
            {
                var httpClient = new HttpClient();
                var tareaDescarga = await httpClient.GetStringAsync(url);

                return tareaDescarga;

            } catch (IOException ex){
                return null;
            }
           
        }

        private async void btnBusqueda_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Boton busqueda pulsado: " + Environment.NewLine);
            try
            {
                string directorio = txtUrl.Text;
                string[] archivos = Directory.GetFiles(directorio, "*.txt");

                List<Task<string>> tareas = new List<Task<string>>();

                foreach (var archivo in archivos)
                {
                    tareas.Add(Task.Run(() => BuscarPalabra(archivo, txtChar.Text.Trim())));
                }

                Task<string> primeraTarea = await Task.WhenAny(tareas);

                string resultado = await primeraTarea;

                listBox1.Items.Add(resultado + Environment.NewLine);
            } catch (IOException ez)
            {

            }
            
            

        }

        private async void btnPos_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Boton posicion pulsado: " + Environment.NewLine);
            try
            {
                string directorio = txtUrl.Text;
                string[] archivos = Directory.GetFiles(directorio, "*.txt");

                List<Task<string>> tareas = new List<Task<string>>();

                foreach (var archivo in archivos)
                {
                    tareas.Add(Task.Run(() => BuscarPosicion(archivo, txtPos.Text.Trim())));
                }

                string[] resultados = await Task.WhenAll(tareas);

                foreach (var resultado in resultados)
                {
                    listBox1.Items.Add(resultado + Environment.NewLine);
                }
            }
            catch (IOException)
            {

            }
            
        }

        private async void btnHttp_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add("Boton Http pulsado: " + Environment.NewLine);
             
            string resultado = await Task.Run(() => BusquedaHttp(txtHttp.Text.Trim()));

            listBox1.Items.Add(resultado + Environment.NewLine);
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
