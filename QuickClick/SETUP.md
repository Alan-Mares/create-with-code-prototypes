# Quick Click — Guía de montaje (Unity 6)

Prototipo 5 de 5 de Unity Learn *Create with Code* — Unidad 5: Interfaz de usuario.

Solo se usan primitivas 3D, UI de Unity y TextMeshPro. No hace falta descargar ningún asset.

## 1. Requisitos

- Unity 6 (Unity Hub > Installs).
- Proyecto nuevo con la plantilla **3D**.
- Escena nueva: `File > New Scene > Basic (Built-in)` y guárdala como `QuickClick` en `Assets/Scenes/`.

## 2. Preparar TextMeshPro

1. En la jerarquía, crea un objeto de texto TMP (por ejemplo, en el paso 6) o ve a `Window > TextMeshPro > Import TMP Essential Resources` y pulsa **Import**.
2. La primera vez que crees un texto TextMeshPro, Unity pedirá importar los recursos esenciales: acepta.

## 3. Cámara

Selecciona **Main Camera** en la jerarquía:

| Campo | Valor |
|---|---|
| Position | `(0, 0, -10)` |
| Rotation | `(0, 0, 0)` |
| Projection | Orthographic |
| Size | `5` |
| Background | un color oscuro, por ejemplo `(0.1, 0.1, 0.15, 1)` |

Con cámara ortográfica de tamaño 5, el área visible es aproximadamente X de -8,9 a 8,9 e Y de -5 a 5, así que los objetivos que aparecen entre X -4..4 e Y -3..3 quedan dentro de la pantalla.

## 4. Etiquetas (Tags) Good y Bad

1. Selecciona cualquier GameObject, en el Inspector pulsa **Tag > Add Tag...**.
2. Añade las etiquetas `Good` y `Bad`.

## 5. Objetivos (prefabs con primitivas)

Crea los objetivos directamente en la escena y luego arrástralos a `Assets/Prefabs/` para convertirlos en prefabs. Después bórralos de la escena: el `GameManager` los instanciará.

### 5.1 Good Target (esfera verde, 1 punto)

| GameObject | Componente / valor |
|---|---|
| `Good Target` | `GameObject > 3D Object > Sphere`, Scale `(1, 1, 1)`, Position `(0, 0, 0)`, Tag `Good` |
| `Good Target` | Material nuevo `Good Material`, color verde `(0, 0.8, 0, 1)` |
| `Good Target` | Script `Target`: Point Value `1`, Speed `2`, Explosion Particle (ver paso 5.3) |
| `Good Target` | Collider: `Sphere Collider` (lo trae la esfera por defecto, necesario para `OnMouseDown`) |

### 5.2 Bad Target (cubo rojo, fin del juego si haces clic)

| GameObject | Componente / valor |
|---|---|
| `Bad Target` | `GameObject > 3D Object > Cube`, Scale `(1, 1, 1)`, Position `(0, 0, 0)`, Tag `Bad` |
| `Bad Target` | Material nuevo `Bad Material`, color rojo `(0.9, 0, 0, 1)` |
| `Bad Target` | Script `Target`: Point Value `0`, Speed `2.5`, Explosion Particle (ver paso 5.3) |
| `Bad Target` | Collider: `Box Collider` (lo trae el cubo por defecto) |

Si quieres más variedad, duplica el objetivo bueno y cambia el color y el `Point Value` a `2` (por ejemplo, una esfera amarilla pequeña, Scale `0.7`).

### 5.3 Partícula de explosión (opcional, pero recomendada)

1. `GameObject > Effects > Particle System`, nómbralo `Explosion Particle`.
2. En el Inspector, en el módulo principal: `Duration 0.5`, `Looping` desactivado, `Start Lifetime 0.5`, `Start Speed 5`, `Start Size 0.3`, `Start Color` naranja.
3. En `Emission`: `Rate over Time 0`, añade un **Burst** de 20 partículas.
4. En `Shape`: `Sphere`, `Radius 0.1`.
5. Arrastra el sistema a `Assets/Prefabs/` para hacer un prefab y bórralo de la escena.
6. En cada prefab de objetivo, arrastra este prefab al campo **Explosion Particle** del script `Target`.

Si no quieres partículas, deja el campo vacío: el script comprueba que no sea nulo antes de instanciarlo.

## 6. Game Manager

1. En la jerarquía: `Create > Create Empty`, nómbralo exactamente **`Game Manager`**.
2. Añade el script `GameManager.cs`.
3. En el Inspector del `Game Manager`, configura:

| Campo | Valor |
|---|---|
| Time Remaining | `60` |
| Spawn Rate | `1` |
| Target Prefabs (Size) | `2` (o `3` si creaste el tercer objetivo) |
| Target Prefabs > Element 0 | Prefab `Good Target` |
| Target Prefabs > Element 1 | Prefab `Bad Target` |
| Score Text | arrastra el texto `Score Text` (paso 7) |
| Timer Text | arrastra el texto `Timer Text` (paso 7) |
| Game Over Text | arrastra el texto `Game Over Text` (paso 7) |
| Restart Button | arrastra el botón `Restart Button` (paso 7) |
| Title Screen | arrastra el GameObject `Title Screen` (paso 7) |

El nombre debe ser exactamente `Game Manager`, porque `Target.cs` y `DifficultyButton.cs` lo buscan con `GameObject.Find("Game Manager")`.

## 7. Canvas y UI

1. `GameObject > UI > Canvas`. Deja el `Canvas Scaler` en `Scale With Screen Size`, Reference Resolution `(1920, 1080)`.
2. Dentro del Canvas crea los siguientes objetos:

### 7.1 Score Text

- `GameObject > UI > Text - TextMeshPro`, nómbralo `Score Text`.
- Texto inicial: `Score: 0`.
- Anchor: arriba a la izquierda. Position aproximada `(-800, 480, 0)` con resolución 1920x1080, o ajústalo con el ancla superior izquierda y un margen de 20 px.
- Font Size `36`, color blanco.

### 7.2 Timer Text

- `GameObject > UI > Text - TextMeshPro`, nómbralo `Timer Text`.
- Texto inicial: `Time: 60`.
- Anchor: arriba a la derecha.
- Font Size `36`, color blanco.

### 7.3 Game Over Text

- `GameObject > UI > Text - TextMeshPro`, nómbralo `Game Over Text`.
- Texto: `Game Over`.
- Anchor: centro de la pantalla.
- Font Size `72`, color rojo, alineación centrada.
- **Desactívalo** en el Inspector (la casilla junto al nombre): el `GameManager` lo activa al terminar el juego.

### 7.4 Restart Button

- `GameObject > UI > Button - TextMeshPro`, nómbralo `Restart Button`.
- Texto del botón (objeto hijo `Text (TMP)`): `Restart`.
- Anchor: centro, debajo del texto de Game Over (por ejemplo, Y -100 respecto al centro).
- **Desactívalo** en el Inspector: el `GameManager` lo activa al terminar el juego.
- No hace falta conectar su `On Click` en el Inspector: `GameManager.Start()` ya añade `RestartGame` como listener. No añadas otro para no recargar la escena dos veces.

### 7.5 Title Screen

- `GameObject > UI > Panel`, nómbralo `Title Screen`, que ocupe toda la pantalla (anchors estirados a los bordes).
- Dentro del panel, crea un texto `Title Text` (TextMeshPro): `Quick Click`, Font Size `72`, centrado, arriba del panel.
- Dentro del panel, crea 3 botones (`GameObject > UI > Button - TextMeshPro`):

| Botón | Texto | Componente DifficultyButton |
|---|---|---|
| `Easy Button` | `Easy` | Difficulty `1` |
| `Medium Button` | `Medium` | Difficulty `2` |
| `Hard Button` | `Hard` | Difficulty `3` |

Para cada botón de dificultad:

1. Añade el script `DifficultyButton.cs` al botón.
2. En el Inspector, deja **Difficulty** en `1`, `2` o `3` según el botón.
3. Arrastra el objeto `Game Manager` al campo **Game Manager** del script (si lo dejas vacío, el script lo busca solo por nombre al iniciar).
4. Conecta el clic: en el componente `Button`, en **On Click (+)** arrastra el propio botón, elige `DifficultyButton > OnClick()`. Hazlo una sola vez por botón.

El `Title Screen` debe estar **activado** al empezar: el `GameManager` lo oculta cuando se pulsa una dificultad.

## 8. Scripts

Copia la carpeta `Scripts/` de este prototipo a `Assets/Scripts/` de tu proyecto de Unity:

- `Scripts/GameManager.cs`
- `Scripts/Target.cs`
- `Scripts/DifficultyButton.cs`

No renombres los archivos ni las clases: el nombre del archivo debe coincidir con el de la clase.

## 9. Probar el juego

1. Pulsa **Play**.
2. Verás la pantalla de título con `Easy`, `Medium` y `Hard`.
3. Pulsa una dificultad: desaparece el título y empiezan a aparecer objetivos desde abajo.
4. Haz clic en las esferas verdes para sumar puntos. No hagas clic en los cubos rojos: terminan el juego.
5. Cuando el temporizador llegue a `0`, aparece `Game Over` y el botón `Restart`.
6. Pulsa `Restart` para recargar la escena y volver a la pantalla de título.

## 10. Problemas habituales

| Síntoma | Causa probable / solución |
|---|---|
| No aparece ningún objetivo | El `Game Manager` no tiene prefabs en **Target Prefabs**, o no se pulsó ninguna dificultad. |
| El clic no suma puntos | El objetivo no tiene Collider, o el `Game Manager` no se llama exactamente `Game Manager`, o el juego no está activo. |
| `Game Over` visible desde el inicio | El objeto `Game Over Text` o `Restart Button` no se desactivó antes de pulsar Play. |
| El texto se ve borroso o con un error rosa | Falta importar los recursos esenciales de TextMeshPro (paso 2). |
| El botón de dificultad no hace nada | Falta conectar `On Click > DifficultyButton.OnClick()` o el campo **Game Manager** está vacío y el objeto no se llama `Game Manager`. |
| Los objetivos salen fuera de la pantalla | Revisa que la cámara sea ortográfica, Size `5`, Position `(0, 0, -10)`. |
