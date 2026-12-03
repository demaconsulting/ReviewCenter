package OtsDependencies {
    private import SoftwareItemMetadata::*;

    doc /* Off-the-shelf (OTS) runtime dependencies used by ReviewCenter. */

    part def AspNetCore {
        doc /* OTS: ASP.NET Core shared framework (Microsoft.AspNetCore.App), web platform and Blazor Server component framework. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/aspnetcore.md");
            verificationFiles = ("docs/verification/ots/aspnetcore.md");
            requirementFiles = ("docs/reqstream/ots/aspnetcore.yaml");
        }
    }

    part def EntityFrameworkCore {
        doc /* OTS: Microsoft.EntityFrameworkCore.Sqlite, object-relational mapper and SQLite provider used for persistence. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/efcore.md");
            verificationFiles = ("docs/verification/ots/efcore.md");
            requirementFiles = ("docs/reqstream/ots/efcore.yaml");
        }
    }

    part def Git {
        doc /* OTS: the git program, run as a child process to read the source code of repositories (a runtime prerequisite, not shipped). */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/git.md");
            verificationFiles = ("docs/verification/ots/git.md");
            requirementFiles = ("docs/reqstream/ots/git.yaml");
        }
    }

    part def MailKit {
        doc /* OTS: MailKit (with MimeKit), SMTP client and MIME message builder for the e-mail notifications. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/mailkit.md");
            verificationFiles = ("docs/verification/ots/mailkit.md");
            requirementFiles = ("docs/reqstream/ots/mailkit.yaml");
        }
    }

    part def OpenApi {
        doc /* OTS: Microsoft.AspNetCore.OpenApi, OpenAPI document generator of the JSON API. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/openapi.md");
            verificationFiles = ("docs/verification/ots/openapi.md");
            requirementFiles = ("docs/reqstream/ots/openapi.yaml");
        }
    }

    part def OpenIdConnect {
        doc /* OTS: Microsoft.AspNetCore.Authentication.OpenIdConnect, handler for the sign-in with an external OpenID Connect provider. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/openidconnect.md");
            verificationFiles = ("docs/verification/ots/openidconnect.md");
            requirementFiles = ("docs/reqstream/ots/openidconnect.yaml");
        }
    }

    part def OtpNet {
        doc /* OTS: Otp.NET, time-based one-time password algorithm for the second factor. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/otpnet.md");
            verificationFiles = ("docs/verification/ots/otpnet.md");
            requirementFiles = ("docs/reqstream/ots/otpnet.yaml");
        }
    }

    part def Pkcs {
        doc /* OTS: System.Security.Cryptography.Pkcs, CMS signing library for the PDF attestations. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/pkcs.md");
            verificationFiles = ("docs/verification/ots/pkcs.md");
            requirementFiles = ("docs/reqstream/ots/pkcs.yaml");
        }
    }

    part def TestResults {
        doc /* OTS: DemaConsulting.TestResults, TRX and JUnit writer for the self-validation results. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/testresults.md");
            verificationFiles = ("docs/verification/ots/testresults.md");
            requirementFiles = ("docs/reqstream/ots/testresults.yaml");
        }
    }

    part def YamlDotNet {
        doc /* OTS: YamlDotNet, YAML library that reads the review-sets of the configuration file of a repository. */

        metadata info : SoftwareInfo {
            designFiles = ("docs/design/ots/yamldotnet.md");
            verificationFiles = ("docs/verification/ots/yamldotnet.md");
            requirementFiles = ("docs/reqstream/ots/yamldotnet.yaml");
        }
    }
}
