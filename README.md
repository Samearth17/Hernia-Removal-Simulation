# Hernia-Removal-Simulation

A high-fidelity Virtual Reality (VR) surgical training simulator built with Unity. This project focuses on interactive medical procedures, specifically focusing on incision and stitching mechanics within a realistic operating room environment.

## Features

- **Realistic Operating Room**: Includes detailed assets of a hospital operating room environment.
- **Interactive Layers**: Simulation of multiple flesh layers that can be cut through sequentially.
- **Surgical Instruments**:
  - **Scalpel**: Functional tool for making incisions and revealing deeper layers.
  - **Needle/Stitch**: Logic for closing wounds and managing layer visibility.
  - **Syringe, Trays, and more**: A collection of high-quality 3D medical assets.
- **VR Integration**: Built using the **Unity XR Interaction Toolkit**, supporting standard VR interaction patterns (grabbing, triggers, etc.).
- **Performance Optimized**: Uses the **Universal Render Pipeline (URP)** for smooth performance on standalone VR hardware.

## Project Structure

- **Assets/Scenes**: Contains the main `hosp.unity` scene.
- **Assets/Scripts**: Core logic for surgical interactions (`incision.cs`, `stitch.cs`).
- **Assets/Prefabs**: Ready-to-use surgical tools and environment pieces.
- **Assets/XR**: Configuration for VR hardware and controllers.

## Requirements

- **Unity Version**: 2022.3 LTS or later (Recommended)
- **XR Hardware**: Meta Quest (2/3/Pro), HTC Vive, or any OpenXR compatible headset.
- **Input System**: Unity Input System package.

## Getting Started

1. Clone the repository.
2. Open the project in Unity Hub.
3. Ensure the **XR Plugin Management** is configured for your specific headset (e.g., OpenXR or Oculus).
4. Open the `hosp` scene located in `Assets/`.
5. Press **Play** to test in the editor (using the XR Device Simulator) or build to your VR device.

## Controls

- **Grab**: Use the grip button on your VR controller to pick up instruments.
- **Incision**: Touch the surgical area with the scalpel while the trigger is pressed.
- **Stitch**: Use the needle tool to interact with the layers to "close" them.

---
*Note: This project is a prototype for educational purposes and is not intended for actual medical training without expert supervision.*
