namespace MovieNight.Domain.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User() { }

    public User(Guid id, string username, string password, string name, string email)
    {
        Id = id;
        Username = username;
        Password = password;
        Name = name;
        Email = email;
    }

    public override bool Equals(object? obj)
    {
        if ((obj == null) || !GetType().Equals(obj.GetType()))
        {
            return false;
        }
        else
        {
            User maybeUser = (User)obj;
            return Id == maybeUser.Id;
        }
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }
}