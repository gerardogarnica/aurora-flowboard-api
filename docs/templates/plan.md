# <Título> — Plan de implementación

**Fecha:** YYYY-MM-DD
**Estado:** Borrador
**Tickets:** —
**Rama:** `<tipo>/<tema>` · **PR:** —
**Spec:** `docs/features/YYYY-###-<feature>/<tema>.design.md` o `docs/changes/YYYY-MM-DD-<tema>/design.md`

**Objetivo:** una frase.

**Arquitectura:** dos o tres frases con el enfoque elegido en el spec.

## Restricciones globales

- Reglas de `CLAUDE.md` y `.claude/rules/` que aplican a todas las tareas.
- Cada tarea se implementa siguiendo la skill indicada en su línea **Skill:**. Invócala (Skill tool) antes de escribir el código de la tarea, aunque empieces sin contexto.
- Se ejecuta con la skill `execute-plan`. Aprobar el plan (`**Estado:** Aprobado`) autoriza un commit por tarea; nunca push ni PR sin que el usuario lo pida.

## Mapa de ficheros

| Fichero | Acción | Responsabilidad |
|---|---|---|
| `ruta` | Crear / Modificar | qué hace |

## Tareas

### Tarea 1: <nombre>

**Skill:** `domain-entity` | `create-feature` | `unit-testing` | — (si ninguna aplica: config, docs, migración manual)

**Ficheros:**
- Crear: `ruta`
- Modificar: `ruta`
- Test: `ruta`

- [ ] Escribir el test que falla
- [ ] Verlo fallar (`dotnet test --project test/<Proyecto> --filter-class "Namespace.ClassName"`)
- [ ] Implementar lo mínimo
- [ ] Verlo pasar
- [ ] `dotnet build <ruta del .csproj>` (si la tarea toca Api o Infrastructure, que el `dotnet test --project` de tests no compila)
- [ ] Commit: `<mensaje en inglés, imperativo>` con `ruta1`, `ruta2` y este plan (autorizado por la aprobación del plan)

## Verificación final

- [ ] `dotnet test "Aurora Flowboard.slnx"` limpio (build + los tres proyectos de tests)
- [ ] `dotnet ef migrations has-pending-model-changes` (si cambió el modelo)
- [ ] `code-reviewer`
- [ ] Verificación manual:
