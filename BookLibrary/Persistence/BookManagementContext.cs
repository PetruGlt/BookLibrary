using BookLibrary.Features.Books;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Persistence;

public class BookManagementContext(DbContextOptions<BookManagementContext> options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; }
}