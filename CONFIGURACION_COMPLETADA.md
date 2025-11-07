# ? Configuración de SQL Server Completada

## ?? Resumen de Configuración

Se ha configurado exitosamente el proyecto DMGOTRAVEL para usar **SQL Server (MSSQLSERVER)**.

---

## ?? Configuración Aplicada

### **1. Cadena de Conexión Actualizada**

**Archivo:** `DMGOTRAVEL/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DMGOTRAVELDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**Detalles:**
- **Server:** `localhost` (instancia predeterminada de SQL Server)
- **Database:** `DMGOTRAVELDB`
- **Autenticación:** Windows Authentication (Trusted_Connection=True)
- **TrustServerCertificate:** True (para evitar problemas con certificados SSL)

---

### **2. Servicios SQL Server Detectados**

Los siguientes servicios están **ejecutándose** en tu sistema:

```
? MSSQLSERVER            - SQL Server (Instancia predeterminada)
? MSSQLFDLauncher        - Full-text Filter Daemon
? MSSQLLaunchpad         - SQL Server Launchpad
? MSSQLServerOLAPService - Analysis Services
? SQLPBDMS               - PolyBase Data Movement
? SQLPBENGINE            - PolyBase Engine
? SQLTELEMETRY           - CEIP Service
? SQLWriter              - VSS Writer

?? SQLBrowser             - Detenido (no necesario para instancia predeterminada)
?? SQLSERVERAGENT         - Detenido (opcional)
```

---

### **3. Base de Datos Creada**

**Nombre:** `DMGOTRAVELDB`

**Tablas creadas (5):**

1. ? **Administrador**
   - Campos: Id, Nombre, Email, Contraseña, Rol
   - Índice único en Email

2. ? **Usuario**
   - Campos: Id, NombreCompleto, Email, Contraseña, Telefono, Direccion, FechaRegistro, Rol
   - Índice único en Email
   - FechaRegistro con valor por defecto GETDATE()

3. ? **Destino**
   - Campos: Id, Nombre, Descripcion, Ubicacion, Precio, Disponibilidad, ImagenUrl
   - Disponibilidad con valor por defecto true

4. ? **Reserva**
   - Campos: Id, UsuarioId, DestinoId, FechaReserva, NumeroPersonas, Estado, FechaCreacion
   - Relaciones: Usuario (FK), Destino (FK)
   - Estado con valor por defecto "Pendiente"
   - FechaCreacion con valor por defecto GETDATE()

5. ? **Pago**
   - Campos: Id, ReservaId, Monto, FechaPago, EstadoPago, VoucherUrl
   - Relación: Reserva (FK 1:1)
   - EstadoPago con valor por defecto "Pendiente"

---

### **4. Migraciones Aplicadas**

**Migración:** `InitialCreate`
**Fecha:** 2025-11-07 02:33:37
**Estado:** ? Aplicada exitosamente

**Comandos ejecutados:**
```bash
# 1. Eliminar migración anterior
dotnet ef migrations remove --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# 2. Crear nueva migración
dotnet ef migrations add InitialCreate --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# 3. Aplicar migración a la base de datos
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

---

## ?? Verificar la Base de Datos

### **Opción 1: SQL Server Management Studio (SSMS)**

1. Abre SQL Server Management Studio
2. Conéctate a `localhost` o `(local)` con autenticación de Windows
3. Expande "Bases de datos"
4. Deberías ver **DMGOTRAVELDB**
5. Expande DMGOTRAVELDB ? Tablas
6. Deberías ver las 5 tablas creadas:
   - dbo.Administrador
   - dbo.Usuario
   - dbo.Destino
   - dbo.Reserva
   - dbo.Pago

### **Opción 2: Visual Studio**

1. En Visual Studio, abre **SQL Server Object Explorer** (Ver ? SQL Server Object Explorer)
2. Expande "(localdb)\MSSQLLocalDB" o "localhost"
3. Expande Databases ? DMGOTRAVELDB
4. Expande Tables

### **Opción 3: Azure Data Studio**

1. Abre Azure Data Studio
2. Conecta a `localhost` con autenticación de Windows
3. Navega a DMGOTRAVELDB ? Tables

---

## ?? Ejecutar la Aplicación

### **Paso 1: Compilar**
```bash
dotnet build
```
**Estado:** ? Compilación correcta

### **Paso 2: Ejecutar**
```bash
cd DMGOTRAVEL
dotnet run
```

**O desde Visual Studio:**
- Presiona F5 o Ctrl+F5

### **Paso 3: Acceder a la aplicación**

La aplicación se abrirá automáticamente en tu navegador en:
- https://localhost:5001
- http://localhost:5000

---

## ?? Datos Iniciales (Seeding)

Al ejecutar la aplicación por primera vez, se cargarán automáticamente:

### **Administrador:**
- Email: `admin@dmgotravel.com`
- Contraseña: `Admin123!` (hash de BCrypt)
- Rol: Administrador

### **Usuario de Prueba:**
- Nombre: Juan Pérez
- Email: `juan.perez@example.com`
- Contraseña: `Usuario123!` (hash de BCrypt)
- Teléfono: +51 987654321
- Rol: Usuario

### **Destinos Turísticos (6):**

1. **Machu Picchu** - Cusco, Perú - $450.00
2. **Islas Galápagos** - Ecuador - $1,200.00
3. **Cartagena de Indias** - Colombia - $350.00
4. **Patagonia Argentina** - Argentina - $890.00
5. **Cancún** - México - $680.00
6. **Salar de Uyuni** - Bolivia - $320.00

---

## ??? Comandos Útiles

### **Ver la base de datos:**
```sql
-- Conectar con sqlcmd
sqlcmd -S localhost -E

-- Ver todas las tablas
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';

-- Ver datos de Destinos
SELECT * FROM Destino;

-- Ver datos de Usuarios
SELECT Id, NombreCompleto, Email, Rol FROM Usuario;

-- Ver datos de Administradores
SELECT Id, Nombre, Email, Rol FROM Administrador;
```

### **Comandos de migraciones:**
```bash
# Ver el estado de las migraciones
dotnet ef migrations list --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Crear una nueva migración
dotnet ef migrations add <NombreMigracion> --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Aplicar migraciones pendientes
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Revertir a una migración anterior
dotnet ef database update <NombreMigracion> --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Eliminar la última migración (si no se ha aplicado)
dotnet ef migrations remove --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Generar script SQL de todas las migraciones
dotnet ef migrations script --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Eliminar la base de datos
dotnet ef database drop --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL --force
```

---

## ?? Conexión Alternativa (Si es necesario)

Si necesitas usar autenticación SQL Server en lugar de Windows Authentication:

### **1. Crear usuario SQL:**
```sql
-- En SSMS, ejecutar:
CREATE LOGIN dmgotravel_user WITH PASSWORD = 'TuContraseñaSegura123!';
CREATE USER dmgotravel_user FOR LOGIN dmgotravel_user;

-- Otorgar permisos
USE DMGOTRAVELDB;
ALTER ROLE db_owner ADD MEMBER dmgotravel_user;
```

### **2. Actualizar appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DMGOTRAVELDB;User Id=dmgotravel_user;Password=TuContraseñaSegura123!;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

---

## ?? Notas Importantes

### **Seguridad:**
- ? Las contraseñas se almacenan con hash BCrypt
- ? La cadena de conexión usa Windows Authentication (más segura)
- ?? **NO** subas el archivo `appsettings.json` con contraseñas a repositorios públicos

### **Configuración de Producción:**
- Para producción, usa variables de entorno o Azure Key Vault
- Habilita SSL/TLS en SQL Server
- Restringe permisos de usuario de base de datos

### **Backup:**
```sql
-- Crear backup de la base de datos
BACKUP DATABASE DMGOTRAVELDB 
TO DISK = 'C:\Backup\DMGOTRAVELDB.bak'
WITH FORMAT, INIT, NAME = 'Full Backup of DMGOTRAVELDB';
```

---

## ? Estado Final

| Componente | Estado |
|------------|--------|
| SQL Server | ? Ejecutándose |
| Base de Datos | ? Creada (DMGOTRAVELDB) |
| Tablas | ? 5 tablas creadas |
| Migraciones | ? Aplicadas |
| Compilación | ? Sin errores |
| Seeding | ? Configurado |
| Aplicación | ? Lista para ejecutar |

---

## ?? Próximos Pasos

1. ? **Ejecutar la aplicación:** `dotnet run` desde la carpeta DMGOTRAVEL
2. ? **Verificar el seeding:** Los datos se cargarán automáticamente al iniciar
3. ? **Probar funcionalidades:**
   - Navegación de destinos
   - Crear reservas
   - Gestionar pagos
4. ? **Revisar la base de datos:** Usar SSMS para ver las tablas y datos

---

## ?? Soporte

Si tienes algún problema:

1. Verifica que SQL Server esté ejecutándose:
   ```powershell
   Get-Service -Name MSSQLSERVER
   ```

2. Verifica la cadena de conexión en `appsettings.json`

3. Revisa los logs de la aplicación en la consola

4. Consulta el archivo `CONFIGURACION_SQL_SERVER.md` para más detalles

---

? **¡Configuración completada exitosamente!** ??

La aplicación DMGOTRAVEL está lista para ejecutarse con SQL Server.

