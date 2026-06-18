using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using TallerKaizen.Models;
using TallerKaizen.Servicios;

namespace TallerKaizen.Controllers
{
    public class ConfiguracionController : Controller
    {

        private readonly IRepositorioConfiguracion _repositorioConfiguracion;
        public ConfiguracionController(IRepositorioConfiguracion repositorioConfiguracion) 
        {
            _repositorioConfiguracion = repositorioConfiguracion;
        }

        [HttpGet]
        [Authorize(Roles = "FV-ADMIN")]
        public async Task<IActionResult> Index()
        {
            return RedirectToAction("Index", "SAdmin");
        }



        [Authorize(Roles = "FV-ADMIN")]
        public async Task<IActionResult> Editar()
        {
            var configuracion = await _repositorioConfiguracion.BuscarConfiguracion();


            return View(configuracion);
        }

        [Authorize(Roles = "FV-ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Editar(Configuracion configuracion)
        {
            if (configuracion.Id == 0)
            {
                await _repositorioConfiguracion.Crear(configuracion);
            }
            else
            {
                await _repositorioConfiguracion.Actualizar(configuracion);
            }

            return RedirectToAction("Index");
        }
    }
}
