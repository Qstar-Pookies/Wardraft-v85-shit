// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GunAudio.<>c // TypeDefIndex: 105
{
	// Fields
	public static readonly GunAudio.<>c <>9; // 0x0
	public static Predicate<AudioSource> <>9__19_0; // 0x8
	public static Predicate<float> <>9__22_0; // 0x10
	public static Predicate<float> <>9__24_0; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_GunAudio___c_o *this;
		Wardraft_Weapons_GunAudio___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Weapons_GunAudio_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Weapons_GunAudio_<>c.__9 = this;
		pWVar4 = Wardraft_Weapons_GunAudio_<>c_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal bool <get_ActiveShots>b__19_0(AudioSource a)
	{
		bool bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(a,null);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			bVar1 = UnityEngine_AudioSource.get_isPlaying(a);
			bVar1 = !bVar1;
		}
		return bVar1;
	}

	internal bool <get_ActiveEnvTails>b__22_0(float e)
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		return e <= fVar1;
	}

	internal bool <get_ActiveDistant>b__24_0(float e)
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		return e <= fVar1;
	}
}

// Namespace: Wardraft.Weapons
public class GunAudio : MonoBehaviour // TypeDefIndex: 106
{
	// Fields
	[SerializeField]
	[Tooltip("How many shots can ring out at once.")]
	private int shotVoices; // 0x20
	private AudioSource[] shotSources; // 0x28
	private AudioSource mechanicalSource; // 0x30
	private AudioSource tailSource; // 0x38
	private AudioSource remoteMechanicalSource; // 0x40
	private AudioSource[] envSources; // 0x48
	private AudioSource[] distantSources; // 0x50
	private int nextEnv; // 0x58
	private int nextDistant; // 0x5C
	private int nextVoice; // 0x60
	public const int MaxShotVoicesPerGun = 4;
	public const int MaxShotVoices = 10;
	public const int MaxEnvTails = 4;
	public const int MaxDistant = 3;
	private static readonly List<float> envEnds; // 0x0
	private static readonly List<float> distantEnds; // 0x8
	private static readonly List<AudioSource> activeShots; // 0x10
	[CompilerGenerated]
	private bool <LastShotIndoors>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <LastDistantMix>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <LastListenerDistance>k__BackingField; // 0x6C
	private int lastShotClip; // 0x70
	private int lastClickClip; // 0x74
	private GunData configuredFor; // 0x78
	private Grabbable grabbable; // 0x80
	private static readonly Dictionary<int, AnimationCurve> suppressedCurves; // 0x18
	private float nextSleepCheck; // 0x88
	private float mechanicalBusyUntil; // 0x8C
	private float remoteMechanicalBusyUntil; // 0x90

	// Properties
	public static int ActiveShots { get; }
	public static int ActiveEnvTails { get; }
	public static int ActiveDistant { get; }
	public bool LastShotIndoors { get; set; }
	public float LastDistantMix { get; set; }
	public float LastListenerDistance { get; set; }

	// Methods

	private static void ClaimShotVoice(AudioSource s)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_AudioSource_o **ppUVar6;
		UnityEngine_Object_o *x;
		UnityEngine_AudioSource_o *this;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_AudioSource__o *pSVar7;
		UnityEngine_AudioSource_array *pUVar8;
		int iVar9;

		if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo,method);
		}
		pSVar7 = Wardraft_Weapons_GunAudio.activeShots;
		if (pSVar7 == null) {
		LAB_027c5388:
			ThrowNullReferenceException();
		}
		iVar9 = pSVar7._size;
		if (-1 < iVar9 + -1) {
			iVar9 = iVar9 + -2;
			do {
				if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Weapons_GunAudio.activeShots;
				if (pSVar7 == null) goto LAB_027c5388;
				x =  System_Collections_Generic_List<object>.get_Item(pSVar7,iVar9 + 1,  Method_System_Collections_Generic_List<AudioSource>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Equality(x,null);
				if (bVar5) {
		LAB_027c5248:
					if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Weapons_GunAudio.activeShots;
					if (pSVar7 == null) goto LAB_027c5388;
					System_Collections_Generic_List<object>.RemoveAt(pSVar7,iVar9 + 1,  Method_System_Collections_Generic_List<AudioSource>_RemoveAt__);
				}
				else {
					if (x == null) goto LAB_027c5388;
					bVar5 = UnityEngine_AudioSource.get_isPlaying(x);
					if (!bVar5) goto LAB_027c5248;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(x,s);
					if (bVar5) goto LAB_027c5248;
				}
				if (iVar9 < 0) break;
				iVar9 = iVar9 + -1;
			} while( true );
		}
		do {
			if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo);
			}
			pSVar7 = Wardraft_Weapons_GunAudio.activeShots;
			if (pSVar7 == null) goto LAB_027c5388;
			iVar9 = pSVar7._size;
			if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo);
				pSVar7 = Wardraft_Weapons_GunAudio.activeShots;
				if (pSVar7 == null) goto LAB_027c5388;
			}
			pMVar4 = Method_System_Collections_Generic_List<AudioSource>_Add__;
			if (iVar9 < 10) {
				pUVar8 = pSVar7._items;
				pSVar7._version = pSVar7._version + 1;
				if (pUVar8 != null) {
					uVar2 = pSVar7._size;
					if (uVar2 < (uint)pUVar8.Length) {
						pSVar7._size = uVar2 + 1;
						ppUVar6 = pUVar8.m_Items + (int)uVar2;
						*ppUVar6 = s;
					}
					else {
						uVar2 = pSVar7._size;
						FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pUVar8 = pSVar7._items;
						pSVar7._size = uVar2 + 1;
						ppUVar6 = pUVar8.m_Items + (int)uVar2;
						*ppUVar6 = s;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
				goto LAB_027c5388;
			}
			this =  System_Collections_Generic_List<object>.get_Item(pSVar7,0,  Method_System_Collections_Generic_List<AudioSource>_get_Item__);
			if (this == null) goto LAB_027c5388;
			UnityEngine_AudioSource.Stop(this);
			pSVar7 = Wardraft_Weapons_GunAudio.activeShots;
			if (pSVar7 == null) goto LAB_027c5388;
			System_Collections_Generic_List<object>.RemoveAt(pSVar7,0, Method_System_Collections_Generic_List<AudioSource>_RemoveAt__);
		} while( true );
	}

	public static int get_ActiveShots()
	{
		System_Predicate_AudioSource__o **ppSVar1;
		System_Collections_Generic_List_AudioSource__o *pSVar2;
		System_Predicate_object__o *this;
		Wardraft_Weapons_GunAudio___c_o *object;

		if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo);
		}
		pSVar2 = Wardraft_Weapons_GunAudio.activeShots;
		if ((Wardraft_Weapons_GunAudio_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Weapons_GunAudio_<>c.__9__19_0;
		if (this == null) {
			if ((Wardraft_Weapons_GunAudio_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Weapons_GunAudio_<>c.__9;
			this = func_0x02600c80(System_Predicate<AudioSource>_TypeInfo);
			System_Predicate<object>.ctor(this,object, (longlong)Method_Wardraft_Weapons_GunAudio_<>c_<get_ActiveShots>b__19_0__, 0x0);
			ppSVar1 = &Wardraft_Weapons_GunAudio_<>c.__9__19_0;
			*ppSVar1 = this;
			func_0x026009b8(ppSVar1,this);
		}
		if (pSVar2 != null) {
			System_Collections_Generic_List<object>.RemoveAll(pSVar2,this, Method_System_Collections_Generic_List<AudioSource>_RemoveAll__);
			if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Weapons_GunAudio.activeShots;
			if (pSVar2 != null) {
				return pSVar2._size;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Reserve(List<float> ends, int cap, float length)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		uint uVar3;
		System_Single_array *pSVar4;
		int index;
		float fVar5;
		float fVar6;

		fVar5 = UnityEngine_Time.get_unscaledTime();
		if (ends != null) {
			uVar3 = ends._size;
			index = uVar3 - 1;
			if (-1 < index) {
				do {
					fVar6 = System_Collections_Generic_List<float>.get_Item(ends,index,  Method_System_Collections_Generic_List<float>_get_Item__);
					if (fVar6 <= fVar5) {
						System_Collections_Generic_List<float>.RemoveAt(ends,index, Method_System_Collections_Generic_List<float>_RemoveAt__);
					}
					index = index + -1;
				} while (-1 < index);
				uVar3 = ends._size;
			}
			pMVar1 = Method_System_Collections_Generic_List<float>_Add__;
			if ((int)uVar3 < cap) {
				pSVar4 = ends._items;
				ends._version = ends._version + 1;
				if (pSVar4 == null) goto LAB_027c5630;
				if (uVar3 < (uint)pSVar4.Length) {
					ends._size = uVar3 + 1;
					pSVar4[(int)uVar3] = fVar5 + length;
				}
				else {
					System_Collections_Generic_List<float>.AddWithResize(ends,fVar5 + length, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
				}
				bVar2 = true;
			}
			else {
				bVar2 = false;
			}
			return bVar2;
		}
		LAB_027c5630:
		ThrowNullReferenceException();
	}

	public static int get_ActiveEnvTails()
	{
		System_Predicate_float__o **ppSVar1;
		System_Collections_Generic_List_float__o *pSVar2;
		System_Predicate_float__o *this;
		Wardraft_Weapons_GunAudio___c_o *object;

		if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo);
		}
		pSVar2 = Wardraft_Weapons_GunAudio.envEnds;
		if ((Wardraft_Weapons_GunAudio_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Weapons_GunAudio_<>c.__9__22_0;
		if (this == null) {
			if ((Wardraft_Weapons_GunAudio_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Weapons_GunAudio_<>c.__9;
			this = func_0x02600c80(System_Predicate<float>_TypeInfo);
			System_Predicate<float>.ctor(this,object, (longlong)Method_Wardraft_Weapons_GunAudio_<>c_<get_ActiveEnvTails>b__22_0__, 0x0);
			ppSVar1 = &Wardraft_Weapons_GunAudio_<>c.__9__22_0;
			*ppSVar1 = this;
			func_0x026009b8(ppSVar1,this);
		}
		if (pSVar2 != null) {
			System_Collections_Generic_List<float>.RemoveAll(pSVar2,this, Method_System_Collections_Generic_List<float>_RemoveAll__);
			if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Weapons_GunAudio.envEnds;
			if (pSVar2 != null) {
				return pSVar2._size;
			}
		}
		ThrowNullReferenceException();
	}

	public static int get_ActiveDistant()
	{
		System_Predicate_float__o **ppSVar1;
		System_Collections_Generic_List_float__o *pSVar2;
		System_Predicate_float__o *this;
		Wardraft_Weapons_GunAudio___c_o *object;

		if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo);
		}
		pSVar2 = Wardraft_Weapons_GunAudio.distantEnds;
		if ((Wardraft_Weapons_GunAudio_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Weapons_GunAudio_<>c.__9__24_0;
		if (this == null) {
			if ((Wardraft_Weapons_GunAudio_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Weapons_GunAudio_<>c.__9;
			this = func_0x02600c80(System_Predicate<float>_TypeInfo);
			System_Predicate<float>.ctor(this,object, (longlong)Method_Wardraft_Weapons_GunAudio_<>c_<get_ActiveDistant>b__24_0__, 0x0);
			ppSVar1 = &Wardraft_Weapons_GunAudio_<>c.__9__24_0;
			*ppSVar1 = this;
			func_0x026009b8(ppSVar1,this);
		}
		if (pSVar2 != null) {
			System_Collections_Generic_List<float>.RemoveAll(pSVar2,this, Method_System_Collections_Generic_List<float>_RemoveAll__);
			if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Weapons_GunAudio.distantEnds;
			if (pSVar2 != null) {
				return pSVar2._size;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public bool get_LastShotIndoors()
	{
		return this._LastShotIndoors_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastShotIndoors(bool value)
	{
		this._LastShotIndoors_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastDistantMix()
	{
		return this._LastDistantMix_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastDistantMix(float value)
	{
		this._LastDistantMix_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastListenerDistance()
	{
		return this._LastListenerDistance_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastListenerDistance(float value)
	{
		this._LastListenerDistance_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		int iVar1;
		uint uVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		UnityEngine_AudioSource_array *pUVar4;
		UnityEngine_AudioSource_o *pUVar5;
		MethodInfo *in_x3;
		UnityEngine_AudioSource_array **ppUVar6;
		uint uVar7;
		long lVar8;
		ulong uVar9;

		pWVar3 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		this.grabbable = pWVar3;
		func_0x026009b8();
		iVar1 = this.shotVoices;
		if (3 < iVar1) {
			iVar1 = 4;
		}
		if (iVar1 < 2) {
			iVar1 = 1;
		}
		pUVar4 =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,iVar1);
		ppUVar6 = &this.shotSources;
		*ppUVar6 = pUVar4;
		func_0x026009b8(ppUVar6,pUVar4);
		pUVar4 = *ppUVar6;
		if (pUVar4 != null) {
			uVar9 = 0;
			lVar8 = 0x20;
			do {
				if ((long)(int)pUVar4.Length <= (long)uVar9) {
					pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"Tail",0,in_x3);
					this.tailSource = pUVar5;
					func_0x026009b8();
					pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"Mechanical",1,in_x3);
					this.mechanicalSource = pUVar5;
					func_0x026009b8();
					pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"MechanicalRemote",1,in_x3);
					this.remoteMechanicalSource = pUVar5;
					func_0x026009b8();
					pUVar4 =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,2);
					pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"EnvTail_A",0,in_x3);
					if (pUVar4 != null) {
						if ((int)pUVar4.Length == 0) goto LAB_027c5cd8;
						pUVar4[0] = pUVar5;
						func_0x026009b8(pUVar4.m_Items,pUVar5);
						pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"EnvTail_B",0,in_x3);
						if ((uint)pUVar4.Length < 2) goto LAB_027c5cd8;
						pUVar4[1] = pUVar5;
						func_0x026009b8();
						this.envSources = pUVar4;
						func_0x026009b8(&this.envSources,pUVar4);
						pUVar4 =  func_0x02600adc(UnityEngine_AudioSource___TypeInfo,2);
						pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"Distant_A",0,in_x3);
						if (pUVar4 != null) {
							if ((int)pUVar4.Length == 0) goto LAB_027c5cd8;
							pUVar4[0] = pUVar5;
							func_0x026009b8(pUVar4.m_Items,pUVar5);
							pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"Distant_B",0,in_x3);
							if ((uint)pUVar4.Length < 2) goto LAB_027c5cd8;
							pUVar4[1] = pUVar5;
							func_0x026009b8();
							ppUVar6 = &this.distantSources;
							*ppUVar6 = pUVar4;
							func_0x026009b8(ppUVar6,pUVar4);
							pUVar4 = this.envSources;
							if (pUVar4 != null) {
								uVar2 = (uint)pUVar4.Length;
								if ((int)uVar2 < 1) goto LAB_027c5c74;
								uVar7 = 0;
								goto LAB_027c5c44;
							}
						}
					}
					break;
				}
				pUVar5 = Wardraft_Weapons_GunAudio.CreateSource(this,"Shot",0,in_x3);
				if ((uint)pUVar4.Length <= uVar9) goto LAB_027c5cd8;
				*(UnityEngine_AudioSource_o **)((long)pUVar4.m_Items + lVar8 + -0x20) = pUVar5;
				func_0x026009b8();
				pUVar4 = *ppUVar6;
				uVar9 = uVar9 + 1;
				lVar8 = lVar8 + 8;
			} while (pUVar4 != null);
		}
		goto LAB_027c5cdc;
		while( true ) {
			if (pUVar4[(int)uVar7] == null) goto LAB_027c5cdc;
			UnityEngine_AudioSource.set_priority(pUVar4[(int)uVar7],0xaa);
			uVar2 = (uint)pUVar4.Length;
			uVar7 = uVar7 + 1;
			if ((int)uVar2 <= (int)uVar7) break;
		LAB_027c5c44:
			if (uVar2 <= uVar7) goto LAB_027c5cd8;
		}
		LAB_027c5c74:
		pUVar4 = *ppUVar6;
		if (pUVar4 != null) {
			uVar2 = (uint)pUVar4.Length;
			if (0 < (int)uVar2) {
				uVar7 = 0;
				do {
					if (uVar2 <= uVar7) {
		LAB_027c5cd8:
						ThrowIndexOutOfRangeException();
					}
					if (pUVar4[(int)uVar7] == null) goto LAB_027c5cdc;
					UnityEngine_AudioSource.set_priority(pUVar4[(int)uVar7],0x96);
					uVar2 = (uint)pUVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar2);
			}
			return;
		}
		LAB_027c5cdc:
		ThrowNullReferenceException();
	}

	private AudioSource CreateSource(string sourceName, AudioChannel channel)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_AudioSource_o *__this_02;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,sourceName);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
				if (__this_02 != null) {
					UnityEngine_AudioSource.set_playOnAwake(__this_02,false);
					UnityEngine_AudioSource.set_spatialBlend(__this_02,1.0);
					UnityEngine_AudioSource.set_rolloffMode(__this_02,0);
					UnityEngine_AudioSource.set_dopplerLevel(__this_02,0.0);
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Audio_AudioMix.Route(__this_02,channel);
					UnityEngine_Behaviour.set_enabled(__this_02,false);
					return __this_02;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Configure(GunData data)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_Weapons_GunAudio_c *method_00;
		UnityEngine_AnimationCurve_o *metersCurve;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		ulong uVar5;
		UnityEngine_AudioSource_o *pUVar6;
		Wardraft_Weapons_GunData_o *x;
		uint uVar7;
		UnityEngine_AudioSource_array *pUVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;

		x = this.configuredFor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,data);
		if (bVar3) {
			return;
		}
		this.configuredFor = data;
		func_0x026009b8(&this.configuredFor,data);
		pUVar8 = this.shotSources;
		if (pUVar8 != null) {
			if (0 < (int)pUVar8.Length) {
				uVar9 = 0;
				uVar5 = pUVar8.Length & 0xffffffff;
				do {
					if (uVar5 <= uVar9) goto LAB_027c62ec;
					if (data == null) goto LAB_027c62f0;
					pUVar6 = pUVar8[uVar9];
					iVar1 = data.shotChannel;
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Audio_AudioMix.Route(pUVar6,iVar1);
					uVar2 = (uint)pUVar8.Length;
					uVar5 = (ulong)uVar2;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar2);
			}
			if (data != null) {
				pUVar6 = this.tailSource;
				iVar1 = data.shotChannel;
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(pUVar6,iVar1);
				fVar10 = data.audibleRange;
				if (fVar10 <= 0.0) {
					pUVar8 = this.shotSources;
					if (pUVar8 == null) goto LAB_027c62f0;
					uVar2 = (uint)pUVar8.Length;
					if (0 < (int)uVar2) {
						uVar7 = 0;
						do {
							if (uVar2 <= uVar7) goto LAB_027c62ec;
							pUVar6 = pUVar8[(int)uVar7];
							if (pUVar6 == null) goto LAB_027c62f0;
							UnityEngine_AudioSource.set_rolloffMode(pUVar6,0);
							fVar10 = data.shotMinDistance;
							fVar11 = data.shotMaxDistance;
							pMVar4 = extraout_x1_01;
							if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_02;
							}
							Wardraft_Weapons_GunAudio.SetRange(pUVar6,fVar10,fVar11,pMVar4);
							uVar2 = (uint)pUVar8.Length;
							uVar7 = uVar7 + 1;
						} while ((int)uVar7 < (int)uVar2);
					}
					if (this.tailSource == null) goto LAB_027c62f0;
					UnityEngine_AudioSource.set_rolloffMode(this.tailSource,0);
					pUVar6 = this.tailSource;
					fVar10 = data.shotMinDistance;
					fVar11 = data.shotMaxDistance;
					pMVar4 = extraout_x1_03;
					if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar4 = extraout_x1_04;
					}
					Wardraft_Weapons_GunAudio.SetRange(pUVar6,fVar10,fVar11,pMVar4);
					pUVar8 = this.envSources;
					if (pUVar8 == null) goto LAB_027c62f0;
					uVar2 = (uint)pUVar8.Length;
					pMVar4 = extraout_x1_05;
					if (0 < (int)uVar2) {
						uVar7 = 0;
						do {
							if (uVar2 <= uVar7) goto LAB_027c62ec;
							pUVar6 = pUVar8[(int)uVar7];
							iVar1 = data.shotChannel;
							if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Audio_AudioMix.Route(pUVar6,iVar1);
							if (pUVar6 == null) goto LAB_027c62f0;
							UnityEngine_AudioSource.set_rolloffMode(pUVar6,0);
							fVar10 = data.shotMinDistance;
							fVar11 = data.shotMaxDistance;
							pMVar4 = extraout_x1_06;
							if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar4 = extraout_x1_07;
							}
							Wardraft_Weapons_GunAudio.SetRange(pUVar6,fVar10 * 1.5,fVar11 * 1.2,pMVar4);
							uVar2 = (uint)pUVar8.Length;
							uVar7 = uVar7 + 1;
							pMVar4 = extraout_x1_08;
						} while ((int)uVar7 < (int)uVar2);
					}
				}
				else {
					method_00 = Wardraft_Weapons_GunAudio_TypeInfo;
					if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					metersCurve = Wardraft_Weapons_GunAudio.SuppressedCurve(fVar10,method_00);
					pUVar8 = this.shotSources;
					if (pUVar8 == null) goto LAB_027c62f0;
					if (0 < (int)pUVar8.Length) {
						uVar9 = 0;
						uVar5 = pUVar8.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar9) goto LAB_027c62ec;
							pUVar6 = pUVar8[uVar9];
							if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Audio_AudioMix.ApplyRolloff(pUVar6,metersCurve);
							uVar2 = (uint)pUVar8.Length;
							uVar5 = (ulong)uVar2;
							uVar9 = uVar9 + 1;
						} while ((long)uVar9 < (long)(int)uVar2);
					}
					pUVar6 = this.tailSource;
					if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Audio_AudioMix.ApplyRolloff(pUVar6,metersCurve);
					pUVar8 = this.envSources;
					if (pUVar8 == null) goto LAB_027c62f0;
					pMVar4 = extraout_x1;
					if (0 < (int)pUVar8.Length) {
						uVar9 = 0;
						uVar5 = pUVar8.Length & 0xffffffff;
						do {
							if (uVar5 <= uVar9) goto LAB_027c62ec;
							pUVar6 = pUVar8[uVar9];
							iVar1 = data.shotChannel;
							if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Audio_AudioMix.Route(pUVar6,iVar1);
							Wardraft_Audio_AudioMix.ApplyRolloff(pUVar6,metersCurve);
							uVar2 = (uint)pUVar8.Length;
							uVar5 = (ulong)uVar2;
							uVar9 = uVar9 + 1;
							pMVar4 = extraout_x1_00;
						} while ((long)uVar9 < (long)(int)uVar2);
					}
				}
				pUVar6 = this.mechanicalSource;
				fVar10 = data.mechanicalMinDistance;
				fVar11 = data.mechanicalMaxDistance;
				if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_09;
				}
				Wardraft_Weapons_GunAudio.SetRange(pUVar6,fVar10,fVar11,pMVar4);
				pUVar8 = this.distantSources;
				if (pUVar8 != null) {
					if ((int)pUVar8.Length < 1) {
						return;
					}
					uVar9 = 0;
					uVar5 = pUVar8.Length & 0xffffffff;
					while (uVar9 < uVar5) {
						pUVar6 = pUVar8[uVar9];
						iVar1 = data.shotChannel;
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioMix.Route(pUVar6,iVar1);
						fVar10 = data.distantStart;
						fVar11 = data.shotMaxDistance;
						pMVar4 = extraout_x1_10;
						if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_11;
						}
						if (fVar10 <= 10.0) {
							fVar10 = 10.0;
						}
						fVar11 = (float)NEON_fminnm(fVar11 * 2.5,0x44160000);
						Wardraft_Weapons_GunAudio.SetRange(pUVar6,fVar10,fVar11,pMVar4);
						uVar2 = (uint)pUVar8.Length;
						uVar5 = (ulong)uVar2;
						uVar9 = uVar9 + 1;
						if ((long)(int)uVar2 <= (long)uVar9) {
							return;
						}
					}
		LAB_027c62ec:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_027c62f0:
		ThrowNullReferenceException();
	}

	public static AnimationCurve SuppressedCurve(float range)
	{
		int key;
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_int__AnimationCurve__o *pSVar3;
		UnityEngine_Vector2_array *points;
		double dVar4;
		double dVar5;
		UnityEngine_AnimationCurve_o *pUStack_48;
		double dStack_38;

		pUStack_48 = 0x0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(range * 10.0);
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_38);
		if (0.0 <= range * 10.0) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_027c63ec;
			}
			dStack_38 = (double)(long)(dVar5 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_027c63ec:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar4;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar5 + -0.5);
		}
		key = -0x80000000;
		if (dStack_38 != INFINITY) {
			key = (int)dStack_38;
		}
		if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Weapons_GunAudio.suppressedCurves;
		if (pSVar3 != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar3,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<int,_AnimationCurve>_TryGetValue__);
			if (bVar2) {
				return pUStack_48;
			}
			points = func_0x02600adc(UnityEngine_Vector2___TypeInfo,7);
			if (points != null) {
				uVar1 = (uint)points.Length;
				if (((uVar1 != 0) && (points[0].x = 0.0, points[0].y = 1.0, uVar1 != 1)) && (points[1].x = 1.5, points[1].y = 1.0, 2 < uVar1)) {
					points[2].x = range * 0.22;
					points[2].y = 0.5;
					if (uVar1 != 3) {
						points[3].y = 0.25;
						points[3].x = range * 0.42;
						if (4 < uVar1) {
							points[4].x = range * 0.62;
							points[4].y = 0.1;
							if (uVar1 != 5) {
								points[5].x = range * 0.82;
								points[5].y = 0.03;
								if (6 < uVar1) {
									points[6].x = range;
									points[6].y = 0.0;
									if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUStack_48 = Wardraft_Audio_AudioMix.Curve(points);
									if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Weapons_GunAudio_TypeInfo);
									}
									pSVar3 = Wardraft_Weapons_GunAudio.suppressedCurves;
									if (pSVar3 != null) {
										System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar3,key, pUStack_48,  Method_System_Collections_Generic_Dictionary<int,_AnimationCurve>_set_Item__);
										return pUStack_48;
									}
									goto LAB_027c65d0;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_027c65d0:
		ThrowNullReferenceException();
	}

	private static void SetRange(AudioSource source, float min, float max)
	{
		undefined4 in_register_00005024;

		if (source != null) {
			UnityEngine_AudioSource.set_minDistance(source,min);
			if (pcRam0000000005e19858 == (code *)0x0) {
				pcRam0000000005e19858 = (code *)func_0x026009d0(&UNK_0115d937 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19858)(CONCAT44(in_register_00005024,max),source);
			return;
		}
		ThrowNullReferenceException();
	}

	public void PlayShot(GunData data)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		bool bVar5;
		uint uVar6;
		UnityEngine_Transform_o *pUVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar8;
		UnityEngine_AudioSource_array *pUVar9;
		UnityEngine_AudioClip_o *pUVar10;
		UnityEngine_AudioSource_o *pUVar11;
		System_Collections_Generic_List_float__o *pSVar12;
		Wardraft_Interaction_Grabbable_o *x;
		UnityEngine_AudioClip_array *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UStack_90;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		if (data == null) goto LAB_027c6b98;
		pUVar13 = data.shotSounds;
		if ((pUVar13 != null) && (pUVar13.Length != 0)) {
			Wardraft_Weapons_GunAudio.Configure(this,data,method);
			uVar6 = UnityEngine_Random.Range(0,(int)pUVar13.Length);
			uVar2 = (uint)pUVar13.Length;
			if ((1 < (int)uVar2) && (uVar6 == this.lastShotClip)) {
				iVar4 = 0;
				if (uVar2 != 0) {
					iVar4 = (int)(uVar6 + 1) / (int)uVar2;
				}
				uVar6 = (uVar6 + 1) - iVar4 * uVar2;
			}
			this.lastShotClip = uVar6;
			if (uVar2 <= uVar6) goto LAB_027c6b9c;
			pUVar10 = pUVar13[(int)uVar6];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pUVar10,null);
			if (!bVar5) {
				pUVar9 = this.shotSources;
				if (pUVar9 == null) goto LAB_027c6b98;
				uVar3 = this.nextVoice;
				uVar2 = (uint)pUVar9.Length;
				if (uVar3 < uVar2) {
					pUVar11 = pUVar9[(int)uVar3];
					iVar4 = 0;
					if (uVar2 != 0) {
						iVar4 = (int)(uVar3 + 1) / (int)uVar2;
					}
					this.nextVoice = (uVar3 + 1) - iVar4 * uVar2;
					if (uVar6 < (uint)pUVar13.Length) {
						if (pUVar11 != null) {
							UnityEngine_AudioSource.set_clip(pUVar11,pUVar13[(int)uVar6]);
							fVar14 = UnityEngine_Random.Range(-data.shotPitchRandom,data.shotPitchRandom);
							fVar14 = fVar14 + 1.0;
							UnityEngine_AudioSource.set_pitch(pUVar11,fVar14);
							fVar18 = data.shotVolume;
							fVar19 = 0.0;
							fVar15 = UnityEngine_Random.Range(0.0,data.shotVolumeRandom);
							bVar5 = Wardraft_Audio_AudioEnvironment.TryListener(&UStack_90);
							fVar16 = UStack_90.z;
							if (bVar5) {
								fVar19 = UStack_90.x;
								fVar17 = UStack_90.y;
								pUVar7 = UnityEngine_Component.get_transform(this);
								if (pUVar7 == null) goto LAB_027c6b98;
								UVar20 = UnityEngine_Transform.get_position(pUVar7);
								fVar19 = fVar19 - UVar20.x;
								fVar17 = fVar17 - UVar20.y;
								fVar16 = fVar16 - UVar20.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar19 = SQRT(fVar16 * fVar16 + fVar19 * fVar19 + fVar17 * fVar17);
							}
							pUVar10 = data.distantShot;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
							fVar16 = 0.0;
							if (bVar5) {
								fVar17 = data.distantStart;
								fVar16 = 0.0;
								if (((fVar17 != data.distantFull) && (fVar17 = (fVar19 - fVar17) / (data.distantFull - fVar17), 0.0 <= fVar17)) && (fVar16 = 1.0, fVar17 <= 1.0)) {
									fVar16 = fVar17;
								}
							}
							this._LastDistantMix_k__BackingField = fVar16;
							this._LastListenerDistance_k__BackingField = fVar19;
							UnityEngine_AudioSource.set_volume(pUVar11,fVar18 * (1.0 - fVar15) * (1.0 - fVar16));
							x = this.grabbable;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar8 = 0x0;
							bVar5 = UnityEngine_Object.op_Inequality(x,null);
							fVar15 = 1.0;
							if (bVar5) {
								if (this.grabbable == null) goto LAB_027c6b98;
								bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
								fVar15 = 1.0;
								if (bVar5) {
									fVar15 = data.ownShotSpatialBlend;
								}
							}
							UnityEngine_AudioSource.set_spatialBlend(pUVar11,fVar15);
							if (fVar16 < 0.999) {
								method_00 = extraout_x1;
								if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									method_00 = extraout_x1_00;
								}
								Wardraft_Weapons_GunAudio.ClaimShotVoice(pUVar11,method_00);
								Wardraft_Weapons_GunAudio.Wake(pUVar11,method_01);
								UnityEngine_AudioSource.Play(pUVar11);
							}
							if (0.001 < fVar16) {
								if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (data.distantShot == null) goto LAB_027c6b98;
								pSVar12 = Wardraft_Weapons_GunAudio.distantEnds;
								fVar15 = UnityEngine_AudioClip.get_length(data.distantShot);
								bVar5 = Wardraft_Weapons_GunAudio.Reserve(pSVar12,3,fVar15,pMVar8);
								if (bVar5) {
									pUVar9 = this.distantSources;
									if (pUVar9 == null) goto LAB_027c6b98;
									uVar6 = this.nextDistant;
									uVar2 = (uint)pUVar9.Length;
									if (uVar2 <= uVar6) goto LAB_027c6b9c;
									pUVar11 = pUVar9[(int)uVar6];
									iVar4 = 0;
									if (uVar2 != 0) {
										iVar4 = (int)(uVar6 + 1) / (int)uVar2;
									}
									this.nextDistant = (uVar6 + 1) - iVar4 * uVar2;
									if (pUVar11 == null) goto LAB_027c6b98;
									UnityEngine_AudioSource.set_clip(pUVar11,data.distantShot);
									UnityEngine_AudioSource.set_pitch(pUVar11,fVar14);
									UnityEngine_AudioSource.set_volume(pUVar11,fVar16 * data.distantVolume);
									pMVar8 = extraout_x1_01;
									if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar8 = extraout_x1_02;
									}
									Wardraft_Weapons_GunAudio.Wake(pUVar11,pMVar8);
									UnityEngine_AudioSource.Play(pUVar11);
								}
							}
							pUVar7 = UnityEngine_Component.get_transform(this);
							if (pUVar7 != null) {
								UVar20 = UnityEngine_Transform.get_position(pUVar7);
								bVar5 = Wardraft_Audio_AudioEnvironment.IsIndoors(UVar20);
								this._LastShotIndoors_k__BackingField = bVar5;
								lVar1 = 0xc0;
								if (!bVar5) {
									lVar1 = 200;
								}
								pUVar10 = *(UnityEngine_AudioClip_o **)((long)&data.klass + lVar1);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar8 = 0x0;
								bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
								if (!bVar5) {
									return;
								}
								if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar10 != null) {
									pSVar12 = Wardraft_Weapons_GunAudio.envEnds;
									fVar15 = UnityEngine_AudioClip.get_length(pUVar10);
									bVar5 = Wardraft_Weapons_GunAudio.Reserve(pSVar12,4,fVar15,pMVar8);
									if (!bVar5) {
										return;
									}
									pUVar9 = this.envSources;
									if (pUVar9 != null) {
										uVar6 = this.nextEnv;
										uVar2 = (uint)pUVar9.Length;
										if (uVar2 <= uVar6) goto LAB_027c6b9c;
										pUVar11 = pUVar9[(int)uVar6];
										iVar4 = 0;
										if (uVar2 != 0) {
											iVar4 = (int)(uVar6 + 1) / (int)uVar2;
										}
										this.nextEnv = (uVar6 + 1) - iVar4 * uVar2;
										if (pUVar11 != null) {
											UnityEngine_AudioSource.set_clip(pUVar11,pUVar10);
											UnityEngine_AudioSource.set_pitch(pUVar11,fVar14);
											UnityEngine_AudioSource.set_volume(pUVar11,(fVar16 * -0.6 + 1.0) * data.environmentTailVolume);
											pMVar8 = extraout_x1_03;
											if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar8 = extraout_x1_04;
											}
											Wardraft_Weapons_GunAudio.Wake(pUVar11,pMVar8);
											UnityEngine_AudioSource.Play(pUVar11);
											return;
										}
									}
								}
							}
						}
		LAB_027c6b98:
						ThrowNullReferenceException();
					}
				}
		LAB_027c6b9c:
				ThrowIndexOutOfRangeException();
			}
		}
		return;
	}

	public void PlayTail(GunData data)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar2;
		UnityEngine_AudioClip_o *x;
		UnityEngine_AudioSource_o *pUVar3;
		float fVar4;

		if (data != null) {
			x = data.tailSound;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar2 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			Wardraft_Weapons_GunAudio.Configure(this,data,pMVar2);
			if (this.tailSource != null) {
				UnityEngine_AudioSource.set_clip(this.tailSource,data.tailSound);
				pUVar3 = this.tailSource;
				fVar4 = UnityEngine_Random.Range(-data.shotPitchRandom,data.shotPitchRandom);
				if (pUVar3 != null) {
					UnityEngine_AudioSource.set_pitch(pUVar3,fVar4 * 0.5 + 1.0);
					if (this.tailSource != null) {
						UnityEngine_AudioSource.set_volume(this.tailSource,data.tailVolume);
						pUVar3 = this.tailSource;
						pMVar2 = extraout_x1;
						if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar2 = extraout_x1_00;
						}
						Wardraft_Weapons_GunAudio.Wake(pUVar3,pMVar2);
						pUVar3 = this.tailSource;
						if (pUVar3 != null) {
							if (pcRam0000000005e19728 == (code *)0x0) {
								pcRam0000000005e19728 = (code *)func_0x026009d0(&UNK_01168f44 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
							}
							(*pcRam0000000005e19728)(pUVar3,0);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void PlayEmptyClick(GunData data, bool remote = False)
	{
		UnityEngine_AudioClip_array *pUVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		uint uVar5;
		UnityEngine_AudioSource_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_AudioClip_o *clip;
		UnityEngine_AudioClip_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		float fStack_64;

		fStack_64 = 0.0;
		if (data != null) {
			clip = data.emptyClickSound;
			pUVar1 = data.emptyClickVariations;
			if ((pUVar1 != null) && (pUVar1.Length != 0)) {
				uVar5 = UnityEngine_Random.Range(0,(int)pUVar1.Length);
				uVar2 = (uint)pUVar1.Length;
				if ((1 < (int)uVar2) && (uVar5 == this.lastClickClip)) {
					iVar3 = 0;
					if (uVar2 != 0) {
						iVar3 = (int)(uVar5 + 1) / (int)uVar2;
					}
					uVar5 = (uVar5 + 1) - iVar3 * uVar2;
				}
				this.lastClickClip = uVar5;
				if (uVar2 <= uVar5) {
		LAB_027c6f14:
					ThrowIndexOutOfRangeException();
				}
				x = pUVar1[(int)uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar4) {
					if ((uint)pUVar1.Length <= uVar5) goto LAB_027c6f14;
					clip = pUVar1[(int)uVar5];
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar4 = UnityEngine_Object.op_Equality(clip,null);
			if (!bVar4) {
				Wardraft_Weapons_GunAudio.Configure(this,data,method_00);
				__this_00 = Wardraft_Weapons_GunAudio.Mechanical(this,remote,&fStack_64,method);
				fVar7 = data.emptyClickPitch;
				fVar6 = UnityEngine_Random.Range(-data.emptyClickPitchRandom,data.emptyClickPitchRandom);
				if (__this_00 == null) goto LAB_027c6f10;
				UnityEngine_AudioSource.set_pitch(__this_00,fVar7 + fVar6);
				Wardraft_Weapons_GunAudio.WakeOneShot(this,__this_00,clip,method);
				fVar6 = fStack_64;
				fVar8 = data.emptyClickVolume;
				fVar7 = UnityEngine_Random.Range(0.0,data.emptyClickVolumeRandom);
				UnityEngine_AudioSource.PlayOneShot(__this_00,clip,fVar8 * fVar6 * (1.0 - fVar7));
			}
			return;
		}
		LAB_027c6f10:
		ThrowNullReferenceException();
	}

	public void PlayMechanical(GunData data, AudioClip clip, float volume, bool remote = False)
	{
		bool bVar1;
		UnityEngine_AudioSource_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar2;
		float fStack_44;

		method_01 = (ulong)remote;
		fStack_44 = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(clip,null);
		if (!bVar1) {
			Wardraft_Weapons_GunAudio.Configure(this,data,method_00);
			__this_00 = Wardraft_Weapons_GunAudio.Mechanical(this,remote,&fStack_44,method_01);
			fVar2 = UnityEngine_Random.Range(-0.03,0.03);
			UnityEngine_AudioSource.set_pitch(__this_00,fVar2 + 1.0);
			Wardraft_Weapons_GunAudio.WakeOneShot(this,__this_00,clip,method_01);
			UnityEngine_AudioSource.PlayOneShot(__this_00,clip,fStack_44 * volume);
		}
		return;
	}

	private static void Wake(AudioSource s)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(s,null);
		if (bVar1) {
			bVar1 = UnityEngine_Behaviour.get_enabled(s);
			if (!bVar1) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(s,1);
				return;
			}
		}
		return;
	}

	private void WakeOneShot(AudioSource s, AudioClip clip)
	{
		bool bVar1;
		UnityEngine_AudioSource_o *extraout_x1;
		UnityEngine_AudioSource_o *extraout_x1_00;
		UnityEngine_AudioSource_o *method_00;
		UnityEngine_Object_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		method_00 = s;
		if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		Wardraft_Weapons_GunAudio.Wake(s,method_00);
		fVar3 = UnityEngine_Time.get_unscaledTime();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(clip,null);
		fVar4 = 0.0;
		if (bVar1) {
			fVar5 = UnityEngine_AudioSource.get_pitch(s);
			fVar5 = ABS(fVar5);
			if (fVar5 <= 0.5) {
				fVar5 = 0.5;
			}
			fVar4 = fVar4 / fVar5;
		}
		pUVar2 = this.mechanicalSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar3 = fVar3 + fVar4 + 0.1;
		bVar1 = UnityEngine_Object.op_Equality(s,pUVar2);
		if (bVar1) {
			fVar4 = this.mechanicalBusyUntil;
			if (this.mechanicalBusyUntil <= fVar3) {
				fVar4 = fVar3;
			}
			this.mechanicalBusyUntil = fVar4;
		}
		else {
			pUVar2 = this.remoteMechanicalSource;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(s,pUVar2);
			if (bVar1) {
				fVar4 = this.remoteMechanicalBusyUntil;
				if (this.remoteMechanicalBusyUntil <= fVar3) {
					fVar4 = fVar3;
				}
				this.remoteMechanicalBusyUntil = fVar4;
			}
		}
		return;
	}

	private void LateUpdate()
	{
		uint uVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *pMVar2;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		ulong uVar3;
		UnityEngine_AudioSource_o *pUVar4;
		UnityEngine_AudioSource_array *pUVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;

		fVar7 = UnityEngine_Time.get_unscaledTime();
		if (this.nextSleepCheck <= fVar7) {
			fVar7 = UnityEngine_Time.get_unscaledTime();
			fVar8 = UnityEngine_Random.get_value();
			pUVar5 = this.shotSources;
			this.nextSleepCheck = fVar7 + 0.5 + fVar8 * 0.1;
			if (pUVar5 != null) {
				pMVar2 = extraout_x1;
				if (0 < (int)pUVar5.Length) {
					uVar6 = 0;
					uVar3 = pUVar5.Length & 0xffffffff;
					do {
						if (uVar3 <= uVar6) goto LAB_027c7468;
						pUVar4 = pUVar5[uVar6];
						if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar2 = extraout_x1_00;
						}
						Wardraft_Weapons_GunAudio.Sleep(pUVar4,pMVar2);
						uVar1 = (uint)pUVar5.Length;
						uVar3 = (ulong)uVar1;
						uVar6 = uVar6 + 1;
						pMVar2 = extraout_x1_01;
					} while ((long)uVar6 < (long)(int)uVar1);
				}
				pUVar4 = this.tailSource;
				if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar2 = extraout_x1_02;
				}
				Wardraft_Weapons_GunAudio.Sleep(pUVar4,pMVar2);
				fVar7 = UnityEngine_Time.get_unscaledTime();
				if (this.mechanicalBusyUntil < fVar7) {
					pUVar4 = this.mechanicalSource;
					pMVar2 = extraout_x1_03;
					if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar2 = extraout_x1_04;
					}
					Wardraft_Weapons_GunAudio.Sleep(pUVar4,pMVar2);
				}
				fVar7 = UnityEngine_Time.get_unscaledTime();
				pMVar2 = extraout_x1_05;
				if (this.remoteMechanicalBusyUntil < fVar7) {
					pUVar4 = this.remoteMechanicalSource;
					if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar2 = extraout_x1_06;
					}
					Wardraft_Weapons_GunAudio.Sleep(pUVar4,pMVar2);
					pMVar2 = extraout_x1_07;
				}
				pUVar5 = this.envSources;
				if (pUVar5 != null) {
					if (0 < (int)pUVar5.Length) {
						uVar6 = 0;
						uVar3 = pUVar5.Length & 0xffffffff;
						do {
							if (uVar3 <= uVar6) goto LAB_027c7468;
							pUVar4 = pUVar5[uVar6];
							if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar2 = extraout_x1_08;
							}
							Wardraft_Weapons_GunAudio.Sleep(pUVar4,pMVar2);
							uVar1 = (uint)pUVar5.Length;
							uVar3 = (ulong)uVar1;
							uVar6 = uVar6 + 1;
							pMVar2 = extraout_x1_09;
						} while ((long)uVar6 < (long)(int)uVar1);
					}
					pUVar5 = this.distantSources;
					if (pUVar5 != null) {
						if ((int)pUVar5.Length < 1) {
							return;
						}
						uVar6 = 0;
						uVar3 = pUVar5.Length & 0xffffffff;
						while (uVar6 < uVar3) {
							pUVar4 = pUVar5[uVar6];
							if ((Wardraft_Weapons_GunAudio_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar2 = extraout_x1_10;
							}
							Wardraft_Weapons_GunAudio.Sleep(pUVar4,pMVar2);
							uVar1 = (uint)pUVar5.Length;
							uVar3 = (ulong)uVar1;
							uVar6 = uVar6 + 1;
							pMVar2 = extraout_x1_11;
							if ((long)(int)uVar1 <= (long)uVar6) {
								return;
							}
						}
		LAB_027c7468:
						ThrowIndexOutOfRangeException();
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static void Sleep(AudioSource s)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(s,null);
		if (bVar1) {
			bVar1 = UnityEngine_Behaviour.get_enabled(s);
			if ((bVar1) && (bVar1 = UnityEngine_AudioSource.get_isPlaying(s), !bVar1)) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(s,0);
				return;
			}
		}
		return;
	}

	private AudioSource Mechanical(bool remote, out float boost)
	{
		Wardraft_Audio_PlayerAudioSettings_o *pWVar1;
		UnityEngine_AudioSource_o **ppUVar2;
		UnityEngine_AudioSource_o *source;
		UnityEngine_AnimationCurve_o *metersCurve;

		*boost = 1.0;
		if (remote) {
			pWVar1 = Wardraft_Audio_PlayerAudioSettings.Get();
			*boost = pWVar1.remoteMechanicalVolume;
			ppUVar2 = &this.remoteMechanicalSource;
			source = *ppUVar2;
			metersCurve = pWVar1.remoteMechanicalRolloff;
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo);
			}
			Wardraft_Audio_AudioMix.ApplyRolloff(source,metersCurve);
		}
		else {
			ppUVar2 = &this.mechanicalSource;
		}
		return *ppUVar2;
	}

	public void .ctor()
	{
		this.shotVoices = 6;
		this.lastShotClip = -1;
		this.lastClickClip = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_float__o *this;
		Wardraft_Weapons_GunAudio_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
		System_Collections_Generic_List<float>.ctor(this,Method_System_Collections_Generic_List<float>__ctor__);
		Wardraft_Weapons_GunAudio.envEnds = this;
		pWVar4 = Wardraft_Weapons_GunAudio_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

