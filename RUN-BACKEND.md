# para compilar

Los dos comandos
API (backend):
Reemplazar por ruta de el proyeecto

cd C:\Proyecto\sigec-github
dotnet publish backend\SIGEC.API -c Release -o publish\backend

Quedara en la ruta: Reemplazar por ruta de el proyeecto
C:\Proyecto\sigec-github\publish\backend\


Web (frontend):
Reemplazar por ruta de el proyeecto

cd C:\Proyecto\sigec-github\frontend
npm run build

Quedara en la ruta: Reemplazar por ruta de el proyeecto
C:\Proyecto\sigec-github\frontend\dist\

Con esto esta listo para publicar en el IIS


# Cómo correr el backend de SIGEC

## Opción A — todo junto (recomendado)

Desde la raíz del repo:

```powershell
.\dev.ps1
```

Arranca backend **y** frontend, asignando el primer puerto libre desde 5076 (backend) y 5173
(frontend), y escribe `frontend/.env.local` con la URL real de la API. `Ctrl+C` detiene ambos.

```powershell
.\dev.ps1 -BackendPort 6000 -FrontendPort 4000   # puertos específicos
```

## Opción B — sólo el backend

```powershell
cd backend\SIGEC.API
dotnet run --launch-profile http
```

Por defecto levanta en el puerto de `Properties/launchSettings.json` (perfil `http`). Si querés
fijar el puerto a mano:

```powershell
$env:ASPNETCORE_URLS = "http://localhost:5076"
dotnet run --project backend\SIGEC.API --launch-profile http
```

Si corrés sólo el backend, actualizá `frontend/.env.local` a mano con
`VITE_API_BASE_URL=http://localhost:<puerto>/api` para que el frontend le apunte.

## Antes de la primera vez — base de datos

El backend usa `Server=MSI\SQL2022;Database=SIGEC` (`appsettings.Development.json`). Si la base
no existe todavía en esa instancia:

```powershell
dotnet ef database update --project backend\SIGEC.Infrastructure --startup-project backend\SIGEC.API
```

⚠️ La máquina también tiene una instancia vieja (`MSSQLSERVER`, SQL Server 2008 R2) — **no
usarla**, fue la causa de un bug de `OFFSET/FETCH` ya documentado. La cadena de conexión ya
apunta a la instancia correcta (`MSI\SQL2022`).

## Después de tocar el modelo (migraciones nuevas)

```powershell
cd backend
dotnet ef migrations add NombreDeLaMigracion --project SIGEC.Infrastructure --startup-project SIGEC.API
dotnet ef database update --project SIGEC.Infrastructure --startup-project SIGEC.API
```

## Verificar que compila

```powershell
dotnet build backend\SIGEC.slnx
```

Si da error de "no se pudo copiar SIGEC.API.exe... bloqueado por otro proceso": hay una instancia
de `dev.ps1` o `dotnet run` corriendo — cerrala primero (`Ctrl+C` en su terminal, o
`Get-Process SIGEC.API | Stop-Process`).

## Login de prueba sembrado

```
Usuario:    admin
Contraseña: Admin123!
```

## Requisitos

.NET SDK 10 (el proyecto apunta a `net10.0`) y SQL Server 2022 corriendo en la instancia
`MSI\SQL2022`.
