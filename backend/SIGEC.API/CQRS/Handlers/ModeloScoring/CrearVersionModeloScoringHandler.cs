using MediatR;
using Microsoft.EntityFrameworkCore;
using SIGEC.API.Contracts.Evaluaciones;
using SIGEC.API.CQRS.Commands.ModeloScoring;
using SIGEC.API.CQRS.Handlers.Solicitudes;
using SIGEC.Domain.Entities;
using SIGEC.Domain.Enums;
using SIGEC.Domain.Exceptions;
using SIGEC.Infrastructure.Persistence;

namespace SIGEC.API.CQRS.Handlers.ModeloScoring;

/// <summary>
/// "Editar" el modelo de scoring crea una versión nueva (Borrador → Vigente) y archiva la
/// anterior — igual que <c>PoliticaCredito</c>. No se pueden agregar/quitar variables ni grupos,
/// ni tocar Código/OrigenDato/TipoResolucion/TipoDato/ReglaAplicabilidad: esos campos están
/// cableados a mano en <c>MotorScoring</c>/<c>EvaluarSolicitudHandler</c> — cambiarlos aquí
/// rompería la evaluación en silencio. Se pueden tunear pesos, descripciones, candado de
/// sobrescritura, tramos completos y bandas de riesgo.
/// </summary>
public class CrearVersionModeloScoringHandler : IRequestHandler<CrearVersionModeloScoringCommand, ModeloScoringDto>
{
    private readonly SigecDbContext _db;

    public CrearVersionModeloScoringHandler(SigecDbContext db)
    {
        _db = db;
    }

    public async Task<ModeloScoringDto> Handle(CrearVersionModeloScoringCommand request, CancellationToken cancellationToken)
    {
        await PermisosSolicitud.ExigirPermisoAsync(_db, request.RolesUsuario, "Modelo.Configurar", cancellationToken);

        var datos = request.Datos;
        if (string.IsNullOrWhiteSpace(datos.Notas))
        {
            throw new JustificacionRequeridaException("Cambiar el modelo de scoring");
        }

        var vigente = await _db.ModelosScoring
            .Include(m => m.GruposIndicador).ThenInclude(g => g.VariablesScoring).ThenInclude(v => v.Tramos)
            .Include(m => m.BandasRiesgo)
            .FirstOrDefaultAsync(m => m.EsVigente, cancellationToken)
            ?? throw new EntidadNoEncontradaException(nameof(SIGEC.Domain.Entities.ModeloScoring), "vigente");

        ValidarNoTocaCableado(vigente, datos);
        ValidarTramos(vigente, datos);
        ValidarBandas(datos.Bandas);

        var ultimoNumero = await _db.ModelosScoring.MaxAsync(m => (int?)m.NumeroVersion, cancellationToken) ?? 0;
        var ahora = DateTime.UtcNow;

        vigente.EsVigente = false;
        vigente.Estado = EstadoModeloScoring.Archivado;
        vigente.FechaArchivado = ahora;
        vigente.FechaModificacion = ahora;
        vigente.UsuarioModificacionId = request.UsuarioId;

        var gruposPorLetra = datos.Grupos.ToDictionary(g => g.Letra);
        var variablesPorCodigo = datos.Variables.ToDictionary(v => v.Codigo);
        var puntajeMaximoTotal = datos.Grupos.Sum(g => g.PuntajeMaximo);

        var nuevo = new SIGEC.Domain.Entities.ModeloScoring
        {
            Id = Guid.NewGuid(),
            NumeroVersion = ultimoNumero + 1,
            Nombre = vigente.Nombre,
            Estado = EstadoModeloScoring.Vigente,
            EsVigente = true,
            PuntajeMaximoTotal = puntajeMaximoTotal,
            FechaPublicacion = ahora,
            Notas = datos.Notas,
            FechaCreacion = ahora,
            UsuarioCreacionId = request.UsuarioId,
        };

        foreach (var grupoOriginal in vigente.GruposIndicador)
        {
            var edicionGrupo = gruposPorLetra[grupoOriginal.Letra];
            var nuevoGrupo = new GrupoIndicador
            {
                Id = Guid.NewGuid(),
                ModeloScoringId = nuevo.Id,
                Letra = grupoOriginal.Letra,
                PuntajeMaximo = edicionGrupo.PuntajeMaximo,
                Descripcion = edicionGrupo.Descripcion,
                Orden = grupoOriginal.Orden,
            };
            nuevo.GruposIndicador.Add(nuevoGrupo);

            foreach (var variableOriginal in grupoOriginal.VariablesScoring)
            {
                var edicionVariable = variablesPorCodigo[variableOriginal.Codigo];
                var nuevaVariable = new VariableScoring
                {
                    Id = Guid.NewGuid(),
                    ModeloScoringId = nuevo.Id,
                    GrupoIndicadorId = nuevoGrupo.Id,
                    OrigenDatoId = variableOriginal.OrigenDatoId,
                    Codigo = variableOriginal.Codigo,
                    Nombre = variableOriginal.Nombre,
                    Descripcion = edicionVariable.Descripcion,
                    PuntajeMaximo = edicionVariable.PuntajeMaximo,
                    TipoResolucion = variableOriginal.TipoResolucion,
                    TipoDato = variableOriginal.TipoDato,
                    UnidadNatural = edicionVariable.UnidadNatural,
                    ReglaAplicabilidad = variableOriginal.ReglaAplicabilidad,
                    PermiteSobrescritura = edicionVariable.PermiteSobrescritura,
                    Activa = edicionVariable.Activa,
                    Orden = variableOriginal.Orden,
                };
                nuevo.VariablesScoring.Add(nuevaVariable);

                foreach (var tramoEditado in edicionVariable.Tramos.OrderBy(t => t.Orden))
                {
                    nuevaVariable.Tramos.Add(new TramoScoring
                    {
                        Id = Guid.NewGuid(),
                        VariableScoringId = nuevaVariable.Id,
                        Tipo = (TipoTramo)tramoEditado.Tipo,
                        LimiteInferior = tramoEditado.LimiteInferior,
                        LimiteSuperior = tramoEditado.LimiteSuperior,
                        ValorCategorico = tramoEditado.ValorCategorico,
                        Etiqueta = tramoEditado.Etiqueta,
                        Puntaje = tramoEditado.Puntaje,
                        Orden = tramoEditado.Orden,
                    });
                }
            }
        }

        foreach (var bandaEditada in datos.Bandas)
        {
            nuevo.BandasRiesgo.Add(new BandaRiesgo
            {
                Id = Guid.NewGuid(),
                ModeloScoringId = nuevo.Id,
                Nombre = bandaEditada.Nombre,
                PorcentajeDesde = bandaEditada.PorcentajeDesde,
                PorcentajeHasta = bandaEditada.PorcentajeHasta,
                Decision = (DecisionBanda)bandaEditada.Decision,
                Color = bandaEditada.Color,
            });
        }

        _db.ModelosScoring.Add(nuevo);
        await _db.SaveChangesAsync(cancellationToken);

        return ModeloScoringMapper.MapearDto(nuevo);
    }

    /// <summary>
    /// El request debe traer exactamente los mismos grupos (por Letra) y variables (por Código)
    /// que la versión vigente — ni más, ni menos. Agregar/quitar exige tocar el motor a mano.
    /// </summary>
    private static void ValidarNoTocaCableado(SIGEC.Domain.Entities.ModeloScoring vigente, CrearVersionModeloScoringRequest datos)
    {
        var letrasVigentes = vigente.GruposIndicador.Select(g => g.Letra).ToHashSet();
        var letrasRequest = datos.Grupos.Select(g => g.Letra).ToHashSet();
        if (!letrasVigentes.SetEquals(letrasRequest))
        {
            throw new ModeloScoringInvalidoException(
                "Los grupos de indicadores (A/B/C/D) no se pueden agregar ni quitar desde esta pantalla — están cableados al motor de scoring.");
        }

        var codigosVigentes = vigente.GruposIndicador.SelectMany(g => g.VariablesScoring).Select(v => v.Codigo).ToHashSet();
        var codigosRequest = datos.Variables.Select(v => v.Codigo).ToHashSet();
        if (!codigosVigentes.SetEquals(codigosRequest))
        {
            throw new ModeloScoringInvalidoException(
                "Las variables de scoring no se pueden agregar ni quitar desde esta pantalla — su Código está cableado al motor (MotorScoring/EvaluarSolicitudHandler).");
        }
    }

    /// <summary>
    /// Cobertura completa y sin solapamiento por variable numérica: cada tramo siguiente arranca
    /// exactamente donde terminó el anterior, el último tramo no tiene techo (LimiteSuperior
    /// null) — el piso del primero puede ser 0 u otro valor real, no tiene que ser null (así
    /// nació el seed: ver p. ej. CUOTA_INGRESOS, que arranca en 0, no en −∞). Categóricas:
    /// valores únicos.
    /// </summary>
    private static void ValidarTramos(SIGEC.Domain.Entities.ModeloScoring vigente, CrearVersionModeloScoringRequest datos)
    {
        var variablesPorCodigo = vigente.GruposIndicador.SelectMany(g => g.VariablesScoring).ToDictionary(v => v.Codigo);

        foreach (var edicionVariable in datos.Variables)
        {
            var variableOriginal = variablesPorCodigo[edicionVariable.Codigo];
            if (edicionVariable.Tramos.Count == 0)
            {
                throw new ModeloScoringInvalidoException($"La variable '{edicionVariable.Codigo}' debe tener al menos un tramo.");
            }

            if (variableOriginal.TipoDato == TipoDatoVariable.Categorico)
            {
                var valores = edicionVariable.Tramos.Select(t => t.ValorCategorico).ToList();
                if (valores.Any(string.IsNullOrWhiteSpace) || valores.Distinct().Count() != valores.Count)
                {
                    throw new ModeloScoringInvalidoException(
                        $"Los tramos categóricos de '{edicionVariable.Codigo}' deben traer un ValorCategorico único cada uno.");
                }
                continue;
            }

            var ordenados = edicionVariable.Tramos.OrderBy(t => t.LimiteInferior ?? decimal.MinValue).ToList();
            if (ordenados[^1].LimiteSuperior is not null)
            {
                throw new ModeloScoringInvalidoException(
                    $"El último tramo de '{edicionVariable.Codigo}' debe terminar sin techo (LimiteSuperior nulo) para cubrir todo el rango.");
            }
            for (var i = 0; i < ordenados.Count - 1; i++)
            {
                if (ordenados[i].LimiteSuperior != ordenados[i + 1].LimiteInferior)
                {
                    throw new ModeloScoringInvalidoException(
                        $"Los tramos de '{edicionVariable.Codigo}' tienen un hueco o solapamiento entre '{ordenados[i].Etiqueta}' y '{ordenados[i + 1].Etiqueta}'.");
                }
            }
        }
    }

    /// <summary>Las bandas de riesgo deben cubrir 0-100 sin huecos ni solapamiento, mismo criterio que los tramos.</summary>
    private static void ValidarBandas(IReadOnlyList<BandaRiesgoEditRequest> bandas)
    {
        if (bandas.Count == 0)
        {
            throw new ModeloScoringInvalidoException("El modelo debe tener al menos una banda de riesgo.");
        }
        var ordenadas = bandas.OrderBy(b => b.PorcentajeDesde).ToList();
        if (ordenadas[0].PorcentajeDesde != 0)
        {
            throw new ModeloScoringInvalidoException("Las bandas de riesgo deben empezar en 0%.");
        }
        if (ordenadas[^1].PorcentajeHasta != 100)
        {
            throw new ModeloScoringInvalidoException("Las bandas de riesgo deben terminar en 100%.");
        }
        for (var i = 0; i < ordenadas.Count - 1; i++)
        {
            if (ordenadas[i].PorcentajeHasta != ordenadas[i + 1].PorcentajeDesde)
            {
                throw new ModeloScoringInvalidoException(
                    $"Las bandas de riesgo tienen un hueco o solapamiento entre '{ordenadas[i].Nombre}' y '{ordenadas[i + 1].Nombre}'.");
            }
        }
    }
}
