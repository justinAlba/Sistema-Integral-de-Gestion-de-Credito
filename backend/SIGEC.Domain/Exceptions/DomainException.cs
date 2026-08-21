namespace SIGEC.Domain.Exceptions;

/// <summary>
/// Excepción base para violaciones de reglas de negocio del dominio.
/// Los controllers de SIGEC.API la traducen a códigos HTTP apropiados.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}

/// <summary>Ya existe un cliente registrado con ese número de documento.</summary>
public class DocumentoDuplicadoException : DomainException
{
    public DocumentoDuplicadoException(string numeroDocumento)
        : base($"Ya existe un cliente registrado con el documento '{numeroDocumento}'.")
    {
    }
}

/// <summary>No se encontró el recurso solicitado.</summary>
public class EntidadNoEncontradaException : DomainException
{
    public EntidadNoEncontradaException(string entidad, object id)
        : base($"No se encontró {entidad} con id '{id}'.")
    {
    }
}

/// <summary>Usuario o contraseña incorrectos, o usuario inactivo/bloqueado.</summary>
public class CredencialesInvalidasException : DomainException
{
    public CredencialesInvalidasException()
        : base("Usuario o contraseña incorrectos.")
    {
    }
}

/// <summary>
/// El cliente no tiene registrada su <c>ActividadEconomica</c> (situación socioeconómica),
/// requisito para que una solicitud de crédito tenga sentido.
/// </summary>
public class ActividadEconomicaFaltanteException : DomainException
{
    public ActividadEconomicaFaltanteException(Guid clienteId)
        : base($"El cliente '{clienteId}' no tiene registrada su actividad económica. " +
               "No se puede crear una solicitud de crédito sin ese dato.")
    {
    }
}

/// <summary>
/// El cosolicitante marcado como titular (<c>EsTitular=true</c>) no coincide con el
/// <c>ClienteId</c> de la solicitud, o la lista de relacionados no trae exactamente un titular.
/// </summary>
public class TitularInconsistenteException : DomainException
{
    public TitularInconsistenteException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>La solicitud no puede pasar del estado actual al estado destino solicitado.</summary>
public class TransicionEstadoInvalidaException : DomainException
{
    public TransicionEstadoInvalidaException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>El usuario autenticado no tiene el permiso de negocio requerido para la operación.</summary>
public class PermisoInsuficienteException : DomainException
{
    public PermisoInsuficienteException(string permisoRequerido)
        : base($"La operación requiere el permiso '{permisoRequerido}'.")
    {
    }
}

/// <summary>
/// No hay un <c>ConsentimientoBuro</c> vigente y no revocado para el cliente — requisito
/// bloqueante de la Ley 172-13 antes de poder consultar el buró de crédito.
/// </summary>
public class ConsentimientoBuroFaltanteException : DomainException
{
    public ConsentimientoBuroFaltanteException(Guid clienteId)
        : base($"El cliente '{clienteId}' no tiene un consentimiento de buró vigente. " +
               "No se puede consultar el buró de crédito sin consentimiento (Ley 172-13).")
    {
    }
}

/// <summary>
/// La solicitud no tiene una <c>ConsultaBuro</c> vigente propia. La capacidad de pago (etapa 4)
/// depende del buró (etapa 3) — no se reutiliza la consulta de otra solicitud del mismo cliente,
/// porque el trigger <c>TR_DeudasConsolidadas_ValidarConsulta</c> exige que la cuenta a consolidar
/// pertenezca a la consulta de la MISMA solicitud.
/// </summary>
public class ConsultaBuroFaltanteException : DomainException
{
    public ConsultaBuroFaltanteException(string numeroSolicitud)
        : base($"La solicitud '{numeroSolicitud}' no tiene una consulta de buró vigente. " +
               "Consulte el buró (etapa 3) antes de calcular la capacidad de pago (etapa 4).")
    {
    }
}

/// <summary>El destino del crédito no permite reintegro (consolidación), pero se marcaron cuentas para consolidar.</summary>
public class DestinoNoPermiteReintegroException : DomainException
{
    public DestinoNoPermiteReintegroException(string destinoNombre)
        : base($"El destino '{destinoNombre}' no permite reintegro/consolidación. " +
               "No se pueden marcar cuentas del buró para cancelar.")
    {
    }
}

/// <summary>
/// Se marcó para consolidar una cuenta del buró que no pertenece a la consulta vigente de esta
/// solicitud — el mismo invariante que impone el trigger de base de datos, verificado aquí antes
/// para dar un error de dominio claro en vez de una excepción SQL cruda.
/// </summary>
public class CuentaBuroInvalidaParaConsolidarException : DomainException
{
    public CuentaBuroInvalidaParaConsolidarException(Guid cuentaBuroId)
        : base($"La cuenta de buró '{cuentaBuroId}' no pertenece a la consulta vigente de esta solicitud " +
               "y no puede marcarse para consolidar.")
    {
    }
}

/// <summary>No hay una <c>CapacidadPago</c> archivada para la solicitud — la evaluación (etapa 5) depende de la capacidad (etapa 4).</summary>
public class CapacidadPagoFaltanteException : DomainException
{
    public CapacidadPagoFaltanteException(string numeroSolicitud)
        : base($"La solicitud '{numeroSolicitud}' no tiene una capacidad de pago calculada. " +
               "Calcule la capacidad (etapa 4) antes de evaluar (etapa 5).")
    {
    }
}

/// <summary>El código de Criterio del Analista no coincide con ningún tramo categórico vigente de esa variable.</summary>
public class CriterioAnalistaInvalidoException : DomainException
{
    public CriterioAnalistaInvalidoException(string codigo)
        : base($"'{codigo}' no es un código válido para el Criterio del Analista.")
    {
    }
}

/// <summary>El dígito verificador de la cédula (módulo 10) no coincide. Rechaza en el alta, antes de tocar la JCE.</summary>
public class CedulaInvalidaException : DomainException
{
    public CedulaInvalidaException(string numeroCedula)
        : base($"'{numeroCedula}' no es una cédula dominicana válida (dígito verificador incorrecto).")
    {
    }
}

/// <summary>Sólo se registran pagos sobre un préstamo Vigente o Atrasado — no sobre uno ya Cancelado o Castigado.</summary>
public class PrestamoNoPagableException : DomainException
{
    public PrestamoNoPagableException(Guid prestamoId, string estadoActual)
        : base($"El préstamo '{prestamoId}' está en estado '{estadoActual}'; no admite pagos.")
    {
    }
}

/// <summary>El monto del pago debe ser mayor que cero.</summary>
public class MontoPagoInvalidoException : DomainException
{
    public MontoPagoInvalidoException()
        : base("El monto del pago debe ser mayor que cero.")
    {
    }
}

/// <summary>Sólo se desembolsa una solicitud en estado Aceptada.</summary>
public class SolicitudNoAceptadaException : DomainException
{
    public SolicitudNoAceptadaException(string numeroSolicitud, string estadoActual)
        : base($"La solicitud '{numeroSolicitud}' está en estado '{estadoActual}'; sólo puede desembolsarse desde 'Aceptada'.")
    {
    }
}

/// <summary>
/// Cuenta destino/referencia no coinciden con lo que exige el método de desembolso elegido:
/// Transferencia exige ambas (a dónde se transfirió y el número de la transacción realizada);
/// Efectivo no lleva ninguna de las dos.
/// </summary>
public class DatosDesembolsoInvalidosException : DomainException
{
    public DatosDesembolsoInvalidosException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>El producto exige garantía y no hay ninguna con una validación aprobada.</summary>
public class GarantiaNoValidadaException : DomainException
{
    public GarantiaNoValidadaException(string numeroSolicitud)
        : base($"La solicitud '{numeroSolicitud}' requiere garantía y no tiene ninguna con una validación aprobada (existe, tasación vigente, cubre el monto, documentación completa).")
    {
    }
}

/// <summary>El buró que sustenta la evaluación caducó (vigencia de política) — hay que reconsultar y recalcular antes de desembolsar.</summary>
public class BuroVencidoException : DomainException
{
    public BuroVencidoException(string numeroSolicitud)
        : base($"La consulta de buró de la solicitud '{numeroSolicitud}' está vencida. Reconsulte el buró y recalcule capacidad y evaluación antes de desembolsar.")
    {
    }
}

/// <summary>
/// La cuota objetivo (el punto de partida de toda recomendación) da cero o negativa —
/// típicamente porque el ingreso del grupo es cero o los gastos ya superan el ingreso.
/// No hay ningún monto/plazo que produzca una recomendación viable: no se inventa una cifra
/// clamped al mínimo del producto, que sería recomendar un préstamo que el socio no puede pagar.
/// </summary>
public class CapacidadInsuficienteException : DomainException
{
    public CapacidadInsuficienteException(string numeroSolicitud)
        : base($"La solicitud '{numeroSolicitud}' no tiene capacidad de pago positiva (ingreso insuficiente frente a gastos y cargas). " +
               "No existe un monto ni plazo que produzca una recomendación viable — la solicitud requiere revisión manual, no una contrapropuesta automática.")
    {
    }
}

/// <summary>La solicitud ya cabe en capacidad y ya aprueba con lo solicitado — no hace falta contrapropuesta.</summary>
public class RecomendacionNoAplicableException : DomainException
{
    public RecomendacionNoAplicableException(string numeroSolicitud)
        : base($"La solicitud '{numeroSolicitud}' ya cabe en capacidad y aprueba con las condiciones solicitadas. No hace falta generar una recomendación.")
    {
    }
}

/// <summary>
/// La capacidad de pago no cabe o la evaluación no aprueba (Etapa 6 del flujo dispara
/// recomendación obligatoria), pero la solicitud no tiene una <c>PropuestaCredito</c> con
/// respuesta del analista registrada — no se puede aceptar a mano, saltándose el proceso de
/// recomendación/ajuste. El camino es: generar la contrapropuesta y resolverla (aceptarla,
/// mantener lo solicitado o ajustar a mano), o rechazar la solicitud. Si la capacidad ni
/// siquiera admite una recomendación viable (<see cref="CapacidadInsuficienteException"/>), no
/// existe condición aprobable y sólo queda el rechazo.
/// </summary>
public class AceptacionRequiereRecomendacionException : DomainException
{
    public AceptacionRequiereRecomendacionException(string numeroSolicitud)
        : base($"La solicitud '{numeroSolicitud}' no cabe en capacidad o no supera el umbral de aprobación. " +
               "No puede aceptarse sin antes resolver una recomendación (generar la contrapropuesta y aceptarla, " +
               "mantener lo solicitado o ajustarla a mano) — o rechazarla si no hay condición viable.")
    {
    }
}

/// <summary>El código de respuesta del analista no es uno de los tres válidos.</summary>
public class RespuestaAnalistaInvalidaException : DomainException
{
    public RespuestaAnalistaInvalidaException(string respuesta)
        : base($"'{respuesta}' no es una respuesta válida. Use 'Acepto', 'MantuvoLoSolicitado' o 'AjustoAMano'.")
    {
    }
}

/// <summary>AjustoAMano exige las condiciones ajustadas en el cuerpo de la petición.</summary>
public class AjusteManualRequeridoException : DomainException
{
    public AjusteManualRequeridoException()
        : base("La respuesta 'AjustoAMano' exige enviar las condiciones ajustadas (monto, plazo, tasa).")
    {
    }
}

/// <summary>
/// Toda decisión manual sobre el motor —el Criterio del Analista en 'CON_RESERVAS', o cualquier
/// sobrescritura de un indicador automático— exige dejar el motivo por escrito.
/// </summary>
public class JustificacionRequeridaException : DomainException
{
    public JustificacionRequeridaException(string contexto = "Esta operación")
        : base($"{contexto} exige una justificación no vacía.")
    {
    }
}

/// <summary>Un porcentaje o tope de la política de crédito quedó fuera de su rango válido.</summary>
public class PoliticaCreditoInvalidaException : DomainException
{
    public PoliticaCreditoInvalidaException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>Ya existe una razón de rechazo activa con ese nombre (catálogo configurable, Fase 12).</summary>
public class RazonRechazoDuplicadaException : DomainException
{
    public RazonRechazoDuplicadaException(string nombre)
        : base($"Ya existe una razón de rechazo registrada con el nombre '{nombre}'.")
    {
    }
}

/// <summary>No se puede eliminar una razón de rechazo que ya está referenciada por al menos una solicitud rechazada.</summary>
public class RazonRechazoEnUsoException : DomainException
{
    public RazonRechazoEnUsoException(int id)
        : base($"La razón de rechazo '{id}' está en uso por al menos una solicitud y no puede eliminarse.")
    {
    }
}

/// <summary>Ya existe un usuario con ese nombre de usuario, email o código de empleado (Fase 14 — Usuarios y roles).</summary>
public class UsuarioDuplicadoException : DomainException
{
    public UsuarioDuplicadoException(string campo, string valor)
        : base($"Ya existe un usuario registrado con {campo} '{valor}'.")
    {
    }
}

/// <summary>Se intentó referenciar un Id de Rol que no existe en el catálogo.</summary>
public class RolInexistenteException : DomainException
{
    public RolInexistenteException(int id)
        : base($"No existe el rol con id '{id}'.")
    {
    }
}

/// <summary>Se intentó referenciar un Id de Permiso que no existe en el catálogo.</summary>
public class PermisoInexistenteException : DomainException
{
    public PermisoInexistenteException(int id)
        : base($"No existe el permiso con id '{id}'.")
    {
    }
}

/// <summary>
/// La nueva versión del modelo de scoring propuesta no cumple sus invariantes: tramos con
/// huecos/solapamiento, bandas de riesgo sin cobertura completa de 0-100, o intentó tocar un
/// campo cableado al motor (variable agregada/quitada, Código, TipoResolucion, TipoDato,
/// ReglaAplicabilidad, OrigenDato).
/// </summary>
public class ModeloScoringInvalidoException : DomainException
{
    public ModeloScoringInvalidoException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>Ya existe un registro activo con ese código/nombre en el catálogo — reutilizada por
/// los mantenimientos de Producto, Cargo/Seguro, Empresa proveedora y Rol (todos catálogos
/// administrables desde la UI con la misma regla de unicidad).</summary>
public class CodigoDuplicadoException : DomainException
{
    public CodigoDuplicadoException(string entidad, string codigo)
        : base($"Ya existe {entidad} registrado con el código/nombre '{codigo}'.")
    {
    }
}

/// <summary>El recurso está referenciado por al menos un registro dependiente y no puede
/// eliminarse/inactivarse de la forma solicitada.</summary>
public class RecursoEnUsoException : DomainException
{
    public RecursoEnUsoException(string entidad, object id)
        : base($"{entidad} '{id}' está en uso y no puede eliminarse.")
    {
    }
}

/// <summary>Un rango enviado por el cliente (monto mín/máx, plazo mín/máx) no cumple la relación
/// mínimo ≤ máximo — se valida antes del INSERT para devolver un 400 claro en vez de dejar que
/// reviente el CHECK constraint de la base con un error de SQL crudo.</summary>
public class RangoInvalidoException : DomainException
{
    public RangoInvalidoException(string mensaje) : base(mensaje)
    {
    }
}

/// <summary>TipoPersona y TipoDocumento/datos personales del Cliente no son consistentes entre
/// sí — física con RNC como documento, jurídica con cédula/pasaporte, o física sin fecha de
/// nacimiento/sexo/estado civil. Se valida antes del INSERT/UPDATE por la misma razón que
/// RangoInvalidoException: el CHECK de la base lo bloquearía igual, pero con un error crudo.</summary>
public class TipoPersonaInconsistenteException : DomainException
{
    public TipoPersonaInconsistenteException(string mensaje) : base(mensaje)
    {
    }
}
