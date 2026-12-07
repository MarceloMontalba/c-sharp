using System.Collections.Generic;

Operation miFuncion = Functions.Sum;
//Console.WriteLine(miFuncion(3,4));

miFuncion = Functions.Rest;
//Console.WriteLine(miFuncion(3, 4));

miFuncion = Functions.Mul;
//Console.WriteLine(miFuncion(3, 4));

miFuncion = Functions.Div;
//Console.WriteLine(miFuncion(3, 4));


Message cw = Functions.Imprime;
//cw("Hola Mundo!");
//cw("==================================================");
//cw += Console.WriteLine;            // La variable estaria ligada a 2 funciones en vez de a dos; Al llamarla estaria ejecutando las dos
//cw("este es un mensaje nuevo");     // Los delegados pueden ser vinculados a varios metodos - Multidifusión
//cw("==================================================");

//Functions.Some("Marcelo", "Montalba", cw);

#region Action
// "Action" es un delegado generico que recibe cualquier numero de parametros y tipos, pero que no regresa nada
//Action<string> showMessage = Console.WriteLine;
//showMessage("Hola");

//Functions.SomeAction("Marcelo", "Montalba", showMessage);

//Action<string, string, string> showMessage2 = (a, b, c) => Console.WriteLine(a, b, c); // Con una expresion lambda se entrega una funcion anonima a la varable.

//Functions.SomeAction("Marcelo", "Montalba", (a) => Console.WriteLine($"Soy una expresión lambda {a}")); // En las funciones anonimas es posible llamar a variables fuera de su contexto, pero es poco recomendable ya que se incumple el requisito de compactar o aislar funcionaldades

#endregion

// Delegado generico "Func". Se usa para funciones que si devuelven algo. Si o si devuelve algo siempre
#region Func
Func<int> randomNum = () => new Random().Next(0, 100);
Func<int, int, int> sumValues = (a, b) => a + b;  // Las expresiones lambda en funciones anonimas o de flecha ya traen return por defecto
                                                  // Si el delegado generico func lleva parametros, el ultimo elemento en el Generic es el tipo que si o si debe tener el retorno
                                                  //Console.WriteLine(randomNum());
                                                  //Console.WriteLine(sumValues(8,4));

#endregion


// Delegado generico "Predicate" siempre devuelve un booleano y solo recibe un parametro
#region Predicate
Predicate<string> hasSpaceOrA = (a) => a.Contains(" ") || a.ToUpper().Contains("A");

Console.WriteLine(hasSpaceOrA("perrito "));
Console.WriteLine(hasSpaceOrA("Holaa"));
Console.WriteLine("===================================");

var words = new List<string>()
{
    "Hola",
    "perrito",
    "c# ",
    "Marcelo",
    "Sekiro"
};

foreach (var w in words) Console.WriteLine(hasSpaceOrA(w));
Console.WriteLine("===================================");

List<string> nuevaLista = words.FindAll(hasSpaceOrA);   // Espera un predicate el FindAll
foreach (var w in nuevaLista) Console.WriteLine(w);
Console.WriteLine("===================================");

nuevaLista = words.FindAll(w => !hasSpaceOrA(w)); // Re crea un delegado predicate nuevo utilizando el anterior
foreach (var w in nuevaLista) Console.WriteLine(w);

#endregion

// RECORDATORIO: A partir de .NET 6 las definiciones deben ir abajo del codigo
#region delegados
delegate int Operation(int x, int y);
public delegate void Message(string message);
public delegate void Message2(string message, string message2);
public delegate void Message3(string message, string message3);
public delegate void Message4(string message, string message2, string message3);
#endregion

public class Functions
{
    public static int Sum(int x, int y) => x + y;
    public static int Mul(int x, int y) => x * y;
    public static int Div(int x, int y) => x / y;
    public static int Rest(int x, int y) => x - y;
    public static void Imprime(string message) => Console.WriteLine(message.ToUpper());

    // Se recibe un delegado como parametro
    public static void Some(string name, string lastName, Message m) // Funcion de orden superior que acepta otras funciones en sus parametros
    {
        m("Hago algo al principio");  // Función de primer orden 
        m($"Hola {name} {lastName}"); // La llamada de una funcion dentro de otra da la posibilidad de realizar un callback que es una serie de instrucciones realizadas despues de la ejecución de cierta acción
        m("Hago algo al final");
    }

    public static void SomeAction(string name, string lastName, Action<string> m) // Funcion de orden superior que acepta otras funciones en sus parametros
    {
        m("Hago algo al principio");  // Función de primer orden 
        m($"Hola {name} {lastName}"); // La llamada de una funcion dentro de otra da la posibilidad de realizar un callback que es una serie de instrucciones realizadas despues de la ejecución de cierta acción
        m("Hago algo al final");
    }
}