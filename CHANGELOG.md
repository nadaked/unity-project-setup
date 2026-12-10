# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project follows [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.2.0] - 2026-12-10

### Added

- Added `Tools → Setup → Create Hierarchy...` for creating a GameObject hierarchy from pasted tree text.

## [1.1.0] - 2026-12-08

### Added

- Added a `Shaders` folder to the default `_Project` folder structure.

### Planned

* Additional project setup options
* Improved installed-package detection
* Better handling for embedded packages
* Optional package configuration
* Additional Unity template cleanup rules

## [1.0.2] - 2026-08-01

### Fixed

- Added missing `.meta` files for `README.md` and `CHANGELOG.md`.
- Fixed immutable package warnings when installed through Unity Package Manager.

## [1.0.1] - 2026-08-01

### Added

- Added MIT License.

## [1.0.0] - 2026-08-01

### Added

* Initial release of Nadaked Project Setup
* Added `Tools → Setup → Create Folders`
* Added `Tools → Setup → Install Essential Packages`
* Added `Tools → Setup → Import Essential Assets`
* Added automatic `_Project` folder creation
* Added default project subfolders:

  * Animations
  * Editor
  * Materials
  * Models
  * Prefabs
  * Resources
  * Scenes
  * ScriptableObjects
  * Scripts
  * Settings
  * Textures
* Added automatic movement of existing `Scenes` and `Settings` folders
* Added automatic movement of `InputSystem_Actions.inputactions`
* Added deletion of Unity template files:

  * `Readme.asset`
  * `TutorialInfo`
* Added automatic Unity package installation
* Added UniTask installation
* Added PrimeTween installation
* Added Alchemy installation
* Added Unity Utils installation
* Added Selection History and Favorites installation
* Added Unity UI installation
* Added automatic PrimeTween scoped registry configuration
* Added TextMesh Pro Essential Resources import
* Added Editor-only assembly definition
* Added local and Git-based Unity Package Manager support

[Unreleased]: https://github.com/nadaked/unity-project-setup/compare/v1.2.0...HEAD
[1.2.0]: https://github.com/nadaked/unity-project-setup/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/nadaked/unity-project-setup/compare/v1.0.2...v1.1.0
[1.0.2]: https://github.com/nadaked/unity-project-setup/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/nadaked/unity-project-setup/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/nadaked/unity-project-setup/releases/tag/v1.0.0
