# First .NET API: Ollama Integration & Employee Management

A robust, modern .NET 10 Web API demonstration project that bridges local Large Language Model (LLM) capabilities with a structured backend. This project showcases clean code practices, the Repository pattern, and a modular approach to Minimal APIs.

## 🚀 Key Features

- **Local LLM Integration**: Seamlessly connects to [Ollama](https://ollama.com/) to provide AI-powered text generation.
- **Task-Specific AI Endpoints**: Specialized routes for **Summarization** and **Humanization** using pre-configured system prompts.
- **Minimal API Architecture**: High-performance, low-boilerplate routing using the latest .NET features.
- **Clean Code Patterns**: Implementation of Route Groups, Extension Methods, and the Repository Pattern for a maintainable codebase.

## 🛠️ Tech Stack

- **Framework**: .NET 10
- **AI Integration**: Ollama REST API
- **Dependency Injection**: Native .NET DI container
- **Environment Management**: `DotNetEnv` for secure configuration
- **Validation**: Data Annotations with custom validation logic

## 🏗️ Architecture & Design Patterns

### 1. Modular Route Organization

Instead of a bloated `Program.cs`, this project uses **Extension Methods on `RouteGroupBuilder`**. This separates route definitions into logical modules (e.g., `OllamaEndpoints.cs`, `EmployeeEndpoints.cs`), making the API easy to navigate and scale.

### 2. External Service Encapsulation (`OllamaFetcher.cs`)

The logic for communicating with the Ollama API is encapsulated within the `OllamaFetcher` class. This abstracts away HTTP complexities, JSON serialization, and environment-based configuration, providing a clean interface for the endpoint handlers.

### 3. Record Types for DTOs

The project leverages C# **Records** for Request and Response models. This ensures immutability and provides a concise syntax for data transfer objects (DTOs) used in AI interactions.

### 4. Repository Pattern

Employee data is managed through an `EmployeeRepository`, registered as a **Singleton**. This decouples data persistence logic from the API endpoints, facilitating easier testing and future migrations to a database.

## 🤖 Ollama AI Capabilities

The API provides several ways to interact with local models:

| Endpoint            | Method | Description                                                                          |
| :------------------ | :----- | :----------------------------------------------------------------------------------- |
| `/ollama/models`    | `GET`  | Lists all locally available Ollama models.                                           |
| `/ollama/generate`  | `POST` | General purpose generation with support for System Prompts.                          |
| `/ollama/summarize` | `POST` | **Specialized**: Uses a system prompt to transform long text into concise summaries. |
| `/ollama/humanize`  | `POST` | **Specialized**: Rewrites robotic AI text to sound more natural and person-like.     |

### Example: Humanize Endpoint

The `Humanize` endpoint is designed to bridge the gap between AI-generated text and natural human communication. It injects a specific system prompt:

> _"You are a helpful assistant that humanizes text... adding in natural phrasing, filler words, and small imperfections to make it seem less robotic."_

## 🚥 Application Flow

1.  **Initialization**: `Program.cs` loads environment variables (`.env`) and registers core services.
2.  **Routing**: The application maps grouped routes for `/employees` and `/ollama`.
3.  **Data Access**: When an Ollama route is hit, the `OllamaEndpoints` handler invokes the `OllamaFetcher`.
4.  **AI Interaction**: `OllamaFetcher` communicates with the local Ollama instance, handles the response, and returns a structured record to the client.

## 🚦 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.com/) (running locally)

### Configuration

Create a `.env` file in the root directory:

```env
OLLAMA_BASE_URL=http://localhost:11434
```

### Running the API

```bash
dotnet run
```
