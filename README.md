# SurviveOrDie

This project is a Unity game developed as part of my master's thesis at the [University of Zagreb, Faculty of Organization and Informatics, Varaždin](https://www.foi.unizg.hr/).

Survive increasingly difficult waves of zombies on a World War II beach battlefield by collecting resources, managing hunger and thirst, conserving ammunition, and building temporary barricades to prepare for incoming enemies.

## Gameplay Video

[Watch the Gameplay Video on YouTube](https://youtu.be/dz8IBQektM4)

## Screenshots

\<table>   \<tr>     \<td align="center" width="33%">       \<a href="[https://github.com/user-attachments/assets/b235418d-b356-4f03-8b1d-f38ce3a23c36](https://github.com/user-attachments/assets/b235418d-b356-4f03-8b1d-f38ce3a23c36)">         \<img src="[https://github.com/user-attachments/assets/b235418d-b356-4f03-8b1d-f38ce3a23c36](https://github.com/user-attachments/assets/b235418d-b356-4f03-8b1d-f38ce3a23c36)" width="100%" alt="Barricade System">       \</a>       \<br>       \*\*Barricade System\*\*     \</td>     \<td align="center" width="33%">       \<a href="[https://github.com/user-attachments/assets/23b370ba-03fb-42e2-b901-3475addbbfa7](https://github.com/user-attachments/assets/23b370ba-03fb-42e2-b901-3475addbbfa7)">         \<img src="[https://github.com/user-attachments/assets/23b370ba-03fb-42e2-b901-3475addbbfa7](https://github.com/user-attachments/assets/23b370ba-03fb-42e2-b901-3475addbbfa7)" width="100%" alt="Zombie Combat">       \</a>       \<br>       \*\*Zombie Combat\*\*     \</td>     \<td align="center" width="33%">       \<a href="[https://github.com/user-attachments/assets/ef816c6a-1518-4fcb-9894-045c0ee2b3b8](https://github.com/user-attachments/assets/ef816c6a-1518-4fcb-9894-045c0ee2b3b8)">         \<img src="[https://github.com/user-attachments/assets/ef816c6a-1518-4fcb-9894-045c0ee2b3b8](https://github.com/user-attachments/assets/ef816c6a-1518-4fcb-9894-045c0ee2b3b8)" width="100%" alt="Food and Water Resources">       \</a>       \<br>       \*\*Food and Water Resources\*\*     \</td>   \</tr> \</table>

## Technical Features

### Zombie AI & Wave System

- Implemented four-state zombie AI: Roaming, Chasing, Attacking, and Waiting.
- Developed navigation and movement using Unity NavMesh Agents.
- Implemented configurable detection range, movement speeds, attack distance, and damage.
- Developed wave-based enemy spawning, with increasing enemy counts in subsequent waves.
- Added enemy health, damage handling, death animations, and health indicators.

### Weapon System

- Implemented three firing modes: Single, Burst, and Rapid.
- Developed ammunition management, magazine capacity, and reloading.
- Implemented configurable bullet spread and different damage multipliers for hit locations.
- Added raycast-based hit detection, visual bullet tracers, impact effects, and decals.
- Integrated muzzle flash, shell ejection, audio, and camera shake.

### Survival & Resource Systems

- Implemented hunger and thirst mechanics that gradually decrease over time.
- Added health damage when hunger or thirst reaches zero.
- Developed pickup and inventory systems for food, water, ammunition, and wood.
- Implemented temporary barricades that consume wood, block enemy navigation, and can receive damage.

### Other Systems

- Implemented third-person movement, running, jumping, and aiming.
- Integrated camera control and aiming zoom using Cinemachine.
- Developed player and enemy animation systems.
- Implemented object pooling for enemies, bullets, and shell casings.

## Technologies & Tools

- **Engine:** Unity 6
- **Language:** C#
- **Tools:** Visual Studio, Git

## Platforms & Project Status

- **Platform:** Windows PC
- **Status:** Prototype. Core gameplay systems are implemented, but the project requires further development and polish.

## Download & Play

[Download SurviveOrDie for Windows](https://github.com/USERNAME/REPOSITORY/releases/latest](https://github.com/emil2998/SurviveOrDie/releases/tag/v0.1.0-alpha-Windows)

Download the latest release, extract the ZIP archive, and run `SurviveOrDie.exe`.

## Contributors

- **Emil Mihalić** – Sole developer responsible for programming, gameplay systems, UI customization, and technical implementation.

## Assets & Credits

Character models, animations, and other visual assets were sourced from publicly available third-party assets. These assets were integrated into the project and were not created by me.

## License & Copyright

Copyright (c) 2026 Emil Mihalić. All rights reserved.

This repository is publicly available for viewing and evaluation purposes.

The original source code is proprietary. You may not use, copy, modify, reproduce, redistribute, or use any part of the original source code in other projects without prior written permission from the copyright holder.

Third-party assets, including models, animations, textures, audio, and other resources, remain the property of their respective owners and are subject to their original licenses and terms of use.
