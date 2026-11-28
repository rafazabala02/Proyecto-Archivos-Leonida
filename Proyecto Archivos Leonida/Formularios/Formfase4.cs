using Proyecto_Archivos_Leonida.Estructuras;
using Proyecto_Archivos_Leonida.Fases;
using ProyectoLeonida.Fases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Archivos_Leonida.Formularios
{
    public partial class Formfase4 : Form
    {
        private ColaConBicola<Registro> colaEliminados;
        private ColaConBicola<Registro> colaGuardado;
        public Formfase4()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }
        public void CargarDatos(ColaConBicola<Registro> eliminados,
                                ColaConBicola<Registro> guardado)
        {
            colaEliminados= eliminados;
            colaGuardado =guardado;
            btn_sig.Enabled= false;
            MostrarEliminados();
        }
        private void MostrarEliminados()
        {
            listBox1.Items.Clear();

            for (int i=0; i<colaEliminados.Cantidad(); i++)
            {
                Registro r= colaEliminados.Desencolar();  

                listBox1.Items.Add("ID " + r.Id + " | Canal " + r.Canal + " | " + r.Operacion);
                colaEliminados.Encolar(r);                  
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Destrucción cancelada. No se avanzará a la siguiente fase.");
        }

        private void btn_Continuar_Click(object sender, EventArgs e)
        {
            Destroyer destroyer= new Destroyer();
            string reporte= destroyer.Destruir(colaEliminados);

            listBox1.Items.Clear();
            foreach (string linea in reporte.Split('\n'))
            {
                if (linea.Trim() != "")
                    listBox1.Items.Add(linea.Trim());
            }

            btn_continuar.Enabled= false;
            btn_cancelar.Enabled =false;
            btn_sig.Enabled=true;
        }

        private void btn_sig_Click(object sender, EventArgs e)
        {
            Formfase5_6 fase5 = new Formfase5_6();
            fase5.CargarDatos(colaGuardado);
            fase5.Show();
            this.Hide();
        }
    }
}