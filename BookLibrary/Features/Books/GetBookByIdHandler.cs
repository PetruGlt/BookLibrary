using BookLibrary.Persistence;

namespace BookLibrary.Features.Books;

public class GetBookByIdHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(GetBookByIdQuery req)
    {
        var book = await _context.Books.FindAsync(req.id);
        if (book is null)
        {
            return Results.NotFound();
        }

        return Results.Ok(book);
    }
}