# Quaply

A Windows desktop app that helps developers build professional, job-specific
CVs by ticking checkboxes (no typing, no reformatting) and export them to PDF.

**Flow:** read job description → open Quaply → select experience, projects,
skills, education, certifications → export to PDF.

## Status

- Learning-focused, not production-ready yet; public release planned soon.
  See CHANGELOG for history.
- Implemented: Profile, WorkExperience.
- Not built: Project, Skills, Education, Certification, PDF export. UI
  conventions set now will be multiplied across them.
- Solo developer, small scale, no fixed timeline. AI assistants help with WPF
  syntax learning and software architecture.

## Tech Stack

- WPF (.NET 10)
- Dependency Injection
- SQLite
- Entity Framework Core
- WPF-UI 4.3.0 (lepoco/wpfui)
- DependencyPropertyGenerator 1.5.1 (HavenDV)

**Platform:** Windows only. Optimize for native Windows; do not design for
cross-platform. Reconsider only after release if genuinely necessary, with
Avalonia as the chosen option.

## Architecture

- **UI:** MVVM, components organized by Atomic Design (Atoms, Molecules,
  Organisms, Templates, Pages).
  - WPF-UI provides theme, base control styles and icons.
  - Custom Atoms/Molecules/Organisms wrap or compose WPF-UI controls;
    Templates/Pages consume them.
  - Use theme resources via `DynamicResource`; no hardcoded colors or fonts.
- **Service:** business logic and use cases.
- **Data:** Unit of Work + Repository over local data sources.

## Key Decisions

- **SQLite:** bundled with the app; local-only, no database server.
- **Database-first:** schema designed upfront; EF Core models are scaffolded
  from it.
- **WPF-UI:** native Windows 11 Fluent look, theme switching and built-in
  icons, without building a custom design system as a solo developer.
- **DependencyPropertyGenerator:** removes repeated boilerplate and the
  inconsistency it caused between controls.

## UI Rules (Atomic Design)

### Component & Property Naming

**Atoms, Molecules, Organisms, Templates**

- **UI vocabulary only** (`Text`, `Header`, `Items`, `Command`) for control
  names, public members (properties and their types, events, methods, enums
  and values) and `PART_*` names. No domain concepts: `Experience`, `Skill`,
  `Project`, `Certification`, `Education`, `Profile`, `JobDescription`,
  `ExportToPdf`.
- **Name by pattern** (`SearchToolbar`, `PaginationFooter`), not by domain
  (`CvSkillSearchToolbar`), contents (`PinCloseHeader`) or consuming screen
  (`RecoveryHeader`). Adding or removing a button must not make the name wrong.
- **Narrow is fine, vague is not.** `PreviewPanelHeader` is allowed even if
  used once; `Details` is not.
- **Avoid WPF/WPF-UI type names** (`DatePicker`) unless there is no reasonable
  alternative.
- **Template slots** are named by structural role (`Header`, `Footer`,
  `Content`, `ItemTemplate`) and typed generically (`object`, `UIElement`,
  `DataTemplate`).

**Pages**

- The only layer where domain context is allowed. A Page implements a domain
  feature (e.g. `EducationIndexPage.xaml`) and may expose domain properties and
  bind to its domain ViewModel. "Feature Component" only describes such a
  Page; it is not a separate layer, folder or namespace.

### Composition

- Layers, low to high: Atom, Molecule, Organism, Template, Page. A control must
  not contain a custom control from a higher layer.
- An Atom must not contain another custom Atom.
- Molecules and Organisms may nest their own kind one level at most
  (`Molecule[Molecule]`, never `Molecule[Molecule[Molecule]]`). If a design
  needs more, reconsider it.
- Count only controls declared in a control's own template or XAML, not content
  a consumer places in its slots.

### Dependency Property Declaration

- Declare DependencyProperties on custom controls with DependencyPropertyGenerator
  attributes on a `partial` class: `[DependencyProperty<T>]` for new properties,
  `[AddOwner<T, TFrom>]` for properties a wrapper forwards from an inner control.
- Use `[AddOwner]` only when name, type, meaning and default match the inner
  property. Omit `DefaultValue` so the inner property's metadata is kept.
- Hand-write a declaration only when the generator cannot produce it, and say
  why in a short comment. Never declare the same property twice.
- Attribute property names follow the Naming Rules; `DefaultValue` follows the
  Default Value Rules.
- Put property-changed behavior in the generated `partial void OnXChanged` hook.
  It must not set a content default.
- Collections that are not DependencyProperties stay ordinary CLR properties.
- Never edit generated output; change the attribute instead.

### Default Values

- Atoms, Molecules, Organisms, Templates: defaults are only neutral or
  shape/behavior values (MinWidth, Padding, SelectionMode).
- `string` properties default to `""`; other reference types to `null`.
- Consumer-supplied collections default to `null`. Control-owned collections
  are created per instance in the constructor, never in metadata.
- No content defaults (Title, Label, Placeholder, Icon, display text) by any
  means, e.g. metadata, constructors, styles and templates, `FallbackValue`,
  `TargetNullValue` or property callbacks. Pages supply content.
- Exception: a control whose identity is its content (e.g. CloseButton with a
  close icon) may keep it.

### XML Documentation

Before writing or changing XML documentation on a public WPF control, read
and follow `.ai/skills/wpf-control-docs/SKILL.md`.
