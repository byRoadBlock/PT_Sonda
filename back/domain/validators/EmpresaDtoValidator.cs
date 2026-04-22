using FluentValidation;
using domain.dto;

namespace domain.validators;

public class EmpresaDtoValidator : AbstractValidator<EmpresaDto>
{
    public EmpresaDtoValidator()
    {
        RuleFor(x => x.NombreEmpresa).NotEmpty().WithMessage("Nombre es requerido").MaximumLength(150);
        // RuleFor(x => x.RutEmpresa).NotEmpty().WithMessage("RUT es requerido").Matches(@"^\d{7,8}-[0-9kK]$").WithMessage("RUT inválido");
        RuleFor(x => x.Estado).NotNull().NotEmpty().When(x => x.Estado != null);
    }
}