# 💰 Gestor de Gastos Personales (Console App)

Una aplicación de consola robusta desarrollada en C# y .NET 8 para la gestión y seguimiento de finanzas personales. Este proyecto demuestra la implementación de una arquitectura Backend real, conectando la lógica de negocio con una base de datos relacional mediante un ORM y generando reportes corporativos automatizados.

## 🚀 Características Técnicas Destacadas

Este sistema fue construido aplicando los estándares y herramientas de la industria para el desarrollo de software Backend:

* **CRUD Completo:** Implementación de las operaciones Create, Read, Update y Delete interactuando directamente con la base de datos para gestionar el flujo del dinero (gastos e inversiones).
* **Persistencia de Datos (ORM):** Uso de **Entity Framework Core** con un enfoque *Code-First*. Las tablas de la base de datos se generan y actualizan dinámicamente a partir de las clases de C# mediante **Migraciones**.
* **Base de Datos Relacional:** Integración con **SQL Server** (LocalDB) para el almacenamiento seguro y persistente de los registros financieros.
* **Procesamiento de Datos (LINQ):** Uso de *Language Integrated Query* (LINQ) y expresiones Lambda para delegar cálculos matemáticos complejos directamente al motor de la base de datos (Ej: Totalización del capital acumulado).
* **Generación de Reportes Corporativos:** Implementación de la librería externa **ClosedXML** para exportar la base de datos completa a un archivo `.xlsx` (Microsoft Excel) de forma nativa.
* **Diseño de Interfaz en Consola:** Menú interactivo estructurado con `switch` y validación de entradas, utilizando códigos de color para mejorar la Experiencia de Usuario (UX) y el manejo de errores.

## 🛠️ Tecnologías Utilizadas

* **Lenguaje:** C#
* **Framework:** .NET 8 (Aplicación de Consola)
* **Base de Datos:** SQL Server LocalDB
* **ORM:** Entity Framework Core 8.0.x
* **Librerías Externas (NuGet):** * `Microsoft.EntityFrameworkCore.SqlServer`
  * `Microsoft.EntityFrameworkCore.Tools`
  * `ClosedXML`

## 🎮 Cómo ejecutar el proyecto

1. Clona este repositorio en tu máquina local.
2. Abre la solución en Visual Studio 2022.
3. Abre la Consola del Administrador de Paquetes (Package Manager Console) y ejecuta el comando `Update-Database` para que Entity Framework construya la base de datos SQL en tu equipo.
4. Ejecuta el proyecto y utiliza el teclado numérico para navegar por el menú financiero.
5. Al utilizar la opción "Exportar a Excel", el archivo `ReporteGastos.xlsx` se generará automáticamente en la ruta `/bin/Debug/net8.0/`.