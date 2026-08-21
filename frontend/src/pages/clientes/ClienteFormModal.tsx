import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router'
import { useForm, useFieldArray } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { useMutation, useQuery } from '@tanstack/react-query'
import { Plus, Trash2, User, ShieldCheck, MapPin, Briefcase, Building2 } from 'lucide-react'
import { Button, Card, Input, Modal, Select, Tabs } from '../../components/ui'
import type { TabItem } from '../../components/ui'
import type { FieldErrors } from 'react-hook-form'
import { useCliente } from '../../hooks/useCliente'
import { useActualizarCliente, useCrearCliente } from '../../hooks/useGuardarCliente'
import { getApiErrorMessage } from '../../services/apiError'
import { catalogosService } from '../../services/catalogosService'
import { identidadService } from '../../services/identidadService'
import {
  clienteFormSchema,
  type ClienteFormInput,
  type ClienteFormValues,
} from '../../schemas/clienteSchema'
import {
  EstadoCivil,
  EstadoCliente,
  PROVINCIAS_RD,
  Sexo,
  SituacionLaboral,
  TipoDocumentoIdentidad,
  TipoPersona,
  TipoRelacionEmpresa,
  estadoCivilLabels,
  estadoClienteLabels,
  sexoLabels,
  situacionLaboralLabels,
  tipoDocumentoLabels,
  tipoPepLabels,
  tipoPersonaLabels,
  tiposDocumentoPorPersona,
  tipoRelacionEmpresaLabels,
  type Cliente,
} from '../../types/cliente'

const defaultValues: ClienteFormInput = {
  tipoPersona: TipoPersona.Fisica,
  tipoDocumento: TipoDocumentoIdentidad.Cedula,
  numeroDocumento: '',
  nombres: '',
  apellidos: '',
  fechaNacimiento: '',
  sexo: Sexo.Femenino,
  nacionalidad: 'Dominicana',
  estadoCivil: EstadoCivil.Soltero,
  telefono: '',
  telefonoAlterno: undefined,
  email: undefined,
  provincia: '',
  municipio: '',
  sector: undefined,
  direccion: '',
  conyugeNombres: undefined,
  conyugeApellidos: undefined,
  conyugeDocumento: undefined,
  conyugeTelefono: undefined,
  conyugeOcupacion: undefined,
  estado: EstadoCliente.Activo,
  rnc: undefined,
  esPep: false,
  tipoPep: undefined,
  administraFondosPublicos: false,
  fechaInicioExposicionPep: undefined,
  fechaFinExposicionPep: undefined,
  esGubernamental: false,
  categoriaRiesgoId: undefined,
  limiteCredito: undefined,
  actividadEconomica: {
    situacionLaboral: SituacionLaboral.Empleado,
    nombreEmpresaEmpleador: undefined,
    cargoOcupacion: undefined,
    tiempoLaborandoMeses: undefined,
    telefonoEmpleador: undefined,
    nombreNegocioPropio: undefined,
    tipoNegocio: undefined,
    tiempoNegocioMeses: undefined,
    ingresoMensual: 0,
    otrosIngresosMensuales: 0,
    gastosMensualesEstimados: 0,
    tieneAhorros: false,
    montoAhorros: undefined,
    recibeRemesas: false,
    montoRemesasMensual: undefined,
    cantidadDependientes: 0,
    activoEfectivo: 0,
    activoMueble: 0,
    activoInmueble: 0,
    pasivoObligatorio: 0,
    pasivoHipotecario: 0,
    pasivoOtro: 0,
    gastoVivienda: 0,
    tipoViviendaId: undefined,
  },
  empresasParticipacion: [],
}

function mapClienteToFormValues(cliente: Cliente): ClienteFormInput {
  return {
    tipoPersona: cliente.tipoPersona,
    tipoDocumento: cliente.tipoDocumento,
    numeroDocumento: cliente.numeroDocumento,
    nombres: cliente.nombres,
    apellidos: cliente.apellidos || undefined,
    fechaNacimiento: cliente.fechaNacimiento ?? undefined,
    sexo: cliente.sexo ?? undefined,
    nacionalidad: cliente.nacionalidad,
    estadoCivil: cliente.estadoCivil ?? undefined,
    telefono: cliente.telefono,
    telefonoAlterno: cliente.telefonoAlterno ?? undefined,
    email: cliente.email ?? undefined,
    provincia: cliente.provincia,
    municipio: cliente.municipio,
    sector: cliente.sector ?? undefined,
    direccion: cliente.direccion,
    rnc: cliente.rnc ?? undefined,
    esPep: cliente.esPep,
    tipoPep: cliente.tipoPep ?? undefined,
    administraFondosPublicos: cliente.administraFondosPublicos,
    fechaInicioExposicionPep: cliente.fechaInicioExposicionPep ?? undefined,
    fechaFinExposicionPep: cliente.fechaFinExposicionPep ?? undefined,
    esGubernamental: cliente.esGubernamental,
    categoriaRiesgoId: cliente.categoriaRiesgoId ?? undefined,
    limiteCredito: cliente.limiteCredito ?? undefined,
    conyugeNombres: cliente.conyugeNombres ?? undefined,
    conyugeApellidos: cliente.conyugeApellidos ?? undefined,
    conyugeDocumento: cliente.conyugeDocumento ?? undefined,
    conyugeTelefono: cliente.conyugeTelefono ?? undefined,
    conyugeOcupacion: cliente.conyugeOcupacion ?? undefined,
    estado: cliente.estado,
    actividadEconomica: cliente.actividadEconomica
      ? {
          situacionLaboral: cliente.actividadEconomica.situacionLaboral,
          nombreEmpresaEmpleador: cliente.actividadEconomica.nombreEmpresaEmpleador ?? undefined,
          cargoOcupacion: cliente.actividadEconomica.cargoOcupacion ?? undefined,
          tiempoLaborandoMeses: cliente.actividadEconomica.tiempoLaborandoMeses ?? undefined,
          telefonoEmpleador: cliente.actividadEconomica.telefonoEmpleador ?? undefined,
          nombreNegocioPropio: cliente.actividadEconomica.nombreNegocioPropio ?? undefined,
          tipoNegocio: cliente.actividadEconomica.tipoNegocio ?? undefined,
          tiempoNegocioMeses: cliente.actividadEconomica.tiempoNegocioMeses ?? undefined,
          ingresoMensual: cliente.actividadEconomica.ingresoMensual,
          otrosIngresosMensuales: cliente.actividadEconomica.otrosIngresosMensuales,
          gastosMensualesEstimados: cliente.actividadEconomica.gastosMensualesEstimados,
          tieneAhorros: cliente.actividadEconomica.tieneAhorros,
          montoAhorros: cliente.actividadEconomica.montoAhorros ?? undefined,
          recibeRemesas: cliente.actividadEconomica.recibeRemesas,
          montoRemesasMensual: cliente.actividadEconomica.montoRemesasMensual ?? undefined,
          cantidadDependientes: cliente.actividadEconomica.cantidadDependientes,
          activoEfectivo: cliente.actividadEconomica.activoEfectivo,
          activoMueble: cliente.actividadEconomica.activoMueble,
          activoInmueble: cliente.actividadEconomica.activoInmueble,
          pasivoObligatorio: cliente.actividadEconomica.pasivoObligatorio,
          pasivoHipotecario: cliente.actividadEconomica.pasivoHipotecario,
          pasivoOtro: cliente.actividadEconomica.pasivoOtro,
          gastoVivienda: cliente.actividadEconomica.gastoVivienda,
          tipoViviendaId: cliente.actividadEconomica.tipoViviendaId ?? undefined,
        }
      : defaultValues.actividadEconomica,
    empresasParticipacion: cliente.empresasParticipacion.map((empresa) => ({
      nombreEmpresa: empresa.nombreEmpresa,
      rnc: empresa.rnc ?? undefined,
      tipoRelacion: empresa.tipoRelacion,
      porcentajeParticipacion: empresa.porcentajeParticipacion ?? undefined,
      actividadEmpresa: empresa.actividadEmpresa ?? undefined,
    })),
  }
}

interface ClienteFormModalProps {
  /** `null` = alta de cliente nuevo; un id = edición del expediente existente. */
  clienteId: string | null
  onClose: () => void
}

/**
 * Alta/edición de cliente en un modal (antes era una pantalla completa en `/clientes/nuevo` y
 * `/clientes/:id/editar`) — mismo patrón que `UsuarioModal`. Al crear, navega al expediente del
 * cliente recién creado (igual que antes); al editar, sólo cierra el modal — ya estamos en su
 * expediente y la invalidación de queries del hook de mutación refresca los datos in-place.
 */
export function ClienteFormModal({ clienteId, onClose }: ClienteFormModalProps) {
  const esEdicion = clienteId !== null
  const navigate = useNavigate()
  const [tabActiva, setTabActiva] = useState('personal')

  const { data: clienteExistente, isLoading: cargandoCliente } = useCliente(clienteId ?? undefined)
  const crearCliente = useCrearCliente()
  const actualizarCliente = useActualizarCliente(clienteId ?? '')

  const { data: categoriasRiesgo } = useQuery({
    queryKey: ['categorias-riesgo-cliente'],
    queryFn: () => catalogosService.categoriasRiesgoCliente(),
  })
  const { data: tiposVivienda } = useQuery({
    queryKey: ['tipos-vivienda'],
    queryFn: () => catalogosService.tiposVivienda(),
  })

  const {
    register,
    control,
    handleSubmit,
    reset,
    watch,
    setValue,
    formState: { errors },
  } = useForm<ClienteFormInput, unknown, ClienteFormValues>({
    resolver: zodResolver(clienteFormSchema),
    defaultValues,
  })

  useEffect(() => {
    if (clienteExistente) {
      reset(mapClienteToFormValues(clienteExistente))
    }
  }, [clienteExistente, reset])

  const { fields, append, remove } = useFieldArray({
    control,
    name: 'empresasParticipacion',
  })

  const tipoPersona = watch('tipoPersona')
  const tipoDocumento = watch('tipoDocumento')

  // Etapa 0 del flujo (docs/FLUJO-Solicitud-Credito.md): dígito verificador local (módulo 10) +
  // JCE, bloqueante antes de esta sesión sólo en el papel — el endpoint existía sin UI que lo
  // llamara (ver docs/AUDITORIA-Capacidades-API-sin-UI.md §4). Se valida al salir del campo,
  // como advertencia — no bloquea el guardado, porque el módulo 10 es sólo aplicable a cédula
  // dominicana y no debe frenar el alta de un extranjero con pasaporte o de un RNC.
  const validarCedula = useMutation({
    mutationFn: (numeroCedula: string) => identidadService.validarCedula(numeroCedula, clienteId),
  })
  const { onBlur: onBlurNumeroDocumentoRhf, ...registroNumeroDocumento } = register('numeroDocumento')
  function handleBlurNumeroDocumento(e: React.FocusEvent<HTMLInputElement>) {
    onBlurNumeroDocumentoRhf(e)
    const numero = e.target.value.trim()
    if (tipoDocumento === TipoDocumentoIdentidad.Cedula && numero) {
      validarCedula.mutate(numero)
    }
  }
  const estadoCivil = watch('estadoCivil')
  const situacionLaboral = watch('actividadEconomica.situacionLaboral')
  const esPep = watch('esPep')
  const esFisica = tipoPersona === TipoPersona.Fisica
  const requiereConyuge = esFisica && (estadoCivil === EstadoCivil.Casado || estadoCivil === EstadoCivil.UnionLibre)

  // Al cambiar el tipo de persona, el tipo de documento vigente puede dejar de tener sentido
  // (RNC para física, cédula/pasaporte para jurídica) — se cambia al primero válido del nuevo
  // tipo en vez de dejar una combinación que el submit rechazaría.
  const cambiarTipoPersona = (nuevo: TipoPersona) => {
    setValue('tipoPersona', nuevo)
    setValue('tipoDocumento', tiposDocumentoPorPersona[nuevo][0])
  }

  const mutacion = esEdicion ? actualizarCliente : crearCliente

  // Qué campo (top-level de react-hook-form) vive en cada pestaña — para saltar a la primera
  // pestaña con error si el submit falla en una que no es la visible.
  const camposPorPestana: Record<string, (keyof ClienteFormInput)[]> = {
    personal: [
      'tipoDocumento', 'numeroDocumento', 'nombres', 'apellidos', 'fechaNacimiento', 'sexo',
      'nacionalidad', 'estadoCivil', 'estado', 'conyugeNombres', 'conyugeApellidos',
      'conyugeDocumento', 'conyugeTelefono', 'conyugeOcupacion',
    ],
    cumplimiento: [
      'rnc', 'categoriaRiesgoId', 'limiteCredito', 'esGubernamental', 'esPep', 'tipoPep',
      'administraFondosPublicos', 'fechaInicioExposicionPep', 'fechaFinExposicionPep',
    ],
    contacto: ['telefono', 'telefonoAlterno', 'email', 'provincia', 'municipio', 'sector', 'direccion'],
    actividad: ['actividadEconomica'],
    empresas: ['empresasParticipacion'],
  }

  function irAPrimeraPestanaConError(errores: FieldErrors<ClienteFormInput>) {
    const camposConError = Object.keys(errores)
    const pestana = Object.entries(camposPorPestana).find(([, campos]) =>
      campos.some((c) => camposConError.includes(c)),
    )
    if (pestana) setTabActiva(pestana[0])
  }

  const onSubmit = handleSubmit(
    (values) => {
      mutacion.mutate(values, {
        onSuccess: (cliente) => (esEdicion ? onClose() : navigate(`/clientes/${cliente.id}`)),
      })
    },
    irAPrimeraPestanaConError,
  )

  return (
    <Modal title={esEdicion ? 'Editar cliente' : 'Nuevo cliente'} onClose={onClose} size="4xl">
      {esEdicion && cargandoCliente ? (
        <p className="text-sm text-navy-500 dark:text-gray-400">Cargando cliente…</p>
      ) : (
        <form onSubmit={onSubmit} className="flex flex-col gap-6">
          <p className="text-sm text-navy-500 dark:text-gray-400">
            Expediente KYC completo. Los campos marcados alimentan el motor de scoring.
          </p>

          {mutacion.isError && (
            <div className="rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-800 dark:border-red-900 dark:bg-red-950/40 dark:text-red-300">
              {getApiErrorMessage(mutacion.error, 'No se pudo guardar el cliente.')}
            </div>
          )}

          {(() => {
            const tabPersonal: TabItem = {
              id: 'personal',
              label: 'Datos personales',
              icon: <User size={14} />,
              content: (
                <div className="flex flex-col gap-6">
                  <div>
                    <div className="mb-4 flex flex-col gap-1.5">
                      <span className="text-sm font-medium text-navy-900 dark:text-gray-200">Tipo de persona</span>
                      <div className="inline-flex w-fit rounded-md border border-navy-100 p-0.5 dark:border-gray-700">
                        {Object.entries(tipoPersonaLabels).map(([value, label]) => {
                          const activo = tipoPersona === Number(value)
                          return (
                            <button
                              key={value}
                              type="button"
                              onClick={() => cambiarTipoPersona(Number(value) as TipoPersona)}
                              className={`rounded px-4 py-1.5 text-sm font-medium transition-colors ${
                                activo
                                  ? 'bg-navy-800 text-white dark:bg-navy-600'
                                  : 'text-navy-600 hover:bg-navy-50 dark:text-gray-300 dark:hover:bg-gray-800'
                              }`}
                            >
                              {label}
                            </button>
                          )
                        })}
                      </div>
                    </div>

                    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
                      <Select label="Tipo de documento" {...register('tipoDocumento', { valueAsNumber: true })}>
                        {tiposDocumentoPorPersona[tipoPersona ?? TipoPersona.Fisica].map((tipo) => (
                          <option key={tipo} value={tipo}>
                            {tipoDocumentoLabels[tipo]}
                          </option>
                        ))}
                      </Select>
                      <Input
                        label={esFisica ? 'Número de documento' : 'RNC'}
                        {...registroNumeroDocumento}
                        onBlur={handleBlurNumeroDocumento}
                        error={errors.numeroDocumento?.message}
                        helperText={
                          !errors.numeroDocumento && tipoDocumento === TipoDocumentoIdentidad.Cedula && validarCedula.data
                            ? validarCedula.data.digitoVerificadorValido
                              ? validarCedula.data.vigenteEnJce === false
                                ? 'Dígito verificador válido; no vigente en la JCE.'
                                : 'Dígito verificador válido.'
                              : 'Dígito verificador inválido — revisa el número de cédula.'
                            : undefined
                        }
                      />
                      <Input
                        label={esFisica ? 'Nombres' : 'Razón social'}
                        {...register('nombres')}
                        error={errors.nombres?.message}
                      />
                      {esFisica && (
                        <>
                          <Input label="Apellidos" {...register('apellidos')} error={errors.apellidos?.message} />
                          <Input
                            label="Fecha de nacimiento"
                            type="date"
                            {...register('fechaNacimiento')}
                            error={errors.fechaNacimiento?.message}
                          />
                          <Select label="Sexo" {...register('sexo', { valueAsNumber: true })} error={errors.sexo?.message}>
                            <option value="">Selecciona…</option>
                            {Object.entries(sexoLabels).map(([value, label]) => (
                              <option key={value} value={value}>
                                {label}
                              </option>
                            ))}
                          </Select>
                        </>
                      )}
                      <Input
                        label="Nacionalidad"
                        {...register('nacionalidad')}
                        error={errors.nacionalidad?.message}
                      />
                      {esFisica && (
                        <Select
                          label="Estado civil"
                          {...register('estadoCivil', { valueAsNumber: true })}
                          error={errors.estadoCivil?.message}
                        >
                          <option value="">Selecciona…</option>
                          {Object.entries(estadoCivilLabels).map(([value, label]) => (
                            <option key={value} value={value}>
                              {label}
                            </option>
                          ))}
                        </Select>
                      )}
                      {esEdicion && (
                        <Select label="Estado del cliente" {...register('estado', { valueAsNumber: true })}>
                          {Object.entries(estadoClienteLabels).map(([value, label]) => (
                            <option key={value} value={value}>
                              {label}
                            </option>
                          ))}
                        </Select>
                      )}
                    </div>
                  </div>

                  {requiereConyuge && (
                    <div className="border-t border-navy-100 pt-4 dark:border-gray-700">
                      <p className="mb-4 text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
                        Cónyuge
                      </p>
                      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
                        <Input
                          label="Nombres del cónyuge"
                          {...register('conyugeNombres')}
                          error={errors.conyugeNombres?.message}
                        />
                        <Input
                          label="Apellidos del cónyuge"
                          {...register('conyugeApellidos')}
                          error={errors.conyugeApellidos?.message}
                        />
                        <Input label="Documento del cónyuge" {...register('conyugeDocumento')} />
                        <Input label="Teléfono del cónyuge" {...register('conyugeTelefono')} />
                        <Input label="Ocupación del cónyuge" {...register('conyugeOcupacion')} />
                      </div>
                    </div>
                  )}
                </div>
              ),
            }

            const tabCumplimiento: TabItem = {
              id: 'cumplimiento',
              label: 'Cumplimiento (KYC/AML)',
              icon: <ShieldCheck size={14} />,
              content: (
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              {esFisica && (
                <Input
                  label="RNC (si aplica, además de la cédula)"
                  {...register('rnc')}
                  error={errors.rnc?.message}
                />
              )}
              <Select
                label="Categoría de riesgo"
                {...register('categoriaRiesgoId', { valueAsNumber: true })}
              >
                <option value="">Sin clasificar</option>
                {(categoriasRiesgo ?? []).map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.nombre}
                  </option>
                ))}
              </Select>
              <Input
                label="Límite de crédito (RD$)"
                type="number"
                step="0.01"
                {...register('limiteCredito')}
              />

              <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                <input type="checkbox" {...register('esGubernamental')} />
                Cliente gubernamental
              </label>
              <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                <input type="checkbox" {...register('esPep')} />
                Persona Expuesta Políticamente (PEP)
              </label>

              {esPep && (
                <>
                  <Select
                    label="Tipo de PEP"
                    {...register('tipoPep', { valueAsNumber: true })}
                    error={errors.tipoPep?.message}
                  >
                    <option value="">Selecciona…</option>
                    {Object.entries(tipoPepLabels).map(([value, label]) => (
                      <option key={value} value={value}>
                        {label}
                      </option>
                    ))}
                  </Select>
                  <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                    <input type="checkbox" {...register('administraFondosPublicos')} />
                    Administra fondos públicos
                  </label>
                  <div />
                  <Input
                    label="Inicio de exposición"
                    type="date"
                    {...register('fechaInicioExposicionPep')}
                  />
                  <Input label="Fin de exposición" type="date" {...register('fechaFinExposicionPep')} />
                </>
              )}
            </div>
              ),
            }

            const tabContacto: TabItem = {
              id: 'contacto',
              label: 'Contacto y localización',
              icon: <MapPin size={14} />,
              content: (
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              <Input label="Teléfono" {...register('telefono')} error={errors.telefono?.message} />
              <Input label="Teléfono alterno" {...register('telefonoAlterno')} />
              <Input
                label="Email"
                type="email"
                {...register('email')}
                error={errors.email?.message}
              />
              <Select label="Provincia" {...register('provincia')} error={errors.provincia?.message}>
                <option value="">Selecciona una provincia</option>
                {PROVINCIAS_RD.map((provincia) => (
                  <option key={provincia} value={provincia}>
                    {provincia}
                  </option>
                ))}
              </Select>
              <Input label="Municipio" {...register('municipio')} error={errors.municipio?.message} />
              <Input label="Sector" {...register('sector')} />
              <div className="sm:col-span-2 lg:col-span-3">
                <Input
                  label="Dirección"
                  {...register('direccion')}
                  error={errors.direccion?.message}
                />
              </div>
            </div>
              ),
            }

            const tabActividad: TabItem = {
              id: 'actividad',
              label: 'Actividad económica',
              icon: <Briefcase size={14} />,
              content: (
            <div className="flex flex-col gap-6">
            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
              <Select
                label="Situación laboral"
                {...register('actividadEconomica.situacionLaboral', { valueAsNumber: true })}
              >
                {Object.entries(situacionLaboralLabels).map(([value, label]) => (
                  <option key={value} value={value}>
                    {label}
                  </option>
                ))}
              </Select>

              {situacionLaboral === SituacionLaboral.Empleado && (
                <>
                  <Input
                    label="Empresa donde labora"
                    {...register('actividadEconomica.nombreEmpresaEmpleador')}
                    error={errors.actividadEconomica?.nombreEmpresaEmpleador?.message}
                  />
                  <Input
                    label="Cargo / ocupación"
                    {...register('actividadEconomica.cargoOcupacion')}
                  />
                  <Input
                    label="Tiempo laborando (meses)"
                    type="number"
                    {...register('actividadEconomica.tiempoLaborandoMeses')}
                  />
                  <Input
                    label="Teléfono del empleador"
                    {...register('actividadEconomica.telefonoEmpleador')}
                  />
                </>
              )}

              {situacionLaboral === SituacionLaboral.Independiente && (
                <>
                  <Input
                    label="Nombre del negocio propio"
                    {...register('actividadEconomica.nombreNegocioPropio')}
                    error={errors.actividadEconomica?.nombreNegocioPropio?.message}
                  />
                  <Input label="Tipo de negocio" {...register('actividadEconomica.tipoNegocio')} />
                  <Input
                    label="Tiempo operando (meses)"
                    type="number"
                    {...register('actividadEconomica.tiempoNegocioMeses')}
                  />
                </>
              )}

              <Input
                label="Ingreso mensual (RD$)"
                type="number"
                step="0.01"
                {...register('actividadEconomica.ingresoMensual')}
                error={errors.actividadEconomica?.ingresoMensual?.message}
              />
              <Input
                label="Otros ingresos mensuales (RD$)"
                type="number"
                step="0.01"
                {...register('actividadEconomica.otrosIngresosMensuales')}
              />
              <Input
                label="Gastos mensuales estimados (RD$)"
                type="number"
                step="0.01"
                {...register('actividadEconomica.gastosMensualesEstimados')}
              />
              <Input
                label="Cantidad de dependientes"
                type="number"
                {...register('actividadEconomica.cantidadDependientes')}
              />

              <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                <input type="checkbox" {...register('actividadEconomica.tieneAhorros')} />
                Tiene ahorros
              </label>
              <Input
                label="Monto de ahorros (RD$)"
                type="number"
                step="0.01"
                {...register('actividadEconomica.montoAhorros')}
              />

              <label className="flex items-center gap-2 text-sm text-navy-900 dark:text-gray-200">
                <input type="checkbox" {...register('actividadEconomica.recibeRemesas')} />
                Recibe remesas
              </label>
              <Input
                label="Monto de remesas mensual (RD$)"
                type="number"
                step="0.01"
                {...register('actividadEconomica.montoRemesasMensual')}
              />
            </div>

            <div className="flex flex-col gap-4 border-t border-navy-100 pt-4 dark:border-gray-700">
              <p className="text-xs font-semibold uppercase tracking-wide text-navy-500 dark:text-gray-400">
                Patrimonio declarado
              </p>
              <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
                <Input
                  label="Activo — efectivo (RD$)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.activoEfectivo')}
                />
                <Input
                  label="Activo — muebles (RD$)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.activoMueble')}
                />
                <Input
                  label="Activo — inmuebles (RD$)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.activoInmueble')}
                />
                <Input
                  label="Pasivo — obligatorio (RD$)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.pasivoObligatorio')}
                />
                <Input
                  label="Pasivo — hipotecario (RD$)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.pasivoHipotecario')}
                />
                <Input
                  label="Pasivo — otro (RD$)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.pasivoOtro')}
                />
                <Input
                  label="Gasto de vivienda (RD$, incluido en gastos mensuales)"
                  type="number"
                  step="0.01"
                  {...register('actividadEconomica.gastoVivienda')}
                />
                <Select
                  label="Tipo de vivienda"
                  {...register('actividadEconomica.tipoViviendaId', { valueAsNumber: true })}
                >
                  <option value="">Sin especificar</option>
                  {(tiposVivienda ?? []).map((t) => (
                    <option key={t.id} value={t.id}>
                      {t.nombre}
                    </option>
                  ))}
                </Select>
              </div>
            </div>
            </div>
              ),
            }

            const tabEmpresas: TabItem = {
              id: 'empresas',
              label: 'Empresas',
              icon: <Building2 size={14} />,
              content: (
            <div className="flex flex-col gap-4">
            <div className="flex justify-end">
              <Button
                type="button"
                variant="secondary"
                onClick={() =>
                  append({
                    nombreEmpresa: '',
                    rnc: undefined,
                    tipoRelacion: TipoRelacionEmpresa.Socio,
                    porcentajeParticipacion: undefined,
                    actividadEmpresa: undefined,
                  })
                }
              >
                <Plus size={16} />
                Agregar empresa
              </Button>
            </div>
            {fields.length === 0 ? (
              <p className="text-sm text-navy-500 dark:text-gray-400">
                El cliente no participa en ninguna empresa.
              </p>
            ) : (
              <div className="flex flex-col gap-4">
                {fields.map((field, index) => (
                  <div
                    key={field.id}
                    className="grid grid-cols-1 gap-4 rounded-md border border-navy-100 p-4 sm:grid-cols-2 lg:grid-cols-5 dark:border-gray-700"
                  >
                    <Input
                      label="Nombre de la empresa"
                      {...register(`empresasParticipacion.${index}.nombreEmpresa`)}
                      error={errors.empresasParticipacion?.[index]?.nombreEmpresa?.message}
                    />
                    <Input label="RNC" {...register(`empresasParticipacion.${index}.rnc`)} />
                    <Select
                      label="Tipo de relación"
                      {...register(`empresasParticipacion.${index}.tipoRelacion`, {
                        valueAsNumber: true,
                      })}
                    >
                      {Object.entries(tipoRelacionEmpresaLabels).map(([value, label]) => (
                        <option key={value} value={value}>
                          {label}
                        </option>
                      ))}
                    </Select>
                    <Input
                      label="% Participación"
                      type="number"
                      step="0.01"
                      {...register(`empresasParticipacion.${index}.porcentajeParticipacion`)}
                    />
                    <div className="flex items-end gap-2">
                      <div className="flex-1">
                        <Input
                          label="Actividad de la empresa"
                          {...register(`empresasParticipacion.${index}.actividadEmpresa`)}
                        />
                      </div>
                      <Button type="button" variant="danger" onClick={() => remove(index)}>
                        <Trash2 size={16} />
                      </Button>
                    </div>
                  </div>
                ))}
              </div>
            )}
            </div>
              ),
            }

            const tabsCliente: TabItem[] = [tabPersonal, tabCumplimiento, tabContacto, tabActividad, tabEmpresas]

            return (
              <Card>
                <Tabs
                  tabs={tabsCliente}
                  value={tabActiva}
                  onChange={setTabActiva}
                  contentClassName="min-h-[520px]"
                />
              </Card>
            )
          })()}

          <div className="flex justify-end gap-3 border-t border-navy-100 pt-4 dark:border-gray-700">
            <Button type="button" variant="secondary" onClick={onClose}>
              Cancelar
            </Button>
            <Button type="submit" disabled={mutacion.isPending}>
              {mutacion.isPending ? 'Guardando…' : 'Guardar cliente'}
            </Button>
          </div>
        </form>
      )}
    </Modal>
  )
}
