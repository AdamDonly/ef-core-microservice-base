using Shared.Kernel;
using Users.Domain.Events;
using Users.Domain.ValueObjects;

namespace Users.Domain;

public sealed class UserProfile : AggregateRoot<UserId>
{
    private readonly List<OwnedBook> _ownedBooks = [];

    public Email Email { get; private set; } = null!;

    public string FullName { get; private set; } = string.Empty;

    public Address? Address { get; private set; }

    public IReadOnlyList<OwnedBook> OwnedBooks => _ownedBooks.AsReadOnly();

    private UserProfile() { }

    private UserProfile(UserId id, Email email, string fullName)
        : base(id)
    {
        Email = email;
        FullName = fullName;
    }

    public static UserProfile Create(string email, string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name cannot be empty.");

        var parsedEmail = Email.From(email);
        var profile = new UserProfile(UserId.New(), parsedEmail, fullName.Trim());
        profile.AddDomainEvent(new UserRegistered(profile.Id, parsedEmail.Value, profile.FullName));
        
        return profile;
    }

    public void AddOwnedBook(Guid bookId, string bookTitle, string author)
    {
        var now = DateTime.UtcNow;
        _ownedBooks.Add(new OwnedBook(OwnedBookId.New(), bookId, bookTitle, author, now));
    }

    public void UpdateProfile(string fullName, Address? address)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name cannot be empty.");

        FullName = fullName.Trim();
        Address = address;
    }
}
