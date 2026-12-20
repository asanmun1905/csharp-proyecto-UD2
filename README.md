# Agencia de viajes · Proyecto Final UD2

**Autor:** Adrián Sánchez Muñoz · **Módulo:** Desarrollo de interfaces · **Tecnología:** WPF (C#, .NET 8) + SQLite

## 1. Tema elegido

Una pequeña aplicación de escritorio para una **agencia de viajes**: se gestionan los **destinos** que ofrece la agencia y los **viajes** organizados a cada uno de ellos (precio, fecha de salida, duración y plazas disponibles).

## 2. Tablas y relación

Relación **1:N**: un destino tiene muchos viajes, y cada viaje pertenece a un único destino.

| Destinos (tabla principal) | Tipo |
|---|---|
| Id (PK, autoincremental) | INTEGER |
| Nombre | TEXT |
| Pais | TEXT |
| Continente | TEXT |

| Viajes (tabla secundaria) | Tipo |
|---|---|
| Id (PK, autoincremental) | INTEGER |
| Nombre | TEXT |
| DestinoId (FK → Destinos.Id) | INTEGER |
| Precio | REAL |
| Fecha (salida, `yyyy-MM-dd`) | TEXT |
| DuracionDias | INTEGER |
| Plazas | INTEGER |

Las tablas se crean desde C# con `CREATE TABLE IF NOT EXISTS` al arrancar (`Database/AgenciaDb.cs`). Si la base de datos está vacía se cargan datos de ejemplo.

## 3. Qué hace la aplicación

- **Listado principal** de destinos (`ListBox` con `ItemsSource`, `DisplayMemberPath` y `SelectedValuePath`) con búsqueda por ciudad o país.
- **Listado sincronizado** de viajes (`DataGrid`): al seleccionar un destino (`SelectionChanged`) se cargan sus viajes con una consulta con parámetros (`WHERE v.DestinoId = @destinoId`). El botón *Ver todos los viajes* quita la selección.
- **Filtros**: búsqueda por nombre del viaje y precio máximo (slider). Se combinan con el destino seleccionado.
- **CRUD completo** en las dos tablas (insertar, listar, actualizar y eliminar) siempre con consultas parametrizadas.
- **Validaciones**: campos obligatorios, números válidos (precio > 0, días > 0, plazas ≥ 0) y fecha elegida.
- **Mensajes** (`MessageBox`) al añadir, actualizar, eliminar y ante errores. Al eliminar un destino se avisa de cuántos viajes se borrarán con él.

## 4. Decisiones de diseño visual

- **Colores:** fondo general verde grisáceo muy suave, cabecera verde esmeralda oscuro y tarjetas blancas con esquinas redondeadas. Los **paneles de edición tienen fondo arena/crema** para diferenciarlos del resto.
- **Botones:** verde para *Guardar*, azul para *Limpiar* y *Ver todos*, rojo para *Eliminar*.
- **Precio con color:** verde (menos de 600 €), ámbar (600-1.499 €) y rojo suave (1.500 € o más), con leyenda bajo la tabla.
- **Iconos** de *Segoe MDL2 Assets* en cabecera, títulos de panel, búsquedas y botones.
- **Distribución:** `Grid` de tres columnas (destinos · viajes · edición), márgenes de 5 px, `FontSize` 14 y títulos en negrita.
- **Tooltips** en buscadores, slider, campos y botones.

## 5. Capturas de pantalla

| Captura | Archivo |
|---|---|
| Listado principal | ![Listado principal](capturas/01_listado_principal.png) |
| Listado secundario | ![Listado secundario](capturas/02_listado_secundario.png) |
| Panel de edición | ![Panel de edición](capturas/03_panel_edicion.png) |
| Filtrado o búsqueda | ![Filtrado](capturas/04_filtrado.png) |
| CRUD en funcionamiento | ![CRUD](capturas/05_crud.png) |

## 6. Notas para ejecutar el proyecto

1. Abrir `AgenciaViajes.sln` con **Visual Studio 2022** (carga de trabajo *Desarrollo de escritorio con .NET*) y pulsar **F5**.
2. El paquete NuGet `Microsoft.Data.Sqlite` se restaura solo; no hay que instalar nada más.
3. La base de datos `agencia.db` está dentro de la carpeta del proyecto con *Copy to Output Directory = Copy if newer*, y la aplicación la abre desde la carpeta del ejecutable.
4. Los cambios que se hacen en la aplicación se guardan en la copia de `bin/…/agencia.db`. Para volver a los datos iniciales, borrar esa copia (se vuelve a copiar al compilar).

## 7. Estructura del proyecto

```
AgenciaViajes/
├── Models/        Destino.cs, Viaje.cs
├── Database/      AgenciaDb.cs (consultas), DatosEjemplo.cs
├── Converters/    PrecioABrushConverter.cs (color según precio)
├── Ventanas/      MainWindow.xaml / .xaml.cs
├── App.xaml       Colores y estilos
└── agencia.db     Base de datos SQLite
```
