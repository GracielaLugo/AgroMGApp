# AgroMG Control

Solución inicial para administrar Agroinsumos MG, orientada a Android y construida con .NET MAUI, MVVM, ASP.NET Core y PostgreSQL/Supabase.

## Proyectos

- `AgroMG.Mobile`: aplicación Android MAUI, navegación Shell, páginas de inicio y catálogos, ViewModels y clientes HTTP.
- `AgroMG.Api`: API ASP.NET Core, autenticación JWT validada con Supabase Auth y autorización por perfil activo/rol.
- `AgroMG.Domain`: entidades y DTO compartidos.
- `AgroMG.Infrastructure`: contexto EF Core/Npgsql y script inicial de PostgreSQL.
- `AgroMG.Tests`: pruebas unitarias iniciales de cálculo de importes.

Dependencias entre proyectos: `AgroMG.Api` referencia `AgroMG.Domain` y `AgroMG.Infrastructure`; `AgroMG.Infrastructure` referencia `AgroMG.Domain`; `AgroMG.Mobile` y `AgroMG.Tests` también referencian `AgroMG.Domain`.

## Configuración necesaria

1. En Supabase, aplica `AgroMG.Infrastructure/Persistence/initial_schema.pgsql` desde SQL Editor. El script usa funciones y tablas `auth`/`storage` de Supabase; no es un script genérico de PostgreSQL.
2. Configura la API en el entorno donde se despliegue (no guardes claves en el repositorio):
   - `Supabase__Url`: URL raíz del proyecto Supabase.
   - `ConnectionStrings__AgroMG`: cadena de conexión PostgreSQL privada para el backend.
   Para desarrollo local, guarda esos valores como secretos de usuario en vez de escribirlos en `appsettings.json`:

   ```powershell
   dotnet user-secrets set "Supabase:Url" "https://<project-ref>.supabase.co" --project .\AgroMG.Api\AgroMG.Api.csproj
   dotnet user-secrets set "ConnectionStrings:AgroMG" "<cadena PostgreSQL privada de Supabase>" --project .\AgroMG.Api\AgroMG.Api.csproj
   ```

   Inicia la API y consulta `/health/database` en la URL local que muestre el proceso: devuelve `200` si puede abrir la conexión y `503` si PostgreSQL no está disponible.
3. Antes de compilar la app Android, en `AgroMG.Mobile/Configuration/MobileServiceSettings.cs`, asigna:
   - `ApiBaseUrlSetting`: URL HTTPS raíz de la API.
   - `SupabaseUrlSetting`: URL raíz de Supabase.
   - `SupabaseAnonKeySetting`: clave pública/anon de Supabase.

   Estos valores se distribuyen en la aplicación móvil; la clave anon no es una credencial administrativa. **Nunca** incluyas una clave `service_role`, contraseña de base de datos ni clave OpenAI en la app. Las variables `AGROMG_API_BASE_URL`, `AGROMG_SUPABASE_URL` y `AGROMG_SUPABASE_ANON_KEY` pueden sobrescribir los valores para pruebas donde el entorno del proceso las proporcione.
4. Crea usuarios en Supabase Auth y provisiona sus filas en `usuarios_perfiles`. El rol también debe incluirse como `app_metadata.agromg_role` en el JWT (`administrador`, `capturista` o `consulta`), asignado exclusivamente por una operación de confianza del servidor. No permitas asignarlo desde `user_metadata` controlado por el usuario final.
5. Habilita HTTPS con un certificado válido y accesible por el teléfono. No uses HTTP en producción.

## Desplegar la API en Render

La raíz del repositorio contiene un `Dockerfile` multietapa para `AgroMG.Api`; compila únicamente la API y sus dependencias `AgroMG.Domain` y `AgroMG.Infrastructure`. En Render crea un **Web Service**, conecta el repositorio y selecciona **Docker** con la raíz del repositorio como contexto de construcción.

Configura en el servicio las variables de entorno (usa los valores reales desde Supabase; no los guardes en el repositorio):

- `Supabase__Url`: URL del proyecto Supabase.
- `ConnectionStrings__AgroMG`: cadena PostgreSQL de Supabase para el backend.
- `ASPNETCORE_ENVIRONMENT`: `Production`.

Render proporciona `PORT`; la API lo valida y escucha en `http://0.0.0.0:$PORT`. El servicio Render debe terminar TLS y exponer su URL HTTPS; la API omite la redirección HTTPS interna cuando `PORT` está configurado, para evitar bucles detrás del proxy de Render. Configura la comprobación de salud del servicio en `/`. Después del despliegue, comprueba `/` y `/health/database` (este último debe responder `200` cuando la conexión a PostgreSQL funciona).

Para que esté disponible continuamente, selecciona en Render un plan de instancia siempre activa: las instancias gratuitas pueden suspenderse tras un periodo sin tráfico. Cuando Render asigne la URL HTTPS del servicio, actualiza `ApiBaseUrlSetting` en `AgroMG.Mobile/Configuration/MobileServiceSettings.cs` con esa URL raíz (incluida la barra final) y recompila la aplicación Android.

Prueba local de la imagen, con Docker instalado y valores de prueba reales solo en tu terminal:

```powershell
docker build -t agromg-api .
docker run --rm -p 10000:10000 -e PORT=10000 -e Supabase__Url="https://<project-ref>.supabase.co" -e ConnectionStrings__AgroMG="<cadena PostgreSQL>" agromg-api
```

### Versión de .NET

La API, Domain, Infrastructure y Tests apuntan a `net11.0`; MAUI apunta a `net11.0-android`. Los paquetes de la API/infraestructura también usan la línea 11.0, y el Dockerfile usa imágenes SDK/runtime 11.0. Se conserva .NET 11 para evitar una migración innecesaria y mantener coherentes todos los proyectos y paquetes. .NET 10 es LTS y tiene un periodo de soporte más largo; migrar a esa versión requiere revisar y cambiar los TFM y las dependencias, incluida la compatibilidad del workload MAUI. No se realizó esa migración.

## Compilar y probar

Desde PowerShell en la raíz:

```powershell
dotnet restore .\AgroMGApp.slnx
dotnet build .\AgroMG.Mobile\AgroMG.Mobile.csproj -f net11.0-android
dotnet build .\AgroMG.Api\AgroMG.Api.csproj
dotnet test .\AgroMG.Tests\AgroMG.Tests.csproj
```

Para ejecutar en un Android físico, habilita Opciones de desarrollador y Depuración USB, conecta y autoriza el equipo, comprueba el identificador con `adb devices` y selecciona el dispositivo Android como destino en Visual Studio. Configura el endpoint público HTTPS de la API antes de compilar. Un teléfono no puede usar `localhost` para acceder al servidor del PC; para desarrollo local requiere una dirección de red accesible y un certificado HTTPS que el dispositivo confíe. Para una prueba sencilla, usa un entorno de API desplegado con certificado válido.

Para un emulador Android ejecutado en el mismo PC que la API, `10.0.2.2` apunta al host; configura `ApiBaseUrlSetting` como `https://10.0.2.2:7005/` con el perfil HTTPS de la API. El emulador comparte el acceso a Internet del PC, no requiere emparejamiento Wi-Fi. Android debe confiar en el certificado HTTPS y este debe ser válido para el host utilizado; el certificado de desarrollo de `localhost` puede no coincidir con `10.0.2.2`. Si falla la validación TLS, usa una API HTTPS desplegada con certificado válido o configura un certificado de desarrollo confiable para el emulador. No desactives la validación TLS.

Para un teléfono conectado por Wi-Fi, configura `ApiBaseUrlSetting` con la IPv4 de la PC, no con la IP del teléfono. En esta red la PC usa `192.168.137.1`, por lo que la app apunta a `https://192.168.137.1:7005/`; el perfil HTTPS de desarrollo escucha en todas las interfaces. Permite TCP 7005 en el Firewall de Windows para la red privada y limita el acceso a la IP del teléfono si es posible. El certificado debe ser confiable para el teléfono y válido para `192.168.137.1`; el certificado habitual de desarrollo para `localhost` puede fallar la validación TLS. Para evitar configurar certificados locales, usa una API desplegada con HTTPS válido.

La aplicación móvil instala directamente con Visual Studio o mediante `dotnet build`/`dotnet publish` en Android. En Visual Studio: abre `AgroMGApp.slnx`, selecciona `AgroMG.Mobile` como proyecto de inicio, elige el dispositivo y ejecuta.

## Alcance actual y límites

El login llama a Supabase Auth real; clientes y productos consumen los endpoints de la API y cuentan con alta/consulta/edición/desactivación. La API usa EF Core/Npgsql para leer y guardar en PostgreSQL; configura los secretos y confirma `/health/database` antes de validar llamadas reales desde la app.

Shell, login, dashboard, catálogos y las rutas iniciales de notas, abonos, reportes y preparación de facturación están creados. La pantalla de captura invoca la cámara de Android, pero no envía la foto ni realiza OCR todavía. Los placeholders de notas, abonos, reportes y facturación **no simulan datos ni operaciones**. Aún no están implementados endpoints de notas/abonos/facturación, OpenAI, exportación Excel/PDF, cálculo de combinaciones de notas, ni pruebas de integración contra una base de datos.
