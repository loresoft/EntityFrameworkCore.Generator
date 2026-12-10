using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.UserCreateModel" /> create model for the <c>User</c> entity mapped to the <c>dbo.User</c> table.
/// </summary>
[RegisterSingleton<IValidator<UserCreateModel>>]
public class UserCreateModelValidator
    : AbstractValidator<UserCreateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.UserCreateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.UserCreateModel" />.
    /// </summary>
    public UserCreateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.EmailAddress).NotNull();
        RuleFor(p => p.EmailAddress).MaximumLength(256);
        RuleFor(p => p.DisplayName).NotNull();
        RuleFor(p => p.DisplayName).MaximumLength(256);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
