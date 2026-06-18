using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ClientModel.Primitives;
using System.Security.Claims;
using TallerKaizen.Filtros;
using TallerKaizen.Models;
using TallerKaizen.Servicios;
using static System.Runtime.InteropServices.JavaScript.JSType;
using ClosedXML.Excel;

namespace TallerKaizen.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

    public class OrdenAdminController : Controller
    {
        private readonly IRepositorioOrdenUsuarioAdmin repositorioOrdenUsuarioAdmin;
        private readonly IRepositorioUsuario repositorioUsuario;
        private readonly IRepositorioOrdenAsignar repositorioOrdenAsignar;
        private readonly IRepositorioOrdenResponsable repositorioOrdenResponsable;
        private readonly IRepositorioOrdenUsuario repositorioOrdenUsuario;
        private readonly IRepositorioArea repositorioArea;
        private readonly IRepositorioImagen repositorioImagen;
        private readonly IRepositorioOrdenEstatus repositorioOrdenEstatus;
        private readonly IRepositorioDepartamento repositorioDepartamento;
        private readonly IRepositorioTipoRequerimiento repositorioTipoRequerimiento;

        public OrdenAdminController(IRepositorioOrdenUsuarioAdmin repositorioOrdenUsuarioAdmin, 
            IRepositorioUsuario repositorio, 
            IRepositorioOrdenAsignar repositorioOrdenAsignar,
            IRepositorioOrdenResponsable repositorioOrdenResponsable,
            IRepositorioOrdenUsuario respositorioOrdenUsuario,
            IRepositorioArea repositorioArea,
            IRepositorioImagen repositorioImagen,
            IRepositorioOrdenEstatus repositorioOrdenEstatus,
            IRepositorioDepartamento repositorioDepartamento,
            IRepositorioTipoRequerimiento repositorioTipoRequerimiento)
        {
            this.repositorioOrdenUsuarioAdmin = repositorioOrdenUsuarioAdmin;
            this.repositorioUsuario = repositorio;
            this.repositorioOrdenAsignar = repositorioOrdenAsignar;
            this.repositorioOrdenResponsable = repositorioOrdenResponsable;
            this.repositorioOrdenUsuario = respositorioOrdenUsuario;
            this.repositorioArea = repositorioArea;
            this.repositorioImagen = repositorioImagen;
            this.repositorioOrdenEstatus = repositorioOrdenEstatus;
            this.repositorioDepartamento = repositorioDepartamento;
            this.repositorioTipoRequerimiento = repositorioTipoRequerimiento;
        }




        [HttpGet]
        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Index()
        {
            var modelo = new OrdenAdminIndexView
            {
                Ordenes = await ObtenerOrdenes(null)
            };
            return View(modelo);
        }



        [HttpPost]

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Index([FromBody] OrdenAdminIndexView ordenV)
        {
            
            if(ordenV == null)
            {
                ordenV = new OrdenAdminIndexView();
            }


            ordenV.Ordenes =await ObtenerOrdenes(ordenV.Filtro);

            IEnumerable<OrdenAdminView> ordenes = ordenV.Ordenes;

            return Json(ordenes);
        }

        [HttpGet]
        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Asignar(int idOrden, string codigo)
        {
            var orden = await repositorioOrdenResponsable.Existe(idOrden);
            
            if(!orden)
            {
                return RedirectToAction("Index","OrdenAdmin");
            }

            var estatus = await repositorioOrdenEstatus.ObtenerEstatus(idOrden);

            if (estatus == 3)
            {               
                return RedirectToAction("Index", "OrdenAdmin");              

            }

            var usuariosTaller = await repositorioUsuario.ObtenerUsuariosTaller();
            OrdenAsignarView modelo = new OrdenAsignarView();
            modelo.UsuariosTaller = usuariosTaller;
            foreach(var usuario in modelo.UsuariosTaller)
            {
                usuario.OrdenAsignada = await (repositorioOrdenAsignar.Existe(idOrden, usuario.Id));
            }

            modelo.IdOrden = idOrden;
            modelo.Codigo= codigo;
            return View(modelo);
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IEnumerable<OrdenAdminView>> ObtenerOrdenes(FiltroOrden filtro)
        {
            var modelo = await repositorioOrdenUsuarioAdmin.ConsultarOrdenes(filtro);          

            return modelo;
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Liberar(int idOrden, string idUsuario)
        {

            await repositorioOrdenAsignar.Eliminar(idOrden, idUsuario);
            return RedirectToAction("Asignar");
        }

        [HttpPost]
        public async Task<IActionResult> AsignarResponsable(int idOrden, string idUsuario)
        {

            if (await repositorioOrdenAsignar.Existe(idOrden, idUsuario))
            {

                await repositorioOrdenAsignar.Actualizar(idOrden,idUsuario);
            }
            else
            {
                await repositorioOrdenAsignar.Crear(idOrden, idUsuario);
            }
            return RedirectToAction("Asignar");
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> CrearOrden()
        {
            var modelo = new OrdenUsuarioView();
            modelo.Nivel1 = await ObtenerNivel1();
            modelo.TipoRequerimiento = await ObtenerRequerimientos();
            modelo.AreasTaller = await ObtenerAreasTaller();
            modelo.FechaRequerida = DateTime.Today;

            return View(modelo);
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        public async Task<IActionResult> Reporte()
        {
            var fechas = new FechasRequest
            {
                FechaInicio = DateTime.Today,
                FechaFin = DateTime.Today
            };

            var datos = await repositorioOrdenUsuarioAdmin.ConsultarReporte(fechas.FechaInicio, fechas.FechaFin);
           
            var modelo = new ReporteViewModel
            {
                Fechas = fechas,
                Datos = datos
            };

            return View(modelo);
        }


        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> Reporte(ReporteViewModel modelo)
        {
            modelo.Fechas.FechaFin = modelo.Fechas.FechaFin.Date.Add(new TimeSpan(23, 59, 59));
            var datos = await repositorioOrdenUsuarioAdmin.ConsultarReporte(modelo.Fechas.FechaInicio, modelo.Fechas.FechaFin);
            var modeloE = new ReporteViewModel
            {
                Fechas = modelo.Fechas,
                Datos = datos
            };
            return View(modeloE);
        }

        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> ExportarExcel(ReporteViewModel vm)
        {
            var datos = await repositorioOrdenUsuarioAdmin.ConsultarReporte(vm.Fechas.FechaInicio, vm.Fechas.FechaFin);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Reporte");

            ws.Cell(1, 1).Value = "Orden";
            ws.Cell(1, 2).Value = "Titulo";
            ws.Cell(1, 3).Value = "Departamento";
            ws.Cell(1, 4).Value = "Area";
            ws.Cell(1, 5).Value = "FechaSolicitud";
            ws.Cell(1, 6).Value = "FechaInicioActividad";
            ws.Cell(1, 7).Value = "FechaFinActividad";
            ws.Cell(1, 8).Value = "Estatus";
            ws.Cell(1, 9).Value = "NivelEstatus";
            ws.Cell(1, 10).Value = "FechaCambio";
            ws.Cell(1, 11).Value = "Seguridad";
            ws.Cell(1, 12).Value = "Calidad";
            ws.Cell(1, 13).Value = "Entrega";
            ws.Cell(1, 14).Value = "Costo";
            ws.Cell(1, 15).Value = "Prioridad";
            ws.Cell(1, 16).Value = "Solicitante";
            ws.Cell(1, 17).Value = "Responsable";
            ws.Cell(1, 18).Value = "HorasHombre";
            ws.Cell(1, 19).Value = "HorasTrabajo";
            ws.Cell(1, 20).Value = "CostoFabricacion";
            ws.Cell(1, 21).Value = "CostoProveedor";

            int fila = 2;

            foreach (var item in datos)
            {
                ws.Cell(fila, 1).Value = item.Codigo;
                ws.Cell(fila, 2).Value = item.Titulo;
                ws.Cell(fila, 3).Value = item.Departamento;
                ws.Cell(fila, 4).Value = item.Area;
                ws.Cell(fila, 5).Value = item.FechaSolicitud;
                ws.Cell(fila, 6).Value = item.FechaInicioActividad.Year > 1900 ? item.FechaInicioActividad : "";
                ws.Cell(fila, 7).Value = item.FechaFinActividad.Year > 1900 ? item.FechaFinActividad : "";
                ws.Cell(fila, 8).Value = item.Estatus;
                ws.Cell(fila, 9).Value = item.NivelEstatus;
                ws.Cell(fila, 10).Value = item.FechaCambio;
                ws.Cell(fila, 11).Value = item.Seguridad;
                ws.Cell(fila, 12).Value = item.Calidad;
                ws.Cell(fila, 13).Value = item.Entrega;
                ws.Cell(fila, 14).Value = item.Costo;
                ws.Cell(fila, 15).Value = item.Prioridad;
                ws.Cell(fila, 16).Value = item.Solicitante;
                ws.Cell(fila, 17).Value = item.Responsable;
                ws.Cell(fila, 18).Value = item.HorasHombre;
                ws.Cell(fila, 19).Value = item.HorasTrabajo;
                ws.Cell(fila, 20).Value = Math.Round(item.CostoFabricacion, 2);
                ws.Cell(fila, 21).Value = Math.Round(item.CostoProveedor, 2);

                fila++;
            }
            
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ReporteOrdenes.xlsx"
            );
        }



        [Authorize(Roles = "FV-SV-TALLER")]
        [HttpPost]
        public async Task<IActionResult> CrearOrden(OrdenUsuarioView modelo)
        {

            var idUsuario = await repositorioUsuario.ObtenerId(modelo.UserName);
            bool validacion = true;

            if (idUsuario == null)
            {
                validacion = false;
                ModelState.AddModelError("", "Usuario no encontrado");
            }

            var areasTaller = await repositorioDepartamento.ObtenerDepartamentosTaller();
            string? nomenclatura = areasTaller
            .FirstOrDefault(d => d.Id == modelo.IdAreaTaller)
            ?.Nomenclatura;

 

            if (!ModelState.IsValid)
            {
                validacion = false;
            }

            else if (string.IsNullOrWhiteSpace(nomenclatura))
            {
                validacion = false;
                ModelState.AddModelError("", "Selecciona un area del taller.");
            }

            modelo.Nomenclatura = nomenclatura;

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

            int idOrden;
            idOrden = await repositorioOrdenUsuario.Crear(modelo);
            var ordenTemp = await repositorioOrdenUsuario.BuscarPorId(idOrden, modelo.IdUsuario);
            var usuario = await repositorioUsuario.ObtenerAdminTaller(); //para enviar correo al admin del taller si se requiere

            return RedirectToAction("Index");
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

        public async Task<IEnumerable<SelectListItem>> ObtenerDepartamentosPorNomina(string nomina)
        {
            var departamentos = await repositorioDepartamento.ObtenerDepartamentosPorIdUsuario(nomina);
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

    }
}
