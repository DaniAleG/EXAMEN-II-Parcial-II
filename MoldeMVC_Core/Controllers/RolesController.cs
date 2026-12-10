//******************** Controlador de Gestión de Roles (CRUD) ********************
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MoldeMVC_Core.Controllers
{
    //******************** Solo root (SuperAdmin) ve y modifica los roles ********************
    [Authorize(Roles = "SuperAdmin")]
    public class RolesController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<RolesController> _logger;

        // Roles base del sistema: no se pueden renombrar ni eliminar
        private static readonly string[] RolesProtegidos = { "SuperAdmin", "Administrador" };

        public RolesController(RoleManager<IdentityRole> roleManager,
                               UserManager<IdentityUser> userManager,
                               ILogger<RolesController> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        private static bool EsRolProtegido(string? nombre) =>
            RolesProtegidos.Contains(nombre, StringComparer.OrdinalIgnoreCase);

        // R: Lista de roles registrados en AspNetRoles
        public async Task<IActionResult> Index()
        {
            //******************** Cantidad de usuarios por rol (rolId -> cantidad) ********************
            var usuariosPorRol = new Dictionary<string, int>();
            //******************************************************************************************
            try
            {
                var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();

                //******************** Se cuenta cuántos usuarios tiene cada rol ********************
                foreach (var rol in roles)
                {
                    var usuarios = await _userManager.GetUsersInRoleAsync(rol.Name!);
                    usuariosPorRol[rol.Id] = usuarios.Count;
                }
                ViewBag.UsuariosPorRol = usuariosPorRol;
                //***********************************************************************************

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
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Create()
        {
            return View();
        }

        // C: Inserta un nuevo rol en la tabla AspNetRoles
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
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

                var resultado = await _roleManager.CreateAsync(new IdentityRole(roleName));
                if (!resultado.Succeeded)
                {
                    foreach (var error in resultado.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View();
                }

                TempData["Exito"] = $"Rol '{roleName}' creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el rol {Rol}.", roleName);
                TempData["Error"] = "Ocurrió un error al crear el rol.";
                return RedirectToAction(nameof(Index));
            }
        }

        // U: Formulario para editar el nombre del rol
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            if (EsRolProtegido(role.Name))
            {
                TempData["Error"] = $"El rol '{role.Name}' es del sistema y no se puede editar.";
                return RedirectToAction(nameof(Index));
            }
            return View(role);
        }

        // U: Actualiza el nombre del rol
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(string id, string roleName)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            if (EsRolProtegido(role.Name))
            {
                TempData["Error"] = $"El rol '{role.Name}' es del sistema y no se puede editar.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError("", "El nombre del rol no puede quedar vacío.");
                return View(role);
            }

            try
            {
                roleName = roleName.Trim();

                // Valida que no exista otro rol con el mismo nombre
                var existente = await _roleManager.FindByNameAsync(roleName);
                if (existente != null && existente.Id != role.Id)
                {
                    ModelState.AddModelError("", $"Ya existe un rol llamado '{roleName}'.");
                    return View(role);
                }

                role.Name = roleName;
                var resultado = await _roleManager.UpdateAsync(role);
                if (!resultado.Succeeded)
                {
                    foreach (var error in resultado.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(role);
                }

                TempData["Exito"] = "Rol actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el rol {Id}.", id);
                TempData["Error"] = "Ocurrió un error al actualizar el rol.";
                return RedirectToAction(nameof(Index));
            }
        }

        // D: Elimina el rol seleccionado de AspNetRoles
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null) return RedirectToAction(nameof(Index));

                if (EsRolProtegido(role.Name))
                {
                    TempData["Error"] = $"El rol '{role.Name}' es del sistema y no se puede eliminar.";
                    return RedirectToAction(nameof(Index));
                }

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
    }
}
//*************************************************************************
