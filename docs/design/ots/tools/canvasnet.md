## CanvasNet

This document describes the integration and usage design for the `CanvasNet` OTS software item.

### Purpose

CanvasNet (`DemaConsulting.CanvasNet.Tool`) draws diagrams and images for the documentation. It renders the diagram
blocks of the Markdown documents during the Pandoc conversion and draws the README hero image.

### Features Used

- Pandoc filter: `docs/filters/canvasnet.lua` starts `canvasnet pandoc-filter` to render diagram blocks into the HTML
- Rendering of `docs/images/hero.svg` to PNG by `docs/images/render-hero.ps1`
- Image comparison of the committed PNG with a fresh drawing by `docs/images/render-hero.ps1`
- Built-in self-validation suite (`--validate`)

### Integration Pattern

CanvasNet is consumed as a dotnet tool restored from the tool manifest. Every document definition lists
`docs/filters/canvasnet.lua` as a Pandoc filter, so each Pandoc step of the build-docs job uses it. Tool
qualification evidence is produced in the build-docs job, before the first document is compiled, by
`dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx`.
