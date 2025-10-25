using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoreMVCProyectosPasados.Models;

namespace CoreMVCProyectosPasados.Controllers
{

    public class VentasController : Controller
    {
        private readonly Data _context;

        public VentasController(Data context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calcular(DateTime desde, DateTime hasta)
        {
            var desdeUtc = DateTime.SpecifyKind(desde, DateTimeKind.Utc);
            var hastaUtc = DateTime.SpecifyKind(hasta, DateTimeKind.Utc);

            var ventas = await _context.Ventas
                .Include(v => v.Vendedor)
                .Where(v => v.FechaVenta >= desdeUtc && v.FechaVenta <= hastaUtc)
                .ToListAsync();

            var reglas = await _context.Reglas.ToListAsync();

            var resultado = ventas
                .GroupBy(v => v.Vendedor)
                .Select(grupoDeVentas =>
                {
                    var totalVentas = grupoDeVentas.Sum(v => v.MontoVenta);

                    var reglaAplicable = reglas
                        .OrderByDescending(r => r.MontoMinimo)
                        .FirstOrDefault(r => totalVentas >= r.MontoMinimo);

                    var porcentaje = reglaAplicable?.PorcentajeComision ?? 0;

                    return new
                    {
                        Nombre = grupoDeVentas.Key.Nombre,
                        TotalVentas = totalVentas,
                        Porcentaje = porcentaje,
                        Comision = Math.Round(totalVentas * porcentaje / 100, 2)
                    };
                })
                .OrderByDescending(r => r.Comision)
                .ToList();

            return View("Resultado", resultado);
        }
    }
}