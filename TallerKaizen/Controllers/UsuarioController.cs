using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using System.Reflection;
using System.Security.Claims;
using TallerKaizen.Models;
using TallerKaizen.Servicios;

namespace TallerKaizen.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]

    public class UsuarioController : Controller
    {
        private readonly IRepositorioUsuario repositorioUsuario;
        private readonly IRepositorioDepartamento repositorioDepartamento;
        private readonly IRepositorioRol repositorioRol;
        private readonly IRepositorioOrdenUsuario repositorioOrdenUsuario;

        public UsuarioController(IRepositorioUsuario repositorioUsuario, IRepositorioDepartamento repositorioDepartamento,
            IRepositorioRol repositorioRol, IRepositorioOrdenUsuario repositorioOrdenUsuario)
        {
            this.repositorioUsuario = repositorioUsuario;
            this.repositorioDepartamento = repositorioDepartamento;
            this.repositorioRol = repositorioRol;
            this.repositorioOrdenUsuario = repositorioOrdenUsuario;
        }
        [Authorize(Roles = "FV-ADMIN")]
        public async Task<IActionResult> Index()
        {
            if (TempData["Error"] != null)
            {
                ModelState.AddModelError(string.Empty, TempData["Error"].ToString());
            }


            var usuarios = await repositorioUsuario.ObtenerUsuarios();
            
            var modelo = usuarios.Select(u => new UsuarioIndex
            {
                Id = u.Id,
                UserName = u.UserName,
                Correo = u.Email,
                Rol = u.Rol,
                Departamentos = u.Departamentos != null
                    ? string.Join(", ", u.Departamentos.Select(d => d.SubNombre))
                    : string.Empty,
            }).ToList();


            return View(modelo);
        }

        public async Task<IActionResult> Login(LoginView model)
        {

            if (string.IsNullOrWhiteSpace(model.UserName) || string.IsNullOrWhiteSpace(model.Password))
            {
                TempData["ErrorLogin"] = "Usuario y contraseña son obligatorios";
                return RedirectToAction("Index", "Home");
            }
            var usuario = await repositorioUsuario.ValidarUsuario(model.UserName);

            if (usuario == null)
            {
                var u1 = new Usuario();
                u1.UserName = model.UserName;
                TempData["ErrorLogin"] = ("Usuario no encontrado");
                return RedirectToAction("Index", "Home");
            }


            if(usuario.Rol == null)
            {
                var u1 = new Usuario();
                u1.UserName = model.UserName;
                TempData["ErrorLogin"] = ("Usuario no tiene rol asignado");
                return RedirectToAction("Index", "Home");
            }


            var hasher = new PasswordHasher<object>();     
            var resultado = hasher.VerifyHashedPassword(null, usuario.PasswordHash, model.Password);

            if (resultado != PasswordVerificationResult.Success)
            {
                var u1 = new Usuario();
                u1.UserName = model.UserName;
                TempData["ErrorLogin"] = ("Credenciales invalidas");
                return RedirectToAction("Index", "Home");
            }



            var claims = new List<Claim>
            {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id),
            new Claim(ClaimTypes.Name, usuario.UserName),
            new Claim(ClaimTypes.Role, usuario.Rol.ToUpperInvariant())
            };

            var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync("MyCookieAuth", claimsPrincipal);

            if (usuario.Rol.ToUpperInvariant() == "FV-SV-TALLER") 
            { 
                return RedirectToAction("Index", "OrdenAdmin"); 
            } 
            else if (usuario.Rol.ToUpperInvariant() == "FV-USUARIO-TALLER") 
            {
                return RedirectToAction("Index", "OrdenUsuario");
            }
            else if (usuario.Rol.ToUpperInvariant() == "FV-STAFF-TALLER")
            {
                return RedirectToAction("Index", "OrdenResponsable");
            }
            else if (usuario.Rol.ToUpperInvariant() == "FV-ADMIN")
            {
               return RedirectToAction("Index", "SAdmin");
            }
            else 
            {

                return RedirectToAction("Index", "Home");
            }
        }


        [Authorize(Roles = "FV-ADMIN")]
        public async Task<IActionResult> Editar(string idUsuario)
        {
            var modelo = new UsuarioView();
            var usuario = await repositorioUsuario.ObtenerUsuarioPorId(idUsuario);

            if (usuario == null) return RedirectToAction("Index", "Usuario");

            modelo.Usuario = new UsuarioForm
            {
                Id = usuario.Id,
                UserName = usuario.UserName,    
                Correo = usuario.Email,
                IdRol = usuario.IdRol,

            };

            modelo.DepartamentosGuardados = usuario.Departamentos;
            var departamentos = await repositorioDepartamento.ObtenerDepartamentos();
            modelo.Departamentos = departamentos.Select(d => new SelectListItem { Text = d.SubNombre, Value = d.Id.ToString() }).ToList();
            var roles = await repositorioRol.ObtenerRoles();
            modelo.Roles = roles.Select(d => new SelectListItem { Text = d.Nombre, Value = d.Id.ToString() }).ToList();

            return View(modelo);
        }


        [Authorize(Roles = "FV-ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Editar(UsuarioView modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario = new Usuario
            {
                Id= modelo.Usuario.Id,
                UserName = modelo.Usuario.UserName,
                Email = modelo.Usuario.Correo,
                IdRol = modelo.Usuario.IdRol,
                Departamentos = modelo.Usuario.Departamentos
                .Select(id => new Departamento { Id = id })
                .ToList()
            };

            if (!String.IsNullOrEmpty(modelo.Usuario.Password)) 
            {
                var hasher = new PasswordHasher<object>();
                var passwordHash = hasher.HashPassword(null, usuario.Password);
                usuario.Password = passwordHash;
            }


                await repositorioUsuario.Actualizar(usuario);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "FV-ADMIN")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new UsuarioView();


            var departamentos = await repositorioDepartamento.ObtenerDepartamentos();

            modelo.Departamentos = departamentos.Select(d => new SelectListItem { Text = d.SubNombre, Value = d.Id.ToString() }).ToList();

            var roles = await repositorioRol.ObtenerRoles();

            modelo.Roles = roles.Select(d => new SelectListItem { Text = d.Nombre, Value = d.Id.ToString() }).ToList();

            return View(modelo);
        }


        [Authorize(Roles = "FV-ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Crear(UsuarioView modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var usuario = new Usuario
            {
                UserName = modelo.Usuario.UserName,
                Password = modelo.Usuario.Password,
                Email = modelo.Usuario.Correo,
                IdRol = modelo.Usuario.IdRol,
                Departamentos = modelo.Usuario.Departamentos
                .Select(id => new Departamento { Id = id })
                .ToList()
            };

            var validacion = true;


            if (string.IsNullOrEmpty(usuario.Password))
            {
                validacion = false;
                ModelState.AddModelError(string.Empty, "Ingresa password");
            }
            else if (await repositorioUsuario.UsuarioExiste(usuario.UserName))
            {
                validacion = false;
                ModelState.AddModelError(string.Empty, "El usuario ya existe");

            }

            if (!validacion)
            {
                var departamentos = await repositorioDepartamento.ObtenerDepartamentos();
                modelo.Departamentos = departamentos.Select(d => new SelectListItem { Text = d.SubNombre, Value = d.Id.ToString() }).ToList();
                var roles = await repositorioRol.ObtenerRoles();
                modelo.Roles = roles.Select(d => new SelectListItem { Text = d.Nombre, Value = d.Id.ToString() }).ToList();
                return View(modelo);
            }
            else
            {
                Guid guid = Guid.NewGuid();             
                usuario.Id = guid.ToString();
                var hasher = new PasswordHasher<object>();
                usuario.Password = hasher.HashPassword(null, usuario.Password);                
                await repositorioUsuario.Crear(usuario);
                return RedirectToAction("Index");
            }

        }

        [Authorize(Roles = "FV-ADMIN")]
        public async Task<IActionResult> Eliminar(string idUsuario)
        {

            var respuesta = await repositorioOrdenUsuario.BuscarPorId(idUsuario, null);
            
            if (respuesta.Count() > 0)
            {
                TempData["Error"] = "No se pudo eliminar el usuario seleccionado, tiene ordenes creadas";
 
                return RedirectToAction("Index");
            }
            var respuesta2 = await repositorioUsuario.ValidarOrdenAsignada(idUsuario);
            if (respuesta2)
            {
                TempData["Error"] = "No se pudo eliminar el usuario seleccionado, tiene ordenes asignadas";
               
                return RedirectToAction("Index");
            }
            var respuesta3 = await repositorioUsuario.ValidarAdmin(idUsuario);
            if (respuesta3)
            {
                TempData["Error"] = "No se pudo eliminar el usuario seleccionado, es administrador";

                return RedirectToAction("Index");
            }

            await repositorioUsuario.Eliminar(idUsuario);

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Logout()
        {

            ModelState.Clear();
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Index", "Home");
        }



    }
}
