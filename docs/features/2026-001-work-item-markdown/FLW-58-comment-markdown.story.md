# Formato Markdown en los comentarios de un work item — Historia

**Fecha:** 2026-12-01
**Estado:** Implementado
**Tickets:** FLW-58
**Feature:** `docs/features/2026-001-work-item-markdown/feature.md`
**Spec:** `docs/features/2026-001-work-item-markdown/description-and-comment-markdown.design.md`

## Historia

**Como** `Developer` o `QA`, **quiero** escribir y editar mis comentarios en un work item con formato Markdown, **para** que las dudas, aclaraciones y propuestas sobre el requerimiento se lean con claridad, con fragmentos de código y pasos bien separados.

## Criterios de aceptación

1. **Dado** un work item de un proyecto del que soy miembro, con cualquier rol, incluido `Viewer`, **cuando** publico un comentario con Markdown, **entonces** quien consulte los comentarios recibe el texto como lo escribí, y quien abra la conversación lo ve con su formato. Solo se quitan las líneas en blanco del principio y los espacios del final.
2. **Dado** un comentario mío, **cuando** lo edito y cambio su formato, **entonces** se muestra el nuevo contenido con formato. **Dado** un comentario de otro usuario, **cuando** intento editarlo, **entonces** recibo un 403 y el comentario no cambia.
3. **Dado** un comentario con HTML incrustado, **cuando** otro miembro lo abre, **entonces** el HTML se muestra como formato. Si contiene scripts o manejadores de eventos, estos no se ejecutan para quien lo lee.
4. **Dado** un comentario de texto plano escrito antes de este cambio, **cuando** alguien abre la conversación, **entonces** el comentario se ve igual que antes, con sus saltos de línea. La excepción son los fragmentos que ya tenían sintaxis Markdown o HTML, que ahora se muestran con formato.
5. **Dado** un comentario que supera el límite máximo de longitud, **cuando** intento publicarlo o guardarlo, **entonces** recibo un 400 que indica el límite y no se guarda.

## Notas

- **Fuera de alcance:**
  - Las menciones de usuarios (§5.9 del PRD): otro feature.
  - La vista previa antes de guardar: historia candidata 3 del feature.
- **Depende de FLW-32** (`docs/features/2026-001-work-item-markdown/FLW-32-description-markdown.story.md`): los elementos de formato soportados y la protección frente a HTML malicioso se deciden en su spec y aquí se reutilizan.
- **Lo decide el spec:** el límite de los comentarios. Hoy son 4000 caracteres y el feature solo pide valorar la ampliación "al menos para la descripción".
- **Dependencia:** la parte "lo ve con su formato" la cumple el cliente web. Esta API guarda y devuelve el texto tal cual.

## Registro en Flowboard

| Campo | Valor |
|---|---|
| Título | Formato Markdown en los comentarios de un work item |
| Tipo | `Story` |
| Prioridad | `Medium` |
| Puntos estimados | 2 |
| Milestone | Formato enriquecido en work items |
| Componente | Internal API |

**Descripción** (≤ 4000 caracteres): la historia y los criterios de aceptación tal como están arriba.
