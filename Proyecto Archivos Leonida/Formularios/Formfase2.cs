using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Proyecto_Archivos_Leonida.Estructuras;
using Proyecto_Archivos_Leonida.Fases;

namespace Proyecto_Archivos_Leonida.Formularios
{
    public partial class Formfase2 : Form
    {
        private string contenido;
        private ColaConBicola<Registro> canal1;
        private ColaConBicola<Registro> canal2;
        private ColaConBicola<Registro> canal3;

        public Formfase2()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
            btn_sig.Enabled = false;
        }
        public void CargarDatos(string texto)
        {
            contenido= texto;
        }
        private void Formfase2_Load(object sender, EventArgs e)
        {
            canal1= new ColaConBicola<Registro>();
            canal2= new ColaConBicola<Registro>();
            canal3= new ColaConBicola<Registro>();

            ChannelEnqueuer enqueuer = new ChannelEnqueuer();
            enqueuer.Encolar(contenido, canal1, canal2, canal3);

            MostrarCola(canal1, listBox1);
            MostrarCola(canal2, listBox2);
            MostrarCola(canal3, listBox3);

            if(!string.IsNullOrWhiteSpace(contenido))
            {
                btn_sig.Enabled=true;
            }
        }

        private void MostrarCola(ColaConBicola<Registro> cola, ListBox lista)
        {
            lista.Items.Clear();
            for (int  i=0; i<cola.Cantidad(); i++)
            {
                Registro r=cola.Desencolar();

                string vista= r.Payload;
                if (vista.Length>30)
                {
                    vista= vista.Substring(0, 30) + "... (" + r.Payload.Length + ")";
                }

                lista.Items.Add("ID " + r.Id + " | " + r.Operacion + " | " + vista);

                cola.Encolar(r);
            }
        }

        private void btn_sig_Click(object sender, EventArgs e)
        {
            Formfase3 form3 = new Formfase3();
            form3.CargarDatos(canal1, canal2, canal3);
            form3.Show();
            this.Hide();
        }
    }
}