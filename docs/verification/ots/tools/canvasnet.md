## CanvasNet Verification

This document provides the verification evidence for the CanvasNet OTS software item. Requirements
for this OTS item are defined in the CanvasNet OTS Software Requirements document.

### Required Functionality

CanvasNet renders the diagram blocks of the Markdown documents through its Pandoc filter, renders the README hero
image to PNG, and compares two images.

### Verification Approach

CanvasNet is verified by its self-validation. The CI build-docs job runs
`dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx` before the first document is
compiled, which exercises the built-in test suite and records the results for ReqStream. Every Pandoc step of the job
then runs the CanvasNet filter, and FileAssert checks each generated document.

### Test Scenarios

#### CanvasNetTool_PandocFilter

**Scenario**: CanvasNet runs as a Pandoc filter on a document with a diagram block.

**Expected**: The diagram block is rendered into the output.

**Requirement coverage**: `ReviewCenter-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderMermaid

**Scenario**: A Mermaid diagram is rendered.

**Expected**: The image is produced.

**Requirement coverage**: `ReviewCenter-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderSvg

**Scenario**: A drawing is rendered to SVG.

**Expected**: The SVG image is produced.

**Requirement coverage**: `ReviewCenter-OTS-CanvasNet-PandocFilter`.

#### CanvasNetTool_RenderPng

**Scenario**: An SVG drawing is rendered to PNG.

**Expected**: The PNG image is produced.

**Requirement coverage**: `ReviewCenter-OTS-CanvasNet-Render`.

#### CanvasNetTool_Compare

**Scenario**: Two images are compared against thresholds.

**Expected**: The difference is measured and judged against the thresholds.

**Requirement coverage**: `ReviewCenter-OTS-CanvasNet-Render`.
