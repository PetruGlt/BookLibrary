namespace BookLibrary.Features.Books;

public record UpdateBookCommand(String id, string name, string author, int year);