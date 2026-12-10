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
    public class PedidosController : Controller
    {
        private readonly TiendaMvcNetCoreContext _context;
        private readonly ILogger<PedidosController> _logger;

        public PedidosController(TiendaMvcNetCoreContext context, ILogger<PedidosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Pedidos
        [AutorizarPermiso("Pedidos", "Ver")]
        public async Task<IActionResult> Index()
        {
            var pedidos = _context.Pedidos.Include(p => p.Cliente);
            return View(await pedidos.ToListAsync());
        }

        // GET: Pedidos/Details/5
        [AutorizarPermiso("Pedidos", "Ver")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .FirstOrDefaultAsync(m => m.PedidoId == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // GET: Pedidos/Create
        [AutorizarPermiso("Pedidos", "Crear")]
        public IActionResult Create()
        {
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre");
            return View();
        }

        // POST: Pedidos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Pedidos", "Crear")]
        public async Task<IActionResult> Create([Bind("PedidoId,ClienteId,FechaPedido")] Pedido pedido)
        {
            //******************** Validaciones de entrada ********************
            if (pedido.ClienteId == null)
            {
                ModelState.AddModelError("ClienteId", "Debe seleccionar un cliente.");
            }
            // Si no se ingresa la fecha, se toma la fecha actual
            if (pedido.FechaPedido == null)
            {
                pedido.FechaPedido = DateTime.Now;
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(pedido);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Pedido registrado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar el pedido.");
                    ModelState.AddModelError("", "Ocurrió un error al guardar el pedido.");
                }
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", pedido.ClienteId);
            return View(pedido);
        }

        // GET: Pedidos/Edit/5
        [AutorizarPermiso("Pedidos", "Actualizar")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", pedido.ClienteId);
            return View(pedido);
        }

        // POST: Pedidos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Pedidos", "Actualizar")]
        public async Task<IActionResult> Edit(int id, [Bind("PedidoId,ClienteId,FechaPedido")] Pedido pedido)
        {
            if (id != pedido.PedidoId)
            {
                return NotFound();
            }

            //******************** Validaciones de entrada ********************
            if (pedido.ClienteId == null)
            {
                ModelState.AddModelError("ClienteId", "Debe seleccionar un cliente.");
            }
            if (pedido.FechaPedido == null)
            {
                ModelState.AddModelError("FechaPedido", "La fecha del pedido es obligatoria.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pedido);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Pedido actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PedidoExists(pedido.PedidoId))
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
                    _logger.LogError(ex, "Error al actualizar el pedido {Id}.", pedido.PedidoId);
                    TempData["Error"] = "Ocurrió un error al actualizar el pedido.";
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClienteId"] = new SelectList(_context.Clientes, "ClienteId", "Nombre", pedido.ClienteId);
            return View(pedido);
        }

        // GET: Pedidos/Delete/5
        [AutorizarPermiso("Pedidos", "Eliminar")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .FirstOrDefaultAsync(m => m.PedidoId == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Pedidos", "Eliminar")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var pedido = await _context.Pedidos.FindAsync(id);
                if (pedido != null)
                {
                    _context.Pedidos.Remove(pedido);
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "Pedido eliminado correctamente.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error al eliminar el pedido {Id}.", id);
                TempData["Error"] = "No se puede eliminar el pedido porque tiene items registrados. Elimine primero sus items.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PedidoExists(int id)
        {
            return _context.Pedidos.Any(e => e.PedidoId == id);
        }
    }
}
