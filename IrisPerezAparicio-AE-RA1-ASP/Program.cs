abstract class Contenido
{
    // Propiedad automatica
    public string Titulo { get; set; }

    // Propiedad no automatica
    public double duracion;
    // Se aplica ENCAPSULACION para ajustar la duracion a un valor mayor o igual a uno
    public double Duracion {
        get => duracion;
        set => duracion = value <= 1 ? 1 : value; 
    }

    // Constructor
    public Contenido(string titulo, double duracion)
    {
        Titulo = titulo;
        Duracion = duracion;
    }

    // Se aplica ABSTRACCION para inicializar los metodos que se implementaran en las clases hijas
    // Metodos abstractos (se implementan en las clases hijas)
    public abstract double ObtenerTasaCompresion();
    public abstract string Describir();
    public abstract void Reproducir();
}

// Se aplica HERENCIA para crear la clase ContenidoVisual que hereda de la clase base Contenido
// Se aplica ABSTRACCION para crear una clase abstracta con los atributos y metodos comunes de todos los contenidos visuales
abstract class ContenidoVisual : Contenido
{
    // Propiedad automatica
    public int Resolucion { get; set; }

    // Constructor
    public ContenidoVisual(string titulo, double duracion, int resolucion)
    : base(titulo, duracion)
    {
        Resolucion = resolucion;
    }

    // Implemento el metodo que calcula la tasa de compresion
    // Se aplica HERENCIA (metodo heredado de la clase base Contenido)
    // Se aplica POLIMORFISMO ya que se hace la implementacion del metodo propia de esta clase, que es diferente en otras clases
    public override double ObtenerTasaCompresion()
    {
        if (Resolucion >= 2160)
            return 0.6;
        else
            return 0.9;
    }
}

// Se aplica HERENCIA para crear la clase ContenidoAuditivo que hereda de la clase base Contenido
// Se aplica ABSTRACCION para crear una clase abstracta con los atributos y metodos comunes de todos los contenidos auditivos
abstract class ContenidoAuditivo : Contenido
{
    // Propiedad automatica
    public int Bitrate { get; set; }
        
    // Constructor
    public ContenidoAuditivo(string titulo, double duracion, int bitrate)
    : base(titulo, duracion)
    {
        Bitrate = bitrate;
    }

    // Implemento el metodo que calcula la tasa de compresion
    // Se aplica HERENCIA (metodo heredado de la clase base Contenido)
    // Se aplica POLIMORFISMO ya que se hace la implementacion del metodo propia de esta clase, que es diferente en otras clases
    public override double ObtenerTasaCompresion()
    {
        return 1.0 - (Bitrate / 500.0);
    }
}

// Se aplica HERENCIA para crear la clase Pelicula que hereda de la clase abstracta ContenidoVisual
class Pelicula : ContenidoVisual
{
    // Propiedad no automatica
    private string director;
    // Se aplica ENCAPSULACION para ajustar el valor a "Desconocido" si la longitud del valor proporcionado es inferior a 5
    public string Director
    { 
        get => director;
        set
        {
            if (value.Length < 5)
                director = "Desconocido";
            else
                director = value;
        }
    }

    // Constructor
    public Pelicula(string titulo, double duracion, int resolucion, string director)
    : base(titulo, duracion, resolucion)
    {
        Director = director;
    }

    // Implemento los metodos de la clase base

    // Se aplica HERENCIA (metodo heredado de la clase base Contenido)
    // Se aplica POLIMORFISMO ya que se hace la implementacion del metodo propia de esta clase, que es diferente en otras clases
    public override string Describir()
    {
        return $"PELÍCULA: {Titulo} ({Duracion} minutos)";
    }
    // Se aplica HERENCIA (metodo heredado de la clase base Contenido)
    // Se aplica POLIMORFISMO ya que se hace la implementacion del metodo propia de esta clase, que es diferente en otras clases
    public override void Reproducir()
    {
        Console.WriteLine($"*** INICIO DE PELÍCULA: {Titulo} ***");
        Console.WriteLine("[INFO] Cargando componentes visuales…");
        Console.WriteLine($"[CRÉDITO] Director: {Director}");
        if (Duracion < 60) Console.WriteLine("--> Es un cortometraje");
        Console.WriteLine("[INFO] Tasa de compresión reportada: " + ObtenerTasaCompresion());
        Console.WriteLine($"*** REPRODUCCIÓN FINALIZADA: {Titulo} ***");
    }
}

// Se aplica HERENCIA para crear la clase Pelicula que hereda de la clase abstracta ContenidoVisual
class Cancion : ContenidoAuditivo
{
    // Propiedad automatica
    public string Licencia { get; set; }
    
    // Constructor
    public Cancion(string titulo, double duracion, int bitrate, string licencia)
    : base(titulo, duracion, bitrate)
    {
        Licencia = licencia;
    }

    // Implemento los metodos de la clase base

    // Se aplica HERENCIA (metodo heredado de la clase base Contenido)
    // Se aplica POLIMORFISMO ya que se hace la implementacion del metodo propia de esta clase, que es diferente en otras clases
    public override string Describir()
    {
        return $"CANCIÓN: {Titulo} ({Duracion} minutos)";
    }
    // Se aplica HERENCIA (metodo heredado de la clase base Contenido)
    // Se aplica POLIMORFISMO ya que se hace la implementacion del metodo propia de esta clase, que es diferente en otras clases
    public override void Reproducir()
    {
        Console.WriteLine($"*** INICIO DE CANCIÓN: {Titulo} ***");
        Console.WriteLine($"[INFO] Bitrate utilizado: {Bitrate} kbps");
        if (Licencia.ToLower().Equals("protegida")) Console.WriteLine("¡ADVERTENCIA! Pago de royalties aplicado");
        Console.WriteLine("[INFO] Tasa de compresión reportada: " + ObtenerTasaCompresion());
        Console.WriteLine($"*** REPRODUCCIÓN FINALIZADA: {Titulo} ***");
    }
}

class Programa
{
    // Creo la lista de contenidos con todos los contenidos precargados
    static List<Contenido> contenidos = new List<Contenido>()
        {
            // Las dos peliculas que se han utilizado de ejemplo
            new Pelicula("Interstellar", 169, 2160, "Christopher Nolan"),
            new Pelicula("Feast", 7, 480, "Patrick Osborne"),
            // Las dos canciones que se han utilizado de ejemplo
            new Cancion("Bohemian Rhapsody", 6, 320, "Protegida"),
            new Cancion("The House of the Rising Sun", 5, 128, "Libre"),
            // Dos nuevas peliculas
            new Pelicula("La pelicula de Pep", 110, 2160, "Pep"),
            new Pelicula("Pelicula inventada", 95, 1080, "Iris Perez"),
            // Dos nuevas canciones
            new Cancion("Cancion nueva 1", 3, 320, "Protegida"),
            new Cancion("Cancion nueva 2", 0.5, 128, "Libre")
        };

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n··· MENÚ ···");
            Console.WriteLine("1. Ver catálogo");
            Console.WriteLine("2. Reproducir un contenido del catálogo");
            Console.WriteLine("3. Salir");
            int opcion = LeerOpcion();

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    VerCatalogo(); break;
                case 2:
                    VerCatalogo();
                    Console.Write("\nSelecciona el número del contenido a reproducir: ");
                    int numContenido = LeerEntero();
                    // Reproduzco el contenido correspondiente al número seleccionado
                    contenidos[numContenido - 1].Reproducir();
                    // es numContenido - 1 porque la lista guardada empieza en 0 y al usuario se le muestra empezando por 1
                    break;
                case 3: Console.WriteLine("Gracias por usar la Biblioteca Digital Unificada. ¡Adiós!\nCerrando programa...");
                    return;
                default:
                    Console.WriteLine("Opción no válida (introduceun número del 1 al 3)"); break;
            }
        } 
    }

    // Metodo que muestra el catalogo numerando todos los contenidos empezando por 1
    public static void VerCatalogo()
    {
        Console.WriteLine("··· CATÁLOGO ···");
        int numContenido = 1;
        foreach (Contenido contenido in contenidos)
        {
            Console.WriteLine(numContenido + ". " + contenido.Describir());
            numContenido++;
        }
    }

    // Metodo para solicitar al usuario que seleccione una opcion
    static int LeerOpcion()
    {
        Console.Write("Seleccione una opción: ");
        return LeerEntero();
    }

    // Metodo para solicitar al usuario un numero entero
    static int LeerEntero()
    {
        int numEntero;
        bool valido = int.TryParse(Console.ReadLine(), out numEntero);
        while (!valido)
        {
            Console.Write("Por favor, introduce un número entero: ");
            valido = int.TryParse(Console.ReadLine(), out numEntero);
        }
        return numEntero;
    }
}