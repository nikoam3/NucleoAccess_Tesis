
---

# NucleoAccess - Sistema de Gestión de Accesos

**NucleoAccess** es una solución de software diseñada para la gestión integral de accesos en entornos críticos, con un enfoque específico en la seguridad radiológica y la gestión de reportes.

## 🚀 Características Principales

* **Gestión Integral de Personal:** Administración completa de perfiles de usuario y asignación de dispositivos de identificación (Tarjetas RFID).
* **Control de Permisos y Accesos:** Configuración dinámica de permisos por zona, permitiendo o denegando el ingreso según el perfil del operario.
* **Trazabilidad Avanzada:** Visualización interactiva de movimientos del personal, permitiendo auditar la permanencia exacta (en minutos) por zona y día.
* **Gestión de Zonas:** Configuración de accesos y requisitos específicos para áreas de alta complejidad y zona convencional.
* **Reportes Escalables:** Consultas optimizadas con filtros dinámicos de volumen de datos (10, 50, 100+ registros) para un rendimiento eficiente.
* **Arquitectura en la Nube:** Persistencia de datos gestionada íntegramente en Azure SQL Database.

## 🛠️ Stack Tecnológico

* **Lenguaje:** C# / .NET.
* **Interfaz:** Windows Forms (WinForms) con visualizaciones avanzadas mediante `System.Windows.Forms.DataVisualization`.
* **Persistencia:** Entity Framework Core con patrón Repository y Service.
* **Base de Datos:** Azure SQL Database (Cloud).
* **Infraestructura:** Microsoft Azure (Resource Groups y SQL Server).

## 📂 Estructura del Proyecto

El proyecto sigue una arquitectura organizada por capas para garantizar la mantenibilidad:
* **/Models:** Definición de entidades de la base de datos (AccessLogs, Users, Zones, etc.).
* **/DTO:** Objetos de transferencia de datos para optimizar las consultas.
* **/Repository:** Lógica de acceso a datos e interacción con `NucleoAccessContext`.
* **/Service:** Lógica de negocio y validaciones de seguridad radiológica.
* **/Forms:** Capa de interfaz de usuario donde se encuentran diseñadas todas las ventanas, diálogos y controles personalizados del sistema.

## 📊 Visualización de Trazabilidad
El sistema incluye un módulo de trazabilidad que agrupa los movimientos por carriles diarios, facilitando la detección de desvíos en los protocolos de seguridad de la central.

![alt text](image.png)

## ⚙️ Instalación

1. [Descargar Ejecutable aquí](https://github.com/nikoam3/NucleoAccess_Tesis/releases/tag/NucleoAccess)  
2. Ejecutar Setup.exe

---

## 👤 Autor
* **Amaya Nicolas Agustin** - *Desarrollador Principal*

---


[def]: image.png
