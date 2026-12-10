using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.RoleUpdateModel" /> update model for the <c>Role</c> entity mapped to the <c>dbo.Role</c> table.
/// </summary>
[RegisterSingleton<IValidator<RoleUpdateModel>>]
public class RoleUpdateModelValidator
    : AbstractValidator<RoleUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.RoleUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.RoleUpdateModel" />.
    /// </summary>
    public RoleUpdateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Name).NotNull();
        RuleFor(p => p.Name).MaximumLength(256);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
