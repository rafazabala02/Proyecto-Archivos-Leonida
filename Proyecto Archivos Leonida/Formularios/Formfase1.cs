using Proyecto_Archivos_Leonida.Fases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Archivos_Leonida.Formularios
{
    public partial class Formfase1 : Form
    {
        public Formfase1()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
            btn_sig.Enabled = false;
        }
        private string rutaArch = "";
        private string contenido = "";

        private void btn_select_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "transmisiones.txt|transmisiones.txt";
            abrir.FileName = "transmisiones.txt";
            abrir.Title = "Seleccione el archivo de transmisiones";
            abrir.CheckFileExists = true;

            if(abrir.ShowDialog() == DialogResult.OK)
            {
                if(Path.GetFileName(abrir.FileName).Equals("transmisiones.txt"))
                {
                    rutaArch =abrir.FileName;
                    FileReader lector = new FileReader();
                    contenido= lector.leer(rutaArch);


                    listBox1.Items.Clear();
                    foreach (string linea in contenido.Split('\n'))
                    {
                        string textolimpio=linea.TrimEnd('\r');

                        if (textolimpio.Length>60)
                            listBox1.Items.Add(textolimpio.Substring(0, 60) + "... (" + textolimpio.Length + " caracteres)");
                        else
                            listBox1.Items.Add(textolimpio);
                    }

                    btn_sig.Enabled=true;
                }
                else
                {
                    MessageBox.Show("Error: Solo se puede seleccionar transmisiones.txt");
                }
            }
        }

        private void btn_sig_Click(object sender, EventArgs e)
        {
            Formfase2 form2 = new Formfase2();
            form2.CargarDatos(contenido);
            form2.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
