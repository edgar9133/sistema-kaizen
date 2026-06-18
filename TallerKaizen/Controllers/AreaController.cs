using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.NetworkInformation;
using System.Security.Claims;
using TallerKaizen.Models;
using TallerKaizen.Servicios;

namespace TallerKaizen.Controllers
{
    public class AreaController : Controller
    {
        private readonly IRepositorioArea repositorioArea;

        public AreaController(IRepositorioArea repositorioArea)
        {
            this.repositorioArea = repositorioArea;
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Index()
        {
            var modelo = await repositorioArea.ObtenerAreas();
            return View(modelo);
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Editar(int id)
        {
            var modelo = new AreaView();
            modelo.Area = await repositorioArea.ObtenerAreaPorId(id);

            var Estatus = new List<SelectListItem>
            {
                new SelectListItem { Value = "ACTIVO", Text = "ACTIVO" },
                new SelectListItem { Value = "INACTIVO", Text = "INACTIVO" }                 
            };

            modelo.EstatusSeleccionado = "ACTIVO";
            modelo.Estatus = Estatus;

            return View(modelo);
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Editar(AreaView modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var area = modelo.Area;
            await repositorioArea.Actualizar(area, idUsuario);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Eliminar(int id)
        {

            var respuesta = await repositorioArea.ExisteOrdenAreaPorId(id);

            if (respuesta)
            {
                ModelState.AddModelError(string.Empty, "No se pudo eliminar el area seleccionada");
                var areas = await repositorioArea.ObtenerAreas();
                return View("Index", areas);
            }
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await repositorioArea.Eliminar(id, idUsuario);

            return RedirectToAction("Index");

        }
        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Crear()
        {

            return View();
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Crear(AreaView modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var area = modelo.Area;
            await repositorioArea.Crear(area, idUsuario);
            return RedirectToAction("Index");
        }

    }
}
