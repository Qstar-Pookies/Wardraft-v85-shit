// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[CreateAssetMenu(menuName = "WARDRAFT/Gun Data", fileName = "GunData")]
public class GunData : ScriptableObject // TypeDefIndex: 111
{
	// Fields
	[Header("Firing")]
	public FireMode fireMode; // 0x18
	[Tooltip("Max shots per minute (also limits how fast you can spam semi-auto).")]
	public float roundsPerMinute; // 0x1C
	[Range(0, 1)]
	public float triggerPullThreshold; // 0x20
	[Range(0, 1)]
	public float triggerResetThreshold; // 0x24
	[Tooltip("SelfLoading = pistols / rifles. Pump = the gun's GunSlide is the pump: pump between every shot. BoltAction = the gun's GunSlide is the bolt: pull back + push home between every shot (mag-fed).")]
	[Header("Action")]
	public ActionType actionType; // 0x28
	[Tooltip("Slide/bolt locks open after the last round (Glock: yes, TEC-9: no).")]
	public bool lockSlideOnEmpty; // 0x2C
	[Tooltip("How long the slide/bolt takes to go back and forward on each shot (seconds).")]
	public float actionCycleTime; // 0x30
	[Header("Bullet")]
	public Bullet bulletPrefab; // 0x38
	[Tooltip("Meters per second. A real 9mm is ~350-380.")]
	public float bulletSpeed; // 0x40
	public float bulletLifetime; // 0x44
	[Tooltip("Bullet drop: 0 = bullets fly dead straight along the sight line (Siege / Pavlov feel, the shot lands on the front post at every range; 2026-11-09), 1 = real gravity.")]
	public float bulletGravity; // 0x48
	[Tooltip("What bullets can hit. Leave the player's own hand/body layers and Debris out. Must include the Hitbox layer.")]
	public LayerMask bulletHitMask; // 0x4C
	[Tooltip("Damage per hit on the body (arms count as body).")]
	[Header("Damage (players have 100 HP)")]
	public int bodyDamage; // 0x50
	[Tooltip("Damage per headshot. 100+ = instant kill.")]
	public int headDamage; // 0x54
	[Tooltip("Damage of a hit on a HAND (-1 = the same as the body). The Osprey 50 kills with any body / head hit but not a hand hit.")]
	public int handDamage; // 0x58
	[Min(1)]
	[Tooltip("Bullets per shot. 1 = normal gun. Shotgun buckshot: 8 (each pellet does Body Damage).")]
	public int pelletsPerShot; // 0x5C
	[Tooltip("Pellets spread in a cone of this many degrees (radius) around the barrel. 0 for single bullets.")]
	public float pelletSpread; // 0x60
	[Tooltip("Body damage starts dropping beyond this distance (meters). 0 = no falloff.")]
	public float falloffStart; // 0x64
	[Tooltip("...and reaches its minimum at this distance (meters).")]
	public float falloffEnd; // 0x68
	[Range(0, 1)]
	[Tooltip("Body damage multiplier at / beyond Falloff End (0.25 = a quarter). Headshots never fall off.")]
	public float falloffMinMultiplier; // 0x6C
	[Tooltip("Head hits fall off with distance too (Head Damage x the same multiplier). Off = a headshot always does Head Damage (every single-bullet gun). Shotguns: ON with a per-pellet Head Damage, or one stray pellet in the head would kill from any distance.")]
	public bool headFalloff; // 0x70
	[Header("Ammo / Ejection")]
	[Tooltip("Caliber: what spent casings and ejected live rounds look and sound like.")]
	public AmmoType ammo; // 0x78
	[Tooltip("(2026-11-16) Spare ROUNDS a drop gun comes with (0 = the mode's mags x one mag). JRACO / C5 = 180. Read through AmmoPouch.DropReserve (drops + the attachment station panel).")]
	public int reserveRounds; // 0x80
	[Tooltip("Casing speed out of the ejection port (m/s).")]
	public float casingEjectSpeed; // 0x84
	[Range(0, 1)]
	public float casingEjectSpeedRandom; // 0x88
	[Tooltip("Random cone around the ejection direction (degrees).")]
	public float casingEjectSpread; // 0x8C
	[Tooltip("How fast casings tumble (radians/s).")]
	public float casingEjectSpin; // 0x90
	[Header("Audio: shots")]
	[Tooltip("One is picked at random for every shot (never the same twice in a row).")]
	public AudioClip[] shotSounds; // 0x98
	[Range(0, 1)]
	public float shotVolume; // 0xA0
	[Range(0, 0.3)]
	[Tooltip("Random pitch change per shot (+/-). 0.05 = +/-5%.")]
	public float shotPitchRandom; // 0xA4
	[Tooltip("Random volume drop per shot (0.1 = up to 10% quieter).")]
	[Range(0, 0.5)]
	public float shotVolumeRandom; // 0xA8
	[Tooltip("Optional echo played when you stop firing (after at least Tail Min Shots).")]
	public AudioClip tailSound; // 0xB0
	[Range(0, 1)]
	public float tailVolume; // 0xB8
	public int tailMinShots; // 0xBC
	[Tooltip("Echo after EVERY shot fired inside a building / under a roof (short, dense room reverb).")]
	[Header("Audio: environment (2B)")]
	public AudioClip indoorTail; // 0xC0
	[Tooltip("Echo after every shot fired outdoors (sharp slap-backs + a long rolling echo).")]
	public AudioClip outdoorTail; // 0xC8
	[Range(0, 1)]
	public float environmentTailVolume; // 0xD0
	[Tooltip("Far-away version of the shot (dull boom / crack). Crossfades in between Distant Start and Distant Full.")]
	public AudioClip distantShot; // 0xD8
	public float distantStart; // 0xE0
	public float distantFull; // 0xE4
	[Range(0, 1)]
	public float distantVolume; // 0xE8
	[Tooltip("Slide / charging handle reaches the back.")]
	[Header("Audio: mechanical")]
	[FormerlySerializedAs("chargeSound")]
	public AudioClip slideBackSound; // 0xF0
	[Tooltip("Slide / bolt slams forward.")]
	public AudioClip slideForwardSound; // 0xF8
	public AudioClip magInSound; // 0x100
	public AudioClip magOutSound; // 0x108
	[Tooltip("Trigger pulled with nothing in the chamber.")]
	public AudioClip emptyClickSound; // 0x110
	[Tooltip("Optional: several dry-fire clicks, one picked at random each time (used instead of Empty Click Sound).")]
	public AudioClip[] emptyClickVariations; // 0x118
	[Tooltip("Fire selector / safety moved.")]
	public AudioClip selectorSound; // 0x120
	[Tooltip("Shotgun: a shell pushed into the loading port.")]
	public AudioClip shellInsertSound; // 0x128
	[Range(0, 1)]
	[FormerlySerializedAs("chargeVolume")]
	public float slideVolume; // 0x130
	[Range(0, 1)]
	public float magVolume; // 0x134
	[Range(0, 1)]
	public float emptyClickVolume; // 0x138
	[Range(0.5, 1.5)]
	[Tooltip("This gun's dry-fire click pitch. Below 1 = lower / heavier, above 1 = higher / lighter.")]
	public float emptyClickPitch; // 0x13C
	[Tooltip("Random pitch change per click (+/-), so repeated clicks don't sound identical.")]
	[Range(0, 0.2)]
	public float emptyClickPitchRandom; // 0x140
	[Range(0, 0.5)]
	[Tooltip("Random volume drop per click (0.15 = up to 15% quieter).")]
	public float emptyClickVolumeRandom; // 0x144
	[Tooltip("Mixer group for shots + echo tail. HeavyGunshots = a child of Gunshots, louder, with a limiter (12 ga).")]
	public AudioChannel shotChannel; // 0x148
	[Tooltip("Spatial blend of YOUR OWN shots while you hold the gun (1 = fully 3D, panned to the gun's side; lower = closer and fuller in both ears). Other players always hear it fully 3D.")]
	[Range(0, 1)]
	public float ownShotSpatialBlend; // 0x14C
	[Header("Audio: 3D distance")]
	[Tooltip("Shots are full volume within this distance (meters)...")]
	public float shotMinDistance; // 0x150
	[Tooltip("...and fade out completely by this distance.")]
	public float shotMaxDistance; // 0x154
	public float mechanicalMinDistance; // 0x158
	public float mechanicalMaxDistance; // 0x15C
	[Tooltip("Random flash size range (meters).")]
	[Header("Muzzle flash / smoke")]
	public Vector2 muzzleFlashSize; // 0x160
	[Tooltip("How long the flash is visible (seconds). ~2-3 frames.")]
	public float muzzleFlashDuration; // 0x168
	[Tooltip("0 = no light flash.")]
	public float muzzleLightIntensity; // 0x16C
	public float muzzleLightRange; // 0x170
	[Tooltip("Smoke puffs emitted on each shot.")]
	public int smokePerShot; // 0x174
	[Tooltip("How much each shot heats the barrel (0..1). Heat makes smoke linger after firing.")]
	[Range(0, 1)]
	public float smokeHeatPerShot; // 0x178
	[Tooltip("Smoke puffs per second at full heat.")]
	public float smokeLingerRate; // 0x17C
	[Tooltip("How fast the barrel cools (heat lost per second).")]
	public float smokeCoolRate; // 0x180
	[Header("Haptics")]
	[Range(0, 1)]
	public float shotHapticStrength; // 0x184
	public float shotHapticDuration; // 0x188
	[Tooltip("Haptic strength on the support hand (holding the foregrip) per shot.")]
	[Range(0, 1)]
	public float supportHandHapticStrength; // 0x18C
	[Range(0, 1)]
	public float rackHapticStrength; // 0x190
	[Range(0, 1)]
	public float magInHapticStrength; // 0x194
	[Range(0, 1)]
	public float magOutHapticStrength; // 0x198
	[Tooltip("How far the gun jumps back per shot (meters).")]
	[Header("Recoil (one-handed)")]
	public float recoilKickBack; // 0x19C
	[Tooltip("How much the muzzle flips up per shot (degrees).")]
	public float recoilPitch; // 0x1A0
	[Range(0, 1)]
	[Tooltip("Random +/- variation of the muzzle flip per shot (0.2 = +/-20%).")]
	public float recoilPitchVariance; // 0x1A4
	[Tooltip("Random sideways wobble per shot (degrees, +/-).")]
	public float recoilYawRandom; // 0x1A8
	[Tooltip("Random twist around the barrel per shot (degrees, +/-).")]
	public float recoilRollRandom; // 0x1AC
	[Tooltip("Muzzle flip can't stack past this (degrees).")]
	public float recoilMaxPitch; // 0x1B0
	[Tooltip("Sideways wobble can't stack past this (degrees).")]
	public float recoilMaxYaw; // 0x1B4
	[Tooltip("How fast the gun settles back into your hand. Higher = snappier.")]
	public float recoilRecoverySpeed; // 0x1B8
	[Range(0, 1)]
	[Header("Recoil (two-handed, multipliers on the values above)")]
	public float twoHandPitchMultiplier; // 0x1BC
	[Range(0, 1)]
	public float twoHandYawMultiplier; // 0x1C0
	[Range(0, 1)]
	public float twoHandKickMultiplier; // 0x1C4
	[Tooltip("Recovery speed multiplier when held with two hands (>1 = settles faster).")]
	public float twoHandRecoveryMultiplier; // 0x1C8
	[Tooltip("Smooth the aim rotation while the eye is at the scope.")]
	[Header("Scope stabilizing (only while looking through a scope)")]
	public bool scopeStabilize; // 0x1CC
	[Tooltip("1-euro min cutoff (Hz) with ONE hand: lower = smoother when holding still.")]
	public float scopeMinCutoff; // 0x1D0
	[Tooltip("1-euro min cutoff (Hz) with the support hand on the gun (stronger smoothing).")]
	public float scopeMinCutoffTwoHand; // 0x1D4
	[Tooltip("1-euro beta (per deg/s): how fast the cutoff opens up with angular speed (higher = less lag on flicks).")]
	public float scopeBeta; // 0x1D8
	[Tooltip("1-euro derivative cutoff (Hz) for the angular-speed estimate.")]
	public float scopeDerivativeCutoff; // 0x1DC
	[Tooltip("Hard limit (deg): the smoothed aim never trails the hand by more than this.")]
	public float scopeMaxLagDegrees; // 0x1E0
	[Tooltip("How it hangs on a back slot. Auto: longer than ~42 cm = slung rifle (muzzle up over the shoulder), shorter = pistol (muzzle down, grip up behind the shoulder).")]
	[Header("Back slots + ammo pouch")]
	public StowStyle stowStyle; // 0x1E4
	[Tooltip("Item library key the ammo pouch hands out for this gun (a full mag / one shell). Empty = found automatically (the library item whose Magazine type this gun accepts).")]
	public string pouchItemKey; // 0x1E8
	public GunData attachmentBase; // 0x1F0
	public ushort attachmentCode; // 0x1F8
	public float aimInertia; // 0x1FC
	public float damageMultiplier; // 0x200
	public float audibleRange; // 0x204

	// Properties
	public GunData Root { get; }

	// Methods

	public GunData get_Root()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;

		x = this.attachmentBase;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			this = this.attachmentBase;
		}
		return this;
	}

	public static string BaseName(string name)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		System_String_o **ppSVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;

		bVar2 = System_String.IsNullOrEmpty(name);
		if (!bVar2) {
			iVar3 = System_String.IndexOf(name,0x40);
			if (-1 < iVar3) {
				iVar1 = name._stringLength;
				if (iVar1 < 0) {
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"startIndex");
					ppSVar6 = &"startIndex cannot be larger than length of string.";
				}
				else if (iVar3 < 0) {
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"length");
					ppSVar6 = &"Length cannot be less than zero.";
				}
				else {
					if (-1 < iVar1 - iVar3) {
						if (iVar3 == 0) {
							name = string.Empty;
						}
						else if (iVar1 != iVar3) {
							pSVar8 = func_0x026167fc(iVar3);
							FUN_04b7d82c(&pSVar8._firstChar,&name._firstChar,iVar3 << 1,0);
							return pSVar8;
						}
						return name;
					}
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"length");
					ppSVar6 = &"Index and length must refer to a location within the string.";
				}
				uVar7 = func_0x02600a20(ppSVar6);
				FUN_04aa2428(uVar4,uVar5,uVar7,0);
				uVar5 = func_0x02600a20(&Method_System_String_Substring__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return name;
	}

	public int DamageAt(bool head, float distance)
	{
		bool bVar1;
		int iVar2;
		int *piVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		double dVar7;
		double dStack_28;

		if (head) {
			piVar3 = &this.headDamage;
			if (this.headFalloff == false) {
				return *piVar3;
			}
		}
		else {
			piVar3 = &this.bodyDamage;
		}
		fVar5 = this.falloffMinMultiplier;
		iVar2 = *piVar3;
		if (1.0 <= fVar5) {
			return iVar2;
		}
		fVar6 = this.falloffStart;
		if (this.falloffEnd <= fVar6) {
			return iVar2;
		}
		if (distance <= fVar6) {
			return iVar2;
		}
		fVar6 = (distance - fVar6) / (this.falloffEnd - fVar6);
		bVar1 = fVar6 < 0.0;
		if (1.0 < fVar6) {
			fVar6 = 1.0;
		}
		if (bVar1) {
			fVar6 = 0.0;
		}
		if (fVar6 <= 0.0) {
			fVar6 = 0.0;
		}
		fVar5 = ((fVar5 + -1.0) * fVar6 + 1.0) * (float)iVar2;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar7 = (double)fVar5;
		dVar4 = (double)func_0x05699b50(dVar7,&dStack_28);
		if (0.0 <= fVar5) {
			if (dVar4 != 0.5) {
				dStack_28 = (double)(long)(dVar7 + 0.5);
				goto LAB_027c7efc;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_28 = (double)(long)(dVar7 + -0.5);
				goto LAB_027c7efc;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar4;
		}
		LAB_027c7efc:
		iVar2 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar2 = (int)dStack_28;
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		return iVar2;
	}

	public int DamageAt(bool head, bool hand, float distance)
	{
		bool bVar1;
		int iVar2;
		int *piVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		double dVar7;
		double dStack_28;

		if (head) {
			piVar3 = &this.headDamage;
			if (this.headFalloff == false) {
				return *piVar3;
			}
		}
		else if ((!hand) || (piVar3 = &this.handDamage, *piVar3 < 0)) {
			piVar3 = &this.bodyDamage;
		}
		fVar5 = this.falloffMinMultiplier;
		iVar2 = *piVar3;
		if (1.0 <= fVar5) {
			return iVar2;
		}
		fVar6 = this.falloffStart;
		if (this.falloffEnd <= fVar6) {
			return iVar2;
		}
		if (distance <= fVar6) {
			return iVar2;
		}
		fVar6 = (distance - fVar6) / (this.falloffEnd - fVar6);
		bVar1 = fVar6 < 0.0;
		if (1.0 < fVar6) {
			fVar6 = 1.0;
		}
		if (bVar1) {
			fVar6 = 0.0;
		}
		if (fVar6 <= 0.0) {
			fVar6 = 0.0;
		}
		fVar5 = ((fVar5 + -1.0) * fVar6 + 1.0) * (float)iVar2;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar7 = (double)fVar5;
		dVar4 = (double)func_0x05699b50(dVar7,&dStack_28);
		if (0.0 <= fVar5) {
			if (dVar4 != 0.5) {
				dStack_28 = (double)(long)(dVar7 + 0.5);
				goto LAB_027c7efc;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_28 = (double)(long)(dVar7 + -0.5);
				goto LAB_027c7efc;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar4;
		}
		LAB_027c7efc:
		iVar2 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar2 = (int)dStack_28;
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		return iVar2;
	}

	public void .ctor()
	{
		UnityEngine_LayerMask_o UVar1;

		this.triggerResetThreshold = 0.3;
		this.actionCycleTime = 0.05;
		this.roundsPerMinute = 600.0;
		this.triggerPullThreshold = 0.7;
		this.bulletSpeed = 360.0;
		this.bulletLifetime = 3.0;
		UVar1 = UnityEngine_LayerMask.op_Implicit(-1);
		this.shotVolumeRandom = 0.1;
		this.tailVolume = 0.6;
		this.tailMinShots = 2;
		this.environmentTailVolume = 0.55;
		this.bodyDamage = 0x19;
		this.headDamage = 100;
		this.handDamage = -1;
		this.pelletsPerShot = 1;
		this.distantVolume = 0.9;
		this.casingEjectSpread = 12.0;
		this.casingEjectSpin = 25.0;
		this.casingEjectSpeed = 2.5;
		this.casingEjectSpeedRandom = 0.25;
		this.distantStart = 35.0;
		this.distantFull = 60.0;
		this.emptyClickVolume = 0.7;
		this.emptyClickPitch = 1.0;
		this.slideVolume = 1.0;
		this.magVolume = 0.8;
		this.emptyClickPitchRandom = 0.04;
		this.emptyClickVolumeRandom = 0.15;
		(this.bulletHitMask).m_Mask = UVar1.m_Mask;
		this.shotVolume = 1.0;
		this.shotPitchRandom = 0.05;
		this.falloffMinMultiplier = 1.0;
		this.shotMaxDistance = 150.0;
		this.mechanicalMinDistance = 0.5;
		this.ownShotSpatialBlend = 1.0;
		this.shotMinDistance = 2.0;
		(this.muzzleFlashSize).x = 0.08;
		(this.muzzleFlashSize).y = 0.13;
		this.muzzleFlashDuration = 0.035;
		this.muzzleLightIntensity = 2.5;
		this.mechanicalMaxDistance = 12.0;
		this.muzzleLightRange = 3.0;
		this.smokePerShot = 1;
		this.smokeCoolRate = 0.25;
		this.shotHapticStrength = 0.8;
		this.smokeHeatPerShot = 0.08;
		this.smokeLingerRate = 10.0;
		this.rackHapticStrength = 0.4;
		this.magInHapticStrength = 0.35;
		this.shotHapticDuration = 0.08;
		this.supportHandHapticStrength = 0.6;
		this.magOutHapticStrength = 0.25;
		this.recoilKickBack = 0.05;
		this.recoilPitch = 14.0;
		this.twoHandYawMultiplier = 0.3;
		this.twoHandKickMultiplier = 0.6;
		this.recoilYawRandom = 2.5;
		this.recoilRecoverySpeed = 12.0;
		this.twoHandPitchMultiplier = 0.35;
		this.recoilMaxPitch = 40.0;
		this.recoilMaxYaw = 30.0;
		this.twoHandRecoveryMultiplier = 1.8;
		this.scopeBeta = 0.08;
		this.scopeDerivativeCutoff = 2.0;
		this.scopeMinCutoff = 1.6;
		this.scopeMinCutoffTwoHand = 0.9;
		this.scopeMaxLagDegrees = 0.6;
		this.pouchItemKey = "";
		func_0x026009b8(&this.pouchItemKey);
		this.damageMultiplier = 1.0;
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

