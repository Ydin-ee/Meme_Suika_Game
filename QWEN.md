# Qwen Code Context: Watermelon Game Unity Project

## Project Overview

This directory contains a Unity 2D project named "Watermelon game". The project is configured to use the Universal Render Pipeline (URP) and includes standard 2D Unity packages such as `com.unity.2d.sprite`, `com.unity.2d.tilemap`, and `com.unity.inputsystem`. The Unity editor version used for this project is `6000.1.10f1`.

Key configuration files:
- `.gitignore`: Standard Unity git ignore setup.
- `ProjectSettings/ProjectVersion.txt`: Defines the Unity editor version.
- `ProjectSettings/EditorBuildSettings.asset`: Indicates the main scene is `Assets/Scenes/SampleScene.unity`.
- `Packages/manifest.json`: Lists the project's dependencies.

## Building and Running

As this is a Unity project, building and running it requires the Unity Editor.

1.  **Open Project:** Open the Unity Hub, click "Add", and select this project directory (`D:\unity\Watermelon game`). Then, open the project with the correct Unity Editor version (2025.1.0f1 or compatible).
2.  **Run in Editor:** Once the project is loaded in the Unity Editor, you can run it directly by clicking the Play button.
3.  **Build:** To create a standalone build, go to `File > Build Settings`, select your target platform, and click `Build`.

There are no command-line build scripts found in the project root.

## Development Conventions

This project is a standard Unity 2D project. Development conventions will follow typical Unity practices:

*   **Assets:** All game assets (scenes, scripts, sprites, etc.) are stored within the `Assets` folder.
*   **Scenes:** Game scenes are located in `Assets/Scenes`. The main scene is `SampleScene.unity`.
*   **Scripts:** C# scripts are typically placed in `Assets/Scripts` (though this folder doesn't exist yet, it's the standard location).
*   **Packages:** Dependencies are managed via the Unity Package Manager, defined in `Packages/manifest.json`.
*   **Version Control:** The `.gitignore` file is configured for Unity projects, ignoring temporary and generated files.

The project uses the Universal Render Pipeline (URP) for rendering and the new Input System for handling user input.

## Design Principles

The project aims to adhere to the following design principles to ensure code quality, maintainability, and scalability:

1.  **Modularity**
    *   Each module has a clear responsibility and role, minimizing dependencies on other modules.
2.  **Separation of Concerns**
    *   Each class and component is designed to have one clear responsibility.
    *   Example: `GameFlowManager` manages game state, `PlayerCharacterController` controls player movement.
3.  **Loose Coupling**
    *   An event-driven architecture is used to reduce direct references between components.
    *   Communication leverages Unity Events.
4.  **Extensibility**
    *   Designed to make adding new features easy by using abstract classes and interfaces.
    *   Code reuse and extension are supported through inheritance.
5.  **Reusability**
    *   Common functionalities are defined as base classes or interfaces for reuse across different parts.
    *   Data configuration reuse is achieved using `ScriptableObjects`.
6.  **Maintainability**
    *   Clear coding conventions are applied (e.g., PascalCase, camelCase, prefixes).
    *   Principles like KISS (Keep It Simple, Stupid), YAGNI (You Aren't Gonna Need It), and DRY (Don't Repeat Yourself) are adhered to.

These principles are intended to enhance code readability, maintainability, and extensibility, thereby improving development productivity and project management efficiency.

## Implementation Progress

As of 2025-08-21, the following core systems have been implemented:

### EventBus System
- `EventBase.cs`: The abstract base class for all events.
- `EventBus.cs`: The core static class that manages subscriptions and publishing for generic event types.
- `EventBusExample.cs`: An example demonstrating how to define an event, publish it from a `ScoreManager`, and subscribe to it in a `ScoreDisplay`.
- Additional events: `GameStateChangedEvent.cs`, `ScoreChangedEvent.cs`

### Fruit System
- `FruitType.cs`: Enum representing different types of fruits in the game.
- `FruitData.cs`: ScriptableObject to hold data for each fruit type.
- `FruitDatabase.cs`: Singleton service to manage fruit data.
- `FruitObject.cs`: MonoBehaviour for fruit objects in the game, handling physics, visuals, and interaction with other fruits.
- `FruitSpawner.cs`: System responsible for spawning fruits at the top of the game field.

### Game Management
- `GameManager.cs`: Main game manager that controls the overall game flow and state.

### UI System
- `UIManager.cs`: Manages the game UI, including score display and game state notifications.

The initial project structure and core gameplay systems have been set up according to the Game Design Document. The TODO list has been updated to reflect the current progress.