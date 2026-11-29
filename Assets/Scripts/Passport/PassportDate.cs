using System;

/// <summary>
/// Calendar date for passport info.
/// </summary>
[Serializable]
public readonly struct PassportDate : IEquatable<PassportDate>
{
    public readonly int Year;
    public readonly int Month;
    public readonly int Day;

    public PassportDate(int year, int month, int day)
    {
        Year = year;
        Month = month;
        Day = day;
    }

    /// <summary>
    ///     Rolls a valid date between minYear and maxYear defaults to between year 3000 and 5000
    /// </summary>
    public static PassportDate CreateRandom(Random rng, int minYear = 3000, int maxYear = 5000)
    {
        int year = rng.Next(minYear, maxYear + 1);
        int month = rng.Next(1, 13);
        int day = rng.Next(1, DateTime.DaysInMonth(year, month) + 1);
        return new PassportDate(year, month, day);
    }

    public bool Equals(PassportDate other)
    {
        return Year == other.Year && Month == other.Month && Day == other.Day;
    }

    public override bool Equals(object obj)
    {
        return obj is PassportDate other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Year, Month, Day);
    }

    public static bool operator ==(PassportDate left, PassportDate right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(PassportDate left, PassportDate right)
    {
        return !left.Equals(right);
    }

    public override string ToString()
    {
        return $"{Day:00}/{Month:00}/{Year}";
    }
}