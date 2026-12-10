using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.TaskUpdateModel" /> update model for the <c>Task</c> entity mapped to the <c>dbo.Task</c> table.
/// </summary>
[RegisterSingleton<IValidator<TaskUpdateModel>>]
public class TaskUpdateModelValidator
    : AbstractValidator<TaskUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.TaskUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.TaskUpdateModel" />.
    /// </summary>
    public TaskUpdateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Title).NotNull();
        RuleFor(p => p.Title).MaximumLength(255);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
