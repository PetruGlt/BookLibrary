namespace BookLibrary.Features.Books;

public record GetAllBooksQuery(int pageNumber=1, int pageSize=10);
