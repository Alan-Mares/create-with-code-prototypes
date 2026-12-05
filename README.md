# Create with Code — Los 5 prototipos

Proyectos de referencia en Unity 6, basados en el curso oficial de Unity Learn Create with Code.
Cada carpeta trae sus scripts en C# y una guía SETUP.md paso a paso en español para armar la escena solo con primitivas, sin assets externos.

## Los 5

1. **Driving Simulator** — Unidad 1, movimiento del jugador
   - Scripts: PlayerController.cs, FollowPlayer.cs
   - Controles: WASD / flechas para manejar

2. **Feed the Animals** — Unidad 2, gameplay básico
   - Scripts: PlayerController.cs, SpawnManager.cs, MoveForward.cs, DestroyOutOfBounds.cs, DetectCollisions.cs
   - Controles: A/D o flechas para moverte, Espacio para lanzar comida

3. **Run and Jump** — Unidad 3, sonido, animación y efectos
   - Scripts: PlayerController.cs, SpawnManager.cs, MoveLeft.cs, RepeatBackground.cs
   - Controles: Espacio para saltar

4. **Sumo Battle** — Unidad 4, mecánicas de gameplay
   - Scripts: PlayerController.cs, Enemy.cs, SpawnManager.cs, RotateCamera.cs
   - Controles: W/S para moverte, A/D para girar la cámara

5. **Quick Click** — Unidad 5, interfaz de usuario
   - Scripts: GameManager.cs, Target.cs, DifficultyButton.cs
   - Controles: clic en los objetivos verdes, evita los rojos

## Cómo usarlos

1. Abre Unity Hub con Unity 6.
2. Crea un proyecto 3D nuevo por cada prototipo (o uno solo con 5 escenas).
3. Copia la carpeta Scripts de ese prototipo a Assets/Scripts.
4. Sigue su SETUP.md para crear los GameObjects, tags y prefabs.
5. Dale Play.

Referencia del curso: https://learn.unity.com/course/create-with-code
