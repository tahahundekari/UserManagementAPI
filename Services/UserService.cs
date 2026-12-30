using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService
{
    private readonly List<User> _users = [];
    private int _currentId = 1;

    public List<User> GetAll()
    {
        return _users;
    }

    public User? GetById(int id)
    {
        return _users.Find(user => user.Id == id);
    }

    public User Create(User user)
    {
        var newUser = new User
        {
            Id = _currentId++,
            Name = user.Name,
            Age = user.Age
        };

        _users.Add(newUser);

        return newUser;
    }

    public User? Update(int id, User updatedUser)
    {
        var user = GetById(id);

        if (user is null)
            return null;

        user.Name = updatedUser.Name;
        user.Age = updatedUser.Age;

        return user;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);

        if (user is null)
            return false;

        return _users.Remove(user);
    }
}