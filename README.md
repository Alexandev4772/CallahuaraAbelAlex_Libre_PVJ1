# Dead Point

Breve subtítulo o frase descriptiva del juego.

## Integrante

| Callahuara Abel Alex | 839 |

## Capturas

<img src= "https://github.com/Alexandev4772/CallahuaraAbelAlex_Libre_PVJ1/blob/db4710dc75929a4e0a2d171e4667bfe37c744c09/ReadmeContent/Menu.png">

<img src= "https://github.com/Alexandev4772/CallahuaraAbelAlex_Libre_PVJ1/blob/db4710dc75929a4e0a2d171e4667bfe37c744c09/ReadmeContent/Battle.png">

## Descripción del Juego

* **Género:** Acción / Supervivencia en 3D (ajusta según corresponda).
* **Historia:** Eres el ultimo superviviente de los ataques de los zombies, no seas el ultimo en caer
* **Consignas opcionales implementadas:** Sistema de señalizacion del enemigo con Billboard

## Ficha Técnica

* **Motor:** Unity 6
* **Pipeline de Renderizado:** URP / HDRP 
* **Lenguaje:** C#
* **Plataforma objetivo:** Web (itch.io)

## Guía de Controles

| Acción | Tecla / Control |
| :--- | :--- |
| Movimiento | `W`, `A`, `S`, `D`|
| Saltar | `Espacio` |
| Ataque / Interacción | `Click Izquierdo` |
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

## Detalle del Módulo Opcional

### 1. Sistema de Feedback Visual y Notificación de IA (Billboard)
* **Qué hace:** Muestra un indicador visual sobre la cabeza de los enemigos orientado hacia la cámara (*Billboard*) que cambia o se activa según el estado de la IA (persecución/alerta o aturdido).
* **Cómo está implementado:** Contenedor con `SpriteRenderer` posicionado sobre el enemigo, script de orientación a cámara en `LateUpdate` y actualización de visibilidad/estado desde `EnemyMovement`.

