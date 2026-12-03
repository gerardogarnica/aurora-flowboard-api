# Vista previa del formato Markdown antes de guardar — Historia

**Fecha:** 2026-12-01
**Estado:** Aprobado
**Tickets:** FLW-59
**Feature:** `docs/features/2026-001-work-item-markdown/feature.md`
**Spec:** No aplica (Public Web)

## Historia

**Como** `Analyst`, `Developer` o `QA`, **quiero** ver cómo quedará con formato la descripción o el comentario que estoy escribiendo antes de guardarlo, **para** corregir errores de sintaxis sin publicar versiones intermedias que ensucien el historial y la conversación.

## Criterios de aceptación

1. **Dado** que estoy escribiendo o editando la descripción de un work item, **cuando** cambio a la vista previa, **entonces** veo el texto con el mismo formato con el que lo verán los demás, y todavía no se ha guardado nada.
2. **Dado** que estoy escribiendo un comentario nuevo o editando uno mío, **cuando** cambio a la vista previa, **entonces** veo el comentario con su formato y todavía no se ha publicado.
3. **Dado** un texto con HTML incrustado que contiene scripts o manejadores de eventos, **cuando** lo veo en la vista previa, **entonces** no se ejecutan, igual que al leerlo ya guardado.
4. **Dado** que estoy en la vista previa, **cuando** vuelvo a editar, **entonces** mi texto sigue intacto. Solo se guarda cuando lo confirmo, y cada guardado deja en el historial de cambios una única entrada.

## Notas

- **Depende de FLW-32 y FLW-58** (`docs/features/2026-001-work-item-markdown/FLW-32-description-markdown.story.md`, `docs/features/2026-001-work-item-markdown/FLW-58-comment-markdown.story.md`): la vista previa tiene que coincidir con lo que se muestra al leer.
- **Para decidir en el spec:** esta historia puede resolverse entera en el cliente web, sin cambios en esta API. El spec decidirá si la API tiene que participar, por ejemplo para garantizar que la vista previa y la lectura muestran lo mismo. El componente es Public Web; si la API tuviera que participar, esa parte se registraría aparte con el componente Internal API.

## Registro en Flowboard

| Campo | Valor |
|---|---|
| Título | Vista previa del formato Markdown antes de guardar |
| Tipo | `Story` |
| Prioridad | `Low` |
| Puntos estimados | 2 |
| Milestone | Formato enriquecido en work items |
| Componente | Public Web |

**Descripción** (≤ 4000 caracteres): la historia y los criterios de aceptación tal como están arriba.
