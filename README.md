# Biblioteca Virtual

Sistema web desarrollado para la gestión de documentos, videos, audios y usuarios mediante una arquitectura basada en Clean Architecture utilizando .NET 9, MySQL y Blazor Server.

---

# Características

- Gestión de usuarios con roles y permisos
- Autenticación JWT
- Gestión jerárquica de carpetas
- Carga de archivos
- Auditoría de acciones
- Eliminación lógica y física automática de archivos
- API REST documentada con Swagger
- Frontend administrativo básico con Blazor Server

---

# Tecnologías Utilizadas

## Backend
- C#
- ASP.NET Core Web API
- .NET 9
- Entity Framework Core
- Pomelo MySQL Provider
- JWT Authentication
- Clean Architecture

## Frontend
- Blazor Server
- Razor Components

## Base de Datos
- MySQL

## Herramientas
- Swagger / OpenAPI
- Visual Studio Code
- .NET CLI
- MySQL Workbench

---

# Arquitectura del Proyecto

```plaintext
bibliotecavirtual/
│
├── src/
│   ├── BibliotecaVirtual.API
│   ├── BibliotecaVirtual.Application
│   ├── BibliotecaVirtual.Domain
│   └── BibliotecaVirtual.Infrastructure
│
├── frontend/
│   └── BibliotecaVirtual.Web
│
└── storage/
    └── documents/
```

---

# Capas del Proyecto

## BibliotecaVirtual.API
Contiene:
- Controllers
- Configuración JWT
- Middlewares
- Swagger
- Configuración de servicios

## BibliotecaVirtual.Application
Contiene:
- Servicios
- DTOs
- Interfaces
- Reglas de negocio

## BibliotecaVirtual.Domain
Contiene:
- Entidades
- Enums
- Modelos principales

## BibliotecaVirtual.Infrastructure
Contiene:
- Entity Framework Core
- Repositories
- DbContext
- Migraciones
- Persistencia

## BibliotecaVirtual.Web
Frontend desarrollado en Blazor Server.

---

# Base de Datos

Motor utilizado:
- MySQL

Nombre de la base:
```sql
bibliotecavirtual
```

---

# Configuración Inicial

## 1. Clonar repositorio

```bash
git clone <URL_DEL_REPOSITORIO>
```

---

## 2. Restaurar dependencias

```bash
dotnet restore
```

---

## 3. Configurar Connection String

Editar:

```plaintext
src/BibliotecaVirtual.API/appsettings.json
```

Ejemplo:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=bibliotecavirtual;user=root;password=TU_PASSWORD"
}
```

---

## 4. Configurar JWT

```json
"Jwt": {
  "Key": "BIBLIOTECA_VIRTUAL_SUPER_SECRET_KEY_2026_ULTRA_SECURE_ABC123",
  "Issuer": "BibliotecaVirtualAPI",
  "Audience": "BibliotecaVirtualAPI"
}
```

---

# Ejecutar Migraciones

```bash
dotnet ef database update \
--project src/BibliotecaVirtual.Infrastructure \
--startup-project src/BibliotecaVirtual.API
```

---

# Ejecutar Backend

```bash
dotnet run --project src/BibliotecaVirtual.API
```

API disponible en:

```plaintext
http://localhost:5072
```

Swagger:

```plaintext
http://localhost:5072/swagger
```

---

# Ejecutar Frontend

```bash
dotnet run --project frontend/BibliotecaVirtual.Web
```

Frontend disponible en:

```plaintext
http://localhost:5294
```

---

# Roles del Sistema

| Rol | Permisos |
|---|---|
| AdministradorBiblioteca | Administración total |
| GerenteUniversidad | Gestión administrativa |
| AsistenteBiblioteca | Gestión de carpetas y archivos |
| Empleado | Solo consulta |

---

# Funcionalidades Implementadas

## Usuarios
- Crear usuarios
- Login JWT
- Roles y autorización
- Inactivación lógica

## Carpetas
- Crear carpetas
- Crear subcarpetas
- Árbol jerárquico

## Archivos
- Upload de archivos
- Almacenamiento físico
- Eliminación lógica
- Eliminación automática programada

## Auditoría
Registro de:
- Creación de usuarios
- Upload de archivos
- Eliminación de archivos
- Acciones administrativas

---

# Tipos de Archivo Permitidos

- .pdf
- .docx
- .pptx
- .xlsx
- .mov
- .mp3
- .avi

---

# Almacenamiento de Archivos

Los archivos se almacenan físicamente en:

```plaintext
src/BibliotecaVirtual.API/bin/Debug/net9.0/storage/documents
```

---

# Seguridad

El sistema implementa:
- JWT Authentication
- Authorization por Roles
- Validaciones de entrada
- Manejo global de excepciones
- Soft Delete
- Auditoría

---

# Documentación API

Swagger/OpenAPI:

```plaintext
http://localhost:5072/swagger
```

Endpoints principales:

| Método | Endpoint | Descripción |
|---|---|---|
| POST | /api/auth/login | Login |
| POST | /api/users | Crear usuario |
| GET | /api/folders/tree | Árbol de carpetas |
| POST | /api/folders | Crear carpeta |
| POST | /api/files/upload | Subir archivo |
| DELETE | /api/files/{id} | Eliminar archivo |
| GET | /api/auditlogs | Consultar auditoría |

---

# Frontend

El frontend implementa:
- Login
- Dashboard
- Vista de carpetas
- Vista de archivos
- Vista de auditoría

---

# Estado Actual

Proyecto funcional para:
- Demo técnica
- Evaluación académica
- Base de escalamiento empresarial
---

# Autor
Axel Fernando Gutierrez Hernandez - Programador Jr A

Proyecto desarrollado como práctica integral de:
- ASP.NET Core
- Clean Architecture
- Entity Framework Core
- JWT Authentication
- Blazor Server
- MySQL
