# pruebatecnica.nubelity

API web ASP.NET Core 8 con autenticación JWT, catálogo de libros/autores, integración ISBN (SOAP) y Open Library.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (desarrollo local)
- [Docker](https://docs.docker.com/get-docker/) (opcional, para contenedor)

## Ejecución local

```bash
dotnet run --project pruebatecnica.nubelity.csproj
```

Swagger (desarrollo): `http://localhost:5227/swagger` (puerto según `Properties/launchSettings.json`).

### Rutas HTTP de la API (contrato)

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/login?username=...&password=...` | Obtiene JWT (sin prefijo `/api`). |
| GET | `/books` | Lista libros (paginación: `page`, `pageSize`; filtros opcionales). |
| GET | `/books/{id}` | Libro por id. |
| POST | `/books` | Crea libro. |
| PATCH | `/books/{id}` | Actualización parcial (`BookPatchDto`: solo campos enviados). |
| DELETE | `/books/{id}` | Elimina libro. |
| GET | `/books/validation/{isbn}` | Valida ISBN (normalizado + SOAP). Respuesta: `{ isbn, valid }`. |
| POST | `/books/masive` | Carga masiva CSV (`multipart/form-data`, campo archivo). |
| GET | `/authors` | Lista autores (paginado). |
| POST | `/authors` | Crea autor. |
| PATCH | `/authors/{id}` | Actualización parcial del nombre (`AuthorPatchDto`). |
| DELETE | `/authors/{id}` | Elimina autor. |

Las rutas bajo `/books` y `/authors` requieren el encabezado **Authorization** con el JWT (`Bearer ...`).

---

## Para Probar el api
Se crearon dos usuarios a traves de semillas(seed) 
usuario = admin
clave = Admin123!

usuario = lector
clave = Lector123!

## Docker

La imagen usa **compilación multi-etapa**: `sdk:8.0` para restaurar y publicar, y **`aspnet:8.0`** como imagen final (runtime más ligero).

Dentro del contenedor la aplicación escucha en el puerto **8080** (`ASPNETCORE_URLS=http://+:8080`).

### 1. Construir la imagen

En la **raíz del proyecto** (carpeta que contiene `Dockerfile` y `pruebatecnica.nubelity.csproj`):

```bash
docker build -t pruebatecnica-nubelity:latest .
```

### 2. Ejecutar el contenedor

El mismo comando sirve en **Linux**, **macOS** y **Windows 11** con Docker instalado. Asigna el puerto del host (por ejemplo `8080`) al puerto del contenedor para acceder desde el equipo anfitrión.

```bash
docker run --rm -p 8080:8080 pruebatecnica-nubelity:latest
```

- **Linux**: Docker Engine o Docker Desktop; ejecuta los comandos en tu terminal habitual.
- **macOS**: [Docker Desktop para Mac](https://docs.docker.com/desktop/install/mac-install/); mismos comandos en Terminal o integrado en el IDE.
- **Windows 11**: [Docker Desktop para Windows](https://docs.docker.com/desktop/install/windows-install/) (WSL 2 recomendado). Abre **PowerShell**, **CMD** o terminal de WSL, sitúate en la carpeta del proyecto y usa los mismos `docker build` / `docker run`.

Tras arrancar el contenedor, la API queda accesible en **http://localhost:8080** (mapeo `-p 8080:8080`).

- **Swagger** solo está habilitado en entorno `Development`. Para usarlo en el contenedor:

```bash
docker run --rm -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development pruebatecnica-nubelity:latest
```

Luego abre **http://localhost:8080/swagger**.

### Variables de entorno (opcional)

Por defecto el contenedor usa **Production** (sin UI de Swagger). Ejemplo explícito:

```bash
docker run --rm -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Production pruebatecnica-nubelity:latest
```

Para producción, configura secretos (por ejemplo `Jwt:Key`) mediante variables de entorno o un proveedor de configuración adecuado; no uses claves de desarrollo en despliegues reales.
