namespace C50_GSatTue_Adv1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int x = 10, y = 20;

            Swap.Swaps<int>(ref x, ref y);

            Console.WriteLine(x); 
            Console.WriteLine(y); 
        }
    }
}
