## [1.4.0] - 2026-11-28

### Added
- Components (`Utilities`): `Trigger` (enter/exit events with filters, rigidbodies inside, `ContainsPoint`), `Billboard` (face camera position or match camera forward, per-axis locks), `RaycastFinalPoint` (moves a target to where a forward ray hits). Script GUIDs match the copies in CrimeGame, CoopHorror and LooterSurvivalHorror, so scenes keep their references when those copies are deleted.
- Extensions (`Utilities.Extensions`): `AudioSource.InstantiateAtPoint`, `CharacterController.SetHeight`, `LayerMask.ToLayer`, `Transform.SetLocalX/Y/Z`.
- Third party: FastNoiseLite 1.1.1 (MIT, https://github.com/Auburn/FastNoiseLite) in `Runtime/ThirdParty/FastNoiseLite`, wrapped in namespace `Utilities.ThirdParty` so it cannot clash with other copies. Licence in the same folder.
- EditMode tests for the new extensions.

## [1.3.1] - 2026-11-20

### Changed
- Added package documentation: `Package Description`, `Usage Guide` and `Open Questions` in the `Documentation` folder.
- README now links to the package description and open questions.

## [1.3.0] - 2025-03-24

### Added
- `ObservableExtensions`: Added async waiting methods for `Observable<T>` (WaitUntil, WaitWhile, WaitUntilHigherThan, etc.).
- `TemplateObjectPool<T>` and `TemplateGameObjectObjectPool`: New specialized object pools that use a template object for instantiation.
- `RandomPool<T>`: A serializable weighted random pool ScriptableObject.
- `ObservableValueVisualizer`: Editor utility to visualize observable values in the inspector.
- `RandomPoolEditor`: Custom editor for the new `RandomPool` system.

## [1.0.0] - 2025-05-21

### Added
- Created first version of package