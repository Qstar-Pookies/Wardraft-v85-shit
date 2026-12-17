// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
[CreateAssetMenu(menuName = "WARDRAFT/Deathmatch Settings", fileName = "DeathmatchSettings")]
public class DeathmatchSettings : ScriptableObject // TypeDefIndex: 485
{
	// Fields
	[Header("Mode")]
	[Tooltip("The deathmatch flow runs (lobby -> match -> results). Off = the old free-play sandbox.")]
	public bool enabled; // 0x18
	[Tooltip("Run the deathmatch only on the Winter map (the arena stays the sandbox for the old tests).")]
	public bool winterOnly; // 0x19
	[Header("Times (s)")]
	public float lobbyCountdown; // 0x1C
	[Tooltip("All players ready: short 3-2-1 instead of the rest of the countdown.")]
	public float allReadyCountdown; // 0x20
	public float matchLength; // 0x24
	[Tooltip("Late joiners spawn straight into the match only during the first this-many seconds.")]
	public float joinInProgressUntil; // 0x28
	[Tooltip("Last seconds: big on-screen countdown + tick.")]
	public int finalCountdown; // 0x2C
	[Tooltip("After the timer: nobody can be hurt, free roam this long.")]
	public float freeRoam; // 0x30
	public float fadeToResults; // 0x34
	public float resultsLength; // 0x38
	public float respawnDelay; // 0x3C
	public float spawnProtection; // 0x40
	[Tooltip("The authority re-sends the full match state this often (also covers lost / late messages).")]
	public float stateResendInterval; // 0x44
	[Header("Lobby viewpoint (Map_Winter: 13 m up by the south fence, BELOW the treetops, looking north over the map)")]
	public Vector3 lobbyEye; // 0x48
	public float lobbyYaw; // 0x54
	[Tooltip("Board in front of the lobby eye: distance, height below the eye, width (m).")]
	public float boardDistance; // 0x58
	[Tooltip("Board in front of the lobby eye: distance, height below the eye, width (m).")]
	public float boardBelowEye; // 0x5C
	[Tooltip("Board in front of the lobby eye: distance, height below the eye, width (m).")]
	public float boardWidth; // 0x60
	public float laserLength; // 0x64
	[Header("Loadout every life")]
	public string pistolKey; // 0x68
	[Tooltip("Spare mags in the spawn pistol's own reserve (ammo lives on the gun).")]
	public int pistolSpareMags; // 0x70
	public int grenades; // 0x74
	[Tooltip("Random ground samples tried per spawn pick.")]
	[Header("Spawning")]
	public int spawnSamples; // 0x78
	[Tooltip("Spawns are at least this far from every living player (relaxed step by step if the map has no room).")]
	public float spawnMinFromPlayers; // 0x7C
	[Tooltip("...and at least this far from every spawn reserved in the last spawnReserveSeconds.")]
	public float spawnMinFromReserved; // 0x80
	public float spawnReserveSeconds; // 0x84
	[Tooltip("Ground steeper than this is not a spawn.")]
	public float spawnMaxSlope; // 0x88
	[Tooltip("Clear radius round the spawn (walls, props, trees, fence).")]
	public float spawnClearRadius; // 0x8C
	public float spawnClearHeight; // 0x90
	[Tooltip("Keep this far from the outer wall's inner face.")]
	public float spawnWallMargin; // 0x94
	[Tooltip("Score bonus (m) for a spawn no living player can see.")]
	public float spawnHiddenBonus; // 0x98
	[Header("Supply drops")]
	public float dropInterval; // 0x9C
	[Tooltip("First wave this long after the match starts (then every dropInterval: 1:00, 2:00, 3:00, ...).")]
	public float firstDropAfter; // 0xA0
	public int planesPerWave; // 0xA4
	[Tooltip("Guns per crate (all guns of a wave are different; never the OG pistol).")]
	public int gunsPerCrate; // 0xA8
	[Tooltip("Flight height above the map's ground (m): just over the Tall Tower roof (21 m) + its zipline mast, with clearance, so the planes read under the fog.")]
	public float planeAltitude; // 0xAC
	[Tooltip("Each further plane of a wave flies this much higher (its own lane; the plane is ~8.5 m tall): planes never touch, even where their paths cross.")]
	public float planeLaneStep; // 0xB0
	[Tooltip("...and the wave's planes are also kept at least this far apart sideways (m, plane centres, whole pass) when a heading allows it (wingspan 32 m).")]
	public float planeMinSeparation; // 0xB4
	[Tooltip("Map-wide air-raid siren (2D, everyone): starts this long before the wave's planes are over their drop spots...")]
	public float sirenLead; // 0xB8
	[Tooltip("...and fades out over this long as they pass (s).")]
	public float sirenFadeOut; // 0xBC
	public float sirenVolume; // 0xC0
	[Tooltip("Heavy cargo plane, slow drone (m/s). The release time follows from it (over the landing spot).")]
	public float planeSpeed; // 0xC4
	[Tooltip("Planes start / end this far from their landing spot (deep in the fog): 2 x 210 m at 12 m/s = a ~35 s pass.")]
	public float planePathHalfLength; // 0xC8
	[Tooltip("The engine drone fades in from / out into the fog over this long at the start / end of the pass (s).")]
	public float planeSoundFade; // 0xCC
	[Tooltip("The 2 crates of a wave land at least this far apart.")]
	public float dropMinSeparation; // 0xD0
	public float chuteDescentSpeed; // 0xD4
	[Tooltip("Each parachute hole adds this much fall speed (m/s).")]
	public float chuteHoleSpeed; // 0xD8
	public float chuteMaxSpeed; // 0xDC
	public int chuteMaxHoles; // 0xE0
	[Tooltip("Red smoke starts this long before the crate lands. (smokeAfter: unused since 2026-11-13, the smoke dies with the flare.)")]
	public float smokeLead; // 0xE4
	[Tooltip("Red smoke starts this long before the crate lands. (smokeAfter: unused since 2026-11-13, the smoke dies with the flare.)")]
	public float smokeAfter; // 0xE8
	[Tooltip("Out of the plane: the crate free-falls this long before the chute opens (s).")]
	public float freeFall; // 0xEC
	[Tooltip("...and the canopy takes this long to open (s).")]
	public float chuteOpenTime; // 0xF0
	[Tooltip("The road flare (red smoke comes from it): lit smokeLead before the landing, burns out this long after it.")]
	public float flareBurnAfterLanding; // 0xF4
	[Tooltip("Burnt out: fire, sparks, smoke and the hiss fade over this long (s, with a short sizzle); the burnt stick stays until the crate's debris goes.")]
	public float flareFadeOut; // 0xF8
	public int smokeMaxParticles; // 0xFC
	[Tooltip("Crate footprint (m) and the parachute's lying footprint used for landing checks.")]
	public Vector3 crateSize; // 0x100
	public float chuteFootprint; // 0x10C
	public float dropMaxSlope; // 0x110
	[Tooltip("Never land within this of a player's head (moved).")]
	public float dropPlayerClearance; // 0x114
	public int dropSpotTries; // 0x118
	[Tooltip("Spare mags in each crate gun's own reserve (shotgun: tubes, revolver: cylinders).")]
	public int dropMags; // 0x11C
	[Tooltip("Drop guns: item keys (equal chance; the OG pistol is never in here).")]
	public string[] dropGuns; // 0x120
	[Tooltip("ANY mag (empty or full).")]
	[Header("Despawn (s, untouched; instant)")]
	public float magDespawn; // 0x128
	[Tooltip("ANY gun (crate guns too). The owner's spawn pistol never while its owner is alive.")]
	public float gunDespawn; // 0x12C
	public float crateDebrisAfterPickup; // 0x130
	public float glassShardsDespawn; // 0x134
	[Header("Kill feed")]
	public float feedStay; // 0x138
	public float feedFade; // 0x13C
	public int feedMaxRows; // 0x140
	public float feedDistance; // 0x144
	[Tooltip("Lower corner: degrees right / down of the view centre.")]
	public float feedRight; // 0x148
	[Tooltip("Lower corner: degrees right / down of the view centre.")]
	public float feedDown; // 0x14C
	public float feedFollowRate; // 0x150
	[Tooltip("Fingertip ahead of the right hand's grip point (m, controller frame).")]
	[Header("Watch")]
	public Vector3 tapFingerOffset; // 0x154
	public float tapRadius; // 0x160
	public float tapRearm; // 0x164
	[Header("Sounds")]
	public SoundSet joinCheck; // 0x168
	public SoundSet uiClick; // 0x170
	[Tooltip("Laser moves onto any button: a short soft tick.")]
	public SoundSet uiHover; // 0x178
	[Header("Supply drop sounds (3D at the crate)")]
	public SoundSet chuteOpen; // 0x180
	public SoundSet crateLand; // 0x188
	public SoundSet crateOpen; // 0x190
	public SoundSet chuteRustle; // 0x198
	public SoundSet flareLoop; // 0x1A0
	[Tooltip("The flare dying (clip: Resources/Match/flare_sizzle when empty).")]
	public SoundSet flareSizzle; // 0x1A8
	public SoundSet countdownTick; // 0x1B0
	[Tooltip("The heavier hit on GO (match start) and on TIME (match end).")]
	public SoundSet countdownGo; // 0x1B8
	public SoundSet watchTap; // 0x1C0
	public SoundSet planeLoop; // 0x1C8
	public float planeMinDistance; // 0x1D0
	public float planeMaxDistance; // 0x1D4
	[Header("Voice (match = Playing + FreeRoam: proximity; lobby / countdown / results: everyone, full volume)")]
	[Tooltip("(2026-11-23 overnight_1123: ONE curve for DEATHMATCH + DRAFT ZONE, voice + soundboard) Match proximity: full volume up to this distance (m)...")]
	public float voiceFullDistance; // 0x1D8
	[Tooltip("...an even fade to SILENT here (m); nothing beyond.")]
	public float voiceSilentDistance; // 0x1DC
	[Tooltip("Round length (s): no lobby / countdown, the timer is already running when you land.")]
	[Header("DEATHMATCH mode (2026-11-14 part 2; the same match systems, these rules instead of DRAFT ZONE's)")]
	public float dmMatchLength; // 0x1E0
	[Tooltip("(2026-11-18 lobbies_1118) A PUB deathmatch can't be joined in its last this many seconds (codes: any time).")]
	public float dmNoJoinLastSeconds; // 0x1E4
	[Tooltip("Results / leaderboard after the timer (s), then a new round in the same session.")]
	public float dmResultsLength; // 0x1E8
	public float dmRespawnDelay; // 0x1EC
	[Tooltip("Weapon spawn points (weights, respawn time): Resources/DeathmatchWeaponSpawns.asset.")]
	public WeaponSpawnSettings weaponSpawns; // 0x1F0
	[Tooltip("Players further than this (m) never get the scope's green highlight (fades over the last 15%). It is also fogged like the world in the scope and never drawn through walls or live smoke.")]
	[Header("Sniper scope thermal (2026-11-14 bug polish)")]
	public float thermalRange; // 0x1F8
	[Header("Look")]
	public Color gold; // 0x1FC
	public Color silver; // 0x20C
	public Color bronze; // 0x21C
	public Color readyColor; // 0x22C
	public Color smokeColor; // 0x23C
	[Tooltip("DRAFT ZONE red accent (title bar, your row marker, the countdown's GO).")]
	public Color accent; // 0x24C
	private static DeathmatchSettings cached; // 0x0

	// Methods

	public static DeathmatchSettings Get()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	public void .ctor()
	{
		System_String_array *pSVar1;
		Wardraft_Audio_SoundSet_o *pWVar2;

		this.matchLength = 600.0;
		this.joinInProgressUntil = 420.0;
		this.lobbyCountdown = 60.0;
		this.allReadyCountdown = 3.0;
		this.enabled = true;
		this.winterOnly = true;
		this.resultsLength = 20.0;
		this.respawnDelay = 5.0;
		this.freeRoam = 10.0;
		this.fadeToResults = 0.8;
		(this.lobbyEye).x = 0.0;
		(this.lobbyEye).y = 13.0;
		this.spawnProtection = 2.0;
		this.stateResendInterval = 2.0;
		this.finalCountdown = 10;
		(this.lobbyEye).z = 357.0;
		this.boardWidth = 1.25;
		this.laserLength = 4.0;
		this.boardDistance = 1.6;
		this.boardBelowEye = 0.12;
		this.pistolKey = "Glock";
		func_0x026009b8(&this.pistolKey);
		this.spawnSamples = 0xa0;
		this.planesPerWave = 2;
		this.gunsPerCrate = 2;
		this.dropInterval = 60.0;
		this.firstDropAfter = 60.0;
		this.pistolSpareMags = 10;
		this.grenades = 1;
		this.spawnReserveSeconds = 8.0;
		this.spawnMaxSlope = 18.0;
		this.spawnMinFromPlayers = 32.0;
		this.spawnMinFromReserved = 18.0;
		this.spawnWallMargin = 2.5;
		this.spawnHiddenBonus = 12.0;
		this.spawnClearRadius = 0.6;
		this.spawnClearHeight = 1.9;
		this.planeMinSeparation = 45.0;
		this.sirenLead = 10.0;
		this.planeAltitude = 40.0;
		this.planeLaneStep = 14.0;
		this.chuteMaxSpeed = 14.0;
		this.chuteMaxHoles = 0xc;
		this.planeSpeed = 12.0;
		this.planePathHalfLength = 210.0;
		this.sirenFadeOut = 7.0;
		this.sirenVolume = 0.55;
		this.chuteDescentSpeed = 3.2;
		this.chuteHoleSpeed = 1.6;
		this.planeSoundFade = 9.0;
		this.dropMinSeparation = 35.0;
		this.freeFall = 1.0;
		this.chuteOpenTime = 1.1;
		this.smokeLead = 10.0;
		this.smokeAfter = 10.0;
		this.flareBurnAfterLanding = 10.0;
		this.flareFadeOut = 1.6;
		*(undefined8 *)&(this.crateSize).z = 0x3fcccccd3f19999a;
		(this.crateSize).x = 0.9;
		(this.crateSize).y = 0.65;
		this.smokeMaxParticles = 0x1c;
		this.dropMaxSlope = 32.0;
		this.dropPlayerClearance = 2.5;
		this.dropSpotTries = 400;
		this.dropMags = 10;
		pSVar1 = func_0x02600adc(string___TypeInfo,9);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "TEC9";
				func_0x026009b8(pSVar1.m_Items);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = "StoatA2";
					func_0x026009b8(pSVar1.m_Items + 1);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = "WrenPDW";
						func_0x026009b8(pSVar1.m_Items + 2);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3] = "Hornet50";
							func_0x026009b8(pSVar1.m_Items + 3);
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4] = "MartenC5";
								func_0x026009b8(pSVar1.m_Items + 4);
								if (5 < (uint)pSVar1.Length) {
									pSVar1[5] = "Taiga39";
									func_0x026009b8(pSVar1.m_Items + 5);
									if (6 < (uint)pSVar1.Length) {
										pSVar1[6] = "Harrow12";
										func_0x026009b8(pSVar1.m_Items + 6);
										if (7 < (uint)pSVar1.Length) {
											pSVar1[7] = "Osprey50";
											func_0x026009b8(pSVar1.m_Items + 7);
											if (8 < (uint)pSVar1.Length) {
												pSVar1[8] = "Badger";
												func_0x026009b8();
												this.dropGuns = pSVar1;
												func_0x026009b8(&this.dropGuns,pSVar1);
												this.crateDebrisAfterPickup = 30.0;
												this.glassShardsDespawn = 10.0;
												this.magDespawn = 45.0;
												this.gunDespawn = 60.0;
												this.feedStay = 4.0;
												this.feedFade = 0.5;
												this.feedMaxRows = 4;
												this.feedDown = 22.0;
												this.feedFollowRate = 2.5;
												this.feedDistance = 1.4;
												this.feedRight = 18.0;
												*(undefined8 *)&(this.tapFingerOffset).z = 0x3d0f5c293d8f5c29;
												(this.tapFingerOffset).x = 0.0;
												(this.tapFingerOffset).y = -0.01;
												this.tapRearm = 0.06;
												pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
												Wardraft_Audio_SoundSet.ctor(pWVar2);
												if (pWVar2 != null) {
													pWVar2.pitchRandom = 0.02;
													pWVar2.volume = 0.22;
													pWVar2.volumeRandom = 0.0;
													this.joinCheck = pWVar2;
													func_0x026009b8(&this.joinCheck,pWVar2);
													pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
													Wardraft_Audio_SoundSet.ctor(pWVar2);
													if (pWVar2 != null) {
														pWVar2.pitchRandom = 0.03;
														pWVar2.volume = 0.3;
														pWVar2.volumeRandom = 0.0;
														this.uiClick = pWVar2;
														func_0x026009b8(&this.uiClick,pWVar2);
														pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
														Wardraft_Audio_SoundSet.ctor(pWVar2);
														if (pWVar2 != null) {
															pWVar2.pitchRandom = 0.04;
															pWVar2.volume = 0.14;
															pWVar2.volumeRandom = 0.0;
															this.uiHover = pWVar2;
															func_0x026009b8(&this.uiHover,pWVar2);
															pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
															Wardraft_Audio_SoundSet.ctor(pWVar2);
															if (pWVar2 != null) {
																pWVar2.maxDistance = 90.0;
																pWVar2.volume = 0.8;
																pWVar2.volumeRandom = 0.05;
																pWVar2.pitchRandom = 0.05;
																pWVar2.minDistance = 4.0;
																this.chuteOpen = pWVar2;
																func_0x026009b8(&this.chuteOpen,pWVar2);
																pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																Wardraft_Audio_SoundSet.ctor(pWVar2);
																if (pWVar2 != null) {
																	pWVar2.maxDistance = 70.0;
																	pWVar2.volume = 0.9;
																	pWVar2.volumeRandom = 0.05;
																	pWVar2.pitchRandom = 0.04;
																	pWVar2.minDistance = 3.0;
																	this.crateLand = pWVar2;
																	func_0x026009b8(&this.crateLand,pWVar2);
																	pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																	Wardraft_Audio_SoundSet.ctor(pWVar2);
																	if (pWVar2 != null) {
																		pWVar2.maxDistance = 45.0;
																		pWVar2.volume = 0.7;
																		pWVar2.volumeRandom = 0.05;
																		pWVar2.pitchRandom = 0.05;
																		pWVar2.minDistance = 2.0;
																		this.crateOpen = pWVar2;
																		func_0x026009b8(&this.crateOpen,pWVar2);
																		pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																		Wardraft_Audio_SoundSet.ctor(pWVar2);
																		if (pWVar2 != null) {
																			pWVar2.pitchRandom = 0.05;
																			pWVar2.minDistance = 2.0;
																			pWVar2.maxDistance = 35.0;
																			pWVar2.volume = 0.5;
																			pWVar2.volumeRandom = 0.05;
																			this.chuteRustle = pWVar2;
																			func_0x026009b8(&this.chuteRustle,pWVar2);
																			pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																			Wardraft_Audio_SoundSet.ctor(pWVar2);
																			if (pWVar2 != null) {
																				pWVar2.maxDistance = 25.0;
																				pWVar2.volume = 0.35;
																				pWVar2.volumeRandom = 0.0;
																				pWVar2.pitchRandom = 0.05;
																				pWVar2.minDistance = 1.5;
																				this.flareLoop = pWVar2;
																				func_0x026009b8(&this.flareLoop,pWVar2);
																				pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																				Wardraft_Audio_SoundSet.ctor(pWVar2);
																				if (pWVar2 != null) {
																					pWVar2.pitchRandom = 0.05;
																					pWVar2.minDistance = 1.5;
																					pWVar2.maxDistance = 25.0;
																					pWVar2.volume = 0.45;
																					pWVar2.volumeRandom = 0.05;
																					this.flareSizzle = pWVar2;
																					func_0x026009b8(&this.flareSizzle,pWVar2);
																					pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																					Wardraft_Audio_SoundSet.ctor(pWVar2);
																					if (pWVar2 != null) {
																						pWVar2.pitchRandom = 0.0;
																						pWVar2.volume = 0.45;
																						pWVar2.volumeRandom = 0.0;
																						this.countdownTick = pWVar2;
																						func_0x026009b8(&this.countdownTick,pWVar2);
																						pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																						Wardraft_Audio_SoundSet.ctor(pWVar2);
																						if (pWVar2 != null) {
																							pWVar2.pitchRandom = 0.0;
																							pWVar2.volume = 0.6;
																							pWVar2.volumeRandom = 0.0;
																							this.countdownGo = pWVar2;
																							func_0x026009b8(&this.countdownGo,pWVar2);
																							pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																							Wardraft_Audio_SoundSet.ctor(pWVar2);
																							if (pWVar2 != null) {
																								pWVar2.pitchRandom = 0.04;
																								pWVar2.volume = 0.28;
																								pWVar2.volumeRandom = 0.03;
																								this.watchTap = pWVar2;
																								func_0x026009b8(&this.watchTap,pWVar2);
																								pWVar2 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
																								Wardraft_Audio_SoundSet.ctor(pWVar2);
																								if (pWVar2 != null) {
																									pWVar2.pitchRandom = 0.03;
																									pWVar2.volume = 0.7;
																									pWVar2.volumeRandom = 0.0;
																									this.planeLoop = pWVar2;
																									func_0x026009b8(&this.planeLoop,pWVar2);
																									this.voiceFullDistance = 3.0;
																									this.voiceSilentDistance = 30.0;
																									this.planeMinDistance = 60.0;
																									this.planeMaxDistance = 420.0;
																									this.dmResultsLength = 20.0;
																									this.dmRespawnDelay = 5.0;
																									this.dmMatchLength = 1200.0;
																									this.dmNoJoinLastSeconds = 300.0;
																									(this.gold).g = 0.76;
																									(this.gold).b = 0.28;
																									this.thermalRange = 90.0;
																									(this.gold).r = 0.95;
																									(this.silver).g = 0.83;
																									(this.silver).b = 0.86;
																									*(undefined8 *)&(this.gold).a = 0x3f4ccccd3f800000;
																									(this.bronze).g = 0.5;
																									(this.bronze).b = 0.3;
																									*(undefined8 *)&(this.silver).a = 0x3f47ae143f800000;
																									(this.readyColor).g = 0.85;
																									(this.readyColor).b = 0.45;
																									*(undefined8 *)&(this.bronze).a = 0x3ee666663f800000;
																									(this.smokeColor).g = 0.12;
																									(this.smokeColor).b = 0.08;
																									*(undefined8 *)&(this.readyColor).a = 0x3f47ae143f800000;
																									(this.accent).g = 0.11;
																									(this.accent).b = 0.08;
																									*(undefined8 *)&(this.smokeColor).a = 0x3f3851ec3f0ccccd;
																									(this.accent).a = 1.0;
																									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									System_Object.ctor(this);
																									if (pcRam0000000005e1af20 == (code *)0x0) {
																										pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
																									}
																									(*pcRam0000000005e1af20)(this);
																									return;
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
												goto LAB_027ab3a4;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_027ab3a4:
		ThrowNullReferenceException();
	}
}

