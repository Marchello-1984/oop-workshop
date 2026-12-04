namespace LibraryApp.Domain;

public class Library{
    private readonly List<Media> _items = new List<Media>();
    private readonly List<User> _users = new List<User>();

    public IReadOnlyList<Media> Items => _items;
    public IReadOnlyList<User> Users => _users;

    public void AddMedia(Media item){
        _items.Add(item);
    }

    public void RemoveMedia(Media item){
        if (item.IsBorrowed){
            throw new LibraryException($"'{item.Title}' is borrowed and cannot be removed.");
        }
        if (!_items.Remove(item)){
            throw new LibraryException("That item is not in the library.");
        }
    }

    public List<Media> GetByType(string typeName){
        return _items.Where(item => item.TypeName == typeName).ToList();
    }

    public List<Media> SortByTitle(){
        return _items.OrderBy(item => item.Title).ToList();
    }

    public void AddUser(User user){
        if (_users.Any(existing => existing.Ssn == user.Ssn)){
            throw new LibraryException("A user with that social security number already exists.");
        }
        _users.Add(user);
    }

    public void RemoveUser(User user){
        if (_items.Any(item => item.BorrowedBy == user)){
            throw new LibraryException($"{user.Name} still has borrowed items.");
        }
        if (!_users.Remove(user)){
            throw new LibraryException("That user is not in the library.");
        }
    }

    public List<User> GetUsersByRole(string role){
        return _users.Where(user => user.Role == role).ToList();
    }
}
