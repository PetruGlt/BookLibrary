using BookLibrary.Persistence;
using BookLibrary.Validatiors;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Features.Books;

public class CreateBookHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(CreateBookCommand req)
    {
        // Middleware for validation 
        var validator = new CreateBookValidator();
        var validationResult = await validator.ValidateAsync(req);
        if (!validationResult.IsValid)
        {
                return Results.BadRequest(validationResult.Errors);
        }
        
        var book = new Book(Guid.NewGuid(), req.name, req.author, req.year);
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        
        return Results.Created($"/books/{book.id}", book);
    }
}