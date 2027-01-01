Project: Quaply

Type:
Application

Purpose:
Helping developers generate professional, job-specific CVs through fast checkbox-based selection - no typing, no reformatting, no wasted time.

Core Idea:
Fast CV assembly via checkbox selection; exports to PDF

Tech Stack:
WPF (.NET 10), WPF-UI 4.3.0 (lepoco/wpfui, Fluent Design), SQLite, Entity Framework, Dependency Injection, DependencyPropertyGenerator (HavenDV, build-time source generator for DependencyProperty boilerplate)

Platform:
Windows only.
Optimize for native Windows development. Do not design around future cross-platform support. Cross-platform compatibility will only be considered after release if it becomes genuinely necessary.

Architecture:
- Ui Layer: MVVM architecture with UI components organized following Atomic Design (Atoms, Molecules, Organisms, Templates, Pages).
  - WPF-UI 4.3.0 provides theme, base control styles, and icons.
  - Custom Atoms/Molecules/Organisms wrap or compose WPF-UI controls; Pages/Templates consume them.
  - Use WPF-UI theme resources via DynamicResource; no hardcoded colors or fonts.
  - Custom controls declare their DependencyProperties with DependencyPropertyGenerator attributes on a `partial` class, not by hand-writing Register boilerplate (see "Dependency Property Declaration Rules").
- Service Layer: Business logic and use cases.
- Data Layer: Unit Of Work + Repository pattern with local data sources.

Flow:
user reads job description -> open Quaply -> select experience, project, skills, education, certification -> export to PDF

Key Decisions:
- SQLite: bundled with the app for local-only deployment (no separate DB server needed)
- Database-first: schema designed upfront; EF Core models scaffolded from SQLite schema
- WPF-UI (Fluent Design): native Windows 11 look, theme switching, built-in icons; avoids a custom design system as a solo developer.
- DependencyPropertyGenerator (HavenDV): chosen to remove repeated DependencyProperty boilerplate and the inconsistency it caused between controls (defaults, docs, naming). Pin an exact version; build-time only (PrivateAssets="all"). Use its DependencyProperty and AddOwner attributes; hand-written registration is only for cases those attributes cannot express.

Status:
Learning-focused, not production-ready - a public release is planned soon.
About 5-6 months in. Implemented domains so far: Profile and WorkExperience. The remaining domains (Project, Skills, Education, Certification, PDF export) are not built yet, so UI conventions set now will be multiplied across them.

Meta:
- Team: individual
- Scale: small
- Timeline: unknown (ongoing, See CHANGELOG for details)
- Role: Solo developer; using AI assistants for development (WPF syntax learning, Software Architecture).
