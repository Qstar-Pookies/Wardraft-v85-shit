// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Soundboard
[CreateAssetMenu(menuName = "WARDRAFT/Soundboard Settings", fileName = "SoundboardSettings")]
public sealed class SoundboardSettings : ScriptableObject // TypeDefIndex: 191
{
	// Fields
	public string[] labels; // 0x18
	public AudioClip[] clips; // 0x20
	[Tooltip("The Arsenal item that unlocks the soundboard (the SOUNDBOARD purchase) and must be ON in the locker.")]
	public string itemId; // 0x28
	[Tooltip("Seconds between two sounds of one player (the sender waits; receivers drop anything faster).")]
	public float cooldown; // 0x30
	[Range(0, 1)]
	public float volume; // 0x34
	[Tooltip("Full volume up to this distance (m)...")]
	public float fullDistance; // 0x38
	[Tooltip("...silent from here on (m). About like proximity voice: only players near you hear it.")]
	public float maxDistance; // 0x3C
	private static SoundboardSettings cached; // 0x0

	// Methods

	public static SoundboardSettings Get()
	{
		bool bVar1;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar2;

		pWVar2 = Wardraft_Soundboard_SoundboardSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("SoundboardSettings",  Method_UnityEngine_Resources_Load<SoundboardSettings>__);
			Wardraft_Soundboard_SoundboardSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Soundboard_SoundboardSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Soundboard_SoundboardSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<SoundboardSettings>__);
			Wardraft_Soundboard_SoundboardSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Soundboard_SoundboardSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Soundboard_SoundboardSettings.cached;
	}

	public void .ctor()
	{
		System_String_array *pSVar1;
		UnityEngine_AudioClip_array *pUVar2;

		pSVar1 = func_0x02600adc(string___TypeInfo,6);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "BOOM";
				func_0x026009b8(pSVar1.m_Items);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = "BASS";
					func_0x026009b8(pSVar1.m_Items + 1);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = "FAHH";
						func_0x026009b8(pSVar1.m_Items + 2);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3] = "OMG";
							func_0x026009b8(pSVar1.m_Items + 3);
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4] = "BRUH";
								func_0x026009b8(pSVar1.m_Items + 4);
								if (5 < (uint)pSVar1.Length) {
									pSVar1[5] = "FART";
									func_0x026009b8();
									this.labels = pSVar1;
									func_0x026009b8(&this.labels,pSVar1);
									pUVar2 =  func_0x02600adc(UnityEngine_AudioClip___TypeInfo,6);
									this.clips = pUVar2;
									func_0x026009b8();
									this.itemId = "soundboard";
									func_0x026009b8();
									this.fullDistance = 3.0;
									this.maxDistance = 30.0;
									this.cooldown = 2.0;
									this.volume = 0.55;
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

