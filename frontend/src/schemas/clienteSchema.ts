import { z } from 'zod'
import {
  EstadoCivil,
  EstadoCliente,
  Sexo,
  SituacionLaboral,
  TipoDocumentoIdentidad,
  TipoPep,
  TipoPersona,
  TipoRelacionEmpresa,
} from '../types/cliente'

const optionalText = (max: number) =>
  z
    .string()
    .max(max)
    .optional()
    .or(z.literal(''))
    .transform((value) => (value ? value : undefined))

const actividadEconomicaSchema = z
  .object({
    situacionLaboral: z.nativeEnum(SituacionLaboral),
    nombreEmpresaEmpleador: optionalText(150),
    cargoOcupacion: optionalText(100),
    tiempoLaborandoMeses: z.coerce.number().min(0).max(720).optional(),
    telefonoEmpleador: optionalText(20),
    nombreNegocioPropio: optionalText(150),
    tipoNegocio: optionalText(100),
    tiempoNegocioMeses: z.coerce.number().min(0).max(720).optional(),
    ingresoMensual: z.coerce.number().min(0, 'El ingreso mensual no puede ser negativo'),
    otrosIngresosMensuales: z.coerce.number().min(0).default(0),
    gastosMensualesEstimados: z.coerce.number().min(0).default(0),
    tieneAhorros: z.boolean().default(false),
    montoAhorros: z.coerce.number().min(0).optional(),
    recibeRemesas: z.boolean().default(false),
    montoRemesasMensual: z.coerce.number().min(0).optional(),
    cantidadDependientes: z.coerce.number().int().min(0).max(30).default(0),

    // Patrimonio declarado — hallazgo Advansys/PR_SOLI, ver docs/ANALISIS-FinancRVB-vs-SIGEC.md §3.1.
    activoEfectivo: z.coerce.number().min(0).default(0),
    activoMueble: z.coerce.number().min(0).default(0),
    activoInmueble: z.coerce.number().min(0).default(0),
    pasivoObligatorio: z.coerce.number().min(0).default(0),
    pasivoHipotecario: z.coerce.number().min(0).default(0),
    pasivoOtro: z.coerce.number().min(0).default(0),
    gastoVivienda: z.coerce.number().min(0).default(0),
    tipoViviendaId: z.coerce.number().int().positive().optional(),
  })
  .superRefine((data, ctx) => {
    if (data.situacionLaboral === SituacionLaboral.Empleado && !data.nombreEmpresaEmpleador) {
      ctx.addIssue({
        code: 'custom',
        path: ['nombreEmpresaEmpleador'],
        message: 'Requerido para situación laboral Empleado',
      })
    }
    if (data.situacionLaboral === SituacionLaboral.Independiente && !data.nombreNegocioPropio) {
      ctx.addIssue({
        code: 'custom',
        path: ['nombreNegocioPropio'],
        message: 'Requerido para situación laboral Independiente',
      })
    }
  })

const empresaParticipacionSchema = z.object({
  nombreEmpresa: z.string().min(1, 'Requerido').max(150),
  rnc: optionalText(20),
  tipoRelacion: z.nativeEnum(TipoRelacionEmpresa),
  porcentajeParticipacion: z.coerce.number().min(0).max(100).optional(),
  actividadEmpresa: optionalText(150),
})

export const clienteFormSchema = z
  .object({
    /** Física (individuo) o jurídica (empresa) — decide qué del resto es obligatorio y con qué
     * documento se registra. Ver docs/ANALISIS-FinancRVB-vs-SIGEC.md §1. */
    tipoPersona: z.nativeEnum(TipoPersona).default(TipoPersona.Fisica),
    tipoDocumento: z.nativeEnum(TipoDocumentoIdentidad),
    numeroDocumento: z.string().min(1, 'Requerido').max(20),
    /** Nombres (física) o razón social (jurídica). */
    nombres: z.string().min(1, 'Requerido').max(150),
    /** Sólo aplica a física — se valida como requerido en el superRefine de abajo. */
    apellidos: optionalText(150),
    /** Sólo aplica a física — se valida como requerido en el superRefine de abajo. */
    fechaNacimiento: optionalText(10),
    /** Sólo aplica a física — se valida como requerido en el superRefine de abajo. */
    sexo: z.nativeEnum(Sexo).optional(),
    nacionalidad: z.string().min(1, 'Requerido').max(80),
    /** Sólo aplica a física — se valida como requerido en el superRefine de abajo. */
    estadoCivil: z.nativeEnum(EstadoCivil).optional(),

    telefono: z.string().min(1, 'Requerido').max(20),
    telefonoAlterno: optionalText(20),
    email: z
      .string()
      .email('Correo inválido')
      .max(150)
      .optional()
      .or(z.literal(''))
      .transform((value) => (value ? value : undefined)),

    provincia: z.string().min(1, 'Requerido').max(80),
    municipio: z.string().min(1, 'Requerido').max(80),
    sector: optionalText(80),
    direccion: z.string().min(1, 'Requerido').max(250),

    conyugeNombres: optionalText(150),
    conyugeApellidos: optionalText(150),
    conyugeDocumento: optionalText(20),
    conyugeTelefono: optionalText(20),
    conyugeOcupacion: optionalText(150),

    estado: z.nativeEnum(EstadoCliente).default(EstadoCliente.Activo),

    // Cumplimiento KYC/AML — hallazgo Advansys/GE_CLIE, ver docs/ANALISIS-FinancRVB-vs-SIGEC.md §2.2.
    rnc: optionalText(15),
    esPep: z.boolean().default(false),
    tipoPep: z.nativeEnum(TipoPep).optional(),
    administraFondosPublicos: z.boolean().default(false),
    fechaInicioExposicionPep: optionalText(10),
    fechaFinExposicionPep: optionalText(10),
    esGubernamental: z.boolean().default(false),
    categoriaRiesgoId: z.coerce.number().int().positive().optional(),
    limiteCredito: z.coerce.number().min(0).optional(),

    actividadEconomica: actividadEconomicaSchema,
    empresasParticipacion: z.array(empresaParticipacionSchema).default([]),
  })
  .superRefine((data, ctx) => {
    const esFisica = data.tipoPersona === TipoPersona.Fisica

    if (esFisica) {
      if (!data.apellidos) {
        ctx.addIssue({ code: 'custom', path: ['apellidos'], message: 'Requerido para persona física' })
      }
      if (!data.fechaNacimiento) {
        ctx.addIssue({ code: 'custom', path: ['fechaNacimiento'], message: 'Requerido para persona física' })
      }
      if (!data.sexo) {
        ctx.addIssue({ code: 'custom', path: ['sexo'], message: 'Requerido para persona física' })
      }
      if (!data.estadoCivil) {
        ctx.addIssue({ code: 'custom', path: ['estadoCivil'], message: 'Requerido para persona física' })
      }
      if (data.tipoDocumento === TipoDocumentoIdentidad.Rnc) {
        ctx.addIssue({
          code: 'custom',
          path: ['tipoDocumento'],
          message: 'Una persona física no puede tener RNC como tipo de documento — usa cédula o pasaporte',
        })
      }
    } else if (data.tipoDocumento !== TipoDocumentoIdentidad.Rnc) {
      ctx.addIssue({
        code: 'custom',
        path: ['tipoDocumento'],
        message: 'Una persona jurídica debe registrarse con RNC',
      })
    }

    const requiereConyuge =
      esFisica && (data.estadoCivil === EstadoCivil.Casado || data.estadoCivil === EstadoCivil.UnionLibre)

    if (requiereConyuge && !data.conyugeNombres) {
      ctx.addIssue({
        code: 'custom',
        path: ['conyugeNombres'],
        message: 'Requerido cuando el estado civil es Casado(a) o Unión libre',
      })
    }
    if (requiereConyuge && !data.conyugeApellidos) {
      ctx.addIssue({
        code: 'custom',
        path: ['conyugeApellidos'],
        message: 'Requerido cuando el estado civil es Casado(a) o Unión libre',
      })
    }
    if (data.esPep && !data.tipoPep) {
      ctx.addIssue({
        code: 'custom',
        path: ['tipoPep'],
        message: 'Requerido cuando el cliente es PEP',
      })
    }
  })

/** Forma "limpia" ya validada/transformada — lo que se envía a la API. */
export type ClienteFormValues = z.output<typeof clienteFormSchema>
/** Forma cruda que maneja el formulario antes de validar (react-hook-form). */
export type ClienteFormInput = z.input<typeof clienteFormSchema>
