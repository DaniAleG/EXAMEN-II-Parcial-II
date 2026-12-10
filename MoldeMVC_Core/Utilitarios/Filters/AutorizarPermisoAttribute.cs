//******************** Filtro de Autorización Personalizado por Permiso ********************
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MoldeMVC_Core.Utilitarios.Services;

namespace MoldeMVC_Core.Utilitarios.Filters
{
    // Atributo para proteger acciones según el permiso del módulo
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
    public class AutorizarPermisoAttribute : TypeFilterAttribute
    {
        public AutorizarPermisoAttribute(string modulo, string accion)
            : base(typeof(AutorizarPermisoFilter))
        {
            Arguments = new object[] { modulo, accion };
        }
    }

    // Filtro asíncrono que valida los permisos del usuario antes de ejecutar la acción
    public class AutorizarPermisoFilter : IAsyncAuthorizationFilter
    {
        private readonly string _modulo;
        private readonly string _accion;
        private readonly ServicioPermisos _servicioPermisos;

        public AutorizarPermisoFilter(string modulo, string accion, ServicioPermisos servicioPermisos)
        {
            _modulo = modulo;
            _accion = accion;
            _servicioPermisos = servicioPermisos;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var usuario = context.HttpContext.User;

            if (usuario == null || usuario.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult();
                return;
            }

            var tienePermiso = await _servicioPermisos.TienePermisoAsync(usuario, _modulo, _accion);
            if (!tienePermiso)
            {
                // Bloquea el acceso si no posee el permiso activo
                context.Result = new ForbidResult();
            }
        }
    }
}
//*****************************************************************************************
