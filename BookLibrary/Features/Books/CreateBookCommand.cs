namespace BookLibrary.Features.Books;

public record CreateBookCommand(String name, String author, int year);