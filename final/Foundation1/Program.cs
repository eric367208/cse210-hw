using System;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        
        VideoList videolist = new VideoList();
        

        Video v1 = new Video("$300 eBay Coilovers vs. $2500 Coilovers - Is it worth it?", "Donut", 985);
        v1.AddComment(new Comment("@psychward2315", "It would have been interesting they had also done a baseline test with the stock set up to see if either kit is a significant improvement over stock."));
        v1.AddComment(new Comment("@thespissak", "Should've done a control test with stock suspension first. Regardless, I'm surprised with the results"));
        v1.AddComment(new Comment("@lafcadiothelion", "Should have tested times before the coil over swaps"));
        v1.AddComment(new Comment("@The_knifeaholic", "This series helped me get interesting in modifying cars thanks Im broke now"));

        Video v2 = new Video("Welded Diff vs. $1200 Diff | HiLow", "Donut", 729);
        v2.AddComment(new Comment("@psychward2315", "It would have been interesting they had also done a baseline test with the stock set up to see if either kit is a significant improvement over stock."));
        v2.AddComment(new Comment("@thespissak", "Should've done a control test with stock suspension first. Regardless, I'm surprised with the results"));
        v2.AddComment(new Comment("@lafcadiothelion", "Should have tested times before the coil over swaps"));
        v2.AddComment(new Comment("@The_knifeaholic", "This series helped me get interesting in modifying cars thanks Im broke now"));
  

        Video v3 = new Video("$225 Injectors vs. $600 Injectors", "Donut", 912);
        v3.AddComment(new Comment("@psychward2315", "It would have been interesting they had also done a baseline test with the stock set up to see if either kit is a significant improvement over stock."));
        v3.AddComment(new Comment("@thespissak", "Should've done a control test with stock suspension first. Regardless, I'm surprised with the results"));
        v3.AddComment(new Comment("@lafcadiothelion", "Should have tested times before the coil over swaps"));
        v3.AddComment(new Comment("@The_knifeaholic", "This series helped me get interesting in modifying cars thanks Im broke now"));
   

        Video v4 = new Video("$200 Radiator vs. $500 Radiator", "Donut", 1177);
        v4.AddComment(new Comment("@psychward2315", "It would have been interesting they had also done a baseline test with the stock set up to see if either kit is a significant improvement over stock."));
        v4.AddComment(new Comment("@thespissak", "Should've done a control test with stock suspension first. Regardless, I'm surprised with the results"));
        v4.AddComment(new Comment("@lafcadiothelion", "Should have tested times before the coil over swaps"));
        v4.AddComment(new Comment("@The_knifeaholic", "This series helped me get interesting in modifying cars thanks Im broke now"));
    
        videolist.AddVideo(v1);
        videolist.AddVideo(v2);
        videolist.AddVideo(v3);
        videolist.AddVideo(v4);

        
        foreach (Video video in videolist.GetVideos())
        {
            Console.WriteLine($"Title: {video.GetTitle()} | Author: {video.GetAuthor()} | Length: {video.GetLengthInSeconds()}s | Comments: {video.GetCommentCount()}");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"  - {comment.GetCommenterName()}: {comment.GetText()}");
            }

            Console.WriteLine();
        }
    }
}
