# ?? Guía de Configuración de SQL Server Express

## ? Error Detectado

Se ha detectado un error de conexión a SQL Server Express. Esto puede deberse a varias razones.

---

## ?? Pasos para Verificar y Configurar SQL Server Express

### **Paso 1: Verificar si SQL Server Express está instalado**

Abre el **Administrador de configuración de SQL Server** o verifica los servicios de Windows:

```powershell
# Ejecutar en PowerShell como Administrador
Get-Service -Name *SQL*
```

Deberías ver servicios como:
- `MSSQL$SQLEXPRESS` o `SQL Server (SQLEXPRESS)`
- `SQLBrowser`

---

### **Paso 2: Identificar el Nombre de la Instancia SQL Server**

Existen varias formas de identificar la instancia correcta:

#### **Opción A: Usando SQL Server Management Studio (SSMS)**
1. Abre SSMS
2. En "Nombre del servidor", haz clic en el botón de explorar
3. Ve la lista de servidores disponibles
4. Anota el nombre completo de tu instancia (ej: `DESKTOP-ABC123\SQLEXPRESS`)

#### **Opción B: Usando PowerShell**
```powershell
# Ver instancias de SQL Server instaladas
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server' | Select-Object InstalledInstances
```

#### **Opción C: Usando Símbolo del sistema**
```cmd
sqllocaldb info
```

---

### **Paso 3: Iniciar SQL Server Express**

Si el servicio no está ejecutándose:

#### **Opción A: Desde Servicios de Windows**
1. Presiona `Win + R` y escribe `services.msc`
2. Busca "SQL Server (SQLEXPRESS)"
3. Haz clic derecho ? Iniciar
4. Haz clic derecho ? Propiedades ? Tipo de inicio: Automático

#### **Opción B: Desde PowerShell (Ejecutar como Administrador)**
```powershell
# Iniciar SQL Server Express
Start-Service -Name "MSSQL`$SQLEXPRESS"

# Iniciar SQL Server Browser
Start-Service -Name "SQLBrowser"

# Configurar para inicio automático
Set-Service -Name "MSSQL`$SQLEXPRESS" -StartupType Automatic
Set-Service -Name "SQLBrowser" -StartupType Automatic
```

---

### **Paso 4: Actualizar la Cadena de Conexión**

Una vez que identifiques el nombre correcto de tu instancia, actualiza el archivo `appsettings.json`:

#### **Opciones comunes de cadena de conexión:**

**1. SQL Server Express con instancia nombrada:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DMGOTRAVELDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**2. SQL Server Express con nombre de computadora:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=TU-NOMBRE-PC\\SQLEXPRESS;Database=DMGOTRAVELDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**3. SQL Server LocalDB (alternativa si no tienes SQL Server Express):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DMGOTRAVELDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**4. SQL Server con puerto específico:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=DMGOTRAVELDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

**5. SQL Server con autenticación SQL:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DMGOTRAVELDB;User Id=sa;Password=TuContraseña;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

---

## ?? **Verificar la Conexión**

### **Opción 1: Usando SQL Server Management Studio (SSMS)**
1. Abre SSMS
2. Conecta con el nombre de servidor identificado
3. Si conecta exitosamente, usa ese nombre en tu cadena de conexión

### **Opción 2: Usando sqlcmd**
```cmd
sqlcmd -S localhost\SQLEXPRESS -E
```

Si conecta, verás el prompt `1>`. Escribe `exit` para salir.

---

## ?? **Instalar SQL Server Express (si no está instalado)**

### **Descargar e Instalar:**
1. Ve a: https://www.microsoft.com/es-es/sql-server/sql-server-downloads
2. Descarga **SQL Server Express**
3. Ejecuta el instalador
4. Selecciona "Instalación básica"
5. Acepta los términos y continúa
6. Anota el nombre de la instancia que se crea (generalmente `SQLEXPRESS`)

### **Instalar SQL Server Management Studio (SSMS) - Recomendado:**
1. Ve a: https://aka.ms/ssmsfullsetup
2. Descarga e instala SSMS
3. Usa SSMS para administrar tus bases de datos

---

## ?? **Solución Alternativa: Usar SQL Server LocalDB**

Si prefieres usar LocalDB (viene con Visual Studio), usa esta cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DMGOTRAVELDB;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

LocalDB es más simple y no requiere configuración adicional.

---

## ?? **Comandos para Ejecutar las Migraciones**

Una vez que tengas SQL Server funcionando y la cadena de conexión correcta:

### **Opción 1: Usando dotnet CLI**
```bash
# Eliminar base de datos anterior (si existe)
dotnet ef database drop --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL --force

# Crear nueva migración
dotnet ef migrations add InitialCreate --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL

# Aplicar migración
dotnet ef database update --project DMGOTRAVEL.Infrastructure --startup-project DMGOTRAVEL
```

### **Opción 2: Usando Package Manager Console en Visual Studio**
```powershell
# Eliminar base de datos anterior (si existe)
Drop-Database -Context DMGOTRAVELDbContext

# Crear nueva migración
Add-Migration InitialCreate -Project DMGOTRAVEL.Infrastructure -StartupProject DMGOTRAVEL

# Aplicar migración
Update-Database -Project DMGOTRAVEL.Infrastructure -StartupProject DMGOTRAVEL
```

---

## ? **Verificar que la Base de Datos se Creó**

### **Usando SSMS:**
1. Conéctate a tu instancia SQL Server
2. Expande "Bases de datos"
3. Deberías ver `DMGOTRAVELDB`

### **Usando sqlcmd:**
```cmd
sqlcmd -S localhost\SQLEXPRESS -E -Q "SELECT name FROM sys.databases WHERE name = 'DMGOTRAVELDB'"
```

---

## ?? **Problemas Comunes y Soluciones**

### **Error: "Network-related or instance-specific error"**
- ? Verifica que SQL Server esté ejecutándose
- ? Verifica el nombre de la instancia
- ? Habilita TCP/IP en SQL Server Configuration Manager

### **Error: "Login failed for user"**
- ? Verifica las credenciales si usas autenticación SQL
- ? Asegúrate de que el usuario de Windows tiene permisos

### **Error: "Cannot create database"**
- ? Verifica que tienes permisos de administrador
- ? Verifica que hay espacio en disco

---

## ?? **¿Necesitas Ayuda?**

Si sigues teniendo problemas:

1. **Comparte el resultado de:**
   ```powershell
   Get-Service -Name *SQL*
   ```

2. **Comparte el resultado de:**
   ```powershell
   Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Microsoft SQL Server' | Select-Object InstalledInstances
   ```

3. **Indica qué versión de Visual Studio y SQL Server tienes instalada**

---

?? **Recomendación:** Si estás empezando, usa **LocalDB** ya que es más simple y viene incluido con Visual Studio.

