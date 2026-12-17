// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
[CreateAssetMenu(menuName = "WARDRAFT/Lobby Music Settings")]
public sealed class LobbyMusicSettings : ScriptableObject // TypeDefIndex: 1923
{
	// Fields
	public AudioClip clip; // 0x18
	[Tooltip("Source volume at 100 % on the tablet's MUSIC slider (the slider defaults to 25 %). The track is mastered loud (RMS -15 dBFS): 0.55 x 25 % = about -32 dBFS RMS, a quiet bed under voice / UI / guns.")]
	[Range(0, 1)]
	public float baseVolume; // 0x20
	public float fadeOutSeconds; // 0x24
	public float fadeInSeconds; // 0x28
	private static LobbyMusicSettings cached; // 0x0

	// Methods

	public static LobbyMusicSettings Get()
	{
		bool bVar1;
		Wardraft_Audio_LobbyMusicSettings_o *pWVar2;

		pWVar2 = Wardraft_Audio_LobbyMusicSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("LobbyMusicSettings",  Method_UnityEngine_Resources_Load<LobbyMusicSettings>__);
			Wardraft_Audio_LobbyMusicSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Audio_LobbyMusicSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Audio_LobbyMusicSettings.cached;
	}

	public void .ctor()
	{
		this.fadeInSeconds = 3.0;
		this.baseVolume = 0.55;
		this.fadeOutSeconds = 2.0;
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

