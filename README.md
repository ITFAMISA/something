# Sistema de Control de Asistencia con ZKTeco e Impresión Automática de Tickets

Sistema completo de control de asistencia en C# con Windows Forms .NET 8.0 que se integra con dispositivos biométricos ZKTeco mediante el SDK zkemkeeper.dll y genera automáticamente tickets impresos minimalistas en impresora térmica GTP801 GHIA cada vez que un empleado registra su entrada/salida.

## Características Principales

- **Integración con Dispositivos ZKTeco**: Conexión en tiempo real con lectores biométricos
- **Impresión Automática de Tickets**: Tickets minimalistas (2-3 líneas) en impresora térmica
- **Monitoreo en Tiempo Real**: Pantalla de monitoreo que actualiza automáticamente
- **Gestión Completa de Empleados**: CRUD completo con sincronización al dispositivo
- **Reportes y Análisis**: Generación de reportes de asistencia
- **Arquitectura en Capas**: Repository Pattern, Service Layer, Dependency Injection
- **Base de Datos MySQL**: Entity Framework Core para acceso a datos

## Tecnologías Utilizadas

- **.NET 8.0**: Framework principal
- **Windows Forms**: Interfaz gráfica de usuario
- **C# 12.0**: Lenguaje de programación
- **MySQL 8.0+**: Base de datos
- **Entity Framework Core 8.0**: ORM
- **zkemkeeper.dll**: SDK para dispositivos ZKTeco
- **Serilog**: Logging avanzado
- **BCrypt.Net**: Hash de contraseñas

## Requisitos Previos

### Software Requerido

1. **Visual Studio 2022** (versión 17.8 o superior)
   - Con carga de trabajo ".NET Desktop Development"
   - SDK de .NET 8.0 instalado

2. **MySQL Server 8.0** o superior
   - MySQL Workbench (recomendado para administración)

3. **zkemkeeper.dll** (SDK de ZKTeco)
   - Descargar del sitio oficial de ZKTeco
   - Registrar como componente COM

4. **Impresora Térmica GTP801 GHIA**
   - Driver instalado
   - Configurada en Windows

### Hardware Requerido

- **Dispositivo ZKTeco**: Lector biométrico compatible (K40, K50, etc.)
- **Impresora Térmica**: GTP801 GHIA con papel térmico de 80mm
- **Red Local**: Para comunicación con el dispositivo ZKTeco

## Instalación

### 1. Clonar o Descargar el Proyecto

```bash
git clone <repository-url>
cd AttendanceSystem
```

### 2. Configurar la Base de Datos

#### 2.1 Crear la Base de Datos

Abra MySQL Workbench o la línea de comandos de MySQL y ejecute:

```bash
mysql -u root -p < DatabaseScripts/01_CreateDatabase.sql
```

Esto creará la base de datos `AttendanceDB` con todas las tablas necesarias.

#### 2.2 Cargar Datos Iniciales

```bash
mysql -u root -p < DatabaseScripts/02_SeedData.sql
```

Esto insertará:
- Usuario administrador por defecto (admin/admin123)
- Departamento general
- Template de ticket minimalista
- Datos de ejemplo (opcional)

### 3. Configurar la Cadena de Conexión

Edite el archivo `AttendanceSystem/appsettings.json` y actualice la cadena de conexión:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AttendanceDB;User=root;Password=TU_CONTRASEÑA;Port=3306;"
  }
}
```

Reemplace `TU_CONTRASEÑA` con la contraseña de su servidor MySQL.

### 4. Configurar el SDK zkemkeeper.dll

#### 4.1 Obtener el SDK

1. Descargue el SDK zkemkeeper.dll del sitio oficial de ZKTeco
2. Copie `zkemkeeper.dll` a la carpeta del proyecto o a una ubicación del sistema

#### 4.2 Registrar el Componente COM

Abra una terminal de PowerShell/CMD **como Administrador** y ejecute:

```bash
regsvr32 "ruta\a\zkemkeeper.dll"
```

Debería ver un mensaje confirmando el registro exitoso.

#### 4.3 Configurar en Visual Studio

Si el proyecto no reconoce automáticamente el componente COM:

1. Clic derecho en el proyecto → **Add** → **COM Reference**
2. Busque "zkemkeeper" en la lista
3. Marque la casilla y haga clic en **OK**

### 5. Configurar el Dispositivo ZKTeco

#### 5.1 Configuración de Red del Dispositivo

1. Acceda al menú del dispositivo ZKTeco
2. Vaya a **Communication** → **Ethernet**
3. Configure una IP estática en su red local (ej: 192.168.1.100)
4. Anote la IP y el puerto (generalmente 4370)

#### 5.2 Configurar en la Aplicación

1. Inicie sesión en la aplicación (admin/admin123)
2. Vaya a **Dispositivos** → **Agregar Dispositivo**
3. Ingrese:
   - Nombre: "ZKTeco Principal"
   - IP: La IP de su dispositivo (ej: 192.168.1.100)
   - Puerto: 4370
   - Ubicación: "Recepción"
4. Haga clic en **Probar Conexión** para verificar
5. Guarde la configuración

### 6. Configurar la Impresora Térmica

#### 6.1 Instalar Driver

1. Instale el driver de la impresora GTP801 GHIA
2. Agregue la impresora en Windows (**Configuración** → **Dispositivos** → **Impresoras y escáneres**)
3. Anote el nombre exacto de la impresora en Windows

#### 6.2 Configurar en appsettings.json

Edite el archivo `appsettings.json`:

```json
{
  "PrinterSettings": {
    "DefaultPrinterName": "GTP801",  // Nombre exacto de la impresora
    "PaperWidthMm": 80,
    "FontSize": 10,
    "PrintTimeoutSeconds": 5,
    "MaxPrintRetries": 3,
    "MinimalMode": true
  }
}
```

#### 6.3 Configurar en la Aplicación

1. Vaya a **Impresoras** → **Agregar Impresora**
2. Seleccione la impresora del sistema
3. Asígnela al dispositivo ZKTeco correspondiente
4. Pruebe la impresión con **Imprimir Prueba**

### 7. Compilar y Ejecutar

#### 7.1 Abrir en Visual Studio

1. Abra `AttendanceSystem.sln` en Visual Studio 2022
2. Espere a que se restauren los paquetes NuGet

#### 7.2 Compilar el Proyecto

1. Seleccione la configuración **Debug** o **Release**
2. Presione **F6** o vaya a **Build** → **Build Solution**
3. Verifique que no haya errores de compilación

#### 7.3 Ejecutar la Aplicación

1. Presione **F5** o haga clic en **Start**
2. Se abrirá la pantalla de login
3. Ingrese las credenciales por defecto:
   - **Usuario**: admin
   - **Contraseña**: admin123

## Uso del Sistema

### Inicio de Sesión

1. Ejecute la aplicación
2. Ingrese usuario y contraseña
3. Haga clic en **Iniciar Sesión**

### Dashboard

El dashboard muestra un resumen del día:
- Total de empleados
- Presentes hoy
- Retardos
- Dispositivos activos
- Últimas 10 asistencias

### Gestión de Empleados

#### Agregar Empleado

1. Vaya a **Empleados** → **Gestión de Empleados**
2. Haga clic en **Agregar**
3. Complete los datos:
   - **ID Empleado**: ID único para el dispositivo ZKTeco
   - **Nombre y Apellido**
   - **Departamento**
   - **Puesto, Email, Teléfono**
   - **Fecha de Contratación**
   - **Estado**: Activo/Inactivo
4. Haga clic en **Guardar**
5. Opcionalmente, registre la huella en el dispositivo ZKTeco

#### Registrar Huella en Dispositivo

1. Acceda físicamente al dispositivo ZKTeco
2. Vaya al menú de **User Management**
3. Agregue el usuario con el mismo **ID Empleado**
4. Registre las huellas dactilares o rostro
5. El sistema sincronizará automáticamente

### Monitoreo en Tiempo Real

1. Vaya a **Asistencia** → **Monitoreo en Tiempo Real**
2. La pantalla mostrará:
   - Fecha y hora actual
   - Estado de dispositivos conectados
   - Estadísticas del día
   - Grid con últimas 50 asistencias

#### Funcionamiento

Cuando un empleado registra su asistencia en el dispositivo:

1. **El dispositivo captura** la huella/rostro
2. **El sistema recibe** el evento en tiempo real
3. **Busca el empleado** en la base de datos
4. **Calcula el estado** (a tiempo, retardo, etc.)
5. **Guarda el registro** en la base de datos
6. **Imprime el ticket** automáticamente (2-3 líneas)
7. **Actualiza la pantalla** de monitoreo

#### Formato del Ticket Minimalista

```
ID: 001
19/11/25 08:45
E
```

Donde:
- Línea 1: ID del empleado
- Línea 2: Fecha y hora
- Línea 3: E (Entrada) o S (Salida)

### Registros de Asistencia

1. Vaya a **Asistencia** → **Registros de Asistencia**
2. Seleccione rango de fechas
3. Haga clic en **Buscar**
4. Puede exportar a Excel o reimprimir tickets

### Gestión de Horarios

1. Vaya a **Empleados** → **Horarios**
2. Seleccione un empleado
3. Configure horarios por día de la semana:
   - Hora de entrada
   - Hora de salida
   - Período de gracia (minutos)

### Reportes

1. Vaya a **Reportes** → **Generar Reportes**
2. Seleccione el tipo de reporte:
   - Asistencia por período
   - Retardos
   - Faltas
   - Horas trabajadas
3. Configure filtros
4. Genere y exporte

### Configuración del Sistema

1. Vaya a **Configuración** → **Configuración General**
2. Ajuste parámetros del sistema
3. Configure tolerancias de retardo
4. Personalice plantillas de tickets

## Arquitectura del Sistema

### Estructura de Carpetas

```
AttendanceSystem/
├── Models/                 # Entidades y DTOs
│   ├── Enums/             # Enumeraciones
│   └── DTOs/              # Data Transfer Objects
├── Data/                   # DbContext
├── Repositories/           # Acceso a datos
│   └── Interfaces/
├── Services/               # Lógica de negocio
│   ├── Interfaces/
│   └── Background/        # Servicios en segundo plano
├── Forms/                  # Formularios de Windows Forms
├── Utils/                  # Utilidades y helpers
├── Resources/              # Recursos (imágenes, iconos)
└── Properties/             # Propiedades del proyecto
```

### Patrones Utilizados

- **Repository Pattern**: Abstracción del acceso a datos
- **Service Layer**: Lógica de negocio separada
- **Dependency Injection**: IoC container con Microsoft.Extensions.DependencyInjection
- **Event-Driven**: Comunicación mediante eventos para tiempo real

## Flujo de Proceso de Asistencia

```
1. Empleado coloca huella en dispositivo ZKTeco
   ↓
2. Dispositivo valida y genera evento
   ↓
3. RealtimeListenerService recibe evento
   ↓
4. AttendanceService procesa:
   - Busca empleado en BD
   - Calcula estado (a tiempo/retardo)
   - Guarda registro
   ↓
5. TicketPrinterService imprime ticket minimalista
   ↓
6. Actualiza registro con estado de impresión
   ↓
7. Notifica a FormRealtimeMonitor
   ↓
8. La UI actualiza el grid en tiempo real
```

## Solución de Problemas

### No se Puede Conectar al Dispositivo ZKTeco

**Posibles causas:**

1. **IP incorrecta**: Verifique la IP del dispositivo
2. **Firewall**: Desactive temporalmente o agregue excepción para el puerto 4370
3. **Red diferente**: Asegúrese de que el dispositivo y la PC estén en la misma red
4. **zkemkeeper.dll no registrado**: Vuelva a registrar el COM

**Solución:**

```bash
# Verificar conectividad
ping 192.168.1.100

# Verificar puerto
telnet 192.168.1.100 4370
```

### No Imprime Tickets

**Posibles causas:**

1. **Impresora no configurada**: Verifique en Windows que la impresora esté lista
2. **Nombre incorrecto**: El nombre en appsettings.json debe coincidir exactamente
3. **Sin papel**: Verifique que haya papel térmico
4. **Cola de impresión atascada**: Limpie la cola de impresión de Windows

**Solución:**

1. Vaya a **Impresoras** → **Imprimir Prueba**
2. Verifique los logs en `Logs/attendance-log-*.txt`

### Error de Conexión a MySQL

**Posibles causas:**

1. **MySQL no está ejecutándose**: Inicie el servicio de MySQL
2. **Credenciales incorrectas**: Verifique usuario y contraseña
3. **Base de datos no existe**: Ejecute el script de creación

**Solución:**

```bash
# Verificar servicio MySQL
net start MySQL80

# Probar conexión
mysql -u root -p
```

### El Monitoreo en Tiempo Real No Actualiza

**Posibles causas:**

1. **Servicio no iniciado**: Vaya a **Asistencia** → **Iniciar Monitoreo**
2. **Dispositivo desconectado**: Verifique conexión del dispositivo
3. **Eventos no configurados**: El dispositivo debe tener eventos en tiempo real habilitados

**Solución:**

1. Reinicie el servicio de monitoreo
2. Verifique logs para errores de conexión
3. Reconecte el dispositivo manualmente

## Credenciales por Defecto

**Usuario Administrador:**
- **Usuario**: admin
- **Contraseña**: admin123

**IMPORTANTE**: Cambie la contraseña del administrador después de la primera configuración.

## Logs

Los logs del sistema se guardan en:

```
AttendanceSystem/Logs/attendance-log-YYYY-MM-DD.txt
```

Niveles de log:
- **Information**: Operaciones normales
- **Warning**: Advertencias
- **Error**: Errores que no detienen la aplicación
- **Fatal**: Errores críticos

## Migración de Entity Framework Core

Si necesita realizar migraciones de base de datos:

```bash
# Instalar herramientas EF Core
dotnet tool install --global dotnet-ef

# Crear migración
dotnet ef migrations add NombreMigracion

# Aplicar migración
dotnet ef database update
```

## Personalización

### Cambiar Formato de Ticket

Edite `TicketPrinterService.cs` en el método `PrintUsingPrintDocument`:

```csharp
// Personalizar líneas del ticket
string line1 = $"ID: {job.EmployeeId}";
string line2 = job.CheckTime.ToString("dd/MM/yy HH:mm");
string line3 = job.CheckType == CheckType.In ? "E" : "S";
```

### Cambiar Período de Gracia por Defecto

Edite `appsettings.json`:

```json
{
  "AttendanceSettings": {
    "GracePeriodMinutes": 15  // Cambiar a los minutos deseados
  }
}
```

### Cambiar Logo de la Empresa

1. Coloque su logo en `Resources/logo.png`
2. Edite `appsettings.json`:

```json
{
  "AppSettings": {
    "CompanyName": "Mi Empresa",
    "LogoPath": "Resources/logo.png"
  }
}
```

## Licencia

Este proyecto es de uso privado. Todos los derechos reservados.

## Soporte Técnico

Para soporte técnico, consulte:

- **Documentación de ZKTeco**: https://www.zkteco.com
- **Entity Framework Core**: https://docs.microsoft.com/ef/core/
- **Windows Forms**: https://docs.microsoft.com/dotnet/desktop/winforms/

## Notas Importantes

- Este sistema está diseñado para funcionar en **Windows** solamente
- Requiere **.NET 8.0** (no compatible con versiones anteriores)
- El SDK zkemkeeper.dll debe estar registrado como componente COM
- La impresora debe soportar comandos ESC/POS o ser compatible con Windows
- Se recomienda realizar respaldos periódicos de la base de datos

## Características de Producción

✅ Manejo robusto de errores
✅ Logging completo con Serilog
✅ Validación de datos
✅ Seguridad con hash BCrypt
✅ Arquitectura en capas
✅ Separación de responsabilidades
✅ Código limpio y comentado
✅ Reconexión automática a dispositivos
✅ Cola de impresión con reintentos
✅ Sincronización bidireccional
✅ Eventos en tiempo real

## Versión

**Versión 1.0.0** - Sistema de Control de Asistencia Completo

---

**Desarrollado con C# y .NET 8.0**
