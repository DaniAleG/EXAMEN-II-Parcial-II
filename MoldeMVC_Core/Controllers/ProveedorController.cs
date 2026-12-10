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
    public class ProveedorController : Controller
    {
        private readonly TiendaMvcNetCoreContext _context;
        private readonly ILogger<ProveedorController> _logger;

        //******************** B.4 Ciudades permitidas para los proveedores ********************
        private static readonly string[] Ciudades = { "Quito", "Guayaquil", "Cuenca" };
        //**************************************************************************************

        public ProveedorController(TiendaMvcNetCoreContext context, ILogger<ProveedorController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Proveedor
        [AutorizarPermiso("Proveedores", "Ver")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Proveedors.ToListAsync());
        }

        // GET: Proveedor/Details/5
        [AutorizarPermiso("Proveedores", "Ver")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedor = await _context.Proveedors.FirstOrDefaultAsync(m => m.CodigoProveedor == id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // GET: Proveedor/Create
        [AutorizarPermiso("Proveedores", "Crear")]
        public IActionResult Create()
        {
            ViewBag.Ciudades = new SelectList(Ciudades);
            return View();
        }

        // POST: Proveedor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Proveedores", "Crear")]
        public async Task<IActionResult> Create([Bind("CodigoProveedor,NombreProveedor,Ciudad,Estado,Email")] Proveedor proveedor)
        {
            //******************** Validaciones de entrada ********************
            if (string.IsNullOrWhiteSpace(proveedor.NombreProveedor))
            {
                ModelState.AddModelError("NombreProveedor", "El nombre del proveedor es obligatorio.");
            }
            if (!Ciudades.Contains(proveedor.Ciudad))
            {
                ModelState.AddModelError("Ciudad", "La ciudad debe ser Quito, Guayaquil o Cuenca.");
            }
            if (string.IsNullOrWhiteSpace(proveedor.Email) || !proveedor.Email.Contains("@"))
            {
                ModelState.AddModelError("Email", "Ingrese un correo válido.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(proveedor);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Proveedor registrado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar el proveedor.");
                    ModelState.AddModelError("", "Ocurrió un error al guardar el proveedor.");
                }
            }
            ViewBag.Ciudades = new SelectList(Ciudades, proveedor.Ciudad);
            return View(proveedor);
        }

        // GET: Proveedor/Edit/5
        [AutorizarPermiso("Proveedores", "Actualizar")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedor = await _context.Proveedors.FindAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }
            ViewBag.Ciudades = new SelectList(Ciudades, proveedor.Ciudad);
            return View(proveedor);
        }

        // POST: Proveedor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Proveedores", "Actualizar")]
        public async Task<IActionResult> Edit(int id, [Bind("CodigoProveedor,NombreProveedor,Ciudad,Estado,Email")] Proveedor proveedor)
        {
            if (id != proveedor.CodigoProveedor)
            {
                return NotFound();
            }

            //******************** Validaciones de entrada ********************
            if (string.IsNullOrWhiteSpace(proveedor.NombreProveedor))
            {
                ModelState.AddModelError("NombreProveedor", "El nombre del proveedor no puede quedar vacío.");
            }
            if (!Ciudades.Contains(proveedor.Ciudad))
            {
                ModelState.AddModelError("Ciudad", "La ciudad debe ser Quito, Guayaquil o Cuenca.");
            }
            if (string.IsNullOrWhiteSpace(proveedor.Email) || !proveedor.Email.Contains("@"))
            {
                ModelState.AddModelError("Email", "Ingrese un correo válido.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proveedor);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Proveedor actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProveedorExists(proveedor.CodigoProveedor))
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
                    _logger.LogError(ex, "Error al actualizar el proveedor {Id}.", proveedor.CodigoProveedor);
                    TempData["Error"] = "Ocurrió un error al actualizar el proveedor.";
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Ciudades = new SelectList(Ciudades, proveedor.Ciudad);
            return View(proveedor);
        }

        // GET: Proveedor/Delete/5
        [AutorizarPermiso("Proveedores", "Eliminar")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedor = await _context.Proveedors.FirstOrDefaultAsync(m => m.CodigoProveedor == id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // POST: Proveedor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Proveedores", "Eliminar")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var proveedor = await _context.Proveedors.FindAsync(id);
                if (proveedor != null)
                {
                    _context.Proveedors.Remove(proveedor);
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "Proveedor eliminado correctamente.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error al eliminar el proveedor {Id}.", id);
                TempData["Error"] = "No se puede eliminar el proveedor porque tiene productos registrados.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProveedorExists(int id)
        {
            return _context.Proveedors.Any(e => e.CodigoProveedor == id);
        }
    }
}
