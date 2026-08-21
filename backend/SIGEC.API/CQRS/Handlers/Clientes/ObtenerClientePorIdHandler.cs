using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Clientes;
using SIGEC.API.CQRS.Queries.Clientes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.Clientes;

public class ObtenerClientePorIdHandler : IRequestHandler<ObtenerClientePorIdQuery, ClienteDto>
{
    private readonly SigecDbContext _db;

    public ObtenerClientePorIdHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ClienteDto> Handle(ObtenerClientePorIdQuery request, CancellationToken cancellationToken)
    {
        var cliente = await _db.Clientes
            .AsNoTracking()
            .Include(c => c.Conyuge)
            .Include(c => c.ActividadEconomica)
            .Include(c => c.EmpresasParticipacion)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (cliente is null)
        {
            throw new EntidadNoEncontradaException(nameof(Cliente), request.Id);
        }

        return cliente.ToDto();
    }
}
