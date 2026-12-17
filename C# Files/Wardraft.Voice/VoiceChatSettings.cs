// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
[CreateAssetMenu(menuName = "WARDRAFT/Voice Chat Settings", fileName = "VoiceChatSettings")]
public class VoiceChatSettings : ScriptableObject // TypeDefIndex: 180
{
	// Fields
	[Header("Your microphone (sent to others)")]
	[Range(1, 6)]
	[Tooltip("Boost of your voice before it's sent. 1 = raw mic. Loud peaks are softly limited, never clipped.")]
	public float micGain; // 0x18
	[Tooltip("Above this level (0..1) the soft limiter starts rounding off peaks.")]
	[Range(0.3, 0.95)]
	public float limiterThreshold; // 0x1C
	[Range(0, 1)]
	[Tooltip("Base volume of other players' voices (0..1).")]
	[Header("Other players' voices (proximity)")]
	public float speakerVolume; // 0x20
	[Tooltip("Distance (m) → volume. Full and easy to understand up close, fading with distance, silent past the last key.")]
	public AnimationCurve distanceRolloff; // 0x28
	[Range(0, 1)]
	[Tooltip("0 = fully 3D (you hear where they are), 1 = flat in your head. Keep it low.")]
	public float flatten; // 0x30
	private static VoiceChatSettings cached; // 0x0
	[CompilerGenerated]
	private int <Revision>k__BackingField; // 0x34

	// Properties
	public int Revision { get; set; }

	// Methods

	public static VoiceChatSettings Get()
	{
		bool bVar1;
		Wardraft_Voice_VoiceChatSettings_o *pWVar2;

		pWVar2 = Wardraft_Voice_VoiceChatSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("VoiceChatSettings", Method_UnityEngine_Resources_Load<VoiceChatSettings>__);
			Wardraft_Voice_VoiceChatSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Voice_VoiceChatSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Voice_VoiceChatSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<VoiceChatSettings>__);
				Wardraft_Voice_VoiceChatSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Voice_VoiceChatSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Voice_VoiceChatSettings.cached;
	}

	[CompilerGenerated]
	public int get_Revision()
	{
		return this._Revision_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Revision(int value)
	{
		this._Revision_k__BackingField = value;
		return;
	}

	private void OnValidate()
	{
		int length;
		System_Collections_Generic_Dictionary_AnimationCurve__ValueTuple_float__AnimationCurve___o *pSVar1;
		System_Array_o *array;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		this._Revision_k__BackingField = this._Revision_k__BackingField + 1;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
		}
		pSVar1 = Wardraft_Audio_AudioMix.normalizedCache;
		if (pSVar1 != null) {
			length = *(int *)(pSVar1 + 0x20);
			if (0 < length) {
				array = *(System_Array_o **)(pSVar1 + 0x10);
				if (array == null) {
					ThrowNullReferenceException(0, Method_System_Collections_Generic_Dictionary<AnimationCurve,_ValueTuple<float,_AnimationCurve>>_Clear__);
				}
				System_Array.Clear(array,0,*(int *)(array + 0x18));
				*(undefined8 *)(pSVar1 + 0x20) = 0xffffffff00000000;
				*(undefined4 *)(pSVar1 + 0x28) = 0;
				System_Array.Clear(*(System_Array_o **)(pSVar1 + 0x18),0,length);
			}
			*(int *)(pSVar1 + 0x2c) = *(int *)(pSVar1 + 0x2c) + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		uint uVar1;
		UnityEngine_Vector2_array *points;
		UnityEngine_AnimationCurve_o *pUVar2;

		this.speakerVolume = 1.0;
		this.micGain = 2.5;
		this.limiterThreshold = 0.6;
		points = func_0x02600adc(UnityEngine_Vector2___TypeInfo,7);
		if (points != null) {
			uVar1 = (uint)points.Length;
			if (uVar1 != 0) {
				points[0].x = 0.0;
				points[0].y = 1.0;
				if (uVar1 != 1) {
					points[1].x = 2.5;
					points[1].y = 1.0;
					if (2 < uVar1) {
						points[2].x = 6.0;
						points[2].y = 0.75;
						if (uVar1 != 3) {
							points[3].x = 12.0;
							points[3].y = 0.42;
							if (4 < uVar1) {
								points[4].x = 20.0;
								points[4].y = 0.18;
								if (uVar1 != 5) {
									points[5].x = 28.0;
									points[5].y = 0.06;
									if (6 < uVar1) {
										points[6].x = 35.0;
										points[6].y = 0.0;
										if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar2 = Wardraft_Audio_AudioMix.Curve(points);
										this.distanceRolloff = pUVar2;
										func_0x026009b8();
										this.flatten = 0.1;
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

