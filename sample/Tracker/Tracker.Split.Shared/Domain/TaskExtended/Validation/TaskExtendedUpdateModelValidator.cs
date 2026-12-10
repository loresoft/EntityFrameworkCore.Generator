using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.TaskExtendedUpdateModel" /> update model for the <c>TaskExtended</c> entity mapped to the <c>dbo.TaskExtended</c> table.
/// </summary>
[RegisterSingleton<IValidator<TaskExtendedUpdateModel>>]
public class TaskExtendedUpdateModelValidator
    : AbstractValidator<TaskExtendedUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.TaskExtendedUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.TaskExtendedUpdateModel" />.
    /// </summary>
    public TaskExtendedUpdateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Browser).MaximumLength(256);
        RuleFor(p => p.OperatingSystem).MaximumLength(256);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
