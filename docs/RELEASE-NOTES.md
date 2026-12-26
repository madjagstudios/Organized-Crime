# Organized Crime release notes

## 3.0.0 candidate · Bigger Business

Vince has one last order for you. When he misses his shift, the family hands you the keys to a waterfront office. One ship, a small crew and a list of jobs are yours to manage. What happened to Vince is a question the family would rather you left alone.

### Before you load

This single-player candidate targets Schedule I 0.4.9f5 (IL2CPP beta), MelonLoader 0.7.5 and [S1API Forked 3.3.0 by ifBars](https://github.com/ifBars/S1API/releases/tag/v3.3.0). Back up the entire save slot, including the OrganizedCrime folder. Use a separate test installation.

Install MelonLoader first. For a manual install, copy S1API.Il2Cpp.MelonLoader.dll into Mods, S1APILoader.MelonLoader.dll into Plugins and S1Interop.Runtime.dll into UserLibs. Copy this archive’s Mods/OrganizedCrime.dll into Mods, replacing any older copy. Start the game normally. Keep the backup for any downgrade.

### Getting to the Dock

- At family HQ, use the office computer to check story progress and upgrades. At a prompt, press F5 to interact, Enter to choose, N to cycle or confirm, and Esc to leave.
- Own the Syndicate Warehouse for 21 in-game days and complete at least three warehouse demands. Finish active jobs and outstanding demands, settle Arthur's make-goods and pay overdue cuts. Meet Vince at the Small Warehouse in Northtown. The two warehouses are separate.
- After Vince's assignment, check your messages. Use Dispatch on his office computer to accept your first order. Pick up the supplied cargo, carry it to Bay 01, load the ship and return to Dispatch to send it out. Collect payment on return.
- After buying the Dock and finishing an owner voyage, expand the pier through six levels. Ship capacity increases from 80 to 160, 240, 280, 360 and finally 480 units. Prior upgrades count toward the price. Larger jobs pay more through volume. Check payroll, operating costs and the time remaining before committing.

### Consequences

Campbell's local pressure and federal scrutiny are tracked separately. After the story, investigations can interrupt shipments and bring agents to your properties. Your choices during questioning affect employee trust. Check the office Journal for orders, affected addresses and return dates.

Repeat cases can hold a hire and a dealer, take part of your bank balance and seize a property. Waiting clears timed holds. A seized property stays locked until you buy it back at its entrance after review. The contents remain inside. At maximum federal heat, agents may open fire even if you have not attacked anyone.

### Beta fixes and limits

The family Journal follows payment, hiring and warehouse objectives. Family deadlines in the office and new warehouse orders from Nell use the day shown on the desktop clock. Dispatch shows the last day to pay before bonuses pause.

Officers finish their facial animation before leaving a lethal pursuit. Returning to the main menu before quitting is recommended. Direct exits from the world can log native lighting and pause-menu errors. Multiplayer remains unsupported.

## 2.0.0: Chapter 3

Requires Schedule I 0.4.7 (default branch) and S1API 3.2.1. Your 1.0 saves
carry over. Chapter 3 starts on its own once you've finished Nell's six 1.0
jobs, ending with The Envelope.

- **Working for the family:** Nell offers repeatable dead drops, package
  recovery, emergency supply, safehouse storage runs, cash movements and
  property shutdowns. Offers show the reward and deadline before you accept,
  and you can turn them down. Paid deadline extensions, trust milestones and
  one overnight line from Nell each night are available.
- **Arthur Selby:** failed jobs leave a make-good to pay. Arthur comes to
  collect in person, and if you stay overdue he'll beat you.
- **The Syndicate Warehouse:** buy the family's warehouse on the docks for
  $300,000, hire up to 20 staff in three tiers, and pay the family $30,000 a
  week. Fill weekly production demands at the HQ family locker and get paid
  for each batch you hand over.
- **Chief Campbell and the police:** the file-wipe price climbs from $25,000
  to $35,000 with a daily late fee, and you can pay at any time. A $30,000
  weekly protection retainer prevents lockdowns and checkpoints and reduces
  patrols. Unpaid lockdowns lead to a forced Wanted chase after 24 hours.
  Checkpoints, evening patrols, crackdown sweeps and property raids add
  pressure at Watched and Critical heat. Raids can seize up to a quarter of
  the product at one site, at most once a week; the HQ family locker, dead
  drops and job stashes are never touched.
- **Fixes and quality:** Nell texts once per hand-over, leaving a save with
  the warehouse no longer throws errors, cloned police no longer render as
  black figures or carry stray equipment, loading is faster than in 1.0,
  and logs are quieter while failures remain clearly reported.

The shutdown job pays $15,000-$20,000 to keep one operating owned property
quiet for twelve game hours, with two days to finish. Monitoring covers
employee work and chemistry stations, lab ovens, mixing stations, cauldrons
and drying racks; manual pressing, packaging and laundering are not detected.

**Known limits:** Chief Campbell still uses a plain messaging icon. In a
multiplayer session the mod loads, but the story and police pressure stay off.

**Not in this release / coming later:** a forklift and a backpack for the
warehouse, multiplayer support, and the family's later chapters.

## 1.0.1

- Nell's first offer now arrives within seconds of the cartel's defeat,
  even when it happens mid-session. Previously, players had to return to
  the menu and reload their save to receive it.
- A few progression bug fixes.

## 1.0.0

- **The Vacuum arc:** six missions from Nell Grey: Small Courtesy, Wrong
  Address, A Room With No Name, Short Notice, Keep the Lights Off and The
  Envelope. Keep the Lights Off uses a production census; The Envelope
  uses an HQ closet deposit.
- **Nell Grey:** the primary contact. Her portrait borrows the vanilla NPC
  `lily_turner`'s icon and can be overridden through
  `OrganizedCrime.NellPortraitNpcId`.
- **Arthur Selby:** the enforcer, reachable by phone on failure paths.
- **Chief Campbell:** messages at the first arrest and every Watched and
  Critical crossing. He demands $15,000 to wipe the arrest record, rising
  to $20,000 and then $25,000 on a decline. At Critical heat, he announces
  a round the clock curfew lockdown that lifts on payment or when heat
  cools below Watched.
- **The Syndicate HQ:** a hidden interior with nine native 20-slot storage
  closets for the hold-room and cash-gate missions.
- **Local Heat and Known Offender:** a bounded police response dispatches
  two officers at Watched or Critical heat.
- **Performance:** repeated scene scans were removed; the HQ interior
  still rebuilds at load and save boundaries.
