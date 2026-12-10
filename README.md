# Lab: Zestawy (Assemblies) i Refleksja w C#

## Jak zacząć?
1. Otwórz plik `RefleksjaZestawyLab.sln` w Visual Studio (lub Riderze / VS Code).
2. Ustaw projekt **`TestRunner`** jako projekt startowy (*Set as Startup Project*).
3. Zbuduj całe rozwiązanie (`Ctrl + Shift + B`), aby wygenerował się plik `MojeTesty.dll`.
4. Uruchamiaj projekt `TestRunner` (`F5` lub `Ctrl + F5`) po każdym zrobionym etapie — program sam przetestuje Twój kod i powie Ci, czy etap działa!

---

## Co gdzie masz napisać?

### Etap 1: Atrybut i oznaczenie metod
* **Plik 1:** `Wspolne/MojTestAttribute.cs`
  * Dodaj `[AttributeUsage(AttributeTargets.Method)]` nad klasą.
  * Dodaj właściwość `public string Opis { get; }`.
  * Dodaj konstruktor `public MojTestAttribute(string opis = "")` zapisujący wartość do `Opis`.
* **Plik 2:** `MojeTesty/KalkulatorTests.cs`
  * Przypnij `[MojTest("Sprawdza dodawanie")]` nad `TestDodawania()`.
  * Przypnij `[MojTest]` nad `TestOdejmowania()`.
  * *Po zmianach w `MojeTesty` pamiętaj o przebudowaniu projektu (`Build Solution`), żeby zaktualizował się plik `.dll`!*

### Etap 2: Ładowanie pliku `.dll`
* **Plik:** `TestRunner/RunnerEngine.cs` -> metoda `PobierzTypyZZestawu`
  * Użyj `Assembly.LoadFrom(sciezkaDoDll)` oraz `.GetTypes()`.

### Etap 3: Szukanie metod z atrybutem
* **Plik:** `TestRunner/RunnerEngine.cs` -> metoda `ZnajdzMetodyTestowe`
  * Pobierz publiczne metody z `typ` za pomocą `typ.GetMethods()`.
  * Sprawdź dla każdej metody, czy ma atrybut: `var attr = metoda.GetCustomAttribute<MojTestAttribute>();`.
  * Jeśli `attr != null`, wypisz nazwę metody i `attr.Opis` na konsolę oraz dodaj metodę do zwracanej listy.

### Etap 4: Tworzenie obiektu i wywołanie metod
* **Plik:** `TestRunner/RunnerEngine.cs` -> metoda `UruchomTestyDlaKlasy`
  * Jeśli lista `metodyTestowe` nie jest pusta, utwórz obiekt: `object? instancja = Activator.CreateInstance(typ);`.
  * W pętli po `metodyTestowe` wywołaj każdą z nich: `metoda.Invoke(instancja, null);`.
# csharp-lab7
