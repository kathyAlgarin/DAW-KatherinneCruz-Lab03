using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KatherinneCruz_Lab03_SourcingManager.Data;
using KatherinneCruz_Lab03_SourcingManager.Models;

namespace KatherinneCruz_Lab03_SourcingManager.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly SourcingDbContext _context;

        public ProveedoresController(SourcingDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sourcingDbContext = _context.Proveedores.Include(p => p.CategoriaProveedor);
            return View(await sourcingDbContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedor = await _context.Proveedores
                .Include(p => p.CategoriaProveedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        public IActionResult Create()
        {
            ViewData["CategoriaProveedorId"] = new SelectList(_context.CategoriasProveedor, "Id", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,RucONit,Email,Telefono,Direccion,CategoriaProveedorId")] Proveedor proveedor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(proveedor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaProveedorId"] = new SelectList(_context.CategoriasProveedor, "Id", "Nombre", proveedor.CategoriaProveedorId);
            return View(proveedor);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor == null)
            {
                return NotFound();
            }
            ViewData["CategoriaProveedorId"] = new SelectList(_context.CategoriasProveedor, "Id", "Nombre", proveedor.CategoriaProveedorId);
            return View(proveedor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,RucONit,Email,Telefono,Direccion,CategoriaProveedorId")] Proveedor proveedor)
        {
            if (id != proveedor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(proveedor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProveedorExists(proveedor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoriaProveedorId"] = new SelectList(_context.CategoriasProveedor, "Id", "Nombre", proveedor.CategoriaProveedorId);
            return View(proveedor);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedor = await _context.Proveedores
                .Include(p => p.CategoriaProveedor)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);
            if (proveedor != null)
            {
                _context.Proveedores.Remove(proveedor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProveedorExists(int id)
        {
            return _context.Proveedores.Any(e => e.Id == id);
        }
    }
}
