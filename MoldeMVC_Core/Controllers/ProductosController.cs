using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MoldeMVC_Core.Data;
using MoldeMVC_Core.Models;
using MoldeMVC_Core.Utilitarios.Filters;

namespace MoldeMVC_Core.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly TiendaMvcNetCoreContext _context;
        private readonly ILogger<ProductosController> _logger;

        public ProductosController(TiendaMvcNetCoreContext context, ILogger<ProductosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Productos  (B.1: la vista solo muestra Nombre, Precio y Stock)
        [AutorizarPermiso("Productos", "Ver")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Productos.ToListAsync());
        }

        // GET: Productos/Details/5  (B.2: nombre, foto y nombre del proveedor)
        [AutorizarPermiso("Productos", "Ver")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.CodigoProveedorNavigation)
                .FirstOrDefaultAsync(m => m.ProductoId == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // GET: Productos/Create
        [AutorizarPermiso("Productos", "Crear")]
        public IActionResult Create()
        {
            // El combo muestra el nombre del proveedor y guarda su código
            ViewData["CodigoProveedor"] = new SelectList(_context.Proveedors, "CodigoProveedor", "NombreProveedor");
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Productos", "Crear")]
        public async Task<IActionResult> Create([Bind("ProductoId,NombreProducto,Descripcion,Precio,Imagen,Stock,CodigoProveedor")] Producto producto)
        {
            // La navegación no viene en el formulario
            ModelState.Remove("CodigoProveedorNavigation");

            //******************** Validaciones de entrada ********************
            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                ModelState.AddModelError("NombreProducto", "El nombre del producto es obligatorio.");
            }
            if (producto.Precio <= 0)
            {
                ModelState.AddModelError("Precio", "El precio debe ser mayor a 0.");
            }
            if (producto.Stock < 0)
            {
                ModelState.AddModelError("Stock", "El stock no puede ser negativo.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(producto);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Producto registrado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar el producto.");
                    ModelState.AddModelError("", "Ocurrió un error al guardar el producto.");
                }
            }
            ViewData["CodigoProveedor"] = new SelectList(_context.Proveedors, "CodigoProveedor", "NombreProveedor", producto.CodigoProveedor);
            return View(producto);
        }

        // GET: Productos/Edit/5
        [AutorizarPermiso("Productos", "Actualizar")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            ViewData["CodigoProveedor"] = new SelectList(_context.Proveedors, "CodigoProveedor", "NombreProveedor", producto.CodigoProveedor);
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Productos", "Actualizar")]
        public async Task<IActionResult> Edit(int id, [Bind("ProductoId,NombreProducto,Descripcion,Precio,Imagen,Stock,CodigoProveedor")] Producto producto)
        {
            if (id != producto.ProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("CodigoProveedorNavigation");

            //******************** Validaciones de entrada ********************
            if (string.IsNullOrWhiteSpace(producto.NombreProducto))
            {
                ModelState.AddModelError("NombreProducto", "El nombre del producto no puede quedar vacío.");
            }
            if (producto.Precio <= 0)
            {
                ModelState.AddModelError("Precio", "El precio debe ser mayor a 0.");
            }
            if (producto.Stock < 0)
            {
                ModelState.AddModelError("Stock", "El stock no puede ser negativo.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Producto actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(producto.ProductoId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar el producto {Id}.", producto.ProductoId);
                    TempData["Error"] = "Ocurrió un error al actualizar el producto.";
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CodigoProveedor"] = new SelectList(_context.Proveedors, "CodigoProveedor", "NombreProveedor", producto.CodigoProveedor);
            return View(producto);
        }

        // GET: Productos/Delete/5
        [AutorizarPermiso("Productos", "Eliminar")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos
                .Include(p => p.CodigoProveedorNavigation)
                .FirstOrDefaultAsync(m => m.ProductoId == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Productos", "Eliminar")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto != null)
                {
                    _context.Productos.Remove(producto);
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "Producto eliminado correctamente.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error al eliminar el producto {Id}.", id);
                TempData["Error"] = "No se puede eliminar el producto porque está en uno o más pedidos.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return _context.Productos.Any(e => e.ProductoId == id);
        }
    }
}
