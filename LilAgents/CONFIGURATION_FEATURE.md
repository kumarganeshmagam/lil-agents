# Per-Agent Provider Configuration Feature

## Overview

This feature allows each lil agent (character) to connect to different AI providers (Claude, Codex, Copilot, Gemini) and work in different directories. Users can configure this either globally (all agents use the same provider) or individually (each agent has its own provider).

## Key Components

### 1. AgentConfiguration.swift
- **AgentConfiguration**: Stores per-agent configuration including provider and working directory
- **AgentConfigurationManager**: Singleton that manages all agent configurations
  - Supports both global and individual provider modes
  - Persists configurations to UserDefaults
  - Provides easy access to provider and working directory for each agent

### 2. SetupWindowController.swift
- **SetupWindowController**: Window controller for first-run setup
- **SetupView**: SwiftUI view that provides:
  - Toggle between global and individual provider modes
  - Provider selection (shows only available providers)
  - Working directory selection for each agent or globally
  - Installation instructions for unavailable providers
  - Skip option for users who want defaults

### 3. Updated Session Management

All session classes now support a `workingDirectory` property:
- `ClaudeSession`
- `CodexSession`
- `CopilotSession`
- `GeminiSession`

The `AgentSession` protocol now includes:
```swift
var workingDirectory: URL { get set }
```

### 4. Updated WalkerCharacter

Each character now:
- Gets its provider from `AgentConfigurationManager`
- Gets its working directory from `AgentConfigurationManager`
- Passes the working directory to sessions when creating them
- Updates configuration when provider or directory changes

### 5. Enhanced Menu Bar

The menu now includes:
- **Individual Agent Menus** (when using individual providers):
  - Per-agent provider selection
  - Per-agent working directory selection
- **Global Provider Menu** (when using global provider):
  - Shared provider selection for all agents
- **Configuration Menu Item**:
  - Opens the setup window to reconfigure settings
  - Keyboard shortcut: Cmd+,

## User Experience Flow

### First Launch

1. App detects available providers
2. Setup window appears automatically
3. User chooses:
   - **Global mode**: All agents use the same provider and directory
   - **Individual mode**: Each agent has its own provider and directory
4. User selects working directory (defaults to home directory)
5. Configuration is saved

### Subsequent Launches

- Characters use their saved configurations
- Users can access Configuration from the menu bar to change settings
- Individual provider mode shows per-agent menus
- Global mode shows a single provider menu

### Configuration Changes

When changing providers or directories:
- Active sessions are terminated
- UI is cleared
- New sessions are created with updated configuration
- Characters remain visible and can be interacted with immediately

## Technical Details

### Configuration Storage

Configurations are stored in `UserDefaults` with these keys:
- `agentConfigurations`: JSON array of all agent configurations
- `hasCompletedAgentSetup`: Boolean indicating first-run completion
- `useIndividualProviders`: Boolean for mode selection
- `globalProvider`: String for global provider selection
- `globalWorkingDirectory`: String path for global directory

### Configuration Updates

The app listens to `Notification.Name.agentConfigurationChanged` to respond to configuration changes. This allows:
- Menu updates when settings change
- Session recreation when needed
- UI synchronization

### Provider Detection

Providers are detected by searching for their CLI binaries in:
- Shell PATH
- `~/.local/bin`
- `~/.npm-global/bin`
- `/usr/local/bin`
- `/opt/homebrew/bin`

### Working Directory Usage

Each session process is launched with:
```swift
proc.currentDirectoryURL = workingDirectory
```

This ensures that:
- File operations happen in the correct directory
- Shell commands execute in the right context
- Each agent can work on different projects simultaneously

## Configuration Modes

### Global Mode (Default)

**When to use:**
- All agents should use the same AI provider
- All agents work on the same project
- Simpler setup and management

**Behavior:**
- Single provider menu in menu bar
- All characters share provider and directory
- Changing settings affects all agents

### Individual Mode

**When to use:**
- Different agents should use different providers (e.g., one uses Claude, another uses Copilot)
- Agents work on different projects or directories
- Maximum flexibility needed

**Behavior:**
- Per-agent submenus in menu bar
- Each character has independent settings
- Changing one agent doesn't affect others

## API Usage

### Getting Configuration

```swift
// Get provider for an agent
let provider = AgentConfigurationManager.shared.provider(for: "Sherlock")

// Get working directory for an agent
let workingDir = AgentConfigurationManager.shared.workingDirectory(for: "Sherlock")

// Get full configuration
let config = AgentConfigurationManager.shared.configuration(for: "Sherlock")
```

### Updating Configuration

```swift
// Update individual agent configuration
var config = AgentConfigurationManager.shared.configuration(for: "Sherlock")
config.provider = AgentProvider.claude.rawValue
config.workingDirectory = "/Users/me/project"
AgentConfigurationManager.shared.setConfiguration(config, for: "Sherlock")

// Update global settings
AgentConfigurationManager.shared.useIndividualProviders = false
AgentConfigurationManager.shared.globalProvider = .claude
AgentConfigurationManager.shared.globalWorkingDirectory = URL(fileURLWithPath: "/Users/me/project")
```

### Creating Sessions with Configuration

```swift
// Characters automatically use their configured working directory
let session = provider.createSession(workingDirectory: character.workingDirectory)
```

## Future Enhancements

Potential improvements:
1. **Project Presets**: Save and load complete configurations for different projects
2. **Environment Variables**: Per-agent environment variable configuration
3. **Provider-Specific Settings**: Advanced settings for each provider (model selection, temperature, etc.)
4. **Working Directory History**: Quick access to recently used directories
5. **Multi-Window Support**: Different agents in different Spaces with appropriate directories
6. **Auto-Detection**: Detect git repositories and suggest them as working directories
7. **Import/Export**: Share configurations between machines

## Migration

For users upgrading from previous versions:
- Old provider settings are respected but migrated to new system
- First setup window appears once to confirm/update settings
- Existing UserDefaults keys are preserved for compatibility
- No data loss occurs during migration

## Testing Recommendations

1. Test with multiple providers installed
2. Test with only one provider available
3. Test switching between global and individual modes
4. Test directory selection with various paths
5. Test session behavior with different working directories
6. Test menu updates when configuration changes
7. Test first-run experience
8. Test configuration persistence across app restarts
