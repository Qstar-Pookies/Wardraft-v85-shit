// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[CreateAssetMenu(menuName = "WARDRAFT/Explosive Settings", fileName = "ExplosiveSettings")]
public class ExplosiveSettings : ScriptableObject // TypeDefIndex: 95
{
	// Fields
	[Tooltip("Grenades per life. Respawning gives exactly this many again (unused ones don't stack).")]
	[Header("Grenade (Siege rules: no cooking)")]
	public int grenadesPerLife; // 0x18
	[Tooltip("Fuse (s). Starts when the grenade LEAVES your hand (thrown or dropped), never while you hold it.")]
	public float fuseSeconds; // 0x1C
	[Tooltip("The first time it bounces off something this much is cut off the remaining fuse (s, once).")]
	public float bounceCut; // 0x20
	[Tooltip("A contact at least this fast (m/s) counts as a bounce.")]
	public float bounceMinSpeed; // 0x24
	[Tooltip("Pin pull: trigger pressed past this while holding the grenade.")]
	[Range(0.1, 1)]
	public float pinPullTrigger; // 0x28
	[Tooltip("Item library key of the grenade prefab.")]
	public string grenadeKey; // 0x30
	[Header("Blast damage (normal shooter frag; distance = TRUE 3D distance from the blast to your closest hitbox)")]
	[Tooltip("Inside this distance (m) = GUARANTEED death: no partial damage, low / partial cover doesn't help. Only a solid wall fully between you and the blast (every body point hidden from every blast height, see Cover Heights) saves you.")]
	public float killRadius; // 0x38
	[Tooltip("Damage inside the kill radius (more than any health).")]
	public int killDamage; // 0x3C
	[Tooltip("From the kill radius to this radius damage falls from Max Falloff Damage to Mid Damage (x the visible fraction of the body).")]
	public float heavyRadius; // 0x40
	public int maxFalloffDamage; // 0x44
	public int midDamage; // 0x48
	[Tooltip("From the heavy radius to this radius damage falls from Mid Damage to Min Falloff Damage; beyond: nothing.")]
	public float damageRadius; // 0x4C
	public int minFalloffDamage; // 0x50
	[Tooltip("Line-of-sight checks start this high above the blast point (m), so the ground it lies on never blocks.")]
	public float losLift; // 0x54
	[Tooltip("Outside the kill radius a body point counts as exposed if it can be seen from the blast at Los Lift OR at this height (m): a lip / slope of the ground right at the grenade never counts as cover.")]
	public float coverLift; // 0x58
	[Tooltip("Inside the kill radius you only survive if every body point is hidden from the blast at EVERY one of these heights (m, lowered under a ceiling): sandbags / barriers / crates lower than these don't save you, a real wall does.")]
	public float[] killCoverHeights; // 0x60
	[Tooltip("Living players (outside the kill zone): speed (m/s) added AWAY from the blast, x (1 - distance / Push Radius) x the visible fraction. Lets you grenade-jump.")]
	[Header("Blast push")]
	public float playerPush; // 0x68
	[Tooltip("Extra upward part of the player push (fraction of the push).")]
	public float playerPushUp; // 0x6C
	public float pushRadius; // 0x70
	[Tooltip("Loose guns / mags / knives: speed (m/s) added at the blast point, falling to 0 at Item Push Radius.")]
	public float itemPush; // 0x74
	public float itemPushRadius; // 0x78
	[Tooltip("Dead bodies lying nearby: speed (m/s) at the blast point, falling to 0 at Item Push Radius.")]
	public float corpsePush; // 0x7C
	[Tooltip("A player KILLED by the blast: their body is thrown this fast away from it, + this much up.")]
	public float corpseBlastSpeed; // 0x80
	public float corpseBlastUp; // 0x84
	[Header("Fire")]
	[Tooltip("Radius (m) of the fire patch left on the ground.")]
	public float fireRadius; // 0x88
	[Tooltip("Burns at full strength this long (s)...")]
	public float fireBurnSeconds; // 0x8C
	[Tooltip("...then dies down over this long (s): flames shrink and thin out, smoke + embers stay a bit longer.")]
	public float fireDieDownSeconds; // 0x90
	[Tooltip("Smoke / embers keep going this long after the flames are gone (s).")]
	public float fireSmokeAfterSeconds; // 0x94
	[Tooltip("Flames are this high at full strength (m): the part of a player inside it is in the fire.")]
	public float flameHeight; // 0x98
	[Tooltip("The fire only lights if there is ground within this far below the blast (m).")]
	public float fireMaxDrop; // 0x9C
	[Tooltip("Damage per second while touching the fire.")]
	public float fireDamagePerSecond; // 0xA0
	[Tooltip("After leaving the fire you keep burning this long (s)...")]
	public float afterburnSeconds; // 0xA4
	[Tooltip("...at this much damage per second.")]
	public float afterburnDamagePerSecond; // 0xA8
	[Tooltip("Burn damage is applied in ticks this often (s). Each tick is one network message.")]
	public float burnTick; // 0xAC
	[Range(0, 1)]
	[Tooltip("Orange glow at the edges of your view while you burn (0..1), pulsing gently.")]
	[Header("Burning: what YOU feel (comfort-safe: edges of the view only, no blur / shake / full-screen flash)")]
	public float burnGlow; // 0xB0
	public Color burnGlowColor; // 0xB4
	[Tooltip("How fast the glow pulses (per second) and how much (fraction of the glow).")]
	public float burnGlowPulseHz; // 0xC4
	[Range(0, 1)]
	public float burnGlowPulse; // 0xC8
	[Range(0, 1)]
	[Tooltip("Each burn damage tick: a short red pulse at the edges (strength 0..1, seconds).")]
	public float burnTickPulse; // 0xCC
	public float burnTickPulseTime; // 0xD0
	[Tooltip("Each burn damage tick: a light buzz on both controllers (strength, seconds).")]
	[Range(0, 1)]
	public float burnTickHaptic; // 0xD4
	public float burnTickHapticTime; // 0xD8
	[Range(0, 1)]
	[Tooltip("Volume of the hurt grunt on a burn tick (x the normal hurt sound).")]
	public float burnTickHurtVolume; // 0xDC
	[Tooltip("When you stop burning, glow / flames / sound fade out over this long (s).")]
	public float burnFadeOut; // 0xE0
	[Tooltip("Your own burn loop: louder and less 3D than other burning players' (spatial blend 0 = in your head, 1 = fully 3D).")]
	[Range(0, 1)]
	public float localBurnLoopVolume; // 0xE4
	[Range(0, 1)]
	public float localBurnSpatial; // 0xE8
	[Tooltip("Flames ON players (hands / forearms / body): alpha-blended so they show up against bright snow and fog (the additive Flame Material washes out to white there). Empty = Flame Material.")]
	public Material burnFlameMaterial; // 0xF0
	[Tooltip("Strong controller rumble for everybody within this distance (m), strongest at the blast.")]
	[Header("Feel")]
	public float hapticRadius; // 0xF8
	[Range(0, 1)]
	public float hapticMax; // 0xFC
	public float hapticDuration; // 0x100
	[Header("Sounds (procedural, ours: ArtSource/Audio/scripts/synth_knife_grenade.py)")]
	[Tooltip("The blast close up: the loudest thing in the game (HeavyGunshots group).")]
	public AudioClip[] explosionNear; // 0x108
	[Range(0, 1)]
	public float explosionVolume; // 0x110
	[Tooltip("Distance curve of the close-up blast (X = metres, Y = volume).")]
	public AnimationCurve explosionRolloff; // 0x118
	[Tooltip("The far boom (low rumble + echo), mixed in more with distance: heard across the whole map.")]
	public AudioClip explosionFar; // 0x120
	[Range(0, 1)]
	public float explosionFarVolume; // 0x128
	public AnimationCurve explosionFarRolloff; // 0x130
	[Tooltip("Pin + spoon popping off.")]
	public SoundSet pinPull; // 0x138
	[Tooltip("Taking the grenade off the belt / putting it back.")]
	public SoundSet beltSound; // 0x140
	public AudioClip fireLoop; // 0x148
	[Range(0, 1)]
	public float fireLoopVolume; // 0x150
	public AnimationCurve fireRolloff; // 0x158
	[Tooltip("A burning player (loop, on their body).")]
	public AudioClip burnLoop; // 0x160
	[Range(0, 1)]
	public float burnLoopVolume; // 0x168
	public AnimationCurve burnRolloff; // 0x170
	[Header("Visuals (cheap particles; max ONE short light per explosion; everything pooled)")]
	public Material flameMaterial; // 0x178
	public Material smokeMaterial; // 0x180
	public Material sparkMaterial; // 0x188
	public Material scorchMaterial; // 0x190
	public Color flashColor; // 0x198
	public float flashIntensity; // 0x1A8
	public float flashRange; // 0x1AC
	public float flashSeconds; // 0x1B0
	[Tooltip("Ground scorch mark: size (m) and how long it takes to fade away (s).")]
	public float scorchSize; // 0x1B4
	public float scorchFadeSeconds; // 0x1B8
	[Tooltip("At most this many explosions / fires show at once (the oldest is reused).")]
	public int poolSize; // 0x1BC
	private static ExplosiveSettings cached; // 0x0

	// Methods

	public static ExplosiveSettings Get()
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ExplosiveSettings", Method_UnityEngine_Resources_Load<ExplosiveSettings>__);
			Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<ExplosiveSettings>__);
				Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_ExplosiveSettings.cached;
	}

	public int DamageAt(float distance, float exposure)
	{
		uint uVar1;
		MethodInfo *extraout_x1;
		int iVar2;
		int iVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		double dVar9;
		double dStack_28;

		if ((exposure <= 0.0) || (fVar7 = this.damageRadius, fVar7 < distance)) {
			return 0;
		}
		fVar8 = this.killRadius;
		if (distance <= fVar8) {
			return this.killDamage;
		}
		fVar6 = this.heavyRadius;
		if (distance <= fVar6) {
			iVar2 = this.maxFalloffDamage;
			iVar3 = this.midDamage;
			fVar5 = 0.0;
			if (fVar8 != fVar6) {
				fVar7 = fVar6 - fVar8;
				goto LAB_026ca858;
			}
		}
		else {
			iVar2 = this.midDamage;
			iVar3 = this.minFalloffDamage;
			fVar5 = 0.0;
			if (fVar6 != fVar7) {
				fVar7 = fVar7 - fVar6;
				fVar8 = fVar6;
		LAB_026ca858:
				fVar7 = (distance - fVar8) / fVar7;
				fVar5 = 0.0;
				if (0.0 <= fVar7) {
					fVar5 = fVar7;
				}
			}
		}
		if (fVar5 <= 0.0) {
			fVar5 = 0.0;
		}
		fVar7 = exposure;
		if (1.0 < exposure) {
			fVar7 = 1.0;
		}
		if (exposure < 0.0) {
			fVar7 = 0.0;
		}
		fVar7 = fVar7 * (((float)iVar3 - (float)iVar2) * fVar5 + (float)iVar2);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		dVar9 = (double)fVar7;
		dVar4 = (double)func_0x05699b50(dVar9,&dStack_28);
		if (0.0 <= fVar7) {
			if (dVar4 != 0.5) {
				dStack_28 = (double)(long)(dVar9 + 0.5);
				goto LAB_026ca940;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_28 = (double)(long)(dVar9 + -0.5);
				goto LAB_026ca940;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar4;
		}
		LAB_026ca940:
		uVar1 = 0x80000000;
		if (dStack_28 != INFINITY) {
			uVar1 = (int)dStack_28;
		}
		return uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU);
	}

	public void .ctor()
	{
		System_Single_array *array;
		UnityEngine_Keyframe_array *pUVar1;
		UnityEngine_AnimationCurve_o *pUVar2;
		Wardraft_Audio_SoundSet_o *pWVar3;
		UnityEngine_Keyframe_o UStack_4f0;
		UnityEngine_Keyframe_o UStack_4d0;
		UnityEngine_Keyframe_o UStack_4b0;
		UnityEngine_Keyframe_o UStack_490;
		UnityEngine_Keyframe_o UStack_470;
		UnityEngine_Keyframe_o UStack_450;
		UnityEngine_Keyframe_o UStack_430;
		UnityEngine_Keyframe_o UStack_410;
		UnityEngine_Keyframe_o UStack_3f0;
		UnityEngine_Keyframe_o UStack_3d0;
		UnityEngine_Keyframe_o UStack_3b0;
		UnityEngine_Keyframe_o UStack_390;
		UnityEngine_Keyframe_o UStack_370;
		UnityEngine_Keyframe_o UStack_350;
		UnityEngine_Keyframe_o UStack_330;
		UnityEngine_Keyframe_o UStack_310;
		UnityEngine_Keyframe_o UStack_2f0;
		UnityEngine_Keyframe_o UStack_2d0;
		UnityEngine_Keyframe_o UStack_2b0;
		UnityEngine_Keyframe_o UStack_290;
		UnityEngine_Keyframe_o UStack_270;
		UnityEngine_Keyframe_o UStack_250;
		UnityEngine_Keyframe_o UStack_230;
		UnityEngine_Keyframe_o UStack_210;
		UnityEngine_Keyframe_o UStack_1f0;
		UnityEngine_Keyframe_o UStack_1d0;
		UnityEngine_Keyframe_o UStack_1b0;
		UnityEngine_Keyframe_o UStack_190;
		UnityEngine_Keyframe_o UStack_170;
		UnityEngine_Keyframe_o UStack_150;
		UnityEngine_Keyframe_o UStack_130;
		UnityEngine_Keyframe_o UStack_110;
		UnityEngine_Keyframe_o UStack_f0;
		UnityEngine_Keyframe_o UStack_d0;
		UnityEngine_Keyframe_o UStack_b0;
		UnityEngine_Keyframe_o UStack_90;
		UnityEngine_Keyframe_o UStack_70;

		this.grenadesPerLife = 1;
		this.bounceMinSpeed = 1.0;
		this.pinPullTrigger = 0.7;
		this.fuseSeconds = 4.0;
		this.bounceCut = 2.0;
		this.grenadeKey = "Grenade";
		func_0x026009b8();
		this.killRadius = 4.0;
		this.killDamage = 200;
		this.heavyRadius = 6.5;
		this.damageRadius = 9.0;
		this.minFalloffDamage = 5;
		this.maxFalloffDamage = 0x5a;
		this.midDamage = 0x2d;
		this.losLift = 0.15;
		this.coverLift = 0.45;
		array = func_0x02600adc(float___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_48630FD2661B2CC6F3573ED7F6EC751A97221A0C6D6FC2F1E7F4D079B06C2FD4);
		this.killCoverHeights = array;
		func_0x026009b8(&this.killCoverHeights,array);
		this.pushRadius = 11.0;
		this.itemPush = 24.0;
		this.playerPush = 14.0;
		this.playerPushUp = 0.45;
		this.corpseBlastSpeed = 10.0;
		this.corpseBlastUp = 4.5;
		this.itemPushRadius = 7.0;
		this.corpsePush = 16.0;
		this.fireDieDownSeconds = 4.0;
		this.fireSmokeAfterSeconds = 5.0;
		this.fireRadius = 2.0;
		this.fireBurnSeconds = 10.0;
		this.fireDamagePerSecond = 10.0;
		this.afterburnSeconds = 3.0;
		this.flameHeight = 1.1;
		this.fireMaxDrop = 2.5;
		this.burnGlow = 0.42;
		(this.burnGlowColor).r = 1.0;
		this.afterburnDamagePerSecond = 5.0;
		this.burnTick = 0.5;
		*(undefined8 *)&(this.burnGlowColor).a = 0x3fb333333f800000;
		(this.burnGlowColor).g = 0.38;
		(this.burnGlowColor).b = 0.06;
		this.burnTickPulseTime = 0.3;
		this.burnTickHaptic = 0.25;
		this.burnGlowPulse = 0.35;
		this.burnTickPulse = 0.5;
		this.localBurnSpatial = 0.35;
		this.burnFadeOut = 0.3;
		this.localBurnLoopVolume = 0.75;
		this.burnTickHapticTime = 0.05;
		this.burnTickHurtVolume = 0.55;
		this.hapticDuration = 0.4;
		this.hapticRadius = 11.0;
		this.hapticMax = 1.0;
		this.explosionVolume = 1.0;
		pUVar1 = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,6);
		UStack_70.m_InTangent = 0.0;
		UStack_70.m_OutTangent = 0.0;
		UStack_70.m_Time = 0.0;
		UStack_70.m_Value = 0.0;
		UStack_70.m_OutWeight = 0.0;
		UStack_70.m_WeightedMode = 0;
		UStack_70.m_InWeight = 0.0;
		UnityEngine_Keyframe.ctor(&UStack_70,0.0,1.0);
		if (pUVar1 == null) goto LAB_026cb310;
		UStack_90._20_8_ = CONCAT44(UStack_70.m_OutWeight,UStack_70.m_InWeight);
		UStack_90.m_InTangent = UStack_70.m_InTangent;
		UStack_90.m_Time = UStack_70.m_Time;
		UStack_90.m_Value = UStack_70.m_Value;
		UStack_90.m_OutTangent = UStack_70.m_OutTangent;
		UStack_90.m_WeightedMode = UStack_70.m_WeightedMode;
		if (*(int *)(pUVar1 + 0x18) != 0) {
			*(undefined8 *)(pUVar1 + 0x34) = UStack_90._20_8_;
			*(ulong *)(pUVar1 + 0x2c) = CONCAT44(UStack_70.m_WeightedMode,UStack_70.m_OutTangent);
			*(ulong *)(pUVar1 + 0x28) = CONCAT44(UStack_70.m_OutTangent,UStack_70.m_InTangent);
			*(undefined8 *)(pUVar1 + 0x20) = UStack_70._0_8_;
			UStack_b0.m_InTangent = 0.0;
			UStack_b0.m_OutTangent = 0.0;
			UStack_b0.m_Time = 0.0;
			UStack_b0.m_Value = 0.0;
			UStack_b0.m_OutWeight = 0.0;
			UStack_b0.m_WeightedMode = 0;
			UStack_b0.m_InWeight = 0.0;
			UnityEngine_Keyframe.ctor(&UStack_b0,6.0,0.95);
			UStack_d0._20_8_ = CONCAT44(UStack_b0.m_OutWeight,UStack_b0.m_InWeight);
			UStack_d0.m_WeightedMode = UStack_b0.m_WeightedMode;
			UStack_d0.m_InTangent = UStack_b0.m_InTangent;
			UStack_d0.m_OutTangent = UStack_b0.m_OutTangent;
			UStack_d0.m_Time = UStack_b0.m_Time;
			UStack_d0.m_Value = UStack_b0.m_Value;
			if (1 < *(uint *)(pUVar1 + 0x18)) {
				*(undefined8 *)(pUVar1 + 0x50) = UStack_d0._20_8_;
				*(ulong *)(pUVar1 + 0x48) = CONCAT44(UStack_b0.m_WeightedMode,UStack_b0.m_OutTangent);
				*(ulong *)(pUVar1 + 0x44) = CONCAT44(UStack_b0.m_OutTangent,UStack_b0.m_InTangent);
				*(undefined8 *)(pUVar1 + 0x3c) = UStack_b0._0_8_;
				UStack_f0.m_InTangent = 0.0;
				UStack_f0.m_OutTangent = 0.0;
				UStack_f0.m_Time = 0.0;
				UStack_f0.m_Value = 0.0;
				UStack_f0.m_OutWeight = 0.0;
				UStack_f0.m_WeightedMode = 0;
				UStack_f0.m_InWeight = 0.0;
				UnityEngine_Keyframe.ctor(&UStack_f0,25.0,0.5);
				UStack_110._20_8_ = CONCAT44(UStack_f0.m_OutWeight,UStack_f0.m_InWeight);
				UStack_110.m_WeightedMode = UStack_f0.m_WeightedMode;
				UStack_110.m_InTangent = UStack_f0.m_InTangent;
				UStack_110.m_OutTangent = UStack_f0.m_OutTangent;
				UStack_110.m_Time = UStack_f0.m_Time;
				UStack_110.m_Value = UStack_f0.m_Value;
				if (2 < *(uint *)(pUVar1 + 0x18)) {
					*(undefined8 *)(pUVar1 + 0x6c) = UStack_110._20_8_;
					*(ulong *)(pUVar1 + 100) = CONCAT44(UStack_f0.m_WeightedMode,UStack_f0.m_OutTangent);
					*(ulong *)(pUVar1 + 0x60) = CONCAT44(UStack_f0.m_OutTangent,UStack_f0.m_InTangent);
					*(undefined8 *)(pUVar1 + 0x58) = UStack_f0._0_8_;
					UStack_130.m_InTangent = 0.0;
					UStack_130.m_OutTangent = 0.0;
					UStack_130.m_Time = 0.0;
					UStack_130.m_Value = 0.0;
					UStack_130.m_OutWeight = 0.0;
					UStack_130.m_WeightedMode = 0;
					UStack_130.m_InWeight = 0.0;
					UnityEngine_Keyframe.ctor(&UStack_130,80.0,0.18);
					UStack_150._20_8_ = CONCAT44(UStack_130.m_OutWeight,UStack_130.m_InWeight);
					UStack_150.m_WeightedMode = UStack_130.m_WeightedMode;
					UStack_150.m_InTangent = UStack_130.m_InTangent;
					UStack_150.m_OutTangent = UStack_130.m_OutTangent;
					UStack_150.m_Time = UStack_130.m_Time;
					UStack_150.m_Value = UStack_130.m_Value;
					if (3 < *(uint *)(pUVar1 + 0x18)) {
						*(undefined8 *)(pUVar1 + 0x88) = UStack_150._20_8_;
						*(ulong *)(pUVar1 + 0x80) = CONCAT44(UStack_130.m_WeightedMode,UStack_130.m_OutTangent);
						*(ulong *)(pUVar1 + 0x7c) = CONCAT44(UStack_130.m_OutTangent,UStack_130.m_InTangent);
						*(undefined8 *)(pUVar1 + 0x74) = UStack_130._0_8_;
						UStack_170.m_InTangent = 0.0;
						UStack_170.m_OutTangent = 0.0;
						UStack_170.m_Time = 0.0;
						UStack_170.m_Value = 0.0;
						UStack_170.m_OutWeight = 0.0;
						UStack_170.m_WeightedMode = 0;
						UStack_170.m_InWeight = 0.0;
						UnityEngine_Keyframe.ctor(&UStack_170,160.0,0.05);
						UStack_190._20_8_ = CONCAT44(UStack_170.m_OutWeight,UStack_170.m_InWeight);
						UStack_190.m_WeightedMode = UStack_170.m_WeightedMode;
						UStack_190.m_InTangent = UStack_170.m_InTangent;
						UStack_190.m_OutTangent = UStack_170.m_OutTangent;
						UStack_190.m_Time = UStack_170.m_Time;
						UStack_190.m_Value = UStack_170.m_Value;
						if (4 < *(uint *)(pUVar1 + 0x18)) {
							*(undefined8 *)(pUVar1 + 0xa4) = UStack_190._20_8_;
							*(ulong *)(pUVar1 + 0x9c) = CONCAT44(UStack_170.m_WeightedMode,UStack_170.m_OutTangent);
							*(ulong *)(pUVar1 + 0x98) = CONCAT44(UStack_170.m_OutTangent,UStack_170.m_InTangent);
							*(undefined8 *)(pUVar1 + 0x90) = UStack_170._0_8_;
							UStack_1b0.m_InTangent = 0.0;
							UStack_1b0.m_OutTangent = 0.0;
							UStack_1b0.m_Time = 0.0;
							UStack_1b0.m_Value = 0.0;
							UStack_1b0.m_OutWeight = 0.0;
							UStack_1b0.m_WeightedMode = 0;
							UStack_1b0.m_InWeight = 0.0;
							UnityEngine_Keyframe.ctor(&UStack_1b0,220.0,0.0);
							UStack_1d0._20_8_ = CONCAT44(UStack_1b0.m_OutWeight,UStack_1b0.m_InWeight);
							UStack_1d0.m_WeightedMode = UStack_1b0.m_WeightedMode;
							UStack_1d0.m_InTangent = UStack_1b0.m_InTangent;
							UStack_1d0.m_OutTangent = UStack_1b0.m_OutTangent;
							UStack_1d0.m_Time = UStack_1b0.m_Time;
							UStack_1d0.m_Value = UStack_1b0.m_Value;
							if (5 < *(uint *)(pUVar1 + 0x18)) {
								*(undefined8 *)(pUVar1 + 0xc0) = UStack_1d0._20_8_;
								*(ulong *)(pUVar1 + 0xb8) = CONCAT44(UStack_1b0.m_WeightedMode,UStack_1b0.m_OutTangent);
								*(ulong *)(pUVar1 + 0xb4) = CONCAT44(UStack_1b0.m_OutTangent,UStack_1b0.m_InTangent);
								*(undefined8 *)(pUVar1 + 0xac) = UStack_1b0._0_8_;
								pUVar2 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
								UnityEngine_AnimationCurve.ctor(pUVar2,pUVar1);
								this.explosionRolloff = pUVar2;
								func_0x026009b8(&this.explosionRolloff,pUVar2);
								this.explosionFarVolume = 0.9;
								pUVar1 =  func_0x02600adc(UnityEngine_Keyframe___TypeInfo,6);
								UStack_1f0.m_InTangent = 0.0;
								UStack_1f0.m_OutTangent = 0.0;
								UStack_1f0.m_Time = 0.0;
								UStack_1f0.m_Value = 0.0;
								UStack_1f0.m_OutWeight = 0.0;
								UStack_1f0.m_WeightedMode = 0;
								UStack_1f0.m_InWeight = 0.0;
								UnityEngine_Keyframe.ctor(&UStack_1f0,0.0,0.25);
								if (pUVar1 == null) goto LAB_026cb310;
								UStack_210._20_8_ = CONCAT44(UStack_1f0.m_OutWeight,UStack_1f0.m_InWeight);
								UStack_210.m_InTangent = UStack_1f0.m_InTangent;
								UStack_210.m_Time = UStack_1f0.m_Time;
								UStack_210.m_Value = UStack_1f0.m_Value;
								UStack_210.m_OutTangent = UStack_1f0.m_OutTangent;
								UStack_210.m_WeightedMode = UStack_1f0.m_WeightedMode;
								if (*(int *)(pUVar1 + 0x18) != 0) {
									*(undefined8 *)(pUVar1 + 0x34) = UStack_210._20_8_;
									*(ulong *)(pUVar1 + 0x2c) = CONCAT44(UStack_1f0.m_WeightedMode,UStack_1f0.m_OutTangent);
									*(ulong *)(pUVar1 + 0x28) = CONCAT44(UStack_1f0.m_OutTangent,UStack_1f0.m_InTangent);
									*(undefined8 *)(pUVar1 + 0x20) = UStack_1f0._0_8_;
									UStack_230.m_InTangent = 0.0;
									UStack_230.m_OutTangent = 0.0;
									UStack_230.m_Time = 0.0;
									UStack_230.m_Value = 0.0;
									UStack_230.m_OutWeight = 0.0;
									UStack_230.m_WeightedMode = 0;
									UStack_230.m_InWeight = 0.0;
									UnityEngine_Keyframe.ctor(&UStack_230,20.0,0.55);
									UStack_250._20_8_ = CONCAT44(UStack_230.m_OutWeight,UStack_230.m_InWeight);
									UStack_250.m_WeightedMode = UStack_230.m_WeightedMode;
									UStack_250.m_InTangent = UStack_230.m_InTangent;
									UStack_250.m_OutTangent = UStack_230.m_OutTangent;
									UStack_250.m_Time = UStack_230.m_Time;
									UStack_250.m_Value = UStack_230.m_Value;
									if (1 < *(uint *)(pUVar1 + 0x18)) {
										*(undefined8 *)(pUVar1 + 0x50) = UStack_250._20_8_;
										*(ulong *)(pUVar1 + 0x48) = CONCAT44(UStack_230.m_WeightedMode,UStack_230.m_OutTangent);
										*(ulong *)(pUVar1 + 0x44) = CONCAT44(UStack_230.m_OutTangent,UStack_230.m_InTangent);
										*(undefined8 *)(pUVar1 + 0x3c) = UStack_230._0_8_;
										UStack_270.m_InTangent = 0.0;
										UStack_270.m_OutTangent = 0.0;
										UStack_270.m_Time = 0.0;
										UStack_270.m_Value = 0.0;
										UStack_270.m_OutWeight = 0.0;
										UStack_270.m_WeightedMode = 0;
										UStack_270.m_InWeight = 0.0;
										UnityEngine_Keyframe.ctor(&UStack_270,60.0,0.6);
										UStack_290._20_8_ = CONCAT44(UStack_270.m_OutWeight,UStack_270.m_InWeight);
										UStack_290.m_WeightedMode = UStack_270.m_WeightedMode;
										UStack_290.m_InTangent = UStack_270.m_InTangent;
										UStack_290.m_OutTangent = UStack_270.m_OutTangent;
										UStack_290.m_Time = UStack_270.m_Time;
										UStack_290.m_Value = UStack_270.m_Value;
										if (2 < *(uint *)(pUVar1 + 0x18)) {
											*(undefined8 *)(pUVar1 + 0x6c) = UStack_290._20_8_;
											*(ulong *)(pUVar1 + 100) = CONCAT44(UStack_270.m_WeightedMode,UStack_270.m_OutTangent);
											*(ulong *)(pUVar1 + 0x60) = CONCAT44(UStack_270.m_OutTangent,UStack_270.m_InTangent);
											*(undefined8 *)(pUVar1 + 0x58) = UStack_270._0_8_;
											UStack_2b0.m_InTangent = 0.0;
											UStack_2b0.m_OutTangent = 0.0;
											UStack_2b0.m_Time = 0.0;
											UStack_2b0.m_Value = 0.0;
											UStack_2b0.m_OutWeight = 0.0;
											UStack_2b0.m_WeightedMode = 0;
											UStack_2b0.m_InWeight = 0.0;
											UnityEngine_Keyframe.ctor(&UStack_2b0,150.0,0.35);
											UStack_2d0._20_8_ = CONCAT44(UStack_2b0.m_OutWeight,UStack_2b0.m_InWeight);
											UStack_2d0.m_WeightedMode = UStack_2b0.m_WeightedMode;
											UStack_2d0.m_InTangent = UStack_2b0.m_InTangent;
											UStack_2d0.m_OutTangent = UStack_2b0.m_OutTangent;
											UStack_2d0.m_Time = UStack_2b0.m_Time;
											UStack_2d0.m_Value = UStack_2b0.m_Value;
											if (3 < *(uint *)(pUVar1 + 0x18)) {
												*(undefined8 *)(pUVar1 + 0x88) = UStack_2d0._20_8_;
												*(ulong *)(pUVar1 + 0x80) = CONCAT44(UStack_2b0.m_WeightedMode,UStack_2b0.m_OutTangent);
												*(ulong *)(pUVar1 + 0x7c) = CONCAT44(UStack_2b0.m_OutTangent,UStack_2b0.m_InTangent);
												*(undefined8 *)(pUVar1 + 0x74) = UStack_2b0._0_8_;
												UStack_2f0.m_InTangent = 0.0;
												UStack_2f0.m_OutTangent = 0.0;
												UStack_2f0.m_Time = 0.0;
												UStack_2f0.m_Value = 0.0;
												UStack_2f0.m_OutWeight = 0.0;
												UStack_2f0.m_WeightedMode = 0;
												UStack_2f0.m_InWeight = 0.0;
												UnityEngine_Keyframe.ctor(&UStack_2f0,320.0,0.1);
												UStack_310._20_8_ = CONCAT44(UStack_2f0.m_OutWeight,UStack_2f0.m_InWeight);
												UStack_310.m_WeightedMode = UStack_2f0.m_WeightedMode;
												UStack_310.m_InTangent = UStack_2f0.m_InTangent;
												UStack_310.m_OutTangent = UStack_2f0.m_OutTangent;
												UStack_310.m_Time = UStack_2f0.m_Time;
												UStack_310.m_Value = UStack_2f0.m_Value;
												if (4 < *(uint *)(pUVar1 + 0x18)) {
													*(undefined8 *)(pUVar1 + 0xa4) = UStack_310._20_8_;
													*(ulong *)(pUVar1 + 0x9c) = CONCAT44(UStack_2f0.m_WeightedMode,UStack_2f0.m_OutTangent);
													*(ulong *)(pUVar1 + 0x98) = CONCAT44(UStack_2f0.m_OutTangent,UStack_2f0.m_InTangent);
													*(undefined8 *)(pUVar1 + 0x90) = UStack_2f0._0_8_;
													UStack_330.m_Time = 0.0;
													UStack_330.m_Value = 0.0;
													UStack_330.m_InTangent = 0.0;
													UStack_330.m_OutTangent = 0.0;
													UStack_330.m_OutWeight = 0.0;
													UStack_330.m_WeightedMode = 0;
													UStack_330.m_InWeight = 0.0;
													UnityEngine_Keyframe.ctor(&UStack_330,400.0,0.0);
													UStack_350._20_8_ = CONCAT44(UStack_330.m_OutWeight,UStack_330.m_InWeight);
													UStack_350.m_WeightedMode = UStack_330.m_WeightedMode;
													UStack_350.m_InTangent = UStack_330.m_InTangent;
													UStack_350.m_OutTangent = UStack_330.m_OutTangent;
													UStack_350.m_Time = UStack_330.m_Time;
													UStack_350.m_Value = UStack_330.m_Value;
													if (5 < *(uint *)(pUVar1 + 0x18)) {
														*(undefined8 *)(pUVar1 + 0xc0) = UStack_350._20_8_;
														*(ulong *)(pUVar1 + 0xb8) = CONCAT44(UStack_330.m_WeightedMode,UStack_330.m_OutTangent);
														*(ulong *)(pUVar1 + 0xb4) = CONCAT44(UStack_330.m_OutTangent,UStack_330.m_InTangent);
														*(undefined8 *)(pUVar1 + 0xac) = UStack_330._0_8_;
														pUVar2 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
														UnityEngine_AnimationCurve.ctor(pUVar2,pUVar1);
														this.explosionFarRolloff = pUVar2;
														func_0x026009b8(&this.explosionFarRolloff,pUVar2);
														pWVar3 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
														Wardraft_Audio_SoundSet.ctor(pWVar3);
														if (pWVar3 != null) {
															pWVar3.volume = 0.55;
															pWVar3.maxDistance = 10.0;
															pWVar3.pitchRandom = 0.05;
															pWVar3.minDistance = 0.5;
															this.pinPull = pWVar3;
															func_0x026009b8(&this.pinPull,pWVar3);
															pWVar3 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
															Wardraft_Audio_SoundSet.ctor(pWVar3);
															if (pWVar3 != null) {
																pWVar3.volume = 0.25;
																pWVar3.minDistance = 0.4;
																pWVar3.maxDistance = 6.0;
																pWVar3.pitch = 1.05;
																pWVar3.pitchRandom = 0.08;
																this.beltSound = pWVar3;
																func_0x026009b8(&this.beltSound,pWVar3);
																this.fireLoopVolume = 0.55;
																pUVar1 =  func_0x02600adc(UnityEngine_Keyframe___TypeInfo,4);
																UStack_370.m_Time = 0.0;
																UStack_370.m_Value = 0.0;
																UStack_370.m_InTangent = 0.0;
																UStack_370.m_OutTangent = 0.0;
																UStack_370.m_OutWeight = 0.0;
																UStack_370.m_WeightedMode = 0;
																UStack_370.m_InWeight = 0.0;
																UnityEngine_Keyframe.ctor(&UStack_370,0.0,1.0);
																if (pUVar1 != null) {
																	UStack_390._20_8_ = CONCAT44(UStack_370.m_OutWeight,UStack_370.m_InWeight);
																	UStack_390.m_InTangent = UStack_370.m_InTangent;
																	UStack_390.m_Time = UStack_370.m_Time;
																	UStack_390.m_Value = UStack_370.m_Value;
																	UStack_390.m_OutTangent = UStack_370.m_OutTangent;
																	UStack_390.m_WeightedMode = UStack_370.m_WeightedMode;
																	if (*(int *)(pUVar1 + 0x18) != 0) {
																		*(undefined8 *)(pUVar1 + 0x34) = UStack_390._20_8_;
																		*(ulong *)(pUVar1 + 0x2c) = CONCAT44(UStack_370.m_WeightedMode,UStack_370.m_OutTangent);
																		*(ulong *)(pUVar1 + 0x28) = CONCAT44(UStack_370.m_OutTangent,UStack_370.m_InTangent);
																		*(undefined8 *)(pUVar1 + 0x20) = UStack_370._0_8_;
																		UStack_3b0.m_Time = 0.0;
																		UStack_3b0.m_Value = 0.0;
																		UStack_3b0.m_InTangent = 0.0;
																		UStack_3b0.m_OutTangent = 0.0;
																		UStack_3b0.m_OutWeight = 0.0;
																		UStack_3b0.m_WeightedMode = 0;
																		UStack_3b0.m_InWeight = 0.0;
																		UnityEngine_Keyframe.ctor(&UStack_3b0,4.0,0.8);
																		UStack_3d0._20_8_ = CONCAT44(UStack_3b0.m_OutWeight,UStack_3b0.m_InWeight);
																		UStack_3d0.m_WeightedMode = UStack_3b0.m_WeightedMode;
																		UStack_3d0.m_InTangent = UStack_3b0.m_InTangent;
																		UStack_3d0.m_OutTangent = UStack_3b0.m_OutTangent;
																		UStack_3d0.m_Time = UStack_3b0.m_Time;
																		UStack_3d0.m_Value = UStack_3b0.m_Value;
																		if (1 < *(uint *)(pUVar1 + 0x18)) {
																			*(undefined8 *)(pUVar1 + 0x50) = UStack_3d0._20_8_;
																			*(ulong *)(pUVar1 + 0x48) = CONCAT44(UStack_3b0.m_WeightedMode,UStack_3b0.m_OutTangent);
																			*(ulong *)(pUVar1 + 0x44) = CONCAT44(UStack_3b0.m_OutTangent,UStack_3b0.m_InTangent);
																			*(undefined8 *)(pUVar1 + 0x3c) = UStack_3b0._0_8_;
																			UStack_3f0.m_Time = 0.0;
																			UStack_3f0.m_Value = 0.0;
																			UStack_3f0.m_InTangent = 0.0;
																			UStack_3f0.m_OutTangent = 0.0;
																			UStack_3f0.m_OutWeight = 0.0;
																			UStack_3f0.m_WeightedMode = 0;
																			UStack_3f0.m_InWeight = 0.0;
																			UnityEngine_Keyframe.ctor(&UStack_3f0,12.0,0.25);
																			UStack_410._20_8_ = CONCAT44(UStack_3f0.m_OutWeight,UStack_3f0.m_InWeight);
																			UStack_410.m_WeightedMode = UStack_3f0.m_WeightedMode;
																			UStack_410.m_InTangent = UStack_3f0.m_InTangent;
																			UStack_410.m_OutTangent = UStack_3f0.m_OutTangent;
																			UStack_410.m_Time = UStack_3f0.m_Time;
																			UStack_410.m_Value = UStack_3f0.m_Value;
																			if (2 < *(uint *)(pUVar1 + 0x18)) {
																				*(undefined8 *)(pUVar1 + 0x6c) = UStack_410._20_8_;
																				*(ulong *)(pUVar1 + 100) = CONCAT44(UStack_3f0.m_WeightedMode, UStack_3f0.m_OutTangent);
																				*(ulong *)(pUVar1 + 0x60) = CONCAT44(UStack_3f0.m_OutTangent,UStack_3f0.m_InTangent);
																				*(undefined8 *)(pUVar1 + 0x58) = UStack_3f0._0_8_;
																				UStack_430.m_Time = 0.0;
																				UStack_430.m_Value = 0.0;
																				UStack_430.m_InTangent = 0.0;
																				UStack_430.m_OutTangent = 0.0;
																				UStack_430.m_OutWeight = 0.0;
																				UStack_430.m_WeightedMode = 0;
																				UStack_430.m_InWeight = 0.0;
																				UnityEngine_Keyframe.ctor(&UStack_430,25.0,0.0);
																				UStack_450._20_8_ = CONCAT44(UStack_430.m_OutWeight,UStack_430.m_InWeight);
																				UStack_450.m_WeightedMode = UStack_430.m_WeightedMode;
																				UStack_450.m_InTangent = UStack_430.m_InTangent;
																				UStack_450.m_OutTangent = UStack_430.m_OutTangent;
																				UStack_450.m_Time = UStack_430.m_Time;
																				UStack_450.m_Value = UStack_430.m_Value;
																				if (3 < *(uint *)(pUVar1 + 0x18)) {
																					*(undefined8 *)(pUVar1 + 0x88) = UStack_450._20_8_;
																					*(ulong *)(pUVar1 + 0x80) = CONCAT44(UStack_430.m_WeightedMode, UStack_430.m_OutTangent);
																					*(ulong *)(pUVar1 + 0x7c) = CONCAT44(UStack_430.m_OutTangent,UStack_430.m_InTangent);
																					*(undefined8 *)(pUVar1 + 0x74) = UStack_430._0_8_;
																					pUVar2 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
																					UnityEngine_AnimationCurve.ctor(pUVar2,pUVar1);
																					this.fireRolloff = pUVar2;
																					func_0x026009b8(&this.fireRolloff,pUVar2);
																					this.burnLoopVolume = 0.5;
																					pUVar1 =  func_0x02600adc(UnityEngine_Keyframe___TypeInfo,3);
																					UStack_470.m_Time = 0.0;
																					UStack_470.m_Value = 0.0;
																					UStack_470.m_InTangent = 0.0;
																					UStack_470.m_OutTangent = 0.0;
																					UStack_470.m_OutWeight = 0.0;
																					UStack_470.m_WeightedMode = 0;
																					UStack_470.m_InWeight = 0.0;
																					UnityEngine_Keyframe.ctor(&UStack_470,0.0,1.0);
																					if (pUVar1 == null) goto LAB_026cb310;
																					UStack_490._20_8_ = CONCAT44(UStack_470.m_OutWeight,UStack_470.m_InWeight);
																					UStack_490.m_InTangent = UStack_470.m_InTangent;
																					UStack_490.m_Time = UStack_470.m_Time;
																					UStack_490.m_Value = UStack_470.m_Value;
																					UStack_490.m_OutTangent = UStack_470.m_OutTangent;
																					UStack_490.m_WeightedMode = UStack_470.m_WeightedMode;
																					if (*(int *)(pUVar1 + 0x18) != 0) {
																						*(undefined8 *)(pUVar1 + 0x34) = UStack_490._20_8_;
																						*(ulong *)(pUVar1 + 0x2c) = CONCAT44(UStack_470.m_WeightedMode, UStack_470.m_OutTangent);
																						*(ulong *)(pUVar1 + 0x28) = CONCAT44(UStack_470.m_OutTangent, UStack_470.m_InTangent);
																						*(undefined8 *)(pUVar1 + 0x20) = UStack_470._0_8_;
																						UStack_4b0.m_Time = 0.0;
																						UStack_4b0.m_Value = 0.0;
																						UStack_4b0.m_InTangent = 0.0;
																						UStack_4b0.m_OutTangent = 0.0;
																						UStack_4b0.m_OutWeight = 0.0;
																						UStack_4b0.m_WeightedMode = 0;
																						UStack_4b0.m_InWeight = 0.0;
																						UnityEngine_Keyframe.ctor(&UStack_4b0,2.0,0.7);
																						UStack_4d0._20_8_ = CONCAT44(UStack_4b0.m_OutWeight,UStack_4b0.m_InWeight);
																						UStack_4d0.m_WeightedMode = UStack_4b0.m_WeightedMode;
																						UStack_4d0.m_InTangent = UStack_4b0.m_InTangent;
																						UStack_4d0.m_OutTangent = UStack_4b0.m_OutTangent;
																						UStack_4d0.m_Time = UStack_4b0.m_Time;
																						UStack_4d0.m_Value = UStack_4b0.m_Value;
																						if (1 < *(uint *)(pUVar1 + 0x18)) {
																							*(undefined8 *)(pUVar1 + 0x50) = UStack_4d0._20_8_;
																							*(ulong *)(pUVar1 + 0x48) = CONCAT44(UStack_4b0.m_WeightedMode, UStack_4b0.m_OutTangent);
																							*(ulong *)(pUVar1 + 0x44) = CONCAT44(UStack_4b0.m_OutTangent, UStack_4b0.m_InTangent);
																							*(undefined8 *)(pUVar1 + 0x3c) = UStack_4b0._0_8_;
																							UStack_4f0.m_Time = 0.0;
																							UStack_4f0.m_Value = 0.0;
																							UStack_4f0.m_InTangent = 0.0;
																							UStack_4f0.m_OutTangent = 0.0;
																							UStack_4f0.m_OutWeight = 0.0;
																							UStack_4f0.m_WeightedMode = 0;
																							UStack_4f0.m_InWeight = 0.0;
																							UnityEngine_Keyframe.ctor(&UStack_4f0,10.0,0.0);
																							if (2 < *(uint *)(pUVar1 + 0x18)) {
																								*(ulong *)(pUVar1 + 0x6c) = CONCAT44(UStack_4f0.m_OutWeight, UStack_4f0.m_InWeight);
																								*(ulong *)(pUVar1 + 100) = CONCAT44(UStack_4f0.m_WeightedMode, UStack_4f0.m_OutTangent);
																								*(ulong *)(pUVar1 + 0x60) = CONCAT44(UStack_4f0.m_OutTangent, UStack_4f0.m_InTangent);
																								*(undefined8 *)(pUVar1 + 0x58) = UStack_4f0._0_8_;
																								pUVar2 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
																								UnityEngine_AnimationCurve.ctor(pUVar2,pUVar1);
																								this.burnRolloff = pUVar2;
																								func_0x026009b8(&this.burnRolloff,pUVar2);
																								(this.flashColor).b = 0.25;
																								(this.flashColor).a = 1.0;
																								(this.flashColor).r = 1.0;
																								(this.flashColor).g = 0.55;
																								this.flashSeconds = 0.22;
																								this.scorchSize = 2.2;
																								this.flashIntensity = 6.0;
																								this.flashRange = 10.0;
																								this.scorchFadeSeconds = 45.0;
																								this.poolSize = 6;
																								UnityEngine_ScriptableObject.ctor(this);
																								return;
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																	goto LAB_026cb30c;
																}
															}
														}
		LAB_026cb310:
														ThrowNullReferenceException();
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
		LAB_026cb30c:
		ThrowIndexOutOfRangeException();
	}
}

