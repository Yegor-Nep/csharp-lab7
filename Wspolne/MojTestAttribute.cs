using System;

namespace Wspolne
{
    // ETAP 1: Uzupełnij atrybut
    // 1. Dodaj [AttributeUsage(...)] tak, aby atrybut można było przypiąć TYLKO do metod.
    // 2. Klasa musi dziedziczyć po klasie Attribute.
    // 3. Dodaj właściwość: public string Opis { get; }
    // 4. Dodaj konstruktor przyjmujący opcjonalny parametr (string opis = "") i przypisujący go do Opis.
    [AttributeUsage(AttributeTargets.Method)]
    public class MojTestAttribute : Attribute
    {
        public string Opis { get; }

        public MojTestAttribute(string opis = "")
        {
            Opis = opis;
        }
    }
}
