namespace Books.Application.Common;

public sealed record BookDto(
    Guid Id, 
    string Title, 
    string Author, 
    string Description, 
    string Genre, 
    bool IsAvailable
);