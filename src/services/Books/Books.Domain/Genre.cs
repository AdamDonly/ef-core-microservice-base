namespace Books.Domain;

public sealed class Genre
{
    public static readonly Genre Fiction    = new(1, "Fiction");
    public static readonly Genre NonFiction = new(2, "Non-Fiction");
    public static readonly Genre Mystery    = new(3, "Mystery");
    public static readonly Genre SciFi      = new(4, "Sci-Fi");
    public static readonly Genre Fantasy    = new(5, "Fantasy");
    public static readonly Genre Biography  = new(6, "Biography");
    public static readonly Genre History    = new(7, "History");
    public static readonly Genre SelfHelp   = new(8, "Self-Help");
    public static readonly Genre Children   = new(9, "Children");
    public static readonly Genre Other      = new(10, "Other");

    private static readonly IReadOnlyList<Genre> All =
    [
        Fiction, NonFiction, Mystery, SciFi, Fantasy,
        Biography, History, SelfHelp, Children, Other
    ];

    public int Id { get; }
    public string Value { get; }

    public Genre(int id, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Genre cannot be empty");
        }

        Id = id;
        Value = value;
    }

    public static Genre From(int id)
    {
        var genre = All.FirstOrDefault(g => g.Id == id);
        if (genre is null)
            throw new Shared.Kernel.DomainException($"Genre id '{id}' is not valid.");
        return genre;
    }

    public static Genre From(string value)
    {
        var genre = All.FirstOrDefault(g =>
            string.Equals(g.Value, value, StringComparison.OrdinalIgnoreCase));

        if (genre is null)
            throw new Shared.Kernel.DomainException(
                $"'{value}' is not a valid genre. Valid genres: {string.Join(", ", All.Select(g => g.Value))}");

        return genre;
    }
}