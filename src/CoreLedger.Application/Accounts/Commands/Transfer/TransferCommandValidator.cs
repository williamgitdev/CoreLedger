using FluentValidation;

namespace CoreLedger.Application.Accounts.Commands.Transfer;

public sealed class TransferCommandValidator : AbstractValidator<TransferCommand>
{
    public TransferCommandValidator()
    {
        RuleFor(x => x.FromAccountId).NotEmpty().WithMessage("A conta de origem é obrigatória.");
        RuleFor(x => x.ToAccountId).NotEmpty().WithMessage("A conta de destino é obrigatória.");
        RuleFor(x => x)
            .Must(x => x.FromAccountId != x.ToAccountId)
            .WithMessage("Não é possível transferir para a mesma conta.");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("O valor da transferência deve ser maior que zero.");
        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("A moeda é obrigatória.")
            .Length(3).WithMessage("A moeda deve ser um código ISO de 3 letras (ex: BRL).");
        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("O cabeçalho Idempotency-Key é obrigatório.")
            .MaximumLength(200).WithMessage("O Idempotency-Key deve ter no máximo 200 caracteres.");
    }
}
