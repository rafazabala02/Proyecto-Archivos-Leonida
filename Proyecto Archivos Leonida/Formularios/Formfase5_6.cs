using Proyecto_Archivos_Leonida.Estructuras;
using Proyecto_Archivos_Leonida.Fases;
using System;
using System.Windows.Forms;

namespace Proyecto_Archivos_Leonida.Formularios
{
    public partial class Formfase5_6 : Form
    {
        private Bicola<Pagina> bicolaPaginas;
        private string audioBase64 = "";

        public Formfase5_6()
        {
            InitializeComponent();
            pictureBox1.SizeMode= PictureBoxSizeMode.Zoom;
            this.FormClosing += Formfase5_6_FormClosing;
        }

        public void CargarDatos(ColaConBicola<Registro> colaGuardado)
        {
            StoryBuilder constructor= new StoryBuilder();
            var resultado= constructor.Construir(colaGuardado);
            bicolaPaginas= resultado.Item1;
            audioBase64= resultado.Item2;

            int contImagen = 0;
            for (int i=0; i<bicolaPaginas.Tamanio(); i++)
            {
                Pagina p=bicolaPaginas.ExtraerAlFrente();
                if (p.Imagen != null) contImagen++;
                bicolaPaginas.InsertarAlFinal(p);
            }

            listBox1.Items.Clear();
            listBox1.Items.Add("Páginas generadas: " + bicolaPaginas.Tamanio());
            listBox1.Items.Add("Páginas con imagen: " + contImagen);
            listBox1.Items.Add(audioBase64 == "" ? "Audio: no hay" : "Audio: cargado");

            if (bicolaPaginas.Tamanio() > 0)
                MostrarPagina();

            if (audioBase64 != "")
                AudioPlayer.ReproducirBase64(audioBase64); 
        }

        private void MostrarPagina()
        {
            Pagina pagina = bicolaPaginas.esFrente();
            if (pagina == null)
            {
                return;
            }

            pictureBox1.Image = pagina.Imagen;

            listBox2.Items.Clear();
            string texto = pagina.Descripcion ?? "";
            int ancho = 55;
            for (int i = 0; i < texto.Length; i += ancho)
            {
                int largo = Math.Min(ancho, texto.Length - i);
                listBox2.Items.Add(texto.Substring(i, largo));
            }
        }

        private void btn_sig_Click(object sender, EventArgs e)
        {
            if (bicolaPaginas == null || bicolaPaginas.Tamanio() == 0)
            {
                return;
            }
            Pagina pagina = bicolaPaginas.ExtraerAlFrente();
            bicolaPaginas.InsertarAlFinal(pagina);
            MostrarPagina();
        }

        private void btn_ant_Click(object sender, EventArgs e)
        {
            if (bicolaPaginas==null || bicolaPaginas.Tamanio() == 0)
            {
                return;
            }
                
            Pagina pagina = bicolaPaginas.ExtraerAlFinal();
            bicolaPaginas.InsertarAlFrente(pagina);
            MostrarPagina();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Right)
            {
                btn_sig_Click(null, null);
                return true;
            }
            if (keyData == Keys.Left)
            {
                btn_ant_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Formfase5_6_FormClosing(object sender, FormClosingEventArgs e)
        {
            AudioPlayer.Detener();  
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}