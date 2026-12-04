# <img src="src/MyMelodyPacMan/Assets/image/lazo.gif" alt="Lazo" width="70"> My Melody Pac-Man <img src="src/MyMelodyPacMan/Assets/image/myMelody.gif" alt="My Melody" width="100">

Juego arcade inspirado en el clásico Pac-Man, desarrollado como proyecto **Capstone de Programación III**.
My Melody es la protagonista y debe recorrer el laberinto recolectando puntos, frutas y cupcakes mientras
escapa de las Kuromi, que se mueven con comportamientos distintos.

| Menú | Juego |
| --- | --- |
| ![Menú](src/MyMelodyPacMan/Assets/image/menu.png) | ![Juego](src/MyMelodyPacMan/Assets/image/game.png) |

| Puntuaciones | Game Over |
| --- | --- |
| ![Score](src/MyMelodyPacMan/Assets/image/score.png) | ![Game Over](src/MyMelodyPacMan/Assets/image/gameOver.png) |

## Características

- 🎀 My Melody como personaje principal, con animación de boca y rotación según la dirección.
- 🖤 Cuatro Kuromi con IA propia (Blinky, Pinky, Inky y Clyde).
- 🟣 Puntos pequeños (10 pts) y puntos grandes (50 pts) que asustan a los fantasmas.
- 🍓 Frutas (100 pts) y 🧁 cupcakes (200 pts).
- 👻 Comer fantasmas asustados otorga 200, 400, 800 y 1600 puntos.
- ❤️ Sistema de 3 vidas y pantalla de Game Over.
- 🏆 Puntuaciones máximas guardadas en disco y visibles en la pantalla de récords.
- ⬆️ Niveles progresivos: al limpiar el laberinto aparece una **pantalla de nivel completado** con los puntos recolectados y se sube de nivel con el ritmo más rápido.
- ⌨️ Controles con WASD o flechas.
- 🔊 Música de fondo, efecto al comer y opción de silenciar.

## Tecnologías

- **C# 13 / .NET 10**
- **Avalonia UI 12** (XAML, multiplataforma)
- **MVVM** con CommunityToolkit.Mvvm
- **NAudio** para la música y los efectos
- **xUnit** para las pruebas automatizadas

## Estructura del proyecto

```
MyMelodyPacMan.slnx
src/MyMelodyPacMan/
  Models/        GameEngine, Ghost y tipos del mapa
  Services/      AudioService y ScoreService
  ViewModels/    GameViewModel y MainViewModel
  Views/         Ventanas y pantallas en XAML
  Assets/        Imágenes, música y mapas
tests/MyMelodyPacMan.Tests/
```

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)

## Ejecutar

```bash
git clone https://github.com/irina771/my-melody-pacman.git
cd my-melody-pacman
dotnet run --project src/MyMelodyPacMan
```

## Pruebas

```bash
dotnet test MyMelodyPacMan.slnx
```

Las pruebas cubren el motor del juego (movimiento, paredes, puntos, puntos grandes,
subida de nivel y reinicio del mapa) y el guardado de puntuaciones.

## Controles

| Acción | Teclas |
| --- | --- |
| Mover | Flechas o W A S D |
| Silenciar música | Botón de sonido en la barra superior |

## Créditos y licencias

- Código y documentación original: **[MIT](LICENSE)**.
- Assets (personajes **Sanrio**, imágenes, audio, iconos): ver **[CREDITS.md](CREDITS.md)**.
  El icono de aplicación es `src/MyMelodyPacMan/Assets/image/melody-icono.ico`, derivado de `melody-icono.png`.

## Créditos

Proyecto desarrollado por **Irina Domínguez** como parte del Capstone Project de
Programación III (Jala University). Los personajes de Sanrio se usan con fines
educativos y sin ánimo de lucro.
