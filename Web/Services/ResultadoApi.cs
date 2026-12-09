namespace CheckInWeb.Services;

// La pantalla no trabaja con excepciones ni con códigos HTTP: recibe un resultado que
// dice si salió bien y trae el mensaje que la API devolvió (o uno propio si no hubo respuesta).
public class ResultadoApi
{
    // Solo 2 parametros
    public bool Exito { get; init; }
    public string Mensaje { get; init; } = "";

    // Sus métodos permiten indicar si salió bien o mal, junto con un mensaje.
    public static ResultadoApi Ok(string mensaje = "") => new() { Exito = true, Mensaje = mensaje };

    public static ResultadoApi Falla(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}

public class ResultadoApi<T> : ResultadoApi
{
    /*
        Esta clase hereda de ResultadoApi, agrega un valor genérico
        Utiliza sobrecarga de métodos para soportar datos adicionales, no solo strings.
    */
    public T? Valor { get; init; } // Utiliza T, que es un tipo genérico. 
                                   // T puede ser un objeto, una lista de objetos, etc.

    public static ResultadoApi<T> Ok(T valor) => new() { Exito = true, Valor = valor };

    public static new ResultadoApi<T> Falla(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}
