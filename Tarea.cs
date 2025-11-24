// -------------------------------------------------------------------------
// Clase: Tarea
// Descripción:
//     Representa una tarea dentro del gestor.
//     Contiene un ID único, un título, una descripción opcional
//     y un estado que indica si está completada o no.
//     Esta clase se utiliza en Program.cs dentro de la lista global "tareas".
// -------------------------------------------------------------------------

public class Tarea
{
    // -------------------------------------------------------------
    // PROPIEDAD: Id
    // Descripción:
    //     Identificador único de la tarea.
    //     Se asigna automáticamente desde Program.cs con contadorId.
    // -------------------------------------------------------------
    public int Id { get; set; }

    // -------------------------------------------------------------
    // PROPIEDAD: Titulo
    // Descripción:
    //     Texto obligatorio que describe el nombre de la tarea.
    // -------------------------------------------------------------
    public required string Titulo { get; set; }

    // -------------------------------------------------------------
    // PROPIEDAD: Descripcion
    // Descripción:
    //     Texto opcional que detalla más información sobre la tarea.
    // -------------------------------------------------------------
    public string? Descripcion { get; set; }

    // -------------------------------------------------------------
    // PROPIEDAD: Completada
    // Descripción:
    //     Estado de la tarea.
    //     false = pendiente
    //     true  = completada
    // -------------------------------------------------------------
    public bool Completada { get; set; }
}