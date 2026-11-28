using Proyecto_Archivos_Leonida.Estructuras;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoLeonida.Fases
{
    public class Destroyer
    {
        public string Destruir(ColaConBicola<Registro> colaEliminados)
        {
            if (colaEliminados.EstaVacia())
            {
                return "No había registros para destruir.";
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== REPORTE DE REGISTROS DESCARTADOS ===");
            int contador = 0;
            while (!colaEliminados.EstaVacia())
            {
                Registro registro = colaEliminados.Desencolar();
                contador++;
                sb.AppendLine($"{contador}. Registro [{registro.Operacion}] descartado");
            }
            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"Total de registros destruidos: {contador}");

            return sb.ToString();
        }
    }
}