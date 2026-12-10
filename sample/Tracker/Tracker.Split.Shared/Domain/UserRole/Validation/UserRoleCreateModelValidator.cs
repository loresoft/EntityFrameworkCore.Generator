using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.UserRoleCreateModel" /> create model for the <c>UserRole</c> entity mapped to the <c>dbo.UserRole</c> table.
/// </summary>
[RegisterSingleton<IValidator<UserRoleCreateModel>>]
public class UserRoleCreateModelValidator
    : AbstractValidator<UserRoleCreateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.UserRoleCreateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.UserRoleCreateModel" />.
    /// </summary>
    public UserRoleCreateModelValidator()
    {
        #region Generated Constructor
        #endregion
    }

}
