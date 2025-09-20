using Financiera.Data;
using Financiera.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Financiera.BusinessLogic
{
    public class PrestamoBL
    {
        private readonly PrestamoRepositorio prestamoDB;
        private readonly CuotasPrestamoRepositorio cuotaDB;

        public PrestamoBL(IConfiguration config)
        {
            prestamoDB = new PrestamoRepositorio(config);
            cuotaDB = new CuotasPrestamoRepositorio(config);
        }

        public List<Prestamo> Listar()
        {
            return prestamoDB.Listar();
        }

        public Prestamo ObtenerPorID(int id)
        {
            return prestamoDB.ObtenerPorID(id);
        }

        public int Registrar(Prestamo prestamo)
        {
            // REGISTRO DEL PRÉSTAMO
            int nuevoID = prestamoDB.Registrar(prestamo);

            // REGISTRO DE LAS CUOTAS
            // Cuota fija mensual
            decimal cuotaMensual = prestamo.Importe / prestamo.Plazo;
            decimal porcentajeInteres = prestamo.Tasa / 100;
            decimal importeInteres = cuotaMensual * porcentajeInteres;
            CuotaPrestamo cuota;
            for (int idx = 1; idx <= prestamo.Plazo; idx++)
            {
                cuota = new CuotaPrestamo()
                {
                    PrestamoID = nuevoID,
                    NumeroCuota = idx,
                    Importe = cuotaMensual,
                    ImporteInteres = importeInteres,
                    Estado = "P",
                    FechaPago = prestamo.FechaDeposito.AddMonths(idx)
                };
                cuotaDB.Registrar(cuota);
            }
            return nuevoID;
        }
    }
}
