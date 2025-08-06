# 🎭 ReservaTeatro

**ReservaTeatro** es una aplicación de escritorio (WPF) diseñada para gestionar de manera integral las **reservas de obras teatrales**, tomando como referencia el funcionamiento real del **Teatro Nacional Eduardo Brito** en la República Dominicana.

> 🛠 Proyecto desarrollado en Visual Studio 2022 utilizando C# y SQL Server.

---

## 📌 Descripción del proyecto

El presente proyecto surge ante la carencia de una plataforma centralizada que permita gestionar digitalmente las funciones y reservas del Teatro Nacional. Aunque actualmente existen métodos manuales y plataformas externas para la venta de entradas, **no hay una herramienta interna que controle de forma unificada todo el proceso** de programación, reservas y administración de funciones.

Esta aplicación busca llenar ese vacío con un sistema completo, intuitivo y adaptable a escenarios reales.

---

## 👥 Funcionalidades para usuarios

- Registro y autenticación de usuarios.
- Visualización de funciones teatrales disponibles.
- Reserva inmediata de asientos según disponibilidad.
- Consulta de reservas realizadas.

---

## 🔐 Funcionalidades para administradores

El módulo administrativo incluye operaciones **CRUD** completas sobre las siguientes entidades:

- 🎭 **Obras teatrales**  
- 📅 **Funciones (fechas y horarios por obra)**  
- 🧑‍🎤 **Actores**  
- 🎬 **Directores**  
- 💺 **Salas**  
- 💵 **Precios por función**

Esto permite a los administradores:
- Crear nuevas obras y asignarles funciones.
- Modificar y eliminar registros obsoletos.
- Controlar el catálogo completo del teatro desde una sola herramienta.

---

## 🧱 Estructura del sistema

- **Frontend:** Interfaz de usuario en WPF (Windows Presentation Foundation)
- **Backend:** Lógica de negocio en C#
- **Base de datos:** SQL Server (local)
- **Persistencia:** ADO.NET para conexión a base de datos

---

## Estudiantes

- Yessica Cuevas - 10155994
- Yira Tavarez - 10154121

---

## 📸 Vista previa

```md
![Inicio de sesión](<img width="886" height="510" alt="image" src="https://github.com/user-attachments/assets/3ba83d59-edae-4e97-917b-8996cde8bfce" />
)

![Panel administrador](<img width="661" height="922" alt="image" src="https://github.com/user-attachments/assets/3dfb2233-f29b-45d8-af71-5e9069b2d1cf" />
)
