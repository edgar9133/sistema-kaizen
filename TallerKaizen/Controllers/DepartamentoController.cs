using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Runtime.InteropServices;
using System.Security.Claims;
using TallerKaizen.Models;
using TallerKaizen.Servicios;

namespace TallerKaizen.Controllers
{
    public class DepartamentoController : Controller
    {
        private readonly IRepositorioDepartamento repositorioDepartamento;

        public DepartamentoController(IRepositorioDepartamento repositorioDepartamento)
        {
            this.repositorioDepartamento = repositorioDepartamento;
        }

        [Authorize(Roles = "FV-SV-TALLER")]

        public async Task<IActionResult> Index()
        {
            var modelo = await repositorioDepartamento.ObtenerTodosDepartamentos();

            return View(modelo);
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Editar(int id)
        {
            var modelo = new DepartamentoView();
            modelo.Departamento = await repositorioDepartamento.ObtenerDepartamentoPorId(id);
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
        public async Task<IActionResult> Editar(DepartamentoView modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var departamento = modelo.Departamento;
            await repositorioDepartamento.Actualizar(departamento);
            return RedirectToAction("Index");
        }




        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var respuesta = await repositorioDepartamento.ExisteDepartamentoPorId(id);
            if (respuesta)
            {
                ModelState.AddModelError(string.Empty, "No se pudo eliminar el departamento seleccionado");
                var modelo = await repositorioDepartamento.ObtenerTodosDepartamentos();
                return View("Index", modelo);
            }
            await repositorioDepartamento.Eliminar(id);
            return RedirectToAction("Index");
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Crear(int id)
        {
            return View();
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Crear(DepartamentoView modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            var departamento = modelo.Departamento;
            await repositorioDepartamento.Crear(departamento);
            return RedirectToAction("Index");
        }
    }
}
