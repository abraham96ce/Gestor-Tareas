using System;
using System.Collections.Generic; // Permite usar List<T>
using System.IO;
using System.Text.Json;

// -------------------------------------------------------------------------
// CLASE: GestorTareas
// Descripción:
//     Contiene la lógica principal del sistema de gestión de tareas.
//     Permite agregar, eliminar, editar, mostrar, completar y almacenar
//     las tareas en un archivo JSON.
// -------------------------------------------------------------------------

public static class GestorTareas {
    
    // -------------------------------------------------------------------------
    // Lista global donde guardamos las tareas. Ahora es List<Tarea> para poder
    // almacenar un objeto completo con ID, título, descripción y estado.
    // -------------------------------------------------------------------------
    public static List<Tarea> tareas = new List<Tarea>();

    // Contador para asignar IDs automáticos a cada tarea nueva.
    public static int contadorId = 1;
    
    // -------------------------------------------------------------------------
    // MÉTODO: GuardarTareas()
    // Descripción:
    //     Convierte la lista global de tareas en un archivo JSON
    //     y la guarda en "tareas.json". Si ocurre algún error (por ejemplo,
    //     falta de permisos o archivo bloqueado), muestra un mensaje sin
    //     detener el programa.
    // -------------------------------------------------------------------------

    public static void GuardarTareas(){
        // Se utiliza try para evitar que un error al serializar o escribir el archivo
        // detenga el programa. Si ocurre un problema, se manejará en el bloque catch.
        try{
            // Serializa la lista de tareas en formato JSON.
            // WriteIndented = true hace que el archivo sea más legible.
            string Json =JsonSerializer.Serialize(tareas, new JsonSerializerOptions { WriteIndented = true });
            
            // Escribe el contenido JSON directamente en el archivo "tareas.json".
            // Si el archivo no existe, lo crea automáticamente.
            File.WriteAllText("tareas.json", Json);
        
        // Se utiliza catch para capturar cualquier excepción producida durante
        // la escritura del archivo y mostrar un mensaje sin cerrar el programa.
        } catch (Exception ex){
            Console.WriteLine($"Error al guardar tareas: {ex.Message}");
        }
    }

    // -------------------------------------------------------------------------
    // MÉTODO: CargarTareas()
    // Descripción:
    //     Si existe el archivo "tareas.json", lo lee y carga su contenido
    //     como una lista de objetos Tarea.
    //
    //     También actualiza el valor de 'contadorId' para asegurar que
    //     los nuevos IDs no se repitan.
    //
    //     Si el archivo no existe o está dañado, el programa continúa
    //     funcionando y muestra un mensaje de error.
    // -------------------------------------------------------------------------

    public static void CargarTareas(){
        // Se usa try para evitar que un error al leer o deserializar el archivo JSON
        // cause que el programa falle. Cualquier error será manejado por el catch.
        try{
            // Si el archivo no existe, no hay nada que cargar, así que se regresa.
            if(!File.Exists("tareas.json"))
                return;
            
            // Lee todo el contenido del archivo JSON como texto.
            string json = File.ReadAllText("tareas.json");
            
            // Convierte el texto JSON nuevamente en una lista de objetos Tarea.
            // Si el JSON está corrupto o vacío, Deserialize puede devolver null
            var lista = JsonSerializer.Deserialize<List<Tarea>>(json);

            // Si la lista se cargó correctamente, se reemplaza la lista global.
            if(lista != null){
                tareas = lista;

                // Ajusta el contadorId al último ID usado + 1,
                // para evitar IDs duplicados al agregar nuevas tareas.
                if(tareas.Count >0)
                    contadorId = tareas[^1].Id + 1;

            }
            // Se usa catch para capturar excepciones como archivo corrupto, JSON inválido
            // o problemas de lectura, y mostrar el mensaje sin detener el programa.
        } catch(Exception ex) {
            Console.WriteLine($"Error al cargar tareas: {ex.Message}");
        }
    }

    // -------------------------------------------------------------------------
    // MÉTODO: MarcarComoCompletada()
    // Descripción:
    //     Permite al usuario elegir una tarea por ID y marcarla como completada.
    // -------------------------------------------------------------------------
    public static void MarcarComoCompletada(){
        Console.Clear();
        Console.WriteLine("--- Marcar Tarea Como Completada ---");

        // Si no hay tareas, no se puede marcar nada
        if(tareas.Count == 0){
            Console.WriteLine("No hay tareas para marcar.");
            Pausar();
            return;
        }

        // Muestra todas las tareas con su estado actual
        Console.WriteLine("\n--- Lista de Tareas ---");
        foreach(var t in tareas){
            Console.WriteLine($"{t.Id}. {t.Titulo} (Completada: {(t.Completada ? "Sí" : "No")})");
        }

        // Solicita al usuario el ID a marcar o cancelar
        Console.WriteLine("\n Escribe la tarea a marcar (o '0' para cancelar): ");
        string? entrada = Console.ReadLine();

        // Si escribe '0', se regresa al menú
        if(entrada == "0"){
            Console.WriteLine("Acción cancelada.");
            Pausar();
            return;
        }

        // Valida que el usuario ingresó un número
        if(int.TryParse(entrada, out int id)){
            // Busca la tarea con ese ID
            var tarea = tareas.Find(t => t.Id == id);

            if(tarea != null){
                // Si ya está completada, no se hace nada
                if(tarea.Completada){
                    Console.WriteLine("La tarea ya estaba completada.");
                } 
                else {
                    // Marca la tarea como completada
                    tarea.Completada = true;
                    GuardarTareas();
                    Console.WriteLine($"✔ Tarea '{tarea.Titulo}' marcada como completada.");
                }
            }
            else{
                // Si el ID no existe, avisa al usuario
                Console.WriteLine("❌ No existe una tarea con ese ID.");
            }
        } else {
            // Entrada inválida (no es número)
            Console.WriteLine("Número inválido.");
        }

        // Pausar antes de volver al menú
        Pausar(); 
    }

    // -------------------------------------------------------------------------
    // MÉTODO: Pausar()
    // Descripción:
    //     Muestra un mensaje y espera que el usuario presione una tecla.
    //     Se usa para que el usuario pueda leer mensajes antes de volver al menú.
    // -------------------------------------------------------------------------
    public static void Pausar(){
        Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
        Console.ReadKey(true); // true -> no muestra la tecla en pantalla
    }


    // -------------------------------------------------------------------------
    // MÉTODO: AgregarTarea()
    // Descripción:
    //     Solicita al usuario un título de tarea.
    //     Verifica que no sea vacío ni solo espacios.
    //     Permite cancelar escribiendo "0".
    //     Luego crea un objeto Tarea con ID automático y lo agrega a la lista.
    // -------------------------------------------------------------------------
    public static void AgregarTarea() {
        Console.Clear();
        Console.WriteLine("--- Agregar Tarea ---");

        Console.WriteLine("Escribe la nueva tarea (o '0' para cancelar):");
        string? titulo = Console.ReadLine();
        
        // Si el usuario quiere cancelar la operación
        if(titulo == "0"){
            Console.WriteLine("Acción cancelada.");
            Pausar();
            return;
        }

        // No permite tareas vacías y evita repetición
        if(!EsTituloValido(titulo ?? "")){
            if(string.IsNullOrWhiteSpace(titulo))
                Console.WriteLine("No se puede agregar una tarea vacía.");
            else
            Console.WriteLine("Ya existe una tarea con ese título.");

            Pausar();
            return;
        }
        
        // Descripción opcional
        Console.Write("Descripción (opcional): ");
        string? descripcion = Console.ReadLine();

        // Crear objeto Tarea con datos proporcionados
        var nuevaTarea = new Tarea{
            Id = contadorId++,   // Asigna ID único
            Titulo = titulo!, // Título obligatorio de la tarea
            Descripcion = descripcion, // Descripción opcional
            Completada = false   // Nueva tarea siempre inicia incompleta
        };

        // Agregarla a la lista global
        tareas.Add(nuevaTarea);

        GuardarTareas();
        
        Console.WriteLine("✔ Tarea agregada.");
        Pausar();
    }


    // -------------------------------------------------------------------------
    // MÉTODO: MostrarTareas()
    // Descripción:
    //     Recorre la lista de tareas e imprime sus datos.
    //     Si no hay tareas registradas, informa al usuario.
    // -------------------------------------------------------------------------
    public static void MostrarTareas(){
        Console.Clear();
        Console.WriteLine("--- Lista de Tareas ---");

        // Si la lista está vacía
        if(tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas registradas.");
            Pausar();
            return;
        }

        // Imprime cada tarea con detalles
        foreach (var t in tareas)
        {
            Console.WriteLine($"ID: {t.Id}");
            Console.WriteLine($"Título: {t.Titulo}");
            Console.WriteLine($"Descripción: {t.Descripcion}");
            Console.WriteLine($"Completada: {(t.Completada ? "Sí" : "No")}");
            Console.WriteLine("--------------------------------------");
        }

        Pausar();
    }


    // -------------------------------------------------------------------------
    // MÉTODO: EliminarTarea()
    // Descripción:
    //     Muestra la lista de tareas en forma resumida (solo ID y título).
    //     Permite al usuario elegir un ID para eliminar una tarea.
    //     Valida la entrada y permite cancelar con "0".
    // -------------------------------------------------------------------------

    public static void EliminarTarea(){
        Console.Clear();
        Console.WriteLine("--- Eliminar Tarea ---");

        // Si no hay tareas, no se puede eliminar nada
        if(tareas.Count == 0){
            Console.WriteLine("No hay tareas para eliminar.");
            Pausar();
            return;
        }

        // Mostrar lista de tareas (solo ID y título)
        Console.WriteLine("\n--- Lista de Tareas ---");
        foreach (var t in tareas)
            Console.WriteLine($"{t.Id}. {t.Titulo}");

        Console.Write("\nEscribe el ID de la tarea a eliminar (or '0' para cancelar): ");
        string? entrada = Console.ReadLine();

        // Cancelar operación
        if(entrada == "0"){
            Console.WriteLine("Acción cancelada.");
            Pausar();
            return;
        }

        // Verificar que el usuario escribió un número
        if(int.TryParse(entrada, out int id)){
            
            // Buscar tarea con ese ID
            var tarea = tareas.Find(t => t.Id == id);

            // Si existe la elimina
            if (tarea != null){
                if(Confirmar($"¿Seguro que deseas eliminar la tarea '{tarea.Titulo}'?")){
                    tareas.Remove(tarea);
                    GuardarTareas();
                    Console.WriteLine($"✔ Tarea '{tarea.Titulo}' eliminada.");
                } else{
                    Console.WriteLine("Acción cancelada.");
                }
            } else {
                Console.WriteLine("❌ No existe una tarea con ese ID.");
            }
        }
        else {
            Console.WriteLine("Número inválido.");
        }

        Pausar();
    }

    // ---------------------------------------------------------------------
    // MÉTODO: EditarTarea()
    // Descripción:
    //     Permite modificar los datos de una tarea existente. Muestra todas
    //     las tareas disponibles, solicita un ID y permite editar:
    //         - El título
    //         - La descripción
    //         - El estado (pendiente o completada)
    //     Si el usuario presiona Enter sin escribir nada, el valor anterior
    //     se mantiene.
    // ---------------------------------------------------------------------
    public static void EditarTarea(){
        Console.Clear();
        Console.WriteLine("--- Editar Tarea ---");

        // Si no hay tareas disponibles
        if(tareas.Count == 0){
            Console.WriteLine("No hay tareas para editar.");
            Pausar();
            return;
        }

        // Muestra todas las tareas con su estado actual
        Console.WriteLine("\n--- Lista de Tareas ---");
        foreach (var t in tareas){
            Console.WriteLine($"{t.Id}. {t.Titulo} (Completada: {(t.Completada ? "Sí" : "No")})");
        }

        Console.Write("\nEscribe el ID de la tarea a editar (o '0' para cancelar): ");
        string? entrada = Console.ReadLine();

        // Cancelar si el usuario lo desea
        if(entrada == "0"){
            Console.WriteLine("Acción cancelada");
            Pausar();
            return;
        }

        // Validación: debe ser un número
        if(!int.TryParse(entrada, out int id)){
            Console.WriteLine("Entrada inválida.");
            Pausar();
            return;
        }

        // Busca la tarea por ID
        var tarea = tareas.Find(t => t.Id == id);

        // Si no se encuentra la tarea, avisa y regresa
        if(tarea == null){
            Console.WriteLine("❌ No existe una tarea con ese ID.");
            Pausar();
            return;
        }

        // Muestra los valores actuales y ofrece cambiar o mantenerlos
        Console.Clear();
        Console.WriteLine("--- Editando Tarea ---");
        Console.WriteLine($"ID: {tarea.Id}");

        // ---------------------------
        // Editar título
        // ---------------------------
        Console.WriteLine($"\nTítulo actual: {tarea.Titulo}");
        Console.Write("Nuevo título (Enter = dejar igual): ");
        string? nuevoTitulo = Console.ReadLine();
        
         // Si el usuario escribe algo no vacío, se actualiza el título
        if(!string.IsNullOrWhiteSpace(nuevoTitulo))
            tarea.Titulo = nuevoTitulo;
        
        // ---------------------------
        // Editar descripción
        // ---------------------------
        Console.WriteLine($"\nDescripción actual: {tarea.Descripcion}");
        Console.Write("Nueva descripción (Enter = dejar igual): ");
        
        // Si el usuario escribe algo no vacío, se actualiza la descripción
        string? nuevaDesc = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nuevaDesc))
            tarea.Descripcion = nuevaDesc;

        // ---------------------------
        // Editar estado
        // ---------------------------
        Console.WriteLine($"\nEstado actual: {(tarea.Completada ? "Completada" : "Pendiente")}");
        Console.Write("¿Marcar como completada? (s/n, Enter = dejar igual): ");
        string? estado = Console.ReadLine()?.ToLower();

        // Interpreta 's' como true, 'n' como false, Enter = mantener
        if(estado == "s")
            tarea.Completada = true;
        else if(estado == "n")
            tarea.Completada = false;
        else if(!string.IsNullOrWhiteSpace(estado))
            Console.WriteLine("Entrada inválida, se mantiene el estado actual.");
        
        // Confirmar guardar
        Console.Write("\n¿Guardar cambios? (s/n): ");
        string? guardar = Console.ReadLine()?.ToLower();
        if(guardar == "s"){
            GuardarTareas();
            Console.WriteLine("✔ Tarea actualizada.");
        } else {
            Console.WriteLine("✖ Cambios descartados.");
        }
       // Mostrar lista actualizada
        MostrarTareas();
        //Pausar();
    }
    
     // -------------------------------------------------------------------------
    // MÉTODO: EsTituloValido()
    // Descripción:
    //     Verifica que el título de una tarea sea válido antes de agregarlo.
    //     Para ser válido debe cumplir dos condiciones:
    //         1. No estar vacío ni contener solo espacios.
    //         2. No existir otra tarea con el mismo título (ignorando mayúsculas,
    //            minúsculas y espacios al inicio o final).
    //
    //     Devuelve:
    //         true  -> si el título es válido.
    //         false -> si está vacío o ya existe otra tarea con el mismo nombre.
    // -------------------------------------------------------------------------
    private static bool EsTituloValido(string titulo){
        
        // Si está vacío o solo contiene espacios, no es válido
        if(string.IsNullOrWhiteSpace(titulo))
            return false;

        // Evita duplicados exactos (ignorando mayúsculas)
        return !tareas.Exists(t => string.Equals(t.Titulo?.Trim(), titulo.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    // -------------------------------------------------------------------------
    // MÉTODO: Confirmar()
    // Descripción:
    //     Muestra un mensaje al usuario solicitando confirmación (s/n).
    //     Se utiliza para evitar acciones peligrosas como eliminar tareas.
    //
    //     Devuelve:
    //         true  -> si el usuario confirma escribiendo 's' o 'y'.
    //         false -> para cualquier otra respuesta o si presiona Enter.
    // -------------------------------------------------------------------------
    
    private static bool Confirmar(string mensaje){
        Console.Write($"{mensaje} (s/n): ");
         // Lee la respuesta del usuario, elimina espacios y convierte a minúsculas
        var r = Console.ReadLine()?.Trim().ToLower();
         // Acepta confirmación con "s" o "y"
        return r == "s" || r == "y";
    }

    // -------------------------------------------------------------------------
    // MÉTODO: OrdenarPorId()
    // Descripción:
    //     Ordena la lista de tareas según su ID en orden ascendente.
    //     Esto permite visualizar las tareas en el orden en que fueron creadas.
    //
    //     Después de ordenar, muestra un mensaje y pausa para que el usuario
    //     pueda ver el resultado antes de volver al menú.
    // -------------------------------------------------------------------------
    public static void OrdenarPorId(){
        tareas.Sort((a, b) => a.Id.CompareTo(b.Id));
        Console.WriteLine("Lista ordenada por ID.");
        MostrarTareas();
        //Pausar();
    }

    // -------------------------------------------------------------------------
    // MÉTODO: OrdenarPorTitulo()
    // Descripción:
    //     Ordena la lista de tareas alfabéticamente según el título.
    //     La comparación es insensible a mayúsculas/minúsculas (A-Z).
    //
    //     Ideal para encontrar más fácilmente una tarea específica por nombre.
    // -------------------------------------------------------------------------
    public static void OrdenarPorTitulo(){
        tareas.Sort((a, b) => string.Compare(a.Titulo, b.Titulo, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine("Lista ordenada por título (A-Z).");
        MostrarTareas();
        //Pausar();
    }

    // -------------------------------------------------------------------------
    // MÉTODO: OrdenarPorEstado()
    // Descripción:
    //     Ordena las tareas por estado, colocando primero las completadas
    //     y luego las tareas pendientes.
    //
    //     Esto permite revisar rápidamente qué tareas ya fueron terminadas.
    // -------------------------------------------------------------------------
   
     // -------------------------------------------------------------------------
    // MÉTODO: OrdenarPorEstado()
    // Descripción:
    //     Ordena las tareas por estado, colocando primero las completadas
    //     y luego las tareas pendientes.
    //
    //     Esto permite revisar rápidamente qué tareas ya fueron terminadas.
    // -------------------------------------------------------------------------
       public static void OrdenarPorEstado(){
        // 'true' se considera mayor que 'false', por eso se invierte el orden
        tareas.Sort((a, b) => b.Completada.CompareTo(a.Completada));
        Console.WriteLine("Lista ordenada por estado (completadas primero).");
        MostrarTareas();
        //Pausar();
    }

    // -------------------------------------------------------------------------
    // MÉTODO: MenuOrdenamiento()
    // Descripción:
    //     Muestra un menú interactivo que permite al usuario elegir
    //     el tipo de ordenamiento para la lista de tareas:
    //         1. Ordenar por ID
    //         2. Ordenar por título (A-Z)
    //         3. Ordenar por estado (completadas primero)
    //         0. Volver al menú principal
    //
    //     Llama al método de ordenamiento según la opción seleccionada.
    // -------------------------------------------------------------------------
        public static void MenuOrdenamiento(){
        Console.Clear();
        Console.WriteLine("--- Ordenar tareas ---");
        Console.WriteLine("1. Por ID");
        Console.WriteLine("2. Por título (A-Z)");
        Console.WriteLine("3. Por estado (completadas primero)");
        Console.WriteLine("0. Volver");
        Console.Write("Elige una opción: ");

        int.TryParse(Console.ReadLine(), out int op);
        switch (op){
            case 1: OrdenarPorId(); break;
            case 2: OrdenarPorTitulo(); break;
            case 3: OrdenarPorEstado(); break;
            default: break;
        }
    }

    // -------------------------------------------------------------------------
    // MÉTODO: EscribirConColor()
    // Descripción:
    //     Imprime un texto en la consola utilizando un color específico.
    //     Se restaura el color original de la consola después de imprimir.
    //
    //     Parámetros:
    //         texto -> mensaje a mostrar
    //         color -> color con el que se mostrará el texto
    // -------------------------------------------------------------------------
  
   /* public static void EscribirConColor(string texto, ConsoleColor color){
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(texto);
        Console.ForegroundColor = prev;
    }*/

     // -------------------------------------------------------------------------
    // MÉTODO: ToggleColorsDemo()
    // Descripción:
    //     Muestra una demostración del uso de colores en consola utilizando
    //     el método EscribirConColor(). Presenta distintos tipos de mensajes:
    //         - Información
    //         - Éxito
    //         - Aviso
    //         - Error
    //
    //     Se usa como ejemplo visual para mostrar cómo personalizar la salida.
    // -------------------------------------------------------------------------
    /*public static void ToggleColorsDemo(){
        Console.Clear();
        EscribirConColor("--- Demo de colores ---", ConsoleColor.Cyan);
        EscribirConColor("Éxito: operación completada", ConsoleColor.Green);
        EscribirConColor("Aviso: entrada no válida", ConsoleColor.Yellow);
        EscribirConColor("Error: operación fallida", ConsoleColor.Red);
        Pausar();
    }*/
    
}

