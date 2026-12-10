//******************** Catálogo de módulos y acciones para los permisos ********************
namespace MoldeMVC_Core.Models
{
    // Catálogo de módulos (tablas) del sistema para los cuales se configuran permisos
    public static class ModulosSistema
    {
        public const string Clientes = "Clientes";
        public const string Productos = "Productos";
        public const string Proveedores = "Proveedores";
        public const string Pedidos = "Pedidos";
        public const string PedidosItems = "PedidosItems";

        public static List<string> ObtenerTodos()
        {
            return new List<string> { Clientes, Productos, Proveedores, Pedidos, PedidosItems };
        }

        public static string ObtenerNombreMostrar(string modulo)
        {
            return modulo switch
            {
                Clientes => "Clientes",
                Productos => "Productos",
                Proveedores => "Proveedores",
                Pedidos => "Pedidos",
                PedidosItems => "Items de Pedidos",
                _ => modulo
            };
        }
    }

    // Acciones del CRUD que se controlan mediante claims
    public static class AccionesPermiso
    {
        public const string Crear = "Crear";
        public const string Ver = "Ver";
        public const string Actualizar = "Actualizar";
        public const string Eliminar = "Eliminar";
    }
}
