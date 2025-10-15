using System;

class StimmungsChecker
{
    static void Main()
    {

        // a) Variable für Benutzereingabe und b) Benutzer zur Eingabe auffordern
        Console.WriteLine("Wie ist deine Stimmung heute? (glücklich, traurig oder neutral)");
        string stimmung = Console.ReadLine().ToLower(); // Konvertiert die Eingabe in Kleinbuchstaben 

        // c) If-Struktur zur Entscheidung
        if (stimmung == "glücklich")
        {
            Console.WriteLine("Das ist toll! Schön, dass du glücklich bist!");
        }
        else if (stimmung == "traurig")
        {
            Console.WriteLine("Es tut mir leid, dass du traurig bist. Morgen wird es bestimmt besser.");
        }
        else if (stimmung == "neutral")
        {
            Console.WriteLine("Danke für deine ehrliche Antwort. Vielleicht bringt der Tag noch eine Überraschung.");
        }
        else
        {
            Console.WriteLine("Diese Stimmung erkenne ich leider nicht. Bitte versuche es mit 'glücklich', 'traurig' oder 'neutral'.");
        }
    }
}
