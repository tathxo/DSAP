# Archipelago Multiworld Randomizer Apworld and Client for Dark Souls Remastered

## **This implementation is almost considered stable, but not complete. Expect minor bugs and issues.**

## Looking for downloads? See the [Latest Release](https://github.com/tathxo/DSAP/releases/latest).
## How does it work? See the [Game Page](/apworld/dsr/docs/en_Dark%20Souls%20Remastered.md).
## Setting up? See the [Setup Guide](/apworld/dsr/docs/setup_en.md).

#### Table of Contents
[Compatibility](#Compatibility)  
[Current Known issues](#Current-Known-issues)  
[Old Known issues](#Old-Known-issues)  
[Roadmap](#Roadmap)  
[Contributors](#Contributors)  
[Special Thanks](#Special-Thanks)  

# Compatibility
* This version has been tested with Dark Souls: Remastered, Steam version (App ver. 1.03.1 & Regulation ver. 1.04) on Windows 11, with Archipelago Launcher version 0.6.7. Using incorrect versions of Dark Souls: Remastered may result in a crash upon connecting.
* Linux has preliminary support via Proton with v0.1.0. See the Setup Guide for more information.

# Current Known issues
* Going to NG+ causes you to lose key items, and likely can result in a softlock. If playing without Release on Goal, or if playing with `goal_condition` of `all_bosses`, it is recommended to kill Gwyn only after doing everything else needed in your game.
* Upon receiving a Fog Wall Key, the related Fog Wall sometimes does not unlock. To work around this, completely close both the game and client (DSR and DSAP), then relaunch them and reconnect.
* Master Key chosen from character creation (whether as a gift or thief starting item) is not ever considered to be in-logic. The `Randomized Starting Loadout` and `Randomized Starting Gift` options replace the master key from the thief's starting item and the starting gifts respectively. A master key that comes from the multiworld (if shop shuffling is enabled), however, will put its available locations in-logic.
* If you give a later Ember to a blacksmith before an earlier one in the same chain, they might lock you out of some upgrades. This is a vanilla bug, but will be mitigated in the future with "progressive embers".
* Placing Lord Souls at Firelink Altar may not open the door - This seems to be due to not having received some number of the Lord Souls or Lordvessel. We could use information for this - If you see this, please run the /lordvessel command, which will both provide diagnostic information & the missing items. Please provide a screenshot of the output with any additional context you can provide about the missing items to the dark-souls-1 channel in the Archipelago discord (such as, if you know it, did the items come in while you were offline, was it with other items, etc).
* Using "Can Warp Without Lordvessel" option results in two unintended behaviors when the player does not have the Lordvessel: Frampt takes you into the Firelink Altar (expecting you to place it), and Ingward in New Londo will grant you the "Key to the Seal" location check. As workarounds: the first can be escaped by using the "unstuck" button (or homeward, a homeward bone, or dark sign), and the second is just an unintended "out of logic" check.
* "Warp to all bonfires" lets players do Undead Asylum 2nd visit checks out of logic - before access to the Firelink-Parish elevator.

# Old Known Issues
* v0.2.6: rickert_sells_curses for ghost_difficulty does not work (fixed in v0.2.6.1 of client)
* v0.2.6.2 - v0.1.2: Occasional client crash related to bonfire syncing code (fixed in v0.3.0)
* v0.2.2 - v0.2.0: Location Groups "All DLC regions" and "After O+S" did not include merchants, so even when excluding those groups you could end up with those merchants being randomized and/or having progression items.
* v0.2.1 - v0.2.0: Logic - 4 kings not logically requiring Covenant of Artorias if boss fogwall sanity is off.
* v0.2.1 - v0.2.0: Logic - Demon Firesage not logically requiring Lordvessel if boss fogwall sanity is off.
* v0.2.1 - v0.2.0: Logic - After Quelaag (and therefore Early Demon Ruins) considered in logic without Quelaag boss fog wall even when boss fogwall sanity is on.
* v0.2.0: Key to the Seal is in its vanilla location.
* v0.1.5 - v0.1.2: with Seamless Co-op: Warping crashes the game, potentially both for host and client.
* v0.1.2 - v0.1.0: Player no longer receives key items after getting 64 key items. In vanilla, there are With fogwall sanity and boss fogwall sanity on, there are 84 total "key items", vs the 64 slots available for key items. **If not using boss fogwall sanity, this limit will not be reached.** If you are using both fogwall sanities, you can work around the issue by dropping or depositing any fogwall key items into your bottomless box, handing in embers immediately, etc. The "fogwall key" items in DSR are not actually needed to pass through their corresponding fog walls. As soon as you have received the AP item, the fog wall should become passable, whether or not it is in your actual DSR inventory. This is fixed in v0.1.3 with the implementation of "fogwall keychains"
* v0.1.0 and above: /help function doesn't provide useful output.
* v0.0.22.0 and v0.0.21.0: Hard lock / infinite loop of receiving Rubbish if player has been /send'd a valid AP item that the client doesn't know about (Estus flask, Event items, etc). Resolved in v0.1.0 with an error message instead.
* v0.0.21.0: Dispelling of Golden fogwalls inconcorrectly considered in logic once player had Lordvessel, even if it cannot be placed at Firelink Altar.
* v0.0.21.0: Boss fog walls in the DLC do not correctly "Lock" with boss fog wall locks on.
* v0.0.21.0 and lower: Once a save receives an item from the server, it cannot be re-received to a new save or different player. Fixed with v0.0.22.0 (`Multi-save support!`).
* v0.0.21.0 and lower: Prism stone received at locations in DSR player's game which are replaced with other multiworld players' items. Updated to no longer occur with v0.0.22.0 (`AP items as DSR items`).
* v0.0.21.0 and lower: Items will only ever be sent to one save. This is fixed in v0.0.22.0+.
* v0.0.20.0 and lower: Goal may not send upon completion. It is recommended to upgrade the DSAP client to v0.0.21.0, connect, and run the /goalcheck command. v0.0.21.0 of the client is fully compatible with v0.0.20.0-generated apworlds.
* v0.0.19.1 and lower: If you receive an item while on the main menu, it will be lost, requiring admin intervention. **For safety, you should only run the client once loaded into game.**
  * Furthermore, **you should close the client before quitting to menu or quitting the game.**
* v0.0.19.1 and lower: Looting the "key item chest" in Firelink Shrine behind Frampt **will break logic for DSR**. In a vanilla playthrough, this chest is usually empty/already open, and only has items if you somehow don't have a key item you "should have", depending on where you are in the game. In a randomizer environment, those normal circumstances don't apply! As an example: if you loot this chest after looting the vanilla "Basement Key" location, it will have a Basement Key - but in AP randomizer that key can even be in another game! In v0.0.20+ it gives rubbish instead.
* v0.0.19.1 and lower: On reconnect, player can receive duplicate items. The items are specifically those from "door"-type location checks in their own world.
* v0.0.19.1 and lower: Some enemy drops (invaders, Havel, etc) are erroneously replaced with prism stones, but do not grant an AP item. The player should get the standard enemy drop in these locations instead.
* v0.0.19.1 and lower: Not receiving deathlinks - a potential workaround is to close DSAP client, completely exit game to desktop, relaunch DSR + DSAP, load in with your character, and then reconnect with DSAP client. This occurs when the game happens to load your player character information near enough to a 65k boundary (limit of a 2^16 "short" int), which could in some cases happen each time you load in. Anecdotally, restarting the game from desktop makes it most likely to allocate your memory in a better spot. This is fixed in v0.0.20+.
* v0.0.19.1 prerelease: While unhollowed/human, the player is detected as "not in game". This can result in no items or deathlinks being sent to other players.
* v0.0.18.3: DSR game and DSAP.client.exe both crash upon connect - you must load into the game and be able to move your character around before connecting with the client.
* v0.0.18.2 and lower: Items do not get replaced. Upgrade your client version.

# Roadmap
## At some point
* Feature: Enemy drops randomized
* Traps
* Option to consider certain in-game skips logical.
* Fog randomizer

# Contributors
* tathxo (aka noka) - Maintainer (as of May 2026)
* ArsonAssassin - Creator and Maintainer from initial creation in Oct 2024 through May 2026, creator of the memory library "Archipelago.Core" used heavily by this implementation.
* Nave - Contributor, research/reverse engineering, AP Icon Patcher & creator of the `dsr_ap_logo.png`
* BroodierLake140 (discord) - Contributor, O+S and Manus goals
* DeeKay - Contributor, "Allow Skips" Logic
* TheAbysmalKraken - Linux-enabling fix in dependant memory library
* GhostEye85 (discord) - Contributor, Settings Persistence and Bonfire Warping features and code
* ahhhreptar (discord) - Provided a 2nd method for linux via the `launch_dsr.sh` script
* Edgarra1619 - Logic fix

# Special Thanks
DSAP is built upon the work of many Souls modders before us.  
It would not be possible without the information gathered by, using tools created by, and with feedback and advice from various members of the Souls modding community.  

Special thanks to:
* [thefifthmatt](https://github.com/thefifthmatt), not only for his work with DarkScript3/mattscript and his other souls randomizers (including Matt's DS1 Enemy Randomizer, an excellent add-on to this AP implementation!), but for discussion and advice on both AP topics as well as various game internals, both directly and through streams.
* HotPocketRemix, for his [DSEventScriptTools](https://github.com/HotPocketRemix/DSEventScriptTools), as well as for creating the original [Dark Souls Item Randomizer](https://www.nexusmods.com/darksoulsremastered/mods/86), which is a ton of fun to play & has been an inspiration and motivation to improve this one.
* Tremwil for [an excellent writeup](https://me3.help/en/latest/blog/posts/arxan-reversing-1/) about certain weird/fraught internals of the game
* [?WikiName? (the souls modding wiki)](https://www.soulsmodding.com/doku.php?id=start) and its editors/contributers - for easily referencable + readable param information, map names, tool guides and tutorials, links to flags, etc.
* Modders in the `?ServerName?` discord server, including Axi! (axd1x8a), fiend (treacherousfiend), and Natalie (nex3), for answering my (sometimes naive/vauge/simplistic) questions
* The players in the `Archipelago` discord's `#dark-souls-remastered` channel providing feedback and reports of issues, as well as for providing tech support and help to other players.

Special thanks to the creators of the following tools:
* [Smithbox](https://github.com/vawser/Smithbox) by Vawser, and all the others who contributed to it, for being an excellent tool for examining game data
* [DarkScript3](https://github.com/AinTunez/DarkScript3), created by AinTunez and maintained by thefifthmatt, useful for examining game event data and learning about the game, as well providing event instruction and parameter descriptions.
* [DSEventScriptTools](https://github.com/HotPocketRemix/DSEventScriptTools), created by HotPocketRemix, which served as another very useful tool for looking and searching through the game's event information.
* [DSR Debug Menu mod](https://www.nexusmods.com/darksoulsremastered/mods/266), created by horkrux, which has saved me a ton of time and let me poke around in game to learn about what information it has
* [ESD Studio](https://github.com/GompDS/ESDStudio) by GompDS, used for looking at Talk scripts (NPC, bonfire, and other menu dialogue)
* [DSR Gadget Local Loader](https://github.com/Nordgaren/DSR-Gadget-Local-Loader) by Nordgaren and Meikk99
* [DSR Gadget](https://github.com/JKAnderson/DSR-Gadget) by TKGP
* [SoulsFormatsNEXT](https://github.com/soulsmods/SoulsFormatsNEXT), originally developed by TKGP ([SoulsFormats](https://github.com/JKAnderson/SoulsFormats)) but now maintained by the community 
* [SoulSplitter](https://github.com/FrankvdStam/SoulSplitter) by [FrankvdStam](https://github.com/FrankvdStam) (aka 1wasted)
