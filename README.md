# lil-agents

Customizable AI agents for individuals. Not a general-purpose assistant — a personal one that looks, sounds, and feels like you set it up for yourself.

> Status: In active development

## The idea

Most AI assistants are designed to be neutral. lil-agents is designed to be personal. Every aspect of the agent is configurable by the user — not through settings menus, but through natural interaction. Talk to it, and it adapts.

## Features (planned)

**Persona customization**
- Define how the agent responds: tone, verbosity, personality
- Persona persists and evolves through interaction
- Multiple named personas switchable on demand

**Avatar system**
- Custom 2D/3D avatar per agent
- Animated states: thinking, responding, idle, listening
- User-uploadable avatars or generated from description

**Sound profiles**
- Custom voice synthesis per agent
- Configurable response sounds (notification tones, acknowledgement sounds)
- Adjustable speech rate, pitch, and style

**Multi-provider model support**
- Swap the underlying LLM at any time without losing your persona
- Supports: OpenAI, Anthropic Claude, Google Gemini, Ollama (local)
- Per-agent model assignment

**Memory and context**
- Agents remember user preferences across sessions
- Long-term memory via lightweight vector store
- Persona builds through interaction over time

## Planned stack

- **Backend:** Python, FastAPI
- **Frontend:** React, TypeScript, Tailwind CSS
- **AI:** Multi-provider (OpenAI / Claude / Gemini / Ollama)
- **Voice:** ElevenLabs or local TTS
- **Memory:** ChromaDB or LanceDB for per-agent context
- **Avatar:** Ready Player Me or custom SVG animation

## Why this exists

The problem with current AI tools: you configure them once and they stay the same. lil-agents is different — it gets more yours the more you use it. A different model, a different voice, a different name. Your agent, not everyone's.

## Status

- Architecture defined
- Core persona system in design
- Multi-provider routing in progress

Follow development: [github.com/kumarganeshmagam/lil-agents](https://github.com/kumarganeshmagam/lil-agents)

## License

MIT
