// Eclipsia — Chapter 1: Ashes of the West — dialogue v1
// Authorised by Neonyne 2026-12-26 ("Write chapter 1 dialog first").
// Text only, no voice acting. Fixed authored story, no branching.
// Canon: gdd-canon §23-§28; staging chapter-outlines-detail Ch.1;
// voices content/voice-cards-core.md (Elyra/Nia/Maren/Alba).
// Guardrails: hint tier only; no creator/purpose/entity reveal;
// no respawn reference; Dawnbrand by sanctuary resonance, not by
// protecting Nia; naming at first sanctuary after Dawnbrand, before
// the meal (§25.7); Nia's "El" is NOT used in Ch.1 (established Ch.2).
// Game format: GAME-FORMAT.md (box/choice/trigger rules, validator
// Tools/validate_dialogue.py). Each knot is one triggered scene and
// ends DONE; gameplay diverts to knots by trigger, never plays the
// whole chapter in one sequence.
// Line IDs: #id:ch1_<scene>_<nnn> — stable, never reuse a retired ID.
// Speaker tags: #speaker:<id>. Stage beats: #speaker:stage.

-> ch1_wake

=== ch1_wake ===
// Beat 1: wake among the dead. No memory, no name, no exposition.
White light. Wind. Banners that do not move. #speaker:stage #id:ch1_wake_001 #trigger:game_start
Damage. #speaker:elyra #id:ch1_wake_002
Memory... not found. #speaker:elyra #id:ch1_wake_003
Her white shards rise with her, uneven. Some are cracked through. #speaker:stage #id:ch1_wake_004
No survivors. #speaker:elyra #id:ch1_wake_005
...Including me? #speaker:elyra #id:ch1_wake_006
She sets a fallen helmet down exactly where it was. #speaker:stage #id:ch1_wake_007
Grass grows through it. Someone was here. #speaker:elyra #id:ch1_wake_008
-> DONE

=== ch1_first_fight ===
// Tutorial fight: weak remnants. Her output visibly caps.
Armour stands up wrong among the remains. #speaker:stage #id:ch1_fight_001 #trigger:first_combat
Hostile. #speaker:elyra #id:ch1_fight_002
The shards snap into formation. Her body remembers first. #speaker:stage #id:ch1_fight_003
I know how to do that. #speaker:elyra #id:ch1_fight_004
Why do I know how to do that? #speaker:elyra #id:ch1_fight_005
A shard dims. Something in her chest pulls, then stops. #speaker:stage #id:ch1_fight_006
Not enough. I need... more. #speaker:elyra #id:ch1_fight_007
-> DONE

=== ch1_found ===
// Beat 2: found, not summoned. Nia/Maren on the road home from Millow.
// Nia's own want planted: trusted with the herb run alone (§28.4).
Maren. Maren, stop. There is a girl in the field. #speaker:nia #id:ch1_found_001 #trigger:meet_nia_maren
Nia, stay on the road, the pools here are— #speaker:maren #id:ch1_found_002
She is standing in it, Maren. Standing. Look at her hands. #speaker:nia #id:ch1_found_003
I am not hostile. #speaker:elyra #id:ch1_found_004
Good. Sit down anyway. Your hands are shaking. #speaker:nia #id:ch1_found_005
They shake. I do not know why. #speaker:elyra #id:ch1_found_006
Cold, shock, or damage — if it is damage, I need to see where, before we walk anywhere. #speaker:maren #id:ch1_found_007
The shards. They are cracked. They are... mine. #speaker:elyra #id:ch1_found_008
Yours. Right. Maren, she has glass birds and no coat. #speaker:nia #id:ch1_found_009
They are not birds. #speaker:elyra #id:ch1_found_010
Then they can be not-birds at the sanctuary. Up. Slowly. #speaker:nia #id:ch1_found_011
What is your name? For the register, if we get that far. #speaker:maren #id:ch1_found_012
I do not have one. #speaker:elyra #id:ch1_found_013
Everyone has one. You just lost yours. Different thing. #speaker:nia #id:ch1_found_014
Nia. The herbs first, then your aunt, then— #speaker:maren #id:ch1_found_015
I carried them the whole way, did I not? Alone would have been fine. #speaker:nia #id:ch1_found_016
Alone is not the same as fine, and Alba will say so at length. #speaker:maren #id:ch1_found_017
Aunt Alba says everything at length. Then she feeds you. Come on. #speaker:nia #id:ch1_found_018
Who are you? #speaker:elyra #id:ch1_found_019
Nia. That is Maren Holt. He checks pulses and worries professionally. #speaker:nia #id:ch1_found_020
Maren Holt. #speaker:elyra #id:ch1_found_021
Healer, mostly. If the shaking gets worse on the road, you tell me before you fall, not after. #speaker:maren #id:ch1_found_022
Why help me? #speaker:elyra #id:ch1_found_023
You are hurt and the road is ours. Eat later, questions later. Walk. #speaker:nia #id:ch1_found_024
-> DONE

=== ch1_sanctuary ===
// Beat 3: first sanctuary. Dawnbrand resonance; Dual Blades assemble.
// A key turning, not a gift. Seraphine notices; Elyra does not know.
The shrine light answers before anyone touches it. #speaker:stage #id:ch1_sanc_001 #trigger:sanctuary_resonance
It does that for travellers. Usually slower. Usually... less. #speaker:maren #id:ch1_sanc_002
It is warm. The pulling stopped. #speaker:elyra #id:ch1_sanc_003
Sit. Breathe. If the light is mending you, let it finish before pride starts. #speaker:maren #id:ch1_sanc_004
The cracked shards brighten, edge first, like dawn on glass. #speaker:stage #id:ch1_sanc_005
Something is turning. Inside. Like a key. #speaker:elyra #id:ch1_sanc_006
Maren, her not-birds are doing a thing. #speaker:nia #id:ch1_sanc_007
I see it. Nobody touch her — if this is resonance, interrupting it could— #speaker:maren #id:ch1_sanc_008
The shards divide, two lines of white crystal, blade-shaped. #speaker:stage #id:ch1_sanc_009
They changed. I did not tell them to. #speaker:elyra #id:ch1_sanc_010
Two blades. Yours, though. They still look like yours. #speaker:nia #id:ch1_sanc_011
Dawnbrand. That shape has a name in the old— no. Forget I said that. #speaker:maren #id:ch1_sanc_012
What old thing, Maren Holt? #speaker:elyra #id:ch1_sanc_013
Old songs. Half of them wrong, and I cannot tell which half. #speaker:maren #id:ch1_sanc_014
Songs later. Something is coming up the causeway. Hear it? #speaker:nia #id:ch1_sanc_015
Remnants. They heard the light too, or the— either way, behind the shrine, Nia. #speaker:maren #id:ch1_sanc_016
Behind me is better. Nothing reaches her there. #speaker:elyra #id:ch1_sanc_017
-> DONE

=== ch1_naming ===
// Beat 4 (§25.7): naming at the sanctuary, after Dawnbrand, before
// the meal. Plain person's name. No "El" yet. Player verb: acceptance.
Wait. Before fighting. She needs a name to shout at. #speaker:nia #id:ch1_name_001 #trigger:name_accept
That is not how names— Nia, the causeway— #speaker:maren #id:ch1_name_002
Elyra. #speaker:nia #id:ch1_name_003
... #speaker:elyra #id:ch1_name_004
It fits your face. Say it back, so it is yours. #speaker:nia #id:ch1_name_005
* [Accept the name]
    Elyra. #speaker:elyra #id:ch1_name_006
- Good. Elyra, the causeway. Maren, stop looking like that. #speaker:nia #id:ch1_name_007
Like what? I am counting exits, that is all I am doing. #speaker:maren #id:ch1_name_008
Elyra. I will keep it safe. #speaker:elyra #id:ch1_name_009
Names are not kept safe, they are used. Use it. Fight. #speaker:nia #id:ch1_name_010
-> DONE

=== ch1_boss_intro ===
// Beat 5a: remnant intro, triggered on clearing entry (pre-fight).
The remnant wears a banner for a shroud. It remembers a war. #speaker:stage #id:ch1_boss_001 #trigger:remnant_boss_intro
It is bigger. The blades are... ready. #speaker:elyra #id:ch1_boss_002
Elyra, its left side drags — if the corruption holds it together, cut where it gathers. #speaker:maren #id:ch1_boss_003
Where it gathers. Understood. #speaker:elyra #id:ch1_boss_004
The blades sing white. The purple in it does not. #speaker:stage #id:ch1_boss_005
-> DONE

=== ch1_boss_outro ===
// Beat 5b: remnant broken, triggered on boss defeat (post-fight).
It falls. The shrine light steadies, and stays. #speaker:stage #id:ch1_boss_006 #trigger:remnant_boss_outro
It is quiet now. The light is staying. #speaker:elyra #id:ch1_boss_007
Sanctuary secured. Graves stay, but the road is ours again. #speaker:maren #id:ch1_boss_008
You did that. With the not-birds. Blades. Whatever. #speaker:nia #id:ch1_boss_009
I had a name to shout. It helped. #speaker:elyra #id:ch1_boss_010
-> DONE

=== ch1_briarford ===
// Beat 6: Alba's first meal. Elyra's first food; soup recipe kept.
// Alba enters the name in the register beside ordinary names.
Aunt Alba! We brought herbs, and a person. #speaker:nia #id:ch1_meal_001 #trigger:first_meal
A person first, herbs second. Sit, child. You look hollow. #speaker:alba #id:ch1_meal_002
I am Elyra. #speaker:elyra #id:ch1_meal_003
Elyra, then. Eat first, child. The road waits outside. #speaker:alba #id:ch1_meal_004
What is this? #speaker:elyra #id:ch1_meal_005
Soup. Aunt Alba's. Best in Briarford, ask anyone. #speaker:nia #id:ch1_meal_006
It is warm. #speaker:elyra #id:ch1_meal_007
Slowly. If you have not eaten in— whenever, slowly, or it comes back up. #speaker:maren #id:ch1_meal_008
It tastes like... I do not have the word. #speaker:elyra #id:ch1_meal_009
Good is the word. More? #speaker:alba #id:ch1_meal_010
More, please. #speaker:elyra #id:ch1_meal_011
There. Now the register, while the soup settles. Name? #speaker:alba #id:ch1_meal_012
Elyra. Just Elyra. She picked it up today. #speaker:nia #id:ch1_meal_013
Just Elyra is plenty. Between the miller and the midwife. #speaker:alba #id:ch1_meal_014
I am in a book. With ordinary names. #speaker:elyra #id:ch1_meal_015
Ordinary is not small, child. Ordinary is the point. #speaker:alba #id:ch1_meal_016
Teach me the soup. Please. So I remember it correctly. #speaker:elyra #id:ch1_meal_017
Tomorrow. Tonight you sleep under a roof, like a person. #speaker:alba #id:ch1_meal_018
-> DONE

=== ch1_close ===
// Beat 7: quiet close. Maren watches, does not ask the question.
A roof. A door that closes from inside. #speaker:elyra #id:ch1_close_001 #trigger:chapter1_close
Bed is there. Boots off. Glass birds wherever they sleep. #speaker:nia #id:ch1_close_002
They do not sleep. I think I do. #speaker:elyra #id:ch1_close_003
Then sleep, Elyra. We are downstairs if the shaking starts. #speaker:maren #id:ch1_close_004
Maren Holt. You looked at the blades like a song. #speaker:elyra #id:ch1_close_005
Old songs, like I said. Rest first. Questions keep better than soup. #speaker:maren #id:ch1_close_006
Good night, Nia. Good night, Maren Holt. #speaker:elyra #id:ch1_close_007
Night, Elyra. Breakfast is not optional. #speaker:nia #id:ch1_close_008
Far behind them, the sanctuary light is still lit. #speaker:stage #id:ch1_close_009
-> DONE
