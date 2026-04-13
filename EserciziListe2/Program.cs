

namespace EserciziListe2
{
    internal class Program
    {

        static List<int> IndiceEspolosivo(List<int> interi)  { //Esercizio 1

            for (int i = interi.Count - 1; i >= 0; i--) {

                if (interi[i] == i ) {

                     interi.RemoveAt( i );

                }

            }

            return interi;

        }

        static List<int> RotazioneDellaLista(List<int> interi1) {

            Console.WriteLine("inserisci un numeri intero di spostamenti");
            int spostamenti = Convert.ToInt32(Console.ReadLine());

            for (int i = interi1.Count - 1; i >= 0; i--) {

                

            }

        }

        static void Main(string[] args)
        {
            //Esercizio 1
            List<int> interi = new List<int>() { 0, 5, 2, 8, 4, 10, 6, 7 };
            Console.WriteLine("Esercizio 1");
            IndiceEspolosivo(interi);

            foreach (int num in interi ) {

                Console.Write(num + " ");

            }

            //Esercizio 2
            Console.WriteLine("");
            Console.WriteLine("Esercizio 2");
            List<int> interi1 = new List<int>() { 1, 2, 3, 4, 5 };





        }
    }
}
