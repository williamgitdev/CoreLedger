using FluentValidation;

namespace CoreLedger.Application.Accounts.Queries.GetStatement;

public sealed class GetStatementQueryValidator : AbstractValidator<GetStatementQuery>
{
    public GetStatementQueryValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty().WithMessage("O identificador da conta é obrigatório.");
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage("O número da página deve ser maior ou igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("O tamanho da página deve estar entre 1 e 100.");
    }
}
