using FluentValidation;

namespace Application.Transactions.Create;

public class CreateTransactionCommandValidator : AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Sender).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Receiver).NotEmpty().MaximumLength(100);
    }
}
