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
    public class PedidosItemsController : Controller
    {
        private readonly TiendaMvcNetCoreContext _context;
        private readonly ILogger<PedidosItemsController> _logger;

        public PedidosItemsController(TiendaMvcNetCoreContext context, ILogger<PedidosItemsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: PedidosItems
        [AutorizarPermiso("PedidosItems", "Ver")]
        public async Task<IActionResult> Index()
        {
            var items = _context.PedidosItems.Include(p => p.Pedido).Include(p => p.Producto);
            return View(await items.ToListAsync());
        }

        // GET: PedidosItems/Details/5
        [AutorizarPermiso("PedidosItems", "Ver")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedidosItem = await _context.PedidosItems
                .Include(p => p.Pedido)
                .Include(p => p.Producto)
                .FirstOrDefaultAsync(m => m.PedidoItemId == id);
            if (pedidosItem == null)
            {
                return NotFound();
            }

            return View(pedidosItem);
        }

        // GET: PedidosItems/Create
        [AutorizarPermiso("PedidosItems", "Crear")]
        public IActionResult Create()
        {
            ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId");
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "NombreProducto");
            return View();
        }

        // POST: PedidosItems/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("PedidosItems", "Crear")]
        public async Task<IActionResult> Create([Bind("PedidoItemId,PedidoId,ProductoId,Cantidad")] PedidosItem pedidosItem)
        {
            // Las navegaciones no vienen en el formulario
            ModelState.Remove("Pedido");
            ModelState.Remove("Producto");

            //******************** Validaciones de entrada ********************
            if (pedidosItem.Cantidad <= 0)
            {
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");
            }
            else
            {
                var producto = await _context.Productos.FindAsync(pedidosItem.ProductoId);
                if (producto != null && pedidosItem.Cantidad > producto.Stock)
                {
                    ModelState.AddModelError("Cantidad", $"Solo hay {producto.Stock} unidades en stock de '{producto.NombreProducto}'.");
                }
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(pedidosItem);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Item agregado al pedido correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar el item del pedido.");
                    ModelState.AddModelError("", "Ocurrió un error al guardar el item.");
                }
            }
            ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", pedidosItem.PedidoId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "NombreProducto", pedidosItem.ProductoId);
            return View(pedidosItem);
        }

        // GET: PedidosItems/Edit/5
        [AutorizarPermiso("PedidosItems", "Actualizar")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedidosItem = await _context.PedidosItems.FindAsync(id);
            if (pedidosItem == null)
            {
                return NotFound();
            }
            ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", pedidosItem.PedidoId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "NombreProducto", pedidosItem.ProductoId);
            return View(pedidosItem);
        }

        // POST: PedidosItems/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("PedidosItems", "Actualizar")]
        public async Task<IActionResult> Edit(int id, [Bind("PedidoItemId,PedidoId,ProductoId,Cantidad")] PedidosItem pedidosItem)
        {
            if (id != pedidosItem.PedidoItemId)
            {
                return NotFound();
            }

            ModelState.Remove("Pedido");
            ModelState.Remove("Producto");

            //******************** Validaciones de entrada ********************
            if (pedidosItem.Cantidad <= 0)
            {
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");
            }
            else
            {
                var producto = await _context.Productos.FindAsync(pedidosItem.ProductoId);
                if (producto != null && pedidosItem.Cantidad > producto.Stock)
                {
                    ModelState.AddModelError("Cantidad", $"Solo hay {producto.Stock} unidades en stock de '{producto.NombreProducto}'.");
                }
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pedidosItem);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Item actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PedidosItemExists(pedidosItem.PedidoItemId))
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
                    _logger.LogError(ex, "Error al actualizar el item {Id}.", pedidosItem.PedidoItemId);
                    TempData["Error"] = "Ocurrió un error al actualizar el item.";
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["PedidoId"] = new SelectList(_context.Pedidos, "PedidoId", "PedidoId", pedidosItem.PedidoId);
            ViewData["ProductoId"] = new SelectList(_context.Productos, "ProductoId", "NombreProducto", pedidosItem.ProductoId);
            return View(pedidosItem);
        }

        // GET: PedidosItems/Delete/5
        [AutorizarPermiso("PedidosItems", "Eliminar")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedidosItem = await _context.PedidosItems
                .Include(p => p.Pedido)
                .Include(p => p.Producto)
                .FirstOrDefaultAsync(m => m.PedidoItemId == id);
            if (pedidosItem == null)
            {
                return NotFound();
            }

            return View(pedidosItem);
        }

        // POST: PedidosItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("PedidosItems", "Eliminar")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var pedidosItem = await _context.PedidosItems.FindAsync(id);
                if (pedidosItem != null)
                {
                    _context.PedidosItems.Remove(pedidosItem);
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "Item eliminado correctamente.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el item {Id}.", id);
                TempData["Error"] = "Ocurrió un error al eliminar el item.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PedidosItemExists(int id)
        {
            return _context.PedidosItems.Any(e => e.PedidoItemId == id);
        }
    }
}
