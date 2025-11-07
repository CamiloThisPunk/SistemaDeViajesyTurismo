using AutoMapper;
using DMGOTRAVEL.Domain.Entities;
using DMGOTRAVEL.Domain.Interfaces;
using DMGOTRAVEL.Infrastructure.Data;
using DMGOTRAVEL.Web.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMGOTRAVEL.Web.Controllers;

public class PagosController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly DMGOTRAVELDbContext _context;

    public PagosController(IUnitOfWork unitOfWork, IMapper mapper, IWebHostEnvironment webHostEnvironment, DMGOTRAVELDbContext context)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _webHostEnvironment = webHostEnvironment;
        _context = context;
    }

    // GET: Pagos
    public async Task<IActionResult> Index()
    {
        var pagos = await _context.Pago
            .Include(p => p.Reserva)
                .ThenInclude(r => r.Usuario)
            .Include(p => p.Reserva)
                .ThenInclude(r => r.Destino)
            .OrderByDescending(p => p.FechaPago)
            .ToListAsync();

        var pagosDTO = _mapper.Map<IEnumerable<PagoDTO>>(pagos);
        return View(pagosDTO);
    }

    // GET: Pagos/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var pago = await _context.Pago
            .Include(p => p.Reserva)
                .ThenInclude(r => r.Usuario)
            .Include(p => p.Reserva)
                .ThenInclude(r => r.Destino)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pago == null)
        {
            TempData["Error"] = "El pago no fue encontrado";
            return RedirectToAction(nameof(Index));
        }

        var pagoDTO = _mapper.Map<PagoDTO>(pago);
        return View(pagoDTO);
    }

    // GET: Pagos/Create
    public async Task<IActionResult> Create(int? reservaId)
    {
        if (reservaId == null)
        {
            TempData["Error"] = "Debe seleccionar una reserva";
            return RedirectToAction("Index", "Reservas");
        }

        var reserva = await _context.Reserva
            .Include(r => r.Destino)
            .Include(r => r.Usuario)
            .FirstOrDefaultAsync(r => r.Id == reservaId);

        if (reserva == null)
        {
            TempData["Error"] = "La reserva no fue encontrada";
            return RedirectToAction("Index", "Reservas");
        }

        // Verificar si ya tiene un pago
        var pagoExistente = await _context.Pago.FirstOrDefaultAsync(p => p.ReservaId == reservaId);
        if (pagoExistente != null)
        {
            TempData["Warning"] = "Esta reserva ya tiene un pago registrado";
            return RedirectToAction("Details", new { id = pagoExistente.Id });
        }

        var pagoDTO = new PagoDTO
        {
            ReservaId = reserva.Id,
            Monto = reserva.Destino.Precio * reserva.NumeroPersonas,
            FechaPago = DateTime.Now,
            NombreDestino = reserva.Destino.Nombre,
            NombreUsuario = reserva.Usuario.NombreCompleto
        };

        return View(pagoDTO);
    }

    // POST: Pagos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PagoDTO pagoDTO)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var pago = _mapper.Map<Pago>(pagoDTO);
                pago.EstadoPago = "Pendiente";
                pago.FechaPago = DateTime.Now;

                // Subir voucher si existe
                if (pagoDTO.VoucherFile != null && pagoDTO.VoucherFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "vouchers");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + pagoDTO.VoucherFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await pagoDTO.VoucherFile.CopyToAsync(fileStream);
                    }

                    pago.VoucherUrl = "/vouchers/" + uniqueFileName;
                }
                else
                {
                    ModelState.AddModelError("VoucherFile", "Debe subir el comprobante de pago");
                    return await RecargarVistaPago(pagoDTO);
                }

                await _unitOfWork.Pagos.AddAsync(pago);
                await _unitOfWork.CommitAsync();

                TempData["Success"] = "Pago registrado exitosamente. Está pendiente de aprobación.";
                return RedirectToAction("Index", "Reservas");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al registrar el pago: " + ex.Message);
            }
        }

        return await RecargarVistaPago(pagoDTO);
    }

    // GET: Pagos/AprobarPago/5
    public async Task<IActionResult> AprobarPago(int id)
    {
        try
        {
            var pago = await _context.Pago
                .Include(p => p.Reserva)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
            {
                TempData["Error"] = "El pago no fue encontrado";
                return RedirectToAction(nameof(Index));
            }

            pago.EstadoPago = "Aprobado";
            _unitOfWork.Pagos.Update(pago);

            // Actualizar estado de reserva
            if (pago.Reserva != null)
            {
                pago.Reserva.Estado = "Confirmada";
                _unitOfWork.Reservas.Update(pago.Reserva);
            }

            await _unitOfWork.CommitAsync();

            TempData["Success"] = "Pago aprobado exitosamente. La reserva ha sido confirmada.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al aprobar el pago: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Pagos/RechazarPago/5
    public async Task<IActionResult> RechazarPago(int id)
    {
        try
        {
            var pago = await _context.Pago
                .Include(p => p.Reserva)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pago == null)
            {
                TempData["Error"] = "El pago no fue encontrado";
                return RedirectToAction(nameof(Index));
            }

            pago.EstadoPago = "Rechazado";
            _unitOfWork.Pagos.Update(pago);

            // Actualizar estado de reserva
            if (pago.Reserva != null)
            {
                pago.Reserva.Estado = "Cancelada";
                _unitOfWork.Reservas.Update(pago.Reserva);
            }

            await _unitOfWork.CommitAsync();

            TempData["Warning"] = "Pago rechazado. La reserva ha sido cancelada.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al rechazar el pago: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Pagos/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var pago = await _context.Pago
            .Include(p => p.Reserva)
                .ThenInclude(r => r.Usuario)
            .Include(p => p.Reserva)
                .ThenInclude(r => r.Destino)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pago == null)
        {
            TempData["Error"] = "El pago no fue encontrado";
            return RedirectToAction(nameof(Index));
        }

        var pagoDTO = _mapper.Map<PagoDTO>(pago);
        return View(pagoDTO);
    }

    // POST: Pagos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var pago = await _unitOfWork.Pagos.GetByIdAsync(id);

            if (pago == null)
            {
                TempData["Error"] = "El pago no fue encontrado";
                return RedirectToAction(nameof(Index));
            }

            // Eliminar voucher si existe
            if (!string.IsNullOrEmpty(pago.VoucherUrl))
            {
                string voucherPath = Path.Combine(_webHostEnvironment.WebRootPath, pago.VoucherUrl.TrimStart('/'));
                if (System.IO.File.Exists(voucherPath))
                {
                    System.IO.File.Delete(voucherPath);
                }
            }

            _unitOfWork.Pagos.Delete(pago);
            await _unitOfWork.CommitAsync();

            TempData["Success"] = "Pago eliminado exitosamente";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al eliminar el pago: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // Método auxiliar para recargar la vista con datos de la reserva
    private async Task<IActionResult> RecargarVistaPago(PagoDTO pagoDTO)
    {
        var reserva = await _context.Reserva
            .Include(r => r.Destino)
            .Include(r => r.Usuario)
            .FirstOrDefaultAsync(r => r.Id == pagoDTO.ReservaId);

        if (reserva != null)
        {
            pagoDTO.NombreDestino = reserva.Destino?.Nombre;
            pagoDTO.NombreUsuario = reserva.Usuario?.NombreCompleto;
        }

        return View(pagoDTO);
    }
}
