using DMGOTRAVEL.Domain.Entities;
using DMGOTRAVEL.Domain.Interfaces;
using DMGOTRAVEL.Infrastructure.Data;

namespace DMGOTRAVEL.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly DMGOTRAVELDbContext _context;
    private IGenericRepository<Usuario>? _usuarios;
    private IGenericRepository<Administrador>? _administradores;
    private IGenericRepository<Destino>? _destinos;
    private IGenericRepository<Reserva>? _reservas;
    private IGenericRepository<Pago>? _pagos;

    public UnitOfWork(DMGOTRAVELDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Usuario> Usuarios
    {
        get { return _usuarios ??= new GenericRepository<Usuario>(_context); }
    }

    public IGenericRepository<Administrador> Administradores
    {
        get { return _administradores ??= new GenericRepository<Administrador>(_context); }
    }

    public IGenericRepository<Destino> Destinos
    {
        get { return _destinos ??= new GenericRepository<Destino>(_context); }
    }

    public IGenericRepository<Reserva> Reservas
    {
        get { return _reservas ??= new GenericRepository<Reserva>(_context); }
    }

    public IGenericRepository<Pago> Pagos
    {
        get { return _pagos ??= new GenericRepository<Pago>(_context); }
    }

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
