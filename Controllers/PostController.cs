using Microsoft.AspNetCore.Mvc;
using EchoVox.Models;

namespace EchoVox.HomeControllers;

public class PostController : Controller
{
     private static List<Post> Posts = new()
    {
        new Post { Id = 1, Title = "vibeCoders", Subreddit = "echo/object322", Upvotes = 1200, ImageUrl = "/images/cat.jpg" },
        new Post { Id = 2, Title = "What NEW Hobbies are you going to try?", Subreddit = "echo/TanongLang", Upvotes = 892, ImageUrl = "/images/shrek.jpg" }
    };

   
    public IActionResult Index()
    {
        return View(Posts);
    }

 
    public IActionResult Create()
    {
        return View();
    }

 
    [HttpPost]
    public IActionResult Create(Post post)
    {
     
        if (Posts.Count > 0)
            post.Id = Posts.Max(p => p.Id) + 1;
        else
            post.Id = 1;

        Posts.Add(post); // Save to static list [cite: 645]
        return RedirectToAction("Index"); // Go back to list [cite: 653]
    }
    public IActionResult Edit(int id)
    {
        var post = Posts.FirstOrDefault(p => p.Id == id); // Find post by ID [cite: 673]
        if (post == null) return NotFound();
        return View(post);
    }

   
    [HttpPost]
    public IActionResult Edit(Post updatedPost)
    {
        var post = Posts.FirstOrDefault(p => p.Id == updatedPost.Id); // Find existing post [cite: 701]
        if (post != null)
        {
            post.Title = updatedPost.Title;
            post.Subreddit = updatedPost.Subreddit;
            post.ImageUrl = updatedPost.ImageUrl; 
        }
        return RedirectToAction("Index");
    }

 
    public IActionResult Delete(int id)
    {
        var post = Posts.FirstOrDefault(p => p.Id == id);
        if (post == null) return NotFound();
        return View(post);
    }

   
    [HttpPost, ActionName("Delete")] // Matches route but uses different method name [cite: 789]
    public IActionResult DeleteConfirmed(int id)
    {
        var post = Posts.FirstOrDefault(p => p.Id == id);
        if (post != null)
        {
            Posts.Remove(post); // Remove from list [cite: 803]
        }
        return RedirectToAction("Index");
    }
}