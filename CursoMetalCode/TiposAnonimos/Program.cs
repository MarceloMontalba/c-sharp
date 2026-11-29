namespace TiposAnonimos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var anonimo = new
            {
                PrimerNombre    = "MARCELO",
                SegundoNombre   = "NEHEMIAS",
                ApellidoPaterno = "MONTALBA",
                ApellidoMaterno = "PAVEZ",
                Edad   = 28,
                Sexo   = 'M'

            };

            Console.WriteLine($"PRIMER NOMBRE: {anonimo.PrimerNombre}.\nSEGUNDO NOMBRE: {anonimo.SegundoNombre}.\nAPELLIDO PATERNO: {anonimo.ApellidoPaterno}.\nAPELLIDO MATERNO: {anonimo.ApellidoMaterno}.\n");

            var anonimos = new[] {

                new {
                    PrimerNombre = "MARCELO",
                    SegundoNombre = "NEHEMIAS",
                    ApellidoPaterno = "MONTALBA",
                    ApellidoMaterno = "PAVEZ",
                    Edad = 28,
                    Sexo = 'M'
                },
                new {
                    PrimerNombre = "ELIANA",
                    SegundoNombre = "DEL CARMEN",
                    ApellidoPaterno = "GEISSER",
                    ApellidoMaterno = "URIBE",
                    Edad = 89,
                    Sexo = 'F'
                }
            };

            Console.WriteLine(anonimos[1].Edad);
        }
    }
}
