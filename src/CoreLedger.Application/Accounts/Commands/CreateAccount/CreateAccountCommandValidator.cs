using FluentValidation;

namespace CoreLedger.Application.Accounts.Commands.CreateAccount;

public sealed class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Owner)
            .NotEmpty().WithMessage("O titular da conta é obrigatório.")
            .MaximumLength(200).WithMessage("O titular da conta deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("A moeda é obrigatória.")
            .Length(3).WithMessage("A moeda deve ser um código ISO de 3 letras (ex: BRL).");
    }
}
