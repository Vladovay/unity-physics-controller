# 🕹️ Advanced 2D Physics Controller for Unity

A highly tunable, physics-based character controller designed for "juicy" platformer movement. Focused on Game Feel and responsiveness.

## ✨ Key Features
*   **Apex Bonus:** Increased air control and acceleration at the peak of a jump for precise landings.
*   **Coyote Time:** Allows players to jump for a few frames after leaving a platform.
*   **Jump Buffering:** Remembers jump inputs made just before landing.
*   **Custom Friction:** Separate acceleration and deceleration logic for ground and air movement.

## 🧠 Core Logic & Math
The movement uses a dynamic speed multiplier based on vertical velocity:
`TargetSpeed = MoveInput * BaseSpeed * (1 + ApexPoint * ApexBonus)`

This ensures the character feels "light" at the top of a jump and "heavy" during fast movement.

## 🛠️ Installation & Usage
1. Drag the `PlayerController.cs` onto your Player GameObject.
2. Ensure you have a `Rigidbody2D` and a `BoxCollider2D` attached.
3. Tweak the movement parameters in the Inspector under the "Movement Settings" header.

## 🏗️ Technical Stack
*   **Engine:** Unity 2022.3+
*   **Language:** C#
*   **Physics:** Rigidbody2D (Linear Velocity)
