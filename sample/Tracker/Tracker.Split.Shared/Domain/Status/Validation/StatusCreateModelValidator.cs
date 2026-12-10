using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.StatusCreateModel" /> create model for the <c>Status</c> entity mapped to the <c>dbo.Status</c> table.
/// </summary>
[RegisterSingleton<IValidator<StatusCreateModel>>]
public class StatusCreateModelValidator
    : AbstractValidator<StatusCreateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.StatusCreateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.StatusCreateModel" />.
    /// </summary>
    public StatusCreateModelValidator()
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
