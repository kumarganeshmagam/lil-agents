# Architecture Overview

## System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         lil agents App                          │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  ┌────────────────┐                    ┌────────────────┐      │
│  │  AppDelegate   │───────────────────▶│   Setup UI     │      │
│  │                │  First Launch      │  (SwiftUI)     │      │
│  └────────┬───────┘                    └────────────────┘      │
│           │                                                     │
│           │ Creates                                             │
│           ▼                                                     │
│  ┌────────────────────────────────────────────────┐            │
│  │         LilAgentsController                    │            │
│  │  - Manages characters                          │            │
│  │  - Display link for animations                 │            │
│  │  - Dock integration                            │            │
│  └────────┬───────────────────────────────────────┘            │
│           │                                                     │
│           │ Creates                                             │
│           ▼                                                     │
│  ┌─────────────────────────┬──────────────────────────┐        │
│  │   WalkerCharacter       │   WalkerCharacter        │        │
│  │   "Sherlock"            │   "Dumbledore"           │        │
│  │                         │                          │        │
│  │  - Animation/Video      │  - Animation/Video       │        │
│  │  - Popover Window       │  - Popover Window        │        │
│  │  - Terminal View        │  - Terminal View         │        │
│  └──┬──────────────────────┴───┬───────────────────────┘        │
│     │                          │                                │
│     │ Queries config           │ Queries config                 │
│     ▼                          ▼                                │
│  ┌──────────────────────────────────────────────────┐           │
│  │      AgentConfigurationManager (Singleton)       │           │
│  │                                                  │           │
│  │  Modes:                                          │           │
│  │  ┌─────────────────┐  ┌──────────────────────┐  │           │
│  │  │  Global Mode    │  │  Individual Mode     │  │           │
│  │  │                 │  │                      │  │           │
│  │  │ - One provider  │  │ - Per-agent provider │  │           │
│  │  │ - One directory │  │ - Per-agent directory│  │           │
│  │  └─────────────────┘  └──────────────────────┘  │           │
│  │                                                  │           │
│  │  Stores:                                         │           │
│  │  - AgentConfiguration for each agent            │           │
│  │  - Global settings                              │           │
│  └──────────────────┬───────────────────────────────┘           │
│                     │                                           │
│                     │ Persists to                               │
│                     ▼                                           │
│            ┌─────────────────┐                                  │
│            │  UserDefaults   │                                  │
│            │  (JSON storage) │                                  │
│            └─────────────────┘                                  │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                      Session Layer                              │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  Each WalkerCharacter creates a session based on its config:    │
│                                                                 │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │ Provider:    │  │ Provider:    │  │ Provider:    │  ...    │
│  │  Claude      │  │  Copilot     │  │  Gemini      │         │
│  │              │  │              │  │              │         │
│  │ Directory:   │  │ Directory:   │  │ Directory:   │         │
│  │ ~/project-a  │  │ ~/project-b  │  │ ~/project-c  │         │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘         │
│         │                 │                 │                  │
│         ▼                 ▼                 ▼                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │ClaudeSession │  │CopilotSession│  │GeminiSession │         │
│  │              │  │              │  │              │         │
│  │ - Process    │  │ - Process    │  │ - Process    │         │
│  │ - Working    │  │ - Working    │  │ - Working    │         │
│  │   Directory  │  │   Directory  │  │   Directory  │         │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘         │
│         │                 │                 │                  │
│         ▼                 ▼                 ▼                  │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐         │
│  │ claude CLI   │  │ copilot CLI  │  │ gemini CLI   │         │
│  │ in ~/proj-a  │  │ in ~/proj-b  │  │ in ~/proj-c  │         │
│  └──────────────┘  └──────────────┘  └──────────────┘         │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

## Configuration Flow

### First Launch

```
App Launch
    │
    ├─▶ Detect Providers (async)
    │       │
    │       └─▶ Check PATH for CLIs
    │           (claude, copilot, codex, gemini)
    │
    ├─▶ Check hasCompletedSetup
    │       │
    │       └─▶ NO ──▶ Show Setup Window
    │           │          │
    │           │          ├─▶ User selects mode
    │           │          ├─▶ User selects provider(s)
    │           │          ├─▶ User selects directory(s)
    │           │          └─▶ Save to UserDefaults
    │           │
    │           └─▶ YES ─▶ Load existing config
    │
    └─▶ Start Characters with Configuration
```

### Session Creation

```
Character needs session
    │
    ├─▶ Get provider from AgentConfigurationManager
    │       provider = manager.provider(for: "Sherlock")
    │
    ├─▶ Get working directory from AgentConfigurationManager
    │       workingDir = manager.workingDirectory(for: "Sherlock")
    │
    ├─▶ Create session with provider
    │       session = provider.createSession(workingDirectory: workingDir)
    │
    └─▶ Launch CLI process
            proc.currentDirectoryURL = workingDirectory
            proc.run()
```

### Configuration Update

```
User changes setting
    │
    ├─▶ Update AgentConfiguration
    │       config.provider = newProvider
    │       manager.setConfiguration(config, for: agentName)
    │
    ├─▶ Save to UserDefaults
    │       JSON serialization
    │
    ├─▶ Post notification
    │       NotificationCenter.post(.agentConfigurationChanged)
    │
    └─▶ Character responds
            ├─▶ Terminate old session
            ├─▶ Clear UI
            ├─▶ Create new session
            └─▶ Ready for interaction
```

## Data Flow

### User Input → CLI Response

```
User types message in Terminal
    │
    ├─▶ TerminalView captures input
    │
    ├─▶ WalkerCharacter.session.send(message)
    │
    ├─▶ Session formats message for CLI
    │
    ├─▶ Write to CLI stdin
    │       Process in working directory
    │       CLI has access to files in that directory
    │
    ├─▶ CLI processes request
    │       May use tools: bash, read_file, write_file, etc.
    │       All operations in configured working directory
    │
    ├─▶ CLI writes JSONL to stdout
    │
    ├─▶ Session parses JSONL
    │       onText, onToolUse, onToolResult callbacks
    │
    ├─▶ WalkerCharacter receives callbacks
    │
    └─▶ TerminalView displays output
            Updates UI with streaming text
```

## Menu Structure

### Global Mode

```
Menu Bar Icon
    ├─▶ Sherlock (toggle visibility)
    ├─▶ Dumbledore (toggle visibility)
    ├─▶ ───────────
    ├─▶ Sounds (toggle)
    ├─▶ ───────────
    ├─▶ Provider
    │       ├─▶ Claude ✓
    │       ├─▶ Codex
    │       ├─▶ Copilot
    │       ├─▶ Gemini
    │       ├─▶ ───────────
    │       └─▶ Configuration... (⌘,)
    ├─▶ Size (Large/Medium/Small)
    ├─▶ Style (themes)
    ├─▶ Display (monitor selection)
    ├─▶ ───────────
    └─▶ Quit (⌘Q)
```

### Individual Mode

```
Menu Bar Icon
    ├─▶ Sherlock (toggle visibility)
    ├─▶ Dumbledore (toggle visibility)
    ├─▶ ───────────
    ├─▶ Sounds (toggle)
    ├─▶ ───────────
    ├─▶ Sherlock
    │       ├─▶ Provider
    │       │       ├─▶ Claude ✓
    │       │       ├─▶ Codex
    │       │       ├─▶ Copilot
    │       │       └─▶ Gemini
    │       └─▶ Change Working Directory...
    ├─▶ Dumbledore
    │       ├─▶ Provider
    │       │       ├─▶ Claude
    │       │       ├─▶ Codex
    │       │       ├─▶ Copilot ✓
    │       │       └─▶ Gemini
    │       └─▶ Change Working Directory...
    ├─▶ ───────────
    ├─▶ Provider
    │       └─▶ Configuration... (⌘,)
    ├─▶ Size (Large/Medium/Small)
    ├─▶ Style (themes)
    ├─▶ Display (monitor selection)
    ├─▶ ───────────
    └─▶ Quit (⌘Q)
```

## State Management

```
AgentConfigurationManager
    │
    ├─▶ In-Memory State
    │       ├─▶ configurations: [String: AgentConfiguration]
    │       ├─▶ useIndividualProviders: Bool
    │       ├─▶ globalProvider: AgentProvider
    │       └─▶ globalWorkingDirectory: URL
    │
    ├─▶ Persistent State (UserDefaults)
    │       ├─▶ "agentConfigurations" → JSON
    │       ├─▶ "useIndividualProviders" → Bool
    │       ├─▶ "globalProvider" → String
    │       ├─▶ "globalWorkingDirectory" → String
    │       └─▶ "hasCompletedAgentSetup" → Bool
    │
    └─▶ Computed Properties
            ├─▶ configuration(for: String) → AgentConfiguration
            │       Returns individual or global config
            │
            ├─▶ provider(for: String) → AgentProvider
            │       Extracts provider from config
            │
            └─▶ workingDirectory(for: String) → URL
                    Extracts directory from config
```

## Error Handling

```
Provider Not Available
    │
    ├─▶ Setup UI shows "(not installed)"
    ├─▶ Menu items disabled for unavailable providers
    ├─▶ Installation instructions displayed
    └─▶ Fallback to first available provider

Working Directory Not Accessible
    │
    ├─▶ Session uses home directory as fallback
    ├─▶ Error displayed in terminal
    └─▶ User can change via menu

Configuration Load Failure
    │
    ├─▶ Use default configuration
    ├─▶ Show setup window
    └─▶ Log error (doesn't crash)

Session Creation Failure
    │
    ├─▶ Display error in terminal
    ├─▶ Show installation instructions
    └─▶ Character remains visible (no crash)
```

## Extension Points

The architecture is designed for easy extension:

### Adding New Providers
1. Add case to `AgentProvider` enum
2. Implement new session class conforming to `AgentSession`
3. Add to `createSession()` switch
4. Provide installation instructions
5. Done! Menu automatically includes it

### Adding New Configuration Options
1. Add property to `AgentConfiguration`
2. Update `AgentConfigurationManager` getters/setters
3. Add UI in `SetupView`
4. Use in session creation
5. Persist automatically via Codable

### Supporting More Agents
1. Add `WalkerCharacter` instances
2. Configuration system automatically handles them
3. Menu can be extended to include them
4. No changes needed to core architecture
