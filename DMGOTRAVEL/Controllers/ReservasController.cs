using AutoMapper;
using DMGOTRAVEL.Domain.Entities;
using DMGOTRAVEL.Domain.Interfaces;
using DMGOTRAVEL.Web.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DMGOTRAVEL.Infrastructure.Data;

namespace DMGOTRAVEL.Web.Controllers;

public class ReservasController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly DMGOTRAVELDbContext _context;

    public ReservasController(IUnitOfWork unitOfWork, IMapper mapper, DMGOTRAVELDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _context = context;
    }

    // GET: Reservas
    public async Task<IActionResult> Index()
    {
        var reservas = await _context.Reserva
            .Include(r => r.Usuario)
            .Include(r => r.Destino)
            .OrderByDescending(r => r.FechaCreacion)
            .ToListAsync();

        var reservasDTO = _mapper.Map<IEnumerable<ReservaDTO>>(reservas);
        return View(reservasDTO);
    }

    // GET: Reservas/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var reserva = await _context.Reserva
            .Include(r => r.Usuario)
            .Include(r => r.Destino)
            .Include(r => r.Pago)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva == null)
        {
            TempData["Error"] = "La reserva no fue encontrada";
            return RedirectToAction(nameof(Index));
        }

        var reservaDTO = _mapper.Map<ReservaDTO>(reserva);
        return View(reservaDTO);
    }

    // GET: Reservas/Create
    public async Task<IActionResult> Create()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
        var destinos = await _unitOfWork.Destinos.FindAsync(d => d.Disponibilidad);

        ViewBag.Usuarios = new SelectList(usuarios, "Id", "NombreCompleto");
        ViewBag.Destinos = new SelectList(destinos, "Id", "Nombre");

        return View();
    }

    // POST: Reservas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservaDTO reservaDTO)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Validar que la fecha sea futura
                if (reservaDTO.FechaReserva <= DateTime.Now)
                {
                    ModelState.AddModelError("FechaReserva", "La fecha de reserva debe ser posterior a la fecha actual");
                    await CargarViewBags();
                    return View(reservaDTO);
                }

                // Validar que el destino esté disponible
                var destino = await _unitOfWork.Destinos.GetByIdAsync(reservaDTO.DestinoId);
                if (destino == null || !destino.Disponibilidad)
                {
                    ModelState.AddModelError("DestinoId", "El destino seleccionado no está disponible");
                    await CargarViewBags();
                    return View(reservaDTO);
                }

                var reserva = _mapper.Map<Reserva>(reservaDTO);
                reserva.Estado = "Pendiente";
                reserva.FechaCreacion = DateTime.Now;

                await _unitOfWork.Reservas.AddAsync(reserva);
                await _unitOfWork.CommitAsync();

                TempData["Success"] = "Reserva creada exitosamente. Ahora debe proceder con el pago.";
                return RedirectToAction("Create", "Pagos", new { reservaId = reserva.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear la reserva: " + ex.Message);
            }
        }

        await CargarViewBags();
        return View(reservaDTO);
    }

    // GET: Reservas/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var reserva = await _context.Reserva
            .Include(r => r.Usuario)
            .Include(r => r.Destino)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva == null)
        {
            TempData["Error"] = "La reserva no fue encontrada";
            return RedirectToAction(nameof(Index));
        }

        var reservaDTO = _mapper.Map<ReservaDTO>(reserva);
        await CargarViewBags();
        return View(reservaDTO);
    }

    // POST: Reservas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ReservaDTO reservaDTO)
    {
        if (id != reservaDTO.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

                if (reserva == null)
                {
                    TempData["Error"] = "La reserva no fue encontrada";
                    return RedirectToAction(nameof(Index));
                }

                // Validar que la fecha sea futura
                if (reservaDTO.FechaReserva <= DateTime.Now && reserva.Estado == "Pendiente")
                {
                    ModelState.AddModelError("FechaReserva", "La fecha de reserva debe ser posterior a la fecha actual");
                    await CargarViewBags();
                    return View(reservaDTO);
                }

                reserva.UsuarioId = reservaDTO.UsuarioId;
                reserva.DestinoId = reservaDTO.DestinoId;
                reserva.FechaReserva = reservaDTO.FechaReserva;
                reserva.NumeroPersonas = reservaDTO.NumeroPersonas;
                reserva.Estado = reservaDTO.Estado;

                _unitOfWork.Reservas.Update(reserva);
                await _unitOfWork.CommitAsync();

                TempData["Success"] = "Reserva actualizada exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar la reserva: " + ex.Message);
            }
        }

        await CargarViewBags();
        return View(reservaDTO);
    }

    // GET: Reservas/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var reserva = await _context.Reserva
            .Include(r => r.Usuario)
            .Include(r => r.Destino)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva == null)
        {
            TempData["Error"] = "La reserva no fue encontrada";
            return RedirectToAction(nameof(Index));
        }

        var reservaDTO = _mapper.Map<ReservaDTO>(reserva);
        return View(reservaDTO);
    }

    // POST: Reservas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var reserva = await _unitOfWork.Reservas.GetByIdAsync(id);

            if (reserva == null)
            {
                TempData["Error"] = "La reserva no fue encontrada";
                return RedirectToAction(nameof(Index));
            }

            _unitOfWork.Reservas.Delete(reserva);
            await _unitOfWork.CommitAsync();

            TempData["Success"] = "Reserva eliminada exitosamente";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al eliminar la reserva: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // Método auxiliar para cargar ViewBags
    private async Task CargarViewBags()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
        var destinos = await _unitOfWork.Destinos.GetAllAsync();

        ViewBag.Usuarios = new SelectList(usuarios, "Id", "NombreCompleto");
        ViewBag.Destinos = new SelectList(destinos, "Id", "Nombre");
        ViewBag.Estados = new SelectList(new[] { "Pendiente", "Confirmada", "Cancelada" });
    }
}
