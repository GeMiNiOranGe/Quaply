---
name: wpf-control-docs
description: XML documentation rules for Quaply's public WPF control classes. Use whenever creating, editing or reviewing a custom control, adding or changing a DependencyProperty, writing or fixing summary, remarks or inheritdoc comments, or checking that docs still match the code, even if the user does not say "documentation".
---

# XML Documentation Rules (C#, WPF controls)

## Classes and members

- Every public control class has a one-sentence `<summary>` describing what it
  is or displays. No Atomic Design terms, no domain concepts.
- `<remarks>` is optional, only for class-level information: non-obvious
  responsibility, template or DataContext notes, a short generic example.
  Do not describe individual properties there.
- Public methods, events and enums get a brief `<summary>`.
- Constructors get none.

## Dependency properties

- Document each property through its attribute: `XmlDocumentation`
  (identifier) and `PropertyXmlDocumentation` (CLR property).
- Identifier: `Identifies the <see cref="X"/> dependency property.`
- Property: "Gets or sets ...", the default, then any behavior specific to
  that property (two-way binding, what it shows or hides).
- `[AddOwner]` properties use `<inheritdoc cref="Inner.X"/>` through
  `XmlDocumentation` and `GetterXmlDocumentation` instead of the text above.

## Inline comments

- Comment only to explain complex logic or why something non-obvious was done,
  so it still makes sense six months later. Do not narrate the code.

## Keep docs true

Update docs in the same change as the code.
