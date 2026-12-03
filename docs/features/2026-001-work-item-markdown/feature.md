# Formato enriquecido en work items — Feature

**Fecha:** 2026-11-27
**Estado:** Aprobado
**Milestone:** Formato enriquecido en work items
**Historias:** `docs/features/2026-001-work-item-markdown/FLW-32-description-markdown.story.md`, `docs/features/2026-001-work-item-markdown/FLW-58-comment-markdown.story.md`, `docs/features/2026-001-work-item-markdown/FLW-59-markdown-preview.story.md`

## 1. Problema

La descripción y los comentarios de un work item solo admiten texto plano. En requerimientos largos no hay forma de destacar conceptos, enumerar criterios ni mostrar fragmentos de código, así que las ideas clave se diluyen en un bloque de texto y quien lee tiene que reconstruir la estructura por su cuenta.

## 2. Usuarios afectados

- `Admin` y `Analyst`: redactan los requerimientos en la descripción.
- `Developer` y `QA`: los ejecutan y validan, y discuten los detalles en los comentarios.
- `Viewer`: puede comentar (decisión de producto de #14 en `docs/reviews/backend-gap-analysis.md`), así que también escribe con formato en los comentarios.

Todos los miembros del proyecto se benefician al leer.

## 3. Valor esperado

Requerimientos más fáciles de escanear y menos malentendidos, con menos idas y vueltas en los comentarios para aclarar qué se pidió. Se notaría en descripciones que usan listas, negritas y bloques de código en lugar de párrafos largos.

## 4. Alcance

**Dentro:**
- Formato Markdown en la descripción de un work item, con HTML incrustado.
- Formato Markdown en los comentarios de un work item, al crearlos y al editarlos, con HTML incrustado.
- El texto plano existente se sigue mostrando igual: no hace falta convertir contenido.
- Valorar si es viable ampliar el límite de longitud, al menos el de la descripción (ver §8).

**Fuera de alcance:**
- Menciones de usuarios (§5.9 del PRD): otro feature.
- Adjuntos o imágenes subidas a Flowboard: no se hará por ahora.
- Edición colaborativa en tiempo real: *Non-Goal* del PRD (§3.2).
- Formato en otros campos (título del work item, descripción de proyecto o milestone, time entries, motivo de transición): no se hará en este feature.

## 5. Prioridad y tamaño

- **Prioridad:** Media. Mejora la calidad de la comunicación de los requerimientos, pero no bloquea ningún flujo existente.
- **Tamaño:** M (3 historias).

## 6. Historias candidatas

1. Dar formato Markdown a la descripción de un work item
2. Dar formato Markdown a los comentarios de un work item
3. Previsualizar el formato antes de guardar

## 7. Registro en Flowboard

**¿Milestone?** Sí: el feature es de tamaño M.

| Campo | Valor |
|---|---|
| Nombre | Formato enriquecido en work items |
| Descripción | Permitir formato Markdown en la descripción y los comentarios de los work items para destacar ideas y estructurar requerimientos. |
| Color | (a elección) |
| Inicio objetivo | — |
| Fin objetivo | — |

## 8. Preguntas abiertas

Decididas:
- **Markdown frente a editor visual:** Markdown. Es texto portable y el historial de cambios de la descripción sigue siendo legible.
- **HTML incrustado:** se admite. Al permitirlo, el spec tendrá que definir cómo se evita que un contenido malicioso afecte a quien lo lee.

Pendientes:
- **Límite de longitud:** hoy la descripción y los comentarios admiten 4000 caracteres, y la sintaxis Markdown/HTML consume parte de ese margen. Explorar en el spec si es viable ampliarlo, al menos para la descripción, y hasta cuánto.
- **Elementos de formato:** qué se considera soportado (negrita, listas, código, enlaces, tablas, imágenes enlazadas por URL…).
