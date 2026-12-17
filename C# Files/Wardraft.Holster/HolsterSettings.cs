// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Holster
[CreateAssetMenu(menuName = "WARDRAFT/Holster Settings", fileName = "HolsterSettings")]
public class HolsterSettings : ScriptableObject // TypeDefIndex: 702
{
	// Fields
	[Header("Back slots: hand zones (grip press = draw, release = stow)")]
	[Tooltip("Zones are measured from the HEAD CENTRE (this point in the headset's own frame: a bit below and behind the eyes) along the torso's yaw (x right, y up, z forward). Looking up / down / tilting the head doesn't move them.")]
	public Vector3 headCenterOffset; // 0x18
	[Tooltip("The hand must be at least this far BEHIND the head centre (m). Hands in front of you / at your sides never count.")]
	public float slotZoneBehind; // 0x24
	[Tooltip("...and no further back than this (m, sanity limit).")]
	public float slotZoneMaxBack; // 0x28
	[Tooltip("The hand must be higher than this far BELOW the head centre (m) = above chest height. Hands down low never count.")]
	public float slotZoneBelow; // 0x2C
	[Tooltip("...and no higher than this above the head centre (m).")]
	public float slotZoneAbove; // 0x30
	[Tooltip("Right of the head centre line = right slot, left = left slot, up to this far out (m).")]
	public float slotZoneSideMax; // 0x34
	[Tooltip("Within this distance of the centre line (m) the hand may use the OTHER slot when its own side can't (stow: own side full + other free; draw: own side empty + other full).")]
	public float slotZoneCenterBand; // 0x38
	[Tooltip("Let go faster than this (m/s, hand speed relative to your head, so moving / swinging doesn't count) = a normal throw, never a stow. Lets you throw a gun over your shoulder.")]
	public float stowMaxReleaseSpeed; // 0x3C
	[Tooltip("Body z of the back surface the guns lie against (the torso's back is at ~ -0.107).")]
	[Header("Back slots: how guns hang (visual only)")]
	public float backSurfaceZ; // 0x40
	[Tooltip("Slung rifles: tilt from vertical (degrees), muzzle up over that slot's shoulder.")]
	public float longGunTilt; // 0x44
	[Tooltip("Slung rifles: centre of the gun (x = distance from the spine toward its side, y = height).")]
	public Vector2 longGunCenter; // 0x48
	[Tooltip("Pistols: tilt from vertical (degrees), muzzle down toward the spine, grip up behind the shoulder.")]
	public float pistolTilt; // 0x50
	public Vector2 pistolCenter; // 0x54
	[Tooltip("Auto stow style: guns at least this long (m) are slung like rifles.")]
	public float longGunMinLength; // 0x5C
	[Tooltip("Gap between two guns that would overlap on the back (the right slot's gun lies on top of the left one).")]
	public float layerGap; // 0x60
	[Header("Ammo pouch")]
	[Tooltip("Which hip the pouch is on (a settings-menu option later).")]
	public PouchSide pouchSide; // 0x64
	[Tooltip("Default pouch rule. A game mode can override it at runtime (AmmoPouch.ModeOverride).")]
	public PouchMode pouchMode; // 0x68
	[Tooltip("Limited mode: mags / shells per life (refilled on respawn). Putting a FULL one back returns it.")]
	public int limitedCount; // 0x6C
	[Tooltip("Centre of the pouch hand zone, LEFT hip (mirrored for the right). Low and a bit forward: where a real hip is (the legless model's torso ends higher than a real body).")]
	public Vector3 pouchZoneCenter; // 0x70
	public float pouchZoneRadius; // 0x7C
	[Tooltip("The pouch GRAB zone is a box on the pouch side, measured from the HEADSET (eyes) along its yaw (smoothed), NOT along the model's torso (that lags the head up to 55°). Your real hips can face another way than your head (bladed stance, looking around): the box is wide enough front-to-back to catch the hand at your real hip for about ±45° of head-vs-hips twist. Sideways from the centre line toward the pouch side (m): min / max.")]
	[Header("Ammo pouch: grab zone (2026-11-05)")]
	public Vector2 pouchBoxSide; // 0x80
	[Tooltip("Height below the eyes (m, negative = lower): min / max. The top stays below the back-slot zones (they start 0.30 m under the head centre).")]
	public Vector2 pouchBoxHeight; // 0x88
	[Tooltip("Front / back from the eyes (m, + = forward): min / max. Front edge = about the hip's front edge (never in front of the chest); back edge well behind the hip.")]
	public Vector2 pouchBoxForward; // 0x90
	[Tooltip("How fast the box turns after the head's yaw (1/s, exponential; high = follows closely, low = calmer).")]
	public float pouchYawFollow; // 0x98
	[Tooltip("The box never lags the head's yaw by more than this (degrees).")]
	public float pouchYawMaxLag; // 0x9C
	[Tooltip("Where a hand 'in the pouch' is (head-yaw frame, pouch side = +x): tests, the zone gizmo, the 2-client agent.")]
	public Vector3 pouchBoxCenter; // 0xA0
	[Tooltip("The visible pouch on the model (LEFT side, mirrored for the right): centre + size.")]
	public Vector3 pouchVisualCenter; // 0xAC
	public Vector3 pouchVisualSize; // 0xB8
	public Material pouchMaterial; // 0xC8
	[Tooltip("(playermodel_1121) The modelled pouch (its own frame: origin = Pouch Visual Center, LEFT side; mirrored for the right). Null = the old two boxes. Visual only: the grab zone is the box above.")]
	public Mesh pouchMesh; // 0xD0
	[Tooltip("(playermodel_1121) The belt round the hoodie hem that carries the pouch + the sheath strap (model root space, sheath strap on the RIGHT hip; mirrored when the pouch is on the right). Visual only.")]
	public Mesh beltMesh; // 0xD8
	[Tooltip("(playermodel_1121) The hand-painted matte gear material (belt, pouch, sheath).")]
	public Material gearMaterial; // 0xE0
	[Header("Ammo pouch: anti-spam (unlimited ammo must never lag the room)")]
	[Tooltip("A pouch mag / shell lying loose in the world vanishes after this many seconds.")]
	public float looseLifetime; // 0xE8
	[Tooltip("At most this many of YOUR pouch mags / shells lie loose at once (the oldest vanishes first).")]
	public int maxLoose; // 0xEC
	[Tooltip("Back slots: a CLEAR buzz when a hand enters a slot zone where letting go / gripping would stow / draw (gun in hand + free slot, or empty hand + gun on that slot). Nothing otherwise.")]
	[Header("Haptics")]
	public float slotHintAmplitude; // 0xF0
	public float slotHintDuration; // 0xF4
	[Tooltip("Ammo pouch: very subtle tick when a hand enters the pouch zone where the grip would do something.")]
	public float zoneTickAmplitude; // 0xF8
	public float zoneTickDuration; // 0xFC
	public float stowAmplitude; // 0x100
	public float stowDuration; // 0x104
	public float drawAmplitude; // 0x108
	public float drawDuration; // 0x10C
	[Tooltip("Stow: gear / cloth rustle...")]
	[Header("Sounds (3D, quiet: nearby players can just hear them; CC0 Kenney RPG Audio, see CREDITS.md)")]
	public SoundSet stowSound; // 0x110
	[Tooltip("...+ a soft sling / strap layer.")]
	public SoundSet stowLayer; // 0x118
	[Tooltip("Draw: a slightly different rustle...")]
	public SoundSet drawSound; // 0x120
	public SoundSet drawLayer; // 0x128
	[Tooltip("Ammo pouch: pouch flap / leather...")]
	public SoundSet pouchSound; // 0x130
	[Tooltip("...+ a small mag rattle.")]
	public SoundSet pouchLayer; // 0x138
	[Tooltip("Ammo pouch PUT-BACK: a mag / shell sliding into the pouch (CC0 Freesound, cut by cut_knife_pouch.py)... Volumes matched to the take-out sound (measured loudness).")]
	public SoundSet putBackSound; // 0x140
	[Tooltip("...+ the flap closing (a short velcro press).")]
	public SoundSet putBackLayer; // 0x148
	[Tooltip("Where stow / draw sounds play: this point in the body frame (RIGHT shoulder, mirrored for the left).")]
	public Vector3 shoulderSoundPoint; // 0x150
	[Tooltip("Distance curve (X = metres, Y = volume) for all holster / pouch sounds.")]
	public AnimationCurve soundRolloff; // 0x160
	private static HolsterSettings cached; // 0x0

	// Methods

	public static HolsterSettings Get()
	{
		bool bVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		pWVar2 = Wardraft_Holster_HolsterSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("HolsterSettings", Method_UnityEngine_Resources_Load<HolsterSettings>__);
			Wardraft_Holster_HolsterSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Holster_HolsterSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Holster_HolsterSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<HolsterSettings>__);
				Wardraft_Holster_HolsterSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Holster_HolsterSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Holster_HolsterSettings.cached;
	}

	public static Vector3 Mirror(Vector3 v)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.z = v.z;
		UVar1.y = v.y;
		UVar1.x = -v.x;
		return UVar1;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Keyframe_o UStack_110;
		UnityEngine_Keyframe_o UStack_f0;
		UnityEngine_Keyframe_o UStack_d0;
		UnityEngine_Keyframe_o UStack_b0;
		UnityEngine_Keyframe_o UStack_90;
		UnityEngine_Keyframe_o UStack_70;
		UnityEngine_Keyframe_o UStack_50;

		*(undefined8 *)&(this.headCenterOffset).z = 0x3d4ccccdbda3d70a;
		(this.headCenterOffset).x = 0.0;
		(this.headCenterOffset).y = -0.02;
		this.pistolTilt = 25.0;
		this.slotZoneAbove = 0.45;
		this.slotZoneSideMax = 0.45;
		this.slotZoneMaxBack = 0.65;
		this.slotZoneBelow = 0.3;
		this.backSurfaceZ = -0.122;
		this.longGunTilt = 22.0;
		this.slotZoneCenterBand = 0.1;
		this.stowMaxReleaseSpeed = 2.5;
		this.limitedCount = 4;
		(this.longGunCenter).x = 0.03;
		(this.longGunCenter).y = 0.1;
		(this.pistolCenter).x = 0.075;
		(this.pistolCenter).y = 0.19;
		this.longGunMinLength = 0.42;
		this.layerGap = 0.004;
		*(undefined8 *)&(this.pouchZoneCenter).z = 0x3e3851ec3cf5c28f;
		(this.pouchZoneCenter).x = -0.17;
		(this.pouchZoneCenter).y = -0.12;
		(this.pouchBoxHeight).x = -1.0;
		(this.pouchBoxHeight).y = -0.32;
		(this.pouchBoxSide).x = 0.08;
		(this.pouchBoxSide).y = 0.85;
		(this.pouchBoxCenter).x = 0.24;
		(this.pouchBoxCenter).y = -0.58;
		this.pouchYawFollow = 10.0;
		this.pouchYawMaxLag = 20.0;
		(this.pouchVisualSize).z = 0.085;
		(this.pouchVisualCenter).y = 0.03;
		(this.pouchVisualCenter).z = 0.025;
		*(undefined8 *)&(this.pouchBoxCenter).z = 0xbde56042bc23d70a;
		(this.pouchVisualSize).x = 0.045;
		(this.pouchVisualSize).y = 0.085;
		(this.pouchBoxForward).x = -0.42;
		(this.pouchBoxForward).y = 0.1;
		this.looseLifetime = 15.0;
		this.maxLoose = 6;
		this.zoneTickAmplitude = 0.08;
		this.zoneTickDuration = 0.012;
		this.slotHintAmplitude = 0.5;
		this.slotHintDuration = 0.06;
		this.drawAmplitude = 0.3;
		this.drawDuration = 0.04;
		this.stowAmplitude = 0.35;
		this.stowDuration = 0.05;
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(pWVar1);
		if (pWVar1 != null) {
			pWVar1.volume = 0.32;
			pWVar1.pitch = 0.95;
			pWVar1.pitchRandom = 0.08;
			this.stowSound = pWVar1;
			func_0x026009b8(&this.stowSound,pWVar1);
			pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar1);
			if (pWVar1 != null) {
				pWVar1.volume = 0.18;
				pWVar1.pitch = 0.9;
				pWVar1.pitchRandom = 0.1;
				this.stowLayer = pWVar1;
				func_0x026009b8(&this.stowLayer,pWVar1);
				pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
				Wardraft_Audio_SoundSet.ctor(pWVar1);
				if (pWVar1 != null) {
					pWVar1.volume = 0.3;
					pWVar1.pitch = 1.08;
					pWVar1.pitchRandom = 0.08;
					this.drawSound = pWVar1;
					func_0x026009b8(&this.drawSound,pWVar1);
					pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
					Wardraft_Audio_SoundSet.ctor(pWVar1);
					if (pWVar1 != null) {
						pWVar1.volume = 0.16;
						pWVar1.pitch = 1.12;
						pWVar1.pitchRandom = 0.1;
						this.drawLayer = pWVar1;
						func_0x026009b8(&this.drawLayer,pWVar1);
						pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
						Wardraft_Audio_SoundSet.ctor(pWVar1);
						if (pWVar1 != null) {
							pWVar1.volume = 0.28;
							pWVar1.pitch = 1.0;
							pWVar1.pitchRandom = 0.08;
							this.pouchSound = pWVar1;
							func_0x026009b8(&this.pouchSound,pWVar1);
							pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
							Wardraft_Audio_SoundSet.ctor(pWVar1);
							if (pWVar1 != null) {
								pWVar1.volume = 0.12;
								pWVar1.pitch = 1.1;
								pWVar1.pitchRandom = 0.12;
								this.pouchLayer = pWVar1;
								func_0x026009b8(&this.pouchLayer,pWVar1);
								pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
								Wardraft_Audio_SoundSet.ctor(pWVar1);
								if (pWVar1 != null) {
									pWVar1.pitch = 1.0;
									pWVar1.pitchRandom = 0.08;
									pWVar1.volume = 0.295;
									this.putBackSound = pWVar1;
									func_0x026009b8(&this.putBackSound,pWVar1);
									pWVar1 =  func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
									Wardraft_Audio_SoundSet.ctor(pWVar1);
									if (pWVar1 != null) {
										pWVar1.volume = 0.1;
										pWVar1.pitch = 1.0;
										pWVar1.pitchRandom = 0.1;
										this.putBackLayer = pWVar1;
										func_0x026009b8(&this.putBackLayer,pWVar1);
										(this.shoulderSoundPoint).z = -0.1;
										(this.shoulderSoundPoint).x = 0.14;
										(this.shoulderSoundPoint).y = 0.3;
										keys =  func_0x02600adc(UnityEngine_Keyframe___TypeInfo,4);
										UStack_50.m_Time = 0.0;
										UStack_50.m_Value = 0.0;
										UStack_50.m_InTangent = 0.0;
										UStack_50.m_OutTangent = 0.0;
										UStack_50.m_OutWeight = 0.0;
										UStack_50.m_WeightedMode = 0;
										UStack_50.m_InWeight = 0.0;
										UnityEngine_Keyframe.ctor(&UStack_50,0.0,1.0);
										if (keys != null) {
											UStack_70._20_8_ = CONCAT44(UStack_50.m_OutWeight,UStack_50.m_InWeight);
											UStack_70.m_InTangent = UStack_50.m_InTangent;
											UStack_70.m_Time = UStack_50.m_Time;
											UStack_70.m_Value = UStack_50.m_Value;
											UStack_70.m_OutTangent = UStack_50.m_OutTangent;
											UStack_70.m_WeightedMode = UStack_50.m_WeightedMode;
											if (*(int *)(keys + 0x18) != 0) {
												*(undefined8 *)(keys + 0x34) = UStack_70._20_8_;
												*(ulong *)(keys + 0x2c) = CONCAT44(UStack_50.m_WeightedMode,UStack_50.m_OutTangent);
												*(ulong *)(keys + 0x28) = CONCAT44(UStack_50.m_OutTangent,UStack_50.m_InTangent);
												*(undefined8 *)(keys + 0x20) = UStack_50._0_8_;
												UStack_90.m_Time = 0.0;
												UStack_90.m_Value = 0.0;
												UStack_90.m_InTangent = 0.0;
												UStack_90.m_OutTangent = 0.0;
												UStack_90.m_OutWeight = 0.0;
												UStack_90.m_WeightedMode = 0;
												UStack_90.m_InWeight = 0.0;
												UnityEngine_Keyframe.ctor(&UStack_90,1.0,1.0);
												UStack_b0._20_8_ = CONCAT44(UStack_90.m_OutWeight,UStack_90.m_InWeight);
												UStack_b0.m_WeightedMode = UStack_90.m_WeightedMode;
												UStack_b0.m_InTangent = UStack_90.m_InTangent;
												UStack_b0.m_OutTangent = UStack_90.m_OutTangent;
												UStack_b0.m_Time = UStack_90.m_Time;
												UStack_b0.m_Value = UStack_90.m_Value;
												if (1 < *(uint *)(keys + 0x18)) {
													*(undefined8 *)(keys + 0x50) = UStack_b0._20_8_;
													*(ulong *)(keys + 0x48) = CONCAT44(UStack_90.m_WeightedMode,UStack_90.m_OutTangent);
													*(ulong *)(keys + 0x44) = CONCAT44(UStack_90.m_OutTangent,UStack_90.m_InTangent);
													*(undefined8 *)(keys + 0x3c) = UStack_90._0_8_;
													UStack_d0.m_Time = 0.0;
													UStack_d0.m_Value = 0.0;
													UStack_d0.m_InTangent = 0.0;
													UStack_d0.m_OutTangent = 0.0;
													UStack_d0.m_OutWeight = 0.0;
													UStack_d0.m_WeightedMode = 0;
													UStack_d0.m_InWeight = 0.0;
													UnityEngine_Keyframe.ctor(&UStack_d0,3.0,0.35);
													UStack_f0._20_8_ = CONCAT44(UStack_d0.m_OutWeight,UStack_d0.m_InWeight);
													UStack_f0.m_WeightedMode = UStack_d0.m_WeightedMode;
													UStack_f0.m_InTangent = UStack_d0.m_InTangent;
													UStack_f0.m_OutTangent = UStack_d0.m_OutTangent;
													UStack_f0.m_Time = UStack_d0.m_Time;
													UStack_f0.m_Value = UStack_d0.m_Value;
													if (2 < *(uint *)(keys + 0x18)) {
														*(undefined8 *)(keys + 0x6c) = UStack_f0._20_8_;
														*(ulong *)(keys + 100) = CONCAT44(UStack_d0.m_WeightedMode,UStack_d0.m_OutTangent);
														*(ulong *)(keys + 0x60) = CONCAT44(UStack_d0.m_OutTangent,UStack_d0.m_InTangent);
														*(undefined8 *)(keys + 0x58) = UStack_d0._0_8_;
														UStack_110.m_Time = 0.0;
														UStack_110.m_Value = 0.0;
														UStack_110.m_InTangent = 0.0;
														UStack_110.m_OutTangent = 0.0;
														UStack_110.m_OutWeight = 0.0;
														UStack_110.m_WeightedMode = 0;
														UStack_110.m_InWeight = 0.0;
														UnityEngine_Keyframe.ctor(&UStack_110,7.0,0.0);
														if (3 < *(uint *)(keys + 0x18)) {
															*(ulong *)(keys + 0x88) = CONCAT44(UStack_110.m_OutWeight,UStack_110.m_InWeight);
															*(ulong *)(keys + 0x80) = CONCAT44(UStack_110.m_WeightedMode,UStack_110.m_OutTangent);
															*(ulong *)(keys + 0x7c) = CONCAT44(UStack_110.m_OutTangent,UStack_110.m_InTangent);
															*(undefined8 *)(keys + 0x74) = UStack_110._0_8_;
															__this_00 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
															UnityEngine_AnimationCurve.ctor(__this_00,keys);
															this.soundRolloff = __this_00;
															func_0x026009b8(&this.soundRolloff,__this_00);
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
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

