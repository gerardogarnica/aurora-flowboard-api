# Markdown en la descripción y los comentarios de un work item — Diseño

**Fecha:** 2026-12-03
**Estado:** Implementado
**Tickets:** FLW-32, FLW-58
**Rama:** `feature/work-item-markdown` · **PR:** #72
**Plan:** `docs/features/2026-001-work-item-markdown/description-and-comment-markdown.plan.md`

## 1. Contexto y problema

Este spec cubre dos historias del feature `docs/features/2026-001-work-item-markdown/feature.md`:

- `docs/features/2026-001-work-item-markdown/FLW-32-description-markdown.story.md`: Markdown en la descripción;
- `docs/features/2026-001-work-item-markdown/FLW-58-comment-markdown.story.md`: Markdown en los comentarios.

Las dos comparten las mismas decisiones: formato, HTML incrustado, límite de longitud y texto antiguo.

Hoy la descripción y los comentarios son texto plano y la API los trata como un `string` sin interpretar:

- `WorkItem.MaxDescriptionLength = 4000` (`src/Aurora.Flowboard.Domain/WorkItems/WorkItem.cs:12`). La columna es `varchar(4000)` (`src/Aurora.Flowboard.Infrastructure/Configurations/WorkItemConfiguration.cs:26`).
- `Comment.MaxContentLength = 4000` (`src/Aurora.Flowboard.Domain/WorkItems/Comment.cs:7`), con columna `varchar(4000)` (`src/Aurora.Flowboard.Infrastructure/Configurations/CommentConfiguration.cs:21`).
  - `Comment` no comprueba esa longitud en el dominio: solo lo hacen los validadores y la columna.
- Las dos se guardan con `Trim()`:
  - descripción: `WorkItem.cs:198` en `Create` y `WorkItem.cs:290` en `UpdateDescription`;
  - comentarios: `Comment.cs:40` en `Create` y `Comment.cs:51` en `UpdateContent`.
  - En Markdown, `Trim()` rompe un bloque de código indentado en la primera línea, porque quita su indentación.
- `WorkItemErrors.DescriptionTooLong` lleva "4000" escrito a mano en el mensaje (`src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs:17`).
- La descripción solo se devuelve en el detalle, `GET work-items/{code}` (`WorkItemResponse`). Los comentarios se devuelven paginados en `GET work-items/{id:guid}/comments`, hasta 100 por página.
- No hay ninguna librería de Markdown ni de saneamiento de HTML en la solución, y `CLAUDE.md` prohíbe añadir frameworks nuevos.

## 2. Objetivo y criterios de éxito

Que la descripción y los comentarios acepten Markdown con HTML incrustado. La API los guarda y los devuelve sin alterar su contenido; el cliente web los renderiza y los sanea. Además, la descripción admite textos más largos.

Criterios de aceptación de **FLW-32** (descripción):

1. **Dado** un work item de un proyecto del que soy miembro con un rol distinto de `Viewer`, **cuando** guardo una descripción con Markdown (títulos, listas, negritas, bloques de código), **entonces** quien consulte el work item recibe el texto como lo escribí, y quien lo abra lo ve con su formato. Solo se quitan las líneas en blanco del principio y los espacios del final.
2. **Dado** una descripción con HTML incrustado, **cuando** otro miembro la abre, **entonces** el HTML se muestra como formato. Si contiene scripts o manejadores de eventos, estos no se ejecutan para quien la lee.
3. **Dado** un work item cuya descripción es texto plano escrito antes de este cambio, **cuando** alguien lo abre, **entonces** la descripción se ve igual que antes, con sus saltos de línea. La excepción son los fragmentos que ya tenían sintaxis Markdown o HTML, que ahora se muestran con formato.
4. **Dado** un miembro con rol `Viewer`, **cuando** intenta cambiar la descripción, **entonces** recibe un 403 y la descripción no cambia.
5. **Dado** una descripción que supera el límite máximo de longitud, **cuando** intento guardarla, **entonces** recibo un 400 que indica el límite y la descripción no cambia.

Criterios de aceptación de **FLW-58** (comentarios):

1. **Dado** un work item de un proyecto del que soy miembro, con cualquier rol, incluido `Viewer`, **cuando** publico un comentario con Markdown, **entonces** quien consulte los comentarios recibe el texto como lo escribí, y quien abra la conversación lo ve con su formato. Solo se quitan las líneas en blanco del principio y los espacios del final.
2. **Dado** un comentario mío, **cuando** lo edito y cambio su formato, **entonces** se muestra el nuevo contenido con formato. **Dado** un comentario de otro usuario, **cuando** intento editarlo, **entonces** recibo un 403 y el comentario no cambia.
3. **Dado** un comentario con HTML incrustado, **cuando** otro miembro lo abre, **entonces** el HTML se muestra como formato. Si contiene scripts o manejadores de eventos, estos no se ejecutan para quien lo lee.
4. **Dado** un comentario de texto plano escrito antes de este cambio, **cuando** alguien abre la conversación, **entonces** el comentario se ve igual que antes, con sus saltos de línea. La excepción son los fragmentos que ya tenían sintaxis Markdown o HTML, que ahora se muestran con formato.
5. **Dado** un comentario que supera el límite máximo de longitud, **cuando** intento publicarlo o guardarlo, **entonces** recibo un 400 que indica el límite y no se guarda.

Criterios técnicos:

- `WorkItem.MaxDescriptionLength` vale `20000` y `flowboard.work_items.description` es `character varying(20000)`. `Comment.MaxContentLength` sigue en `4000`.
- Un texto con Markdown y HTML (`<b>`, `<script>`, atributos `on*`) se guarda y se devuelve sin cambios, salvo por la normalización de la sección 6.
- `dotnet ef migrations has-pending-model-changes` no detecta cambios pendientes tras la migración.

## 3. Alcance

**Dentro:**
- Normalización de la descripción y del contenido de los comentarios con `RichText.Normalize` en lugar de `Trim()`.
- Límite de la descripción: de 4000 a 20 000 caracteres, con su migración.
- Comprobación de la longitud de los comentarios en el dominio, con el error `WorkItemErrors.CommentContentTooLong`.
- El mensaje de `WorkItemErrors.DescriptionTooLong` se construye a partir de la constante.
- Las reglas `.claude/rules/work-items.md` y `.claude/rules/domain-model.md`.
- Ya hechos junto con este spec:
  - el ADR 0002 (`docs/architecture/adr/0002-rich-text-stored-raw.md`) y su entrada en `docs/README.md`;
  - el ajuste del criterio 1 y del criterio de texto antiguo (3 en FLW-32, 4 en FLW-58) en las dos historias, como en la sección 2.

**Fuera de alcance:**
- Renderizar el Markdown, sanearlo con una lista blanca y mostrar los saltos de línea duros. Lo hace el cliente web (Public Web), con el contrato de `docs/architecture/adr/0002-rich-text-stored-raw.md`. Este repo no lo verifica.
- Vista previa antes de guardar: **FLW-59** (`docs/features/2026-001-work-item-markdown/FLW-59-markdown-preview.story.md`). Es solo de Public Web y no necesita la API.
- Menciones de usuarios en comentarios (§5.9 del PRD): otro feature.
- Ampliar el límite de los comentarios: no se hará ahora (supuesto 8).
- Saneamiento de HTML en el servidor: no se hará (enfoque C y ADR 0002).
- Markdown en otros campos (título, descripción de proyecto o milestone, descripción de time entry): no se hará en este feature.

## 4. Supuestos y decisiones

| # | Supuesto o decisión | Motivo |
|---|---|---|
| 1 | El spec cubre FLW-32 y FLW-58. FLW-59 tiene su propio cambio en Public Web y su `**Spec:**` es "No aplica (Public Web)". | Las dos historias de la API comparten todas las decisiones. La vista previa renderiza en el cliente con el mismo componente que usa al leer. |
| 2 | La API trata el contenido como texto opaco: no lo renderiza a HTML, no lo sanea y no lo valida como Markdown. | Lo guardado es lo devuelto, y así el criterio 1 se cumple de forma literal. |
| 3 | La protección frente a HTML malicioso la cumple el cliente web al renderizar, saneando con una lista blanca. La lista mínima está en el ADR 0002: sin `<script>`, `<iframe>`, `<style>`, `<object>` ni `<embed>`, sin atributos `on*` y sin URLs `javascript:`. El contrato "Markdown + HTML no confiable" se documenta en el ADR 0002 y en `.claude/rules/work-items.md`, no en OpenAPI. | El XSS ocurre al renderizar, así que la defensa va ahí. Ningún endpoint del repo usa `WithDescription` ni `WithSummary`. |
| 4 | No se añade ninguna librería (ni Markdig ni HtmlSanitizer). | Regla del repo: no añadir frameworks. |
| 5 | El dialecto de referencia es GitHub Flavored Markdown (tablas, listas de tareas, tachado, autolinks) con HTML incrustado. La API no lo impone. | Es el estándar que conocen los usuarios. Es un contrato para el renderizado. |
| 6 | No hay marca de formato: toda descripción y todo comentario, antiguo o nuevo, se muestra como Markdown. No se añaden columnas ni cambia el contrato de la API. | Decisión del usuario: evita una columna y un caso especial en el cliente. |
| 7 | El cliente web renderiza con saltos de línea duros (`breaks`, como GitHub), y el criterio de texto antiguo se ajusta a "se ve igual salvo los fragmentos que ya tenían sintaxis Markdown o HTML". | Sin marca de formato, los saltos duros mantienen el aspecto del texto plano antiguo. El caso de `<…>`, `*` o `#` en texto antiguo se acepta. |
| 8 | La descripción pasa a `varchar(20000)` y `WorkItem.MaxDescriptionLength = 20000` es la única fuente del límite para el dominio, el validador y EF. Los comentarios siguen en `varchar(4000)`. | La descripción solo se devuelve en el detalle; los comentarios se listan hasta 100 por página. Se descartó `text` porque la base de datos dejaría de comprobar el límite y rompería la convención de `HasMaxLength(Entidad.MaxX)`. |
| 9 | `RichText.Normalize` sustituye a `Trim()` en la descripción y los comentarios: quita las líneas en blanco del principio y los espacios del final, y conserva la indentación de la primera línea con contenido. | En Markdown, la indentación inicial puede ser un bloque de código. |
| 10 | Una descripción solo con espacios se guarda como `""`. Un comentario solo con espacios sigue rechazándose con `CommentContentRequired`. | Es el comportamiento actual. |
| 11 | El 400 por longitud lo da el validador, con el mensaje por defecto de FluentValidation, que ya indica el límite. El error de dominio es la segunda defensa. | No hace falta un mensaje propio. |
| 12 | `RichText` es un `internal static class` en `src/Aurora.Flowboard.Domain/Shared/`, y `.claude/rules/domain-model.md` pasa a admitir en `Shared/` helpers `internal` sin estado. | Decisión del usuario: es una regla de texto que no pertenece a un agregado concreto. |
| 13 | `Comment` comprueba su longitud en el dominio con el nuevo `WorkItemErrors.CommentContentTooLong` (400). | Decisión del usuario: igualar `Comment` con `WorkItem.Description`, que ya lo hace. |
| 14 | Hay una sola migración EF autoaplicada, `IncreaseWorkItemDescriptionLength`, que solo cambia el tipo de la columna. | Ampliar un `varchar` no reescribe la tabla. No hay datos que transformar. |
| 15 | El historial de cambios no cambia: `DescriptionUpdated` y `CommentUpdated` no guardan el contenido. | El límite nuevo no les afecta. |
| 16 | La decisión de guardar el texto tal cual y sanear al renderizar se registra como ADR 0002. | Vale para cualquier campo con texto enriquecido en el futuro. |

## 5. Enfoques considerados

| Enfoque | Ventajas | Inconvenientes |
|---|---|---|
| **A (elegido). Cambio mínimo sobre los campos actuales:** `string` + helper `RichText` + constantes | Toca lo mínimo. No cambia el mapping, el contrato de la API ni las proyecciones de consulta. Sigue el patrón actual de las entidades. | La regla "texto enriquecido" no tiene un tipo propio: un campo nuevo tendrá que acordarse de usar el helper. |
| B. Value object `RichText : IValueObject` | La regla queda en un único sitio y la reutiliza cualquier campo futuro. | Un VO de una columna obliga a `OwnsOne` (`domain-model.md`). Cambia las proyecciones de `GetWorkItemByCode` y del listado de comentarios y complica los tests. Por YAGNI no compensa con dos campos. |
| C. A + saneador de HTML propio en el servidor | Protege también a clientes que no saneen. | Un saneador hecho con regex o un parser mínimo es una fuente conocida de evasiones (XSS por mutación, codificaciones). Altera el contenido (contradice el supuesto 2), y una librería contradice el supuesto 4. |

Se eligió A porque cumple todos los criterios con el menor cambio. La decisión transversal (que el cliente sanee) queda en el ADR 0002. Si un tercer campo admite Markdown, ese será el momento de valorar B.

## 6. Diseño

### Domain

**`RichText`** (`src/Aurora.Flowboard.Domain/Shared/RichText.cs`, nuevo)
- `internal static class RichText`, namespace `Aurora.Flowboard.Domain.Shared`. Al ser `internal`, no le afecta la regla de arquitectura `Errors_Should_BeStaticAndHaveErrorsSuffix`, que solo revisa los tipos públicos.
- `public static string? Normalize(string? text)`:
  - `null` → `null`;
  - quita las líneas iniciales formadas solo por espacios en blanco, con su salto de línea (`\n` o `\r\n`);
  - conserva tal cual la primera línea con contenido, con su indentación;
  - quita los espacios en blanco del final (`TrimEnd()`);
  - no toca nada más: ni saltos de línea interiores, ni caracteres, ni `\r\n`;
  - un texto solo con espacios en blanco devuelve `""`.
- Ejemplos:
  - `"\n\n    code\n# T  \n\n"` → `"    code\n# T"`;
  - `"  abc  "` → `"  abc"`.

**`WorkItem`** (`src/Aurora.Flowboard.Domain/WorkItems/WorkItem.cs`)
- `MaxDescriptionLength`: `4000` → `20000`.
- En `Create` y `UpdateDescription`, `description?.Trim()` pasa a `RichText.Normalize(description)`.
- La comprobación `description?.Length > MaxDescriptionLength` sigue sobre el texto recibido, antes de normalizar, igual que el validador.
- `UpdateDescription` sigue sin hacer nada si el texto normalizado es igual al actual (sin `UpdatedOnUtc` ni entrada en el historial).

**`Comment`** (`src/Aurora.Flowboard.Domain/WorkItems/Comment.cs`)
- `MaxContentLength` sigue en `4000`.
- `Create` y `UpdateContent` hacen las comprobaciones en este orden:
  1. `string.IsNullOrWhiteSpace(content)` → `WorkItemErrors.CommentContentRequired`;
  2. `content.Length > MaxContentLength` → `WorkItemErrors.CommentContentTooLong`;
  3. `RichText.Normalize(content)`.
- `WorkItem.AddComment` y `WorkItem.UpdateComment` ya propagan el `Result` fallido sin guardar el comentario ni escribir en el historial.

**`WorkItemErrors`** (`src/Aurora.Flowboard.Domain/WorkItems/WorkItemErrors.cs`)
- `DescriptionTooLong`: mismo código, con el mensaje `$"Work item description cannot exceed {WorkItem.MaxDescriptionLength} characters"`.
- Nuevo `CommentContentTooLong = BaseError.Validation("WorkItem.CommentContentTooLong", $"Comment content cannot exceed {Comment.MaxContentLength} characters")`, junto a `CommentContentRequired`.

Sin cambios: eventos de dominio, `WorkItemChangeType`, `EnsureCanBeModifiedBy` (`Viewer` → `ViewerCannotModify`), `EnsureCanParticipate` (un `Viewer` comenta) y `CommentNotOwnedByUser`.

### Application

No cambia código de producción. Los validadores ya usan las constantes del dominio:
- `WorkItems/Create/CreateWorkItemValidator` y `WorkItems/UpdateDescription/UpdateWorkItemDescriptionValidator`: `MaximumLength(WorkItem.MaxDescriptionLength)` cuando `Description` no es `null`. Pasan a admitir 20 000 sin tocar el fichero.
- `WorkItems/AddComment/AddWorkItemCommentValidator` y `WorkItems/UpdateComment/UpdateWorkItemCommentValidator`: `NotEmpty().MaximumLength(Comment.MaxContentLength)`, sin cambios.

Los handlers (`UpdateWorkItemDescriptionHandler`, `AddWorkItemCommentHandler`, `UpdateWorkItemCommentHandler`, sobre `WorkItemFieldUpdateHandler`) no cambian, porque la normalización y la longitud se resuelven en el agregado. Tampoco cambian las consultas (`GetWorkItemByCode` y el listado de comentarios): proyectan el `string` guardado.

### Infrastructure

No cambia código a mano. `WorkItemConfiguration` ya usa `HasMaxLength(WorkItem.MaxDescriptionLength)`, así que cambiar la constante cambia el modelo. `CommentConfiguration` sigue con `HasMaxLength(Comment.MaxContentLength)`. La migración está en la sección 8.

### API

Los endpoints no cambian ni su contrato ni sus códigos de respuesta:
- `CreateWorkItem`;
- `UpdateWorkItemDescription` (`PATCH work-items/{id:guid}/description`);
- `AddWorkItemComment`;
- `UpdateWorkItemComment`;
- `GetWorkItemByCode`;
- `GetWorkItemComments`.

Un cuerpo de 20 000 caracteres está muy por debajo del límite por defecto de Kestrel (unos 30 MB).

### Documentación

- **`docs/architecture/adr/0002-rich-text-stored-raw.md`** (escrito con este spec): la API guarda y devuelve el texto enriquecido sin tocarlo; el cliente lo sanea al renderizar. Al fusionar se pasa a `Implementado` con el resto de documentos.
- **`.claude/rules/work-items.md`**: nueva sección "Texto enriquecido" que recoge:
  - qué campos admiten Markdown (`WorkItem.Description`, `Comment.Content`);
  - que pasan por `RichText.Normalize`, nunca por `Trim()`;
  - que la API no renderiza ni sanea;
  - que los límites salen de las constantes;
  - el enlace al ADR.
- **`.claude/rules/domain-model.md`**: `Shared/` admite también helpers `internal` sin estado que usan varios agregados (`RichText`). Los enums siguen prohibidos ahí.

## 7. Errores y códigos HTTP

| Caso | Error | HTTP |
|---|---|---|
| Descripción de más de 20 000 caracteres (validador) | `MaximumLengthValidator`, con el mensaje de FluentValidation que incluye el límite | 400 |
| Descripción demasiado larga que llega al dominio sin pasar por el validador | `WorkItem.DescriptionTooLong` | 400 |
| Comentario de más de 4000 caracteres (validador) | `MaximumLengthValidator` | 400 |
| Comentario demasiado largo que llega al dominio | `WorkItem.CommentContentTooLong` (nuevo) | 400 |
| Comentario vacío o solo con espacios | `NotEmptyValidator` / `WorkItem.CommentContentRequired` | 400 |
| Un `Viewer` cambia la descripción | `WorkItem.ViewerCannotModify` | 403 |
| Editar el comentario de otro usuario | `WorkItem.CommentNotOwnedByUser` | 403 |
| Dos ediciones concurrentes del mismo work item | `Persistence.ConcurrencyConflict` (sin cambios) | 409 |

## 8. Datos y migraciones

- Migración **`IncreaseWorkItemDescriptionLength`**, generada con `dotnet ef migrations add IncreaseWorkItemDescriptionLength --project src/Aurora.Flowboard.Infrastructure --startup-project src/Aurora.Flowboard.Api` y aplicada al arrancar.
- **`Up`:** un `AlterColumn` de `flowboard.work_items.description` de `character varying(4000)` a `character varying(20000)`.
  - En PostgreSQL ampliar un `varchar` no reescribe la tabla ni reconstruye índices (la columna no tiene índices).
  - Solo toma un bloqueo `ACCESS EXCLUSIVE` breve.
- **Datos existentes:** no se transforman. El texto plano antiguo se queda como está y se muestra como Markdown (supuesto 7).
- **`Down`:** vuelve a `character varying(4000)`. Si alguna descripción ya pasa de 4000 caracteres, PostgreSQL rechaza el cambio (*value too long*) y la migración falla sin perder datos. No se trunca nada en silencio.
- `comments` no cambia.

## 9. Tests

**Domain** (`test/Aurora.Flowboard.Domain.UnitTests/WorkItems/WorkItemTests.cs`)

*Tests que existen y se reescriben*, porque el nuevo recorte conserva la indentación inicial:

| Hoy | Pasa a ser |
|---|---|
| `Should_TrimTitleAndDescription_When_Created` | `Should_TrimTitleAndNormalizeDescription_When_Created` |
| `Should_TrimDescription_When_Updated` | `Should_NormalizeDescription_When_Updated` |
| `Should_BeNoOp_When_DescriptionOnlyDiffersBySurroundingWhitespace` | `Should_BeNoOp_When_DescriptionOnlyDiffersByTrailingWhitespace` (`"abc\n\n  "` frente a `"abc"`) |

*Descripción, tests nuevos:*

| Test | Criterio |
|---|---|
| `Should_KeepMarkdownAndHtmlVerbatim_When_DescriptionUpdated`: títulos, listas, bloque de código, tabla, `<b>`, `<script>`, `onclick` | FLW-32 C1 y C2 |
| `Should_KeepFirstLineIndentation_When_DescriptionUpdated` | FLW-32 C1 |
| `Should_RemoveLeadingBlankLinesAndTrailingWhitespace_When_DescriptionUpdated` | FLW-32 C1 |
| `Should_StoreEmptyDescription_When_OnlyWhitespaceIsProvided` | Supuesto 10 |
| `Should_UpdateDescription_When_LengthIsExactlyMax` (20 000) | FLW-32 C5 |
| `Should_IncludeMaxLengthInMessage_When_DescriptionTooLong` | FLW-32 C5 |

*Descripción, tests que ya existen y siguen valiendo:*
- `Should_Fail_When_DescriptionExceedsMaxLength`, en Create y en Update (FLW-32 C5);
- `Should_FailUpdateDescription_When_ChangedByIsViewer` (FLW-32 C4).

*Comentarios, tests nuevos:*

| Test | Criterio |
|---|---|
| `Should_KeepMarkdownAndHtmlVerbatim_When_CommentAdded` | FLW-58 C1 y C3 |
| `Should_KeepMarkdownAndHtmlVerbatim_When_CommentUpdated` | FLW-58 C2 |
| `Should_RemoveLeadingBlankLinesAndTrailingWhitespace_When_CommentAdded` | FLW-58 C1 |
| `AddComment.Should_Fail_When_ContentExceedsMaxLength`: `CommentContentTooLong`, sin comentario ni entrada en el historial | FLW-58 C5 |
| `UpdateComment.Should_Fail_When_ContentExceedsMaxLength`: `CommentContentTooLong`, sin cambio de contenido ni entrada en el historial | FLW-58 C5 |
| `Should_AddComment_When_LengthIsExactlyMax` (4000) | FLW-58 C5 |

*Comentarios, tests que ya existen y siguen valiendo:*
- `Should_Fail_When_UserIsNotCommentAuthor` (FLW-58 C2);
- `Should_AddComment_When_AuthorIsViewer` y `Should_UpdateAndRemoveOwnComment_When_AuthorIsViewer` (FLW-58 C1).

**Application** (`test/Aurora.Flowboard.Application.UnitTests/WorkItems/`)

*Validadores* (`CreateWorkItemValidatorTests`, `UpdateWorkItemDescriptionValidatorTests`, `AddWorkItemCommentValidatorTests`, `UpdateWorkItemCommentValidatorTests`):
- se añaden `Should_Pass_When_{Field}HasMaxLength` y `Should_IncludeMaxLengthInMessage_When_{Field}ExceedsMaxLength` (FLW-32 C5, FLW-58 C5);
- los tests "+1" que ya existen usan la constante y siguen valiendo.

*Handlers:*
- `UpdateWorkItemDescriptionHandlerTests`: `Should_ReturnForbiddenAndNotPersist_When_UserIsViewer`, con el mismo patrón que `UpdateWorkItemTitleHandlerTests` (FLW-32 C4);
- `UpdateWorkItemCommentHandlerTests`: `Should_ReturnForbiddenAndNotPersist_When_UserIsNotCommentAuthor` (FLW-58 C2).

**Architecture:** la suite completa, sin tests nuevos. No hay tipos públicos nuevos y `RichText` es `internal`.

**EF:** `dotnet ef migrations has-pending-model-changes --project src/Aurora.Flowboard.Infrastructure --startup-project src/Aurora.Flowboard.Api` sin cambios pendientes tras la migración.

**Verificación manual** (la capa Api no tiene proyecto de tests), con la API levantada con `dotnet run --project "src/Aurora.Flowboard.AppHost"`:
1. `PATCH work-items/{id}/description` con 20 000 caracteres de Markdown y HTML (`<script>` incluido) → 202. `GET work-items/{code}` devuelve el texto idéntico (FLW-32 C1 y C2 en la API).
2. Con 20 001 caracteres → 400, y el mensaje indica 20000 (FLW-32 C5).
3. Como `Viewer` → 403, y la descripción no cambia (FLW-32 C4).
4. `POST work-items/{id}/comments` con 4001 caracteres → 400 con el límite (FLW-58 C5). Como `Viewer`, con 100 caracteres de Markdown → 201 (FLW-58 C1).
5. `PATCH` del comentario de otro usuario → 403 (FLW-58 C2).
6. En `psql`, `\d flowboard.work_items` muestra `description character varying(20000)`.

**Fuera de los tests de este repo:**
- la parte visual de los criterios: "lo ve con su formato", que los scripts no se ejecuten y que el texto antiguo se vea igual (FLW-32 C1–C3, FLW-58 C1–C4);
- la cumple y la verifica Public Web con el contrato del ADR 0002.

## 10. Riesgos y preguntas abiertas

- **Clientes que no saneen.** Cualquier cliente que muestre la descripción o los comentarios como HTML sin sanear queda expuesto a XSS almacenado. Hoy el único es Public Web. El ADR 0002 lo deja como requisito para cualquier cliente nuevo (integraciones, correos, exportaciones).
- **Texto antiguo con sintaxis Markdown o HTML.** Se mostrará con formato, y un `<algo>` que el saneamiento elimine dejará de verse. Se acepta y queda recogido en el criterio de texto antiguo de cada historia.
- **Work items ya registrados en Flowboard.** FLW-32 y FLW-58 tienen en Flowboard el texto original de sus criterios. Conviene actualizar su descripción con los criterios ajustados de la sección 2.
- **`Down` de la migración.** No se puede revertir si ya hay descripciones de más de 4000 caracteres (sección 8). Es intencionado.
