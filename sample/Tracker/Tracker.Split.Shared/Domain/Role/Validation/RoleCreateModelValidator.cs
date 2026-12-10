using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.RoleCreateModel" /> create model for the <c>Role</c> entity mapped to the <c>dbo.Role</c> table.
/// </summary>
[RegisterSingleton<IValidator<RoleCreateModel>>]
public class RoleCreateModelValidator
    : AbstractValidator<RoleCreateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.RoleCreateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.RoleCreateModel" />.
    /// </summary>
    public RoleCreateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Name).NotNull();
        RuleFor(p => p.Name).MaximumLength(256);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
