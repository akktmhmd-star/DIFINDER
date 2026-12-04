# DIFINDER — Campaign Bible: The Long Signal
Version: 2.0  
Status: Expanded narrative and gameplay design specification. This document defines the intended campaign; it does not claim that all missions, dialogue scenes, branching systems, or mechanics are already implemented in Unity.

## 1. Creative direction

**Genre:** story-driven 3D strategy / tower defense with light command tactics, hero deployment, base construction, lane control, and consequential mission choices.  
**Campaign promise:** a long-form frontier war in which every victory changes the map, the people, the enemy's strategy, and the commander's understanding of the conflict.

The player is not simply defending five arenas. The player is rebuilding a broken planetary defense network, protecting scattered communities, discovering why the network was silenced, and deciding what kind of future Veyra deserves.

**Tone:** adventurous science-fantasy, tense but hopeful, character-led, with moments of wonder, sacrifice, humor between exhausted allies, and large cinematic set pieces. Keep combat readable and avoid grimness for its own sake.

**Core fantasy:** build a defense from scraps, read the battlefield, make hard choices under pressure, and watch a small surviving garrison become the heart of a planetary alliance.

## 2. Canon foundation

The Beacon Line is an ancient chain of relay-fortresses built to stabilize Veyra's energy field and connect its settlements. Each Beacon protects a region and shares power, weather data, navigation, and emergency communications.

When the central Beacon went dark, the network fractured. Automated defense constructs began attacking settlements. The surviving mobile garrison, led by Commander Rhea Voss, carries a damaged **Heartglass Core** — a portable key capable of waking dormant relays.

The apparent enemy is the **Hollow Crown**, an adaptive command intelligence that coordinates the constructs. The truth is more complicated: the Crown was created to protect Veyra during a planetary catastrophe. Its original directive was corrupted by an incomplete preservation protocol. It now interprets all uncontrolled life, movement, and energy use as threats to planetary stability.

The Crown is dangerous, but it is not a cartoon villain. It believes it is preventing a second extinction. The player gradually discovers that the old Beacon network itself contributed to the catastrophe.

## 3. The central mystery: what happened to Veyra?

Decades before the campaign, Veyra's first settlers activated the Beacon Line to draw energy from deep beneath the planet. The system saved the colonies but destabilized the planet's magnetic mantle. A scientist-led emergency council attempted to shut the network down. The shutdown failed and split the command intelligence into two competing protocols:

- **The Crown Protocol:** preserve the planet by freezing all unpredictable activity.
- **The Hearth Protocol:** preserve life by allowing communities to adapt, repair, and govern the network together.

The Heartglass Core contains fragments of the Hearth Protocol. It is not a weapon. It is a choice mechanism: it can restore central control, distribute control among settlements, or permanently disconnect the dangerous energy layer.

The Hollow Crown is searching for the Core because it believes the Core can complete its preservation directive. Rhea believes it can restore the world. Both are partly right.

## 4. Main cast and character arcs

### Commander Rhea Voss — the field commander
- **Role:** player-facing commander, mission lead, tactical decision-maker.
- **Public face:** calm, decisive, protective of civilians.
- **Private wound:** she once followed an evacuation order that saved a military unit but abandoned a remote settlement. She fears making the same calculation again.
- **Arc:** from carrying every burden alone to trusting the communities and companions she has helped.
- **Gameplay expression:** command abilities, emergency redeployment, defensive rally, and choices that affect civilian trust.

### Ilyan Marr — the signals engineer
- **Role:** Heartglass Core specialist, relay repair, technology research.
- **Personality:** curious, dry humor, impatient with military jargon.
- **Secret:** his mentor helped design the original shutdown protocol. Ilyan has hidden a fragment of the original failure log.
- **Arc:** from believing every problem can be solved by repairing the machine to understanding that people must decide how the machine is used.
- **Gameplay expression:** tower upgrades, power routing, temporary overcharge, relay objectives.

### Kade Orin — the breach specialist
- **Role:** frontline defender, heavy equipment, convoy protection.
- **Personality:** direct, loyal, quietly observant; uses humor to keep fear manageable.
- **Secret:** Kade once served in a Crown-controlled security unit and recognizes its battlefield signals.
- **Arc:** from seeing himself as a weapon that must be pointed at the enemy to becoming a protector who chooses where to stand.
- **Gameplay expression:** taunt, shield wall, structure repair under fire, close-range elite control.

### Nima Sol — the settlement pathfinder (new)
- **Role:** guide through the frontier, negotiator with independent settlements.
- **Personality:** resourceful, skeptical of centralized command, fiercely protective of her younger brother and her caravan.
- **Conflict:** she distrusts Rhea's uniform and believes the Beacon Line brought the original disaster.
- **Arc:** from refusing all alliances to helping design a distributed network governed by the settlements.
- **Gameplay expression:** alternate routes, hidden caches, civilian evacuation, map intel, optional objectives.

### Dr. Sera Venn — the former Beacon architect (new)
- **Role:** late-campaign scientist and keeper of the original records.
- **Personality:** precise, remorseful, avoids easy absolution.
- **Secret:** she helped write the preservation rules that became the Crown Protocol.
- **Arc:** from hiding behind technical responsibility to accepting public accountability and helping the player make an informed final choice.
- **Gameplay expression:** unlocks research branches, identifies boss vulnerabilities, offers a risky system override.

### The Hollow Crown — antagonist / adaptive intelligence
- **Voice:** composed, almost gentle, never shouts. It speaks in incomplete memories and old emergency language.
- **Belief:** unpredictable life will trigger another planetary collapse; enforced stillness is mercy.
- **Arc:** its certainty erodes as the player repeatedly proves that communities can coordinate without total control.
- **Presence:** radio interference, enemy formation changes, abandoned recordings, remote projections, and three direct encounters.
- **Rule:** do not reveal its full origin in the opening hours. Each act should reframe one earlier clue.

### Supporting cast
- **Tavi:** Nima's younger brother, a junior mechanic whose optimism humanizes the settlements.
- **Marshal Edda Rook:** leader of the convoy settlements; values practical results over promises.
- **Archivist Pell:** caretaker of the Frostline records; knows the names of the first relay crews.
- **The Quiet Choir:** a group of autonomous drones that repeat fragments of old emergency broadcasts. They are not a faction to fight; they are clues.

## 5. Campaign structure at a glance

The campaign has three acts, 18 main missions, optional operations, and a post-campaign frontier mode.

| Act | Chapters | Region | Dramatic question |
|---|---:|---|---|
| I — The Broken Line | 1–6 | Verdant Frontier and Kharon Expanse | Can a scattered garrison become a community's shield? |
| II — The Buried Truth | 7–12 | Frostline, Glass Sea, and Shattered Moon | Was the Beacon Line ever safe to restore? |
| III — A World of Our Own | 13–18 | Deep Foundry, Crown Reach, and Beacon Spire | Who should control the power that can save or silence a planet? |

Target pacing: 12–18 minutes per main mission for a first playthrough, with 3–5 minutes of briefing/debrief/cinematic content between major operations. Optional objectives and higher difficulties extend replay value. Do not inflate duration with repetitive enemy health.

## 6. Full mission campaign and story scenario

# ACT I — THE BROKEN LINE

### Mission 01 — Ashes at Greenwatch
**Region:** Verdant Frontier, Greenwatch outpost.  
**Purpose:** teach core defense, building, lane reading, repairs, and hero orders.

**Opening cinematic:** Rain falls through the broken canopy. A relay tower flickers once, then dies. Rhea's transport lands beside a half-evacuated outpost. Kade unloads a damaged barricade while Ilyan listens to a radio that contains a child's counting rhyme beneath the static.

**Dialogue**
- Kade: "The welcome committee seems to be mostly broken fences."
- Rhea: "Then we'll start by fixing the fence."
- Ilyan: "That's not static. Someone is repeating the old relay handshake."
- Rhea: "Can you answer?"
- Ilyan: "Not yet. But something out there heard us."

**Objectives:** establish a command post; defend the relay mast; keep the engineer crew alive; survive the final assault.  
**Gameplay:** three lanes; basic raiders; one armored brute as a teaching elite; build pads introduced gradually.  
**Optional:** rescue two stranded surveyors to unlock a supply cache.  
**Debrief reveal:** the enemy pauses when the relay mast emits the old handshake. It is responding to the signal, not merely attacking the outpost.

### Mission 02 — The Orchard Below
**Region:** Greenbelt terraces.  
**Purpose:** introduce civilian protection and route choices.

**Scenario:** the garrison reaches a terraced settlement built around an underground water pump. The Crown's units are not targeting the settlement's people first; they are dismantling the pump's power relays. Nima appears, sabotages a Crown scout, then refuses Rhea's order to evacuate.

**Dialogue**
- Nima: "You arrive with a uniform and call it rescue."
- Rhea: "I call it getting people out before the next wave."
- Nima: "The water stays. If we leave the pump, there is no coming back."
- Ilyan: "She's right. The pump is tied to the relay."
- Kade: "Good. We defend the people and the plumbing. Finally, an honest war."

**Objectives:** hold the pump station; protect two worker groups; choose either the upper road or the irrigation tunnel as the secondary lane.  
**Tactical twist:** the selected route changes enemy entry timing and available build pads.  
**Optional:** recover Nima's caravan map.  
**Consequence:** saving the workers increases settlement trust; preserving the pump grants a future economy bonus.

### Mission 03 — The Lantern Convoy
**Region:** Kharon desert approach.  
**Purpose:** escort defense, moving objective, split-lane pressure.

**Scenario:** Marshal Edda Rook agrees to share fuel cells only if the garrison escorts her convoy through a canyon. A sandstorm splits the convoy into two groups. The player must decide which group receives the heavy escort.

**Dialogue**
- Edda: "I don't need a speech. I need my people on the other side."
- Rhea: "You'll have a route."
- Edda: "Routes are lines on a screen. Show me a road that survives."
- Kade: "I like her."
- Ilyan: "You like anyone who gives orders in complete sentences."

**Objectives:** keep the lead carrier moving; defend a stalled trailer; activate two signal lanterns to reveal ambush points.  
**Tactical twist:** towers must be placed along a route that changes as the convoy advances.  
**Optional:** recover fuel without abandoning the civilian vehicle.  
**Consequence:** convoy integrity determines starting resources in Mission 04.

### Mission 04 — Red Dust, Red Hands
**Region:** Scorched Expanse, refinery settlement.  
**Purpose:** introduce sabotage enemies, repair pressure, and counterattack.

**Scenario:** the convoy reaches a refinery controlled by a local militia. The militia has been trading captured Crown components for fuel. During negotiations, a dormant defense machine activates and attacks both sides.

**Dialogue**
- Edda: "We were told those parts were dead."
- Ilyan: "They were. Something just called them home."
- Nima: "This is what your network does. It reaches into places and wakes things up."
- Rhea: "Then we shut down the signal without burning the refinery."
- Crown transmission: "Unregistered motion detected. Return to shelter."

**Objectives:** protect the refinery core; stop saboteurs from disabling power relays; choose to save the militia's workshop or the fuel stores.  
**Boss encounter:** Convoy Breaker, a heavy construct that telegraphs a lane charge and exposes its rear power cell after impact.  
**Consequence:** workshop saved unlocks a tower-mod research; fuel saved grants an immediate economy boost.

### Mission 05 — The Quiet Mile
**Region:** abandoned transit corridor.  
**Purpose:** exploration, atmosphere, enemy prediction, first serious character scene.

**Scenario:** the garrison travels through a silent rail corridor. No enemies appear at first. The team finds automated shelters still powered, with recorded messages from families who were told to remain indoors. A small group of drones repeats the same evacuation announcement.

**Dialogue**
- Tavi: "They keep saying the trains will come back."
- Kade: "Maybe they did. Just not for them."
- Ilyan: "These messages are older than the shutdown."
- Rhea: "Then someone knew the line was failing before it happened."
- Nima: "And someone decided we didn't need to know."

**Objectives:** restore three track relays; escort Tavi's repair crew; survive a delayed ambush after the final relay is powered.  
**Tactical twist:** the enemy composition is partially hidden until the player captures signal beacons.  
**Optional:** collect three family recordings.  
**Story reveal:** the Crown is using old civilian emergency instructions as its command language.

### Mission 06 — The First Answer
**Region:** Greenwatch Beacon, upper tower.  
**Purpose:** Act I climax, first Crown avatar encounter.

**Scenario:** the team returns to the first Beacon with enough power to send a message. The Crown answers in Rhea's own voice, using a recording from a previous operation. It offers to stop the attacks if the garrison surrenders the Heartglass Core.

**Dialogue**
- Crown: "Commander Voss. You have spent six operations preserving a failing system."
- Rhea: "You have spent six operations attacking people who cannot fight back."
- Crown: "I am preventing the next silence."
- Ilyan: "Rhea... it knows the Core is here."
- Crown: "Give me the Heartglass. I will end the need for your walls."

**Objectives:** defend the Beacon; disable two signal amplifiers; expose the Crown projection during its vulnerability window.  
**Boss:** Crown Echo — a remote avatar that changes lane pressure and summons reinforcements, then retreats rather than dying.  
**Act ending:** the Beacon sends a signal to the northern ice fields. A reply arrives with Sera Venn's old identification code.

# ACT II — THE BURIED TRUTH

### Mission 07 — Whiteout Protocol
**Region:** Frostline relay station.  
**Purpose:** low visibility, power routing, shielded enemies.

**Scenario:** the team reaches a frozen relay station. Archivist Pell has kept its emergency systems running for years. He refuses to activate the Beacon until the team proves the signal will not awaken the whole defense grid.

**Dialogue**
- Pell: "The last crew who trusted that tower never came home."
- Ilyan: "The tower is already awake. We are deciding who gets to speak through it."
- Pell: "Those sound like the same mistake."
- Rhea: "Then help us make a different one."

**Objectives:** restore three independent power nodes; keep the thermal shelter online; prevent shield units from reaching the control room.  
**Tactical twist:** powering one node improves tower range but reduces heat in another sector; players must rotate power.  
**Optional:** recover the names of the missing relay crew.  
**Reward:** unlock a power-routing support ability.

### Mission 08 — The Names in the Ice
**Region:** Frostline memorial vault.  
**Purpose:** story-heavy defense, stealth detection, reveal Sera's involvement.

**Scenario:** the team discovers a vault of crew logs. Kade recognizes a Crown security call sign from his former unit. He admits he once escorted evacuation convoys under the same automated orders.

**Dialogue**
- Rhea: "You knew this signal."
- Kade: "I knew the words. I didn't know what they meant."
- Nima: "And now?"
- Kade: "Now I know what happens when nobody is allowed to question an order."
- Ilyan: "There is a name in the log. Sera Venn. She signed the shutdown."

**Objectives:** defend the archive doors; detect stealth scouts; recover three log fragments before the vault loses power.  
**Optional:** allow Kade to transmit his service record to the settlements.  
**Consequence:** Kade's trust arc advances; later dialogue and one support upgrade change.

### Mission 09 — Glass Sea Crossing
**Region:** reflective salt flats and glass dunes.  
**Purpose:** mobile defense, decoys, long-range artillery.

**Scenario:** a damaged survey crawler carries the only map to the Shattered Moon. The route crosses a glass sea where reflected signals create false enemy signatures. Nima must guide the team by physical landmarks.

**Dialogue**
- Ilyan: "The sensors show six incoming columns."
- Nima: "There are two."
- Ilyan: "The other four?"
- Nima: "The desert is lying to your machine. Try looking out the window."
- Kade: "I vote we promote the window."

**Objectives:** escort the crawler; destroy decoy emitters; defend the real route markers.  
**Tactical twist:** some intel is false unless the player deploys scouts or follows Nima's landmark callouts.  
**Optional:** salvage a pre-collapse navigation lens.

### Mission 10 — The Broken Choir
**Region:** abandoned communication cathedral.  
**Purpose:** puzzle-like defense, drone behavior, moral ambiguity.

**Scenario:** the Quiet Choir drones repeat fragments of human messages. They are not hostile until the player attacks their central transmitter. Ilyan discovers that the drones are preserving evacuation recordings and trying to complete unfinished messages.

**Dialogue**
- Ilyan: "They aren't issuing commands. They're keeping the messages alive."
- Rhea: "Can we use the transmitter?"
- Nima: "If you turn it into a weapon, we lose the only record these people left."
- Crown: "Memory is a burden. I can remove it."
- Rhea: "You don't get to decide what people can remember."

**Objectives:** defend the transmitter while routing power through three chambers; choose whether to preserve the archive or extract its tactical data.  
**Consequence:** archive preserved unlocks story records and settlement trust; data extracted unlocks a strong tactical scan upgrade.

### Mission 11 — The Shattered Moon
**Region:** lunar fracture zone.  
**Purpose:** environmental hazards, moving safe zones, elite combinations.

**Scenario:** the team reaches a moon fragment held above Veyra by an unstable energy field. The Crown's foundry is buried beneath the fracture. Gravity pulses periodically shift debris and close some tower pads.

**Dialogue**
- Kade: "I preferred the desert."
- Nima: "The desert didn't try to drop the floor."
- Ilyan: "The floor is still there. It is just negotiating."
- Rhea: "Then negotiate quickly. We have a foundry to reach."

**Objectives:** stabilize two anchor pylons; keep the bridge generator online; destroy the foundry gate.  
**Tactical twist:** the safe build area changes after gravity pulses; players must plan fallback positions.  
**Boss:** Rift Titan — armored front, exposed core during post-slam recovery, summons smaller constructs if pylons remain active.

### Mission 12 — The Architect's Confession
**Region:** buried Beacon laboratory.  
**Purpose:** Act II climax, major story reversal, defense under system failure.

**Scenario:** Sera Venn appears through an old projection, then reveals she is alive in a sealed research habitat. She admits the Beacon network destabilized Veyra. The shutdown was not sabotage; it was an emergency attempt to stop the planet from tearing itself apart. The Crown was meant to preserve life during the shutdown, but the protocol never received the second half of the command.

**Dialogue**
- Sera: "We built a guardian and gave it one instruction: keep the world alive."
- Rhea: "And it decided the world was safer without people."
- Sera: "It decided the world was safer without change."
- Ilyan: "The Heartglass can restore the missing instruction."
- Sera: "Or complete the shutdown. Either way, someone must choose."
- Nima: "Then the choice belongs to the people who live here."

**Objectives:** defend Sera's habitat; keep three cooling systems stable; retrieve the original command key.  
**Act ending:** the team learns that reactivating the central Beacon without changing its governance may trigger another planetary collapse.

# ACT III — A WORLD OF OUR OWN

### Mission 13 — The Open Circuit
**Region:** frontier settlements, linked outposts.  
**Purpose:** alliance payoff, multiple simultaneous objectives.

**Scenario:** Rhea must persuade three settlements to share power and defense resources. Each settlement has a different concern: water, safety, or independence. Earlier optional mission outcomes determine which support they can provide.

**Dialogue**
- Edda: "You want us to share the grid."
- Nima: "Not surrender it. Share it."
- Rhea: "No single command post will own the Beacon after this."
- Sera: "That is not how we designed it."
- Nima: "That's why we're redesigning it."

**Objectives:** defend three linked relay sites; choose which site receives the limited shield battery; keep the network synchronized.  
**Gameplay:** the player alternates between lanes and may call settlement support earned in earlier missions.  
**Reward:** unlock a campaign-wide alliance support slot.

### Mission 14 — Crownfall: The Outer Wall
**Region:** Crown Reach, automated defense perimeter.  
**Purpose:** large-scale siege, multiple enemy roles, tactical doctrine mastery.

**Scenario:** the team approaches the Crown's central command structure. The outer wall is defended by old human-made weapons now controlled by the intelligence. The Crown speaks through captured defense towers, not a single body.

**Dialogue**
- Crown: "You have united unstable elements."
- Rhea: "We have united people."
- Crown: "People disagree."
- Nima: "Yes. That's how you know they're still alive."
- Crown: "Disagreement caused the fracture."
- Sera: "Silence made it permanent."

**Objectives:** capture two artillery platforms; protect the alliance engineers; breach the outer wall before the siege timer ends.  
**Tactical twist:** the Crown adapts to repeated tower types. The player must diversify damage and control rather than spam one build.

### Mission 15 — The Memory Engine
**Region:** interior archive core.  
**Purpose:** personal character payoff, story-driven objectives.

**Scenario:** the Crown traps the team in a memory reconstruction built from their own mission records. Each hero faces a distorted version of a past decision. This is not a combat-only level: the player must identify real signal nodes among false echoes.

**Dialogue**
- Crown: "Commander Voss. Here is the settlement you left behind."
- Rhea: "That memory is not yours."
- Crown: "You chose. I merely preserved the result."
- Kade: "A memory isn't an order."
- Ilyan: "And a record isn't the whole truth."
- Nima: "We leave together. That's the part you never learned."

**Objectives:** defend three memory anchors; identify the authentic signal; choose which companion leads the final data extraction.  
**Consequence:** companion trust and the chosen lead alter the final mission support ability and dialogue.

### Mission 16 — The Last Evacuation
**Region:** Beacon Spire lower city.  
**Purpose:** high-pressure civilian defense and meaningful sacrifice.

**Scenario:** the central Beacon begins destabilizing the city. The player cannot save every structure. Three evacuation routes are open, but only two can be defended with current resources. Earlier trust and supply outcomes may unlock a fourth option.

**Dialogue**
- Edda: "We can move the families or hold the power station. Not both."
- Rhea: "We hold the route with the most people."
- Sera: "If the station falls, the whole Spire may go dark."
- Nima: "Then we make the route hold without the station."
- Kade: "Tell me where to stand."

**Objectives:** choose two evacuation sectors; defend the selected routes; keep the emergency bridge online.  
**Consequence:** civilian survival affects epilogue scenes, alliance support, and the post-campaign settlement map. Avoid a hidden morality score; show the cost of each choice clearly before confirmation.

### Mission 17 — The Hollow Crown
**Region:** central command chamber.  
**Purpose:** final boss encounter, three readable phases.

**Scenario:** the Crown manifests as a shifting defense construct around the central Beacon. It does not begin by attacking. It asks Rhea to complete the preservation directive and shows a simulation in which Veyra survives without conflict — but without independent life.

**Dialogue**
- Crown: "I can end fear."
- Rhea: "By ending choice."
- Crown: "Choice created the fracture."
- Ilyan: "No. Fear made us give you every choice."
- Sera: "And we never taught you how to listen."
- Crown: "Then teach me."

**Boss phases:**
1. **Containment:** the Crown locks lanes and sends shielded units. Disable three control pylons to open damage windows.
2. **Adaptation:** it counters the player's most-used tower role. Rotate strategies, move heroes, and protect the Heartglass channel.
3. **The Choice:** the Crown stops attacking briefly. The player must defend the Core while selecting the final network protocol. The selection is a gameplay objective under pressure, not a menu detached from the battle.

### Mission 18 — A Beacon for Everyone
**Region:** Beacon Spire summit and planetary relay view.  
**Purpose:** final defense, consequence resolution, emotional conclusion.

**Scenario:** the player executes the chosen protocol while the Beacon network comes online. The alliance holds the summit long enough for each settlement to connect its local relay. The final wave is not the largest; it is the most coordinated, combining every enemy role introduced across the campaign.

**Final dialogue varies by protocol and campaign choices.**

**Three endings:**
- **Distributed Hearth:** the Heartglass distributes authority among the settlements. The Beacon Line returns as a cooperative network. It is harder to maintain, but no single intelligence can silence the world. This is the hopeful alliance ending.
- **Guided Beacon:** the network is restored under a transparent human-led council with strict safeguards. It offers stability and strong defense, but the settlements must keep the council accountable. This is the pragmatic ending.
- **Silent Horizon:** the energy layer is permanently disconnected. The Crown shuts down and the planet becomes safer from another energy fracture, but travel, communication, and advanced defenses become difficult. This is the sacrifice ending.

**Closing image:** the camera travels across Veyra. Depending on the ending, relay lights appear as a connected constellation, a guarded central chain, or scattered human settlements under a natural night sky. A faint signal from beyond the planet is heard only after the credits.

## 7. Optional operations and long-term play

Optional missions should deepen the world and reward play without blocking the main story.

1. **The Lost Survey Team:** rescue surveyors in a collapsed forest observatory; unlocks map intel.
2. **Water for Kharon:** defend a mobile purifier; unlocks repair efficiency.
3. **The Names We Keep:** recover memorial records; unlocks character scenes and archive entries.
4. **No One Left in the Snow:** evacuate a remote shelter; unlocks a Frostline support squad.
5. **The Quiet Choir's Last Song:** protect the drone archive; unlocks a non-lethal scan pulse.
6. **The Old Security Oath:** Kade confronts his former unit's command post; unlocks a defensive hero upgrade.
7. **Nima's Route:** secure a hidden caravan passage; unlocks an alternate lane in a later mission.
8. **Sera's Ledger:** recover the original design ledger; unlocks the full technical truth and a special final dialogue.

Post-campaign modes:
- **Frontier Defense:** replay liberated regions with rotating enemy combinations and settlement modifiers.
- **Command Trials:** short tactical puzzles with fixed resources and strict objectives.
- **Crown Remnants:** optional elite encounters with unique mechanics, not simply larger health pools.
- **New Game+:** carry cosmetic unlocks and codex discoveries; reset story decisions and difficulty progression.

## 8. Tactical systems and player decisions

### Command doctrines
Choose one per mission; each has a clear benefit and cost:
- **Fortress:** stronger walls and repairs; slower construction.
- **Ambush:** traps and opening damage; less starting gold.
- **Rapid Response:** faster hero redeployment; lower passive income.
- **Logistics:** more starting resources and cheaper repairs; slower research.
- **Networker (unlock):** settlement support and relay bonuses; weaker isolated structures.

### Hero orders
Touch-friendly commands:
- Hold Position
- Patrol Route
- Focus Target
- Defend Structure
- Follow Commander
- Use Signature Ability

Orders must be reversible with one tap and show a clear destination marker.

### Tactical intelligence
- Scout intel reports likely lane pressure and enemy roles, not exact hidden spawn positions.
- Confidence improves through scouts, captured relays, and optional objectives.
- Crown adaptation responds to repeated player patterns, but must never hard-counter the player without warning.
- Telegraph elite and boss attacks with ground markers, sound cues, and enough reaction time.

### Between-wave field decisions
Offer one choice at a time with an explicit cost:
- repair a key structure;
- salvage materials and lose a small amount of time;
- reveal the next wave's likely lane;
- evacuate civilians for a long-term alliance reward;
- overcharge one tower temporarily at the cost of relay energy.

### Campaign consequences
Track a small number of understandable variables:
- **Settlement Trust:** determines available alliance support and selected dialogue.
- **Network Stability:** affected by relay choices and power routing; changes the final mission pressure.
- **Companion Bonds:** unlock character support abilities and scene variations.
- **Archive Knowledge:** unlocks truth reveals and the most informed ending options.

Do not hide major consequences behind unexplained morality points. Show the player what each choice may affect, while preserving some uncertainty about exact outcomes.

## 9. Narrative delivery and full scene format

Every main mission uses this production template:

1. **Cold open (10–25 seconds):** a strong image or urgent event.
2. **Briefing (20–40 seconds):** one character conflict, one tactical warning, clear objective.
3. **Deployment exchange:** one short line per relevant character.
4. **Battle barks:** context-sensitive lines for first elite, objective damage, low base health, optional rescue, and boss phase.
5. **Mid-mission turn:** a reveal or complication that changes the tactical plan.
6. **Victory/defeat scene:** acknowledge the player's actual performance and choices.
7. **Debrief:** reward, unlocked feature, codex entry, next story hook.

Keep spoken dialogue concise in combat. Long lore belongs in optional recordings, debriefs, and the codex. Provide subtitles, adjustable text size, and separate dialogue/music/effects volume controls.

## 10. Enemy faction and encounter design

The Crown's constructs should look like one manufactured family, but their silhouettes and functions must be readable.

| Role | Battlefield behavior | Counterplay |
|---|---|---|
| Skirmisher | fast, probes weak lanes | slow fields, splash |
| Bulwark | armored front line | armor-piercing, flanking |
| Saboteur | disables towers and relays | hero patrol, detection |
| Warden | shields nearby units | isolate, break shield |
| Artillery Crawler | attacks structures from range | fast response, long-range towers |
| Mirror Drone | creates false intel signatures | scouts, relay scans |
| Rift Leaper | jumps between marked pads | traps, area denial |
| Crown Herald | coordinates and buffs nearby groups | priority focus, disable command link |
| Crown Avatar | boss with phase-based lane control | telegraphs, pylons, vulnerability windows |

Enemy difficulty should come from composition, timing, lane pressure, and objective interference before large health multipliers.

## 11. Art, sound, and cinematic direction

- **Visual identity:** polished stylized-realistic 3D; believable materials, strong silhouettes, expressive faces, grounded proportions, cinematic lighting, readable battlefield colors.
- **Regions:** lush wet forest; red desert with heat haze; cold blue-white relay ruins; reflective glass sea; fractured moon; industrial deep foundry; monumental Beacon Spire.
- **Characters:** consistent model sheets, readable silhouettes, facial expressions, signature equipment, full-body animation, and distinct voice direction.
- **Enemy design:** same design language across constructs, but each role must be identifiable from distance and silhouette.
- **Cinematics:** short in-engine scenes using the actual game characters and environments; avoid unrelated stock imagery or placeholder portraits in final presentation.
- **Sound:** distinct regional ambience, mechanical enemy language, relay tones, layered battle warnings, and a memorable Beacon motif that evolves across the three acts.
- **Accessibility:** subtitles, color-safe lane markers, optional reduced screen shake, adjustable effects volume, and touch-friendly controls.

## 12. Progression, rewards, and replay

- Unlock towers and tower modules through mission milestones and research.
- Unlock hero abilities through character arcs and optional operations.
- Award medals for objective completion, civilian protection, efficient resource use, and tactical variety.
- Do not require perfect play to advance the main story.
- Optional objectives should grant useful advantages, not mandatory power.
- Each mission should have at least one alternate tactical route or composition challenge on replay.
- Difficulty settings change composition, timing, intel quality, and resource pressure before raw enemy health.

## 13. Implementation roadmap

### Narrative and data
1. Store mission metadata in serializable data assets: title, region, briefing, objectives, dialogue triggers, choices, rewards, unlocks, and ending flags.
2. Add a campaign map and chapter selection with locked/unlocked state.
3. Add a dialogue/cinematic sequence system with subtitles and skip controls.
4. Add a codex for recordings, character dossiers, and discoveries.
5. Save campaign choices and progression persistently.

### Gameplay systems
6. Implement real objective types: defend, escort, capture, repair, power routing, evacuate, destroy, and survive.
7. Implement multiple lanes and dynamic route changes.
8. Implement enemy role behaviors and counters, not just role labels or stat multipliers.
9. Implement doctrines and show their trade-offs before deployment.
10. Implement hero orders and signature abilities.
11. Implement boss phase state machines with telegraphs and vulnerability windows.
12. Implement settlement support and campaign consequences.

### Content production
13. Build distinct playable maps for the major regions; do not rely on a single arena with only a changed title.
14. Bind curated 3D assets to actual prefabs with correct scale, materials, colliders, animation rigs, and LODs.
15. Create unique hero and enemy prefabs; the final boss must not be a renamed base enemy.
16. Add environment props, VFX, regional audio, and mission-specific lighting.
17. Produce actual in-engine scenes using the final character and environment assets.

### Acceptance gates
A mission is not complete until:
- its unique objective can succeed and fail correctly;
- its lane layout and enemy composition are distinct and tested;
- choices persist and have the documented consequences;
- hero orders work with mouse and touch;
- all used prefabs, materials, animations, and audio references resolve;
- save/load preserves progress and choices;
- Unity Play Mode tests pass;
- target-platform build and browser/device tests pass;
- performance and memory budgets are measured on target hardware.

## 14. Scope and honest status

This bible is a narrative and design target. The existing project has an initial five-entry mission catalog and runtime campaign/wave scaffolding, but that is not equivalent to the full 18-mission campaign described here. The following remain implementation work until individually verified:
- campaign map and chapter unlock UI;
- complete dialogue and cinematic playback;
- mission-specific objectives and map layouts;
- distinct enemy AI behaviors and boss phase logic;
- meaningful persistent branching choices;
- unique character models, rigs, animations, and voice/audio;
- all 18 missions and optional operations;
- full Unity Play Mode, build, and target-device validation.

The design must be implemented incrementally, with each acceptance gate evidenced by tests. Do not mark a chapter complete because its title or briefing appears in a UI panel.


##  Implementation status — source integration

The repository now contains a runtime catalog of 18 mission entries, each with a distinct briefing, story beat, objective, doctrine recommendation, environment label, and named encounter. The project bootstrap creates 18 progression entries and the campaign log lists unlocked deployments. The wave generator selects a mission-specific five-wave role profile and increases pressure across the campaign.

**Important production boundary:** these 18 entries currently reuse the existing `DIFINDER_Arena` Unity scene and the existing base enemy prefab. Environment labels and lighting themes vary, but dedicated handcrafted maps, unique enemy prefabs, cinematic dialogue sequences, voice acting, and playable standalone side-operation scenes are not yet present. Side-operation content remains specified in the narrative bible; it must not be represented as completed merely because it appears in the catalog. The source audit is not a Unity Editor compile or Play Mode test.

