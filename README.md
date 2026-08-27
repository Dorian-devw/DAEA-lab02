# Laboratorio 02 - DAEA Systems 🚛⚖️
**Sistema Empresarial de Control de Balanza, Ingresos y Salidas Vehiculares**

Aplicación de escritorio desarrollada en **WPF (.NET Framework 4.7.2)** aplicando el patrón **MVVM (Model-View-ViewModel)** y un diseño estético moderno **Dark Theme** con íconos de **FontAwesome** y animaciones fluidas.

---

## 🌟 Características Principales

- **🔐 Módulo de Autenticación**:
  - Pantalla de inicio de sesión segura con tarjeta flotante y validación de credenciales (`admin` / `admin`).
- **🗂️ Menú Principal Animado**:
  - Menú lateral interactivo con desplegables animados en curva de desaceleración suave (`CubicEase` flyout).
- **🚛 Registro de Ingresos de Vehículos**:
  - Captura de datos de pesaje en balanza: Tipo/Número de Documento, Placa, Turno, Conductor, Cliente y Peso de Ingreso (kg).
  - Formulario adaptado a tamaño completo (`690px`) sin barras de desplazamiento innecesarias.
  - Desplegables `ComboBox` oscuros 100% personalizados (`#282A36` / `#21232F`).
- **🚚 Registro de Salidas de Vehículos**:
  - Formulario dedicado para el control de pesaje al momento de la salida de la flota.
- **📋 Mantenimientos del Sistema**:
  - **Conductores**: Listado y registro oficial de conductores asignados a sus licencias y empresas transportistas.
  - **Transportistas**: Registro de RUC, Razón Social, Teléfono y Dirección de empresas de carga.
  - **Camiones**: Control de flota de vehículos con marca, modelo, capacidad en toneladas y estado operativo.
  - **Productos**: Catálogo de carga con códigos, unidades de medida y stock actual.
- **📊 Reportes y Consultas Avanzadas**:
  - **Listado y Reporte de Ingresos**: Tabla `DataGrid` con los 7 campos requeridos (Fecha, Placa, Turno, Conductor, Producto, Peso, Transporte) y panel de búsqueda con 5 filtros (Fecha Inicio, Fecha Fin, Placa, Nombre Conductor, Nombre Producto).
  - **Reporte Consolidado de Cargas**: Resumen global de pesaje acumulado de entradas y salidas con tarjetas estadísticas.
- **⚙️ Ajustes del Sistema**:
  - Configuración general de la empresa, sucursal, alertas de balanza e impresión de tickets.

---

## 🛠️ Tecnologías y Librerías

- **Framework**: .NET Framework 4.7.2 (WPF)
- **Lenguaje**: C# 7.3
- **Arquitectura**: MVVM (Model-View-ViewModel)
- **Íconos**: `FontAwesome.WPF` v4.7.0.9
- **Controles**: WPF XAML Custom Controls (Borders, Custom DataGrid, Custom ComboBox, Custom DatePicker, DoubleAnimations)

---

## 🚀 Requisitos e Instalación

### Prerrequisitos
1. Windows 10 u 11.
2. Visual Studio 2019 / 2022 / Community 2026 con la carga de trabajo **Desarrollo de escritorio de .NET**.
3. MSBuild o CLI de .NET Framework.

### Pasos para Ejecutar el Proyecto

1. **Clonar el repositorio**:
   ```bash
   git clone https://github.com/Dorian-devw/DAEA-lab02.git
   cd DAEA-lab02
   ```

2. **Compilar desde Consola con MSBuild**:
   ```powershell
   & "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" daea-lab02-fso.csproj /t:Build /p:Configuration=Debug
   ```

3. **Ejecutar la aplicación**:
   El ejecutable generado se encuentra en:
   ```text
   bin\Debug\daea-lab02-fso.exe
   ```

4. **Credenciales de Acceso por Defecto**:
   - **Usuario**: `admin`
   - **Contraseña**: `admin`

---

## 📌 Configuración del Repositorio Git Remote

Si estás inicializando el proyecto en un nuevo repositorio de GitHub, ejecuta los siguientes comandos en la terminal:

```bash
git remote add origin https://github.com/Dorian-devw/DAEA-lab02.git
git branch -M main
git add .
git commit -m "feat: Sistema de Control de Balanza completo con Dark Theme y MVVM"
git push -u origin main
```

---

## 👤 Autor

Desarrollado para la asignatura **DAEA (Desarrollo de Aplicaciones Empresariales Avanzadas)** - Tecsup.
