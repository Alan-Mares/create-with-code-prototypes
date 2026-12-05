# Run and Jump — Guía de montaje en Unity 6

Prototipo 3 de Create with Code. Runner infinito en vista lateral: el jugador salta obstáculos que aparecen por la derecha. Solo se usan primitivas de Unity, sin assets externos.

## 1. Crear el proyecto

1. En Unity Hub, crea un proyecto nuevo **3D (URP o Built-in)** en Unity 6, con el nombre `RunAndJump`.
2. Copia la carpeta `Scripts/` de este prototipo dentro de la carpeta `Assets/` del proyecto.
3. Crea una escena nueva y guárdala como `RunAndJump` en `Assets/Scenes/`.

## 2. Crear las etiquetas (Tags)

Ve a **Edit > Project Settings > Tags and Layers** y añade estas etiquetas:

| Tag | Uso |
|---|---|
| `Ground` | Suelo |
| `Obstacle` | Obstáculos |
| `Background` | Fondo que se repite |

## 3. Crear los GameObjects de la escena

### 3.1 Ground (suelo)

1. **GameObject > 3D Object > Plane**. Nómbralo `Ground`.
2. Posición: `(0, 0, 0)`. Escala: `(3, 1, 1)` o más ancha si quieres.
3. En el Inspector, pon su **Tag = Ground**.
4. Su **Box Collider** ya viene por defecto en el Plane. No lo quites.
5. Opcional: cámbiale el color del material a verde para distinguirlo del fondo.

### 3.2 Player (jugador)

1. **GameObject > 3D Object > Cube** (o Sphere). Nómbralo exactamente `Player`.
2. Posición: `(-5, 1, 0)`. Escala: `(1, 1, 1)`.
3. Añade **Rigidbody**: en el Inspector, **Add Component > Rigidbody**.
   - **Use Gravity**: activado.
   - **Freeze Rotation** en X, Y y Z: activado (para que no ruede al chocar).
   - **Constraints > Freeze Position Z**: activado (el juego es 2D en vista lateral).
4. Añade **Audio Source**: **Add Component > Audio Source**. Déjalo sin clip; el script reproduce los sonidos con `PlayOneShot`.
5. Arrastra el script `PlayerController.cs` al `Player`.
6. En el Inspector del `PlayerController` deja estos valores:
   - **Jump Force**: `10`
   - **Gravity Modifier**: `1.5`
   - **Is On Ground**: activado
   - **Game Over**: desactivado
   - **Explosion Particle**, **Dirt Particle**, **Jump Sound** y **Crash Sound**: vacíos por ahora (ver paso 6). El juego funciona sin ellos gracias a las comprobaciones de nulo del código.

### 3.3 Background (fondo)

1. **GameObject > 3D Object > Plane**. Nómbralo `Background`.
2. Posición: `(0, 0, 5)`. Rotación X: `90` (plano vertical, de cara a la cámara). Escala: `(50, 1, 10)` o la que cubra la vista.
3. Pon su **Tag = Background**.
4. Añade **Box Collider**: **Add Component > Box Collider**. Su tamaño (`size.x`) define el ancho de repetición.
5. Arrastra los scripts `MoveLeft.cs` y `RepeatBackground.cs` al `Background`.
   - `MoveLeft` detecta el tag `Background` y pone la velocidad en `30` automáticamente.
   - `RepeatBackground` usa el `BoxCollider` para calcular `repeatWidth = size.x / 2`.
6. Opcional: ponle un material de color distinto (por ejemplo, azul claro) para distinguirlo del suelo.

### 3.4 Obstacle (prefab de obstáculo)

1. **GameObject > 3D Object > Cube**. Nómbralo `Obstacle`.
2. Posición: `(25, 0.5, 0)`. Escala: `(1, 1, 1)`.
3. Pon su **Tag = Obstacle**.
4. Añade **Box Collider** (viene por defecto en el Cube). No añadas Rigidbody: el obstáculo no necesita física, solo colisión con el jugador.
5. Arrastra el script `MoveLeft.cs` al `Obstacle`.
   - **Speed**: `15`.
6. Arrastra el `Obstacle` desde la Hierarchy a la carpeta `Assets/Prefabs/` (crea la carpeta si no existe) para convertirlo en prefab.
7. Borra el `Obstacle` de la escena: los obstáculos los creará el `SpawnManager` en tiempo de ejecución.

> Si quieres variedad, duplica el prefab con otra escala (por ejemplo, `(1, 2, 1)`) y guárdalo como `Obstacle_Tall`. En `SpawnManager` solo se usa un prefab; para usar varios, crea una lista en el script o cambia el prefab asignado.

### 3.5 SpawnManager

1. **GameObject > Create Empty**. Nómbralo `SpawnManager`.
2. Posición: `(0, 0, 0)`.
3. Arrastra el script `SpawnManager.cs`.
4. En el Inspector, arrastra el prefab `Obstacle` al campo **Obstacle Prefab**.
   - Posición de aparición: `(25, 0, 0)`.
   - Retraso inicial: `2` segundos.
   - Intervalo: `2` segundos.

## 4. Cámara

1. Selecciona la **Main Camera**.
2. Posición: `(0, 4, -10)`. Rotación: `(0, 0, 0)` (mirando hacia +Z, de frente al jugador y al fondo).
3. Ajusta la posición hasta ver al jugador a la izquierda, el suelo abajo y el fondo detrás.

## 5. Luz

Deja la **Directional Light** por defecto. Si la escena se ve oscura, sube su intensidad a `1`.

## 6. Partículas y sonidos (opcionales)

El código **no se rompe si estos campos están vacíos**: cada uso de partículas y audio tiene una comprobación de nulo. Puedes jugar sin ellos y añadirlos después.

### 6.1 Partícula de polvo (Dirt Particle)

1. Crea un **Particle System**: **GameObject > Effects > Particle System**. Nómbralo `DirtParticle`.
2. Hazlo hijo del `Player` (**arrástralo sobre `Player` en la Hierarchy**).
3. Posición local: `(0, -0.5, 0)`.
4. En el Particle System, desactiva **Play On Awake** si quieres que solo se active al aterrizar (el script llama a `Play()` al tocar el suelo y a `Stop()` al saltar).
5. Arrastra `DirtParticle` al campo **Dirt Particle** del `PlayerController`.

### 6.2 Partícula de explosión (Explosion Particle)

1. Crea otro **Particle System** y nómbralo `ExplosionParticle`.
2. Hazlo hijo del `Player`, posición local `(0, 0, 0)`.
3. Desactiva **Play On Awake**.
4. Arrastra `ExplosionParticle` al campo **Explosion Particle** del `PlayerController`. Se reproduce al chocar con un obstáculo.

### 6.3 Sonidos

1. Importa dos archivos de audio a `Assets/Audio/` (por ejemplo, `jump.wav` y `crash.wav`). Puedes usar los de la librería de Unity o cualquier archivo `.wav` / `.mp3`.
2. En el `PlayerController` del `Player`, arrastra el clip de salto al campo **Jump Sound** y el de choque al campo **Crash Sound**.
3. El `Audio Source` del `Player` no necesita un clip asignado: el script usa `PlayOneShot`.

## 7. Probar el juego

1. Pulsa **Play**.
2. Pulsa **Espacio** para saltar. Solo salta si está en el suelo (`isOnGround`).
3. Los obstáculos aparecen cada 2 segundos desde la derecha y se mueven a la izquierda.
4. Si chocas con un obstáculo: aparece `Game Over!` en la Consola, se detienen el fondo y los obstáculos, y se reproduce la explosión y el sonido de choque (si están asignados).
5. Pulsa **Play** de nuevo para reiniciar (no hay reinicio automático en este prototipo).

## 8. Valores clave (resumen)

| Objeto | Componente / campo | Valor |
|---|---|---|
| Player | Rigidbody — Use Gravity | Activado |
| Player | Rigidbody — Freeze Rotation | X, Y, Z |
| Player | PlayerController — Jump Force | `10` |
| Player | PlayerController — Gravity Modifier | `1.5` |
| Player | PlayerController — Is On Ground | `true` al inicio |
| SpawnManager | SpawnManager — Spawn Pos | `(25, 0, 0)` |
| SpawnManager | SpawnManager — Start Delay / Repeat Rate | `2` / `2` s |
| Obstacle | MoveLeft — Speed | `15` |
| Background | MoveLeft — Speed | `30` (automático por tag) |
| Obstacle | Destruir si x < | `-15` |
| Background | RepeatBackground — Repeat Width | `BoxCollider.size.x / 2` |

## 9. Errores comunes

- **El jugador no salta**: comprueba que el `Player` se llama exactamente `Player` (el `SpawnManager` y el `MoveLeft` lo buscan por nombre) y que el suelo tiene el tag `Ground`.
- **El jugador atraviesa el suelo**: el `Ground` necesita su collider y el `Player` su Rigidbody.
- **No aparecen obstáculos**: comprueba que el prefab está asignado en el campo **Obstacle Prefab** del `SpawnManager`.
- **El fondo no se repite**: el `Background` necesita un `BoxCollider` y el tag `Background`, además del script `RepeatBackground`.
- **El juego no se detiene al chocar**: el obstáculo necesita el tag `Obstacle` y un collider; el `Player` necesita el script `PlayerController`.
