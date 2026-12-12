using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        
        Video video1 = new Video("Calculus 1", "Grant Dennert", 216);
        video1.AddComment(new Comment("Alex", "Thanks for the video!"));
        video1.AddComment(new Comment("Maria", "Great Explanation."));
        video1.AddComment(new Comment("Zach", "I understand now."));

        Video video2 = new Video("C# Classes Explained", "Big G", 342);
        video2.AddComment(new Comment("Jordan", "The example was easy to follow."));
        video2.AddComment(new Comment("Emily", "I finally understand."));
        video2.AddComment(new Comment("Chris", "Could you make a video about inheritance?"));
        video2.AddComment(new Comment("James", "You're the best teacher"));

        Video video3 = new Video("Introduction to Programming", "G Dawg", 480);
        video3.AddComment(new Comment("Taylor", "This was a great introduction."));
        video3.AddComment(new Comment("Sam", "The examples were very clear."));
        video3.AddComment(new Comment("Morgan", "I liked the explanation of variables."));

        Video video4 = new Video("Basic Circuit Analysis", "G-Man", 525);
        video4.AddComment(new Comment("Daniel", "The circuit example helped a lot."));
        video4.AddComment(new Comment("Rachel", "I am going to review this again."));
        video4.AddComment(new Comment("Tyler", "The diagrams made the topic easier."));
        video4.AddComment(new Comment("Ryan", "Great video!"));

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        Console.Clear();
        foreach (Video video in videos)
        {
            Console.WriteLine(video.GetVideoString());
        }

    }
}