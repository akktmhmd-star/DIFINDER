# Unity Cloud connection — DIFINDER

Organization ID: `18968559698291`
Cloud project ID: `e78873da-44ad-4099-8433-a054eaff40ab`
GitHub: https://github.com/akktmhmd-star/DIFINDER
Working branch: `work/guardian3d-stabilization`

## Open the project
Install Unity Hub and Unity 6.3 LTS, clone this repository, and open its root folder as a Unity project. Wait for Package Manager to resolve. The Editor bootstrap generates a starter arena and prefabs if they do not exist.

Unity Cloud is not a browser-hosted full Unity Editor. Use the Unity Editor to author and test gameplay, and Unity DevOps / Build Automation for cloud builds.

## Link the existing cloud project
1. Sign in to Unity Hub with the account that owns the project.
2. Open Edit > Project Settings > Services.
3. Choose Use an existing cloud project.
4. Select the organization with ID `18968559698291`.
5. Select project ID `e78873da-44ad-4099-8433-a054eaff40ab` and confirm linking.
6. Do not create a new cloud project.

## Connect GitHub to Build Automation
1. Open the Unity Dashboard project and launch DevOps / Build Automation.
2. Connect the GitHub provider and authorize `akktmhmd-star/DIFINDER`.
3. Select `work/guardian3d-stabilization` for validation.
4. Select Unity Editor `6000.3.29f1` (Unity 6.3 LTS).
5. Open the build target's **Advanced settings** and set **Pre-export method** to exactly `DIFINDERCloudBuildHooks.PreExport`. This method creates/repairs the starter prefabs, generates the starter arena if it is absent, registers `Assets/Scenes/DIFINDER_Arena.unity` in Build Settings, and stops the build with a clear error if registration fails. A second Unity `IPreprocessBuildWithReport` callback validates WebGL builds as a fallback.
6. Leave the Advanced settings **Scenes** list unset so Build Automation uses the scene registered in Editor Build Settings. If you intentionally use a Dashboard scene override, include `DIFINDER_Arena.unity` (path relative to `Assets`); a configured Dashboard list overrides the Editor Build Settings scene list.
7. Start one manual WebGL build after saving the target. Keep automatic builds disabled until the first build succeeds to conserve free build minutes.

## Free-tier safeguards
Monitor storage, build minutes, and artifact egress in the dashboard. Do not add a payment method or upgrade unless the account owner explicitly chooses to.

## First validation checklist
- [ ] Package Manager resolves without errors.
- [ ] The build target Advanced settings have Pre-export method set to `DIFINDERCloudBuildHooks.PreExport`.
- [ ] The Pre-export log confirms `DIFINDER_Arena.unity` was generated and registered in Build Settings.
- [ ] Unity Editor Console has no compile errors.
- [ ] Play Mode: select and place each tower type.
- [ ] Play Mode: waves, movement, attacks, base damage, rewards, victory, and game-over work.
- [ ] First Build Automation build succeeds.
- [ ] Downloaded build is smoke-tested before release.

Official guide: https://docs.unity.com/en-us/cloud/projects/configure-project-for-unity-cloud