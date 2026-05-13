# Integration & Testing Checklist

## Pre-Integration Checklist

### Code Review
- [ ] All new files compile without errors
- [ ] All modified files maintain backward compatibility
- [ ] No breaking changes to existing APIs
- [ ] Code follows project style guidelines
- [ ] Documentation is complete and accurate

### Dependencies
- [ ] No new external dependencies added
- [ ] Uses only existing frameworks (SwiftUI, AppKit, Foundation)
- [ ] Compatible with minimum deployment target

### File Checklist
New files to add to Xcode project:
- [ ] `AgentConfiguration.swift`
- [ ] `SetupWindowController.swift`
- [ ] `CONFIGURATION_FEATURE.md` (documentation)
- [ ] `USER_GUIDE.md` (documentation)
- [ ] `CHANGES_SUMMARY.md` (documentation)
- [ ] `ARCHITECTURE.md` (documentation)

Modified files to review:
- [ ] `AgentSession.swift`
- [ ] `ClaudeSession.swift`
- [ ] `CodexSession.swift`
- [ ] `CopilotSession.swift`
- [ ] `GeminiSession.swift`
- [ ] `WalkerCharacter.swift`
- [ ] `LilAgentsApp.swift`
- [ ] `LilAgentsController.swift`

## Build & Compilation

### Build Steps
- [ ] Clean build folder (Cmd+Shift+K)
- [ ] Build project (Cmd+B)
- [ ] No compiler errors
- [ ] No compiler warnings (or documented if unavoidable)
- [ ] Archive builds successfully

### Swift Version
- [ ] Code is compatible with project's Swift version
- [ ] Uses appropriate Swift concurrency patterns
- [ ] No deprecated API usage

## Functional Testing

### First Launch Experience
- [ ] App launches without crash
- [ ] Setup window appears automatically
- [ ] Setup window is centered on screen
- [ ] All UI elements are visible and styled correctly
- [ ] Provider detection completes successfully
- [ ] Available providers are correctly identified
- [ ] Unavailable providers show installation instructions

### Setup Window - Global Mode
- [ ] Toggle defaults to OFF (global mode)
- [ ] Provider picker shows all providers
- [ ] Available providers are selectable
- [ ] Unavailable providers are disabled/grayed
- [ ] Working directory shows home directory by default
- [ ] "Choose..." button opens directory picker
- [ ] Directory picker navigates correctly
- [ ] Selected directory updates in UI
- [ ] "Continue" button saves configuration
- [ ] "Skip Setup" uses sensible defaults
- [ ] Window closes after setup

### Setup Window - Individual Mode
- [ ] Toggle switches to ON (individual mode)
- [ ] UI shows per-agent configuration sections
- [ ] Each agent section shows provider picker
- [ ] Each agent section shows directory picker
- [ ] Different providers can be selected per agent
- [ ] Different directories can be selected per agent
- [ ] "Continue" saves individual configurations
- [ ] Window closes after setup

### Menu Bar - Global Mode
- [ ] Menu bar icon appears
- [ ] Sherlock menu item toggles visibility
- [ ] Dumbledore menu item toggles visibility
- [ ] Sounds toggle works
- [ ] Provider menu exists
- [ ] Provider submenu shows all providers
- [ ] Current provider has checkmark
- [ ] Available providers are enabled
- [ ] Unavailable providers are disabled
- [ ] Configuration menu item exists
- [ ] Configuration shortcut (Cmd+,) works
- [ ] Size menu works
- [ ] Style menu works
- [ ] Display menu works
- [ ] Quit works

### Menu Bar - Individual Mode
- [ ] Sherlock submenu appears
- [ ] Sherlock provider selection works
- [ ] Sherlock directory change works
- [ ] Dumbledore submenu appears
- [ ] Dumbledore provider selection works
- [ ] Dumbledore directory change works
- [ ] Provider menu shows Configuration only
- [ ] Configuration opens setup window

### Character Behavior
- [ ] Characters appear on screen
- [ ] Walking animations work
- [ ] Characters stay on dock area
- [ ] Clicking character opens popover
- [ ] Popover shows terminal UI
- [ ] Terminal shows correct provider name
- [ ] Terminal accepts input

### Session Creation - Global Mode
- [ ] Both characters use global provider
- [ ] Both characters use global directory
- [ ] Sessions start successfully
- [ ] Sessions execute in correct directory
- [ ] Changing global provider updates both characters
- [ ] Sessions restart with new provider
- [ ] Previous chat visible in UI

### Session Creation - Individual Mode
- [ ] Each character uses its own provider
- [ ] Each character uses its own directory
- [ ] Sessions start independently
- [ ] Changing one character doesn't affect other
- [ ] Sessions execute in correct directories
- [ ] Both sessions can run simultaneously

### Provider Switching
- [ ] Switching provider terminates old session
- [ ] UI clears appropriately
- [ ] New session starts
- [ ] New provider is indicated in UI
- [ ] Character remains visible during switch
- [ ] No crashes during switch
- [ ] Menu checkmark updates

### Working Directory
- [ ] Directory picker shows file system
- [ ] Can navigate to any accessible directory
- [ ] Selected directory is used by CLI
- [ ] File operations happen in correct directory
- [ ] Relative paths work correctly
- [ ] Shell commands execute in correct directory
- [ ] Directory persists across sessions

### Configuration Persistence
- [ ] Settings save to UserDefaults
- [ ] Quitting and relaunching preserves settings
- [ ] Global mode preference persists
- [ ] Individual mode preference persists
- [ ] Provider selections persist
- [ ] Working directories persist
- [ ] hasCompletedSetup persists

### Notifications
- [ ] Configuration changes post notifications
- [ ] UI updates in response to notifications
- [ ] No crashes from notification handling

## Edge Cases & Error Handling

### Provider Errors
- [ ] No providers installed - shows error
- [ ] Provider binary not in PATH - shows installation instructions
- [ ] Provider crashes - shows error in terminal
- [ ] Provider not responding - timeout handled
- [ ] Invalid provider in config - falls back to default

### Directory Errors
- [ ] Directory doesn't exist - fallback to home
- [ ] Directory not accessible - shows error
- [ ] Directory deleted while app running - handled gracefully
- [ ] No read permission - error shown
- [ ] No write permission - CLI operations fail gracefully

### Configuration Errors
- [ ] Corrupted UserDefaults - uses defaults
- [ ] Invalid JSON in config - uses defaults
- [ ] Missing config keys - uses defaults
- [ ] Configuration load failure - shows setup

### Rapid Changes
- [ ] Switching providers rapidly doesn't crash
- [ ] Changing directories rapidly doesn't crash
- [ ] Toggling mode rapidly works correctly
- [ ] Menu updates correctly during rapid changes

### Multi-Character Scenarios
- [ ] Both characters visible and working simultaneously
- [ ] Different messages to each character
- [ ] Both terminals update independently
- [ ] No cross-contamination of sessions
- [ ] Both can execute commands at same time

## Performance Testing

### Startup Performance
- [ ] App launches in reasonable time (<3 seconds)
- [ ] Provider detection doesn't block UI
- [ ] Setup window appears promptly
- [ ] Characters appear without delay

### Runtime Performance
- [ ] Menu interactions are instant
- [ ] Provider switching is fast
- [ ] Directory changes don't lag
- [ ] Configuration saves are quick
- [ ] No memory leaks
- [ ] CPU usage is reasonable

### Memory
- [ ] Memory usage is stable
- [ ] No leaks in session creation/destruction
- [ ] Configuration manager doesn't leak
- [ ] Setup window releases when closed

## Compatibility Testing

### macOS Versions
- [ ] Works on minimum supported macOS version
- [ ] Works on latest macOS version
- [ ] SwiftUI features available on all targets
- [ ] File picker works on all versions
- [ ] UserDefaults compatible

### System Configurations
- [ ] Works with no providers installed
- [ ] Works with one provider installed
- [ ] Works with all providers installed
- [ ] Works with custom PATH
- [ ] Works with restricted permissions

### Existing User Migration
- [ ] Users with existing preferences migrate smoothly
- [ ] Old provider settings respected
- [ ] No data loss
- [ ] Setup shown once for migration
- [ ] Can continue using app without reconfiguration

## UI/UX Testing

### Setup Window UX
- [ ] Clear instructions
- [ ] Logical flow
- [ ] All options accessible
- [ ] Installation instructions helpful
- [ ] Can complete setup in <1 minute
- [ ] Skip option is obvious
- [ ] Window can be closed and reopened

### Menu UX
- [ ] Menu organization is logical
- [ ] Individual vs global mode clear
- [ ] Provider names recognizable
- [ ] Directory paths readable
- [ ] Checkmarks indicate current selection
- [ ] Disabled items have visual indication

### Terminal UX
- [ ] Terminal shows which provider is active
- [ ] Working directory is indicated somewhere
- [ ] Errors are visible and readable
- [ ] Provider switch is smooth
- [ ] No confusing states

### Visual Polish
- [ ] Setup window looks professional
- [ ] Proper spacing and alignment
- [ ] System fonts used appropriately
- [ ] Colors follow system theme
- [ ] Icons are clear (if any)
- [ ] Animations are smooth

## Documentation Testing

### README Accuracy
- [ ] USER_GUIDE.md matches implementation
- [ ] Installation instructions are correct
- [ ] Use cases are realistic
- [ ] Troubleshooting steps work
- [ ] FAQ answers are accurate

### Code Documentation
- [ ] ARCHITECTURE.md matches actual architecture
- [ ] CONFIGURATION_FEATURE.md is complete
- [ ] CHANGES_SUMMARY.md lists all changes
- [ ] Code comments are accurate
- [ ] API usage examples work

## Accessibility

### VoiceOver
- [ ] Setup window is navigable with VoiceOver
- [ ] Menu items are announced correctly
- [ ] Buttons have accessible labels
- [ ] Directory picker is accessible

### Keyboard Navigation
- [ ] Can tab through setup window
- [ ] Return key activates Continue
- [ ] Escape key activates Cancel/Skip
- [ ] Cmd+, opens configuration
- [ ] Menu keyboard shortcuts work

## Security & Privacy

### File System Access
- [ ] Only accesses selected directories
- [ ] No unauthorized file access
- [ ] Directory picker enforces permissions
- [ ] Sandboxing compatible (if applicable)

### Data Privacy
- [ ] No sensitive data logged
- [ ] Configurations stored locally only
- [ ] No network requests for configuration
- [ ] User data not exposed

## Cleanup & Polish

### Code Quality
- [ ] No TODO comments left unresolved
- [ ] No debug print statements
- [ ] No commented-out code (except documented)
- [ ] Consistent naming conventions
- [ ] Proper access control (private/public)

### User-Facing Strings
- [ ] All strings are user-friendly
- [ ] No typos in UI text
- [ ] Error messages are helpful
- [ ] Terminology is consistent
- [ ] Grammar is correct

### Final Checks
- [ ] Version number updated (if applicable)
- [ ] Changelog updated
- [ ] Screenshots updated (if applicable)
- [ ] Demo video recorded (if applicable)
- [ ] Release notes written

## Regression Testing

### Existing Features Still Work
- [ ] Character animations work
- [ ] Walking behavior unchanged
- [ ] Dock positioning works
- [ ] Popover windows work
- [ ] Terminal input/output works
- [ ] Sounds still play
- [ ] Theme switching works
- [ ] Display selection works
- [ ] Character size changes work
- [ ] Visibility toggles work
- [ ] Onboarding still works

### No New Bugs
- [ ] Characters don't disappear
- [ ] No random crashes
- [ ] No UI glitches
- [ ] No memory issues
- [ ] No performance degradation

## Sign-Off

### Developer Sign-Off
- [ ] I have tested all new features
- [ ] I have reviewed all code changes
- [ ] I have updated documentation
- [ ] I have tested on clean install
- [ ] I am confident this is ready for release

### Reviewer Sign-Off
- [ ] Code review complete
- [ ] All comments addressed
- [ ] Architecture is sound
- [ ] Test coverage is adequate
- [ ] Ready to merge

### QA Sign-Off
- [ ] All test cases pass
- [ ] No critical bugs found
- [ ] Performance is acceptable
- [ ] UX is smooth
- [ ] Ready for production

## Known Issues (if any)

Document any known issues or limitations:

```
1. Issue: [Description]
   Impact: [Low/Medium/High]
   Workaround: [Steps]
   Planned Fix: [Timeline]

2. Issue: [Description]
   Impact: [Low/Medium/High]
   Workaround: [Steps]
   Planned Fix: [Timeline]
```

## Post-Merge Tasks

- [ ] Monitor crash reports
- [ ] Gather user feedback
- [ ] Track GitHub issues
- [ ] Update documentation based on feedback
- [ ] Plan next iteration

---

**Notes:**
- Check off items as you complete testing
- Document any failures with reproduction steps
- File bugs for issues found during testing
- Retest after fixes are applied
