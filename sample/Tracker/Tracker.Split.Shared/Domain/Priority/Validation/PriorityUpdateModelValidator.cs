using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.PriorityUpdateModel" /> update model for the <c>Priority</c> entity mapped to the <c>dbo.Priority</c> table.
/// </summary>
[RegisterSingleton<IValidator<PriorityUpdateModel>>]
public class PriorityUpdateModelValidator
    : AbstractValidator<PriorityUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.PriorityUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.PriorityUpdateModel" />.
    /// </summary>
    public PriorityUpdateModelValidator()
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
