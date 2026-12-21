# Development instructions

## Mandatory shared Sachssoft C# standard

- Read and follow the current [Sasogine AGENTS.md](https://github.com/sachssoft/Sasogine/blob/main/AGENTS.md), [CODING_STYLE.md](https://github.com/sachssoft/Sasogine/blob/main/CODING_STYLE.md), [PROGRAMMING_ARCHITECTURE_GUIDELINES_EN.md](https://github.com/sachssoft/Sasogine/blob/main/PROGRAMMING_ARCHITECTURE_GUIDELINES_EN.md) and [PROJECT_STRUCTURE_GUIDELINES_EN.md](https://github.com/sachssoft/Sasogine/blob/main/PROJECT_STRUCTURE_GUIDELINES_EN.md) before writing or editing handwritten C#. The transferable rules are mandatory regardless of whether this project depends on Sasogine. Engine-specific rules apply only where relevant. Preserve existing behavior, architecture, dependency boundaries and stricter project-specific rules.
- Declare exactly one field or constant per declaration, including readonly fields; never combine fields with commas. A single readable initializer expression may remain on one line even when it references multiple symbols. Follow the mandatory member order, safe field grouping and sorting, multiline property accessors, whitespace and complete English XML documentation, including non-public members.
- At most one independent named type per handwritten C# file. Each top-level class, struct, record, interface, enum and delegate has its own appropriately named file. Genuine nested types are allowed within their owning type; never use artificial nesting to bypass the rule. Preserve compiler- and source-generator-required declarations and generated/third-party files; this does not authorize handwritten partial-type splitting.
- Apply these rules to new and edited code; resolve violations in affected files without changing behavior or performing unrelated bulk refactoring. Report correctness-related exceptions and unavailable validation. This standard does not authorize changes to Sasogine or other repositories. Never modify backup branches.

## Mandatory Commands and Requests architecture

- Use Commands and Requests as the mandatory architecture wherever application actions and component interactions exist. Bind UI actions to existing commands and use CanExecute for availability where supported.
- Route state-changing requests across component boundaries through the established Request mechanism; the receiving component or service owns execution and state. Do not directly mutate another component's state or bypass commands from UI handlers.
- Use events or existing notifications to report completed state changes, not as substitutes for requests. Keep request subscriptions scoped to the component lifecycle.
- Keep scenes focused on composition, registration, coordination and lifecycle. Place domain logic in responsible components and services.
- Ordinary internal methods and read-only queries remain permitted. Do not introduce messaging for local implementation details or per-frame calculations.
- Reuse the existing framework command and request infrastructure (Sasogine/Sasopuls where applicable); do not introduce parallel infrastructure or unnecessary dependencies. Preserve Native AOT compatibility where required.
- Apply these rules to all new and modified code; refactor existing violations in the authorized scope before extending affected functionality. Do not run builds or tests without explicit approval.

- Menus, context menus, buttons, toolbars and keyboard shortcuts must access application actions exclusively through shared command instances and command parameters. Bind controls directly to commands wherever supported; do not implement application actions in click handlers.
- Use CanExecute and its change notifications as the single source of action availability across all bound controls. Do not duplicate availability checks in UI code.
- Commands forward cross-component action requests through the established Request mechanism. Keep UI independent of the receiving implementation. Each application action has one authoritative implementation.
- Follow an MVVM-oriented separation of UI and action logic without introducing a separate MVVM framework or unnecessary abstractions. Use the existing project framework; do not add Sasogine dependencies to unrelated projects merely to satisfy this rule.
