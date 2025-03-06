using CapaDatos;
using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocios
{
    public class StockNegocio
    {
        public int VerificarElStock(int idProd, int cantPed)
        {
            StockDatos sd = new StockDatos();
            return sd.VerificarStock(idProd,cantPed);
        }
    }
}
