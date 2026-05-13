import SwiftUI
import AppKit

/// First-run configuration window for setting up agents
class SetupWindowController: NSWindowController {
    convenience init() {
        let window = NSWindow(
            contentRect: NSRect(x: 0, y: 0, width: 600, height: 500),
            styleMask: [.titled, .closable, .fullSizeContentView],
            backing: .buffered,
            defer: false
        )
        window.title = "lil agents Setup"
        window.center()
        window.isReleasedWhenClosed = false
        window.titlebarAppearsTransparent = true
        
        self.init(window: window)
        
        let setupView = SetupView { [weak self] in
            self?.window?.close()
        }
        window.contentView = NSHostingView(rootView: setupView)
    }
}

struct SetupView: View {
    @State private var useIndividualProviders = false
    @State private var globalProvider: AgentProvider = .claude
    @State private var globalWorkingDirectory: URL = FileManager.default.homeDirectoryForCurrentUser
    @State private var agentConfigs: [AgentSetupConfig] = []
    @State private var availableProviders: [AgentProvider] = []
    
    var onComplete: () -> Void
    
    struct AgentSetupConfig: Identifiable, Equatable {
        let id = UUID()
        let name: String
        var provider: AgentProvider
        var workingDirectory: URL
    }
    
    var body: some View {
        VStack(spacing: 24) {
            // Header
            VStack(spacing: 8) {
                Text("Welcome to lil agents!")
                    .font(.system(size: 28, weight: .bold))
                Text("Let's configure your agents")
                    .font(.system(size: 14))
                    .foregroundColor(.secondary)
            }
            .padding(.top, 40)
            
            ScrollView {
                VStack(alignment: .leading, spacing: 20) {
                    // Provider Configuration Mode
                    GroupBox(label: Label("Provider Configuration", systemImage: "cpu")) {
                        VStack(alignment: .leading, spacing: 12) {
                            Toggle("Use different providers for each agent", isOn: $useIndividualProviders)
                                .toggleStyle(.switch)
                            
                            Text(useIndividualProviders 
                                 ? "Each agent can connect to a different AI provider"
                                 : "All agents will use the same provider")
                                .font(.caption)
                                .foregroundColor(.secondary)
                        }
                        .padding(8)
                    }
                    
                    if !useIndividualProviders {
                        // Global Provider Selection
                        GroupBox(label: Label("AI Provider", systemImage: "brain.head.profile")) {
                            VStack(alignment: .leading, spacing: 12) {
                                Picker("Provider", selection: $globalProvider) {
                                    ForEach(availableProviders, id: \.self) { provider in
                                        HStack {
                                            Text(provider.displayName)
                                            if !provider.isAvailable {
                                                Text("(not installed)")
                                                    .font(.caption)
                                                    .foregroundColor(.secondary)
                                            }
                                        }
                                        .tag(provider)
                                    }
                                }
                                .pickerStyle(.radioGroup)
                                
                                if !globalProvider.isAvailable {
                                    Text(globalProvider.installInstructions)
                                        .font(.caption)
                                        .foregroundColor(.orange)
                                        .padding(.vertical, 4)
                                }
                            }
                            .padding(8)
                        }
                        
                        // Global Working Directory
                        GroupBox(label: Label("Working Directory", systemImage: "folder")) {
                            VStack(alignment: .leading, spacing: 8) {
                                HStack {
                                    Text(globalWorkingDirectory.path)
                                        .font(.system(.body, design: .monospaced))
                                        .foregroundColor(.secondary)
                                        .lineLimit(1)
                                        .truncationMode(.middle)
                                    
                                    Spacer()
                                    
                                    Button("Choose...") {
                                        selectGlobalDirectory()
                                    }
                                }
                                
                                Text("This is where agents will execute commands and access files")
                                    .font(.caption)
                                    .foregroundColor(.secondary)
                            }
                            .padding(8)
                        }
                    } else {
                        // Individual Agent Configuration
                        GroupBox(label: Label("Agent Configuration", systemImage: "person.2")) {
                            VStack(spacing: 16) {
                                ForEach($agentConfigs) { $config in
                                    VStack(alignment: .leading, spacing: 8) {
                                        Text(config.name)
                                            .font(.headline)
                                        
                                        HStack {
                                            Text("Provider:")
                                                .foregroundColor(.secondary)
                                            
                                            Picker("", selection: $config.provider) {
                                                ForEach(availableProviders, id: \.self) { provider in
                                                    Text(provider.displayName).tag(provider)
                                                }
                                            }
                                            .labelsHidden()
                                            .frame(width: 150)
                                        }
                                        
                                        HStack {
                                            Text("Directory:")
                                                .foregroundColor(.secondary)
                                            
                                            Text(config.workingDirectory.lastPathComponent)
                                                .font(.system(.caption, design: .monospaced))
                                                .foregroundColor(.secondary)
                                                .lineLimit(1)
                                            
                                            Spacer()
                                            
                                            Button("Choose...") {
                                                selectDirectory(for: config.name)
                                            }
                                            .buttonStyle(.borderless)
                                        }
                                        
                                        if config != agentConfigs.last {
                                            Divider()
                                                .padding(.top, 8)
                                        }
                                    }
                                }
                            }
                            .padding(8)
                        }
                    }
                }
                .padding(.horizontal, 24)
            }
            
            // Action Buttons
            HStack {
                Button("Skip Setup") {
                    skipSetup()
                }
                .keyboardShortcut(.cancelAction)
                
                Spacer()
                
                Button("Continue") {
                    completeSetup()
                }
                .keyboardShortcut(.defaultAction)
                .disabled(!canContinue)
            }
            .padding(.horizontal, 24)
            .padding(.bottom, 24)
        }
        .frame(width: 600, height: 500)
        .onAppear {
            loadAvailableProviders()
            initializeAgentConfigs()
        }
    }
    
    private var canContinue: Bool {
        if useIndividualProviders {
            return !agentConfigs.isEmpty
        }
        return globalProvider.isAvailable || availableProviders.contains(where: { $0.isAvailable })
    }
    
    private func loadAvailableProviders() {
        availableProviders = AgentProvider.allCases
        
        // Set first available as default
        if let firstAvailable = AgentProvider.allCases.first(where: { $0.isAvailable }) {
            globalProvider = firstAvailable
        }
    }
    
    private func initializeAgentConfigs() {
        let agentNames = ["Sherlock", "Dumbledore"]
        let providers = AgentProvider.allCases.filter { $0.isAvailable }
        
        agentConfigs = agentNames.enumerated().map { index, name in
            let provider = providers.isEmpty ? .claude : providers[index % providers.count]
            return AgentSetupConfig(
                name: name,
                provider: provider,
                workingDirectory: FileManager.default.homeDirectoryForCurrentUser
            )
        }
    }
    
    private func selectGlobalDirectory() {
        let panel = NSOpenPanel()
        panel.canChooseFiles = false
        panel.canChooseDirectories = true
        panel.allowsMultipleSelection = false
        panel.directoryURL = globalWorkingDirectory
        
        if panel.runModal() == .OK, let url = panel.url {
            globalWorkingDirectory = url
        }
    }
    
    private func selectDirectory(for agentName: String) {
        guard let index = agentConfigs.firstIndex(where: { $0.name == agentName }) else { return }
        
        let panel = NSOpenPanel()
        panel.canChooseFiles = false
        panel.canChooseDirectories = true
        panel.allowsMultipleSelection = false
        panel.directoryURL = agentConfigs[index].workingDirectory
        
        if panel.runModal() == .OK, let url = panel.url {
            agentConfigs[index].workingDirectory = url
        }
    }
    
    private func completeSetup() {
        let manager = AgentConfigurationManager.shared
        
        manager.useIndividualProviders = useIndividualProviders
        
        if useIndividualProviders {
            // Save individual configurations
            for config in agentConfigs {
                let agentConfig = AgentConfiguration(
                    agentName: config.name,
                    provider: config.provider,
                    workingDirectory: config.workingDirectory.path
                )
                manager.setConfiguration(agentConfig, for: config.name)
            }
        } else {
            // Save global configuration
            manager.globalProvider = globalProvider
            manager.globalWorkingDirectory = globalWorkingDirectory
            
            // Create default configs for all agents using global settings
            manager.createDefaultConfigurations(for: agentConfigs.map { $0.name })
        }
        
        manager.hasCompletedSetup = true
        onComplete()
    }
    
    private func skipSetup() {
        let manager = AgentConfigurationManager.shared
        
        // Use defaults
        manager.useIndividualProviders = false
        manager.globalProvider = .firstAvailable
        manager.globalWorkingDirectory = FileManager.default.homeDirectoryForCurrentUser
        
        manager.createDefaultConfigurations(for: ["Sherlock", "Dumbledore"])
        manager.hasCompletedSetup = true
        
        onComplete()
    }
}

#Preview {
    SetupView {
        print("Setup complete")
    }
    .frame(width: 600, height: 500)
}
