//******************** Controlador de Gestión de Roles (CRUD) ********************
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoldeMVC_Core.Models;
using System.Security.Claims;

namespace MoldeMVC_Core.Controllers
{
    //******************** Solo root (SuperAdmin) ve y modifica los roles ********************
    [Authorize(Roles = "SuperAdmin")]
    public class RolesController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<RolesController> _logger;

        //******************** Roles base: NO se pueden eliminar ********************
        private static readonly string[] RolesBase = { "SuperAdmin", "Administrador", "Proveedor", "Cliente" };
        //***************************************************************************

        //******************** De los roles base, SOLO Administrador se puede modificar ********************
        private static readonly string[] RolesNoEditables = { "SuperAdmin", "Proveedor", "Cliente" };
        //**************************************************************************************************

        //******************** Tablas del dashboard de accesos (switch on/off) ********************
        private static readonly string[] ModulosDashboard = { ModulosSistema.Clientes, ModulosSistema.Proveedores, ModulosSistema.Productos };
        private static readonly string[] Acciones = { AccionesPermiso.Ver, AccionesPermiso.Crear, AccionesPermiso.Actualizar, AccionesPermiso.Eliminar };
        //*****************************************************************************************

        public RolesController(RoleManager<IdentityRole> roleManager,
                               UserManager<IdentityUser> userManager,
                               ILogger<RolesController> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        private static bool EsRolBase(string? nombre) =>
            RolesBase.Contains(nombre, StringComparer.OrdinalIgnoreCase);

        private static bool EsNoEditable(string? nombre) =>
            RolesNoEditables.Contains(nombre, StringComparer.OrdinalIgnoreCase);

        // R: Lista de roles registrados en AspNetRoles
        public async Task<IActionResult> Index()
        {
            //******************** Cantidad de usuarios por rol (rolId -> cantidad) ********************
            var usuariosPorRol = new Dictionary<string, int>();
            //******************************************************************************************
            try
            {
                var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();

                foreach (var rol in roles)
                {
                    var usuarios = await _userManager.GetUsersInRoleAsync(rol.Name!);
                    usuariosPorRol[rol.Id] = usuarios.Count;
                }
                ViewBag.UsuariosPorRol = usuariosPorRol;

                return View(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los roles.");
                TempData["Error"] = "No se pudo cargar la lista de roles.";
                ViewBag.UsuariosPorRol = usuariosPorRol;
                return View(new List<IdentityRole>());
            }
        }

        // R: Detalle del rol (usuarios que lo tienen y sus permisos)
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            try
            {
                var usuarios = await _userManager.GetUsersInRoleAsync(role.Name!);
                ViewBag.Usuarios = usuarios.Select(u => u.UserName!).OrderBy(u => u).ToList();

                var claims = await _roleManager.GetClaimsAsync(role);
                ViewBag.Permisos = claims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();

                return View(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el detalle del rol {Id}.", id);
                TempData["Error"] = "No se pudo cargar el detalle del rol.";
                return RedirectToAction(nameof(Index));
            }
        }

        // C: Formulario para registrar un nuevo rol
        public IActionResult Create()
        {
            return View();
        }

        // C: Inserta un nuevo rol en la tabla AspNetRoles
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError("", "El nombre del rol es obligatorio.");
                return View();
            }

            try
            {
                roleName = roleName.Trim();

                if (await _roleManager.RoleExistsAsync(roleName))
                {
                    ModelState.AddModelError("", $"El rol '{roleName}' ya existe.");
                    return View();
                }

                var nuevoRol = new IdentityRole(roleName);
                var resultado = await _roleManager.CreateAsync(nuevoRol);
                if (!resultado.Succeeded)
                {
                    foreach (var error in resultado.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View();
                }

                //******************** Después de crear el rol se va directo a configurar sus accesos ********************
                TempData["Exito"] = $"Rol '{roleName}' creado correctamente. Ahora configure sus accesos.";
                return RedirectToAction(nameof(Edit), new { id = nuevoRol.Id });
                //********************************************************************************************************
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el rol {Rol}.", roleName);
                TempData["Error"] = "Ocurrió un error al crear el rol.";
                return RedirectToAction(nameof(Index));
            }
        }

        // U: Dashboard del CRUD (switch on/off) de CLIENTES, PROVEEDORES y PRODUCTOS
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            //******************** SuperAdmin, Proveedor y Cliente no se modifican ********************
            if (EsNoEditable(role.Name))
            {
                TempData["Error"] = $"El rol '{role.Name}' no se puede modificar.";
                return RedirectToAction(nameof(Index));
            }
            //*****************************************************************************************

            try
            {
                await CargarDashboard(role);
                return View(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los accesos del rol {Id}.", id);
                TempData["Error"] = "No se pudieron cargar los accesos del rol.";
                return RedirectToAction(nameof(Index));
            }
        }

        // U: Guarda el nombre (solo roles nuevos) y los switches de accesos
        // "permisos" recibe los switches en ON con el formato "Modulo.Accion"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string? roleName, string[]? permisos)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            if (EsNoEditable(role.Name))
            {
                TempData["Error"] = $"El rol '{role.Name}' no se puede modificar.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                //******************** Cambiar el nombre: solo los roles nuevos (Administrador no) ********************
                if (!EsRolBase(role.Name))
                {
                    if (string.IsNullOrWhiteSpace(roleName))
                    {
                        ModelState.AddModelError("", "El nombre del rol no puede quedar vacío.");
                        await CargarDashboard(role, permisos);
                        return View(role);
                    }

                    roleName = roleName.Trim();

                    if (EsRolBase(roleName))
                    {
                        ModelState.AddModelError("", $"No se puede usar el nombre '{roleName}'.");
                        await CargarDashboard(role, permisos);
                        return View(role);
                    }

                    var existente = await _roleManager.FindByNameAsync(roleName);
                    if (existente != null && existente.Id != role.Id)
                    {
                        ModelState.AddModelError("", $"Ya existe un rol llamado '{roleName}'.");
                        await CargarDashboard(role, permisos);
                        return View(role);
                    }

                    if (role.Name != roleName)
                    {
                        role.Name = roleName;
                        var resultado = await _roleManager.UpdateAsync(role);
                        if (!resultado.Succeeded)
                        {
                            foreach (var error in resultado.Errors)
                                ModelState.AddModelError("", error.Description);
                            await CargarDashboard(role, permisos);
                            return View(role);
                        }
                    }
                }
                //*****************************************************************************************************

                //******************** Guardar los switches (solo CLIENTES, PROVEEDORES y PRODUCTOS) ********************
                var validos = ModulosDashboard
                    .SelectMany(m => Acciones.Select(a => $"{m}.{a}"))
                    .ToHashSet();

                // Se quitan solo los permisos de estas 3 tablas (los demás, como Pedidos, se conservan)
                var claimsActuales = await _roleManager.GetClaimsAsync(role);
                foreach (var claim in claimsActuales.Where(c => c.Type == "Permission" && validos.Contains(c.Value)))
                {
                    await _roleManager.RemoveClaimAsync(role, claim);
                }

                // Se agregan los switches que quedaron en ON
                foreach (var permiso in (permisos ?? Array.Empty<string>()).Distinct().Where(p => validos.Contains(p)))
                {
                    await _roleManager.AddClaimAsync(role, new Claim("Permission", permiso));
                }
                //********************************************************************************************************

                TempData["Exito"] = $"Rol '{role.Name}' actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el rol {Id}.", id);
                TempData["Error"] = "Ocurrió un error al actualizar el rol.";
                return RedirectToAction(nameof(Index));
            }
        }

        // D: Elimina el rol seleccionado (solo roles nuevos y sin usuarios)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null) return RedirectToAction(nameof(Index));

                //******************** SuperAdmin, Administrador, Proveedor y Cliente NO se eliminan ********************
                if (EsRolBase(role.Name))
                {
                    TempData["Error"] = $"El rol '{role.Name}' es del sistema y no se puede eliminar.";
                    return RedirectToAction(nameof(Index));
                }
                //*******************************************************************************************************

                // Verifica si hay usuarios con este rol antes de eliminarlo
                var usuariosConRol = await _userManager.GetUsersInRoleAsync(role.Name!);
                if (usuariosConRol.Any())
                {
                    TempData["Error"] = $"No se puede eliminar el rol '{role.Name}' porque tiene {usuariosConRol.Count} usuario(s) asignado(s).";
                    return RedirectToAction(nameof(Index));
                }

                await _roleManager.DeleteAsync(role);
                TempData["Exito"] = $"Rol '{role.Name}' eliminado correctamente.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el rol {Id}.", id);
                TempData["Error"] = "Ocurrió un error al eliminar el rol.";
            }
            return RedirectToAction(nameof(Index));
        }

        //******************** Datos para dibujar el dashboard de switches ********************
        private async Task CargarDashboard(IdentityRole role, string[]? seleccionados = null)
        {
            ViewBag.Modulos = ModulosDashboard.ToList();
            ViewBag.Acciones = Acciones.ToList();
            ViewBag.PuedeRenombrar = !EsRolBase(role.Name);

            if (seleccionados != null)
            {
                // Si hubo un error se mantienen los switches que el usuario había marcado
                ViewBag.PermisosActivos = seleccionados.ToList();
            }
            else
            {
                var claims = await _roleManager.GetClaimsAsync(role);
                ViewBag.PermisosActivos = claims.Where(c => c.Type == "Permission").Select(c => c.Value).ToList();
            }
        }
        //*************************************************************************************
    }
}
//*************************************************************************
