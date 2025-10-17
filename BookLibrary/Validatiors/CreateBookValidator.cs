using FluentValidation;
using BookLibrary.Features.Books;

namespace BookLibrary.Validatiors;

public class CreateBookValidator : AbstractValidator<CreateBookCommand>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.name).NotNull().NotEmpty().MaximumLength(100).MinimumLength(1).WithMessage("Title must be between 1 and 100 characters.");
        RuleFor(x => x.author).NotNull().NotEmpty().MaximumLength(50).MinimumLength(2);
    }
}