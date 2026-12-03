## TestResults

This document describes the integration and usage design for the `TestResults` OTS software item
(`DemaConsulting.TestResults`).

### Purpose

DemaConsulting.TestResults is a library for building test results and writing them as TRX or JUnit XML text.
ReviewCenter uses it in the distributed application to write the results of the self-validation (`--validate`) to the
file named by `--results`, so that the qualification on a target machine leaves evidence that ReqStream and CI tools
can read.

### Features Used

- The `TestResults`, `TestResult`, and `TestOutcome` types, which hold the name, the outcome, the duration, and the
  error message of each check
- The `TrxSerializer`, which writes the results as TRX text
- The `JUnitSerializer`, which writes the results as JUnit XML text

### Integration Pattern

The package is a reference of the application project only, and only the `Validation` unit (the class `Validation`)
writes results files with it, so that no other unit depends on the library for the results file. The run records the
outcome and the duration of every check in a `TestResult`, and the extension of the results file selects the
serializer: `.trx` selects TRX and `.xml` selects JUnit XML. Any other extension is refused by the tool before a
serializer is called. The library has no self-validation mode; the passing tests of the validation code are the
integration evidence.
