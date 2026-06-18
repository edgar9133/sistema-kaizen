using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TallerKaizen.Models;
using TallerKaizen.Servicios;

namespace TallerKaizen.Controllers
{
    public class PlaneacionController : Controller
    {
        private readonly IRepositorioPlan _repositorioPlan;

        public PlaneacionController(IRepositorioPlan repositorioPlan)
        {
            _repositorioPlan = repositorioPlan;
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Index(string semana)
        {
            DateTime hoy = DateTime.Today;

            if (!string.IsNullOrEmpty(semana) && DateTime.TryParse(semana, out var semanaFecha))
            {
                hoy = semanaFecha;
            }


            ViewBag.Years = new SelectList(Enumerable.Range(2026, 25), hoy.Year);
            ViewBag.Months = new SelectList(Enumerable.Range(1, 12), hoy.Month);

            var semanasDelMes = Enumerable.Range(1, DateTime.DaysInMonth(hoy.Year, hoy.Month))
            .Select(d => new DateTime(hoy.Year, hoy.Month, d))
            .Where(d => d.DayOfWeek == DayOfWeek.Monday)
            .Select((fecha, index) => new { FechaTexto = fecha.ToString("yyyy-MM-dd"), Etiqueta = $"Semana {index + 1}" })
            .ToList();

            int diasRestar = (int)hoy.DayOfWeek == 0 ? 6 : (int)hoy.DayOfWeek - 1;
            DateTime lunesActual = hoy.AddDays(-diasRestar);
            ViewBag.Weeks = new SelectList(semanasDelMes, "FechaTexto", "Etiqueta", lunesActual.ToString("yyyy-MM-dd"));                                 

           var plan = await _repositorioPlan.ObtenerPlan(lunesActual, lunesActual.AddDays(6));
            var grupos = plan
                .GroupBy(x => new { x.Id, x.UserName })
                .ToList();
            var empleados = new List<EmpleadoHorasView>();
            foreach (var grupo in grupos)
            {
                var empleado = new EmpleadoHorasView();
                empleado.IdUser = grupo.Key.Id;
                empleado.UserName = grupo.Key.UserName;
                empleado.HorasDias = new List<DiaTrabajo>();
                // Agregar los días de la BD
                foreach (var item in grupo)
                {
                    if (item.Fecha.HasValue)
                    {
                        empleado.HorasDias.Add(new DiaTrabajo
                        {
                            Fecha = item.Fecha.Value,
                            Horas = item.Horas ?? 0
                        });
                    }
                }
       
                for (int i = 0; i < 7; i++)
                {
                    var fecha = lunesActual.AddDays(i);

                    if (!empleado.HorasDias.Any(d => d.Fecha.Date == fecha.Date))
                    {
                        empleado.HorasDias.Add(new DiaTrabajo
                        {
                            Fecha = fecha,
                            Horas = 0
                        });
                    }
                }
                // Ordenar por fecha
                empleado.HorasDias = empleado.HorasDias
                    .OrderBy(d => d.Fecha)
                    .ToList();

                empleados.Add(empleado);
            }
            var modelo = new PlaneacionView();
            modelo.Empleados = empleados;
            return View(modelo);
        }






        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Guardar(PlaneacionView modelo)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Ingresa valores validos");
                return RedirectToAction("Index");
            }

            await _repositorioPlan.Guardar(modelo);

            return RedirectToAction("Index", "OrdenAdmin");
        }


        [HttpPost]
        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Index([FromBody]PlaneacionView modelo)
        {
            var aa = modelo.SelectedYear;
            var mes = modelo.SelectedMonth;
            var semana = modelo.SelectedWeek;

            if(semana.HasValue)
            {
                DateTime fecha = modelo.SelectedWeek.Value;
                var empleados = await _repositorioPlan.ObtenerPlan(fecha, fecha.AddDays(6));
            }
            
            return Json(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task <PlaneacionView> Planeacion([FromBody] DateTime fechaS)
        {
            var plan = await _repositorioPlan.ObtenerPlan(fechaS, fechaS.AddDays(6));
            var grupos = plan
                .GroupBy(x => new { x.Id, x.UserName })
                .ToList();
            var empleados = new List<EmpleadoHorasView>();
            foreach (var grupo in grupos)
            {
                var empleado = new EmpleadoHorasView();
                empleado.IdUser = grupo.Key.Id;
                empleado.UserName = grupo.Key.UserName;

                empleado.HorasDias = new List<DiaTrabajo>();

              
                foreach (var item in grupo)
                {
                    if (item.Fecha.HasValue)
                    {
                        empleado.HorasDias.Add(new DiaTrabajo
                        {
                            Fecha = item.Fecha.Value,
                            Horas = item.Horas ?? 0
                        });
                    }
                }

                for (int i = 0; i < 7; i++)
                {
                    var fecha = fechaS.AddDays(i);

                    if (!empleado.HorasDias.Any(d => d.Fecha.Date == fecha.Date))
                    {
                        empleado.HorasDias.Add(new DiaTrabajo
                        {
                            Fecha = fecha,
                            Horas = 0
                        });
                    }
                }

                empleado.HorasDias = empleado.HorasDias
                    .OrderBy(d => d.Fecha)
                    .ToList();

                empleados.Add(empleado);
            }
            var modelo = new PlaneacionView();
            modelo.Empleados = empleados;

            return modelo;
        }



        [HttpPost]
        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IEnumerable<SelectListItem>> ObtenerSemanas([FromBody] PlaneacionView modelo)
        {
            DateTime hoy = DateTime.Today;
            DateTime lunesActual;
            var aa = hoy.Year;
            var mes = hoy.Month;

            if(modelo.SelectedYear != null && modelo.SelectedMonth != null)
            {
                aa = modelo.SelectedYear.Value;
                mes = modelo.SelectedMonth.Value;
                DateTime primerDiaMes = new DateTime(aa, mes, 1);
                int diasSumar = ((int)DayOfWeek.Monday - (int)primerDiaMes.DayOfWeek + 7) % 7;
                lunesActual = primerDiaMes.AddDays(diasSumar);
            }
            else
            {
                int diasRestar = (int)hoy.DayOfWeek == 0 ? 6 : (int)hoy.DayOfWeek - 1;
                lunesActual = hoy.AddDays(-diasRestar);
            }

            var semanasDelMes = Enumerable.Range(1, DateTime.DaysInMonth(aa, mes))
            .Select(d => new DateTime(aa, mes, d))
            .Where(d => d.DayOfWeek == DayOfWeek.Monday)
            .Select((fecha, index) => new { FechaTexto = fecha.ToString("yyyy-MM-dd"), Etiqueta = $"Semana {index + 1}" })
            .ToList();

            var lista = new SelectList(semanasDelMes, "FechaTexto", "Etiqueta", lunesActual.ToString("yyyy-MM-dd"));

            return lista;
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Grafico(DateTime? fechai, DateTime? fechaf)
        {
            if (!fechai.HasValue || !fechaf.HasValue)
            {
                var hoy = DateTime.Today;
                int diff = (7 + (hoy.DayOfWeek - DayOfWeek.Monday)) % 7;
                fechai = hoy.AddDays(-diff);
                fechaf = fechai.Value.AddDays(6);
            }

            var datos = await _repositorioPlan.Resumen(fechai.Value, fechaf.Value);

            ViewBag.Fechai = fechai.Value.ToString("yyyy-MM-dd");
            ViewBag.Fechaf = fechaf.Value.ToString("yyyy-MM-dd");

            return View(datos);
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Grafico2(DateTime? fechai, DateTime? fechaf)
        {
            if (!fechai.HasValue || !fechaf.HasValue)
            {
                var hoy = DateTime.Today;
                int diff = (7 + (hoy.DayOfWeek - DayOfWeek.Monday)) % 7;
                fechai = hoy.AddDays(-diff);
                fechaf = fechai.Value.AddDays(6).Date.Add(new TimeSpan(23, 59, 59));
            }
            else
            {
                fechaf = fechaf.Value.Add(new TimeSpan(23, 59, 59));
            }
            var datos = await _repositorioPlan.Resumen2(fechai.Value, fechaf.Value);

            ViewBag.Fechai = fechai.Value.ToString("yyyy-MM-dd");
            ViewBag.Fechaf = fechaf.Value.ToString("yyyy-MM-dd");

            return View(datos);
        }

    }
}
