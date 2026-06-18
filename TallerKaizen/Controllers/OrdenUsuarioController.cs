using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection;
using System.Security.Claims;
using TallerKaizen.Filtros;
using TallerKaizen.Models;
using TallerKaizen.Servicios;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TallerKaizen.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

    public class OrdenUsuarioController : Controller
    {
        private readonly IRepositorioArea repositorioArea;
        private readonly IRepositorioTipoRequerimiento repositorioTipoRequerimiento;
        private readonly IRepositorioOrdenUsuario repositorioOrdenUsuario;
        private readonly IRepositorioDepartamento repositorioDepartamento;
        private readonly IRepositorioImagen repositorioImagen;
        private readonly IRepositorioOrdenResponsable repositorioOrdenResponsable;
        private readonly IRepositorioOrdenEstatus repositorioOrdenEstatus;
        private readonly IRepositorioUsuario repositorioUsuario;
        private readonly ICorreoService correoService;

        public OrdenUsuarioController(IRepositorioArea repositorioLinea, IRepositorioTipoRequerimiento repositorioTipoRequerimiento,
            IRepositorioOrdenUsuario repositorioOrdenUsuario, IRepositorioDepartamento repositorioDepartamento, 
            IRepositorioImagen repositorioImagen, IRepositorioOrdenResponsable repositorioOrdenResponsable,
            IRepositorioOrdenEstatus repositorioOrdenEstatus, IRepositorioUsuario repositorioUsuario,
            ICorreoService correoService)
        {
            this.repositorioArea = repositorioLinea;
            this.repositorioTipoRequerimiento = repositorioTipoRequerimiento;
            this.repositorioOrdenUsuario = repositorioOrdenUsuario;
            this.repositorioDepartamento = repositorioDepartamento;
            this.repositorioImagen = repositorioImagen;
            this.repositorioOrdenResponsable = repositorioOrdenResponsable;
            this.repositorioOrdenEstatus = repositorioOrdenEstatus;
            this.repositorioUsuario = repositorioUsuario;
            this.correoService = correoService;
        }

        [Authorize(Roles = "FV-USUARIO-TALLER")]
        public async Task<IActionResult> Index()
        {

            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ordenUsuario = new OrdenUsuarioIndexView()
            {
                Ordenes = await repositorioOrdenUsuario.BuscarPorId(idUsuario, null)
            };

            return View(ordenUsuario);
        }


        [HttpPost]
        [Authorize(Roles = "FV-USUARIO-TALLER")]
        public async Task<IActionResult> Index([FromBody] OrdenUsuarioIndexView ordenV)
        {
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ordenV == null)
            {
                ordenV = new OrdenUsuarioIndexView();
            }
            ordenV.Ordenes = await repositorioOrdenUsuario.BuscarPorId(idUsuario, ordenV.Filtro);
            IEnumerable<OrdenUsuarioView> ordenes = ordenV.Ordenes;
            return Json(ordenes);
        }


        [Authorize(Roles = "FV-USUARIO-TALLER")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new OrdenUsuarioView();
            modelo.Nivel1 = await ObtenerNivel1();
            modelo.TipoRequerimiento = await ObtenerRequerimientos();
            modelo.AreasTaller = await ObtenerAreasTaller();
            modelo.FechaRequerida = DateTime.Today;
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var departamentos = await ObtenerDepartamentosPorNomina(idUsuario);
            modelo.Departamentos = departamentos;
            return View(modelo);
        }

        public async Task<IEnumerable<OrdenUsuarioView>> ObtenerOrdenes(FiltroOrden filtro, string idUsuario)
        {
            var listaOrdenUsuario = await repositorioOrdenUsuario.BuscarPorId(idUsuario, filtro);
            var ordenes = listaOrdenUsuario
            .GroupBy(o => o.IdOrden)
            .Select(g => new OrdenUsuarioView
            {
                Codigo = g.First().Codigo,
                IdOrden = g.First().IdOrden,
                Titulo = g.First().Titulo,
                FechaAlta = g.First().FechaAlta,
                FechaRequerida = g.First().FechaRequerida,
                Estatus = g.First().Estatus,
                Nivel3S = string.Join(", ", g.Select(x => x.Nivel3S))
            })
            .ToList();

            return ordenes;
        }

        [Authorize(Roles = "FV-USUARIO-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Crear(OrdenUsuarioView modelo)
        {
            modelo.IdUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var areasTaller = await repositorioDepartamento.ObtenerDepartamentosTaller();
            string? nomenclatura = areasTaller
            .FirstOrDefault(d => d.Id == modelo.IdAreaTaller)
            ?.Nomenclatura;

            bool validacion = true;

            if (!ModelState.IsValid)
            {
                validacion = false;
            }           

            else if (string.IsNullOrWhiteSpace(nomenclatura))
            {
                validacion = false;
                ModelState.AddModelError("", "Selecciona un area del taller.");
            }

            if (!validacion)
            {
                modelo.Departamentos = await ObtenerDepartamentosPorNomina(modelo.IdUsuario);
                modelo.AreasTaller = await ObtenerAreasTaller();
                modelo.Nivel1 = await ObtenerNivel1();
                modelo.Nivel2 = await ObtenerNivel2(modelo.IdNivel1);
                modelo.Nivel3 = await ObtenerNivel3(modelo.IdNivel2);
                modelo.TipoRequerimiento = await ObtenerRequerimientos();
                List<Area> listaAreas = new List<Area>();
                foreach(var item in modelo.Areas)
                {
                    var area = await repositorioArea.ObtenerAreaPorId(item);
                    listaAreas.Add(area);
                }
                modelo.AreasGuardadas = listaAreas;
                return View(modelo);
            }
            modelo.Nomenclatura = nomenclatura;
            int idOrden;  
            idOrden = await repositorioOrdenUsuario.Crear(modelo);      

            var ordenTemp = await repositorioOrdenUsuario.BuscarPorId(idOrden, modelo.IdUsuario);
            var usuario = await repositorioUsuario.ObtenerAdminTaller();

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "FV-USUARIO-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Editar(OrdenUsuarioView modelo)
       {
            modelo.IdUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var areasTaller = await repositorioDepartamento.ObtenerDepartamentosTaller();
            string? nomenclatura = areasTaller
            .FirstOrDefault(d => d.Id == modelo.IdAreaTaller)
            ?.Nomenclatura;

            bool validacion = true;

            if (!ModelState.IsValid)
            {
                validacion = false;
            }

            else if (string.IsNullOrWhiteSpace(nomenclatura))
            {
                validacion = false;
                ModelState.AddModelError("", "Selecciona un area del taller.");
            }


            if (!validacion)
            {
                modelo.Departamentos = await ObtenerDepartamentosPorNomina(modelo.IdUsuario);
                modelo.AreasTaller = await ObtenerAreasTaller();
                modelo.Nivel1 = await ObtenerNivel1();
                modelo.Nivel2 = await ObtenerNivel2(modelo.IdNivel1);
                modelo.Nivel3 = await ObtenerNivel3(modelo.IdNivel2);
                modelo.TipoRequerimiento = await ObtenerRequerimientos();
                List<Area> listaAreas = new List<Area>();
                foreach (var item in modelo.Areas)
                {
                    var area = await repositorioArea.ObtenerAreaPorId(item);
                    listaAreas.Add(area);
                }
                modelo.AreasGuardadas = listaAreas;
                return View(modelo);
            }

            modelo.Nomenclatura = nomenclatura;

            await repositorioOrdenUsuario.Actualizar(modelo);
            await Task.Delay(300);
            return RedirectToAction("Index");
        }


        [Authorize(Roles = "FV-USUARIO-TALLER")]
        public async Task<IActionResult> Cancelar()
        {
            return RedirectToAction("Index");
        }


        [Authorize(Roles = "FV-USUARIO-TALLER")]
        public async Task<IActionResult> Editar(int idOrden)
        {

            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var modelo = await repositorioOrdenUsuario.BuscarPorId(idOrden, idUsuario);
            if (modelo == null)
            {
                return RedirectToAction("Index");

            }

            var estatus = await repositorioOrdenEstatus.ObtenerEstatus(idOrden);
            if (estatus > 1)
            {
                TempData["Error"] = "No se puede modificar la orden, ya fue revisada por el taller";
                return RedirectToAction("Index");
            }

            var areasTaller = await repositorioDepartamento.ObtenerDepartamentosTaller();
            string? nomenclatura = areasTaller
            .FirstOrDefault(d => d.Id == modelo.IdAreaTaller)
            ?.Nomenclatura;

            var departamentos = await ObtenerDepartamentosPorNomina(idUsuario);
            modelo.Departamentos = departamentos;

            modelo.AreasTaller = await ObtenerAreasTaller();
            modelo.Nivel1 = await ObtenerNivel1();
            modelo.Nivel2 = await ObtenerNivel2(modelo.IdNivel1);
            modelo.Nivel3 = await ObtenerNivel3(modelo.IdNivel2);            

            modelo.TipoRequerimiento = (await ObtenerRequerimientos())
                .Select(x =>
                {
                    x.Selected = x.Value == modelo.IdTipoRequerimiento.ToString();
                    return x;
                });

            modelo.Titulo = modelo.Titulo;
            modelo.Nomenclatura = nomenclatura;
            modelo.Descripcion = modelo.Descripcion;
            modelo.Motivo = modelo.Motivo;
            modelo.IdTipoRequerimiento = modelo.IdTipoRequerimiento;

            modelo.FechaRequerida = modelo.FechaRequerida;
            modelo.AreasGuardadas = await repositorioArea.ObtenerAreasPorOrden(idOrden, idUsuario);
            modelo.Imagenes = (await repositorioImagen.BuscarPorOrden(idOrden, idUsuario)).ToList();
            return View(modelo);
        }


        [Authorize(Roles = "FV-USUARIO-TALLER")]
        [HttpGet]
        public async Task<IActionResult> Eliminar(int idOrden)
        {
            string idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var respuesta = await repositorioOrdenResponsable.Existe(idOrden);

            if (respuesta)
            {
                ModelState.AddModelError(string.Empty, "No se pudo eliminar la orden seleccionada, ya fue revisada por el taller");                

                var ordenUsuario = new OrdenUsuarioIndexView()
                {
                    Ordenes = await repositorioOrdenUsuario.BuscarPorId(idUsuario, null)
                };
                return View("Index", ordenUsuario);
            }
        
            var usuario = await repositorioOrdenUsuario.BuscarPorId(idOrden, idUsuario);
            
            if (usuario == null)
            {
                return RedirectToAction("Index");
            }
            await repositorioOrdenUsuario.Eliminar(usuario.IdOrden);
            return RedirectToAction("Index");
        }


        public async Task<IEnumerable<SelectListItem>> ObtenerDepartamentosPorNomina(string idUsuario)
        {
            var departamentos = await repositorioDepartamento.ObtenerDepartamentosPorIdUsuario(idUsuario);
            var lista = departamentos
                .Select(x => new SelectListItem(x.SubNombre, x.Id.ToString()))
                .ToList();

            lista.Insert(0, new SelectListItem
            {
                Text = "Seleccionar",
                Value = ""
            });

            return lista;
        }

        public async Task<IActionResult> ObtenerUsuario([FromBody] string userName)
        {

            var usuario = await repositorioUsuario.ObtenerUsuarioPorNombre(userName);

            return Json(usuario);
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerNivel1()
        {
            var procesos = await repositorioArea.BuscarNivel1();
            var lista = procesos
                .Select(x => new SelectListItem(x.Nivel1, x.Nivel1))
                .ToList();

            lista.Insert(0, new SelectListItem
            {
                Text = "Seleccionar",
                Value = ""
            });

            return lista;

        }

        public async Task<IEnumerable<SelectListItem>> ObtenerNivel2([FromBody] string nivel1)
        {
            var procesos = await repositorioArea.BuscarNivel2(nivel1);
            var lista = procesos
                .GroupBy(x => x.Nivel2)
                .Select(g => g.First())
                .Select(x => new SelectListItem(x.Nivel2, x.Nivel2))
                .ToList();

            lista.Insert(0, new SelectListItem
            {
                Text = "Seleccionar",
                Value = "" 
            });

            return lista;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerNivel3([FromBody] string nivel2)
        {
            var procesos = await repositorioArea.BuscarNivel3(nivel2);
            var lista = procesos
                .GroupBy(x => x.Nivel3)
                .Select(g => g.First())
                .Select(x => new SelectListItem(x.Nivel3, x.Id.ToString()))
                .ToList();

            lista.Insert(0, new SelectListItem
            {
                Text = "Seleccionar",
                Value = ""
            });

            return lista;
        }

        public async Task<IEnumerable<SelectListItem>> ObtenerRequerimientos()
        {
            var requerimientos = await repositorioTipoRequerimiento.BuscarRequerimientos();
            return requerimientos
                .Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));

        }

        public async Task<IEnumerable<SelectListItem>> ObtenerAreasTaller()
        {
            var areasTaller = await repositorioDepartamento.ObtenerDepartamentosTaller();
            return areasTaller
                .Select(x => new SelectListItem(x.SubNombre, x.Id.ToString()));

        }

    }
}
