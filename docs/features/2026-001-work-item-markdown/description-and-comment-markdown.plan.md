# Markdown en la descripción y los comentarios de un work item — Plan de implementación

**Fecha:** 2026-12-03
**Estado:** Implementado
**Tickets:** FLW-32, FLW-58
**Rama:** `feature/work-item-markdown` · **PR:** #72
**Spec:** `docs/features/2026-001-work-item-markdown/description-and-comment-markdown.design.md`

**Objetivo:** que la descripción y los comentarios de un work item admitan Markdown con HTML incrustado. La API los guarda y los devuelve sin alterarlos, salvo la normalización de los bordes, y la descripción admite hasta 20 000 caracteres.

**Arquitectura:** enfoque A del spec. `Description` y `Content` siguen siendo `string`.
- Un helper `internal static class RichText` (`Domain/Shared/`) sustituye a `Trim()`: quita las líneas en blanco del principio y los espacios del final, y conserva la indentación de la primera línea.
- `WorkItem.MaxDescriptionLength` pasa a 20 000, con una migración que solo amplía la columna.
- `Comment` comprueba su longitud en el dominio con `WorkItemErrors.CommentContentTooLong`.
- La API no renderiza ni sanea: lo hace el cliente (ADR 0002).
- Application, Infrastructure (salvo la migración) y API no cambian su código de producción.

## Restricciones globales

- Reglas de `CLAUDE.md` y de `.claude/rules/`, en especial:
  - `domain-model.md`;
  - `work-items.md`: `Viewer` de solo lectura salvo en comentarios, y `EnsureCanParticipate`;
  - `unit-tests.md`: `_dbContext.Seed(...)`;
  - `architecture-tests.md`.
- Warnings como errores, con SonarAnalyzer y `AnalysisMode` `All`. Si el analizador marca algo en el código de este plan, se corrige respetando la intención y se anota en la tarea (`> Desviación: ...`).
- **Nunca `dotnet test`.** Se compila el proyecto de tests y se ejecuta su `.exe`. Hay que confirmar que el runner imprimió un número de tests. Las clases anidadas se filtran con `+`: `-class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+UpdateDescription"`.
- Cada tarea se implementa siguiendo la skill indicada en su línea **Skill:**. Invócala (Skill tool) antes de escribir el código de la tarea, aunque empieces sin contexto. El orden de los pasos (TDD) y la verificación los marca este plan.
- Se ejecuta con la skill `execute-plan`. Aprobar el plan (`**Estado:** Aprobado`) autoriza un commit por tarea; nunca push ni PR sin que el usuario lo pida.
- **No añadir nunca al commit** `.claude/settings.local.json` ni `src/Aurora.Flowboard.Api/appsettings.Development.json`: son cambios locales del usuario que ya estaban antes de este plan. Los ficheros se añaden uno por uno, nunca con `git add -A`.
- Los comandos se ejecutan desde la raíz del repo (`C:\SourcesGG\aurora-flowboard-api`) con la herramienta Bash, no PowerShell.
- Si un `dotnet build` falla con `MSB3021`/`MSB3027` (fichero bloqueado), la API está corriendo: pide al usuario que la detenga.

## Mapa de ficheros

| Fichero | Acción | Responsabilidad |
|---|---|---|
| `src/Aurora.Flowboard.Domain/Shared/RichText.cs` | Crear | `Normalize`: quita las líneas en blanco iniciales y los espacios finales, y conserva la indentación de la primera línea |
| `src/Aurora.Flowboard.Domain/WorkItems/WorkItem.cs` | Modificar | `MaxDescriptionLength = 20000`; `Create` y `UpdateDescription` usan `RichText.Normalize` |
| `src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs` | Modificar | `DescriptionTooLong` con el mensaje construido desde la constante; nuevo `CommentContentTooLong` |
| `src/Aurora.Flowboard.Domain/WorkItems/Comment.cs` | Modificar | Comprueba `MaxContentLength` y usa `RichText.Normalize` en `Create` y `UpdateContent` |
| `src/Aurora.Flowboard.Infrastructure/Database/Migrations/<timestamp>_IncreaseWorkItemDescriptionLength.cs` (+ `.Designer.cs`) | Crear (generar) | `work_items.description` pasa de `varchar(4000)` a `varchar(20000)` |
| `src/Aurora.Flowboard.Infrastructure/Database/Migrations/ApplicationDbContextModelSnapshot.cs` | Modificar (generado) | Snapshot con `HasMaxLength(20000)` |
| `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemData.cs` | Modificar | Constante `MarkdownWithHtml` |
| `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemTests.cs` | Modificar | Tests de normalización, límite y error de `Create`, `UpdateDescription`, `AddComment` y `UpdateComment` |
| `test/Aurora.Flowboard.Application.UnitTests/WorkItems/CreateWorkItemValidatorTests.cs` | Modificar | Longitud máxima admitida y mensaje con el límite |
| `test/Aurora.Flowboard.Application.UnitTests/WorkItems/UpdateWorkItemDescriptionValidatorTests.cs` | Modificar | Lo mismo |
| `test/Aurora.Flowboard.Application.UnitTests/WorkItems/AddWorkItemCommentValidatorTests.cs` | Modificar | Lo mismo para comentarios |
| `test/Aurora.Flowboard.Application.UnitTests/WorkItems/UpdateWorkItemCommentValidatorTests.cs` | Modificar | Lo mismo |
| `test/Aurora.Flowboard.Application.UnitTests/WorkItems/UpdateWorkItemDescriptionHandlerTests.cs` | Modificar | 403 a un `Viewer`, sin persistir |
| `test/Aurora.Flowboard.Application.UnitTests/WorkItems/UpdateWorkItemCommentHandlerTests.cs` | Modificar | 403 al editar un comentario ajeno, sin persistir |
| `.claude/rules/work-items.md` | Modificar | Sección "Rich text fields (Markdown)" |
| `.claude/rules/domain-model.md` | Modificar | `Shared/` admite helpers `internal` sin estado |

`WorkItemTests.cs` ya pasa de 3000 líneas y este plan le añade unas 250 más, siguiendo su organización de una clase anidada por método. Partirlo queda fuera de este plan.

## Tareas

### Tarea 1: Normalización con `RichText` y límite de 20 000 en la descripción

**Skill:** `domain-entity`

**Ficheros:**
- Crear: `src/Aurora.Flowboard.Domain/Shared/RichText.cs`
- Modificar: `src/Aurora.Flowboard.Domain/WorkItems/WorkItem.cs`, `src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs`
- Test: `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemData.cs`, `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemTests.cs`

- [x] **Paso 1: Escribir los tests que fallan.**

  En `WorkItemData.cs`, añadir después de `Description`:

  ```csharp
  public const string MarkdownWithHtml =
      "# Requirement\n\n- **Bold** item\n- `inline code` item\n\n```csharp\nint total = 1;\n```\n\n| Field | Value |\n|---|---|\n| A | 1 |\n\n<b onclick=\"alert(1)\">bold</b><script>alert(1)</script>";
  ```

  En `WorkItemTests.cs`, añadir `using System.Globalization;` como primera línea del fichero, antes de `namespace`.

  En la clase anidada `Create`, **sustituir** el test `Should_TrimTitleAndDescription_When_Created` completo por:

  ```csharp
  [Fact]
  public void Should_TrimTitleAndNormalizeDescription_When_Created()
  {
      // Arrange
      var (project, admin) = WorkItemData.GetActiveProjectWithFlow();

      // Act
      Result<WorkItem> result = WorkItem.Create(
          $"  {WorkItemData.Title}  ",
          $"\n\n  {WorkItemData.Description}  \n",
          WorkItemData.Type,
          WorkItemData.Priority,
          project,
          admin,
          null,
          null,
          WorkItemData.CreatedOnUtc);

      // Assert
      result.Value.Title.Should().Be(WorkItemData.Title);
      result.Value.Description.Should().Be($"  {WorkItemData.Description}");
  }
  ```

  En la misma clase `Create`, en `Should_Fail_When_DescriptionExceedsMaxLength`, cambiar `string longDescription = new('A', 4001);` por:

  ```csharp
  string longDescription = new('A', WorkItem.MaxDescriptionLength + 1);
  ```

  En la clase anidada `UpdateDescription`, añadir como primera línea de la clase:

  ```csharp
  private const int ExpectedMaxDescriptionLength = 20_000;
  ```

  En la misma clase, **sustituir** `Should_TrimDescription_When_Updated` completo por:

  ```csharp
  [Fact]
  public void Should_NormalizeDescription_When_Updated()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      workItem.UpdateDescription("  New description  ", admin, WorkItemData.UpdatedOnUtc);

      // Assert
      workItem.Description.Should().Be("  New description");
  }
  ```

  **Sustituir** `Should_BeNoOp_When_DescriptionOnlyDiffersBySurroundingWhitespace` completo por:

  ```csharp
  [Fact]
  public void Should_BeNoOp_When_DescriptionOnlyDiffersByTrailingWhitespace()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();
      workItem.UpdateDescription("abc", admin, WorkItemData.UpdatedOnUtc);
      DateTime? updatedOnUtcAfterFirstUpdate = workItem.UpdatedOnUtc;
      int changeLogCountAfterFirstUpdate =
          workItem.ChangeLogs.Count(c => c.ChangeType == WorkItemChangeType.DescriptionUpdated);
      DateTime laterUpdatedOnUtc = WorkItemData.UpdatedOnUtc.AddDays(1);

      // Act
      Result result = workItem.UpdateDescription("abc\n\n  ", admin, laterUpdatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.UpdatedOnUtc.Should().Be(updatedOnUtcAfterFirstUpdate);
      workItem.ChangeLogs.Count(c => c.ChangeType == WorkItemChangeType.DescriptionUpdated)
          .Should().Be(changeLogCountAfterFirstUpdate);
  }
  ```

  Y añadir al final de la clase `UpdateDescription`:

  ```csharp
  [Fact]
  public void Should_KeepMarkdownAndHtmlVerbatim_When_DescriptionUpdated()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      Result result = workItem.UpdateDescription(WorkItemData.MarkdownWithHtml, admin, WorkItemData.UpdatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.Description.Should().Be(WorkItemData.MarkdownWithHtml);
  }

  [Fact]
  public void Should_KeepFirstLineIndentation_When_DescriptionUpdated()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      workItem.UpdateDescription("    int total = 1;\n\nExplanation", admin, WorkItemData.UpdatedOnUtc);

      // Assert
      workItem.Description.Should().Be("    int total = 1;\n\nExplanation");
  }

  [Fact]
  public void Should_RemoveLeadingBlankLinesAndTrailingWhitespace_When_DescriptionUpdated()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      workItem.UpdateDescription("\r\n \t\n  # Title\r\n\r\nBody \t\n\n", admin, WorkItemData.UpdatedOnUtc);

      // Assert
      workItem.Description.Should().Be("  # Title\r\n\r\nBody");
  }

  [Fact]
  public void Should_StoreEmptyDescription_When_OnlyWhitespaceIsProvided()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      Result result = workItem.UpdateDescription(" \n\t\n ", admin, WorkItemData.UpdatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.Description.Should().BeEmpty();
  }

  [Fact]
  public void Should_UpdateDescription_When_LengthIsExactlyMax()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();
      string description = new('A', ExpectedMaxDescriptionLength);

      // Act
      Result result = workItem.UpdateDescription(description, admin, WorkItemData.UpdatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.Description.Should().Be(description);
  }

  [Fact]
  public void Should_IncludeMaxLengthInMessage_When_DescriptionTooLong()
  {
      // Act
      string message = WorkItemErrors.DescriptionTooLong.Message;

      // Assert
      message.Should().Contain(ExpectedMaxDescriptionLength.ToString(CultureInfo.InvariantCulture));
  }
  ```

- [x] **Paso 2: Verlos fallar.**

  ```bash
  dotnet build test/Aurora.Flowboard.Domain.UnitTests/Aurora.Flowboard.Domain.UnitTests.csproj
  ./test/Aurora.Flowboard.Domain.UnitTests/bin/Debug/net10.0/Aurora.Flowboard.Domain.UnitTests.exe -class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+Create" -class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+UpdateDescription"
  ```

  Compila (los tests solo usan API pública que ya existe). Fallan por la assertion:
  - `Should_TrimTitleAndNormalizeDescription_When_Created`, `Should_NormalizeDescription_When_Updated`, `Should_KeepFirstLineIndentation_When_DescriptionUpdated` y `Should_RemoveLeadingBlankLinesAndTrailingWhitespace_When_DescriptionUpdated`: `Trim()` quita la indentación;
  - `Should_UpdateDescription_When_LengthIsExactlyMax`: `DescriptionTooLong`, con el límite aún en 4000;
  - `Should_IncludeMaxLengthInMessage_When_DescriptionTooLong`: el mensaje dice "4000".

  Los demás pasan, porque cubren comportamiento que ya existe. Si falla otro test, para.

- [x] **Paso 3: Implementar.**

  Crear `src/Aurora.Flowboard.Domain/Shared/RichText.cs`:

  ```csharp
  namespace Aurora.Flowboard.Domain.Shared;

  /// <summary>
  /// Normalizes rich text (Markdown with embedded HTML) without altering its content:
  /// drops the leading blank lines and the trailing whitespace, and keeps the indentation
  /// of the first line that has content (an indented code block in Markdown).
  /// </summary>
  internal static class RichText
  {
      public static string? Normalize(string? text)
      {
          if (text is null)
          {
              return null;
          }

          int contentStart = 0;
          int index = 0;

          while (index < text.Length && char.IsWhiteSpace(text[index]))
          {
              if (text[index] == '\n')
              {
                  contentStart = index + 1;
              }

              index++;
          }

          if (index == text.Length)
          {
              return string.Empty;
          }

          return text[contentStart..].TrimEnd();
      }
  }
  ```

  En `src/Aurora.Flowboard.Domain/WorkItems/WorkItem.cs`:
  - `public const int MaxDescriptionLength = 4000;` → `public const int MaxDescriptionLength = 20000;`
  - En `Create`, el argumento `description?.Trim(),` del constructor → `RichText.Normalize(description),`
  - En `UpdateDescription`, `string? trimmedDescription = description?.Trim();` → `string? normalizedDescription = RichText.Normalize(description);`, y las dos líneas siguientes que usan `trimmedDescription` pasan a usar `normalizedDescription`:

    ```csharp
    string? normalizedDescription = RichText.Normalize(description);

    if (normalizedDescription == Description)
    {
        return Result.Ok();
    }

    Description = normalizedDescription;
    ```

  En `src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs`, sustituir `DescriptionTooLong` por:

  ```csharp
  public static readonly BaseError DescriptionTooLong = BaseError.Validation(
      "WorkItem.DescriptionTooLong",
      $"Work item description cannot exceed {WorkItem.MaxDescriptionLength} characters");
  ```

  `Aurora.Flowboard.Domain.Shared` ya es un `global using` del proyecto Domain, así que `WorkItem.cs` no necesita un `using` nuevo.

- [x] **Paso 4: Verlos pasar.** Repetir los comandos del paso 2: todos en verde. Después, la clase `ViewerRole` completa para confirmar que `Should_FailUpdateDescription_When_ChangedByIsViewer` sigue en verde:

  ```bash
  ./test/Aurora.Flowboard.Domain.UnitTests/bin/Debug/net10.0/Aurora.Flowboard.Domain.UnitTests.exe -class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+ViewerRole"
  ```

- [x] **Paso 5: Commit.** `Keep Markdown indentation and raise the work item description limit`, con:
  - `src/Aurora.Flowboard.Domain/Shared/RichText.cs`
  - `src/Aurora.Flowboard.Domain/WorkItems/WorkItem.cs`
  - `src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs`
  - `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemData.cs`
  - `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemTests.cs`
  - este plan

### Tarea 2: Migración `IncreaseWorkItemDescriptionLength`

**Skill:** `domain-entity` (paso 6, migración)

**Ficheros:**
- Crear (generados): `src/Aurora.Flowboard.Infrastructure/Database/Migrations/<timestamp>_IncreaseWorkItemDescriptionLength.cs`, `src/Aurora.Flowboard.Infrastructure/Database/Migrations/<timestamp>_IncreaseWorkItemDescriptionLength.Designer.cs`
- Modificar (generado): `src/Aurora.Flowboard.Infrastructure/Database/Migrations/ApplicationDbContextModelSnapshot.cs`

`WorkItemConfiguration` ya usa `HasMaxLength(WorkItem.MaxDescriptionLength)`, así que el modelo cambió en la tarea 1 y aquí solo se genera la migración. No hay test unitario: la comprobación es `has-pending-model-changes` y la verificación manual final.

- [x] **Paso 1: Comprobar que hay cambios pendientes** (el equivalente al RED):

  ```bash
  dotnet build "Aurora Flowboard.slnx"
  dotnet ef migrations has-pending-model-changes --project src/Aurora.Flowboard.Infrastructure --startup-project src/Aurora.Flowboard.Api
  ```

  Esperado: indica que **hay** cambios pendientes en el modelo.

- [x] **Paso 2: Generar la migración.**

  ```bash
  dotnet ef migrations add IncreaseWorkItemDescriptionLength --project src/Aurora.Flowboard.Infrastructure --startup-project src/Aurora.Flowboard.Api
  ```

- [x] **Paso 3: Revisar lo generado.** `Up` debe contener **solo** esto, y `Down` lo mismo con los tipos y longitudes invertidos (`20000` → `4000`):

  ```csharp
  migrationBuilder.AlterColumn<string>(
      name: "description",
      schema: "flowboard",
      table: "work_items",
      type: "character varying(20000)",
      maxLength: 20000,
      nullable: true,
      oldClrType: typeof(string),
      oldType: "character varying(4000)",
      oldMaxLength: 4000,
      oldNullable: true);
  ```

  - Si aparece cualquier otro cambio (otra tabla, `comments`, índices), para: el modelo tiene un cambio que este plan no espera.
  - El `Down` no se edita. Si alguna descripción ya supera 4000 caracteres, PostgreSQL lo rechaza con *value too long* y no se pierden datos (spec, sección 8).
  - El snapshot debe mostrar `HasMaxLength(20000)` y `character varying(20000)` en `Description` de `WorkItem`.

- [x] **Paso 4: Comprobar que ya no hay cambios pendientes.**

  ```bash
  dotnet build src/Aurora.Flowboard.Infrastructure/Aurora.Flowboard.Infrastructure.csproj
  dotnet build "Aurora Flowboard.slnx"
  dotnet ef migrations has-pending-model-changes --project src/Aurora.Flowboard.Infrastructure --startup-project src/Aurora.Flowboard.Api
  ```

  Esperado: *No changes have been made to the model since the last migration.*

- [x] **Paso 5: Commit.** `Widen work item descriptions to 20000 characters`, con los dos ficheros de la migración, `ApplicationDbContextModelSnapshot.cs` y este plan.

### Tarea 3: Normalización y longitud de los comentarios en el dominio

**Skill:** `domain-entity`

**Ficheros:**
- Modificar: `src/Aurora.Flowboard.Domain/WorkItems/Comment.cs`, `src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs`
- Test: `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemTests.cs`

- [x] **Paso 1: Escribir los tests que fallan.**

  Al final de la clase anidada `AddComment`:

  ```csharp
  [Fact]
  public void Should_KeepMarkdownAndHtmlVerbatim_When_CommentAdded()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      Result result = workItem.AddComment(admin, WorkItemData.MarkdownWithHtml, WorkItemData.CreatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.Comments.Single().Content.Should().Be(WorkItemData.MarkdownWithHtml);
  }

  [Fact]
  public void Should_RemoveLeadingBlankLinesAndTrailingWhitespace_When_CommentAdded()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();

      // Act
      workItem.AddComment(admin, "\n\n    int total = 1;\n\nDone  \n", WorkItemData.CreatedOnUtc);

      // Assert
      workItem.Comments.Single().Content.Should().Be("    int total = 1;\n\nDone");
  }

  [Fact]
  public void Should_Fail_When_ContentExceedsMaxLength()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();
      string longContent = new('A', Comment.MaxContentLength + 1);

      // Act
      Result result = workItem.AddComment(admin, longContent, WorkItemData.CreatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeFalse();
      result.Error.Should().Be(WorkItemErrors.CommentContentTooLong);
      workItem.Comments.Should().BeEmpty();
      workItem.ChangeLogs.Should().NotContain(c => c.ChangeType == WorkItemChangeType.CommentAdded);
  }

  [Fact]
  public void Should_AddComment_When_LengthIsExactlyMax()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();
      string content = new('A', Comment.MaxContentLength);

      // Act
      Result result = workItem.AddComment(admin, content, WorkItemData.CreatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.Comments.Single().Content.Should().Be(content);
  }
  ```

  Al final de la clase anidada `UpdateComment`:

  ```csharp
  [Fact]
  public void Should_KeepMarkdownAndHtmlVerbatim_When_CommentUpdated()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();
      workItem.AddComment(admin, "Original content", WorkItemData.CreatedOnUtc);
      Guid commentId = workItem.Comments.Single().Id;

      // Act
      Result result = workItem.UpdateComment(commentId, admin, WorkItemData.MarkdownWithHtml, WorkItemData.UpdatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeTrue();
      workItem.Comments.Single().Content.Should().Be(WorkItemData.MarkdownWithHtml);
  }

  [Fact]
  public void Should_Fail_When_ContentExceedsMaxLength()
  {
      // Arrange
      var (workItem, _, admin) = WorkItemData.GetWorkItemWithContext();
      workItem.AddComment(admin, "Original content", WorkItemData.CreatedOnUtc);
      Guid commentId = workItem.Comments.Single().Id;
      string longContent = new('A', Comment.MaxContentLength + 1);

      // Act
      Result result = workItem.UpdateComment(commentId, admin, longContent, WorkItemData.UpdatedOnUtc);

      // Assert
      result.IsSuccessful.Should().BeFalse();
      result.Error.Should().Be(WorkItemErrors.CommentContentTooLong);
      workItem.Comments.Single().Content.Should().Be("Original content");
      workItem.ChangeLogs.Should().NotContain(c => c.ChangeType == WorkItemChangeType.CommentUpdated);
  }
  ```

- [x] **Paso 2: Verlos fallar.**

  ```bash
  dotnet build test/Aurora.Flowboard.Domain.UnitTests/Aurora.Flowboard.Domain.UnitTests.csproj
  ```

  Esperado: **error de compilación**, porque `WorkItemErrors.CommentContentTooLong` no existe. Stub para ver fallar las assertions: añadir en `WorkItemErrors.cs`, justo después de `CommentContentRequired`:

  ```csharp
  public static readonly BaseError CommentContentTooLong = BaseError.Validation(
      "WorkItem.CommentContentTooLong",
      $"Comment content cannot exceed {Comment.MaxContentLength} characters");
  ```

  Compilar de nuevo y ejecutar:

  ```bash
  dotnet build test/Aurora.Flowboard.Domain.UnitTests/Aurora.Flowboard.Domain.UnitTests.csproj
  ./test/Aurora.Flowboard.Domain.UnitTests/bin/Debug/net10.0/Aurora.Flowboard.Domain.UnitTests.exe -class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+AddComment" -class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+UpdateComment"
  ```

  Fallan por la assertion:
  - `Should_RemoveLeadingBlankLinesAndTrailingWhitespace_When_CommentAdded`: `Trim()` quita la indentación;
  - los dos `Should_Fail_When_ContentExceedsMaxLength`: el comentario se guarda.

  Los tests de texto sin cambios y de longitud máxima pasan, porque cubren comportamiento que ya existe. Si falla otro test, para.

- [x] **Paso 3: Implementar.** En `src/Aurora.Flowboard.Domain/WorkItems/Comment.cs`, sustituir `Create` y `UpdateContent` por:

  ```csharp
  internal static Result<Comment> Create(WorkItem workItem, User author, string content, DateTime createdOnUtc)
  {
      if (string.IsNullOrWhiteSpace(content))
      {
          return Result.Fail<Comment>(WorkItemErrors.CommentContentRequired);
      }

      if (content.Length > MaxContentLength)
      {
          return Result.Fail<Comment>(WorkItemErrors.CommentContentTooLong);
      }

      return new Comment(
          Guid.NewGuid(),
          workItem.Id,
          author.Id,
          RichText.Normalize(content)!,
          createdOnUtc);
  }

  internal Result UpdateContent(string content, DateTime updatedOnUtc)
  {
      if (string.IsNullOrWhiteSpace(content))
      {
          return Result.Fail(WorkItemErrors.CommentContentRequired);
      }

      if (content.Length > MaxContentLength)
      {
          return Result.Fail(WorkItemErrors.CommentContentTooLong);
      }

      Content = RichText.Normalize(content)!;
      UpdatedOnUtc = updatedOnUtc;

      return Result.Ok();
  }
  ```

  `RichText.Normalize` devuelve `string?` y solo devuelve `null` con una entrada `null`, cosa que la comprobación anterior descarta; por eso el `!`. Si el analizador rechaza el operador `!`, la alternativa mínima es `RichText.Normalize(content) ?? string.Empty`, anotada como desviación.

- [x] **Paso 4: Verlos pasar.** Repetir el build y el comando del paso 2: todos en verde. Después la clase `ViewerRole`, para confirmar que `Should_AddComment_When_AuthorIsViewer` y `Should_UpdateAndRemoveOwnComment_When_AuthorIsViewer` siguen en verde:

  ```bash
  ./test/Aurora.Flowboard.Domain.UnitTests/bin/Debug/net10.0/Aurora.Flowboard.Domain.UnitTests.exe -class "Aurora.Flowboard.Domain.UnitTests.WorkItems.WorkItemTests+ViewerRole"
  ```

- [x] **Paso 5: Commit.** `Normalize comment Markdown and enforce its length in the domain`, con `src/Aurora.Flowboard.Domain/WorkItems/Comment.cs`, `src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs`, `test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemTests.cs` y este plan.

### Tarea 4: Tests de Application sobre límites y permisos

**Skill:** `unit-testing`

**Ficheros:**
- Test: `test/Aurora.Flowboard.Application.UnitTests/WorkItems/CreateWorkItemValidatorTests.cs`, `UpdateWorkItemDescriptionValidatorTests.cs`, `AddWorkItemCommentValidatorTests.cs`, `UpdateWorkItemCommentValidatorTests.cs`, `UpdateWorkItemDescriptionHandlerTests.cs`, `UpdateWorkItemCommentHandlerTests.cs` (todos en esa carpeta)

Application no cambia código de producción: los validadores usan las constantes del dominio y los 403 ya existen. **Estos tests cubren comportamiento que ya existe y deben pasar a la primera.** Si alguno falla, para: el spec suponía un comportamiento que no está. No hay paso RED ni de implementación.

- [x] **Paso 1: Escribir los tests.**

  En los **cuatro** ficheros de validadores, añadir `using System.Globalization;` como primera línea, antes de `namespace`.

  `CreateWorkItemValidatorTests.cs`, al final de la clase:

  ```csharp
  [Fact]
  public void Should_Pass_When_DescriptionHasMaxLength()
  {
      string description = new('A', WorkItem.MaxDescriptionLength);
      CreateWorkItemCommand command = new(
          WorkItemCommandData.Title,
          description,
          WorkItemType.Story,
          Priority.Medium,
          Guid.NewGuid(),
          null,
          null);

      var result = _validator.Validate(command);

      result.IsValid.Should().BeTrue();
  }

  [Fact]
  public void Should_IncludeMaxLengthInMessage_When_DescriptionExceedsMaxLength()
  {
      string longDescription = new('A', WorkItem.MaxDescriptionLength + 1);
      CreateWorkItemCommand command = new(
          WorkItemCommandData.Title,
          longDescription,
          WorkItemType.Story,
          Priority.Medium,
          Guid.NewGuid(),
          null,
          null);

      var result = _validator.Validate(command);

      result.Errors.Should().ContainSingle()
          .Which.ErrorMessage.Should().Contain(WorkItem.MaxDescriptionLength.ToString(CultureInfo.InvariantCulture));
  }
  ```

  `UpdateWorkItemDescriptionValidatorTests.cs`, al final de la clase:

  ```csharp
  [Fact]
  public void Should_Pass_When_DescriptionHasMaxLength()
  {
      string description = new('A', WorkItem.MaxDescriptionLength);
      UpdateWorkItemDescriptionCommand command = new(Guid.NewGuid(), description);

      var result = _validator.Validate(command);

      result.IsValid.Should().BeTrue();
  }

  [Fact]
  public void Should_IncludeMaxLengthInMessage_When_DescriptionExceedsMaxLength()
  {
      string longDescription = new('A', WorkItem.MaxDescriptionLength + 1);
      UpdateWorkItemDescriptionCommand command = new(Guid.NewGuid(), longDescription);

      var result = _validator.Validate(command);

      result.Errors.Should().ContainSingle()
          .Which.ErrorMessage.Should().Contain(WorkItem.MaxDescriptionLength.ToString(CultureInfo.InvariantCulture));
  }
  ```

  `AddWorkItemCommentValidatorTests.cs`, al final de la clase:

  ```csharp
  [Fact]
  public void Should_Pass_When_ContentHasMaxLength()
  {
      string content = new('A', Comment.MaxContentLength);
      AddWorkItemCommentCommand command = new(Guid.NewGuid(), content);

      var result = _validator.Validate(command);

      result.IsValid.Should().BeTrue();
  }

  [Fact]
  public void Should_IncludeMaxLengthInMessage_When_ContentExceedsMaxLength()
  {
      string longContent = new('A', Comment.MaxContentLength + 1);
      AddWorkItemCommentCommand command = new(Guid.NewGuid(), longContent);

      var result = _validator.Validate(command);

      result.Errors.Should().ContainSingle()
          .Which.ErrorMessage.Should().Contain(Comment.MaxContentLength.ToString(CultureInfo.InvariantCulture));
  }
  ```

  `UpdateWorkItemCommentValidatorTests.cs`, al final de la clase:

  ```csharp
  [Fact]
  public void Should_Pass_When_ContentHasMaxLength()
  {
      string content = new('A', Comment.MaxContentLength);
      UpdateWorkItemCommentCommand command = new(Guid.NewGuid(), Guid.NewGuid(), content);

      var result = _validator.Validate(command);

      result.IsValid.Should().BeTrue();
  }

  [Fact]
  public void Should_IncludeMaxLengthInMessage_When_ContentExceedsMaxLength()
  {
      string longContent = new('A', Comment.MaxContentLength + 1);
      UpdateWorkItemCommentCommand command = new(Guid.NewGuid(), Guid.NewGuid(), longContent);

      var result = _validator.Validate(command);

      result.Errors.Should().ContainSingle()
          .Which.ErrorMessage.Should().Contain(Comment.MaxContentLength.ToString(CultureInfo.InvariantCulture));
  }
  ```

  `UpdateWorkItemDescriptionHandlerTests.cs`, al final de la clase (mismo patrón que `UpdateWorkItemTitleHandlerTests.Should_ReturnForbiddenAndNotPersist_When_UserIsViewer`):

  ```csharp
  [Fact]
  public async Task Should_ReturnForbiddenAndNotPersist_When_UserIsViewer()
  {
      // Arrange
      User admin = WorkItemCommandData.GetAdmin();
      WorkItem workItem = WorkItemCommandData.GetWorkItem(admin);
      User viewer = WorkItemCommandData.GetAssignee();
      workItem.Project.AddMember(viewer, ProjectRole.Viewer, admin, WorkItemCommandData.UtcNow);
      _userContext.UserId.Returns(viewer.Id);
      _dateTimeProvider.UtcNow.Returns(WorkItemCommandData.UtcNow);

      _dbContext.Seed(c => c.WorkItems, workItem);
      _dbContext.Seed(c => c.Users, viewer);

      UpdateWorkItemDescriptionCommand command = new(workItem.Id, NewDescription);

      // Act
      Result result = await _handler.Handle(command, CancellationToken.None);

      // Assert
      result.IsSuccessful.Should().BeFalse();
      result.Error.Should().Be(WorkItemErrors.ViewerCannotModify);
      result.Error.ErrorType.Should().Be(BaseErrorType.Forbidden);
      workItem.Description.Should().BeNull();
      await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
  }
  ```

  `UpdateWorkItemCommentHandlerTests.cs`, al final de la clase:

  ```csharp
  [Fact]
  public async Task Should_ReturnForbiddenAndNotPersist_When_UserIsNotCommentAuthor()
  {
      // Arrange
      User admin = WorkItemCommandData.GetAdmin();
      WorkItem workItem = WorkItemCommandData.GetWorkItemWithComment(admin, out Guid commentId);
      User otherMember = WorkItemCommandData.GetAssignee();
      workItem.Project.AddMember(otherMember, ProjectRole.Developer, admin, WorkItemCommandData.UtcNow);
      _userContext.UserId.Returns(otherMember.Id);
      _dateTimeProvider.UtcNow.Returns(WorkItemCommandData.UtcNow);

      _dbContext.Seed(c => c.WorkItems, workItem);
      _dbContext.Seed(c => c.Users, otherMember);

      UpdateWorkItemCommentCommand command = new(workItem.Id, commentId, WorkItemCommandData.UpdatedContent);

      // Act
      Result result = await _handler.Handle(command, CancellationToken.None);

      // Assert
      result.IsSuccessful.Should().BeFalse();
      result.Error.Should().Be(WorkItemErrors.CommentNotOwnedByUser);
      result.Error.ErrorType.Should().Be(BaseErrorType.Forbidden);
      workItem.Comments.Single().Content.Should().Be(WorkItemCommandData.Content);
      await _dbContext.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
  }
  ```

- [x] **Paso 2: Verlos pasar.**

  ```bash
  dotnet build test/Aurora.Flowboard.Application.UnitTests/Aurora.Flowboard.Application.UnitTests.csproj
  ./test/Aurora.Flowboard.Application.UnitTests/bin/Debug/net10.0/Aurora.Flowboard.Application.UnitTests.exe -class "Aurora.Flowboard.Application.UnitTests.WorkItems.CreateWorkItemValidatorTests" -class "Aurora.Flowboard.Application.UnitTests.WorkItems.UpdateWorkItemDescriptionValidatorTests" -class "Aurora.Flowboard.Application.UnitTests.WorkItems.AddWorkItemCommentValidatorTests" -class "Aurora.Flowboard.Application.UnitTests.WorkItems.UpdateWorkItemCommentValidatorTests" -class "Aurora.Flowboard.Application.UnitTests.WorkItems.UpdateWorkItemDescriptionHandlerTests" -class "Aurora.Flowboard.Application.UnitTests.WorkItems.UpdateWorkItemCommentHandlerTests"
  ```

  Todos en verde.

- [x] **Paso 3: Commit.** `Cover rich text limits and permissions in application tests`, con los seis ficheros de tests y este plan.

### Tarea 5: Reglas de texto enriquecido

**Skill:** — (documentación)

**Ficheros:**
- Modificar: `.claude/rules/work-items.md`, `.claude/rules/domain-model.md`

- [x] **Paso 1: `.claude/rules/work-items.md`.** Añadir al final del fichero:

  ```markdown
  ## Rich text fields (Markdown)

  `WorkItem.Description` and `Comment.Content` hold GitHub Flavored Markdown with embedded HTML (FLW-32, FLW-58). Decision record: `docs/architecture/adr/0002-rich-text-stored-raw.md`.

  - The API stores and returns the text as written. It never renders it, sanitizes it or validates it as Markdown. Whoever displays it renders it with hard line breaks and sanitizes the resulting HTML with an allowlist; that is the client's job, not the API's.
  - Normalize with `RichText.Normalize` (`Domain/Shared/`), never `Trim()`: it drops the leading blank lines and the trailing whitespace but keeps the indentation of the first line, which may be an indented code block. Check the length on the raw input, before normalizing.
  - The limits come from the constants: `WorkItem.MaxDescriptionLength` (20000; the description is only returned by `GET work-items/{code}`) and `Comment.MaxContentLength` (4000; comments are listed up to 100 per page, so weigh that before raising it). The domain and the validators both check them.
  - There is no format flag: pre-existing plain text is shown as Markdown too.
  - A new rich-text field follows the same rules.
  ```

- [x] **Paso 2: `.claude/rules/domain-model.md`.** En la sección "Enums live in their owning aggregate folder", sustituir la frase:

  ```markdown
  `Shared/` is only for truly cross-aggregate value objects (`Email`, `Color`).
  ```

  por:

  ```markdown
  `Shared/` is only for truly cross-aggregate value objects (`Email`, `Color`) and for `internal` stateless helpers used by several aggregates (`RichText`, see `work-items.md`). A public static class there must still be an `{X}Errors` catalog (`Errors_Should_BeStaticAndHaveErrorsSuffix`).
  ```

- [x] **Paso 3: Comprobar.** `grep -n "RichText" .claude/rules/work-items.md .claude/rules/domain-model.md` muestra las dos referencias nuevas.

- [x] **Paso 4: Commit.** `Document rich text fields in the work item and domain model rules`, con `.claude/rules/work-items.md`, `.claude/rules/domain-model.md` y este plan.

## Verificación final

- [ ] Agente `dotnet-test-runner` limpio: build de la solución y los tres ejecutables de tests, con sus recuentos.
- [ ] `dotnet ef migrations has-pending-model-changes --project src/Aurora.Flowboard.Infrastructure --startup-project src/Aurora.Flowboard.Api`, con el build al día: sin cambios pendientes.
- [ ] `arch-guard` y `code-reviewer` en paralelo, con:
  - los ficheros del mapa;
  - el spec;
  - lo que está fuera de alcance: renderizado y saneamiento en Public Web (ADR 0002), FLW-59, no ampliar el límite de los comentarios, no sanear en el servidor y no partir `WorkItemTests.cs`.
- [ ] **Verificación manual**, con la API levantada con `dotnet run --project "src/Aurora.Flowboard.AppHost"` y un token de un `Admin` del proyecto:
  1. `PATCH /api/v1/flowboard/work-items/{id}/description` con `{"description": "<20000 caracteres de Markdown con <b onclick=\"x\">a</b><script>alert(1)</script>>"}` → **202**. `GET /api/v1/flowboard/work-items/{code}` devuelve `description` idéntico al enviado (FLW-32 C1 y C2 en la API).
  2. El mismo `PATCH` con 20 001 caracteres → **400**, y el detalle del error dice `must be 20000 characters or fewer` (FLW-32 C5).
  3. Con el token de un miembro `Viewer`, `PATCH .../description` → **403** `WorkItem.ViewerCannotModify`; el `GET` muestra la descripción sin cambios (FLW-32 C4).
  4. `POST /api/v1/flowboard/work-items/{id}/comments` con 4001 caracteres → **400** con `4000` en el mensaje (FLW-58 C5). Como `Viewer`, con `{"content": "**Hola** `code`"}` → **201**; `GET .../comments` lo devuelve idéntico (FLW-58 C1).
  5. `PATCH` del comentario de otro usuario → **403** `WorkItem.CommentNotOwnedByUser` (FLW-58 C2).
  6. En `psql` contra la base de Aspire: `\d flowboard.work_items` muestra `description | character varying(20000)`, y `\d flowboard.comments` sigue mostrando `content | character varying(4000)`.
