using BookLibrary.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Features.Books;

public class GetAllBooksHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(GetAllBooksQuery req)
    {
        var page     = req.pageNumber     <= 0 ? 1  : req.pageNumber;
        var pageSize = req.pageSize <= 0 ? 10 : req.pageSize;
        
        var books = await _context.Books.Skip((page - 1) * pageSize)
                                                    .Take(pageSize)
                                                    .ToListAsync();
        return Results.Ok(books);
    }
}