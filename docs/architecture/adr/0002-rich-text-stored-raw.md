# 0002 — El texto enriquecido se guarda tal cual y lo sanea quien lo renderiza

**Fecha:** 2026-12-03
**Estado:** Implementado
**Tickets:** FLW-32, FLW-58
**Rama:** `feature/work-item-markdown` · **PR:** #72
**Relacionado:** `docs/features/2026-001-work-item-markdown/description-and-comment-markdown.design.md`

## Contexto

La descripción de un work item y sus comentarios pasan a admitir Markdown con HTML incrustado (feature `docs/features/2026-001-work-item-markdown/feature.md`). El HTML incrustado lo escribe cualquier miembro del proyecto (en los comentarios, también un `Viewer`) y lo leen los demás. Si se muestra sin sanear, es un XSS almacenado.

Restricciones:
- La API es interna y hoy solo la consume Public Web, que es quien renderiza.
- `CLAUDE.md` prohíbe añadir frameworks: no hay librerías de Markdown ni de saneamiento de HTML en la solución.
- Las historias piden que quien consulte el texto lo reciba como lo escribió.

## Decisión

La API guarda y devuelve el texto enriquecido **sin renderizarlo ni sanearlo**: es "Markdown (GFM) + HTML no confiable". Solo lo normaliza con `RichText.Normalize`, que quita las líneas en blanco del principio y los espacios del final.

**Todo cliente que lo muestre** lo renderiza como GitHub Flavored Markdown, con saltos de línea duros, y **sanea el HTML resultante con una lista blanca** antes de insertarlo en la página:
- sin `<script>`, `<iframe>`, `<style>`, `<object>` ni `<embed>`;
- sin atributos `on*`;
- sin URLs `javascript:` ni `data:`, salvo imágenes.

## Alternativas descartadas

| Alternativa | Por qué se descartó |
|---|---|
| Sanear en la API al guardar, con una librería (p. ej. HtmlSanitizer) | Añade un framework nuevo. Altera lo que escribió el usuario. Ata la API a una lista blanca que depende de cómo renderiza cada cliente. |
| Sanear en la API con un saneador propio (regex o parser mínimo) | Un saneador hecho a mano es una fuente conocida de evasiones (XSS por mutación, codificaciones) y altera el contenido. |
| Renderizar a HTML en la API y devolver el HTML ya saneado | Añade una librería de Markdown, duplica el renderizado que el cliente necesita igualmente para la vista previa (FLW-59) y obliga a guardar o recalcular dos representaciones. |
| Guardar una marca de formato por registro (`PlainText`/`Markdown`) | Añade columnas y un caso especial en el cliente. El texto plano antiguo se resuelve mostrándolo con saltos de línea duros. |

## Consecuencias

- **Positivas:**
  - la API no depende de ninguna librería y lo que se guarda es lo que se devuelve;
  - la vista previa y la lectura usan el mismo renderizado en el cliente.
- **Negativas / costes:**
  - la seguridad depende de cada cliente: uno que muestre el texto como HTML sin sanear queda expuesto a XSS almacenado;
  - el texto plano antiguo con `<…>`, `*` o `#` pasa a mostrarse con formato.
- **Qué hay que hacer a partir de ahora:**
  - Todo cliente nuevo que muestre texto enriquecido (integraciones, correos, exportaciones) debe renderizarlo y sanearlo como dice la decisión.
  - Un campo nuevo con texto enriquecido usa `RichText.Normalize` en el dominio, nunca `Trim()`, y lo documenta en `.claude/rules/work-items.md`, sección "Texto enriquecido".
  - Si algún día un consumidor no puede sanear, la alternativa es sanear en la API con una librería, en un ADR que sustituya a este.
