using FluentValidation;

namespace CoreLedger.Application.Accounts.Commands.Withdraw;

public sealed class WithdrawCommandValidator : AbstractValidator<WithdrawCommand>
{
    public WithdrawCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty().WithMessage("O identificador da conta é obrigatório.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("O valor do saque deve ser maior que zero.");
        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("A moeda é obrigatória.")
            .Length(3).WithMessage("A moeda deve ser um código ISO de 3 letras (ex: BRL).");
    }
}
