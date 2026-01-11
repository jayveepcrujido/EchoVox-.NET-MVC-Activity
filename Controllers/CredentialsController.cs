using Microsoft.AspNetCore.Mvc;
using EchoVox.Models;

namespace EchoVox.Controllers;

public class CredentialsController : Controller
{
    private static List<User> Users = new()
    {
        new User 
        { 
            Id = 1, 
            FullName = "Wally Bayola", 
            Email = "wally.b@example.com",
            Username = "wally123",
            Password = "wally123", 
        }
    };

    private static int? CurrentUserId = null;

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(string fullName, string email, string username, string password, string confirmPassword)
    {
        if (password != confirmPassword)
        {
            ViewBag.Error = "Passwords do not match!";
            return View();
        }

        if (Users.Any(u => u.Username == username))
        {
            ViewBag.Error = "Username already exists!";
            return View();
        }

        if (Users.Any(u => u.Email == email))
        {
            ViewBag.Error = "Email already registered!";
            return View();
        }


        var newUser = new User
        {
            Id = Users.Any() ? Users.Max(u => u.Id) + 1 : 1,
            FullName = fullName,
            Email = email,
            Username = username,
            Password = password
        };

        Users.Add(newUser);

        CurrentUserId = newUser.Id;

        ViewBag.Success = "Registration successful!";

        return RedirectToAction("Profile", "Home");
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string username, string password, bool rememberMe)
    {

        var user = Users.FirstOrDefault(u => u.Username == username && u.Password == password);

        if (user == null)
        {
            ViewBag.Error = "Invalid username or password!";
            return View();
        }

        CurrentUserId = user.Id;

        return RedirectToAction("Index", "Home");
    }
    
    public IActionResult Logout()
    {
        CurrentUserId = null;
        return RedirectToAction("Login");
    }

    public static User? GetCurrentUser()
    {
        if (CurrentUserId == null) return null;
        return Users.FirstOrDefault(u => u.Id == CurrentUserId);
    }

    public static bool IsLoggedIn()
    {
        return CurrentUserId != null;
    }
    [HttpGet]
    public IActionResult EditProfile(int id)
    {
        
        var user = Users.FirstOrDefault(u => u.Id == id);
        
        if (user == null) return NotFound();
        
        return View(user);
    }

   
    [HttpPost]
    public IActionResult EditProfile(User updatedUser)
    {
       
        var user = Users.FirstOrDefault(u => u.Id == updatedUser.Id);
        
        if (user != null)
        {
           
            user.FullName = updatedUser.FullName;
            user.Email = updatedUser.Email;
            user.Username = updatedUser.Username;
            ViewBag.CurrentUser = user; 
        }


        return RedirectToAction("Profile","Home");
    }

   
    [HttpGet]
    public IActionResult DeleteAccount(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ActionName("DeleteAccount")] 
    public IActionResult DeleteConfirmed(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        
        if (user != null)
        {
        
            Users.Remove(user);
        }
        return RedirectToAction("Register");
    }
}