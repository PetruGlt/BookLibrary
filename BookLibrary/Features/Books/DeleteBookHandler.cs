using BookLibrary.Persistence;

namespace BookLibrary.Features.Books;

public class DeleteBookHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(DeleteBookCommand req)
    {
        var book = await _context.Books.FindAsync(req.id);
        if (book is null)
        {
            return Results.NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return Results.NoContent();
    }

   
}