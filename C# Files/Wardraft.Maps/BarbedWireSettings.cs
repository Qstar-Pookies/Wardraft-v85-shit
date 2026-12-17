// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[CreateAssetMenu(menuName = "WARDRAFT/Barbed Wire Settings", fileName = "BarbedWireSettings")]
public class BarbedWireSettings : ScriptableObject // TypeDefIndex: 564
{
	// Fields
	[Tooltip("Damage per tick while a hand or the head touches the wire.")]
	public int damage; // 0x18
	[Tooltip("Seconds between ticks.")]
	public float interval; // 0x1C
	[Tooltip("Hand contact sphere radius (m) around the locomotion hand (its collision sphere is 5 cm).")]
	public float handRadius; // 0x20
	[Tooltip("The cut (flesh) part of the sound.")]
	public SoundSet cut; // 0x28
	[Tooltip("The wire scrape / rattle part of the sound.")]
	public SoundSet scrape; // 0x30
	private static BarbedWireSettings cached; // 0x0

	// Methods

	public static BarbedWireSettings Get()
	{
		bool bVar1;
		Wardraft_Maps_BarbedWireSettings_o *pWVar2;

		pWVar2 = Wardraft_Maps_BarbedWireSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("BarbedWireSettings",  Method_UnityEngine_Resources_Load<BarbedWireSettings>__);
			Wardraft_Maps_BarbedWireSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Maps_BarbedWireSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Maps_BarbedWireSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<BarbedWireSettings>__);
			Wardraft_Maps_BarbedWireSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Maps_BarbedWireSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Maps_BarbedWireSettings.cached;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		MethodInfo *extraout_x1;

		this.damage = 10;
		this.interval = 0.5;
		this.handRadius = 0.06;
		pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(pWVar1);
		if (pWVar1 != null) {
			pWVar1.volume = 0.5;
			pWVar1.minDistance = 0.8;
			pWVar1.maxDistance = 18.0;
			pWVar1.pitch = 1.12;
			pWVar1.pitchRandom = 0.1;
			this.cut = pWVar1;
			func_0x026009b8(&this.cut,pWVar1);
			pWVar1 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar1);
			if (pWVar1 != null) {
				pWVar1.volume = 0.35;
				pWVar1.minDistance = 0.8;
				pWVar1.maxDistance = 18.0;
				pWVar1.pitch = 1.35;
				pWVar1.pitchRandom = 0.12;
				this.scrape = pWVar1;
				func_0x026009b8(&this.scrape,pWVar1);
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
		ThrowNullReferenceException();
	}
}

