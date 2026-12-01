---
name: spec
description: Crea un spec de diseño con preguntas guiadas. Explora el código, redacta un borrador con supuestos numerados, refina solo los que el usuario elija, compara enfoques y escribe <tema>.design.md en la carpeta del feature (docs/features/...) o design.md en la del cambio (docs/changes/...), con la plantilla del repo. Úsala cuando el usuario pida un spec, una especificación o un diseño, traiga una historia de usuario o un ticket que definir, o cuando review-fix clasifique un punto como arquitectónico.
argument-hint: <historia de usuario, ticket o punto de la revisión>
---

# Spec con preguntas guiadas

Encargo: **$ARGUMENTS**

Habla con el usuario en español. Sigue `.claude/rules/documentation.md` (estructura, encabezado, estados, idioma).

**No escribas código de producción** mientras uses esta skill. Termina con un spec aprobado; la implementación empieza después del plan.

## 1. Contexto

- Lee lo que trae el encargo y lo que lo rodea:
  - el PRD (`docs/product/`);
  - specs relacionadas (`docs/features/*/*.design.md`, `docs/changes/*/design.md` y el histórico de `docs/specs/`);
  - el código afectado y las rules de `.claude/rules/` de esas áreas.
- **Si el encargo es una historia** (`docs/features/.../*.story.md` o `docs/changes/.../story.md`): léela, y también su feature si tiene uno.
  - Su "Como… quiero… para…" responde la pregunta de propósito: no la repitas.
  - Sus criterios de aceptación son los criterios de éxito del spec.
  - Su `**Tickets:**` pasa al encabezado del spec.
  - Si otras historias del mismo feature comparten las mismas decisiones de diseño, propón cubrirlas en el mismo spec; si el usuario acepta, sus criterios y tickets se suman.
- Si el **propósito** no está claro (para quién es, qué problema resuelve, cómo se sabe que está bien), haz primero una sola pregunta sobre eso. No propongas soluciones sin saberlo.
- Si el encargo mezcla varios subsistemas independientes, dilo y propón dividirlo; haz el spec del primero.
- **Si te invoca `review-fix`**, el encargo ya está verificado y clasificado como arquitectónico: no repitas su resumen ni la pregunta de propósito, salta el paso 2 y empieza en el paso 3. Usa la rama del encargo en el encabezado y los IDs de la revisión en `**Tickets:**`.

## 2. Clasificación

Dila en voz alta para que el usuario pueda corregirla:

- **Acotado:** cambia un flujo que ya existe (un handler, una entidad, un endpoint). No lleva spec: presenta un diseño corto en el chat y espera la aprobación. Si viene de una historia, el diseño corto dice cómo se cumple cada criterio de aceptación, y al aprobarse pones `**Spec:** No aplica (acotado)` en la historia. Con la aprobación, esta skill termina y la implementación sigue con las skills del repo (`domain-entity`, `create-feature`, `unit-testing`) y el flujo de `CLAUDE.md`.
- **Arquitectónico:** feature nueva, varios agregados, un patrón nuevo o una migración compleja. Sigue con el paso 3.
- Si dudas, elige arquitectónico.

## 3. Borrador y supuestos

Presenta en el chat un borrador corto (objetivo, alcance, diseño a grandes rasgos) y, debajo, **todos** los supuestos numerados que no dice el encargo:

```
## Supuestos
1. [Funcional]  Un Viewer no puede ...
2. [Técnico]    El estado se guarda como string (HasConversion<string>) ...
3. [Alcance]    La notificación por email queda fuera (FLW-xx) ...
```

- Cada supuesto es concreto y verificable. Nada de "comportamiento estándar".
- Incluye supuestos funcionales, técnicos (capas, datos, errores y códigos HTTP, migración) y de alcance.
- Termina con: "¿Cuáles quieres cambiar? Responde con los números (p. ej. "2, 5") o "ninguno"."

## 4. Refinamiento

- Pregunta **solo** por los números elegidos, **de uno en uno**, con `AskUserQuestion`:
  - de 2 a 4 opciones concretas, una frase cada una;
  - la recomendada primero, con "(Recomendado)";
  - al menos una opción que sea el estándar de la industria;
  - la respuesta libre ya la añade la herramienta.
- Tras cada respuesta, confírmala en una línea y sigue; no vuelvas a mostrar todo el borrador.
- No añadas supuestos nuevos a mitad del refinamiento. Si una respuesta destapa algo bloqueante, dilo explícitamente y pregúntalo como un punto más.
- Al terminar, muestra la lista de supuestos actualizada y pregunta si queda alguno por revisar.

## 5. Enfoques

- Propón 2 o 3 enfoques con ventajas e inconvenientes. Empieza por el recomendado y explica por qué.
- Aplica YAGNI: quita de cada enfoque lo que el objetivo no necesita.
- Espera a que el usuario elija.

## 6. Diseño por secciones

- Antes de diseñar las capas, lee las skills que se usarán al implementar, para que el diseño ya siga sus convenciones (no las ejecutes: aquí no se escribe código):
  - `.claude/skills/domain-entity/SKILL.md` y sus referencias `aggregate-root.md`, `errors-and-events.md` y `ef-configuration.md` (la tabla "Persistence consequences" decide el mapping y la sección 8 del spec);
  - `.claude/skills/create-feature/SKILL.md` y sus referencias `command-slice.md`, `query-slice.md` y `endpoint.md` (comando o consulta, nombres, carpeta por caso de uso, endpoint).
  - Usa en el spec sus nombres exactos: `{Verb}{Entity}Command`, `{Verb}{Entity}Handler`, `{Entity}Errors.{Code}`, `Endpoints/{Feature}/{UseCase}.cs`.
- Presenta el diseño en el orden de la plantilla: capas (Domain, Application, Infrastructure, API), errores y códigos HTTP, datos y migraciones, tests.
- Ajusta la extensión a la complejidad: unas frases si es directo, hasta 200–300 palabras si tiene matices.
- Pregunta tras cada sección si va bien. Vuelve atrás si algo no encaja.

## 7. Escritura

- Crea el spec a partir de `docs/templates/spec.md`, en la carpeta que le toca:
  - **historia de un feature:** `<tema>.design.md` en la carpeta del feature (`docs/features/YYYY-###-<feature>/`);
  - **historia suelta:** `design.md` en la carpeta de su historia (`docs/changes/YYYY-MM-DD-<tema>/`);
  - **sin historia** (`review-fix`, cambio técnico): crea `docs/changes/YYYY-MM-DD-<tema>/` y, dentro, `design.md`.
- En el fichero:
  - `<tema>` en kebab-case inglés, igual que la rama;
  - `**Estado:** Borrador` y el resto del encabezado completo;
  - los supuestos finales van a la sección 4 y los enfoques a la sección 5;
  - las secciones que no apliquen se quedan con una línea de motivo.
- `docs/README.md`:
  - si está en un feature, no cambia: el feature ya tiene su fila;
  - si es una carpeta de `changes/` nueva, añade su fila en la tabla "Cambios sin feature", con `Borrador` y los tickets del spec.
- Si viene de historias:
  - enlázalas en la sección 1 y copia sus criterios de aceptación a la sección 2;
  - pon la ruta del spec en el `**Spec:**` de cada historia.

## 8. Autorrevisión

Revisa el fichero y corrige sin preguntar:

1. **Marcadores:** ningún "TBD", "TODO", sección vacía ni requisito vago.
2. **Coherencia:** las secciones no se contradicen y el diseño cumple el objetivo.
3. **Supuestos:** cada respuesta del paso 4 está reflejada.
4. **Alcance:** lo excluido indica dónde se cubrirá; el spec cabe en un solo plan (si no, propone dividirlo).
5. **Ambigüedad:** ningún requisito admite dos lecturas; si alguno sí, elige una y escríbela.
6. **Convenciones:** el diseño no contradice `domain-entity` ni `create-feature` (nombres, visibilidad, errores como `Result`, mapping, comando frente a consulta).
7. **Trazabilidad:** si viene de una historia, cada criterio de aceptación tiene respuesta en el diseño (secciones 6 y 7) y al menos un test en la sección 9. Si algún criterio no se cumple, dilo: o cambia el diseño o cambia la historia, con el visto bueno del usuario.
8. **ADR:** si alguna decisión trasciende esta feature (un patrón transversal, una librería nueva, una convención que afecta a otros agregados), propón al usuario registrarla como ADR en `docs/architecture/adr/` con `docs/templates/adr.md`, enlazado desde el spec.

## 9. Revisión del usuario

- Pide al usuario que revise el fichero. Si pide cambios, aplícalos y repite el paso 8.
- Con su aprobación, cambia el encabezado a `**Estado:** Aprobado` (y, si está en `changes/`, la columna "Estado" de su fila en `docs/README.md`).
- No hagas commit salvo que te lo pida.
- Siguiente paso, **automático**: en cuanto el usuario apruebe el spec, invoca la skill `write-plan` con la ruta del spec, sin preguntar. Escribir el plan no toca código, y la siguiente aprobación del usuario es la del plan. `write-plan` lo guarda junto al spec, en la misma carpeta, y lo enlaza desde el encabezado del spec (`**Plan:**`).
