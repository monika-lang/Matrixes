namespace Matrixes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Math_Matrix m1 = new Math_Matrix(2, 3);

            Math_Matrix m2 = new Math_Matrix(3, 2);

            Console.WriteLine(m1);

            Console.WriteLine(m1 * 2);

            Console.WriteLine(m2);

            Console.WriteLine(m1 * m2);

            m1.Transpose();
            Console.WriteLine(m1);
        }
    }
}
