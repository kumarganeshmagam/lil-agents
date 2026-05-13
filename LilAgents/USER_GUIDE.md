# Quick Start Guide: Agent Configuration

## What's New?

Your lil agents can now work with different AI providers and in different directories! This means:
- **Sherlock** could use Claude while **Dumbledore** uses Copilot
- Each agent can work in a different project folder
- Or they can all share the same setup (your choice!)

## First Time Setup

When you launch lil agents for the first time, you'll see a setup window:

### Step 1: Choose Your Mode

**Option A: Use the same provider for all agents** (Recommended for most users)
- Toggle OFF "Use different providers for each agent"
- All agents will use the same AI provider
- Simpler to manage

**Option B: Different providers for each agent** (Advanced)
- Toggle ON "Use different providers for each agent"
- Each agent gets its own AI provider
- Maximum flexibility

### Step 2: Select AI Provider(s)

**If using global mode:**
- Choose one provider from the list
- All agents will use this provider

**If using individual mode:**
- Choose a provider for Sherlock
- Choose a provider for Dumbledore
- They can be the same or different

**Note:** Only installed providers are available. If you see "(not installed)" next to a provider, you'll see installation instructions.

### Step 3: Choose Working Directory

This is where your agents will execute commands and access files.

**If using global mode:**
- Click "Choose..." to select a folder
- All agents will work in this folder
- Defaults to your home directory

**If using individual mode:**
- Choose a directory for each agent
- They can work in different projects

### Step 4: Done!

Click "Continue" and start using your agents!

Or click "Skip Setup" to use smart defaults.

## Changing Settings Later

### Menu Bar Access

Click the menu bar icon (walking figure) to access settings:

**In Global Mode:**
- Provider → Choose your AI provider
- Provider → Configuration... (or Cmd+,) → Open full settings

**In Individual Mode:**
- Sherlock → Provider → Choose Sherlock's provider
- Sherlock → Change Working Directory... → Pick Sherlock's folder
- Dumbledore → Provider → Choose Dumbledore's provider
- Dumbledore → Change Working Directory... → Pick Dumbledore's folder
- Provider → Configuration... (or Cmd+,) → Open full settings

## Use Cases

### Use Case 1: Single Project, One Provider
**Setup:** Global mode, one provider, one directory
**Example:** Working on a website, all agents help with the same codebase using Claude

### Use Case 2: Testing Multiple Providers
**Setup:** Individual mode, different providers, same directory
**Example:** Comparing how Claude vs Copilot vs Gemini handle the same project

### Use Case 3: Multiple Projects
**Setup:** Individual mode, same or different providers, different directories
**Example:** Sherlock works on frontend (~/projects/frontend) while Dumbledore works on backend (~/projects/backend)

### Use Case 4: Different Contexts
**Setup:** Individual mode, different providers, different directories
**Example:** Sherlock uses Claude for a Python project, Dumbledore uses Copilot for a JavaScript project

## Tips & Tricks

### Installing Providers

**Claude:**
```bash
curl -fsSL https://claude.ai/install.sh | sh
```

**Copilot:**
```bash
brew install copilot-cli
# or
npm install -g @github/copilot-cli
```

**Codex:**
```bash
npm install -g @openai/codex
```

**Gemini:**
```bash
npm install -g @google/gemini-cli
gemini auth
```

### Switching Providers on the Fly

1. Click menu bar icon
2. Find the agent or global provider menu
3. Select new provider
4. The agent will restart with the new provider
5. No data is lost - history is preserved in the UI

### Changing Working Directories

1. Click menu bar icon
2. Find "Change Working Directory..." for the agent
3. Navigate to your project folder
4. Click "Open"
5. The agent will use this directory for all file operations

### Resetting to Defaults

1. Press Cmd+, to open Configuration
2. Toggle settings to your preference
3. Click "Continue" to save

### Finding Your Project Folders

Common locations:
- `~/Documents` - Your documents folder
- `~/Desktop` - Desktop folder
- `~/Developer` or `~/Projects` - Common development folders
- Any git repository on your Mac

## Troubleshooting

### "Provider not found" Error
**Problem:** The selected provider isn't installed
**Solution:** Follow installation instructions shown in the error message

### Commands Running in Wrong Directory
**Problem:** Working directory is set incorrectly
**Solution:** Change working directory via menu bar

### Agent Won't Start
**Problem:** Provider binary not in PATH
**Solution:** 
1. Check provider is installed: `which claude` (or copilot, codex, gemini)
2. Reinstall provider if needed
3. Restart lil agents app

### Setup Window Not Appearing
**Problem:** Setup was previously completed
**Solution:** Press Cmd+, to open Configuration anytime

### Want to Use Different Providers
**Problem:** All agents using same provider
**Solution:**
1. Open Configuration (Cmd+,)
2. Toggle ON "Use different providers for each agent"
3. Configure each agent separately
4. Click Continue

### Want to Simplify Back to One Provider
**Problem:** Individual mode is too complex
**Solution:**
1. Open Configuration (Cmd+,)
2. Toggle OFF "Use different providers for each agent"
3. Select one provider for all
4. Click Continue

## FAQ

**Q: Can I use different providers for each agent?**
A: Yes! Enable individual mode in Configuration.

**Q: Can each agent work in a different folder?**
A: Yes! In individual mode, set different directories for each agent.

**Q: Do I need all providers installed?**
A: No, just install the ones you want to use.

**Q: Will my agents remember their settings?**
A: Yes, all settings are saved automatically.

**Q: Can I change settings after the first setup?**
A: Yes, press Cmd+, or use the menu bar.

**Q: What happens if I switch providers?**
A: The agent restarts with the new provider. Your chat history in the UI is preserved, but the CLI session is reset.

**Q: Can I have more than 2 agents with different providers?**
A: Currently the app supports 2 agents (Sherlock and Dumbledore), but the configuration system is designed to support more in the future.

**Q: What's the default working directory?**
A: Your home directory (`~`), but you can change this anytime.

**Q: Do changes take effect immediately?**
A: Yes, when you change a provider or directory, it takes effect right away.

## Keyboard Shortcuts

- **Cmd+,** - Open Configuration window
- **Cmd+1** - Toggle Sherlock visibility
- **Cmd+2** - Toggle Dumbledore visibility
- **Cmd+Q** - Quit lil agents

## Advanced Configuration

For developers and power users, configurations are stored in:
- **Location:** UserDefaults (macOS preferences)
- **Format:** JSON for agent configurations
- **Keys:** 
  - `agentConfigurations` - Array of agent configs
  - `useIndividualProviders` - Boolean for mode
  - `globalProvider` - Global provider name
  - `globalWorkingDirectory` - Global directory path

You can view these with:
```bash
defaults read com.yourcompany.lilagents
```

## Getting Help

If you run into issues:
1. Check this guide
2. Verify provider installation
3. Check working directory permissions
4. Try resetting configuration via Cmd+,
5. Restart the app

Enjoy your configurable lil agents! 🎉
