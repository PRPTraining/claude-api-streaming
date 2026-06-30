# Claude API Streaming Examples

Three implementations of a streaming CLI chat app using the [Anthropic API](https://docs.anthropic.com/), each in a different language. All three projects work identically: you type a question, Claude's response streams back token-by-token in real time, and you type `quit` to exit.

---

## Prerequisites

All projects require an **Anthropic API key**. Set it as an environment variable before running any project:

```bash
# macOS / Linux
export ANTHROPIC_API_KEY=your_api_key_here

# Windows (Command Prompt)
set ANTHROPIC_API_KEY=your_api_key_here

# Windows (PowerShell)
$env:ANTHROPIC_API_KEY="your_api_key_here"
```

---

## Projects

### Python — `Python-Claude-Streaming/`

**Requirements:** Python 3.14+, [uv](https://docs.astral.sh/uv/)

**Dependency:** `anthropic >= 0.111.0`

**Setup & Run:**

```bash
cd Python-Claude-Streaming

# Install dependencies
uv sync

# Run
uv run main.py
```

**Key files:**
- [main.py](Python-Claude-Streaming/main.py) — CLI entry point and input loop
- [claude_streamer.py](Python-Claude-Streaming/claude_streamer.py) — streaming logic using `client.messages.stream()`

---

### .NET — `DotNet-Claude-Streaming/`

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

**Dependency:** `Anthropic` NuGet package v12.31.0

**Setup & Run:**

```bash
cd DotNet-Claude-Streaming

# Restore packages and run
dotnet run --project DotNet-Claude-Streaming
```

**Key files:**
- [Program.cs](DotNet-Claude-Streaming/DotNet-Claude-Streaming/Program.cs) — CLI entry point and input loop
- [ClaudeStreamer.cs](DotNet-Claude-Streaming/DotNet-Claude-Streaming/ClaudeStreamer.cs) — streaming logic using `client.Messages.CreateStreaming()`

---

### Java — `Java-Claude-Streaming/`

**Requirements:** Java 21+, [Maven](https://maven.apache.org/)

**Dependency:** `anthropic-java` v2.2.0

**Setup & Run:**

```bash
cd Java-Claude-Streaming

# Compile and run
mvn compile exec:java -Dexec.mainClass="com.prpcoding.Main"

# Or build a JAR first
mvn package
java -jar target/Java-Claude-Streaming-1.0-SNAPSHOT.jar
```

**Key files:**
- [Main.java](Java-Claude-Streaming/src/main/java/com/prpcoding/Main.java) — CLI entry point and input loop
- [ClaudeStreamer.java](Java-Claude-Streaming/src/main/java/com/prpcoding/ClaudeStreamer.java) — streaming logic using `client.messages().createStreaming()`

---

## How It Works

Each project follows the same pattern:

1. Read the `ANTHROPIC_API_KEY` environment variable
2. Accept user input from the terminal
3. Call the Anthropic API with streaming enabled, using the `claude-sonnet-4-6` model
4. Print each text chunk to the console as it arrives (max 1024 tokens per response)
5. Loop until the user types `quit`
