using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.PriorityCreateModel" /> create model for the <c>Priority</c> entity mapped to the <c>dbo.Priority</c> table.
/// </summary>
[RegisterSingleton<IValidator<PriorityCreateModel>>]
public class PriorityCreateModelValidator
    : AbstractValidator<PriorityCreateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.PriorityCreateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.PriorityCreateModel" />.
    /// </summary>
    public PriorityCreateModelValidator()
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
