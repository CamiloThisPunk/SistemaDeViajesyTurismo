using AutoMapper;
using DMGOTRAVEL.Domain.Entities;
using DMGOTRAVEL.Domain.Interfaces;
using DMGOTRAVEL.Web.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace DMGOTRAVEL.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class DestinosController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public DestinosController(IUnitOfWork unitOfWork, IMapper mapper, IWebHostEnvironment webHostEnvironment)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _webHostEnvironment = webHostEnvironment;
    }

    // GET: Destinos
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? searchString, string? ubicacion, int? page)
    {
        var destinos = await _unitOfWork.Destinos.GetAllAsync();
        var destinosOrdenados = destinos.OrderBy(d => d.Nombre);

        // Filtrar por búsqueda
        if (!string.IsNullOrEmpty(searchString))
        {
            destinosOrdenados = destinosOrdenados.Where(d =>
                d.Nombre.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                d.Descripcion.Contains(searchString, StringComparison.OrdinalIgnoreCase)).OrderBy(d => d.Nombre);
        }

        // Filtrar por ubicación
        if (!string.IsNullOrEmpty(ubicacion))
        {
            destinosOrdenados = destinosOrdenados.Where(d =>
                d.Ubicacion.Contains(ubicacion, StringComparison.OrdinalIgnoreCase)).OrderBy(d => d.Nombre);
        }

        ViewBag.SearchString = searchString;
        ViewBag.Ubicacion = ubicacion;

        int pageSize = 6;
        int pageNumber = page ?? 1;

        var destinosDTO = _mapper.Map<IEnumerable<DestinoDTO>>(destinosOrdenados);
        var pagedList = destinosDTO.ToPagedList(pageNumber, pageSize);

        return View(pagedList);
    }

    // GET: Destinos/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var destino = await _unitOfWork.Destinos.GetByIdAsync(id);

        if (destino == null)
        {
            TempData["Error"] = "El destino no fue encontrado";
            return RedirectToAction(nameof(Index));
        }

        var destinoDTO = _mapper.Map<DestinoDTO>(destino);
        return View(destinoDTO);
    }

    // GET: Destinos/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Destinos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DestinoDTO destinoDTO, IFormFile? imagen)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var destino = _mapper.Map<Destino>(destinoDTO);

                // Subir imagen si existe
                if (imagen != null && imagen.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "destinos");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imagen.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imagen.CopyToAsync(fileStream);
                    }

                    destino.ImagenUrl = "/images/destinos/" + uniqueFileName;
                }

                await _unitOfWork.Destinos.AddAsync(destino);
                await _unitOfWork.CommitAsync();

                TempData["Success"] = "Destino creado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el destino: " + ex.Message);
            }
        }

        return View(destinoDTO);
    }

    // GET: Destinos/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var destino = await _unitOfWork.Destinos.GetByIdAsync(id);

        if (destino == null)
        {
            TempData["Error"] = "El destino no fue encontrado";
            return RedirectToAction(nameof(Index));
        }

        var destinoDTO = _mapper.Map<DestinoDTO>(destino);
        return View(destinoDTO);
    }

    // POST: Destinos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DestinoDTO destinoDTO, IFormFile? imagen)
    {
        if (id != destinoDTO.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var destino = await _unitOfWork.Destinos.GetByIdAsync(id);

                if (destino == null)
                {
                    TempData["Error"] = "El destino no fue encontrado";
                    return RedirectToAction(nameof(Index));
                }

                // Actualizar propiedades
                destino.Nombre = destinoDTO.Nombre;
                destino.Descripcion = destinoDTO.Descripcion;
                destino.Ubicacion = destinoDTO.Ubicacion;
                destino.Precio = destinoDTO.Precio;
                destino.Disponibilidad = destinoDTO.Disponibilidad;

                // Actualizar imagen si se proporciona una nueva
                if (imagen != null && imagen.Length > 0)
                {
                    // Eliminar imagen anterior si existe
                    if (!string.IsNullOrEmpty(destino.ImagenUrl))
                    {
                        string oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, destino.ImagenUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    // Subir nueva imagen
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "destinos");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imagen.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imagen.CopyToAsync(fileStream);
                    }

                    destino.ImagenUrl = "/images/destinos/" + uniqueFileName;
                }

                _unitOfWork.Destinos.Update(destino);
                await _unitOfWork.CommitAsync();

                TempData["Success"] = "Destino actualizado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el destino: " + ex.Message);
            }
        }

        return View(destinoDTO);
    }

    // GET: Destinos/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var destino = await _unitOfWork.Destinos.GetByIdAsync(id);

        if (destino == null)
        {
            TempData["Error"] = "El destino no fue encontrado";
            return RedirectToAction(nameof(Index));
        }

        var destinoDTO = _mapper.Map<DestinoDTO>(destino);
        return View(destinoDTO);
    }

    // POST: Destinos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var destino = await _unitOfWork.Destinos.GetByIdAsync(id);

            if (destino == null)
            {
                TempData["Error"] = "El destino no fue encontrado";
                return RedirectToAction(nameof(Index));
            }

            // Eliminar imagen si existe
            if (!string.IsNullOrEmpty(destino.ImagenUrl))
            {
                string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, destino.ImagenUrl.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _unitOfWork.Destinos.Delete(destino);
            await _unitOfWork.CommitAsync();

            TempData["Success"] = "Destino eliminado exitosamente";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error al eliminar el destino: " + ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
