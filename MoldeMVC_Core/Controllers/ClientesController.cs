using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoldeMVC_Core.Data;
using MoldeMVC_Core.Models;
using MoldeMVC_Core.Utilitarios.Filters;

namespace MoldeMVC_Core.Controllers
{
    [Authorize]
    public class ClientesController : Controller
    {
        private readonly TiendaMvcNetCoreContext _context;
        private readonly ILogger<ClientesController> _logger;

        //******************** UserManager para mostrar el usuario ligado a cada cliente ********************
        private readonly UserManager<IdentityUser> _userManager;
        //*******************************************************************************************

        public ClientesController(TiendaMvcNetCoreContext context, ILogger<ClientesController> logger, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: Clientes
        [AutorizarPermiso("Clientes", "Ver")]
        public async Task<IActionResult> Index()
        {
            //******************** Nombre de usuario de cada cliente (Id_Identity -> UserName) ********************
            ViewBag.Usuarios = await _userManager.Users.ToDictionaryAsync(u => u.Id, u => u.UserName ?? "");
            //*****************************************************************************************************

            return View(await _context.Clientes.ToListAsync());
        }

        // GET: Clientes/Details/5
        [AutorizarPermiso("Clientes", "Ver")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FirstOrDefaultAsync(m => m.ClienteId == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Clientes/Create
        [AutorizarPermiso("Clientes", "Crear")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Clientes", "Crear")]
        public async Task<IActionResult> Create([Bind("ClienteId,Nombre,Direccion,Ciudad,Provincia,Telefono,Cedula,Pais,Foto")] Cliente cliente)
        {
            //******************** Validaciones de entrada ********************
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(cliente.Cedula) || cliente.Cedula.Length != 10 || !cliente.Cedula.All(char.IsDigit))
            {
                ModelState.AddModelError("Cedula", "La cédula debe tener 10 dígitos numéricos.");
            }
            else if (await _context.Clientes.AnyAsync(c => c.Cedula == cliente.Cedula))
            {
                ModelState.AddModelError("Cedula", $"Ya existe un cliente con la cédula '{cliente.Cedula}'.");
            }
            if (!string.IsNullOrWhiteSpace(cliente.Telefono) && (cliente.Telefono.Length != 10 || !cliente.Telefono.All(char.IsDigit)))
            {
                ModelState.AddModelError("Telefono", "El teléfono debe tener 10 dígitos numéricos.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(cliente);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Cliente registrado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar el cliente.");
                    ModelState.AddModelError("", "Ocurrió un error al guardar el cliente.");
                }
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        [AutorizarPermiso("Clientes", "Actualizar")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Clientes", "Actualizar")]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteId,Nombre,Direccion,Ciudad,Provincia,Telefono,Cedula,Pais,Foto")] Cliente cliente)
        {
            if (id != cliente.ClienteId)
            {
                return NotFound();
            }

            //******************** Se conserva el usuario ligado (no viene en el formulario) ********************
            var original = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.ClienteId == id);
            if (original == null)
            {
                return NotFound();
            }
            cliente.IdIdentity = original.IdIdentity;
            //***************************************************************************************************

            //******************** Validaciones de entrada ********************
            if (string.IsNullOrWhiteSpace(cliente.Nombre))
            {
                ModelState.AddModelError("Nombre", "El nombre no puede quedar vacío.");
            }
            if (string.IsNullOrWhiteSpace(cliente.Cedula) || cliente.Cedula.Length != 10 || !cliente.Cedula.All(char.IsDigit))
            {
                ModelState.AddModelError("Cedula", "La cédula debe tener 10 dígitos numéricos.");
            }
            else if (await _context.Clientes.AnyAsync(c => c.Cedula == cliente.Cedula && c.ClienteId != cliente.ClienteId))
            {
                ModelState.AddModelError("Cedula", $"Ya existe otro cliente con la cédula '{cliente.Cedula}'.");
            }
            if (!string.IsNullOrWhiteSpace(cliente.Telefono) && (cliente.Telefono.Length != 10 || !cliente.Telefono.All(char.IsDigit)))
            {
                ModelState.AddModelError("Telefono", "El teléfono debe tener 10 dígitos numéricos.");
            }
            //*****************************************************************

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                    TempData["Exito"] = "Cliente actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.ClienteId))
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
                    _logger.LogError(ex, "Error al actualizar el cliente {Id}.", cliente.ClienteId);
                    TempData["Error"] = "Ocurrió un error al actualizar el cliente.";
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        [AutorizarPermiso("Clientes", "Eliminar")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FirstOrDefaultAsync(m => m.ClienteId == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [AutorizarPermiso("Clientes", "Eliminar")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente != null)
                {
                    _context.Clientes.Remove(cliente);
                }

                await _context.SaveChangesAsync();
                TempData["Exito"] = "Cliente eliminado correctamente.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error al eliminar el cliente {Id}.", id);
                TempData["Error"] = "No se puede eliminar el cliente porque tiene pedidos registrados.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.ClienteId == id);
        }
    }
}
