namespace ExcepcionesPersonalizadas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Beer cerveza1 = new Beer() { 
                Name = "Cerveza X",
                //Brand = "Marca Y"
            };

            try
            {
                Console.WriteLine(cerveza1);
            } catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }

    public class InvalidBeerException : Exception
    {
        public InvalidBeerException() : base("La cerveza o la marca no fueron ingresadas.")
        {

        }
    }

    public class Beer
    {
        public string Name { get; set; }
        public string Brand { get; set; }

        public override string ToString()
        {
            if (Name == null || Brand == null)
                throw new InvalidBeerException();

            return $"Ceveza: {Name}, Marca: {Brand}";
        }
    }
}
