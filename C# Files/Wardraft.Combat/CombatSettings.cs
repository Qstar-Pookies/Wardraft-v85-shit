// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
[CreateAssetMenu(menuName = "WARDRAFT/Combat Settings", fileName = "CombatSettings")]
public class CombatSettings : ScriptableObject // TypeDefIndex: 1641
{
	// Fields
	[Header("Health")]
	public int maxHealth; // 0x18
	[Header("Health chunks / regen / siphon (2026-11-14; same in every mode)")]
	[Tooltip("Health is split into chunks of this many HP (a subtle divider on the watch's bar). Regen only refills up to the top of the chunk you are in (60 -> 75, 30 -> 50).")]
	public int healthChunk; // 0x1C
	[Tooltip("Regen starts this many seconds after your LAST damage (every hit restarts the wait).")]
	public float regenDelay; // 0x20
	[Tooltip("Regen: +Regen Amount HP every this many seconds (2026-11-15: 1 HP / 1 s).")]
	public float regenInterval; // 0x24
	public int regenAmount; // 0x28
	[Tooltip("A CONFIRMED kill gives the killer this much HP at once (can cross chunks, caps at max health; the regen wait is not touched).")]
	public int siphonAmount; // 0x2C
	[Tooltip("Siphon: the soft green glow that sweeps in from the edges of the view (seconds, strength, colour).")]
	public float siphonGlowTime; // 0x30
	[Range(0, 1)]
	public float siphonGlow; // 0x34
	public Color siphonGlowColor; // 0x38
	[Tooltip("Siphon: a subtle heal sound (2D, only you). Built by Tools > WARDRAFT > Combat > Build Health Sounds.")]
	public SoundSet siphonSound; // 0x48
	[Tooltip("Siphon: the small '+25' next to the watch's HP (seconds shown).")]
	public float siphonTextTime; // 0x50
	public Color siphonTextColor; // 0x54
	[Tooltip("Low health: at or below this HP a dark red vignette (stronger the lower) + a soft heartbeat; both fade as you heal.")]
	public int lowHealthAt; // 0x64
	[Range(0, 1)]
	public float lowHealthVignette; // 0x68
	public SoundSet heartbeat; // 0x70
	[Tooltip("Heartbeats per minute at the low-health threshold / at 1 HP.")]
	public Vector2 heartbeatBpm; // 0x78
	[Tooltip("Seconds between dying and respawning (the body lies on the ground this long).")]
	[Header("Death / respawn")]
	public float respawnDelay; // 0x80
	[Tooltip("Seconds of spawn protection (ends early when you shoot).")]
	public float spawnProtection; // 0x84
	[Tooltip("Guns / mags dropped by a dead player vanish after this many seconds (if nobody picked them up).")]
	public float droppedItemLifetime; // 0x88
	[Tooltip("How far from your body you watch it while dead (m).")]
	public float spectateDistance; // 0x8C
	[Tooltip("Camera height above the ground while watching your body (m).")]
	public float spectateHeight; // 0x90
	[Tooltip("Fade to/from black (s).")]
	public float fadeTime; // 0x94
	[Header("Death ragdoll (cosmetic, local on every machine)")]
	[Tooltip("Speed (m/s) the whole body is pushed with in the direction of the killing shot.")]
	public float ragdollPush; // 0x98
	[Tooltip("Extra impulse (N·s) on the body part that was hit, at the hit point.")]
	public float ragdollHitImpulse; // 0x9C
	[Tooltip("Headshot: impulse (N·s) on the head at the hit point (snaps it back), capped at 6 m/s on the head.")]
	public float ragdollHeadImpulse; // 0xA0
	[Header("Spawn gun")]
	[Tooltip("Item library key of the gun everyone spawns with (with one full mag inserted).")]
	public string spawnGunKey; // 0xA8
	public string spawnMagKey; // 0xB0
	[Tooltip("How far in front of you (m, from your head, level) the spawn gun is laid on the ground.")]
	public float spawnGunForward; // 0xB8
	[Header("Wounds")]
	[Tooltip("(2026-11-11) Wounds are drawn by the body shader (WARDRAFT/PlayerSkin): fixed at WoundMarks.MaxWounds = 8 (oldest reused).")]
	public int maxWoundsPerPlayer; // 0xBC
	public Material woundMaterial; // 0xC0
	public Material dropMaterial; // 0xC8
	[Header("Screen effects / UI")]
	[Tooltip("WARDRAFT/ScreenFx material (fade to black + red edge flash).")]
	public Material screenFxMaterial; // 0xD0
	[Tooltip("Material for the watch body.")]
	public Material watchMaterial; // 0xD8
	[Tooltip("(overnight_1122) The tactical watch's case + strap (Blender: ArtSource/Watch/build_watch.py, menu Tools > WARDRAFT > Combat > Import Tactical Watch (Blender)), in the watch's own frame. Null = the old plain box.")]
	public Mesh watchCaseMesh; // 0xE0
	[Tooltip("(overnight_1122) The tactical watch's case + strap (Blender: ArtSource/Watch/build_watch.py, menu Tools > WARDRAFT > Combat > Import Tactical Watch (Blender)), in the watch's own frame. Null = the old plain box.")]
	public Mesh watchStrapMesh; // 0xE8
	[Tooltip("Material for the watch face.")]
	public Material watchFaceMaterial; // 0xF0
	[Tooltip("Watch font (bold, OFL: see CREDITS.md). Empty = TextMeshPro's default.")]
	public TMP_FontAsset watchFont; // 0xF8
	[Tooltip("Watch icons: grenade + infinity (spare mags in unlimited modes).")]
	public Sprite watchGrenadeIcon; // 0x100
	public Sprite watchInfinityIcon; // 0x108
	public Color watchGood; // 0x110
	public Color watchWarn; // 0x120
	public Color watchBad; // 0x130
	public Color watchText; // 0x140
	[Tooltip("Body hit on another player (2D, only you). Headshots play no hitmarker: they always kill, the kill sound covers them.")]
	[Header("Shooter feedback (played on the Feedback mixer group)")]
	public SoundSet hitmarker; // 0x150
	public SoundSet killConfirm; // 0x158
	[Tooltip("Multi-kill layers (2026-11-07), played ON TOP of the kill sound: double / triple / quad and more (Tools > WARDRAFT > Combat > Setup Death Screen + Kill Popup Look builds them). Gritty, not arcade.")]
	public SoundSet streakDouble; // 0x160
	public SoundSet streakTriple; // 0x168
	public SoundSet streakQuad; // 0x170
	[Range(0, 1)]
	public float hitHaptic; // 0x178
	[Range(0, 1)]
	public float killHaptic; // 0x17C
	[Tooltip("Headshot hit: a heavier, duller tick than the body hitmarker (2D, only you; plays under the kill sound).")]
	[Header("Shooter hit feedback (2026-11-07; all instant, only you)")]
	public SoundSet headshotHit; // 0x180
	[Tooltip("Second layer of the headshot hit (a low wet thump).")]
	public SoundSet headshotHitLayer; // 0x188
	[Tooltip("Gun-hand buzz on a headshot (body hits use Hit Haptic).")]
	[Range(0, 1)]
	public float headHitHaptic; // 0x190
	[Tooltip("Hitmarker X at the hit point: seconds on screen, size as a fraction of the distance (readable far away), min / max size (m), colours.")]
	public float hitMarkerTime; // 0x194
	public float hitMarkerAngularSize; // 0x198
	public Vector2 hitMarkerSize; // 0x19C
	public Color hitMarkerColor; // 0x1A4
	public Color hitMarkerKillColor; // 0x1B4
	[Tooltip("Overlay material for the X (always on top). Empty = the death screen's overlay material.")]
	public Material hitMarkerMaterial; // 0x1C8
	[Tooltip("Blood puff at a bullet hit on a player (soft particle, alpha blended, no lights). Walls keep their dust.")]
	public Material bloodPuffMaterial; // 0x1D0
	public Color bloodPuffColor; // 0x1D8
	[Range(1, 12)]
	public int bloodPuffParticles; // 0x1E8
	[Header("Victim feedback")]
	[Tooltip("Burn ticks (quiet). Hits from bullets / knives / blasts use Hit Taken below.")]
	public SoundSet hurt; // 0x1F0
	[Tooltip("Getting hit (2D, only you): a short muffled body thump. Built by Tools > WARDRAFT > Audio > Build Hit-Taken Sounds.")]
	public SoundSet hitTaken; // 0x1F8
	[Tooltip("The hit that kills you: a heavier version of the thump.")]
	public SoundSet hitTakenKill; // 0x200
	[Range(0, 1)]
	public float hurtHaptic; // 0x208
	[Tooltip("Red flash all round the edges of the view: strength = min + damage / Damage For Max x (max - min).")]
	[Range(0, 1)]
	public float hurtFlashMin; // 0x20C
	[Range(0, 1)]
	public float hurtFlashMax; // 0x210
	public float hurtFlashDamageForMax; // 0x214
	[Tooltip("How long the edge flash takes to fade out (s).")]
	public float hurtFlashTime; // 0x218
	[Tooltip("Red marker at the edge of the view pointing to where the shot came from (front = top, behind = bottom). Strength / fade time (s).")]
	[Range(0, 1)]
	public float hitIndicator; // 0x21C
	public float hitIndicatorTime; // 0x220
	[Header("Bullets passing close by")]
	public SoundSet whiz; // 0x228
	[Tooltip("A bullet passing closer than this to your head makes a whiz/crack (m).")]
	public float whizDistance; // 0x230
	[Tooltip("Whiz volume scale for a bullet passing at Whiz Distance (1 = right at your head).")]
	[Range(0, 1)]
	public float whizFarVolume; // 0x234
	private static CombatSettings cached; // 0x0

	// Methods

	public static CombatSettings Get()
	{
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_CombatSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("CombatSettings", Method_UnityEngine_Resources_Load<CombatSettings>__);
			Wardraft_Combat_CombatSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_CombatSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_CombatSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<CombatSettings>__);
				Wardraft_Combat_CombatSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_CombatSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_CombatSettings.cached;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		MethodInfo *extraout_x1;

		this.maxHealth = 100;
		this.healthChunk = 0x19;
		this.regenDelay = 15.0;
		this.regenInterval = 1.0;
		this.regenAmount = 1;
		this.siphonAmount = 0x19;
		(this.siphonGlowColor).r = 0.45;
		(this.siphonGlowColor).g = 0.88;
		this.siphonGlowTime = 0.9;
		this.siphonGlow = 0.4;
		(this.siphonGlowColor).b = 0.52;
		(this.siphonGlowColor).a = 1.0;
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(pWVar1);
		if (pWVar1 != null) {
			pWVar1.volume = 0.5;
			pWVar1.pitchRandom = 0.03;
			this.siphonSound = pWVar1;
			func_0x026009b8(&this.siphonSound,pWVar1);
			*(undefined8 *)&(this.siphonTextColor).a = 0x1e3f800000;
			(this.siphonTextColor).g = 1.0;
			(this.siphonTextColor).b = 0.55;
			this.siphonTextTime = 1.4;
			(this.siphonTextColor).r = 0.45;
			this.lowHealthVignette = 0.42;
			pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar1);
			if (pWVar1 != null) {
				pWVar1.pitchRandom = 0.0;
				pWVar1.volume = 0.45;
				this.heartbeat = pWVar1;
				func_0x026009b8(&this.heartbeat,pWVar1);
				(this.heartbeatBpm).x = 70.0;
				(this.heartbeatBpm).y = 105.0;
				this.ragdollHeadImpulse = 22.0;
				this.droppedItemLifetime = 60.0;
				this.spectateDistance = 3.5;
				this.respawnDelay = 5.0;
				this.spawnProtection = 2.0;
				this.ragdollPush = 0.6;
				this.ragdollHitImpulse = 7.0;
				this.spectateHeight = 1.9;
				this.fadeTime = 0.35;
				this.spawnGunKey = "Glock";
				func_0x026009b8();
				this.spawnMagKey = "GlockMag";
				func_0x026009b8(&this.spawnMagKey);
				this.spawnGunForward = 0.55;
				this.maxWoundsPerPlayer = 8;
				(this.watchGood).b = 0.42;
				(this.watchGood).a = 1.0;
				(this.watchGood).r = 0.36;
				(this.watchGood).g = 0.86;
				(this.watchWarn).b = 0.25;
				(this.watchWarn).a = 1.0;
				(this.watchWarn).r = 0.96;
				(this.watchWarn).g = 0.8;
				(this.watchBad).b = 0.22;
				(this.watchBad).a = 1.0;
				(this.watchBad).r = 0.95;
				(this.watchBad).g = 0.28;
				(this.watchText).b = 0.86;
				(this.watchText).a = 1.0;
				(this.watchText).r = 0.86;
				(this.watchText).g = 0.92;
				pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
				Wardraft_Audio_SoundSet.ctor(pWVar1);
				if (pWVar1 != null) {
					pWVar1.volume = 0.5;
					pWVar1.pitchRandom = 0.06;
					this.hitmarker = pWVar1;
					func_0x026009b8(&this.hitmarker,pWVar1);
					pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
					Wardraft_Audio_SoundSet.ctor(pWVar1);
					if (pWVar1 != null) {
						pWVar1.volume = 0.55;
						pWVar1.pitchRandom = 0.03;
						this.killConfirm = pWVar1;
						func_0x026009b8(&this.killConfirm,pWVar1);
						pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
						Wardraft_Audio_SoundSet.ctor(pWVar1);
						if (pWVar1 != null) {
							pWVar1.volume = 0.8;
							pWVar1.pitchRandom = 0.02;
							this.streakDouble = pWVar1;
							func_0x026009b8(&this.streakDouble,pWVar1);
							pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
							Wardraft_Audio_SoundSet.ctor(pWVar1);
							if (pWVar1 != null) {
								pWVar1.pitchRandom = 0.02;
								pWVar1.volume = 0.85;
								this.streakTriple = pWVar1;
								func_0x026009b8(&this.streakTriple,pWVar1);
								pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
								Wardraft_Audio_SoundSet.ctor(pWVar1);
								if (pWVar1 != null) {
									pWVar1.volume = 0.9;
									pWVar1.pitchRandom = 0.02;
									this.streakQuad = pWVar1;
									func_0x026009b8(&this.streakQuad,pWVar1);
									this.hitHaptic = 0.25;
									this.killHaptic = 0.45;
									pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
									Wardraft_Audio_SoundSet.ctor(pWVar1);
									if (pWVar1 != null) {
										pWVar1.volume = 0.62;
										pWVar1.pitch = 0.8;
										pWVar1.pitchRandom = 0.04;
										this.headshotHit = pWVar1;
										func_0x026009b8(&this.headshotHit,pWVar1);
										pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
										Wardraft_Audio_SoundSet.ctor(pWVar1);
										if (pWVar1 != null) {
											pWVar1.volume = 0.35;
											pWVar1.pitch = 0.75;
											pWVar1.pitchRandom = 0.05;
											this.headshotHitLayer = pWVar1;
											func_0x026009b8(&this.headshotHitLayer,pWVar1);
											this.hitMarkerAngularSize = 0.03;
											this.headHitHaptic = 0.4;
											this.hitMarkerTime = 0.2;
											(this.hitMarkerSize).x = 0.035;
											(this.hitMarkerSize).y = 1.5;
											(this.hitMarkerColor).b = 1.0;
											(this.hitMarkerColor).a = 0.95;
											(this.hitMarkerColor).r = 1.0;
											(this.hitMarkerColor).g = 1.0;
											(this.hitMarkerKillColor).b = 0.1;
											(this.hitMarkerKillColor).a = 1.0;
											(this.hitMarkerKillColor).r = 0.92;
											(this.hitMarkerKillColor).g = 0.12;
											(this.bloodPuffColor).b = 0.02;
											(this.bloodPuffColor).a = 0.85;
											(this.bloodPuffColor).r = 0.3;
											(this.bloodPuffColor).g = 0.02;
											this.bloodPuffParticles = 6;
											pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
											Wardraft_Audio_SoundSet.ctor(pWVar1);
											if (pWVar1 != null) {
												pWVar1.volume = 0.65;
												pWVar1.pitchRandom = 0.1;
												this.hurt = pWVar1;
												func_0x026009b8(&this.hurt,pWVar1);
												pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
												Wardraft_Audio_SoundSet.ctor(pWVar1);
												if (pWVar1 != null) {
													pWVar1.volume = 0.8;
													pWVar1.pitchRandom = 0.05;
													this.hitTaken = pWVar1;
													func_0x026009b8(&this.hitTaken,pWVar1);
													pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
													Wardraft_Audio_SoundSet.ctor(pWVar1);
													if (pWVar1 != null) {
														pWVar1.volume = 0.9;
														pWVar1.pitchRandom = 0.04;
														this.hitTakenKill = pWVar1;
														func_0x026009b8(&this.hitTakenKill,pWVar1);
														this.hurtFlashMax = 0.7;
														this.hurtFlashDamageForMax = 60.0;
														this.hurtHaptic = 0.5;
														this.hurtFlashMin = 0.3;
														this.hurtFlashTime = 0.45;
														this.hitIndicator = 0.6;
														this.hitIndicatorTime = 1.0;
														pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
														Wardraft_Audio_SoundSet.ctor(pWVar1);
														if (pWVar1 != null) {
															pWVar1.volume = 0.35;
															pWVar1.maxDistance = 6.0;
															pWVar1.pitchRandom = 0.12;
															pWVar1.minDistance = 0.5;
															this.whiz = pWVar1;
															func_0x026009b8(&this.whiz,pWVar1);
															this.whizDistance = 3.0;
															this.whizFarVolume = 0.3;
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
		ThrowNullReferenceException();
	}
}

