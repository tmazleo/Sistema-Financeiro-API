using FluentValidation;
using Financeiro.Core.DTOs;

namespace Financeiro.API.Validators;

public class TransacaoCreateDtoValidator : AbstractValidator<TransacaoCreateDto>
{
    public TransacaoCreateDtoValidator()
    {
        RuleFor(x => x.Descricao).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Valor).GreaterThan(0);
        RuleFor(x => x.Data).Must(d => d.Date <= DateTime.UtcNow.Date)
            .WithMessage("Data não pode ser futura.");
    }
}

public class TransacaoUpdateDtoValidator : AbstractValidator<TransacaoUpdateDto>
{
    public TransacaoUpdateDtoValidator()
    {
        RuleFor(x => x.Descricao).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Valor).GreaterThan(0);
        RuleFor(x => x.Data).Must(d => d.Date <= DateTime.UtcNow.Date)
            .WithMessage("Data não pode ser futura.");
    }
}

public class CategoriaCreateDtoValidator : AbstractValidator<CategoriaCreateDto>
{
    public CategoriaCreateDtoValidator()
    {
        RuleFor(x => x.Nome).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Tipo).IsInEnum();
    }
}
