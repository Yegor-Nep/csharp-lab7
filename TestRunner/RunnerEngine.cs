using System;
using System.Collections.Generic;
using System.Reflection;
using Wspolne;

namespace TestRunner
{
    // W TYM PLIKU PISZESZ SWÓJ KOD DLA ETAPÓW 2, 3 I 4
    public class RunnerEngine
    {
        // ETAP 2: Załaduj zestaw (Assembly) z podanej ścieżki i zwróć wszystkie jego typy (klasy).
        public Type[] PobierzTypyZZestawu(string sciezkaDoDll)
        {
            // TODO: Użyj Assembly.LoadFrom(...) oraz metody GetTypes()
            var assem = Assembly.LoadFrom(sciezkaDoDll);
            return assem.GetTypes();
        }

        // ETAP 3: Dla podanego typu (klasy) znajdź wszystkie publiczne metody, 
        // które mają przypięty atrybut MojTestAttribute.
        public List<MethodInfo> ZnajdzMetodyTestowe(Type typ)
        {
            // TODO: Pobierz metody (typ.GetMethods()), sprawdź GetCustomAttribute<MojTestAttribute>()
            // Wypisz na konsolę nazwę znalezionej metody oraz jej Opis z atrybutu.
            var methods = typ.GetMethods();
            List<MethodInfo> list = [];
            foreach (var method in methods)
            {
                var attribute = method.GetCustomAttribute<MojTestAttribute>();
                
                if(attribute is null) continue;
                
                Console.WriteLine($"{method.Name} {attribute.Opis}");
                
                list.Add(method);
            }

            return list;
        }

        // ETAP 4: Utwórz instancję podanego typu (klasy) i wywołaj na niej wszystkie przekazane metody.
        public void UruchomTestyDlaKlasy(Type typ, List<MethodInfo> metodyTestowe)
        {
            // TODO: Użyj Activator.CreateInstance(typ) oraz metoda.Invoke(instancja, null)
            if (metodyTestowe.Count == 0) return;
            object? instance = Activator.CreateInstance(typ);
            foreach (var method in metodyTestowe)
            {
                method.Invoke(instance, null);
            }

            return;
        }
    }
}
