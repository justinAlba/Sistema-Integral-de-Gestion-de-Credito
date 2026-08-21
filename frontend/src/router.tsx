import { createBrowserRouter } from 'react-router'
import { AppLayout } from './components/layout/AppLayout'
import { RutaProtegida } from './components/RutaProtegida'
import { LoginPage } from './pages/LoginPage'
import { DashboardPage } from './pages/DashboardPage'
import { ClientesListPage } from './pages/clientes/ClientesListPage'
import { ClienteDetallePage } from './pages/clientes/ClienteDetallePage'
import { SolicitudesListPage } from './pages/solicitudes/SolicitudesListPage'
import { SolicitudDetallePage } from './pages/solicitudes/SolicitudDetallePage'
import { EvaluacionesListPage } from './pages/evaluaciones/EvaluacionesListPage'
import { EvaluacionDetallePage } from './pages/evaluaciones/EvaluacionDetallePage'
import { ConfiguracionScoringPage } from './pages/evaluaciones/ConfiguracionScoringPage'
import { HistorialScoringPage } from './pages/evaluaciones/HistorialScoringPage'
import { VersionScoringDetallePage } from './pages/evaluaciones/VersionScoringDetallePage'
import { PrestamosListPage } from './pages/prestamos/PrestamosListPage'
import { PrestamoDetallePage } from './pages/prestamos/PrestamoDetallePage'
import { DesembolsosListPage } from './pages/desembolsos/DesembolsosListPage'
import { DesembolsoFormPage } from './pages/desembolsos/DesembolsoFormPage'
import { PagosCobranzaListPage } from './pages/pagosCobranza/PagosCobranzaListPage'
import { RenegociacionPage } from './pages/RenegociacionPage'
import { ProductosPage } from './pages/ProductosPage'
import { DestinosCreditoPage } from './pages/DestinosCreditoPage'
import { ReporteriaPage } from './pages/reporteria/ReporteriaPage'
import { HistoricoDesembolsosPage } from './pages/reporteria/HistoricoDesembolsosPage'
import { HistoricoActividadesPage } from './pages/reporteria/HistoricoActividadesPage'
import { AdministracionPage } from './pages/AdministracionPage'
import { PoliticaCreditoPage } from './pages/administracion/PoliticaCreditoPage'
import { RazonesRechazoPage } from './pages/administracion/RazonesRechazoPage'
import { UsuariosPage } from './pages/administracion/UsuariosPage'
import { RolesPermisosPage } from './pages/administracion/RolesPermisosPage'
import { CargosSegurosPage } from './pages/administracion/CargosSegurosPage'
import { ConsultasExternasPage } from './pages/consultasExternas/ConsultasExternasPage'

/**
 * Rutas del sistema. Todas cuelgan de AppLayout (sidebar + header + Outlet).
 * Los paths coinciden 1:1 con components/layout/nav-items.ts.
 *
 */
export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  {
    // Ruta sin path propio: sólo exige sesión antes de dejar pasar a AppLayout.
    element: <RutaProtegida />,
    children: [
      {
        path: '/',
        element: <AppLayout />,
        children: [
          { index: true, element: <DashboardPage /> },

          { path: 'clientes', element: <ClientesListPage /> },
          { path: 'clientes/:id', element: <ClienteDetallePage /> },

          { path: 'solicitudes', element: <SolicitudesListPage /> },
          { path: 'solicitudes/:id', element: <SolicitudDetallePage /> },

          { path: 'evaluaciones', element: <EvaluacionesListPage /> },
          // Proceso estratégico — motor de capacidad de pago y scoring, en
          // pestañas dentro del detalle de la evaluación (buró, capacidad,
          // evaluación, recomendación). Ver docs/FLUJO-Solicitud-Credito.md.
          { path: 'evaluaciones/:id', element: <EvaluacionDetallePage /> },

          { path: 'prestamos', element: <PrestamosListPage /> },
          { path: 'prestamos/:id', element: <PrestamoDetallePage /> },

          { path: 'desembolsos', element: <DesembolsosListPage /> },
          { path: 'desembolsos/:id', element: <DesembolsoFormPage /> },

          { path: 'pagos-cobranza', element: <PagosCobranzaListPage /> },

          { path: 'renegociacion', element: <RenegociacionPage /> },
          { path: 'productos', element: <ProductosPage /> },

          { path: 'consultas-externas', element: <ConsultasExternasPage /> },

          { path: 'reporteria', element: <ReporteriaPage /> },
          { path: 'reporteria/desembolsos', element: <HistoricoDesembolsosPage /> },
          { path: 'reporteria/actividades', element: <HistoricoActividadesPage /> },

          { path: 'administracion', element: <AdministracionPage /> },
          { path: 'administracion/politica-credito', element: <PoliticaCreditoPage /> },
          { path: 'administracion/razones-rechazo', element: <RazonesRechazoPage /> },
          { path: 'administracion/usuarios', element: <UsuariosPage /> },
          { path: 'administracion/roles', element: <RolesPermisosPage /> },
          { path: 'administracion/cargos-seguros', element: <CargosSegurosPage /> },
          { path: 'administracion/scoring', element: <ConfiguracionScoringPage /> },
          { path: 'administracion/destinos-credito', element: <DestinosCreditoPage /> },
          { path: 'administracion/scoring/historial', element: <HistorialScoringPage /> },
          { path: 'administracion/scoring/historial/:version', element: <VersionScoringDetallePage /> },
        ],
      },
    ],
  },
])
