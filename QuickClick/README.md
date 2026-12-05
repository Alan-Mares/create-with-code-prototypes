# Quick Click

Prototipo 5 de 5 de Unity Learn *Create with Code* — Unidad 5: Interfaz de usuario.

Un juego de reflejos: los objetivos suben por la pantalla durante 60 segundos y tienes que hacer clic en los buenos antes de que desaparezcan. Haz clic en un objetivo malo y se acabó el juego.

## Qué se aprende

- Interfaz de usuario (UI) con Canvas y TextMeshPro: puntuación, temporizador, pantalla de título y pantalla de Game Over.
- Entrada con el ratón: `OnMouseDown()` sobre objetos 3D con Collider.
- Temporizador y puntuación: cuenta atrás de 60 segundos y suma de puntos.
- Dificultad: los botones Easy / Medium / Hard cambian la frecuencia de aparición de los objetivos.
- Corrutinas: aparición de objetivos con `SpawnTarget()` mientras el juego está activo.
- Reinicio de escena con `SceneManager.LoadScene()`.

## Controles

- **Ratón:** haz clic en las esferas verdes para sumar puntos.
- **Evita los cubos rojos:** hacer clic en uno termina el juego.
- **Botones:** Easy (dificultad 1), Medium (2) o Hard (3) para empezar; Restart para volver a jugar.

## Archivos incluidos

- `Scripts/GameManager.cs` — estado del juego, puntuación, temporizador de 60 s, aparición de objetivos, Game Over y reinicio.
- `Scripts/Target.cs` — movimiento hacia arriba del objetivo, clic con el ratón, puntos y partícula de explosión.
- `Scripts/DifficultyButton.cs` — botón de dificultad que inicia el juego con `StartGame(difficulty)`.
- `SETUP.md` — guía paso a paso en español para montar la escena en Unity 6 solo con primitivas y UI.

## Cómo usarlo

1. Lee `SETUP.md` y monta la escena en Unity 6.
2. Copia `Scripts/` a `Assets/Scripts/` de tu proyecto.
3. Pulsa Play, elige una dificultad y haz clic en los objetivos verdes.
