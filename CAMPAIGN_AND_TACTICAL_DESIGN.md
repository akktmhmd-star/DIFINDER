## Expanded campaign bible

The long-form story, 18 main missions, full scenario dialogue, optional operations, branching endings, and implementation roadmap are now specified in [`CAMPAIGN_BIBLE_AND_FULL_STORY.md`](CAMPAIGN_BIBLE_AND_FULL_STORY.md). This file remains the concise original tactical overview; the expanded bible is the canonical narrative expansion.

# DIFINDER — Campaign Narrative & Tactical Design

Status: campaign design specification for the next gameplay implementation pass. The mission beats and tactical systems below are design targets, not claims that the current Unity scene already implements them.

## Core premise — The Last Signal

The frontier world of Veyra was protected by a chain of ancient relay-fortresses called the Beacon Line. When the central beacon went dark, the defensive network fractured. The player commands the last mobile garrison, escorting a damaged reactor core across four hostile regions to reactivate the network before the enemy's siege intelligence, the Hollow Crown, learns to breach every fortress.

The story is delivered through short radio exchanges, mission briefings, battlefield events and post-mission debriefs. Keep dialogue concise during combat; reveal lore between waves and after objectives.

### Main cast

- **Commander Rhea Voss** — field commander; pragmatic, focused on protecting civilians and preserving the garrison.
- **Engineer Ilyan** — maintains the reactor and unlocks fortification technology; explains upgrades through practical field reports.
- **Scout Kade** — gathers enemy intelligence, reveals routes and warns of elite units.
- **The Hollow Crown** — enemy command intelligence. It adapts its assault patterns after each major defeat; its motives are revealed gradually rather than explained at the start.

## Campaign structure

| Chapter | Region | Story beat | Mission objective | New tactical pressure |
|---|---|---|---|---|
| I — Broken Perimeter | Verdant Frontier | The garrison discovers the Beacon Line has been deliberately disabled | Hold the outpost, protect the relay and evacuate the engineers | Mixed light infantry, flanking lanes, first armored brute |
| II — Red Dust Convoy | Scorched Expanse | Rhea escorts the reactor core through a raider-controlled canyon | Defend two supply depots and keep the convoy route open | Fast raiders, artillery warning zones, split-lane attacks |
| III — Whiteout Protocol | Frostline Citadel | Ilyan finds a signal proving the attacks are coordinated | Restore three power nodes while surviving timed assaults | Stealth scouts, shield units, weather visibility pressure |
| IV — The Shattered Moon | Alien Rift | Kade traces the signal to a buried command foundry | Disable shield pylons, destroy the foundry gate and survive the boss assault | Telegraphed area attacks, elite combinations, boss phases |
| Epilogue — Beacon Reborn | Beacon Spire | The relay network returns, but a second signal answers from beyond Veyra | Hold the final beacon during extraction | Endless survival challenge / optional score chase |

## Mission rhythm

Each chapter should use a readable five-part rhythm:

1. **Briefing (20–35 seconds):** story objective, map callout, known enemy types and one tactical warning.
2. **Deployment:** choose a hero, starting tower package and one support doctrine.
3. **Preparation:** limited build time; inspect lanes, place towers, reinforce walls and set hero patrol/hold points.
4. **Assault:** enemy groups arrive with clear telegraphs; between waves, offer a short tactical decision rather than a long interruption.
5. **Debrief:** show base integrity, civilians/supplies saved, tactical commendation, research reward and a short story beat.

## Tactical systems to implement

### 1. Lane intelligence
Before each wave, show likely lane pressure (left / center / right), enemy role icons and confidence level. Scout upgrades improve intel accuracy. Never reveal every hidden spawn; preserve meaningful uncertainty.

### 2. Command doctrines
The player selects one doctrine before deployment; doctrines should be mutually exclusive per mission and create trade-offs:
- **Fortress:** stronger walls and base integrity, slower tower construction.
- **Ambush:** increased opening damage and traps, reduced starting resources.
- **Rapid Response:** faster hero movement and redeployment, lower passive income.
- **Logistics:** more starting gold and cheaper repairs, slower research gain.

### 3. Hero orders
Heroes need simple tactical orders: Hold Position, Patrol Route, Focus Target, Defend Structure and Follow Commander. Orders must be readable and reversible. Avoid complex RTS micro that becomes frustrating on touch screens.

### 4. Enemy roles and counters
- **Raider:** fast, low health; counter with splash or slow.
- **Bulwark:** slow, armored; counter with armor-piercing towers.
- **Saboteur:** targets towers and power nodes; counter with patrol heroes and detection.
- **Warden:** protects nearby enemies; isolate or break its shield first.
- **Siege Crawler:** pressures walls/base from range; prioritize artillery or flanking.
- **Hollow Crown avatars:** boss phases that change lane pressure and force the player to reposition.

### 5. Wave composition
Build waves around combinations, not only larger counts:
- Probe wave: scouts test weak lanes.
- Pressure wave: infantry pins defenders while a flanker slips through.
- Siege wave: armored front with artillery support.
- Disruption wave: saboteurs attack towers/power nodes.
- Elite wave: shield unit protects a high-value target.
- Boss wave: telegraphed phase changes and a clear vulnerability window.

### 6. Meaningful between-wave choices
Offer one of three randomized field orders:
- repair a structure;
- gain temporary ammunition/overcharge;
- reveal the next wave's lane and elite role;
- salvage resources from the field;
- evacuate a civilian group for a research bonus.
The choice must have a visible cost or opportunity cost.

## Difficulty and progression

- **Recruit:** forgiving economy, clear lane warnings, slower enemy pace.
- **Veteran:** mixed enemy roles, fewer free repairs, more split-lane pressure.
- **Commander:** imperfect intel, enemy counter-compositions, limited emergency resources.
- **Endless:** escalating but bounded stat curves, periodic elite/boss checkpoints and score milestones.

Difficulty should scale composition, timing, lane selection and objective pressure before applying large health multipliers. Avoid turning late waves into damage sponges.

## Presentation and art direction

- Maintain one coherent stylized-realistic 3D language: rounded readable silhouettes, restrained PBR materials, strong team/enemy color coding, high-quality lighting and consistent scale.
- Use the existing forest/desert/snow/alien themes as four distinct chapters; each needs unique skyline, terrain decals, props, fog/light profile, sound palette and enemy staging.
- Use close-up hero shots only in briefings/debriefs; gameplay camera remains tactical and keeps the route and build pads visible.
- Enemy attacks must have anticipation, impact and recovery. Boss attacks need ground telegraphs and readable safe zones.
- UI should prioritize touch: large build/hero controls, clear selected-lane feedback, pause-speed controls and concise wave intel.

## Implementation order and acceptance gates

1. **Narrative data:** add serializable mission briefing, objective, intel and debrief fields; verify they appear in level select and briefing UI.
2. **Wave tactics:** add enemy roles, lane groups and warning telegraphs; test each wave composition.
3. **Command doctrines:** implement resource/stat modifiers and display the trade-offs before deployment.
4. **Hero orders:** implement Hold, Patrol, Focus, Defend and Follow; test touch interaction.
5. **Mission objectives:** implement relay/power-node/convoy objectives with win/loss conditions.
6. **Boss encounters:** implement phase state machine, attack telegraphs, vulnerability windows and debrief.
7. **Campaign progression:** unlock chapters, save decisions, medals and research rewards.
8. **Polish:** animation, VFX, audio, accessibility, performance profiling and WebGL touch E2E.

## Quality gates

A chapter is not marked complete until:
- all mission objectives can be won and lost;
- all wave groups spawn and clear correctly;
- tactical warnings match the actual wave data;
- hero orders work with mouse and touch;
- save/load preserves unlocks and research;
- no missing model, material, animation or audio references appear in logs;
- the chapter has passed Unity Play Mode and WebGL browser tests.
