package ReviewCenter_PathHelpers {
    private import SoftwareItemMetadata::*;

    part def PathHelpers {
        doc /* Safe path-combination utility guarding against path-traversal, and creation of the missing folder of an output file. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.ReviewCenter/Utilities/PathHelpers.cs");
            testFiles = ("test/DemaConsulting.ReviewCenter.Tests/Utilities/PathHelpersTests.cs");
            designFiles = ("docs/design/review-center/utilities/path-helpers.md");
            verificationFiles = ("docs/verification/review-center/utilities/path-helpers.md");
            requirementFiles = ("docs/reqstream/review-center/utilities/path-helpers.yaml");
        }
    }
}
