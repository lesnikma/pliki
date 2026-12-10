using System.Text.Json;
namespace ConsoleApp1
{
    public class Class1
    {

        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public int Staz { get; set; }
        public int Zarobki { get; set; }

        public Class1(string imie, string nazwisko, int wiek, int staz, int zarobki)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Wiek = wiek;
            Staz = staz;
            Zarobki = zarobki;
        }
        public void WyswietlInformacje()
        {
            try
            {

                string wyswietl = $"{Imie} {Nazwisko}\n wiek: {Wiek}\n staz: {Staz}\n zarobki: {Zarobki}\n";

                string wyswietl1 = $"{Imie} {Nazwisko} wiek: {Wiek} staz: {Staz} zarobki: {Zarobki}";

                string jsonString = JsonSerializer.Serialize(wyswietl1);

                string sciezka = $"C:\\Users\\{Environment.UserName}\\source\\repos\\ConsoleApp1\\pracownik.json";

                string sciezkaPliku = $"C:\\Users\\{Environment.UserName}\\source\\repos\\ConsoleApp1\\pracownik.txt";

                File.WriteAllText(sciezkaPliku, wyswietl);

                File.WriteAllText(sciezka, jsonString);
                Console.WriteLine(wyswietl);
                Console.WriteLine(jsonString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Wystąpił błąd: {ex.Message}");
            }

        }
    }
}

