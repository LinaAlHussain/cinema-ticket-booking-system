using CinemaTicketBookingSystem.Core.Models;
using Microsoft.AspNetCore.Identity;

var user = new User
{
    Fullname = "Demo Customer",
    Email = "customer@cinema.local",
    Phone = "+962700000001"
};

var hasher = new PasswordHasher<User>();

Console.Write("Enter a temporary test password: ");
var password = Console.ReadLine();

if (string.IsNullOrWhiteSpace(password))
{
    Console.WriteLine("Password cannot be empty.");
    return;
}

var hash = hasher.HashPassword(user, password);

Console.WriteLine();
Console.WriteLine("Generated Password Hash:");
Console.WriteLine(hash);