// Структура Trip хранит два целых поля поездки:
// - Minutes — длительность поездки в минутах (1..600);
// - Km — пробег в километрах (0..200).
public struct Trip
{
    public int Minutes;
    public int Km;

    public Trip(int minutes, int km)
    {
        Minutes = minutes;
        Km = km;
    }
}