// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[CreateAssetMenu(menuName = "WARDRAFT/Door Settings", fileName = "DoorSettings")]
public class DoorSettings : ScriptableObject // TypeDefIndex: 594
{
	// Fields
	[Header("Timing (s): a move always runs from fully open to fully closed or back")]
	public float bigOpenSeconds; // 0x18
	public float bigCloseSeconds; // 0x1C
	public float smallOpenSeconds; // 0x20
	public float smallCloseSeconds; // 0x24
	[Range(0, 1)]
	[Tooltip("0 = constant speed, 1 = full smoothstep. A heavy door: a slight ease in / out.")]
	public float ease; // 0x28
	[Tooltip("The door bottom must get this far (m) below the top of the player's head / body under it = instant kill.")]
	[Header("Crush (the door coming down ON a player)")]
	public float crushDepth; // 0x2C
	[Tooltip("The player must have solid ground under them (below the door's bottom edge) within this distance (m) of their lowest point (gtag arm reach) to be pressed against it. In the air / on top of the door = never crushed.")]
	public float crushGroundReach; // 0x30
	[Tooltip("Loose items: pushed out to their side once the closing door bottom is this close (m) above them.")]
	public float itemPushAhead; // 0x34
	[Tooltip("Gap (m) between a pushed-out item and the door face.")]
	public float itemPushMargin; // 0x38
	[Tooltip("How far the red cap travels in (m).")]
	[Header("Buttons (pressed by the local hand / anything held in it)")]
	public float buttonTravel; // 0x3C
	[Tooltip("Pushed in this far (m) = a press.")]
	public float pressDepth; // 0x40
	[Tooltip("The cap must come back out past this (m) before it can press again.")]
	public float releaseDepth; // 0x44
	[Tooltip("Spring back speed (m/s).")]
	public float buttonReturnSpeed; // 0x48
	[Tooltip("The bare hand's contact radius (m) (the stock gtag hand sphere is ~1.7 cm).")]
	public float handRadius; // 0x4C
	[Tooltip("A fingertip's contact radius (m) (the visible hand model's thumb / index / grip finger tips).")]
	public float fingertipRadius; // 0x50
	public float hapticAmplitude; // 0x54
	public float hapticDuration; // 0x58
	[Header("Beacon (amber, flashes while the door moves)")]
	public Color beaconOn; // 0x5C
	public Color beaconOff; // 0x6C
	public float beaconFlashHz; // 0x7C
	[Range(0.1, 0.9)]
	public float beaconDuty; // 0x80
	[Header("Sounds (3D)")]
	public SoundSet buttonClick; // 0x88
	public SoundSet motorStart; // 0x90
	[Tooltip("The bottom bar hitting the floor (real recorded heavy metal impacts, pitched down). Played ONLY when a door finishes closing; a door finishing opening makes no extra sound (the motor just stops).")]
	public SoundSet slam; // 0x98
	[Tooltip("Motor hum + chain / slat rattle, looped while the door moves.")]
	public AudioClip motorLoop; // 0xA0
	[Range(0, 1)]
	public float motorLoopVolume; // 0xA8
	public float motorLoopMaxDistance; // 0xAC
	[Tooltip("Warning beep, looped while the door moves.")]
	public AudioClip beepLoop; // 0xB0
	[Range(0, 1)]
	public float beepVolume; // 0xB8
	public float beepMaxDistance; // 0xBC
	[Tooltip("Small doors: pitch multiplier of the motor (a smaller, faster motor).")]
	public float smallMotorPitch; // 0xC0
	private static DoorSettings cached; // 0x0
	public static DoorSettings Override; // 0x8

	// Methods

	public static DoorSettings Get()
	{
		bool bVar1;
		Wardraft_Maps_DoorSettings_StaticFields *pWVar2;
		Wardraft_Maps_DoorSettings_o *pWVar3;

		pWVar3 = Wardraft_Maps_DoorSettings.Override;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar2 = (Wardraft_Maps_DoorSettings_StaticFields *) &Wardraft_Maps_DoorSettings.Override;
		}
		else {
			pWVar3 = Wardraft_Maps_DoorSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_Resources.Load<object>("DoorSettings", Method_UnityEngine_Resources_Load<DoorSettings>__);
				Wardraft_Maps_DoorSettings.cached = pWVar3;
				func_0x026009b8(Wardraft_Maps_DoorSettings_TypeInfo.static_fields,pWVar3);
			}
			pWVar3 = Wardraft_Maps_DoorSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DoorSettings>__);
				Wardraft_Maps_DoorSettings.cached = pWVar3;
				func_0x026009b8(Wardraft_Maps_DoorSettings_TypeInfo.static_fields,pWVar3);
			}
			pWVar2 = Wardraft_Maps_DoorSettings_TypeInfo.static_fields;
		}
		return pWVar2.cached;
	}

	public float Seconds(DoorSize size, bool opening)
	{
		float *pfVar1;

		if (size == 1) {
			if (opening) {
				pfVar1 = &this.smallOpenSeconds;
			}
			else {
				pfVar1 = &this.smallCloseSeconds;
			}
		}
		else if (opening) {
			pfVar1 = &this.bigOpenSeconds;
		}
		else {
			pfVar1 = &this.bigCloseSeconds;
		}
		return *pfVar1;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		MethodInfo *extraout_x1;

		this.smallOpenSeconds = 3.0;
		this.smallCloseSeconds = 3.0;
		this.bigOpenSeconds = 4.0;
		this.bigCloseSeconds = 4.0;
		this.crushGroundReach = 1.6;
		this.itemPushAhead = 0.25;
		this.ease = 0.55;
		this.crushDepth = 0.04;
		this.pressDepth = 0.007;
		this.releaseDepth = 0.003;
		this.itemPushMargin = 0.03;
		this.buttonTravel = 0.01;
		this.fingertipRadius = 0.009;
		this.hapticAmplitude = 0.45;
		this.buttonReturnSpeed = 0.08;
		this.handRadius = 0.02;
		(this.beaconOn).g = 1.45;
		(this.beaconOn).b = 0.15;
		this.hapticDuration = 0.05;
		(this.beaconOn).r = 3.2;
		(this.beaconOff).g = 0.0;
		(this.beaconOff).b = 0.0;
		*(undefined8 *)&(this.beaconOn).a = 0x3f800000;
		*(undefined8 *)&(this.beaconOff).a = 0x400ccccd3f800000;
		this.beaconDuty = 0.5;
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(pWVar1);
		if (pWVar1 != null) {
			pWVar1.maxDistance = 8.0;
			pWVar1.volume = 0.55;
			pWVar1.volumeRandom = 0.1;
			pWVar1.pitchRandom = 0.05;
			pWVar1.minDistance = 0.4;
			this.buttonClick = pWVar1;
			func_0x026009b8(&this.buttonClick,pWVar1);
			pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar1);
			if (pWVar1 != null) {
				pWVar1.maxDistance = 35.0;
				pWVar1.volume = 0.8;
				pWVar1.volumeRandom = 0.1;
				pWVar1.pitchRandom = 0.05;
				pWVar1.minDistance = 2.0;
				this.motorStart = pWVar1;
				func_0x026009b8(&this.motorStart,pWVar1);
				pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
				Wardraft_Audio_SoundSet.ctor(pWVar1);
				if (pWVar1 != null) {
					pWVar1.pitch = 0.62;
					pWVar1.pitchRandom = 0.05;
					pWVar1.volume = 1.0;
					pWVar1.volumeRandom = 0.05;
					pWVar1.minDistance = 3.0;
					pWVar1.maxDistance = 45.0;
					this.slam = pWVar1;
					func_0x026009b8(&this.slam,pWVar1);
					this.motorLoopVolume = 0.6;
					this.motorLoopMaxDistance = 32.0;
					this.beepVolume = 0.45;
					this.beepMaxDistance = 28.0;
					this.smallMotorPitch = 1.15;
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
		ThrowNullReferenceException();
	}
}

