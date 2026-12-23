using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.Application.Contracts.Roles
{
    public class RoleRequestValidator : AbstractValidator<RoleRequest>
    {
        public RoleRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Role name is required.");

            RuleFor(x=> x.IsDefault)
                .NotNull()
                .WithMessage("IsDefault is required.");

            RuleFor(x=>x.Permissions)
                .NotEmpty()
                .Must(permissions => permissions.Distinct(StringComparer.OrdinalIgnoreCase).Count() == permissions.Count)
                .WithMessage("Cannot have duplicate permissions in a single role.");
        }
    }
}