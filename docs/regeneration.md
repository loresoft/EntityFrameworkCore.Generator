# Regeneration

Entity Framework Core Generator supports safe regeneration via region replacement and source code parsing.  A typical project goes through many database changes.  Being able to regenerate the entities and related files without losing your changes is a huge time saver.

## Region Replacement

Templates write the generated code inside named `#region` blocks.  When a file already exists, only those regions are replaced with the current template output.  Everything outside the regions is left unchanged, so you can add methods, properties, attributes and interfaces to the generated classes.

Example of a generated entity class

```C#
public class Status
{
    public Status()
    {
        #region Generated Constructor
        Tasks = new List<Task>();
        #endregion
    }

    #region Generated Properties
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset Updated { get; set; }

    public string? UpdatedBy { get; set; }

    public byte[] RowVersion { get; set; } = null!;
    #endregion

    #region Generated Relationships
    public virtual ICollection<Task> Tasks { get; set; }
    #endregion
}
```

When the `generate` command is run again, the `Generated Constructor`, `Generated Properties` and `Generated Relationships` regions are replaced with the current output of the template.  Any changes outside those regions are preserved.

### Generated Regions

| Template                                                                     | Regions                                                                    |
| ---------------------------------------------------------------------------- | -------------------------------------------------------------------------- |
| [Data Context](ef/dataContext.md)                                            | `Generated Properties`, `Generated Configuration`                          |
| [Entity](ef/entity.md)                                                       | `Generated Constructor`, `Generated Properties`, `Generated Relationships` |
| [Mapping](ef/mapping.md)                                                     | `Generated Configure`, `Generated Constants`                               |
| [Query Extensions](ef/extensions.md)                                         | `Generated Extensions`                                                     |
| [Read](md/read.md), [Create](md/create.md) and [Update](md/update.md) Models | `Generated Properties`                                                     |
| [Validation](md/validation.md)                                               | `Generated Constructor`                                                    |
| [Object Mapper](md/mapper.md)                                                | `Generated Mappings`, `Generated Projections`                              |

!!! note
    Content outside the regions, such as the file header, `using` directives, class attributes, base class and class XML documentation, is only written when a file is first created.  Changing options such as `header`, `baseClass`, `attributes` or `document` does not update existing files.  Delete a file to have it fully recreated on the next run.

Do not rename or remove the `#region` and `#endregion` lines.  If a region can't be found in an existing file, that region is not updated.

## Source Parsing

To preserve entity, property and `DbContext` renames, the `generate` command parses the existing mapping classes and `DbContext` class before generating code.  This lets you use the refactoring tools in your editor to rename things as you like, and those changes won't be lost on regeneration.

The following renames are preserved

- Entity class names, discovered from the table name in the mapping class
- Entity property names, discovered from the column name in the mapping class
- Navigation property names, discovered from the relationships in the mapping class
- The `DbContext` class name and its `DbSet` property names

Generated model files are also parsed during regeneration.  Attributes added to existing model properties, including multi-line attributes, are preserved and written back to the matching generated model properties.

!!! warning
    Only model property attributes are preserved.  Attributes added to properties inside the regions of other generated files, such as entity properties, are removed on regeneration.  For entities, use the fluent API in the mapping class outside the generated region instead.  See [Entity Template](ef/entity.md#generated-properties).
