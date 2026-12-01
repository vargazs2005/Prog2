namespace Kedd14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Extensions Test:");
            string mondat = "Ma C#-ot tanulunk.";
            Console.WriteLine($"Szavak száma: {mondat.SzavakSzama()}");   // Dollár jel kell a " elé, hogy {} meg lehessen adni változót!
            Console.WriteLine($"Monogram: {"Kiss Nagy anna".Monogram()}");
            Console.WriteLine($"Is Palindrom: {"Géza kék az ég?".isPalindrom()}");
            Console.WriteLine($"Levág: {mondat.Levag(10)}");
            Console.WriteLine($"Is Prim: {19.isPrim()}");
        }
    }
}
