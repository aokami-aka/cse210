using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Creating the videos
        Video video1 = new Video(
            "Introduction to Programming",
            "Code Academy",
            600
        );

        video1.AddComment(new Comment("Enzo", "Very helpful explanation!"));
        video1.AddComment(new Comment("Tiago", "I learned a lot."));
        video1.AddComment(new Comment("Mateus", "Great tutorial!"));
        video1.AddComment(new Comment("Tage", "Looking forward to more videos."));

        Video video2 = new Video(
            "Learning C#",
            "Programming World",
            850
        );

        video2.AddComment(new Comment("Lucas", "C# is interesting!"));
        video2.AddComment(new Comment("Keison", "Great examples."));
        video2.AddComment(new Comment("Gabriel", "This helped me understand classes."));

        Video video3 = new Video(
            "Understanding Object-Oriented Programming",
            "Tech Tutorials",
            1200
        );

        video3.AddComment(new Comment("Michael", "Excellent explanation."));
        video3.AddComment(new Comment("Sophia", "Abstraction makes more sense now."));
        video3.AddComment(new Comment("Daniel", "Very informative."));

        // Store all videos in a list
        List<Video> videos = new List<Video>
        {
            video1,
            video2,
            video3
        };

        // Display information about each video
        foreach (Video video in videos)
        {
            Console.WriteLine("----------------------------------");
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.Length} seconds");
            Console.WriteLine($"Comments: {video.GetNumberOfComments()}");

            Console.WriteLine("\nComments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.Name}: {comment.Text}");
            }

            Console.WriteLine();
        }
    }
}
