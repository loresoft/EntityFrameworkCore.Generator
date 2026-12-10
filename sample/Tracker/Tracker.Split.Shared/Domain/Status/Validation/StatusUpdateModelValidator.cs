using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.StatusUpdateModel" /> update model for the <c>Status</c> entity mapped to the <c>dbo.Status</c> table.
/// </summary>
[RegisterSingleton<IValidator<StatusUpdateModel>>]
public class StatusUpdateModelValidator
    : AbstractValidator<StatusUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.StatusUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.StatusUpdateModel" />.
    /// </summary>
    public StatusUpdateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Name).NotNull();
        RuleFor(p => p.Name).MaximumLength(100);
        RuleFor(p => p.Description).MaximumLength(255);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
