namespace davaleba_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    Student[] student = new Student[]
            //    {
            //       new Student (  "giorgi ", "baxutashvili", 13 , 75),
            //       new Student (  "vaxo ", "hfhfhshvili", 13 , 56),
            //       new Student (  "nika ", "jihijhojshvili", 13 , 23),
            //       new Student (  "luka ", "sjsjsjsjssjvili", 13 , 89),
            //       new Student (  "deme ", "jhdiwksosvili", 13 , 73)
            //    };

            //    Array.Sort(student, (a, b) => b.Point.CompareTo(a.Point));


            Movie[] movie = new Movie[]
            {
                 new Movie("Titanic", 1997),
                    new Movie("Avatar", 2009),
                    new Movie("Inception", 2010),
                    new Movie("Joker", 2019),
                    new Movie("Titanic", 1997)
            };

            Array.Sort(movie, (a,b) => a.Year.CompareTo(b.Year));

            foreach (var item in movie)
            {
                Console.WriteLine($"{item.Name} -  {item.Year}");
            }
        }
    }
}
