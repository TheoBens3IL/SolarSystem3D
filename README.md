# 🌍 Solar System 3D — Simulation temps réel du Système Solaire

> **Simulation 3D interactive du Système Solaire** développée avec Unity (C#), basée sur les **équations de Kepler** pour un mouvement orbital physiquement précis.

[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-black?logo=unity)](https://unity.com)
[![Language](https://img.shields.io/badge/Language-C%23-purple)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Physics](https://img.shields.io/badge/Physics-Kepler%20Equations-blue)]()

---

## 🎯 Aperçu du projet

Ce projet est une **simulation 3D temps réel du Système Solaire** permettant de visualiser les orbites planétaires avec une haute fidélité physique. Chaque planète se déplace selon ses **éléments orbitaux keplériens réels** (données NASA), avec une horloge de simulation configurable permettant d'accélérer ou ralentir l'écoulement du temps.

### Fonctionnalités principales

| Fonctionnalité | Détail |
|---|---|
| 🌌 **Orbites physiques** | Résolution de l'anomalie excentrique par Newton-Raphson (double précision) |
| 🕐 **Horloge de simulation** | Singleton `SimulationClock` — facteur temps configurable (×1 à ×100 000) |
| 🔵 **Tracé des orbites** | `LineRenderer` généré procéduralement à partir des éléments orbitaux |
| 🪐 **Rotation propre** | Axe d'inclinaison (obliquité), rotation prograde/rétrograde, vitesse configurable |
| 📡 **Chargement CSV** | Données planétaires chargées dynamiquement (éléments de Kepler, diamètre, masse) |
| 🎥 **Caméra libre + suivi** | Vol libre (ZQSD + souris) + suivi doux d'une planète avec transition Lerp/Slerp |
| 🖥️ **Panel d'informations** | Affichage dynamique des données planétaires (nom, type, distance en km/UA, diamètre, période) |
| 📐 **Échelle logarithmique** | Compression logarithmique des distances pour une visualisation cohérente à l'écran |
| 🎞️ **Animations UI** | Ouverture/fermeture des panneaux via le système `Animator` Unity |

---

## 🏗️ Architecture technique

```
Assets/Scripts/
├── Back-end/
│   ├── KeplerUtil.cs                # Calculs orbitaux (Newton-Raphson, conversions)
│   ├── PlanetControl.cs             # Mouvement, rotation et mise à l'échelle de chaque planète
│   ├── OrbitDrawer.cs               # Tracé procédural de l'orbite (LineRenderer)
│   ├── PlanetLoader.cs              # Chargement des données planétaires depuis CSV
│   ├── SimulationClock.cs           # Singleton — gestion du temps global de simulation
│   ├── StarControl.cs               # Paramètres physiques de l'étoile centrale (Soleil)
│   ├── ControllCamera.cs            # Caméra libre et mode suivi de planète
│   ├── PlanetClicCameraFollower.cs  # Clic sur planète → transition + délégation suivi
│   ├── PlanetInfoPanel.cs           # Panel UI dynamique d'informations planétaires
│   ├── ManageCameras.cs             # Gestion multi-caméras
│   ├── PlanetIcon.cs                # Icônes 3D des planètes dans l'UI
│   ├── PhysicsConstants.cs          # Constantes physiques (G, μ_Soleil, UA, c, …)
│   └── VisualScale.cs               # Mise à l'échelle visuelle (puissance)
└── UI/
    ├── ManageShooter.cs             # Rotation du modèle 3D au survol UI
    └── OpenPanel.cs                 # Ouverture/fermeture de panels via Animator
```

---

## ⚙️ Mécanique orbitale — Détails techniques

### Éléments de Kepler supportés

| Élément | Symbole | Unité |
|---|---|---|
| Demi-grand axe | *a* | mètres |
| Excentricité | *e* | — |
| Inclinaison | *i* | degrés |
| Longitude du nœud ascendant | *Ω* | degrés |
| Argument du périhélie | *ω* | degrés |
| Anomalie moyenne à l'époque | *M₀* | degrés |

### Pipeline de calcul par frame

```
SimulationClock.SimulationTimeSeconds
        ↓
Δt depuis l'époque (s)
        ↓
M = M₀ + n·Δt            (anomalie moyenne)
        ↓
E = Newton-Raphson(M, e)  (anomalie excentrique — 60 itérations max, tol. = 1e-12)
        ↓
v = atan2(…)              (anomalie vraie)
        ↓
(x, y, z) en mètres       (plan orbital → plan de référence, 3 rotations successives)
        ↓
r_unity = k · ln(1 + α·r) (compression logarithmique pour l'affichage)
        ↓
transform.position
```

---

## 🎮 Contrôles

| Action | Touche / Geste |
|---|---|
| Déplacement | `Z Q S D` ou `W A S D` |
| Montée / Descente | `R` / `F` |
| Rotation de la vue | Clic droit maintenu + souris |
| Zoom | Molette de la souris |
| Changer de caméra | Touches directionnelles |
| Sélectionner une planète | Clic gauche |
| Quitter le suivi | `Z Q S D` / `W A S D` |

---

## 📂 Format des données — `PlanetsData.csv`

```
Name, Mass(kg), Diameter(m), a(m), e, i(deg), Omega(deg), omega(deg), M0(deg), epoch(s), ..., Type
```

Les données planétaires sont chargées dynamiquement au démarrage par `PlanetLoader`, ce qui permet d'ajouter ou modifier des corps célestes **sans recompiler le projet**.

---

## 🛠️ Technologies utilisées

- **Unity** 2022.3+ (Universal Render Pipeline)
- **C#** — architecture orientée composants (MonoBehaviour, Events, Coroutines)
- **Double précision** — calculs keplériens en `double` pour limiter les erreurs numériques sur de grandes distances
- **TextMesh Pro** — rendu de texte UI haute qualité
- **Unity Input System** — nouveau système d'entrées
- **LineRenderer** — dessin procédural des trajectoires orbitales
- **Coroutines C#** — transitions fluides de caméra (Lerp / Slerp)
- **Singleton pattern** — `SimulationClock` pour le temps global de simulation
- **Observer pattern (Events C#)** — notification `OnKeplerElementsUpdated` vers `OrbitDrawer`

---

## 🚀 Démarrage rapide

1. Cloner ce dépôt
2. Ouvrir dans **Unity 2022.3** ou une version ultérieure
3. Charger la scène `Assets/Scenes/SampleScene.unity`
4. Appuyer sur **Play** pour démarrer la simulation

> Les données planétaires sont lues depuis `Assets/Ressources/PlanetsData.csv` au démarrage.

---

## 👨‍💻 Auteur

Développé par **[TheoBens3IL](https://github.com/TheoBens3IL)** — Développeur XR (Unity / C#).

*Ce projet illustre la maîtrise de : simulation physique 3D, architecture logicielle Unity, mathématiques numériques avancées, UI/UX interactif et gestion des performances temps réel.*
