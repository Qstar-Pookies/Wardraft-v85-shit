// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[CreateAssetMenu(menuName = "WARDRAFT/Knife Settings", fileName = "KnifeSettings")]
public class KnifeSettings : ScriptableObject // TypeDefIndex: 131
{
	// Fields
	[Header("Damage")]
	[Tooltip("Damage of a knife hit anywhere on the body (100 = one hit kills).")]
	public int damage; // 0x18
	[Tooltip("A swing / stab only counts when the blade moves at least this fast (m/s, RELATIVE TO YOUR HEAD, so flying around with gtag movement never counts by itself). Bumping into someone does nothing.")]
	public float minSwingSpeed; // 0x1C
	[Tooltip("A thrown knife only kills while it flies at least this fast (m/s).")]
	public float minThrowSpeed; // 0x20
	[Tooltip("The same victim can't be hit again by the same knife for this long (s): one swing = one hit.")]
	public float hitCooldown; // 0x24
	[Tooltip("Blade 'thickness' for hit detection (m): spheres of this radius along the blade.")]
	public float bladeHitRadius; // 0x28
	[Tooltip("A thrown knife turns end over end once per this many metres of flight (a real throw: ~2-4 m).")]
	[Header("Throwing")]
	public float metresPerTurn; // 0x2C
	[Tooltip("Spin never slower than this (rad/s) once it's thrown faster than Min Spin Throw Speed.")]
	public float minSpin; // 0x30
	public float maxSpin; // 0x34
	[Tooltip("Throws slower than this (m/s) are just drops: no extra spin.")]
	public float minSpinThrowSpeed; // 0x38
	[Header("Landing (a real knife digs in, skids a little and stops; never sticks)")]
	[Range(0, 1)]
	[Tooltip("Knife colliders: bounciness (0 = no bounce) and friction (combined with the ground by MAXIMUM, so even frictionless ground holds it). Was the PhysX default (0.6 friction).")]
	public float bounciness; // 0x3C
	public float dynamicFriction; // 0x40
	public float staticFriction; // 0x44
	[Range(0, 1)]
	[Tooltip("A contact whose surface normal points at least this much up counts as GROUND (walls keep their bounce).")]
	public float groundNormalUp; // 0x48
	[Range(0, 1)]
	[Tooltip("First ground hit after leaving the hand: this fraction of the speed along the ground is kept (hard ground: concrete / wood / metal)...")]
	public float hardGroundKeep; // 0x4C
	[Range(0, 1)]
	[Tooltip("...and on soft ground (snow / dirt): it digs in more.")]
	public float softGroundKeep; // 0x50
	[Tooltip("First ground hit: this fraction of the throw spin is kept (the rest is what made it cartwheel away).")]
	[Range(0, 1)]
	public float groundSpinKeep; // 0x54
	[Tooltip("Angular drag while touching the ground AND still spinning faster than Ground Spin Drag Above (flight keeps its own tiny drag so the throw spin stays real; slow turning is left alone so it can tip over and lie flat).")]
	public float groundAngularDrag; // 0x58
	public float groundSpinDragAbove; // 0x5C
	[Tooltip("Walls (not the ground): it clatters back off them with this much of its speed into the wall (a steel blade on concrete / wood). Only hits faster than Wall Bounce Min Speed (m/s).")]
	[Range(0, 1)]
	public float wallBounce; // 0x60
	public float wallBounceMinSpeed; // 0x64
	[Tooltip("A knife that comes to rest standing on its edge (an unstable balance the physics engine would otherwise put to sleep) gets this much tip-over spin-up (rad/s²) for at most Topple Seconds, so it falls onto its flat side.")]
	public float toppleAcceleration; // 0x68
	public float toppleSeconds; // 0x6C
	[Tooltip("...and linear drag while touching the ground (scrapes to a stop).")]
	public float groundDrag; // 0x70
	[Tooltip("Centre of the knife's hand zone, RIGHT hip (body frame of the model: x right, y up, z forward, origin = torso bone). Mirrored when the sheath is on the left (ammo pouch moved to the right hip).")]
	[Header("Hip sheath (zone + look)")]
	public Vector3 zoneCenter; // 0x74
	public float zoneRadius; // 0x80
	[Tooltip("Where the sheath hangs (RIGHT hip, body frame) and how (euler: blade down, a bit forward).")]
	public Vector3 sheathPosition; // 0x84
	public Vector3 sheathEuler; // 0x90
	public Mesh sheathMesh; // 0xA0
	public Material sheathMaterial; // 0xA8
	[Tooltip("Let go faster than this (m/s, relative to your head) at the hip = a normal throw, not putting it away.")]
	public float stowMaxReleaseSpeed; // 0xB0
	[Header("Haptics")]
	public float zoneHintAmplitude; // 0xB4
	public float zoneHintDuration; // 0xB8
	public float drawAmplitude; // 0xBC
	public float drawDuration; // 0xC0
	public float stowAmplitude; // 0xC4
	public float stowDuration; // 0xC8
	[Tooltip("Knife hits a player: a strong short buzz on the knife hand.")]
	public float hitAmplitude; // 0xCC
	public float hitDuration; // 0xD0
	[Tooltip("Quiet whoosh of a fast swing (several variations, random pitch).")]
	[Header("Sounds (procedural, ours: ArtSource/Audio/scripts/synth_knife_grenade.py)")]
	public SoundSet whoosh; // 0xD8
	[Tooltip("Whoosh only above this blade speed (m/s, relative to the head), at most once per Whoosh Cooldown.")]
	public float whooshSpeed; // 0xE0
	public float whooshCooldown; // 0xE4
	[Tooltip("Slash / stab into a player (the flesh hit, real CC0 recordings Assets/Audio/Combat/Knife_Flesh_*), heard by everybody nearby incl. the victim. Louder than the bullet flesh impact (that one is 0.6, min 1 m, max 25 m).")]
	public SoundSet slash; // 0xE8
	public SoundSet stab; // 0xF0
	[Tooltip("Holster / draw: a quiet leather rustle at the hip (same as the back slots).")]
	public SoundSet sheathSound; // 0xF8
	public AnimationCurve soundRolloff; // 0x100
	[Header("Spawn")]
	[Tooltip("Item library key of the knife prefab.")]
	public string knifeKey; // 0x108
	private static KnifeSettings cached; // 0x0

	// Methods

	public static void ApplyFleshDefaults(SoundSet s)
	{
		if (s != null) {
			s.pitch = 1.0;
			s.pitchRandom = 0.07;
			s.volume = 0.95;
			s.volumeRandom = 0.08;
			s.minDistance = 1.2;
			s.maxDistance = 28.0;
			return;
		}
		ThrowNullReferenceException();
	}

	public static KnifeSettings Get()
	{
		bool bVar1;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_KnifeSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("KnifeSettings", Method_UnityEngine_Resources_Load<KnifeSettings>__);
			Wardraft_Weapons_KnifeSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_KnifeSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_KnifeSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<KnifeSettings>__);
				Wardraft_Weapons_KnifeSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_KnifeSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_KnifeSettings.cached;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Keyframe_o UStack_120;
		UnityEngine_Keyframe_o UStack_100;
		UnityEngine_Keyframe_o UStack_e0;
		UnityEngine_Keyframe_o UStack_c0;
		UnityEngine_Keyframe_o UStack_a0;
		UnityEngine_Keyframe_o UStack_80;
		UnityEngine_Keyframe_o UStack_60;

		this.hitCooldown = 0.6;
		this.bladeHitRadius = 0.018;
		this.minSwingSpeed = 2.2;
		this.minThrowSpeed = 5.0;
		this.maxSpin = 26.0;
		this.minSpinThrowSpeed = 3.0;
		this.metresPerTurn = 2.6;
		this.minSpin = 9.0;
		this.groundNormalUp = 0.55;
		this.hardGroundKeep = 0.3;
		this.dynamicFriction = 0.95;
		this.staticFriction = 1.1;
		this.groundAngularDrag = 6.0;
		this.groundSpinDragAbove = 4.0;
		this.softGroundKeep = 0.15;
		this.groundSpinKeep = 0.2;
		this.toppleAcceleration = 40.0;
		this.toppleSeconds = 1.5;
		this.wallBounce = 0.3;
		this.wallBounceMinSpeed = 2.0;
		(this.zoneCenter).y = -0.12;
		(this.zoneCenter).z = 0.03;
		this.groundDrag = 1.5;
		(this.zoneCenter).x = 0.17;
		(this.sheathEuler).x = 100.0;
		(this.sheathEuler).y = 0.0;
		this.damage = 100;
		(this.sheathPosition).y = -0.02;
		(this.sheathPosition).z = 0.012;
		this.zoneRadius = 0.16;
		(this.sheathPosition).x = 0.118;
		(this.sheathEuler).z = 0.0;
		this.zoneHintDuration = 0.05;
		this.drawAmplitude = 0.3;
		this.stowMaxReleaseSpeed = 2.5;
		this.zoneHintAmplitude = 0.4;
		this.stowDuration = 0.05;
		this.hitAmplitude = 0.85;
		this.drawDuration = 0.04;
		this.stowAmplitude = 0.3;
		this.hitDuration = 0.08;
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(pWVar1);
		if (pWVar1 != null) {
			pWVar1.maxDistance = 8.0;
			pWVar1.volume = 0.22;
			pWVar1.volumeRandom = 0.25;
			pWVar1.pitchRandom = 0.12;
			pWVar1.minDistance = 0.4;
			this.whoosh = pWVar1;
			func_0x026009b8(&this.whoosh,pWVar1);
			this.whooshSpeed = 3.2;
			this.whooshCooldown = 0.3;
			pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar1);
			if (pWVar1 != null) {
				pWVar1.maxDistance = 28.0;
				pWVar1.volume = 0.95;
				pWVar1.volumeRandom = 0.08;
				pWVar1.pitchRandom = 0.07;
				pWVar1.minDistance = 1.2;
				this.slash = pWVar1;
				func_0x026009b8(&this.slash,pWVar1);
				pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
				Wardraft_Audio_SoundSet.ctor(pWVar1);
				if (pWVar1 != null) {
					pWVar1.volume = 0.95;
					pWVar1.volumeRandom = 0.08;
					pWVar1.pitchRandom = 0.07;
					pWVar1.minDistance = 1.2;
					pWVar1.maxDistance = 28.0;
					this.stab = pWVar1;
					func_0x026009b8(&this.stab,pWVar1);
					pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
					Wardraft_Audio_SoundSet.ctor(pWVar1);
					if (pWVar1 != null) {
						pWVar1.volume = 0.28;
						pWVar1.pitch = 1.1;
						pWVar1.pitchRandom = 0.08;
						this.sheathSound = pWVar1;
						func_0x026009b8(&this.sheathSound,pWVar1);
						keys = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,4);
						UStack_60.m_Time = 0.0;
						UStack_60.m_Value = 0.0;
						UStack_60.m_InTangent = 0.0;
						UStack_60.m_OutTangent = 0.0;
						UStack_60.m_OutWeight = 0.0;
						UStack_60.m_WeightedMode = 0;
						UStack_60.m_InWeight = 0.0;
						UnityEngine_Keyframe.ctor(&UStack_60,0.0,1.0);
						if (keys != null) {
							UStack_80._20_8_ = CONCAT44(UStack_60.m_OutWeight,UStack_60.m_InWeight);
							UStack_80.m_InTangent = UStack_60.m_InTangent;
							UStack_80.m_Time = UStack_60.m_Time;
							UStack_80.m_Value = UStack_60.m_Value;
							UStack_80.m_OutTangent = UStack_60.m_OutTangent;
							UStack_80.m_WeightedMode = UStack_60.m_WeightedMode;
							if (*(int *)(keys + 0x18) != 0) {
								*(undefined8 *)(keys + 0x34) = UStack_80._20_8_;
								*(ulong *)(keys + 0x2c) = CONCAT44(UStack_60.m_WeightedMode,UStack_60.m_OutTangent);
								*(ulong *)(keys + 0x28) = CONCAT44(UStack_60.m_OutTangent,UStack_60.m_InTangent);
								*(undefined8 *)(keys + 0x20) = UStack_60._0_8_;
								UStack_a0.m_Time = 0.0;
								UStack_a0.m_Value = 0.0;
								UStack_a0.m_InTangent = 0.0;
								UStack_a0.m_OutTangent = 0.0;
								UStack_a0.m_OutWeight = 0.0;
								UStack_a0.m_WeightedMode = 0;
								UStack_a0.m_InWeight = 0.0;
								UnityEngine_Keyframe.ctor(&UStack_a0,1.0,1.0);
								UStack_c0._20_8_ = CONCAT44(UStack_a0.m_OutWeight,UStack_a0.m_InWeight);
								UStack_c0.m_WeightedMode = UStack_a0.m_WeightedMode;
								UStack_c0.m_InTangent = UStack_a0.m_InTangent;
								UStack_c0.m_OutTangent = UStack_a0.m_OutTangent;
								UStack_c0.m_Time = UStack_a0.m_Time;
								UStack_c0.m_Value = UStack_a0.m_Value;
								if (1 < *(uint *)(keys + 0x18)) {
									*(undefined8 *)(keys + 0x50) = UStack_c0._20_8_;
									*(ulong *)(keys + 0x48) = CONCAT44(UStack_a0.m_WeightedMode,UStack_a0.m_OutTangent);
									*(ulong *)(keys + 0x44) = CONCAT44(UStack_a0.m_OutTangent,UStack_a0.m_InTangent);
									*(undefined8 *)(keys + 0x3c) = UStack_a0._0_8_;
									UStack_e0.m_Time = 0.0;
									UStack_e0.m_Value = 0.0;
									UStack_e0.m_InTangent = 0.0;
									UStack_e0.m_OutTangent = 0.0;
									UStack_e0.m_OutWeight = 0.0;
									UStack_e0.m_WeightedMode = 0;
									UStack_e0.m_InWeight = 0.0;
									UnityEngine_Keyframe.ctor(&UStack_e0,3.0,0.35);
									UStack_100._20_8_ = CONCAT44(UStack_e0.m_OutWeight,UStack_e0.m_InWeight);
									UStack_100.m_WeightedMode = UStack_e0.m_WeightedMode;
									UStack_100.m_InTangent = UStack_e0.m_InTangent;
									UStack_100.m_OutTangent = UStack_e0.m_OutTangent;
									UStack_100.m_Time = UStack_e0.m_Time;
									UStack_100.m_Value = UStack_e0.m_Value;
									if (2 < *(uint *)(keys + 0x18)) {
										*(undefined8 *)(keys + 0x6c) = UStack_100._20_8_;
										*(ulong *)(keys + 100) = CONCAT44(UStack_e0.m_WeightedMode,UStack_e0.m_OutTangent);
										*(ulong *)(keys + 0x60) = CONCAT44(UStack_e0.m_OutTangent,UStack_e0.m_InTangent);
										*(undefined8 *)(keys + 0x58) = UStack_e0._0_8_;
										UStack_120.m_Time = 0.0;
										UStack_120.m_Value = 0.0;
										UStack_120.m_InTangent = 0.0;
										UStack_120.m_OutTangent = 0.0;
										UStack_120.m_OutWeight = 0.0;
										UStack_120.m_WeightedMode = 0;
										UStack_120.m_InWeight = 0.0;
										UnityEngine_Keyframe.ctor(&UStack_120,7.0,0.0);
										if (3 < *(uint *)(keys + 0x18)) {
											*(ulong *)(keys + 0x88) = CONCAT44(UStack_120.m_OutWeight,UStack_120.m_InWeight);
											*(ulong *)(keys + 0x80) = CONCAT44(UStack_120.m_WeightedMode,UStack_120.m_OutTangent);
											*(ulong *)(keys + 0x7c) = CONCAT44(UStack_120.m_OutTangent,UStack_120.m_InTangent);
											*(undefined8 *)(keys + 0x74) = UStack_120._0_8_;
											__this_00 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
											UnityEngine_AnimationCurve.ctor(__this_00,keys);
											this.soundRolloff = __this_00;
											func_0x026009b8(&this.soundRolloff,__this_00);
											this.knifeKey = "Knife";
											func_0x026009b8(&this.knifeKey);
											UnityEngine_ScriptableObject.ctor(this);
											return;
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

