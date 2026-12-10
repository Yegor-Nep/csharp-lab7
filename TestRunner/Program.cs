using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Wspolne;

namespace TestRunner
{
    // TEN PLIK JEST GOTOWY - SPRAWDZA TWOJE POSTĘPY PO KAŻDYM ETAPIE!
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== AUTOMATYCZNY SPRAWDZACZ ETAPÓW ===\n");

            // Automatyczne wyznaczenie ścieżki do skompilowanego MojeTesty.dll
            string baza = AppDomain.CurrentDomain.BaseDirectory;
            string sciezkaDll = Path.GetFullPath(Path.Combine(baza, "..", "..", "..", "..", "MojeTesty", "bin", "Debug", "net8.0", "MojeTesty.dll"));

            if (!File.Exists(sciezkaDll))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[BŁĄD] Nie znaleziono pliku: {sciezkaDll}");
                Console.WriteLine("Upewnij się, że zbudowałeś projekt MojeTesty (Build -> Build Solution)!");
                Console.ResetColor();
                return;
            }

            // --- WERYFIKACJA ETAPU 1 ---
            Console.WriteLine("--- Sprawdzanie ETAPU 1 (Atrybut i MojeTesty) ---");
            if (!SprawdzEtap1()) return;

            var engine = new RunnerEngine();

            // --- WERYFIKACJA ETAPU 2 ---
            Console.WriteLine("\n--- Sprawdzanie ETAPU 2 (Ładowanie Assembly) ---");
            Type[] typy;
            try
            {
                typy = engine.PobierzTypyZZestawu(sciezkaDll);
                if (typy == null || !typy.Any(t => t.Name == "KalkulatorTests"))
                {
                    Fail("Etap 2: Zwrócona tablica typów nie zawiera klasy 'KalkulatorTests'.");
                    return;
                }
                Pass($"Etap 2 zaliczony! Znaleziono typów: {typy.Length} (w tym KalkulatorTests).");
            }
            catch (NotImplementedException)
            {
                Info("Etap 2 jeszcze nie zaimplementowany. Przejdź do RunnerEngine.cs.");
                return;
            }
            catch (Exception ex)
            {
                Fail($"Etap 2 rzucił wyjątek: {ex.Message}");
                return;
            }

            // --- WERYFIKACJA ETAPU 3 ---
            Console.WriteLine("\n--- Sprawdzanie ETAPU 3 (Filtrowanie metod po atrybucie) ---");
            Type typKalkulator = typy.First(t => t.Name == "KalkulatorTests");
            System.Collections.Generic.List<MethodInfo> metody;
            try
            {
                metody = engine.ZnajdzMetodyTestowe(typKalkulator);
                if (metody == null || metody.Count != 2)
                {
                    Fail($"Etap 3: Oczekiwano dokładnie 2 metod z atrybutem, a znaleziono: {metody?.Count ?? 0}.");
                    return;
                }
                if (metody.Any(m => m.Name == "MetodaPomocnicza"))
                {
                    Fail("Etap 3: Znaleziono 'MetodaPomocnicza', która nie ma atrybutu!");
                    return;
                }
                Pass("Etap 3 zaliczony! Poprawnie odfiltrowano metody testowe.");
            }
            catch (NotImplementedException)
            {
                Info("Etap 3 jeszcze nie zaimplementowany. Przejdź do RunnerEngine.cs.");
                return;
            }
            catch (Exception ex)
            {
                Fail($"Etap 3 rzucił wyjątek: {ex.Message}");
                return;
            }

            // --- WERYFIKACJA ETAPU 4 ---
            Console.WriteLine("\n--- Sprawdzanie ETAPU 4 (Instancja i wywołanie metod) ---");
            try
            {
                var sw = new StringWriter();
                var oryginalneOut = Console.Out;
                Console.SetOut(sw);

                engine.UruchomTestyDlaKlasy(typKalkulator, metody);

                Console.SetOut(oryginalneOut);
                string wynikKonsoli = sw.ToString();
                Console.Write(wynikKonsoli);

                if (wynikKonsoli.Contains("TestDodawania") && wynikKonsoli.Contains("TestOdejmowania") && !wynikKonsoli.Contains("MetodaPomocnicza"))
                {
                    Pass("Etap 4 zaliczony! Obie metody zostały dynamicznie wywołane!");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\nGRATULACJE! CAŁE ZADANIE ZALICZONE! Jesteś gotowy na laby!");
                    Console.ResetColor();
                }
                else
                {
                    Fail("Etap 4: Nie wszystkie oczekiwane metody wypisały swój wynik na konsolę.");
                }
            }
            catch (NotImplementedException)
            {
                Info("Etap 4 jeszcze nie zaimplementowany. Przejdź do RunnerEngine.cs.");
                return;
            }
            catch (Exception ex)
            {
                Fail($"Etap 4 rzucił wyjątek: {ex.Message}");
                return;
            }
        }

        static bool SprawdzEtap1()
        {
            var attrType = typeof(MojTestAttribute);
            var usage = attrType.GetCustomAttribute<AttributeUsageAttribute>();
            if (usage == null || usage.ValidOn != AttributeTargets.Method)
            {
                Fail("Etap 1: MojTestAttribute musi mieć [AttributeUsage(AttributeTargets.Method)].");
                return false;
            }

            var propOpis = attrType.GetProperty("Opis");
            if (propOpis == null || propOpis.PropertyType != typeof(string))
            {
                Fail("Etap 1: MojTestAttribute musi posiadać publiczną właściwość 'string Opis { get; }'.");
                return false;
            }

            var ctor = attrType.GetConstructor(new[] { typeof(string) });
            if (ctor == null || !ctor.GetParameters()[0].IsOptional)
            {
                Fail("Etap 1: MojTestAttribute musi mieć konstruktor z opcjonalnym parametrem (string opis = \"\").");
                return false;
            }

            Pass("Etap 1 (definicja atrybutu) zaliczony!");
            return true;
        }

        static void Pass(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[OK] " + msg);
            Console.ResetColor();
        }

        static void Fail(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[BŁĄD] " + msg);
            Console.ResetColor();
        }

        static void Info(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("[INFO] " + msg);
            Console.ResetColor();
        }
    }
}
