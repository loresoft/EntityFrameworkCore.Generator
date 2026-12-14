# Configuration File

The configuration yaml file controls how the source files are generated.  The default configuration file name is `generation.yml`.  Use the `-f` command line option to load a different file name.

Create the file with the [initialize command](commands.md#initialize-command), then edit it as needed.  The `generate` command uses built-in defaults for any option that isn't set in the file.

## Defaults

The query extension, read, create, update, validator and mapper templates are off by default.  Set `generate: true` in their section to turn them on.  A configuration file created by `efg initialize` turns all of them on.

The data context, entity and mapping templates are always generated.

## Variables

The configuration file supports self referencing variables such as `{Project.Namespace}` and `{Entity.Name}`.  Variables are case insensitive.  See [Configuration Variables](variables.md) for the full list.

## Match Expressions

The `exclude`, `include` and `renaming` lists contain match expressions.  An expression is either `exact`, a case-sensitive string comparison, or `regex`, a regular expression.  A plain string value is treated as a regular expression.

```YAML
database:
  exclude:
    tables:
      - exact: dbo.SchemaVersions   # exact match
      - regex: ^dbo\.Temp           # regular expression match
      - ^dbo\.Temp                  # plain string, same as regex
```

The value each expression is matched against depends on the list

| List                                                       | Matched value                      | Example                            |
| ---------------------------------------------------------- | ---------------------------------- | ---------------------------------- |
| `database.exclude.tables`                                  | `Schema.Table`                     | `dbo.SchemaVersions`               |
| `database.exclude.columns`                                 | `Schema.Table.Column`              | `dbo.User.Password`                |
| `database.exclude.relationships`                           | `Schema.PrincipalTable.ForeignKey` | `dbo.User.FK_Task_User_AssignedId` |
| `model.*.include.entities`, `model.*.exclude.entities`     | entity class name                  | `User`                             |
| `model.*.include.properties`, `model.*.exclude.properties` | `Entity.Property`                  | `User.PasswordHash`                |

## Reference

```YAML
#---------------------------------#
# project section -  Used for shared variables through out the configuration file
#---------------------------------#
project:
  # the root namespace for the project
  namespace: 'Company.{Database.Name}'
  # the root directory for the project
  directory: .\
  # output should support nullable reference types
  nullable: true
  # use file scoped namespaces
  fileScopedNamespace: true
#---------------------------------#
# database section -  Used for configuring database connections
#---------------------------------#
database:
  # the connection string to the database
  connectionString: 'Data Source=(local);Initial Catalog=Tracker;Integrated Security=True'
  # the database provider name.  Default: SqlServer
  provider: SqlServer|PostgreSQL|MySQL|Sqlite|Oracle

  # config name to read the connection string from the user secrets file
  connectionName: 'ConnectionStrings:Generator'
  # the user secret identifier, can be shared with .net core project
  userSecretsId: '984ef0cf-2b22-4fd1-876d-e01499da4c1f'

  # tables to include or empty to include all
  tables:
    - Priority
    - Status
    - Task
    - User

  # schemas to include or empty to include all
  schemas:
    - dbo
  
  # exclude tables or columns
  exclude:
    # list of expressions for tables to exclude, source is Schema.TableName
    tables:
      - exact: dbo.SchemaVersions
      - regex: dbo\.SchemaVersions$
    # list of expressions for columns to exclude, source is Schema.TableName.ColumnName
    columns:
      - exact: dbo.User.Password
      - regex: dbo\.User\.Password$
    # list of expressions for relationships to exclude, source is Schema.PrincipalTableName.ForeignKeyName
    relationships:
      - exact: dbo.User.FK_Task_User_AssignedId
      - regex: \.FK_Audit_


  # table naming hint for how existing tables are named.  Default: Singular
  tableNaming: Mixed|Plural|Singular

#---------------------------------#
# data section - controls the generated files for Entity Framework
#---------------------------------#
data:
  # data context file configuration
  context:
    name: '{Database.Name}Context'          # the data context class name
    baseClass: DbContext                    # the data context base class name
    namespace: '{Project.Namespace}.Data'   # the data context namespace
    directory: '{Project.Directory}\Data'   # the data context output directory

    # how to generate names for the DbSet properties on the data context.  Default: Plural
    propertyNaming: Preserve|Plural|Suffix
    #include XML documentation
    document: false
    # file header
    header: // Context header

  # entity class file configuration
  entity:
    namespace: '{Project.Namespace}.Data.Entities'  # the entity class namespace
    directory: '{Project.Directory}\Data\Entities'  # the entity class output directory
    # the entity base class and interfaces, supports variables such as {Entity.Name} and {Entity.KeyType}
    baseClass: 'IHaveIdentifier<{Entity.KeyType}>, ITrackCreated, ITrackUpdated'

    # how to generate entity class names from the table name.  Default: Singular
    entityNaming: Preserve|Plural|Singular

    # how to generate relationship collections names for the entity.  Default: Plural
    relationshipNaming: Preserve|Plural|Suffix
    #include XML documentation
    document: false
    #include mapping attributes on the entity classes
    mappingAttributes: true
    # Generate class names with prefixed schema name eg. dbo.MyTable = DboMyTable
    prefixWithSchemaName: false

    # Map native database type names to generated .NET system type names
    typeMapping:
      - nativeType: geometry
        systemType: NetTopologySuite.Geometries.Geometry
      - nativeType: dbo.StringList
        systemType: List<string?>
        # how the property is configured in the mapping class.  Default: Property
        propertyMapping: Property|PrimitiveCollection|ComplexProperty|ComplexCollection

    # column annotation names used to override the system type and property mapping per column
    systemTypeAnnotation: Generator:SystemType
    propertyMappingAnnotation: Generator:PropertyMapping

    # file header
    header: // Entity header

    # Rename entities and properties with regular expressions.  Matched expressions will be removed
    renaming:
      # list of regular expressions to clean entity names
      entities:
        - ^(sp|tbl|udf|vw)_

      # list of regular expressions to clean property names
      properties:
        - ^{Table.Name}(?=Id|Name)

  # mapping class file configuration
  mapping:
    namespace: '{Project.Namespace}.Data.Mapping'   # the mapping class namespace
    directory: '{Project.Directory}\Data\Mapping'   # the mapping class output directory
    #include XML documentation
    document: false
    
    temporal: false                                 # if temporal table mapping is enabled. Default true
    rowVersion: ByteArray|Long|ULong                # How row versions should be mapped. Default ByteArray
    # file header
    header: // Mapping header

  # query extension class file configuration
  query:
    generate: true          # generate query extension class files.  Default: false
    indexPrefix: By         # Prefix for queries built from an index
    uniquePrefix: GetBy     # Prefix for queries built from unique indexes
    namespace: '{Project.Namespace}.Data.Queries'   # the query extension class namespace
    directory: '{Project.Directory}\Data\Queries'   # the query extension class output directory
    #include XML documentation
    document: false
    # file header
    header: // Query header

#---------------------------------#
# model section - controls the optional view model generation
#---------------------------------#
model:
  # shared options between read, create and update models
  shared:
    namespace: '{Project.Namespace}.Domain.Models' # the model class namespace
    directory: '{Project.Directory}\Domain\Models' # the model class output directory
    # file header
    header: '#pragma warning disable IDE0130 // Namespace does not match folder structure'

    # regular expression of entities and properties to include in all models, include takes precedence over exclude
    include:
      # list of regular expressions of entity names
      entities:
        - 'User'

      # list of regular expressions of property names, source is Entity.Property
      properties:
        - 'User\.DisplayName$'

    # regular expression of entities and properties to exclude in all models
    exclude:
      # list of regular expressions of entity names
      entities:
        - 'EmailDelivery'
        - 'UserLogin'

      # list of regular expressions of property names, source is Entity.Property
      properties:
        - 'User\.PasswordHash$'
        - 'User\.ResetHash$'

  # read view model class configuration
  read:
    generate: true                  # generate read model class files.  Default: false
    name: '{Entity.Name}ReadModel'  # the read model class name
    baseClass: 'EntityReadModel<{Entity.KeyType}>'  # the read model base class
    attributes: '[Equatable]'       # attributes to add to the read model class
    namespace: '{Project.Namespace}.Domain.Models'  # overrides model.shared.namespace when set
    directory: '{Project.Directory}\Domain\Models'  # overrides model.shared.directory when set
    document: false                 # include XML documentation
    # Multi-line file header
    header: |
        // * * * * * * * * * * * *
        // Read Model File Header
        // * * * * * * * * * * * *
    # entities and properties to include or exclude for this model, combined with the shared settings
    include:
      entities: []
      properties: []
    exclude:
      entities: []
      properties: []

  # create view model class configuration
  create:
    generate: true                      # generate create model class files.  Default: false
    name: '{Entity.Name}CreateModel'    # the create model class name
    baseClass: EntityCreateModel        # the create model base class
    attributes: '[Equatable]'           # attributes to add to the create model class
    namespace: '{Project.Namespace}.Domain.Models'
    directory: '{Project.Directory}\Domain\Models'    
    document: false                     # include XML documentation
    header: '// create model file header' # file header
    include:
      entities: []
      properties: []
    exclude:
      entities: []
      properties: []

  # update view model class configuration
  update:
    generate: true                      # generate update model class files.  Default: false
    name: '{Entity.Name}UpdateModel'    # the update model class name
    baseClass: EntityUpdateModel        # the update model base class
    attributes: '[Equatable]'           # attributes to add to the update model class
    namespace: '{Project.Namespace}.Domain.Models'
    directory: '{Project.Directory}\Domain\Models'
    document: false                     # include XML documentation
    header: '// update model file header' # file header
    include:
      entities: []
      properties: []
    exclude:
      entities: []
      properties: []

  # object mapper class configuration, one class per source and destination pair
  mapper:
    generate: true                  # generate mapper class files.  Default: false
    name: '{Mapper.Source}To{Mapper.Destination}Mapper'
    attributes: '[RegisterSingleton]' # attributes to add to the mapper class
    namespace: '{Project.Namespace}.Domain.Mapping'
    directory: '{Project.Directory}\Domain\Mapping'
    modelNamespace: '{Project.Namespace}.Domain.Mapping'     # namespace of model to model mappers.  Default: namespace
    modelDirectory: '{Project.Directory}\Domain\Mapping'      # directory of model to model mappers.  Default: directory
    interfaceNamespace: '{Project.Namespace}.Domain'         # namespace of the shared IMapper<TSource, TDestination> interface
    interfaceDirectory: '{Project.Directory}\Domain'          # directory to write IMapper.cs
    document: false                 # include XML documentation
    header: '// mapper file header' # file header

  # FluentValidation class configuration
  validator:
    generate: true                    # generate validator class files.  Default: false
    name: '{Model.Name}Validator'
    baseClass: 'AbstractValidator<{Model.Name}>'  # Default: FluentValidation.AbstractValidator<{Model.Name}>
    attributes: '[RegisterSingleton]' # attributes to add to the validator class
    namespace: '{Project.Namespace}.Domain.Validation'
    directory: '{Project.Directory}\Domain\Validation'
    document: false                   # include XML documentation
    header: '// validator file header' # file header

# script templates
script:
  # collection script template with EntityContext as a variable
  context:  
    - templatePath: '.\templates\context.csx'          # path to script file
      fileName: 'ContextScript.cs'                     # filename to save script output
      directory: '{Project.Directory}\Domain\Context'  # directory to save script output
      namespace: '{Project.Namespace}.Domain.Context'  
      baseClass: ContextScriptBase
      overwrite: true                                  # overwrite existing file
      merge: true                                      # merge regions with existing file
      parameters:                                      # custom values available to the script as TemplateOptions.Parameters
        Author: 'Generator'
  # collection of script template with current Entity as a variable
  entity:
    - templatePath: '.\templates\entity.csx'           # path to script file
      fileName: '{Entity.Name}Script.cs'               # filename to save script output
      directory: '{Project.Directory}\Domain\Entity'   # directory to save script output
      namespace: '{Project.Namespace}.Domain.Entity'  
      baseClass: EntityScriptBase
      overwrite: true                                  # overwrite existing file
      merge: true                                      # merge regions with existing file
  # collection script template with current Model as a variable
  model:
    - templatePath: '.\templates\model.csx'            # path to script file
      fileName: '{Model.Name}Script.cs'                # filename to save script output
      directory: '{Project.Directory}\Domain\Models'   # directory to save script output
      namespace: '{Project.Namespace}.Domain.Models'  
      baseClass: ModelScriptBase
      overwrite: true                                  # overwrite existing file
      merge: true                                      # merge regions with existing file
    - templatePath: '.\templates\sample.csx'           # path to script file
      fileName: '{Model.Name}Sample.cs'                # filename to save script output
      directory: '{Project.Directory}\Domain\Models'   # directory to save script output
      namespace: '{Project.Namespace}.Domain.Models'  
      baseClass: ModelSampleBase
      overwrite: true                                  # overwrite existing file
      merge: true                                      # merge regions with existing file
```
