using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace MoldeMVC_Core.Utilitarios.Services
{
    // Servicio para validar permisos activos consultando los claims de los roles
    public class ServicioPermisos
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ServicioPermisos(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Valida en tiempo real si el usuario autenticado tiene el permiso requerido
        public async Task<bool> TienePermisoAsync(ClaimsPrincipal user, string modulo, string accion)
        {
            if (user == null || user.Identity?.IsAuthenticated != true) return false;

            //******************** root ya NO tiene acceso a las tablas ********************
            // (el examen dice que SOLO admin hace el CRUD de Clientes, Proveedores y Productos)
            // SuperAdmin (root) cuenta con acceso irrestricto
            //if (user.IsInRole("SuperAdmin")) return true;
            //******************************************************************************

            var usuario = await _userManager.GetUserAsync(user);
            if (usuario == null) return false;

            var roles = await _userManager.GetRolesAsync(usuario);
            foreach (var rolNombre in roles)
            {
                var rol = await _roleManager.FindByNameAsync(rolNombre);
                if (rol != null)
                {
                    var claims = await _roleManager.GetClaimsAsync(rol);
                    if (claims.Any(c => c.Type == "Permission" && c.Value == $"{modulo}.{accion}"))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
