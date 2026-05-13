import Foundation

/// Configuration for individual agents (lil characters)
struct AgentConfiguration: Codable {
    var agentName: String
    var provider: AgentProvider.RawValue
    var workingDirectory: String?
    var customSettings: [String: String]
    
    init(agentName: String, provider: AgentProvider = .claude, workingDirectory: String? = nil) {
        self.agentName = agentName
        self.provider = provider.rawValue
        self.workingDirectory = workingDirectory
        self.customSettings = [:]
    }
    
    var resolvedProvider: AgentProvider {
        AgentProvider(rawValue: provider) ?? .claude
    }
    
    var resolvedWorkingDirectory: URL {
        if let workingDirectory = workingDirectory {
            return URL(fileURLWithPath: workingDirectory)
        }
        return FileManager.default.homeDirectoryForCurrentUser
    }
}

/// Manager for all agent configurations
class AgentConfigurationManager {
    static let shared = AgentConfigurationManager()
    
    private let configurationsKey = "agentConfigurations"
    private let hasCompletedSetupKey = "hasCompletedAgentSetup"
    private let useIndividualProvidersKey = "useIndividualProviders"
    private let globalProviderKey = "globalProvider"
    private let globalWorkingDirectoryKey = "globalWorkingDirectory"
    
    private(set) var configurations: [String: AgentConfiguration] = [:]
    
    var hasCompletedSetup: Bool {
        get { UserDefaults.standard.bool(forKey: hasCompletedSetupKey) }
        set { UserDefaults.standard.set(newValue, forKey: hasCompletedSetupKey) }
    }
    
    var useIndividualProviders: Bool {
        get { UserDefaults.standard.bool(forKey: useIndividualProvidersKey) }
        set { 
            UserDefaults.standard.set(newValue, forKey: useIndividualProvidersKey)
            NotificationCenter.default.post(name: .agentConfigurationChanged, object: nil)
        }
    }
    
    var globalProvider: AgentProvider {
        get {
            let raw = UserDefaults.standard.string(forKey: globalProviderKey) ?? "claude"
            return AgentProvider(rawValue: raw) ?? .claude
        }
        set {
            UserDefaults.standard.set(newValue.rawValue, forKey: globalProviderKey)
            NotificationCenter.default.post(name: .agentConfigurationChanged, object: nil)
        }
    }
    
    var globalWorkingDirectory: URL {
        get {
            if let path = UserDefaults.standard.string(forKey: globalWorkingDirectoryKey) {
                return URL(fileURLWithPath: path)
            }
            return FileManager.default.homeDirectoryForCurrentUser
        }
        set {
            UserDefaults.standard.set(newValue.path, forKey: globalWorkingDirectoryKey)
            NotificationCenter.default.post(name: .agentConfigurationChanged, object: nil)
        }
    }
    
    init() {
        loadConfigurations()
    }
    
    // MARK: - Configuration Management
    
    func configuration(for agentName: String) -> AgentConfiguration {
        if useIndividualProviders, let config = configurations[agentName] {
            return config
        }
        // Fallback to global configuration
        return AgentConfiguration(
            agentName: agentName,
            provider: globalProvider,
            workingDirectory: globalWorkingDirectory.path
        )
    }
    
    func setConfiguration(_ config: AgentConfiguration, for agentName: String) {
        configurations[agentName] = config
        saveConfigurations()
        NotificationCenter.default.post(
            name: .agentConfigurationChanged,
            object: nil,
            userInfo: ["agentName": agentName]
        )
    }
    
    func provider(for agentName: String) -> AgentProvider {
        configuration(for: agentName).resolvedProvider
    }
    
    func workingDirectory(for agentName: String) -> URL {
        configuration(for: agentName).resolvedWorkingDirectory
    }
    
    // MARK: - Persistence
    
    private func loadConfigurations() {
        guard let data = UserDefaults.standard.data(forKey: configurationsKey) else { return }
        do {
            let decoder = JSONDecoder()
            let configArray = try decoder.decode([AgentConfiguration].self, from: data)
            configurations = Dictionary(uniqueKeysWithValues: configArray.map { ($0.agentName, $0) })
        } catch {
            print("Failed to load agent configurations: \(error)")
        }
    }
    
    private func saveConfigurations() {
        do {
            let encoder = JSONEncoder()
            encoder.outputFormatting = .prettyPrinted
            let configArray = Array(configurations.values)
            let data = try encoder.encode(configArray)
            UserDefaults.standard.set(data, forKey: configurationsKey)
        } catch {
            print("Failed to save agent configurations: \(error)")
        }
    }
    
    // MARK: - Setup
    
    func createDefaultConfigurations(for agentNames: [String]) {
        let availableProviders = AgentProvider.allCases.filter { $0.isAvailable }
        
        for (index, name) in agentNames.enumerated() {
            // If we have multiple providers, distribute them across agents
            let provider: AgentProvider
            if useIndividualProviders && availableProviders.count > 1 {
                provider = availableProviders[index % availableProviders.count]
            } else {
                provider = globalProvider
            }
            
            let config = AgentConfiguration(
                agentName: name,
                provider: provider,
                workingDirectory: globalWorkingDirectory.path
            )
            configurations[name] = config
        }
        
        saveConfigurations()
    }
}

// MARK: - Notifications

extension Notification.Name {
    static let agentConfigurationChanged = Notification.Name("AgentConfigurationChanged")
}
