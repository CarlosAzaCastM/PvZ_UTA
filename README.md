<p align="center"><img src="docs/logo.svg" alt="PvZ_UTA" width="120"></p>

# PvZ_UTA

Recreación escolar de Plants vs. Zombies desarrollada en Unity con C#: defiende el jardín colocando plantas que generan soles y disparan guisantes contra las oleadas de zombis.

![Unity](https://img.shields.io/badge/Unity-6000.0.51f1-000000?style=flat-square&logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white)

## Características principales

- Escenas de menú inicial (`Assets/Scenes/MenuIncial.unity`), partida (`Assets/PlantasvsZombies.unity` / `SampleScene`) y pantallas de opciones y Game Over (`MenuInicial.cs`, `MenuOpciones.cs`, `MenuGameOver.cs`).
- Plantas implementadas en `Assets/Scripts/`: girasol que genera soles (`GirasolScript.cs`, `girasolSolSpawner.cs`), lanzaguisantes (`LanzaGuisanteScript.cs`, `guisanteSpawnerScript.cs`, `guisanteScript.cs`) y nuez defensiva (`ChessaNuezScript.cs`).
- Sistema de cartas para colocar plantas con arrastrar y soltar (`Card.cs`, `CardDropArea.cs`, `ICardDropArea.cs`).
- Generación de soles y de zombis (`SolSpawnerScript.cs`, `SolScript.cs`, `zombieSpawnScript.cs`, `ZombieController.cs`) y podadora como última defensa (`PodadoraController.cs`).
- Lógica central de partida en `LogicScript.cs`, con animaciones, sprites e imágenes propios en `Assets/Animations/`, `Assets/Sprites/` y `Assets/Imagenes/`.
- Paquetes de Unity declarados en `Packages/manifest.json`: Input System, Universal Render Pipeline (URP), TextMesh Pro / uGUI, Timeline y Visual Scripting, entre otros.

## Tech Stack

- **Motor:** Unity 6000.0.51f1 (versión registrada en `ProjectSettings/ProjectVersion.txt`).
- **Lenguaje:** C# (scripts en `Assets/` y `Assets/Scripts/`).
- **Render / UI:** Universal Render Pipeline, uGUI y TextMesh Pro.

## Instalación y uso

1. Clona el repositorio.
2. Ábrelo con Unity Hub usando la versión del editor indicada en `ProjectSettings/ProjectVersion.txt` (6000.0.51f1) o una compatible, dejando que Unity restaure los paquetes de `Packages/manifest.json`.
3. Abre la escena del menú inicial en `Assets/Scenes/` y pulsa Play en el editor.

```bash
git clone https://github.com/CarlosAzaCastM/PvZ_UTA.git
```

> Proyecto académico de recreación; Plants vs. Zombies es una marca de sus respectivos propietarios.
