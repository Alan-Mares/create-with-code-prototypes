# Sumo Battle — Guía de montaje en Unity 6

Prototipo 4 de Create with Code. Solo se usan primitivas de Unity, sin assets externos.

## 1. Crear el proyecto

1. Abre Unity Hub > New project.
2. Elige la plantilla **3D** (Core o URP).
3. Nombre: `SumoBattle`. Unity 6, ubicación a tu elección.
4. Crea la escena y guárdala como `SumoBattle` en `Assets/Scenes/`.
5. Copia la carpeta `Scripts/` de este prototipo a `Assets/Scripts/`.

## 2. Crear las etiquetas (Tags)

1. Selecciona cualquier GameObject > Inspector > Tag > Add Tag.
2. Crea las etiquetas:
   - `Enemy`
   - `Powerup`

## 3. Crear los materiales (opcional, para distinguirlos)

En `Assets/` crea 3 materiales (clic derecho > Create > Material):
- `Red` — Color rojo, para los enemigos.
- `Yellow` — Color amarillo, para el powerup.
- `Blue` — Color azul, para el jugador (opcional).

## 4. La isla flotante

1. Hierarchy > clic derecho > 3D Object > Cylinder.
2. Nombre: `Island`.
3. Transform:
   - Position: `(0, 0, 0)`
   - Rotation: `(0, 0, 0)`
   - Scale: `(10, 0.5, 10)`
4. Deja su Box Collider / Mesh Collider por defecto. Es el suelo: si un enemigo o el jugador caen de aquí, caen al vacío.

## 5. El jugador

1. Hierarchy > clic derecho > 3D Object > Sphere.
2. Nombre exacto: `Player` (el script `Enemy.cs` lo busca por este nombre con `GameObject.Find("Player")`).
3. Transform:
   - Position: `(0, 1, 0)`
   - Scale: `(1, 1, 1)`
4. Material: `Blue` (opcional).
5. Add Component > Rigidbody:
   - Mass: `1`
   - Use Gravity: activado
   - Freeze Rotation: marca X y Z (para que la esfera no ruede de lado sin control).
6. Add Component > `PlayerController` (el script de `Scripts/PlayerController.cs`).
   - Speed: `5`
   - Powerup Strength: `15`
   - Has Powerup: desactivado al inicio

### 5.1 Indicador de powerup

1. Clic derecho sobre `Player` > 3D Object > Sphere.
2. Nombre: `Powerup Indicator`.
3. Transform (local, relativo al jugador):
   - Position: `(0, -0.5, 0)`
   - Scale: `(1.2, 0.6, 1.2)`
4. Material: `Yellow` (opcional).
5. Desactívalo en el Inspector (la casilla junto al nombre) para que no se vea al inicio.
6. Selecciona `Player` y arrastra `Powerup Indicator` al campo **Powerup Indicator** del `PlayerController`.

## 6. El Focal Point y la cámara

1. Hierarchy > clic derecho > Create Empty.
2. Nombre exacto: `Focal Point` (el script `PlayerController.cs` lo busca por este nombre).
3. Transform: Position `(0, 0, 0)`, Rotation `(0, 0, 0)`, Scale `(1, 1, 1)`.
4. Add Component > `RotateCamera` (el script de `Scripts/RotateCamera.cs`).
   - Rotation Speed: `100`
5. Arrastra la `Main Camera` dentro de `Focal Point` en la Hierarchy, para que sea su hija.
6. Selecciona la `Main Camera` y pon su Transform local:
   - Position: `(0, 7, -10)`
   - Rotation: `(30, 0, 0)`
   - Scale: `(1, 1, 1)`
7. La cámara gira alrededor de la isla cuando mueves el ratón / teclas A y D, y el jugador se mueve siempre hacia donde mira la cámara.

## 7. El enemigo (prefab)

1. Hierarchy > clic derecho > 3D Object > Sphere.
2. Nombre: `Enemy`.
3. Tag: `Enemy`.
4. Transform:
   - Position: `(0, 1, 5)`
   - Scale: `(1, 1, 1)`
5. Material: `Red`.
6. Add Component > Rigidbody (Mass `1`, Use Gravity activado).
7. Add Component > `Enemy` (el script de `Scripts/Enemy.cs`).
   - Speed: `3`
8. Arrastra `Enemy` desde la Hierarchy a la carpeta `Assets/` (o a `Assets/Prefabs/`) para crear el prefab.
9. Borra el `Enemy` que quedó en la escena: el `SpawnManager` lo va a instanciar en cada oleada.

## 8. El powerup (prefab)

1. Hierarchy > clic derecho > 3D Object > Sphere.
2. Nombre: `Powerup`.
3. Tag: `Powerup`.
4. Transform:
   - Position: `(0, 1, -3)`
   - Scale: `(0.5, 0.5, 0.5)`
5. Material: `Yellow`.
6. En su Sphere Collider marca **Is Trigger**.
7. No le pongas Rigidbody: el jugador ya tiene uno y eso basta para detectar el trigger.
8. Arrastra `Powerup` desde la Hierarchy a `Assets/` (o a `Assets/Prefabs/`) para crear el prefab.
9. Borra el `Powerup` que quedó en la escena: el `SpawnManager` lo va a instanciar cuando se acabe una oleada.

## 9. El Spawn Manager

1. Hierarchy > clic derecho > Create Empty.
2. Nombre: `Spawn Manager`.
3. Transform: Position `(0, 0, 0)`.
4. Add Component > `SpawnManager` (el script de `Scripts/SpawnManager.cs`).
5. En el Inspector, arrastra:
   - **Enemy Prefab:** el prefab `Enemy` de `Assets/`.
   - **Powerup Prefab:** el prefab `Powerup` de `Assets/`.
   - Spawn Range: `9`
   - Wave Number: `1`

## 10. Resumen de la escena

| GameObject | Tipo | Componentes | Valores clave |
|---|---|---|---|
| Island | Cylinder | Collider | Position (0, 0, 0), Scale (10, 0.5, 10) |
| Player | Sphere | Rigidbody, PlayerController | Position (0, 1, 0), Speed 5, Powerup Strength 15 |
| Powerup Indicator | Sphere (hijo de Player) | — | Position (0, -0.5, 0), desactivado al inicio |
| Focal Point | Empty | RotateCamera | Position (0, 0, 0), Rotation Speed 100 |
| Main Camera | Camera (hija de Focal Point) | Camera | Position local (0, 7, -10), Rotation (30, 0, 0) |
| Enemy (prefab) | Sphere | Rigidbody, Enemy, Tag Enemy | Speed 3, material rojo |
| Powerup (prefab) | Sphere | Sphere Collider (Is Trigger), Tag Powerup | Scale (0.5, 0.5, 0.5), material amarillo |
| Spawn Manager | Empty | SpawnManager | Enemy Prefab, Powerup Prefab, Spawn Range 9, Wave 1 |

## 11. Probar el juego

1. Pulsa **Play**.
2. Debe aparecer 1 enemigo (oleada 1).
3. Mueve al jugador con **W / S** o **flechas arriba / abajo** para empujarlo.
4. Gira la cámara con **A / D** o **flechas izquierda / derecha**.
5. Cuando derribes al enemigo de la isla, empieza la oleada 2 con 2 enemigos y aparece un powerup amarillo.
6. Recoge el powerup: el indicador amarillo aparece bajo el jugador y durante 7 segundos, al chocar con un enemigo, lo lanzas lejos con un impulso.
7. Si el jugador cae de la isla, detén el juego y vuelve a pulsar Play. Los enemigos se destruyen solos al caer por debajo de `y = -10`.

## 12. Errores comunes

- **El jugador no se mueve:** revisa que `Focal Point` se llame exactamente así (con espacio y mayúsculas) y que la cámara sea hija suya.
- **Los enemigos no persiguen al jugador:** revisa que el jugador se llame exactamente `Player`.
- **El powerup no se recoge:** revisa que tenga el Tag `Powerup`, que su Collider tenga **Is Trigger** y que el jugador tenga Rigidbody.
- **El enemigo no sale despedido:** revisa que tenga el Tag `Enemy` y que el powerup se haya recogido (indicador amarillo visible).
- **No aparece la oleada 2:** el `SpawnManager` solo genera la siguiente oleada cuando `Enemy` llega a 0; un enemigo caído tarda un momento en destruirse al bajar de `y = -10`.
