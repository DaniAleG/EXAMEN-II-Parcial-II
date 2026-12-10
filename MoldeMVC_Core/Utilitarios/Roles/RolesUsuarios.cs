using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MoldeMVC_Core.Utilitarios.Roles
{
    public class RolesUsuarios
    {
        public static async Task InitializeRoles(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            //******************** A.1 Creación de roles mediante código ********************
            string[] roles = { "SuperAdmin", "Administrador", "Proveedor", "Cliente" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            //*******************************************************************************

            //******************** A.2 Creación de usuarios mediante código ********************
            var users = new[]
            {
                new { Username = "root",   Email = "root@hotmail.com",   Password = "123", Roles = new[] { "SuperAdmin" } },
                new { Username = "admin",  Email = "admin@hotmail.com",  Password = "123", Roles = new[] { "Administrador" } },
                new { Username = "agente", Email = "agente@hotmail.com", Password = "123", Roles = new[] { "Proveedor" } }
            };
            //**********************************************************************************

            foreach (var userInfo in users)
            {
                var user = await userManager.FindByNameAsync(userInfo.Username);
                if (user == null)
                {
                    // Solo se crea el usuario si no existe
                    user = new IdentityUser
                    {
                        UserName = userInfo.Username,
                        Email = userInfo.Email,
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(user, userInfo.Password);
                    if (!result.Succeeded) continue;
                }

                // Se garantiza que el usuario tenga el rol que le corresponde
                foreach (var role in userInfo.Roles)
                {
                    if (!await userManager.IsInRoleAsync(user, role))
                    {
                        await userManager.AddToRoleAsync(user, role);
                    }
                }
            }

            //******************** Usuarios del script que son clientes ********************
            // COMANDANTE y PLUTARCO ya vienen en el script y están ligados a la tabla Clientes
            string[] usuariosCliente = { "COMANDANTE", "PLUTARCO" };
            foreach (var nombre in usuariosCliente)
            {
                var userCliente = await userManager.FindByNameAsync(nombre);
                if (userCliente != null && !await userManager.IsInRoleAsync(userCliente, "Cliente"))
                {
                    await userManager.AddToRoleAsync(userCliente, "Cliente");
                }
            }
            //******************************************************************************

            //******************** A.3 Permisos predeterminados de cada rol ********************
            // SuperAdmin no necesita permisos: tiene acceso a todo (ServicioPermisos)
            await AsignarPermisosSiNoTiene(roleManager, "Administrador", new[]
            {
                "Clientes.Ver", "Clientes.Crear", "Clientes.Actualizar", "Clientes.Eliminar",
                "Productos.Ver", "Productos.Crear", "Productos.Actualizar", "Productos.Eliminar"
            });

            // El agente (Proveedor) SOLO manipula la tabla PROVEEDOR
            await AsignarPermisosSiNoTiene(roleManager, "Proveedor", new[]
            {
                "Proveedores.Ver", "Proveedores.Crear", "Proveedores.Actualizar", "Proveedores.Eliminar"
            });

            // El Cliente SOLO manipula Pedidos y PedidosItems, y puede listar Productos
            await AsignarPermisosSiNoTiene(roleManager, "Cliente", new[]
            {
                "Pedidos.Ver", "Pedidos.Crear", "Pedidos.Actualizar", "Pedidos.Eliminar",
                "PedidosItems.Ver", "PedidosItems.Crear", "PedidosItems.Actualizar", "PedidosItems.Eliminar",
                "Productos.Ver"
            });
            //**********************************************************************************
        }

        // Solo siembra los permisos si el rol aún no tiene ninguno,
        // así no se pisan los cambios hechos luego por root en la pantalla de permisos
        private static async Task AsignarPermisosSiNoTiene(RoleManager<IdentityRole> roleManager, string nombreRol, string[] permisos)
        {
            var rol = await roleManager.FindByNameAsync(nombreRol);
            if (rol == null) return;

            var claims = await roleManager.GetClaimsAsync(rol);
            if (claims.Any(c => c.Type == "Permission")) return;

            foreach (var permiso in permisos)
            {
                await roleManager.AddClaimAsync(rol, new Claim("Permission", permiso));
            }
        }
    }
}
