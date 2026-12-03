// Views rendered into docs/design/generated/ for the Design document.
// Imports the ReviewCenter facade so each 'expose' statement can reference its
// target part def directly (ToolchainView uses the qualified OtsTools name).
// Per SysML2Tools syntax, 'expose' is only valid inside a named 'view' usage (not a
// 'view def' definition), and it - not 'render' - is what scopes the rendered
// diagram content.
package ReviewCenterDesignViews {
    private import StandardViewDefinitions::*;
    private import ReviewCenter::*;

    view SoftwareStructureView : InterconnectionView {
        expose ReviewCenter::ReviewCenterSystem;
    }

    view ReviewCenterView {
        expose ReviewCenterSystem;
    }

    view CliView {
        expose CliSubsystem;
    }

    view HostingView {
        expose HostingSubsystem;
    }

    view WebView {
        expose WebSubsystem;
    }

    view IdentityView {
        expose IdentitySubsystem;
    }

    view CoreView {
        expose CoreSubsystem;
    }

    view MessagingView {
        expose MessagingSubsystem;
    }

    view StorageView {
        expose StorageSubsystem;
    }

    view ContentSourcesView {
        expose ContentSourcesSubsystem;
    }

    view EvidenceView {
        expose EvidenceSubsystem;
    }

    view ApiView {
        expose ApiSubsystem;
    }

    view SelfTestView {
        expose SelfTestSubsystem;
    }

    view UtilitiesView {
        expose UtilitiesSubsystem;
    }

    view ToolchainView : InterconnectionView {
        expose OtsTools::Toolchain;
        filter not (@SysML::Documentation);
    }
}
