using System.Collections.Generic;

List<Usuario> listaUsuarios = new List<Usuario>()
{
    new Usuario("Camila Rojas","camila.rojas@ejemplo.cl",28,true),
    new Usuario("Mateo Silva","mateo.silva@ejemplo.cl",34,false),
    new Usuario("Valentina Soto","valentina.soto@ejemplo.cl",12,true),
    new Usuario("Sebastián Muñoz","sebastian.munoz@ejemplo.cl",11,true),
    new Usuario("Isidora Contreras","isidora.contreras@ejemplo.cl",29,false),
    new Usuario("Benjamín Díaz","benjamin.diaz@ejemplo.cl",37,true),
    new Usuario("Antonia Pérez","antonia.perez@ejemplo.cl",15,false),
    new Usuario("Tomás González","tomas.gonzalez@ejemplo.cl",31,true),
    new Usuario("Sofía Morales","sofia.morales@ejemplo.cl",45,false),
    new Usuario("Lucas Castro","lucas.castro@ejemplo.cl",17,true),
};

var funciones = new Funciones();
funciones.ProcesarUsuarios(listaUsuarios, 
                           u => u.Edad > 18 && u.Activo, 
                           u =>
                                {
                                    string textoRetorno = "";
                                    textoRetorno += "======================================================================================\n";
                                    textoRetorno += $"Nombre : {u.Nombre}.\n";
                                    textoRetorno += $"Email  : {u.Email}.\n";
                                    textoRetorno += $"Edad   : {u.Edad}.\n";
                                    textoRetorno += $"Activo : {u.Activo}.\n";
                                    textoRetorno += "======================================================================================\n";

                                    return textoRetorno;
                                }, 
                           r => Console.WriteLine(r));


//#region Predicate

//Predicate<Usuario> pasaFiltro = (u) => u.Edad > 18 && u.Activo == true;
//Func<Usuario, string> usuarioReporte = (u) =>
//{
//    string textoRetorno = "";
//    textoRetorno += "======================================================================================\n";
//    textoRetorno += $"Nombre : {u.Nombre}.\n";
//    textoRetorno += $"Email  : {u.Email}.\n";
//    textoRetorno += $"Edad   : {u.Edad}.\n";
//    textoRetorno += $"Activo : {u.Activo}.\n";
//    textoRetorno += "======================================================================================\n";
    
//    return textoRetorno;
//};
//Action<string> imprimeTexto = (r) => Console.WriteLine(r);

//#endregion

public class Usuario
{
    public string Nombre { get; set; }
    public string Email { get; set; }
    public int Edad { get; set; }
    public bool Activo { get; set; }

    public Usuario(string nombre, string email, int edad, bool activo)
    {
        Nombre = nombre;
        Email  = email;
        Edad   = edad;
        Activo = activo;
    }
}

public class Funciones
{
    public void ProcesarUsuarios(List<Usuario> usuarios, Predicate<Usuario> pasaFiltro, Func<Usuario, string> transformaEnReporte, Action<string> manejarResultado)
    {
        foreach (var usuario in usuarios)
        {
            if (pasaFiltro(usuario))
            {
                string reporteActual = transformaEnReporte(usuario);
                manejarResultado(reporteActual);
            }
        }
    }
}