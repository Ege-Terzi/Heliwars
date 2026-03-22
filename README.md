# 🚁 Heliwars

> **A Samuraicopter combat game built with Unity.**  
> Arcade-style flight, rocket combat, rotor collision damage, local multiplayer support, and mobile-friendly controls.

---

## 🎮 About the Project

**Heliwars** is a fast-paced **2.5D helicopter battle game** developed in **Unity**.  
The game focuses on responsive movement, satisfying combat feedback, and competitive arcade gameplay.

Players control armed helicopters, dodge incoming attacks, fire rockets, and use rotor collisions strategically to defeat opponents.

---

## ✨ Features

### 🚁 Flight & Movement
- Physics-based helicopter movement
- Throttle-driven lift and descent
- Horizontal movement with damping and speed limits
- Dynamic helicopter tilt
- Auto-level stabilization system
- Mid-air flip mechanic

![Hit](https://github.com/user-attachments/assets/06bb0c1d-717f-4027-96a1-d6d90fe98817)


### 💥 Combat
- Rocket launcher system
- Rocket cooldown with UI feedback
- Projectile collision and explosion effects
- Rotor-based collision damage
- Damage zones with multipliers
- Floating damage popup system

![Trim](https://github.com/user-attachments/assets/21ea9f5a-0213-43d8-a7fb-cf9961712872)


### ❤️ Health System
- Health tracking and damage handling
- Real-time health bar updates
- Death explosion effects
- UI masking system for health display

### 🎮 Input Support
- Keyboard controls
- Mobile joystick controls
- Fire / Flip / Hold actions on mobile
- Runtime switching between desktop and mobile input modes

### 🔊 Audio & Feedback
- Rotor sound pitch and volume adjustment
- Rocket audio toggle support
- Hit reactions and knockback feedback
- Particle cleanup system

### ⚙️ Extra Systems
- Main menu UI
- Saved player settings with `PlayerPrefs`
- FPS counter
- Mobile optimization helpers

---

## 🧩 Project Structure

### Core Gameplay
- `HelicopterController.cs` — helicopter movement, throttle, tilt, flip, and stabilization
- `RocketLauncher.cs` — rocket firing, cooldown, and shoot logic
- `RocketProjectile.cs` — projectile hit detection, explosion, and damage
- `RotorDamageDealer.cs` — rotor collision damage logic
- `HelicopterDamageZone.cs` — per-zone damage multiplier system
- `HelicopterHealth.cs` — health, death, and destruction flow
- `HelicopterHitReaction.cs` — force, torque, and visual response after hits

### UI
- `HealthBarMaskUI.cs` — health bar and text updates
- `DamagePopup.cs` — floating damage numbers
- `MainMenuUI.cs` — menu flow, settings, and mode selection
- `FPSCount.cs` — FPS display and lightweight optimization logic

### Mobile / Input
- `MobileHelicopterInput_JoystickPack.cs` — mobile joystick and button input bridge
- `GameBootstrap.cs` — runtime platform/input initialization
- `HoldButton.cs` — hold-based UI button utility

<img width="2026" height="1128" alt="Ekran görüntüsü 2026-03-23 020126" src="https://github.com/user-attachments/assets/7759c659-520a-4a4a-9135-3e490200de21" />

### Visual / Audio
- `HelicopterRotorAudio.cs` — rotor audio behavior
- `RotorSpin.cs` — visual rotor spinning
- `AutoDestroyParticle.cs` — destroys temporary particle objects automatically

### Identity / Metadata
- `HelicopterIdentity.cs` — helicopter metadata, colors, references, and effects

---

## 🕹️ Gameplay Overview

In **Heliwars**, players battle each other using agile helicopter controls and explosive weapon systems.

The core gameplay loop includes:

- staying airborne with precise throttle control
- firing rockets at the right moment
- managing cooldown timing
- using rotor collisions as an offensive tool
- reacting to knockback and momentum during combat

The game is designed to feel **quick, readable, and fun** on both **desktop** and **mobile** platforms.

---

## 📱 Controls

### ⌨️ Desktop
- Move left / right
- Throttle up / down
- Fire rocket
- Auto-level
- Flip

### 📲 Mobile
- Virtual joystick
- Fire button
- Flip button
- Hold-to-auto-level button

---

## 🛠️ Built With

- **Unity**
- **C#**
- **Unity Rigidbody physics**
- **Unity UI**
- **PlayerPrefs**
- **Mobile-friendly input systems**

---

## 🚀 Roadmap

Planned improvements may include:

- More helicopter types
- New maps and arenas
- Additional weapons
- Better VFX and audio polish
- Scoring / match system
- AI improvements
- Expanded game modes
- Online multiplayer support

---

## 🌟 Why Heliwars?

Heliwars was created as a compact but polished action prototype focused on:

- responsive gameplay
- satisfying combat feedback
- simple but expressive mechanics
- platform flexibility
- fast arcade fun

---

## 📌 Repository Description

**A physics-based 2.5D helicopter combat game built with Unity, featuring rocket battles, rotor collision damage, local multiplayer, and mobile-friendly controls.**

---

## 📄 License

This project is licensed under the **MIT License**.  

---

## 🙌 Final Note

Currently, only the local 1v1 game mode is working. Other modes will be added in updates.
If you like the project, consider giving it a ⭐ on GitHub!
