using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Eje3
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _httpClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
            AcceptButton = btn1;
        }
        async Task<string> DownloadFileAsync(string fileName, int delayMs)
        {
            await Task.Delay(delayMs);
            return $"File {fileName} dowloaded in {delayMs} ms";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btn1_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            string resultado = await DownloadFileAsync(txtFileName.Text, r.Next(1000,10000));
            txtResults.AppendText(resultado + Environment.NewLine);
        }

    }
}
