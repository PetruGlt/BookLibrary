using BookLibrary.Persistence;
using BookLibrary.Validatiors;

namespace BookLibrary.Features.Books;

public class UpdateBookHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(UpdateBookCommand req)
    {
        // Middleware for validation 
        var validator = new UpdateBookValidator();
        var validationResult = await validator.ValidateAsync(req);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }
        
        var book = await _context.Books.FindAsync(req.id);
        if (book is null)
        {
            return Results.NotFound();
        }

        var updated = book with
        {
            name = req.name,
            author = req.author,
            year = req.year
        };
        _context.Entry(book).CurrentValues.SetValues(updated);
        await _context.SaveChangesAsync();
        return Results.NoContent();
    }
}