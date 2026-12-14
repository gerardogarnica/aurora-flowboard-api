# Formato Markdown en la descripción de un work item — Historia

**Fecha:** 2026-12-01
**Estado:** Implementado
**Tickets:** FLW-32
**Feature:** `docs/features/2026-001-work-item-markdown/feature.md`
**Spec:** `docs/features/2026-001-work-item-markdown/description-and-comment-markdown.design.md`

## Historia

**Como** `Analyst`, **quiero** escribir la descripción de un work item con formato Markdown, **para** destacar los conceptos clave y estructurar el requerimiento de forma que el equipo lo entienda sin ambigüedades.

## Criterios de aceptación

1. **Dado** un work item de un proyecto del que soy miembro con un rol distinto de `Viewer`, **cuando** guardo una descripción con Markdown (títulos, listas, negritas, bloques de código), **entonces** quien consulte el work item recibe el texto como lo escribí, y quien lo abra lo ve con su formato. Solo se quitan las líneas en blanco del principio y los espacios del final.
2. **Dado** una descripción con HTML incrustado, **cuando** otro miembro la abre, **entonces** el HTML se muestra como formato. Si contiene scripts o manejadores de eventos, estos no se ejecutan para quien la lee.
3. **Dado** un work item cuya descripción es texto plano escrito antes de este cambio, **cuando** alguien lo abre, **entonces** la descripción se ve igual que antes, con sus saltos de línea. La excepción son los fragmentos que ya tenían sintaxis Markdown o HTML, que ahora se muestran con formato.
4. **Dado** un miembro con rol `Viewer`, **cuando** intenta cambiar la descripción, **entonces** recibe un 403 y la descripción no cambia.
5. **Dado** una descripción que supera el límite máximo de longitud, **cuando** intento guardarla, **entonces** recibo un 400 que indica el límite y la descripción no cambia.

## Notas

- **Fuera de alcance:**
  - Los comentarios: historia candidata 2 del feature.
  - La vista previa antes de guardar: historia candidata 3 del feature.
- **Lo decide el spec:**
  - El valor del límite de longitud. Hoy son 4000 caracteres y el feature pide explorar ampliarlo para la descripción.
  - Qué elementos de formato se consideran soportados.
- **Dependencia:** la parte "lo ve con su formato" de los criterios 1 a 3 la cumple el cliente web. Esta API guarda y devuelve el texto tal cual.

## Registro en Flowboard

| Campo | Valor |
|---|---|
| Título | Formato Markdown en la descripción de un work item |
| Tipo | `Story` |
| Prioridad | `Medium` |
| Puntos estimados | 3 |
| Milestone | Formato enriquecido en work items |
| Componente | Internal API |

**Descripción** (≤ 4000 caracteres): la historia y los criterios de aceptación tal como están arriba.
