using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.UserRoleUpdateModel" /> update model for the <c>UserRole</c> entity mapped to the <c>dbo.UserRole</c> table.
/// </summary>
[RegisterSingleton<IValidator<UserRoleUpdateModel>>]
public class UserRoleUpdateModelValidator
    : AbstractValidator<UserRoleUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.UserRoleUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.UserRoleUpdateModel" />.
    /// </summary>
    public UserRoleUpdateModelValidator()
    {
        #region Generated Constructor
        #endregion
    }

}
