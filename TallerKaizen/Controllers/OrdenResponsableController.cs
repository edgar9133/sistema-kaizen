using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;
using System.Security.Claims;
using TallerKaizen.Filtros;
using TallerKaizen.Models;
using TallerKaizen.Servicios;

namespace TallerKaizen.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

    public class OrdenResponsableController : Controller
    {
        private readonly IRepositorioOrdenUsuario repositorioOrdenUsuario;
        private readonly IRepositorioArea repositorioArea;
        private readonly IRepositorioImagen repositorioImagen;
        private readonly IRepositorioUsuario repositorioUsuario;
        private readonly IRepositorioOrdenResponsable repositorioOrdenResponsable;
        private readonly IRepositorioOrdenEstatus repositorioOrdenEstatus;
        private readonly IRepositorioOrdenUsuarioAdmin repositorioOrdenUsuarioAdmin;
        private readonly ICorreoService correoService;

        public OrdenResponsableController(IRepositorioOrdenUsuario repositorioOrdenUsuario, IRepositorioArea repositorioArea,
            IRepositorioImagen repositorioImagen, IRepositorioUsuario repositorioUsuario, 
            IRepositorioOrdenResponsable repositorioOrdenResponsable, IRepositorioOrdenEstatus repositorioOrdenEstatus,
            IRepositorioOrdenUsuarioAdmin repositorioOrdenUsuarioAdmin, ICorreoService correoService)
        {
            this.repositorioOrdenUsuario = repositorioOrdenUsuario;
            this.repositorioArea = repositorioArea;
            this.repositorioImagen = repositorioImagen;
            this.repositorioUsuario = repositorioUsuario;
            this.repositorioOrdenResponsable = repositorioOrdenResponsable;
            this.repositorioOrdenEstatus = repositorioOrdenEstatus;
            this.repositorioOrdenUsuarioAdmin = repositorioOrdenUsuarioAdmin;
            this.correoService = correoService;
        }

        [Authorize(Roles = "FV-STAFF-TALLER")]
        public async Task<IActionResult> Index(int estatus)
        {
            FiltroOrden filtro = new FiltroOrden();
            if(estatus == 0) 
            {
                filtro.EstatusNivel = null;
            }
            else
            {
                filtro.EstatusNivel = estatus;

            }
           
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var modelo = new OrdenAdminIndexView
            {
                Ordenes = await ObtenerOrdenes(idUsuario, filtro),
                Filtro = filtro
            };

            return View(modelo);
        }

        [HttpPost]

        [Authorize(Roles = "FV-STAFF-TALLER")]
        public async Task<IActionResult> Index([FromBody] OrdenAdminIndexView ordenV)
        {
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ordenV == null)
            {
                ordenV = new OrdenAdminIndexView();
            }


            ordenV.Ordenes = await ObtenerOrdenes(idUsuario, ordenV.Filtro);

            IEnumerable<OrdenAdminView> ordenes = ordenV.Ordenes;

            return Json(ordenes);
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Editar(int idOrden, string idUsuario)
        {
            //Revision
            var modeloP = await repositorioOrdenUsuario.BuscarPorIdPreview(idOrden, idUsuario);

            OrdenResponsableView modelo = new OrdenResponsableView();

            modelo.ordenUsuarioViewPreview = modeloP;
            modelo.ordenUsuarioViewPreview.AreasGuardadas = await repositorioArea.ObtenerAreasPorOrden(idOrden, idUsuario);

            modelo.ordenUsuarioViewPreview.Nivel3S = modelo.ordenUsuarioViewPreview.AreasGuardadas != null
            ? string.Join(", ", modelo.ordenUsuarioViewPreview.AreasGuardadas.Select(a => a.Nivel3))
            : string.Empty;

            modelo.ordenUsuarioViewPreview.Imagenes = (await repositorioImagen.BuscarPorOrden(idOrden, idUsuario)).ToList();

            modelo.ordenResponsable = await repositorioOrdenResponsable.ConsultarPorId(idOrden);
            if (modelo.ordenResponsable == null)
            {
                modelo.ordenResponsable = new OrdenResponsable();
                modelo.ordenResponsable.IdOrden = idOrden;

            }

            if (modelo.ordenUsuarioViewPreview == null)
            {
                return View("NoEncontrado");
            }

            return View(modelo);
        }
        [HttpPost]
        [Authorize(Roles = "FV-STAFF-TALLER")]
        public async Task<IActionResult> Aceptar(OrdenResponsableView modelo)
        {
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (modelo.FechaEstimaEntrega >= DateTime.Now)
            {
                await repositorioOrdenResponsable.ActualizarFechaEstimada(modelo.ordenResponsable.IdOrden, modelo.FechaEstimaEntrega);
                await repositorioOrdenEstatus.CambiarEstatus(modelo.ordenResponsable.IdOrden, idUsuario, 5);
            }


            return RedirectToAction("Index", "OrdenResponsable");
        }

        [Authorize(Roles = "FV-STAFF-TALLER")]
        public async Task<IActionResult> Aceptar(int idOrden, string idUsuario)
        {
            OrdenResponsableView modelo = new OrdenResponsableView();
            var modeloP = await repositorioOrdenUsuario.BuscarPorIdPreview(idOrden, idUsuario);          

            modelo.ordenUsuarioViewPreview = modeloP;
            modelo.ordenUsuarioViewPreview.AreasGuardadas = await repositorioArea.ObtenerAreasPorOrden(idOrden, idUsuario);
            modelo.ordenUsuarioViewPreview.Nivel3S = modelo.ordenUsuarioViewPreview.AreasGuardadas != null
            ? string.Join(", ", modelo.ordenUsuarioViewPreview.AreasGuardadas.Select(a => a.Nivel3))
            : string.Empty;

            modelo.ordenUsuarioViewPreview.Imagenes = (await repositorioImagen.BuscarPorOrden(idOrden, idUsuario)).ToList();

            modelo.ordenResponsable = await repositorioOrdenResponsable.ConsultarPorId(idOrden);
            if (modelo.ordenResponsable == null)
            {
                modelo.ordenResponsable = new OrdenResponsable();
                modelo.ordenResponsable.IdOrden = idOrden;
            }

            if (modelo.ordenUsuarioViewPreview == null)
            {
                return View("NoEncontrado");
            }
            
             modelo.FechaEstimaEntrega = modelo.ordenResponsable.FechaEstimaEntrega ?? DateTime.Today;
            

            return View(modelo);
        }

        [Authorize(Roles = "FV-STAFF-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Iniciar(int idOrden, int estatus)
        {
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await repositorioOrdenResponsable.AtenderOrden(idOrden, idUsuario);
            var id = await repositorioOrdenResponsable.ExisteOrdenIniciadaGeneral(idOrden);
            if (id == 0)
            {
                await repositorioOrdenEstatus.CambiarEstatus(idOrden, idUsuario, 6);
            }
            else
            {
                await repositorioOrdenEstatus.CambiarEstatus(idOrden, idUsuario, 5);

            }




            return RedirectToAction("Index", new { estatus });
        }

        [Authorize(Roles = "FV-STAFF-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Pendiente(int idOrden, int estatus)
        {
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await repositorioOrdenEstatus.CambiarEstatus(idOrden, idUsuario, 6);
            return RedirectToAction("Index", new { estatus });
        }

        [Authorize(Roles = "FV-STAFF-TALLER")]        
        public async Task<IActionResult> Cerrar(int idOrden, string idUsuario)
        {
            string idUsuarioTaller = User.FindFirstValue(ClaimTypes.NameIdentifier);


            await repositorioOrdenResponsable.ActualizarFechaReal(idOrden);
            await repositorioOrdenEstatus.CambiarEstatus(idOrden, idUsuarioTaller, 7);

            var orden = await repositorioOrdenUsuario.BuscarPorId(idOrden, idUsuario);
            var usuario = await repositorioUsuario.ObtenerUsuarioPorId(idUsuario);
            

            var titulo = $"Taller Kaizen Orden: {orden.Codigo}";
            var texto = $"La orden fue cerrada";
            await correoService.EnviarCorreo(usuario.Email, titulo, texto);


            return RedirectToAction("Index");
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Rechazar(OrdenResponsableView modelo)
        {
            if (!ModelState.IsValid) {return View(modelo); }

            if (modelo.ordenResponsable == null) {return View(modelo);}

            string idUsuarioTaller = User.FindFirstValue(ClaimTypes.NameIdentifier);


            if (await repositorioOrdenResponsable.Existe(modelo.ordenResponsable.IdOrden))
            {
                await repositorioOrdenResponsable.Actualizar(modelo.ordenResponsable);
            }
            else
            {
                await repositorioOrdenResponsable.Guardar(modelo.ordenResponsable, idUsuarioTaller);
            }

            repositorioOrdenEstatus.CambiarEstatus(modelo.ordenResponsable.IdOrden, idUsuarioTaller, 3);

            var usuario = await repositorioUsuario.ObtenerUsuarioPorId(modelo.ordenUsuarioViewPreview.IdUsuario);
            var titulo = $"Taller Kaizen Orden: {modelo.ordenUsuarioViewPreview.Codigo}";
            var texto = $"La orden fue rechazada: {modelo.ordenResponsable.Observaciones}";
            await correoService.EnviarCorreo(usuario.Email, titulo, texto);

            return RedirectToAction("Index", "OrdenAdmin");
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Editar(OrdenResponsableView modelo)
        {

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            if (modelo.ordenResponsable == null)
            {

                return View(modelo);
            }

            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            
            if (await repositorioOrdenResponsable.Existe(modelo.ordenResponsable.IdOrden))
            {
                await repositorioOrdenResponsable.Actualizar(modelo.ordenResponsable);
            }
            else
            {
                await repositorioOrdenResponsable.Guardar(modelo.ordenResponsable, idUsuario);
            }

            var usuario = await repositorioUsuario.ObtenerUsuarioPorId(modelo.ordenUsuarioViewPreview.IdUsuario);

            var titulo = $"Taller Kaizen Orden: {modelo.ordenUsuarioViewPreview.Codigo}";
            var texto = $"La orden fue aceptada";
            await correoService.EnviarCorreo(usuario.Email, titulo, texto);

            return RedirectToAction("Index", "OrdenAdmin");
        }

        public async Task<IEnumerable<OrdenAdminView>> ObtenerOrdenes(string idUsuario, FiltroOrden filtro)
        {
            var modelo = await repositorioOrdenUsuarioAdmin.ConsultarOrdenesPorNomina(idUsuario, filtro);

            return modelo;
        }


    }
}
