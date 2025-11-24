using System;

// -------------------------------------------------------------------------
// CLASE: Program
// Descripción:
//     Contiene el punto de entrada del programa. Muestra el menú principal
//     y llama a los métodos del GestorTareas según la opción seleccionada.
// -------------------------------------------------------------------------
public partial class Program{

    // -------------------------------------------------------------------------
    // MÉTODO: Main()
    // Descripción:
    //     Carga las tareas desde el archivo "tareas.json" (si existe) y luego
    //     muestra un menú interactivo donde el usuario puede:
    //         1. Agregar una nueva tarea
    //         2. Ver todas las tareas registradas
    //         3. Eliminar una tarea por ID
    //         4. Marcar una tarea como completada
    //         5. Editar una tarea existente
    //         6. Ordenar la lista de tareas
    //         7. Guardar manualmente
    //         8. Salir del programa
    //
    //     Utiliza un bucle do-while para mantener el menú activo hasta que
    //     el usuario elija la opción 8 (Salir).
    //
    //     Usa int.TryParse() para convertir la entrada en número sin causar
    //     excepciones. TryParse evita que el programa se cierre si el usuario
    //     escribe texto en lugar de números.
    //
    // Nota sobre try/catch:
    //     No se usa aquí porque la validación de errores ya está distribuida
    //     dentro de métodos como:
    //         - CargarTareas()
    //         - GuardarTareas()
    //         - EliminarTarea()
    //         - EditarTarea()
    //
    //     En esos métodos el try/catch sirve para:
    //         - Evitar fallas si el archivo JSON está dañado.
    //         - Manejar errores al guardar o leer datos.
    //         - Evitar que el programa se cierre por un error inesperado.
    // -------------------------------------------------------------------------
    static void Main(){
        // Cargar tareas desde disco al iniciar la aplicación.
        // Este método usa try/catch internamente para evitar fallos si el archivo no existe
        // o si está corrupto
        GestorTareas.CargarTareas();

        int opcion; // Variable para guardar la opción del menú

        do{
            // Muestra el menú en pantalla
            Console.WriteLine("\n--- Gestor de Tareas ---");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Ver tareas");
            Console.WriteLine("3. Eliminar tarea");
            Console.WriteLine("4. Marcar tarea como completada");
            Console.WriteLine("5. Editar tarea");
            Console.WriteLine("6. Ordenar tareas");
            Console.WriteLine("7. Guardar ahora");  // Guardado manual
            Console.WriteLine("8. Salir");
            Console.WriteLine("Elige una opción");

            // TryParse convierte lo que escribe el usuario en número.
            // Evita errores si escribe texto o algo inválido.
            int.TryParse(Console.ReadLine(), out opcion);

            // Evalúa la opción elegida
            switch(opcion){
                case 1:
                    GestorTareas.AgregarTarea();  // Lógica para agregar nuevas tareas
                    break;

                case 2:
                    GestorTareas.MostrarTareas(); // Muestra la lista completa de tareas
                    break;

                case 3:
                    GestorTareas.EliminarTarea(); // Permite borrar una tarea por ID
                    break;

                case 4:
                    GestorTareas.MarcarComoCompletada(); // Llama al método MarcarComoCompletada(), el cual permite
                                                        // seleccionar una tarea por ID y cambiar su estado a completada.
                    break;

                case 5:
                    GestorTareas.EditarTarea(); // Llama al método EditarTarea(), el cual permite modificar los datos
                                                // de una tarea existente. No recibe parámetros; la interacción se
                                                // realiza dentro del propio método.
                    break;

                case 6: 
                    GestorTareas.MenuOrdenamiento(); // Muestra el submenú de ordenamiento
                    break;

                case 7: 
                    GestorTareas.GuardarTareas(); // Guarda tareas manualmente (el programa también guarda automáticamente)
                    Console.WriteLine("Guardado manual completo."); 
                    GestorTareas.Pausar(); 
                    break;

                case 8:
                    // Si el usuario escribe la opción salir
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    // Si el usuario escribe una opción que no existe
                    Console.WriteLine("Opción inválida. Intenta de nuevo.");
                    break;
            }

        } while(opcion != 8); // Repite mientras la opción no sea "Salir"
    }

}
