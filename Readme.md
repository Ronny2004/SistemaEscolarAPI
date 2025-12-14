# SistemaEscolarAPI – Backend (.NET 8)

API REST desarrollada en **.NET 8** para la gestión de un sistema escolar.  
Incluye **CRUD completo**, **JWT**, **roles**, **SQL Server en Docker** y **Entity Framework Core**.

---

## Tecnologías usadas

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (Docker)
- JWT Authentication
- Swagger / OpenAPI

---

## Estructura importante del proyecto

Lo más relevante para ejecutar y evaluar la solución:

- **Controllers**  
  `SistemaEscolarAPI/Controllers`  
  - AuthController  
  - ColegiosController  
  - MateriasController  
  - CalificacionesController  
  - UsuariosController  

- **Entidades (modelo de dominio)**  
  `SistemaEscolarAPI.Domain/Entities`  
  - Colegio  
  - Materia  
  - Usuario  
  - Calificacion  

- **DTOs (entrada/salida del API)**  
  `SistemaEscolarAPI.Application/DTOs`  

- **Servicios (lógica de negocio)**  
  `SistemaEscolarAPI.Application/Services`  

- **DbContext y Migraciones (EF Core)**  
  `SistemaEscolarAPI.Infrastructure/Data`  
  `SistemaEscolarAPI.Infrastructure/Migrations`  

- **Script SQL de base de datos en la raiz**  
  `/Database/Script.sql`  

---

## Paquetes NuGet Instalados:
- **Proyecto** → SistemaEscolarAPI  → System.IdentityModel.Tokens.Jwt
- **Proyecto** → SistemaEscolarAPI.Application  → Ninguno
- **Proyecto** → SistemaEscolarAPI.Domain  → Ninguno
- **Proyecto** → SistemaEscolarAPI.Infrastructure  → Microsoft.EntityFrameworkCore, Microsoft.EntityFrameworkCore.SqlServe, Microsoft.EntityFrameworkCore.Tools


## Base de datos (SQL Server con Docker)

### Requisitos
- Docker Desktop instalado
- Puerto **1433** disponible

### Levantar SQL Server
- Estar dentro del proyecto en VS (el docker-compose.yml) esta en la raiz.

```bash
docker compose up -d
```

**Credenciales de conexión en SQL Server Managment Studio(SSMS)**
- Server: `localhost,1433`
- User: `sa`
- Password: `Password123!`

---

## Crear la base de datos

### Opción 1 — Entity Framework (recomendado)

- Abrir Visual Studio

- Ir a: Herramientas → Administrador de Paquetes de NuGet → Consola del Administrador de Paquetes

- Seleccionar como Default Project: SistemaEscolarAPI.Infrastructure

- Ejecutar:

```bash
Add-Migration InitialMigration -Project SistemaEscolarAPI.Infrastructure -StartupProject SistemaEscolarAPI
```

```bash
Update-Database -Project SistemaEscolarAPI.Infrastructure -StartupProject SistemaEscolarAPI
```

### Opción 2 — Script SQL

Ejecutar el script desde SQL Server Management Studio:

```
/Database/Script.sql
```

## Autenticación y roles (JWT)

La API utiliza **JWT** con control de acceso por roles.

### Roles

**Admin** → Acceso total
- **Usuario de pruebas:**
```bash
"username": "Ronnyp", 
"password": "RonnyPallo123#"
```
**Docente** → Gestión de calificaciones
- **Usuario de pruebas:**
```bash
"username": "PabloB", 
"password": "Docente123#"
```
**Estudiante** → Solo lectura
- **Usuario de pruebas:**
```bash
"username": "JoseA", 
"password": "Estudiante123#"
```
## Login

```http
POST "http://localhost:{puerto}/api/Auth/login"
```
Body:
```json
{
  "username": "Ronnyp",
  "password": "RonnyPallo123#"
}
```

Respuesta:
```json
{
  "token": "jwt_token",
  "expiration": "fecha"
}
```

Usar en cada request:
```
Authorization: Bearer → ("jwt_token")
```

---

## Endpoints principales

### Colegios
- GET `/api/Colegios` (Todos los Roles)
- POST `/api/Colegios` (Admin)
- PUT `/api/Colegios/{id}` (Admin)
- DELETE `/api/Colegios/{id}` (Admin)

### Materias
- GET `/api/Materias` (Todos los Roles)
- POST `/api/Materias` (Admin)
- PUT `/api/Materias/{id}` (Admin)
- DELETE `/api/Materias/{id}` (Admin)

### Calificaciones
- GET `/api/Calificaciones` (Todos los Roles)
- POST `/api/Calificaciones` (Admin, Docente)
- PUT `/api/Calificaciones/{id}` (Admin, Docente)
- DELETE `/api/Calificaciones/{id}` (Admin, Docente)

### Usuarios
- GET `/api/Usuarios` (Admin)
- POST `/api/Usuarios` (Admin)
- PUT `/api/Usuarios/{id}` (Admin)
- DELETE `/api/Usuarios/{id}`(Admin)

---

## Swagger

```
http://localhost:{puerto}/swagger
```

---

## Notas

- Contraseñas sin hash solo por fines de prueba.
- Proyecto incluye migraciones y script SQL.
- Probado con Postman.

---

## Autor

**Ronny Pallo**  
**Prueba Técnica – Desarrollador Backend**
