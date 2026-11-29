# Changelog

## v0.3.2.1 Client hotfix (2026-11-28). Compatible with all 0.3.x generated apworlds.
* Fix - incoming weapon upgrades not working when steps set to 0 and base & max non-zero.
* Fix - Attempt to set pause hook to not be on by default

## Version 0.3.2 - Stability
### Version update -> 0.3.2. **Client is compatible with all 0.3.x generated apworlds**. 
* Client and Apworld updated.
**Make sure your host generates with a v0.3.x apworld.**.

### Features
* NG+ / End Credits prevention - DSAP will now prevent you linking the flame or triggering the Dark Lord cutscene upon leaving the arena after killing Gwyn, if either 1) killing him does not complete your goal, or 2) Auto-Release is off & you have checks left in your game. If you have goaled and your game is released (either automatically or through !release), or if all checks were completed, then you are allowed to finish your game. At that point, entering the Kiln outside of his arena will trigger the Dark Lord cutscene; if you are in his arena upon meeting the conditions, you can instead Link the Flame.
* Key Item safety - Upon detection of being in-game, DSAP now scans player's inventory to ensure they have all key items they ought to have received, to recover from rare issues like items being lost due to crashes.

### Fixes
* Fog walls should now no longer fail to unlock - Event locking has been completely reworked
* Maintenance/protection: Added monitoring to report on if the hooks DSAP places in the game get removed by the game's code-checking processes, and print a message and attempt to replace them when so.
* Domhnall's Gwyndolin armor set locations were erroneously not being created for O+S goal when Catacombs (and Gwyndolin) locations were created.
* Resolved UT hook errors and potential bugs with yamlless support
* Fail harder and more explicitly in the invalid case of player running DSAP on top of HPR's item randomizer

## Version 0.3.1.1 - 2026-11-17 Hotfix
* Fix options broken in client: `no_weapon_requirements`, `no_spell_stat_requirements`, `no_miracle_covenant_requirements`. Updated client on 0.3.1 release.

## Version update -> 0.3.1. **Client is compatible with 0.3.x generated apworlds**. 
**Make sure your host generates with the v0.3.0 or v0.3.1 apworld**.

### Fixes
* Fix a crash that happens upon connecting with a client to a slot where yaml was defined with goal=O+S but dlc on (where it is forced off) or with goal=Manus and dlc off (where it is forced on). The different json element types in the slot data involved are now both handled and corrected.
* Fix in client to stop parsing options if out-of-date apworld or client version detected
* Throw error messages instead of crashing in options/slotdata handling

## Version 0.3.0 - AP Icon, Regional and Categorical Shuffle options, New Weapon Upgrade System
### Version update -> 0.3.0. **Client is _NOT_ compatible with 0.2.x generated apworlds**. 
**Make sure your host generates with the v0.3.0 apworld**.

### Features
* Add AP icon **via optional patch** `APIconPatch.apdsr` - see Setup Guide for more details. Huge thanks to Nave!
* Yaml options: Optional Region selection - explicit selection for DLC, Painted Work, and Great Hollow+Ash Lake. Unshuffled regions will not have their bosses removed for the `all_bosses` goal.
* Yaml options: Toggleable shuffling by location category (subcategories of Corpse items/One-time Enemy drops, etc). For categories without prog items, includes an option for Local-only Randomization. `/lrspoiler` command added to check where local items are randomized from and to.
  * By customizing these options, you can both decrease filler item bloat in the multiworld _and_ lower your check count, which can play better with other worlds/significantly reduce how long a run takes.
* Yaml option: `lord_soul_shuffle`, to allow lord souls to be unshuffled.
* Location Groups added for locations by category (see updated list in Game Info page).
* If `ornstein_and_smough` is chosen as goal, all locations considered "post o+s" (the lordvessel and any locations requiring the lordvessel) will not be shuffled. If catacombs is put behind o+s in logic, it will also not be shuffled.
* Yaml Options: Weapon upgrade system Updated! Now `Progressive Incoming Weapon Upgrade`s - in the same style as the Soul and Weight Multiplier options. Only affects items received via AP once the relevant progressive items are received. Does not affect items from unrandomized or local_only-randomized locations.
* "Collect" Support included from experimental v0.2.6.2 below.

### Fixes
* Fully rewrote/Changed method of flag polling/location checking - Drastically reducing number of memory reads in DSR process and improving performance by up to 160x.
* Removed network delay on item popups for others & self
* Refactored boss tracking - when bosses are killed, it will sync that they were killed between all saves.
* Refactored bonfire tracking
* Allow for more replacement of itmes during generate if needed to make room for the Progressive multiplier/ugprade items
* Fix Ring of Sacrifice x10 giving 10 of a x10 item (resulting in 20 total if you move them into the bottomless box)


## Version 0.2.6.2 - Experimental **Collect/Seamless Co-op Support**
### Client update -> 0.2.6.2. **Client is compatible with 0.2.x generated apworlds**. 
* "Collect" support - AP items (treasures on the ground and in shops) which were remotely collected (**via seamless co-op, AP "collect", and other saves) will be removed and their flags turned on. This is done in real time (approx. once per second).**


## Version 0.2.6.1 - hotfix
### Version update -> 0.2.6.1. **Client is compatible with 0.2.x generated apworlds**. 
### Fixes:
* fix Rickert's curses removed from shop after purchasing it or another of his items.
* Bonfire sync code fix attempt
* Change Overlay setting -> default off (will stay on if in your saved-settings.json file)

## Version 0.2.6 - Bigger Shops and Better Popups
### Version update -> 0.2.6. **Client is compatible with 0.2.x generated apworlds**. 
New options and locations are added, so older clients will not have access to the new locations and features.

### Features
* AP item names in Popups and in Shops will be in color based on AP category, using AP client default values. As rendered in game, Progression is roughly purplish, Useful is blue, Traps are Orange, and Filler is teal.
* 64 AP locations added across several shops - added shop armor and weapons to the pool, and made their shop entries single-use
* 20 more AP locations added to Domhnall's shop (in addition to the above) - boss armor sets, available after you kill the appropriate bosses.
* New Yaml Option `unlimited_shop_item_shuffle` to shuffle merchant unlimited shop items (consumables and arrows) amongst each other (client-side, not AP checks).
* Removed Domhnall's Master Key from the pool for a better experience - it makes too many other keys redundant/useless and opens up too many different parts of the map at once.

### Fixes
* Add in missing post-Quelaag lever bone for when boss_bone_shuffle is on
* Tracker autotabbing detected wrong map in a part of Upper Undead Burg.
* Better Version error messages
* Force disconnect on sufficiently mismatched versions
* Better messages for "new room" error
* Better messages on failed connection
* Fix multiple autotab problem areas: UP hallway, DA 1st seath encounter, and demon ruins ramp
* Logic: fix `TotG: Soul of a Brave Warrior - Lower Giant Coffin` region to be before the white fog


## Version 0.2.5 - Pausing and Prison update
### Version update -> 0.2.5. **Client is compatible with 0.2.x generated apworlds**.
All relevant changes are to the client only. The only change to the apworld from 0.2.4 is a version number update. 
## Features
* Pauses the game while the Gesture menu is open. The behavior can be toggled off via the "Custom Controls" window in DSAP client settings. Items received during the pause will still be acquired. Deathlinks received while paused will both kill you and unpause.
* DA/PW Warp Safety - Removes the warp prohibition which the game applies while player is in DA Prison cell or the Painted World.
* DA Prison Break Cutscene Safety - resets the flags that get set if you've pulled the lever twice, allowing the gate to the Pisacas to open.
* Additional options are available for the client's Font size.
## Fixes
* "Ghosts are not ghostly" setting now also removes the property of their attacks which make them unblockable while not cursed.
* Tracker autotabbing detected wrong map in a part of Upper Undead Burg.



## Version 0.2.4 - Laurentius Shop, Forced GH Lizard Spawns, and a DA Logic Update
* Version update -> 0.2.4. Both apworld and client have updated. Client is compatible with 0.2.x generated apworlds. Latest client required if using updated apworld.
* Feature: Added Laurentius's shop to limited_shop_item_shuffle-enabled locations. He is also prevented from moving on until you buy out his shop.
* Feature: Force lizard spawns in the Great Hollow on every load instead of the vanilla 1-in-3 occurrence rate, when lizard_shuffle is enabled.
* Fix: Corrected broken logic in Duke's Archives with Boss Fogwall Sanity on which didn't require Boss Fog Wall Key - Seath 1st Encounter for getting into the main prison area with the DA Prison Extra Key.

## Version 0.2.3 - Petrus, Ricard, I'm Sorry, and Loc Group Fixes
* Version update -> 0.2.3. Both apworld and client have updated. **Client is compatible with 0.2.x generated apworlds**. Latest client required if using updated apworld.
* Feature: Added Petrus's shop to `limited_shop_item_shuffle`-enabled locations.
* Feature: Added Ricard's Rapier and "I'm Sorry" Carving drops to the pool.


## Version 0.2.2 - hotfix (logic)
* Version update -> 0.2.2. Both apworld and client have updated. **Client is compatible with 0.2.x generated apworlds**.
* Fix: Fixed 4 kings, After Quelaag, and Demon Firesage access logic rules
* Fix: Added watchtower basement exits

## Version 0.2.1 - hotfix
* Version update -> 0.2.1. Both apworld and client have updated. **Client is compatible with 0.2.0 generated apworlds**.
* Fix: Key to the Seal was accidentally left unrandomized
* Fix: Remove debugging messages on shop hints
* Fix: Overlay issue

## Version 0.2.0 - Shops and Drops
* Version update -> 0.2.0. Both apworld and client have updated. **This release is not expected to be compatible with 0.1.x generated apworlds**.
* Update: Logic now uses Rule Builder. **As a result, v0.6.7+ of Archipelago is now a requirement.**
* Feature: More guaranteed items! See location changes below.
* Feature: New yaml options for shuffling items into the pool added: `boss_soul_shuffle`, `boss_humanity_shuffle`, `boss_bone_shuffle`, `bk_weapon_shuffle`, `lizard_shuffle`.
* Feature: Shop shuffle (limited)! Option `limited_shop_item_shuffle` can be enabled to add unmissable merchants' shop locations to the pool. Those whose shops are added are made invulnerable to prevent them being missable. More merchants are planned to be added in the future.
* Feature: Shop auto-hinting! Configurable with option `shop_hints`.
* Feature: Added `logic_to_access_firelink_altar` (default=Frampt) to let you choose which serpent logic will expect you to use to access it.
* Feature: Added `logic_to_access_totg` (default skull lantern), to let players choose either lantern or sunlight maggot, or nothing, as required for TotG logical access.
* Feature: Added `start_inventory_from_pool` - to allow players to remove items from the pool when adding them to their start inventory.
* Adjustment: Reclassified Humanity drops of 3 or more as "Useful" instead of Filler.
* Adjustment: Reclassified Boxes and Sewer Chamber key as "Useful" instead of Progression.
* Adjustment: Reclassified Mystery Key as "Filler" instead of Progression.
* Fix: Weight multiplier moved to Difficulty option group, and option groups updated.
* Fix: Added some points to help Autotracking of UB/UP in some spots.
* Fix: Updated early logic so Progression Balancing should no longer place almost all DSR progression items in extremely early spheres in multiworlds.
* Fix: Progressive Multiplier notifications now use regional formatting for percentage formatting
* Fix: Added Progressive Multiplier item popups in game.
* Fix: Warp to all bonfires should no longer cause a crash in Seamless Co-op.

### Location changes:
* Boss drops now are added to the pool. This means you could exclude and spare Sif, with the right options.
* Mimic drops now are added to the pool.
* Hydra in DB, Undead Dragon in VoD, Sunlight Maggot, Havel, Broken Pendant Golem, PW Fire Surge Zombie, LI Witch of Chaos drops all added to the pool
* With all sanities and shuffle options enabled, there are now about 710 checks.

## Version 0.1.5
* Version update -> 0.1.4. Both apworld and client have updated. **Client should be backward compatible with all 0.1.x generated apworlds**.
* Feature: Add PopTracker Auto Tabbing.
  * Note: for full tracker support in PopTracker, ensure your DSR PopTracker pack is up to date.  
  For full tracker support in Universal Tracker, ensure both your `dsr.apworld` and DSR PopTracker pack are up to date.
* Fix: For map tracking, Andre's now detected as being in Undead Parish instead of Upper Undead Burg.

## Version 0.1.4
* Version update -> 0.1.4. Both apworld and client have updated. **Client should be compatible with all 0.1.x generated apworlds**.
* Feature: Add `Soul Multiplier` and `Weight Multiplier` options - configurable via yaml option to be either be a static multiplier or require an option-defined number of "progressive" items to increase souls or reduce weight. Min/Max soul multipler is 20% to 500%, weight multiplier is 300% to 0%. Defaults are 100% for both and no such "progressive items". Soul multiplier changes via progressive item may not take effect until enemies are reloaded.
* Feature: More `goal_condition`s! Ornstein & Smough, Manus. Added along with `After O+S` location group - to exclude if you're using the O+S goal; this will exclude all normally Post-Lordvessel checks. `/goalcheck` will tell you what your goal is. Credit to BroodierLake140 from discord
* Feature: Tracker Map Auto Tabbing is available (and immediately available via Universal Tracker, with the Poptracker map pack). Controls also added to turn off sending this information from the client (for, e.g. co-op)
* Feature: Added `Item Lot Param` consistency check - should help catch issues if players didn't clean up their install after using a randomizer or other Param modifier.
* Fix: Send boss fogwall checks if their respective boss is killed without passing through it. You can now safely cheese the bosses (or try weird fog wall skips)
* Fix: Bonfire warp items (mainly used for debugging) weren't working and Catacombs and Chasm of the Abyss were swapped. Warning: these items are still not normally placed, nor considered for logic.

## Version 0.1.3 - "Keychains and Curses"
* Version update -> 0.1.3. Both apworld and client have updated. **Client should be compatible with all 0.1.x generated apworlds**
* Feature: Add `Fogwall Keychain` and `Boss Fogwall Keychain` key items - instead of the many Fog Wall Key items and Boss Fog Wall Key items, you now have 2 keychain items whose extended descriptions tell you which fog walls you have unlocked.
* Feature: Add `ghost_difficulty` yaml options - with possible values of `normal`, `ghosts_are_not_ghostly`, or (default) `rickert_sells_curses`. Less death-runs in New Londo! See the template yaml file or option creator tooltips for more information.
* Feature: Add `/options` command to print out the apworld options the client knows about.
* Fix: As a result of Fogwall Keychains, running out of key item slots should no longer happen, so the "player stops receiving key items after 64 key item slots are filled" issue will no longer occur.

## Version 0.1.2
* Version update -> 0.1.2. Both apworld and client have updated. **Client should be compatible with all 0.1.x generated apworlds**
* Feature: Add "warp_to_all_bonfires" - making all bonfires eligible to be warp targets - on by default. This still only unlocks warp points once you've rested at them. As a side effect, the target of the warp also becomes your new respawn point upon death/homeward/dark sign.
* Feature: Added to client "custom controls" the ability to change bonfire warp menu sort types (alphabetical, vanilla, progression), and to optionally use changed/enhanced names instead of "vanilla" ones.
* Feature: Added connection details and custom control options persisting between client sessions.
* Special thanks to discord user GhostEye85 for their code and help with the bonfire warping & settings persistence.

## Version 0.1.1
* Version update -> 0.1.1. Both apworld and client have updated. **Client should be compatible with all 0.1.x generated apworlds**
* Feature: `goal_condition` option, and `all_bosses` goal added. No longer will you only need 5 macguffins to fight Gwyn and beat the game! Note: DSAP does not prevent NG+ from triggering upon defeating Gwyn - it is recommended to leave him for last.
* Feature: Added goal tracking for `all_bosses` goal to `/goalcheck`
* Fix: Logic - Add Hellkite Bridge -> Upper Undead Burg Bonfire ladder connection
* Fix: Item Syncs were failing with null replacements
* Fix: Add faith requirements to Crescent Axe and Astoras Greatsword for starting rando purposes

## Version 0.1.0
* Version update -> 0.1.0. Both Apworld and Client have updated. **This Client version will NOT be compatible with earlier versions of the apworld.**
* Feature: Linux support - huge thanks to discord user @theabysmalkraken. From basic tests appears to work, but not tested thoroughly - should be considered somewhat more unstable.
* Feature: Starting loadout, gifts, and spells randomization - including yaml options for controlling them. See the options for more details.
* Feature: Server-delivered items - Items will now always be delivered by the server. This may cause a slightly delayed item popup.
* Feature: Synced "looted" items between saves - Now upon starting a new save on an in-progress slot, you'll get all the items that slot ever looted. For now, "empty" items at those locations will still exist in the world. Possible due to Server-delivered items.
* Feature: Synced "warp points" between saves/co-op on same slot.
* Feature: Custom Controls window for client settings. Settings do not yet persist between sessions, but are a lot easier to change. Deathlink can be more easily toggled from here as well.
* Feature - Item popup options - In the "Custom Controls" window, player can now change the categories of items for which they will get popups. Granular - can choose different settings for items that come from your own game & items sent to & from others' games.
* Feature: Yaml option (QoL) - Can Warp Without Lordvessel - on by default.
* Feature: Yaml option - Remove weapon stat requirements - off by default.
* Feature: Yaml option - Remove spell stat requirements - off by default.
* Feature: Yaml option - Remove miracle covenant requirements - for those miracles that have them - on by default.
* Feature: Add /lordvessel command - For players to use if placing all 4 souls at the Firelink Altar doesn't open the Kiln door. Intended to catch the case where the client didn't receive the items correctly - both getting diagnostics & making player whole (gives them the missing "received" items). Please provide the output to us in the dark-souls-1 discord channel if you have to use this command to help us debug this issue!
* QoL: Sanitization on host and slot, remove "/connect " prefix if it's in host string, and trim spaces from both strings.
* Fix: Logic - Basement Door access no longer requires Taurus Demon defeat
* Fix: Unreceivable items causing infinite rubbish loop. Now they will just display an error message instead.
* Fix: Improved messaging for case where player connects with save from a previous instance of a multiworld (when a 2nd room is created from 1 seed / AP_####.zip).
* Fix: DLC Boss Fog Walls added to `All DLC regions` location group.
* Code quality: massive refactoring of code which updates DSR item lots, messages, and params
* Documentation: Created Setup Guide and Game Page (linked at top of this file).

## Version 0.0.22.1 (Client Hotfix)
* Client Version update -> 0.0.22.1. Fully compatible with 0.0.22.0 worlds, but not compatible with apworlds at or below v0.0.21.
* Apworld is unchanged.
* Fix: Crashes, incorrect items when too many non-local items are located within DSR, due to incorrectly built item params.

## Version 0.0.22.0
* Version update -> 0.0.22.0. Both Apworld and Client have updated. **This Client version will NOT be compatible with earlier versions of the apworld.**
* Feature: The Item Pool is now generated based on the vanilla item pool, with slight modifications. You can actually get rings, and the Zweihander now! You can expect to get less Soul items / less souls from the average soul item compared to v0.0.21 and lower.
* Feature: See received items! Item popups will now appear for items received by other players. You can disable showing the popup for non-progression or all items via the `/ripshow` text command in DSAP (see `/help` for details)
* Feature: See sent items! AP Items as DSR Items: Items for other players, and your own Fog Wall Keys now show what they are in the standard in-game item popup, instead of showing up as prism stones. And no more of those stones weighing down your bag! They do still *look* like prism stones, though.
* Feature/Fix: Multi-save support! Now you (or somebody else!) can start a new character on your slot without risk of losing items! Note: Most local items will still have to be re-acquired in the new save. Same-slot seamless co-op play may also be possible (not thoroughly tested) - see the [Co-op Toleration](#Co-op-Toleration) section below.
* Feature: "Excluded Location Behavior" yaml option added, to allow for not randomizing excluded areas at all, instead of just making them have non-priority, non-useful randomized items.
* Feature: No more need to immediately battle through the difficult Catacombs immediately! Added yaml option `logic_to_access_catacombs`, which allows you to add additional conditions to catacombs logical access - via access to Andre, Undead Merchant (in Undead Burg), or Ornstein and Smough. Default is access to either Andre or the Undead Merchant.
* Feature: Yaml-less Universal Tracker (UT) support.
* Update: Doors checks have been removed (for now). They may be re-introduced in the future with a "door sanity" type of option.
* Update: Yaml options simplified - Fogwall Lock and Fogwall Sanity options combined into just Fogwall Sanity (same for the Boss equivalents).
* Update: Yaml option for "Locked Undead Asylum Fog Wall" was removed, and not folded into any other option. It too quickly caused BK mode.
* Update: Yaml option for "Singular Boss Souls" was removed, due to being irrelevant.
* Update: Yaml option for "Enable Master Key" was removed, due to being confusing. It is possible to add it into the pool via the Guaranteed Items option.
* Update: Added multiple text commands to the client: `/connect`, `/unstuck`, a limited `/warp` command for re-accessing blocked areas, `/ripshow` for limiting popups for items received from other games.
* Update: Saves will now keep track of the slot (and generated seed) they last connected to, and warn player if the save they load into was both 1) made by a v0.0.22+ client and 2) previously connected to a different slot (and seed). This should help guard against accidentally sending the checks completed by a save which was used for a different generated multiworld. Does not protect against this when loading v0.0.21 and lower saves.
* Fix: Account for shop items and un-randomized drops being in logic, instead of also adding them to the pool.
* Fix: Logic - Golden fogwalls no longer considered clearable until you can actually *place* the Lordvessel.
* Fix: Location name: Renamed `DR: Soul of a Brave Warrior - Ruins/Domain Shortcut` to `DR: Soul of a Brave Warrior - Ruins/Domain Elevator` for clarity
* Fix: Location name: Renamed `DR: Soul of a Brave Warrior - Chaos Door` to `DR: Soul of a Brave Warrior - Chaos Covenant Door`
* Fix: DLC Boss Fogs now made to work correctly.
* Fix: Broken Pendant, Duke's Archives Cell Key, Residence Key, Crest of Artorias, and Covenant of Artorias should now only be in their vanilla locations, instead of also randomized into the Item Pool.
* Fix: Some improvements to client behavior after reconnection to AP Server.
* Fix: Massive reduction of bandwidth and game data storage usage
* Fix: Pressing `Enter` while in the client text box will now submit text commands.

## Version 0.0.21.0
* Version update -> 0.0.21.0. Client is compatible with 0.0.20.0-generated apworlds.
* Feature: Add yaml option `fogwall_lock` - introduces AP items which are "keys" that you must acquire before you can go through fog walls. Default on.
* Feature: Add yaml option `boss_fogwall_lock` - like above, but for boss fog walls. Does not include Asylum Demon (first encounter), Sif, or Seath (2nd encounter), as all of them do not have fog walls upon your first entry to their arena.
* Feature: Add "Fogwall Sanity" and "Boss Fogwall Sanity" - get items when you pass through fog walls and the first time through boss fog walls, respectively.
* Feature: Add Universal Tracker (UT) support for importing poptracker maps.
* Feature: Added commands /fog and /bossfog for tracking which of the above keys you've acquired. Also added /lock to view all lockable events (currently only bossfogs and fogs).
* Feature: Added command /diag to collect diagnostic information. If you report a bug, you can include the screenshot from this output for more information.
* Feature: Add Overlay toggle (on by default).
* Feature: Autoscroll on by default.
* Feature: Upgrade information is now in spoiler log. 
* Fix: Goal should now reliably send upon defeating Gwyn. Made SendGoal put its work on the scheduler to avoid a deadlock, and added a message for when it does try to send.
* Fix: Various fixes to async processing.
* Fix: Added command /goalcheck to re-try sending the goal if goal conditions have been met (either Gwyn is defeated or player is in NG+). If it works or doesn't work, please send us a screenshot with the results.
* Fix: Logic - Require skull lantern for Tomb of the Giants.
* Fix: Logic - Added Kaathe entrance to the Lordvessel Altar/Kiln (was irrelevant before Fog Wall Lock)
* Fix: Logic - 2 demon ruins items require Orange Charred Ring
* Fix: Logic - Removed Upper Undead Burg -> Darkroot Basin connection that does not go through the Watchtower Basement.
* Fix: Logic - Add 2-way connections to relevant Entrances in the logic.
* Fix: Logic - Corrected/adjusted many region connections
* Fix: Logic - NL: Key to the Seal now requires Lordvessel (no longer potentially require killing the NPC)
* Fix: Logic - Make artificial logic only apply when both fogwall lock and boss fogwall lock options are off.


## Version 0.0.20.0
* Feature: Enable DLC (#50). Exclude-able as location group "All DLC regions" as noted below
* Feature: Game overlay to display AP messages from the DSAP client while in game (including received and found items). Note: Overlay may not show up in streams of the game on discord, etc, as it uses another window (which may appear mostly blank in the alt-tab display).
* Feature: Weapon Upgrades via yaml option (#48)
* Feature: Add /deathlink command to toggle it post-seed creation, and /help command to list DSAP-specific commands (#68)
* Feature: Add location groups (#62). Using this feature you can exclude whole groups of locations such as "All DLC regions" or "Painted World", "The Great Hollow", "Ash Lake", "Upper Blighttown Depths Side", etc (See [Location Groups](#Location-Groups) below). Excluding locations does not prevent them being randomized at this point, but only makes it so they should not have items classified as useful or priority.
* Feature: Add item groups (#62). Not excludable yet, but you are now able to mark them as local or non-local.
* Feature: Unstuck button (#64) - will teleport you to Firelink Shrine if you've at least reached there. Useful if stuck in the Duke's Archive without a key.
* Feature: Compatibility support for 0.0.19.1 and warning/error messages for unsupported apworld versions
* Fix: Goal detection now requires being in-game (#52)
* Fix: Items should now only be sent while player is actually in game - and queued for sending when received while they aren't in game (#71)
* Fix: Fixed Deathlink "desync" issue and potentially other random things failing due to incorrectly calculating addresses for their in-memory structures (#66)
* Fix: No longer replacing every enemy lot (#47)
* Fix: Embers are always added to the item pool, and only added once (#47)
* Fix: Firelink Shrine Chest behind Frampt ("key item lost and found") replaced with rubbish to prevent accidentally breaking AP logic (#64)
* Fix: Item pool - Soul spells added to pool instead of consumable soul items (#70)
* Fix: Location - nonexistent DA: Reah's Cell location removed (#47)
* Fix: Location - PW: Twin Humanities not being detected as "checked" fixed (#49)
* Fix: Location - PW: Velka's Rapier now requires Annex Key (#49)
* Fix: Location - PW: Gold Coin doesn't require Annex Key (#54)
* Fix: Location - PW: "Next to Stairs" check hint text improved
* Fix: Items - Elite Cleric Armor set added (#47)
* Fix: Post-Seath Arena entry logic (#61)
* General: Better error mesaging (#50, #65, #68, etc)
