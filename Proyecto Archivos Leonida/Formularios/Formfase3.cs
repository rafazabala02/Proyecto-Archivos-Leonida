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
    public partial class Formfase3 : Form
    {
        private ColaConBicola<Registro> canal1;
        private ColaConBicola<Registro> canal2;
        private ColaConBicola<Registro> canal3;
        private ColaConBicola<Registro> colaGuardado;
        private ColaConBicola<Registro> colaEliminados;

        public Formfase3()
        {
            InitializeComponent();
            this.FormClosed += (s, e) => Application.Exit();
        }
        public void CargarDatos(ColaConBicola<Registro> _canal1,ColaConBicola<Registro> _canal2,
                                ColaConBicola<Registro> _canal3)
        {
            canal1= _canal1;
            canal2= _canal2;
            canal3= _canal3;
        }

        private void btn_mostrar_Click(object sender, EventArgs e)
        {
            RoundRobin simulador=new RoundRobin();
            var resultado=simulador.RoundRobinSimulator(canal1, canal2, canal3);

            colaGuardado= resultado.colaGuardado;
            colaEliminados= resultado.colaEliminados;

            MostrarCola(colaGuardado, listBox1);
            MostrarCola(colaEliminados, listBox2);

            btn_mostrar.Enabled =false;
        }

        private void MostrarCola(ColaConBicola<Registro> cola, ListBox lista)
        {
            for (int i=0; i <cola.Cantidad(); i++)
            {
                Registro r =cola.Desencolar();
                lista.Items.Add("ID " + r.Id + " | " + r.Operacion);
                cola.Encolar(r);
            }
        }

        private void btn_sig_Click(object sender, EventArgs e)
        {
            if (colaGuardado==null || colaEliminados==null)
            {
                MessageBox.Show("Primero presiona Mostrar.");
                return;
            }

            Formfase4 form4 = new Formfase4();
            form4.CargarDatos(colaEliminados, colaGuardado);
            form4.Show();
            this.Hide();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}