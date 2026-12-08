# Dead Point

Breve subtítulo o frase descriptiva del juego.

## Integrante

| Callahuara Abel Alex | 839 |

## Capturas o GIFs

![Captura 1 - Gameplay / Exploración]([ruta/a/captura1.png])
*Descripción breve de la primera captura o GIF (por ejemplo: combate o navegación por el nivel).*

![Captura 2 - Combate / UI / Niveles]([ruta/a/captura2.gif])
*Descripción breve de la segunda captura o GIF (por ejemplo: indicador de alerta o pantallas de estado).*

## Descripción del Juego

* **Género:** Acción / Supervivencia en 3D (ajusta según corresponda).
* **Historia:** Resumen breve de la ambientación, el objetivo del jugador y la progresión entre niveles (`Level01`, `Level02`, etc.).
* **Consignas opcionales implementadas:** Resumen general de las dos consignas opcionales elegidas y cómo aportan al gameplay.

## Ficha Técnica

* **Motor:** Unity [Versión de Unity, ej. Unity 6]
* **Pipeline de Renderizado:** URP (Universal Render Pipeline) / HDRP *(indica el que uses)*
* **Lenguaje:** C#
* **Plataforma objetivo:** Windows (PC)

## Guía de Controles

| Acción | Tecla / Control |
| :--- | :--- |
| Movimiento | `W`, `A`, `S`, `D` / Flechas |
| Saltar | `Espacio` |
| Ataque / Interacción | `Click Izquierdo` / `[Tecla asignada]` |
| Pausa | `Esc` |

## Arquitectura del Proyecto

Breve explicación de la organización y responsabilidad de los scripts principales:

* **`GameManager`:** Administra el flujo de estados (`Start`, `Playing`, `Paused`, `Victory`, `GameOver`), `Time.timeScale`, estado del cursor y condiciones de victoria/derrota.
* **`UiManager`:** Sincroniza los paneles de UI (`tutorialPanel`, `hudPanel`, `pausePanel`, `victoryPanel`, `gameOverPanel`) según los cambios de estado del juego.
* **`ActionManager`:** Centraliza eventos globales de acciones (`OnPlayerJump`, `OnPlayerAttack`, `OnEnemyAttack`) para desacoplar gameplay de audio y otros sistemas.
* **`AudioManager`:** Escucha eventos de `ActionManager`, reproduce efectos mediante `AudioMixer` y reconecta controles de volumen/mute (`Slider` y `Toggle`) al cargar escenas.
* **`PlayerMovement` y `PlayerAttack`:** Controlan el desplazamiento del jugador, el salto y los ataques, apoyándose en datos de `PlayerStats`.
* **`EnemyMovement`, `EnemyAttack` y `EnemySpawner`:** Gestionan la detección con `NavMeshAgent`, persecución, ataque y generación de oleadas/enemigos según `EnemyStats`.
* **`HealthSystem`:** Registra entidades, aplica daño, gestiona muertes y notifica eliminaciones al flujo del juego.

## Detalle de Módulos Opcionales

### 1. Sistema de Feedback Visual y Notificación de IA (Billboard)
* **Qué hace:** Muestra un indicador visual sobre la cabeza de los enemigos orientado hacia la cámara (*Billboard*) que cambia o se activa según el estado de la IA (persecución/alerta o aturdido).
* **Cómo está implementado:** Contenedor con `SpriteRenderer` posicionado sobre el enemigo, script de orientación a cámara en `LateUpdate` y actualización de visibilidad/estado desde `EnemyMovement`.

### 2. [Nombre de la Segunda Consigna Opcional]
* **Qué hace:** [Describe brevemente qué aporta al jugador y al sistema].
* **Cómo está implementado:** [Indica los scripts, componentes o eventos involucrados].
