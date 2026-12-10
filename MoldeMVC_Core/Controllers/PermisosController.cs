//******************** Controlador de Gestión de Permisos por Rol ********************
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MoldeMVC_Core.Models;
using System.Security.Claims;

namespace MoldeMVC_Core.Controllers
{
    // Solo root (SuperAdmin) puede modificar los permisos de los roles
    [Authorize(Roles = "SuperAdmin")]
    public class PermisosController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<PermisosController> _logger;

        public PermisosController(RoleManager<IdentityRole> roleManager, ILogger<PermisosController> logger)
        {
            _roleManager = roleManager;
            _logger = logger;
        }

        // Carga la matriz de permisos ON/OFF leyendo los claims de AspNetRoleClaims
        public async Task<IActionResult> Index(string rolId)
        {
            if (string.IsNullOrEmpty(rolId))
            {
                return RedirectToAction("Index", "Roles");
            }

            var rol = await _roleManager.FindByIdAsync(rolId);
            if (rol == null) return NotFound();

            try
            {
                var claims = await _roleManager.GetClaimsAsync(rol);

                ViewBag.Modulos = ModulosSistema.ObtenerTodos();
                ViewBag.PermisosActivos = claims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();

                return View(rol);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los permisos del rol {Id}.", rolId);
                TempData["Error"] = "No se pudieron cargar los permisos del rol.";
                return RedirectToAction("Index", "Roles");
            }
        }

        // Guarda los permisos activos como claims en la tabla AspNetRoleClaims
        // "permisos" recibe los switches marcados con el formato "Modulo.Accion"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Guardar(string rolId, string[] permisos)
        {
            var rol = await _roleManager.FindByIdAsync(rolId);
            if (rol == null) return NotFound();

            try
            {
                // Solo se aceptan combinaciones reales Modulo.Accion
                var acciones = new[] { AccionesPermiso.Ver, AccionesPermiso.Crear, AccionesPermiso.Actualizar, AccionesPermiso.Eliminar };
                var validos = ModulosSistema.ObtenerTodos()
                    .SelectMany(m => acciones.Select(a => $"{m}.{a}"))
                    .ToHashSet();

                // Elimina los claims previos para evitar duplicados
                var claimsActuales = await _roleManager.GetClaimsAsync(rol);
                foreach (var claim in claimsActuales.Where(c => c.Type == "Permission"))
                {
                    await _roleManager.RemoveClaimAsync(rol, claim);
                }

                // Inserta únicamente los permisos que quedaron en ON
                foreach (var permiso in (permisos ?? Array.Empty<string>()).Distinct().Where(p => validos.Contains(p)))
                {
                    await _roleManager.AddClaimAsync(rol, new Claim("Permission", permiso));
                }

                TempData["Exito"] = $"Permisos del rol '{rol.Name}' guardados correctamente.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar los permisos del rol {Id}.", rolId);
                TempData["Error"] = "Ocurrió un error al guardar los permisos.";
            }

            return RedirectToAction("Index", "Roles");
        }
    }
}
//*************************************************************************************
