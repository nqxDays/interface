using System;
using System.Collections;
using System.Collections.Generic;

enum Genre
{
    Comedy,
    Horror,
    Adventure,
    Drama,
    Action,
    Fantasy
}

class Director : ICloneable
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public Director(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public object Clone()
    {
        return new Director(FirstName, LastName);
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName}";
    }
}

class Movie : IComparable<Movie>, ICloneable
{
    public string Title { get; set; }
    public string Description { get; set; }
    public Director Director { get; set; }
    public string Country { get; set; }
    public Genre Genre { get; set; }
    public int Year { get; set; }
    public short Rating { get; set; }

    public Movie(string title,
                 string description,
                 Director director,
                 string country,
                 Genre genre,
                 int year,
                 short rating)
    {
        Title = title;
        Description = description;
        Director = director;
        Country = country;
        Genre = genre;
        Year = year;
        Rating = rating;
    }

    public int CompareTo(Movie other)
    {
        return Title.CompareTo(other.Title);
    }

    public object Clone()
    {
        return new Movie(
            Title,
            Description,
            (Director)Director.Clone(),
            Country,
            Genre,
            Year,
            Rating);
    }

    public override string ToString()
    {
        return $"{Title} | {Director} | {Genre} | {Country} | {Year} | Rating: {Rating}";
    }
}

class CompareByRating : IComparer<Movie>
{
    public int Compare(Movie x, Movie y)
    {
        return x.Rating.CompareTo(y.Rating);
    }
}

class CompareByYear : IComparer<Movie>
{
    public int Compare(Movie x, Movie y)
    {
        return x.Year.CompareTo(y.Year);
    }
}

class Cinema : IEnumerable<Movie>
{
    private List<Movie> movies = new List<Movie>();

    public string Address { get; set; }

    public Cinema(string address)
    {
        Address = address;
    }

    public void Add(Movie movie)
    {
        movies.Add(movie);
    }

    public void Sort()
    {
        movies.Sort();
    }

    public void Sort(IComparer<Movie> comparer)
    {
        movies.Sort(comparer);
    }

    public IEnumerator<Movie> GetEnumerator()
    {
        return movies.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public override string ToString()
    {
        return $"Cinema: {Address}, Movies: {movies.Count}";
    }
}

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("Kyiv, Main Street 15");

        cinema.Add(new Movie(
            "Inception",
            "Dreams",
            new Director("Christopher", "Nolan"),
            "USA",
            Genre.Action,
            2010,
            9));

        cinema.Add(new Movie(
            "Titanic",
            "Ship",
            new Director("James", "Cameron"),
            "USA",
            Genre.Drama,
            1997,
            8));

        cinema.Add(new Movie(
            "The Shining",
            "Hotel",
            new Director("Stanley", "Kubrick"),
            "USA",
            Genre.Horror,
            1980,
            10));

        Console.WriteLine("Усі фільми:");
        foreach (Movie movie in cinema)
        {
            Console.WriteLine(movie);
        }

        cinema.Sort(new CompareByRating());

        Console.WriteLine("\nСортування за рейтингом:");
        foreach (Movie movie in cinema)
        {
            Console.WriteLine(movie);
        }

        cinema.Sort(new CompareByYear());

        Console.WriteLine("\nСортування за роком:");
        foreach (Movie movie in cinema)
        {
            Console.WriteLine(movie);
        }

        Movie clone = (Movie)((Movie)cinema.GetEnumerator().Current)?.Clone();
    }
}