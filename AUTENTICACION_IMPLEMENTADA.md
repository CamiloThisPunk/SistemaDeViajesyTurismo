# ?? DMGOTRAVEL - Sistema de Autenticación Implementado

## ? Resumen de Implementación

Se ha implementado exitosamente el sistema de autenticación con **ASP.NET Core Identity** que incluye dos roles independientes: **Administrador** y **Usuario**, cada uno con su propio panel de control.

---

## ?? Características Implementadas

### **1. Sistema de Autenticación**
? Login para usuarios y administradores
? Registro de usuarios (clientes) - libre
? Registro de administradores
? Cierre de sesión seguro
? Protección contra intentos de login fallidos (bloqueo tras 5 intentos)
? Cookies de autenticación con expiración de 2 horas

### **2. Roles del Sistema**
? **Rol "Usuario"** - Para clientes/viajeros
? **Rol "Administrador"** - Para gestión del sistema

### **3. Paneles Independientes**
? **Panel de Administrador** (`/AdminPanel`)
? **Panel de Usuario** (`/UserPanel`)

### **4. Protección de Rutas**
? Controladores protegidos con `[Authorize]`
? Acceso según roles con `[Authorize(Roles = "...")]`
? Algunas vistas públicas con `[AllowAnonymous]`

---

## ?? Usuarios Creados Automáticamente

Al ejecutar la aplicación, se crean automáticamente dos usuarios de prueba:

### **Administrador:**
```
Email:     admin@dmgotravel.com
Contraseña: Admin123!
Rol:       Administrador
```

### **Usuario de Prueba:**
```
Email:     usuario@dmgotravel.com
Contraseña: Usuario123!
Rol:       Usuario
```

---

## ??? Estructura de Rutas

### **Rutas Públicas** (Sin autenticación requerida)
```
/                           - Página de inicio
/Home/Index                 - Inicio
/Destinos/Index             - Ver destinos (solo lectura)
/Destinos/Details/{id}      - Ver detalles de un destino
/Account/Login              - Iniciar sesión
/Account/Register           - Registrarse como usuario
/Account/RegisterAdmin      - Registrarse como administrador
```

### **Rutas para Usuarios** (Requiere rol "Usuario")
```
/UserPanel/Index            - Panel principal del usuario
/Reservas/Index             - Ver mis reservas
/Reservas/Create            - Crear nueva reserva
/Reservas/Details/{id}      - Ver detalles de mi reserva
```

### **Rutas para Administradores** (Requiere rol "Administrador")
```
/AdminPanel/Index           - Panel de administración
/Destinos/Create            - Crear destino
/Destinos/Edit/{id}         - Editar destino
/Destinos/Delete/{id}       - Eliminar destino
/Reservas/Index             - Ver todas las reservas
/Reservas/Edit/{id}         - Editar reserva
/Reservas/Delete/{id}       - Eliminar reserva
/Pagos/Index                - Ver todos los pagos
/Pagos/AprobarPago/{id}     - Aprobar pago
/Pagos/RechazarPago/{id}    - Rechazar pago
/Pagos/Delete/{id}          - Eliminar pago
```

---

## ?? Niveles de Acceso

### **1. Gestión de Destinos**

| Acción | Usuario | Administrador | Público |
|--------|---------|---------------|---------|
| Ver lista | ? | ? | ? |
| Ver detalles | ? | ? | ? |
| Crear | ? | ? | ? |
| Editar | ? | ? | ? |
| Eliminar | ? | ? | ? |

### **2. Gestión de Reservas**

| Acción | Usuario | Administrador |
|--------|---------|---------------|
| Ver mis reservas | ? | - |
| Ver todas las reservas | ? | ? |
| Crear reserva | ? | ? |
| Editar mi reserva | ? | - |
| Editar cualquier reserva | ? | ? |
| Eliminar | ? | ? |

### **3. Gestión de Pagos**

| Acción | Usuario | Administrador |
|--------|---------|---------------|
| Ver mis pagos | ? | - |
| Ver todos los pagos | ? | ? |
| Registrar pago (subir voucher) | ? | ? |
| Aprobar/Rechazar pago | ? | ? |
| Eliminar pago | ? | ? |

---

## ?? Navegación Dinámica

El menú de navegación cambia automáticamente según el rol del usuario:

### **Usuario No Autenticado:**
- Inicio
- Destinos
- Iniciar Sesión
- Registrarse

### **Usuario Autenticado (Cliente):**
- Inicio
- Destinos
- Mi Panel
- Mis Reservas
- Menú desplegable con:
  - Mi Panel
  - Cerrar Sesión

### **Administrador Autenticado:**
- Inicio
- Destinos
- Panel Admin
- Reservas (todas)
- Pagos (todos)
- Menú desplegable con:
  - Panel de Admin
  - Cerrar Sesión

---

## ?? Flujo de Trabajo

### **Para Usuarios (Clientes):**

1. **Registrarse**
   - Ir a `/Account/Register`
   - Llenar formulario (nombre, email, contraseña, teléfono, dirección)
   - Click en "Registrarse"
   - Automáticamente se asigna rol "Usuario"
   - Redirige a `/UserPanel`

2. **Iniciar Sesión**
   - Ir a `/Account/Login`
   - Ingresar email y contraseña
   - Click en "Iniciar Sesión"
   - Redirige a `/UserPanel` si es Usuario
   - Redirige a `/AdminPanel` si es Administrador

3. **Explorar Destinos**
   - Ir a `/Destinos`
   - Ver catálogo de destinos disponibles
   - Buscar por nombre o ubicación
   - Ver detalles de un destino

4. **Crear Reserva**
   - Desde el panel de usuario, click en "Nueva Reserva"
   - Seleccionar usuario, destino, fecha y número de personas
   - Click en "Crear Reserva"
   - El sistema valida:
     - Fecha futura
     - Disponibilidad del destino
   - Redirige a la creación de pago

5. **Realizar Pago**
   - Subir voucher (imagen del comprobante)
   - Click en "Registrar Pago"
   - Esperar aprobación del administrador

6. **Consultar Mis Reservas**
   - Ir a `/Reservas` o desde el panel de usuario
   - Ver historial de reservas
   - Ver estado de los pagos

### **Para Administradores:**

1. **Registrarse como Admin**
   - Ir a `/Account/RegisterAdmin`
   - Llenar formulario
   - Click en "Registrarse como Administrador"
   - Automáticamente se asigna rol "Administrador"
   - Redirige a `/AdminPanel`

2. **Gestionar Destinos**
   - Crear nuevos destinos con imágenes
   - Editar destinos existentes
   - Eliminar destinos
   - Controlar disponibilidad

3. **Supervisar Reservas**
   - Ver todas las reservas del sistema
   - Editar estados de reservas
   - Ver información de usuarios

4. **Aprobar/Rechazar Pagos**
   - Ir a `/Pagos`
   - Ver lista de todos los pagos
   - Click en el voucher para verificar
   - Aprobar o rechazar el pago
   - Al aprobar: la reserva cambia a "Confirmada"
   - Al rechazar: la reserva cambia a "Cancelada"

---

## ?? Configuración de Seguridad

### **Requisitos de Contraseña:**
- Mínimo 6 caracteres
- Al menos una mayúscula
- Al menos una minúscula
- Al menos un dígito
- No requiere caracteres especiales

### **Configuración de Bloqueo:**
- Máximo 5 intentos fallidos
- Bloqueo de 5 minutos tras intentos fallidos

### **Cookies:**
- Expiración: 2 horas
- Sliding expiration: Sí (se renueva con actividad)
- HttpOnly: Sí
- Secure: Solo en HTTPS (producción)

---

## ?? Archivos Creados

### **ViewModels:**
```
DMGOTRAVEL/ViewModels/
??? LoginViewModel.cs
??? RegisterViewModel.cs
```

### **Controladores:**
```
DMGOTRAVEL/Controllers/
??? AccountController.cs
??? AdminPanelController.cs
??? UserPanelController.cs
```

### **Vistas:**
```
DMGOTRAVEL/Views/Account/
??? Login.cshtml
??? Register.cshtml
??? RegisterAdmin.cshtml
??? AccessDenied.cshtml

DMGOTRAVEL/Views/AdminPanel/
??? Index.cshtml

DMGOTRAVEL/Views/UserPanel/
??? Index.cshtml
```

### **Configuración:**
```
DMGOTRAVEL/Program.cs (actualizado)
DMGOTRAVEL/Views/Shared/_Layout.cshtml (actualizado)
DMGOTRAVEL.Infrastructure/Data/DMGOTRAVELDbContext.cs (actualizado)
```

---

## ??? Tablas de Base de Datos

### **Tablas de Identity (Nuevas):**
```
AspNetUsers           - Usuarios del sistema
AspNetRoles           - Roles (Usuario, Administrador)
AspNetUserRoles       - Relación usuarios-roles
AspNetUserClaims      - Claims de usuarios
AspNetUserLogins      - Logins externos
AspNetUserTokens      - Tokens de autenticación
AspNetRoleClaims      - Claims de roles
```

### **Tablas Existentes:**
```
Administrador  - Información de administradores
Usuario        - Información de usuarios
Destino        - Destinos turísticos
Reserva        - Reservas
Pago           - Pagos
```

---

## ? Verificación del Sistema

### **1. Probar Login:**
```
1. Ejecutar la aplicación: dotnet run
2. Ir a https://localhost:5001/Account/Login
3. Probar con:
   - admin@dmgotravel.com / Admin123!
   - usuario@dmgotravel.com / Usuario123!
```

### **2. Probar Registro de Usuario:**
```
1. Ir a /Account/Register
2. Llenar formulario con datos de prueba
3. Verificar que redirige a /UserPanel
4. Verificar que aparece en el menú como Usuario
```

### **3. Probar Registro de Administrador:**
```
1. Ir a /Account/RegisterAdmin
2. Llenar formulario con datos de prueba
3. Verificar que redirige a /AdminPanel
4. Verificar que aparece en el menú como Administrador
```

### **4. Probar Autorización:**
```
1. Iniciar sesión como Usuario
2. Intentar acceder a /AdminPanel (debería redirigir a AccessDenied)
3. Verificar que solo puede ver "Mi Panel" y "Mis Reservas"

4. Iniciar sesión como Administrador
5. Verificar que puede acceder a todas las secciones administrativas
6. Verificar que puede gestionar destinos, reservas y pagos
```

---

## ?? Comandos de Migración Ejecutados

```bash
# Agregar migración de Identity
dotnet ef migrations add AddIdentityTables --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Aplicar migración
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

---

## ?? Estado de la Implementación

| Componente | Estado |
|------------|--------|
| ASP.NET Core Identity | ? Configurado |
| Roles (Usuario/Admin) | ? Implementados |
| Login/Register | ? Funcionando |
| Paneles Separados | ? Creados |
| Autorización por Roles | ? Aplicada |
| Navegación Dinámica | ? Implementada |
| Usuarios de Prueba | ? Creados |
| Migraciones Identity | ? Aplicadas |
| Compilación | ? Sin errores |

---

## ?? Próximos Pasos Sugeridos

1. ? **Probar el sistema de autenticación**
2. ? **Verificar los flujos de usuario y administrador**
3. ?? **Implementar filtros de reservas por usuario actual**
4. ?? **Agregar perfil de usuario editable**
5. ?? **Implementar estadísticas en los paneles**
6. ?? **Agregar confirmación de email (opcional)**
7. ?? **Implementar recuperación de contraseña**

---

## ?? Solución de Problemas

### **Error: No puedo iniciar sesión**
? Verificar que la base de datos esté actualizada
? Verificar que los usuarios de prueba existan
? Revisar la contraseña (debe cumplir los requisitos)

### **Error: Access Denied**
? Verificar que el usuario tenga el rol correcto
? Verificar que la ruta requiera el rol apropiado

### **Error: No aparecen los menús dinámicos**
? Verificar que el Layout esté actualizado
? Verificar que el usuario esté autenticado

---

## ?? Recursos

- [ASP.NET Core Identity](https://docs.microsoft.com/aspnet/core/security/authentication/identity)
- [Autorización basada en roles](https://docs.microsoft.com/aspnet/core/security/authorization/roles)
- [Claims-based authorization](https://docs.microsoft.com/aspnet/core/security/authorization/claims)

---

? **¡Sistema de autenticación implementado exitosamente!**

El proyecto DMGOTRAVEL ahora cuenta con un sistema completo de autenticación y autorización con dos roles independientes (Usuario y Administrador), cada uno con su propio panel de control y permisos específicos.

