using System;
using System.Collections.Generic;

namespace MovieWebsiteSystem
{
    // 1) Class: Movie
    public class Movie
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        private int _rating;
        public int Rating
        {
            get { return _rating; }
            set
            {
                // Validate Rating (1-10)
                if (value >= 1 && value <= 10) _rating = value;
                else _rating = 5; // Default if invalid
            }
        }

        // Constructor
        public Movie(string title, string genre, int year, int rating)
        {
            Title = title;
            Genre = genre;
            Year = year;
            Rating = rating;
        }
    }

    // 2) Class: User
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public User(string name, int age)
        {
            Name = name;
            Age = age;
            //  Welcome message
            Console.WriteLine($"Welcome {Name}!");
            Console.WriteLine("-------------------------");
        }
    }

    // 3) Class: Review
    public class Review
    {
        public string UserName { get; set; }
        public string MovieTitle { get; set; }
        public string Comment { get; set; }
        public int Rate { get; set; }

        public Review(string userName, string movieTitle, string comment, int rate)
        {
            UserName = userName;
            MovieTitle = movieTitle;
            Comment = comment;
            Rate = rate;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create User
            User u1 = new User("Widaad", 27);

            // Create Movies
            List<Movie> movies = new List<Movie>
            {
                new Movie("Inception", "Sci-Fi", 2010, 9),
                new Movie("Titanic", "Romance", 1997, 8),
                new Movie("The Dark Knight", "Action", 2008, 10)
            };

            // Display Movies
            Console.WriteLine("Movies:");
            foreach (var movie in movies)
            {
                Console.WriteLine($"- {movie.Title} ({movie.Year}) | Rating: {movie.Rating}");
            }

            // Create and Display Review
            Console.WriteLine("\nReviews:");
            Review r1 = new Review(u1.Name, "Inception", "Great movie!", 10);

            Console.WriteLine($"{r1.UserName} rated {r1.MovieTitle}: {r1.Rate} - {r1.Comment}");

         
        }
    }
}