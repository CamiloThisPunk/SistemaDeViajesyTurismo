using DMGOTRAVEL.Domain.Entities;

namespace DMGOTRAVEL.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Usuario> Usuarios { get; }
    IGenericRepository<Administrador> Administradores { get; }
    IGenericRepository<Destino> Destinos { get; }
    IGenericRepository<Reserva> Reservas { get; }
    IGenericRepository<Pago> Pagos { get; }

    Task<int> CommitAsync();
}
