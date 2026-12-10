using System;
using Wspolne;

namespace MojeTesty
{
    // ETAP 1: Oznacz odpowiednie metody atrybutem [MojTest]
    public class KalkulatorTests
    {
        // TODO: Przypnij atrybut [MojTest("Sprawdza dodawanie")]
        [MojTest("sprawdza dodawanie")]
        public void TestDodawania()
        {
            Console.WriteLine("TestDodawania OK");
        }

        // TODO: Przypnij atrybut [MojTest] (bez podawania opisu)
        [MojTest]
        public void TestOdejmowania()
        {
            Console.WriteLine("TestOdejmowania OK");
        }

        // TA METODA MA NIE MIEĆ ATRYBUTU (TestRunner powinien ją zignorować!)
        public void MetodaPomocnicza()
        {
            Console.WriteLine("Tego nie powinno być widać!");
        }
    }
}
