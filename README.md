# Strataverse

A voxel/terrain game built in **Godot** using **C#**.

## Getting Started

### Running from Source Code
1. Make sure **Godot** (Mono / .NET C# edition) and **.NET / C#** are installed on your system.
2. Open the project folder in Godot.
3. Build the C# solution inside Godot before running the game.

### Running the Executable
* **Windows:** Run the executable file as normal.
* **Linux:** Use the Linux release files (`x86_64` binary together with the `.sh` and `.pck` files).

## Current Status

* **Status:** Feature-complete for now (paused due to other projects; bug fixes will be made if issues arise).

### Project Structure & Systems
* **Block System (`Block.cs`):** Custom Godot `Resource` (`[GlobalClass]`) storing block properties such as `name`.
* **Texture Atlas & Block Management (`BlockManager.cs`):** Reads atlas data from a JSON file (`meta` dimensions and `frames`), calculates normalized UV coordinates (`0.0` to `1.0`) via `Rect2`, and provides them through `GetUvsForBlock(string blockname)`.
* **Chunk & Mesh Generation (`Chunk.cs`):** Generates block/terrain data and builds face meshes (`CreateFaceMesh`) connected to the `BlockManager`.

### Development Progress
* **Block Resources & Naming:** Standardized the `name` property in `Block.cs` and added string normalization via `.ToLower().Trim()` and `Path.GetFileNameWithoutExtension(...)`.
* **Dictionary & Lookup Checks:** Built the `BlockUVs` dictionary, added console logging (`GD.Print` / `GD.PrintErr`) to inspect loaded keys and requested block names, and connected `GetUvsForBlock` to mesh creation.
* **Version Snapshot:** Rolled back to a previous working baseline to keep the codebase clean.

## Tech Stack

* **Engine:** Godot Engine (Mono / .NET C#)
* **Language:** C#

## Controls (Keybindings)

### Movement
* **Move Forward:** `W`
* **Move Backward:** `S`
* **Move Left:** `A`
* **Move Right:** `D`
* **Jump:** `Space`
* **Sprint:** `Left Shift`
* **Crouch / Sneak:** `Left Ctrl`

### Camera & Interaction
* **Look Around:** `Mouse Movement`
* **Break Block / Primary Action:** `Left Mouse`
* **Place Block / Secondary Action:** `Right Mouse`

### Menu & System
* **Inventory:** `E`
* **Pause:** `Esc`
* **Debug / Console / Fullscreen:** `F3`

## License

This project is licensed under the [MIT License](LICENSE).
