# Model Validation Template

Creates a [FluentValidation](https://docs.fluentvalidation.net/) validator class for each [Create](create.md) and [Update](update.md) model.  Requires the `FluentValidation` NuGet package in the generated project.

This template is off by default.  Set `generate: true` or use the `--validator` command line option to turn it on.  Validators are generated from the create and update models, so those templates must be enabled too.

## Output

Example of a validation class

```C#
[RegisterSingleton<IValidator<StatusUpdateModel>>]
public partial class StatusUpdateModelValidator
    : AbstractValidator<StatusUpdateModel>
{
    public StatusUpdateModelValidator()
    {
        #region Generated Constructor
        RuleFor(p => p.Name).NotNull();
        RuleFor(p => p.Name).MaximumLength(100);
        RuleFor(p => p.Description).MaximumLength(255);
        #endregion
    }
}
```

The following rules are generated from the database schema

* `NotNull()` for required string columns, and for required JSON collection or complex type properties
* `MaximumLength(n)` for string columns with a maximum length

Identity, computed and row version columns don't get rules.  Add your own rules outside the generated region.

## Configuration

The validation template has the following configuration that can be set in the yaml [configuration file](../configuration.md).

Example configuration

```YAML
model:
  validator:
    generate: true
    name: '{Model.Name}Validator'
    baseClass: 'AbstractValidator<{Model.Name}>'
    attributes: '[RegisterSingleton<IValidator<{Model.Name}>>]'
    namespace: '{Project.Namespace}.Domain.Validation'
    directory: '{Project.Directory}\Domain\Validation'
```

### generate

Flag to enable generating the output for this template.  Default: `false`

### name

The validation class name.  Default: `{Model.Name}Validator`  *Variables Supported*

### baseClass

The base class to inherit from.  Default: `FluentValidation.AbstractValidator<{Model.Name}>`  *Variables Supported*

### attributes

Attributes to add to the validator class, for example a dependency injection registration attribute.  *Variables Supported*

### namespace

The namespace for the validation class.  Default: `{Project.Namespace}.Domain.Validation`  *Variables Supported*

### directory

The directory location to write the source file.  Default: `{Project.Directory}\Domain\Validation`  *Variables Supported*

### document

Include XML documentation for the generated validation class.  Default: `false`

### header

Text written at the top of the file.  *Variables Supported*

## Regeneration

The validation template has one region that is replaced on [regeneration](../regeneration.md).

### Generated Constructor

The `Generated Constructor` region contains the model rules that can be derived from the database schema.
