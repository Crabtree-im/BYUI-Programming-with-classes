using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create videos
        Video video1 = new Video("C# Basics", "John Smith", 600);
        Video video2 = new Video("OOP Concepts", "Jane Doe", 900);
        Video video3 = new Video("Design Patterns", "Bob Johnson", 1200);

        // Add comments to video 1
        video1.AddComment(new Comment("Alice", "Great tutorial!"));
        video1.AddComment(new Comment("Charlie", "Very helpful, thanks!"));
        video1.AddComment(new Comment("Diana", "Could use more examples"));

        // Add comments to video 2
        video2.AddComment(new Comment("Eve", "Excellent explanation"));
        video2.AddComment(new Comment("Frank", "Best OOP video I've seen"));

        // Add comments to video 3
        video3.AddComment(new Comment("Grace", "Interesting approach"));

        // Display all videos with their comments
        Console.WriteLine("=== Video Library ===\n");
        DisplayVideoInfo(video1);
        Console.WriteLine();
        DisplayVideoInfo(video2);
        Console.WriteLine();
        DisplayVideoInfo(video3);
    }

    static void DisplayVideoInfo(Video video)
    {
        video.DisplayVideo();
    }
}
