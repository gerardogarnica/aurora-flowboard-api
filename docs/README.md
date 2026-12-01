# Documentación de Aurora Flowboard

Las convenciones completas (nombres, encabezado, estados, idioma) están en `.claude/rules/documentation.md`. Las plantillas están en `templates/`.

## Estructura

| Carpeta | Contenido |
|---|---|
| `product/` | Requisitos de producto |
| `features/YYYY-###-<tema>/` | Una carpeta por feature con toda su cadena: `feature.md`, `FLW-NN-<tema>.story.md`, `<tema>.design.md`, `<tema>.plan.md` |
| `changes/YYYY-MM-DD-<tema>/` | Una carpeta por trabajo sin feature (historia suelta, `review-fix`, cambio técnico): `story.md`, `design.md`, `plan.md` |
| `architecture/` | Referencias de arquitectura y ADRs (`adr/NNNN-<tema>.md`) |
| `specs/`, `plans/` | Histórico congelado: specs y planes anteriores a las carpetas por feature |
| `reviews/` | Revisiones, análisis de gaps y planes de remediación |
| `templates/` | Plantillas de feature, historia, spec, plan y ADR |

Los documentos nuevos se escriben en español; código, rutas e identificadores van en inglés.

La cadena es `feature → historia → spec → plan`. Cada eslabón es opcional según el tamaño: un bug o un cambio acotado no necesita feature, y una historia acotada no necesita spec.

## Índice

### Producto
- [Flowboard — Product Requirements Document](product/flowboard-prd.md)

### Arquitectura
- [.NET Clean Architecture — plantilla de arranque](architecture/clean-architecture-template.md)
- ADRs:
  - [0001 — Concurrencia optimista con `xmin`, SSI y traducción en el pipeline](architecture/adr/0001-optimistic-concurrency.md)

### Features

Una fila por carpeta de feature. Sus historias, spec y plan están dentro de la carpeta y `feature.md` lista las historias.

| Nº | Tema | Estado | Milestone | Tickets | Feature |
|---|---|---|---|---|---|
| 2026-001 | Formato enriquecido en work items | Aprobado | Formato enriquecido en work items | FLW-32, FLW-58, FLW-59 | [feature](features/2026-001-work-item-markdown/feature.md) |

### Cambios sin feature

Una fila por carpeta de `changes/`.

| Fecha | Tema | Estado | Tickets | Carpeta |
|---|---|---|---|---|

### Specs y planes (histórico)

Anteriores a las carpetas por feature. No se añaden documentos aquí.

| Fecha | Tema | Estado | Spec | Plan |
|---|---|---|---|---|
| 2026-08-22 | Actualización por campo de work items | Implementado | [spec](specs/2026-08-22-work-item-field-updates-design.md) | [plan](plans/2026-08-22-work-item-field-updates-plan.md) |
| 2026-10-07 | Endurecimiento de refresh tokens (I3, I4, M11) | Implementado | [spec](specs/2026-10-07-refresh-token-hardening-design.md) | [plan](plans/2026-10-07-refresh-token-hardening-plan.md) |
| 2026-10-16 | Concurrencia optimista y conflictos de persistencia (I9) | Implementado | [spec](specs/2026-10-16-optimistic-concurrency-design.md) | [plan](plans/2026-10-16-optimistic-concurrency-plan.md) |
| 2026-11-07 | Dashboard y búsqueda de work items | Implementado | [spec](specs/2026-11-07-dashboard-design.md) | [plan](plans/2026-11-07-dashboard-plan.md) |

### Revisiones
- [Plan de ramas para las correcciones de la revisión](reviews/review-remediation-plan.md)
- [Gap analysis frente al PRD](reviews/backend-gap-analysis.md)
