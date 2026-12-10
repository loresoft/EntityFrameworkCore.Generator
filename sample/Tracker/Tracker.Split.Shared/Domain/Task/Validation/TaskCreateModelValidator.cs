using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.TaskCreateModel" /> create model for the <c>Task</c> entity mapped to the <c>dbo.Task</c> table.
/// </summary>
[RegisterSingleton<IValidator<TaskCreateModel>>]
public class TaskCreateModelValidator
    : AbstractValidator<TaskCreateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.TaskCreateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.TaskCreateModel" />.
    /// </summary>
    public TaskCreateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Title).NotNull();
        RuleFor(p => p.Title).MaximumLength(255);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
