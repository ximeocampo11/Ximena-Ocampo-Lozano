/**
 * Presentación Grupal: Estructuras Dinámicas y Referencias
 * Integrantes: Tomás Galvis, Ximena Ocampo, David Amezquita, Donovan Salguero, Juan Colmenares
 * Descripción: Implementación de una Lista Enlazada simple genérica aplicada a una Playlist.
 */

// 1. Clase Nodo: representa cada elemento individual de la estructura dinámica
class Nodo<T> {
    T dato;             // Información que guarda el nodo (ej. nombre de la canción)
    Nodo<T> next;       // Referencia (puntero) al siguiente nodo en memoria

    public Nodo(T dato) {
        this.dato = dato;
        this.next = null; // Al crearse, no apunta a ningún otro nodo
    }
}

// 2. Clase ListaEnlazada: administra la cadena de nodos usando referencias
class ListaEnlazada<T> {
    Nodo<T> head;       // Referencia al primer nodo de la lista (inicio)

    public ListaEnlazada() {
        this.head = null; // La lista inicia vacía
    }

    // Agrega un nuevo nodo al final de la lista
    public void agregar(T dato) {
        Nodo<T> nuevo = new Nodo<>(dato);

        // Si la lista está vacía, el nuevo nodo se convierte en el inicio (head)
        if (head == null) {
            head = nuevo;
            return;
        }

        // Recorre desde head hasta encontrar el último nodo (el que apunta a null)
        Nodo<T> actual = head;
        while (actual.next != null) {
            actual = actual.next;
        }
        actual.next = nuevo; // Conecta el último nodo con el nuevo
    }

    // Inserta un nuevo nodo justo después de un elemento específico
    public void insertarDespuesDe(T objetivo, T nuevoDato) {
        Nodo<T> actual = head;

        // Busca el nodo que contiene el dato objetivo
        while (actual != null && !actual.dato.equals(objetivo)) {
            actual = actual.next;
        }

        // Si encontró el nodo objetivo, realiza el cambio de referencias
        if (actual != null) {
            Nodo<T> nuevo = new Nodo<>(nuevoDato);
            nuevo.next = actual.next; // Paso 1: el nuevo nodo apunta al resto de la lista
            actual.next = nuevo;      // Paso 2: el nodo actual apunta al nuevo nodo
        } else {
            System.out.println("No se encontró el elemento: " + objetivo);
        }
    }

    // Elimina un nodo desconectando su referencia (el Garbage Collector libera su memoria)
    public void eliminar(T objetivo) {
        if (head == null) return;

        // Si el nodo a eliminar es el primero (head)
        if (head.dato.equals(objetivo)) {
            head = head.next;
            return;
        }

        // Busca el nodo anterior al que se desea eliminar
        Nodo<T> actual = head;
        while (actual.next != null && !actual.next.dato.equals(objetivo)) {
            actual = actual.next;
        }

        // Salta el nodo objetivo para desconectarlo de la cadena
        if (actual.next != null) {
            actual.next = actual.next.next;
        }
    }

    // Recorre toda la lista desde head hasta null mostrando cada elemento
    public void mostrarPlaylist() {
        Nodo<T> actual = head;
        while (actual != null) {
            System.out.print(actual.dato + " -> ");
            actual = actual.next;
        }
        System.out.println("null");
    }
}

// 3. Clase Principal: punto de ejecución del programa
public class PlaylistDinamica {
    public static void main(String[] args) {
        // Creamos la lista dinámica de tipo String
        ListaEnlazada<String> playlist = new ListaEnlazada<>();

        System.out.println("--- 1. Agregando canciones iniciales ---");
        playlist.agregar("Intro");
        playlist.agregar("Neon");
        playlist.agregar("Horizonte");
        playlist.mostrarPlaylist();

        System.out.println("\n--- 2. Insertando 'Interludio' después de 'Neon' ---");
        playlist.insertarDespuesDe("Neon", "Interludio");
        playlist.mostrarPlaylist();

        System.out.println("\n--- 3. Eliminando 'Neon' (desconexión de referencia) ---");
        playlist.eliminar("Neon");
        playlist.mostrarPlaylist();
    }
}