using FluentValidation;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Validation;

/// <summary>
/// Defines FluentValidation rules for the <see cref="Tracker.Split.Shared.Domain.Models.AuditUpdateModel" /> update model for the <c>Audit</c> entity mapped to the <c>dbo.Audit</c> table.
/// </summary>
[RegisterSingleton<IValidator<AuditUpdateModel>>]
public class AuditUpdateModelValidator
    : AbstractValidator<AuditUpdateModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Tracker.Split.Shared.Domain.Validation.AuditUpdateModelValidator"/> class and configures validation rules for <see cref="Tracker.Split.Shared.Domain.Models.AuditUpdateModel" />.
    /// </summary>
    public AuditUpdateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Content).NotNull();
        RuleFor(p => p.Username).NotNull();
        RuleFor(p => p.Username).MaximumLength(50);
        RuleFor(p => p.CreatedBy).MaximumLength(100);
        RuleFor(p => p.UpdatedBy).MaximumLength(100);
        #endregion
    }

}
