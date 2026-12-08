using UnityEngine;

/*
 * Welcome to end of 2026 Tyler! I'm working on the sound now, and it's a doozy coming back to all of this.
 * I'm going to create a bible, or chart, to help me make sense of this.
 * Within the overarching scripts folder, we have (loose) the fundamental game features:
 * Joining (2 player), Pause (*THIS SCRIPT IS EMPTY*), and an input layout.
 * 
 * Within the FightingGameSOs folder (BTW, not that the folder adheres to the name, but a scriptable object
 * Is a piece of data that exists as its own standalone serialized data container, not tied to a gameobject)
 * 
 * DATA: the creation of our systems
 * >AttackLevelData: Attack levels + properties; frame advantage calculations
 * >FGEnums: Directional/motion inputs; attack/block types/heights; on-hit states; ground/air tech; combo rules
 * >FrameData: Establishing Frame Data, cancel-ability, damage, meter gain
 * >HitboxData: Establishing a system to create manipulable rectangular hitboxes; attack momentum
 * >MotionInput: Establishing a system for differing motion inputs
 * 
 * SCRIPTABLE OBJECTS: Creating Unity editor windows to easily create characters, moves, movesets, and stages
 * 
 * RUNTIME: Scripts that run while the game is active (not NECESSARILY fighting though)
 */
