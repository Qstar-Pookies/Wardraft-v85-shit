// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Soundboard
public static class Soundboard // TypeDefIndex: 190
{
	// Fields
	private const string HearKey = "wd_sb_hear";
	private const string MineKey = "wd_sb_mine";
	private static float lastLocal; // 0x0
	private static readonly Dictionary<int, float> lastRemote; // 0x8
	[CompilerGenerated]
	private static int <LocalSequence>k__BackingField; // 0x10
	[CompilerGenerated]
	private static Action<int> LocalPlayed; // 0x18
	[CompilerGenerated]
	private static int <RemotePlays>k__BackingField; // 0x20
	[CompilerGenerated]
	private static int <RemoteDropped>k__BackingField; // 0x24
	[CompilerGenerated]
	private static AudioSource <LastRemoteSource>k__BackingField; // 0x28
	public static Nullable<bool> ForceAvailable; // 0x30
	public static Func<float> Clock; // 0x38
	private static AnimationCurve curve; // 0x40

	// Properties
	public static int LocalSequence { get; set; }
	public static int RemotePlays { get; set; }
	public static int RemoteDropped { get; set; }
	public static AudioSource LastRemoteSource { get; set; }
	private static float Now { get; }
	public static bool Available { get; }
	public static bool Owned { get; }
	public static bool MineOn { get; set; }
	public static bool HearOthers { get; set; }
	public static float CooldownLeft { get; }

	// Methods

	[CompilerGenerated]
	public static int get_LocalSequence()
	{
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Soundboard_Soundboard._LocalSequence_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalSequence(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		Wardraft_Soundboard_Soundboard._LocalSequence_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static void add_LocalPlayed(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_int__o *a;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		a = Wardraft_Soundboard_Soundboard.LocalPlayed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Soundboard_Soundboard.LocalPlayed, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_LocalPlayed(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_int__o *source;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		source = Wardraft_Soundboard_Soundboard.LocalPlayed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Soundboard_Soundboard.LocalPlayed, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static int get_RemotePlays()
	{
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Soundboard_Soundboard._RemotePlays_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RemotePlays(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		Wardraft_Soundboard_Soundboard._RemotePlays_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_RemoteDropped()
	{
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Soundboard_Soundboard._RemoteDropped_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RemoteDropped(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		Wardraft_Soundboard_Soundboard._RemoteDropped_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static AudioSource get_LastRemoteSource()
	{
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Soundboard_Soundboard._LastRemoteSource_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastRemoteSource(AudioSource value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_AudioSource_o **ppUVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		ppUVar4 = &Wardraft_Soundboard_Soundboard. _LastRemoteSource_k__BackingField;
		*ppUVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private static float get_Now()
	{
		System_Func_float__o *pSVar1;
		float fVar2;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Soundboard_Soundboard.Clock;
		if (pSVar1 != null) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar1 = Wardraft_Soundboard_Soundboard.Clock;
			}
			fVar2 = (float)(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return fVar2;
		}
		if (pcRam0000000005e1b138 == (code *)0x0) {
			pcRam0000000005e1b138 = (code *)func_0x026009d0(&UNK_0116ccec /* constant table: int[] {1953066581, 1735279993, 778399337, 1701669204} */);
		}
		fVar2 = (float)(*pcRam0000000005e1b138)();
		return fVar2;
	}

	public static bool get_Available()
	{
		char cVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Soundboard_Soundboard_c *method_00;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			cVar1 = (Wardraft_Soundboard_Soundboard.ForceAvailable).hasValue;
			method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
		}
		else {
			cVar1 = (Wardraft_Soundboard_Soundboard.ForceAvailable).hasValue;
			method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
		}
		if (cVar1 == '\0') {
			bVar2 = Wardraft_Soundboard_Soundboard.get_Owned(method_00);
		}
		else {
			bVar2 = System_Nullable<bool>.get_Value(&Wardraft_Soundboard_Soundboard.ForceAvailable, Method_System_Nullable<bool>_get_Value__);
		}
		if (bVar2) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = UnityEngine_PlayerPrefs.GetInt("wd_sb_mine",1);
			return iVar3 == 1;
		}
		return false;
	}

	public static bool get_Owned()
	{
		System_Nullable_bool__o SVar1;
		ushort uVar2;
		uint uVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar6;
		Wardraft_Arsenal_Achievements_c *method_00;
		System_Collections_Generic_HashSet_string__o *pSVar7;
		Wardraft_Arsenal_ArsenalStore_c *method_01;
		System_Collections_Generic_List_string__o *this;
		VirtualInvokeData *pVVar8;
		System_InvalidOperationException_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		Il2CppClass *pIVar10;
		System_Int32_array *pSVar11;
		ulonglong uVar12;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar13;
		ulong uVar14;
		int *piVar15;
		System_String_o *pSVar16;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar17;
		Il2CppObject *pIVar18;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar19;
		uint uVar20;
		int iVar21;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SVar1 = Wardraft_Soundboard_Soundboard.ForceAvailable;
		if (((ushort)SVar1 & 0xff) != 0) {
			return 0xff < (ushort)SVar1;
		}
		pWVar6 = Wardraft_Soundboard_SoundboardSettings.Get(Wardraft_Soundboard_Soundboard_TypeInfo);
		pSVar16 = pWVar6.itemId;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
		}
		method_01 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_01);
		bVar4 = System_String.IsNullOrEmpty(pSVar16);
		if (bVar4) {
			bVar4 = false;
		}
		else {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Arsenal_ArsenalStore.owned;
			bVar4 = System_Collections_Generic_List<object>.Contains(this,pSVar16,  Method_System_Collections_Generic_List<string>_Contains__);
			if (!bVar4) {
				pMVar9 = extraout_x1;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_00;
				}
				bVar4 = Wardraft_Arsenal_ArsenalStore.IsFree(pSVar16,pMVar9);
				if (!bVar4) {
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = System_String.IsNullOrEmpty(pSVar16);
					if (bVar4) {
						return false;
					}
					method_00 = Wardraft_Arsenal_Achievements_TypeInfo;
					if ((Wardraft_Arsenal_Achievements_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					pSVar7 = Wardraft_Arsenal_Achievements.get_Claimed(method_00);
					pMVar9 = Method_System_Collections_Generic_HashSet<string>_Contains__;
					if (pSVar7._buckets != null) {
						iVar5 = FUN_0469ccb8(pSVar7,pSVar16, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
						pSVar11 = pSVar7._buckets;
						if (pSVar11 == null) {
		LAB_04698560:
							ThrowNullReferenceException();
						}
						uVar20 = (uint)pSVar11.Length;
						iVar21 = 0;
						if (uVar20 != 0) {
							iVar21 = iVar5 / (int)uVar20;
						}
						uVar3 = iVar5 - iVar21 * uVar20;
						if (uVar20 <= uVar3) {
		LAB_04698520:
							ThrowIndexOutOfRangeException();
						}
						uVar20 = pSVar11[(int)uVar3] - 1;
						if (-1 < (int)uVar20) {
							pSVar19 = pSVar7._slots;
							if (pSVar19 == null) goto LAB_04698560;
							uVar12 = pSVar19.Length;
							iVar21 = 0;
							do {
								if ((uint)uVar12 <= uVar20) goto LAB_04698520;
								if (pSVar19[uVar20].hashCode == iVar5) {
									pSVar17 = pSVar7._comparer;
									if (pSVar17 == null) goto LAB_04698560;
									pIVar10 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x20);
									pIVar18 = pSVar19[uVar20].value;
									if (((pIVar10._2).field_0x6d & 1) == 0) {
										pIVar10 = func_0x025e34b4(pIVar10);
									}
									pSVar13 = pSVar17.klass;
									uVar2._0_1_ = (pSVar13._2).rank;
									uVar2._1_1_ = (pSVar13._2).minimumAlignment;
									uVar14 = (ulong)uVar2;
									if (uVar14 != 0) {
										piVar15 = &((pSVar13._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == pIVar10) {
												pVVar8 = pSVar13.vtable + *piVar15;
												goto LAB_046984bc;
											}
											uVar14 = uVar14 - 1;
											piVar15 = piVar15 + 4;
										} while (uVar14 != 0);
									}
									pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar17,pIVar10,0);
		LAB_046984bc:
									uVar14 = (*pVVar8.methodPtr)(pSVar17,pIVar18,pSVar16,pVVar8.method);
									if ((uVar14 & 1) != 0) {
										return true;
									}
									uVar12 = pSVar19.Length;
								}
								if ((int)(uint)uVar12 <= iVar21) {
									func_0x02600a20(&System_InvalidOperationException_TypeInfo);
									__this_00 = func_0x02600c80();
									pSVar16 = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
									System_InvalidOperationException.ctor(__this_00,pSVar16);
									FUN_02600b5c(__this_00,pMVar9);
								}
								if ((uint)uVar12 <= uVar20) goto LAB_04698520;
								uVar20 = pSVar19[uVar20].next;
								iVar21 = iVar21 + 1;
							} while (-1 < (int)uVar20);
						}
					}
					return false;
				}
			}
			bVar4 = true;
		}
		return bVar4;
	}

	public static bool get_MineOn()
	{
		int iVar1;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_sb_mine",1);
		return iVar1 == 1;
	}

	public static void set_MineOn(bool value)
	{
		UnityEngine_PlayerPrefs.SetInt("wd_sb_mine",(uint)value);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
		return;
	}

	public static bool get_HearOthers()
	{
		int iVar1;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_sb_hear",1);
		return iVar1 == 1;
	}

	public static void set_HearOthers(bool value)
	{
		UnityEngine_PlayerPrefs.SetInt("wd_sb_hear",(uint)value);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
		return;
	}

	public static float get_CooldownLeft()
	{
		Wardraft_Soundboard_SoundboardSettings_o *method_00;
		float fVar1;
		float fVar2;

		method_00 = Wardraft_Soundboard_SoundboardSettings.Get(method);
		if (method_00 != null) {
			fVar2 = method_00.cooldown;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
			}
			fVar1 = Wardraft_Soundboard_Soundboard.get_Now(method_00);
			fVar2 = fVar2 - (fVar1 - Wardraft_Soundboard_Soundboard.lastLocal);
			if (fVar2 <= 0.0) {
				fVar2 = 0.0;
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	public static bool TryPlayLocal(int index, Vector3 at)
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar5;
		Wardraft_Soundboard_SoundboardSettings_o *method_00;
		Wardraft_Soundboard_Soundboard_c *pWVar6;
		UnityEngine_AudioClip_array *pUVar7;
		System_Action_int__o *pSVar8;
		UnityEngine_AudioClip_o *x;
		float fVar9;

		pMVar4 = (ulong)(uint)index;
		pWVar5 = Wardraft_Soundboard_SoundboardSettings.Get(pMVar4);
		method_00 = pWVar5;
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar3 = Wardraft_Soundboard_Soundboard.get_Available(method_00);
		if ((-1 < index) && (bVar3)) {
			uVar1 = (uint)pUVar7.Length;
			if (index < (int)uVar1) {
				x = pUVar7[(uint)index];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar4 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					pWVar6 = Wardraft_Soundboard_Soundboard_TypeInfo;
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					fVar9 = Wardraft_Soundboard_Soundboard.get_Now(pWVar6);
					if (pWVar5.cooldown <= fVar9 - Wardraft_Soundboard_Soundboard.lastLocal) {
						pWVar6 = Wardraft_Soundboard_Soundboard_TypeInfo;
						if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
							pWVar6 = func_0x02600b6c();
						}
						fVar9 = Wardraft_Soundboard_Soundboard.get_Now(pWVar6);
						pWVar6 = Wardraft_Soundboard_Soundboard_TypeInfo;
						Wardraft_Soundboard_Soundboard.lastLocal = fVar9;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Soundboard_Soundboard_TypeInfo;
						}
						iVar2 = pWVar6.static_fields._LocalSequence_k__BackingField;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Soundboard_Soundboard_TypeInfo;
						}
						pWVar6.static_fields._LocalSequence_k__BackingField = iVar2 + 8U & 0xfffffff8 | index & 7U;
						Wardraft_Soundboard_Soundboard.Play(index,at,0x0,pMVar4);
						if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Soundboard_Soundboard.LocalPlayed;
						if (pSVar8 != null) {
							(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,index,pSVar8.method);
						}
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool PlayRemote(int actor, int sequence, Transform head, Func<int, bool> isMuted)
	{
		uint index;
		uint uVar1;
		int iVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar5;
		Wardraft_Soundboard_SoundboardSettings_o *method_00;
		ulong uVar6;
		System_Collections_Generic_Dictionary_int__float__o *pSVar7;
		Wardraft_Soundboard_Soundboard_c *method_01;
		UnityEngine_AudioSource_o *pUVar8;
		UnityEngine_AudioSource_o **ppUVar9;
		UnityEngine_AudioClip_array *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_AudioClip_o *x;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		float fStack_54;

		pMVar4 = (ulong)(uint)actor;
		fStack_54 = 0.0;
		pWVar5 = Wardraft_Soundboard_SoundboardSettings.Get(pMVar4);
		method_00 = pWVar5;
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar3 = Wardraft_Soundboard_Soundboard.get_HearOthers(method_00);
		if ((bVar3) && ((isMuted == 0x0 || (uVar6 = (*(code *)isMuted.invoke_impl) (isMuted.method_code,(ulong)(uint)actor,isMuted.method), (uVar6 & 1) == 0)))) {
			if ((pWVar5 == null) || (pUVar10 = pWVar5.clips, pUVar10 == null)) goto LAB_029c4e90;
			uVar1 = (uint)pUVar10.Length;
			index = sequence & 7;
			if ((int)index < (int)uVar1) {
				x = pUVar10[index];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Soundboard_Soundboard.lastRemote;
					if (pSVar7 != null) {
						bVar3 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(pSVar7,actor,&fStack_54,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
						if (bVar3) {
							method_01 = Wardraft_Soundboard_Soundboard_TypeInfo;
							if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
								method_01 = func_0x02600b6c();
							}
							fVar12 = Wardraft_Soundboard_Soundboard.get_Now(method_01);
							if (fVar12 - fStack_54 < pWVar5.cooldown * 0.9) goto LAB_029c4c3c;
						}
						if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar7 = Wardraft_Soundboard_Soundboard.lastRemote;
						fVar12 = Wardraft_Soundboard_Soundboard.get_Now(Wardraft_Soundboard_Soundboard_TypeInfo);
						if (pSVar7 != null) {
							System_Collections_Generic_Dictionary<int,_float>.set_Item(pSVar7,actor,fVar12,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
							if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_Soundboard_Soundboard. _RemotePlays_k__BackingField;
							if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Soundboard_Soundboard._RemotePlays_k__BackingField = iVar2 + 1;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar4 = 0x0;
							bVar3 = UnityEngine_Object.op_Inequality(head,null);
							if (bVar3) {
								if (head == null) goto LAB_029c4e90;
								UVar15 = UnityEngine_Transform.get_position(head);
								fVar14 = UVar15.z;
								fVar13 = UVar15.y;
								fVar12 = UVar15.x;
							}
							else {
								pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar12 = (pUVar11.zeroVector).x;
								fVar13 = (pUVar11.zeroVector).y;
								fVar14 = (pUVar11.zeroVector).z;
							}
							if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar15.y = fVar13;
							UVar15.x = fVar12;
							UVar15.z = fVar14;
							pUVar8 = Wardraft_Soundboard_Soundboard.Play(index,UVar15,head,pMVar4);
							if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppUVar9 = &Wardraft_Soundboard_Soundboard. _LastRemoteSource_k__BackingField;
							*ppUVar9 = pUVar8;
							func_0x026009b8(ppUVar9,pUVar8);
							return true;
						}
					}
		LAB_029c4e90:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_029c4c3c:
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Soundboard_Soundboard._RemoteDropped_k__BackingField;
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Soundboard_Soundboard._RemoteDropped_k__BackingField = iVar2 + 1;
		return false;
	}

	public static void ResetForTests()
	{
		System_Collections_Generic_Dictionary_int__float__o *this;
		Wardraft_Soundboard_Soundboard_c *pWVar1;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Soundboard_Soundboard.lastRemote;
		Wardraft_Soundboard_Soundboard.lastLocal = -100.0;
		if (this != null) {
			System_Collections_Generic_Dictionary<int,_float>.Clear(this, Method_System_Collections_Generic_Dictionary<int,_float>_Clear__);
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Soundboard_Soundboard_TypeInfo;
			Wardraft_Soundboard_Soundboard._RemotePlays_k__BackingField = 0;
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_Soundboard_Soundboard_TypeInfo;
			}
			pWVar1.static_fields._RemoteDropped_k__BackingField = 0;
			return;
		}
		ThrowNullReferenceException();
	}

	private static AudioSource Play(int index, Vector3 at, Transform follow)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		MethodInfo *method_00;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar5;
		System_String_o *name;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_AudioSource_o *this;
		Wardraft_Soundboard_Soundboard_c *method_01;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_AudioClip_o *__this_00;
		System_String_array *pSVar7;
		UnityEngine_AudioClip_array *pUVar8;
		float fVar9;

		method_00 = (ulong)(uint)index;
		pWVar5 = Wardraft_Soundboard_SoundboardSettings.Get(method_00);
		if ((pWVar5 != null) && (pSVar7 = pWVar5.labels, pSVar7 != null)) {
			uVar2 = (uint)pSVar7.Length;
			uVar3 = uVar2 - 1;
			if (index <= (int)uVar3) {
				uVar3 = index;
			}
			uVar1 = 0;
			if (-1 < index) {
				uVar1 = uVar3;
			}
			if (uVar2 <= uVar1) {
		LAB_029c4abc:
				ThrowIndexOutOfRangeException();
			}
			name = System_String.Concat("Soundboard_",pSVar7[(int)uVar1]);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,name);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(follow,null);
			if ((obj != null) && (pUVar6 = UnityEngine_GameObject.get_transform(obj), pUVar6 != null)) {
				if (bVar4) {
					UnityEngine_Transform.SetParent(pUVar6,follow,false);
					pUVar6 = UnityEngine_GameObject.get_transform(obj);
					if (pUVar6 == null) goto LAB_029c4ab8;
					UnityEngine_Transform.set_localPosition(pUVar6,UnityEngine_Vector3.zeroVector);
				}
				else {
					UnityEngine_Transform.set_position(pUVar6,at);
				}
				this =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
				pUVar8 = pWVar5.clips;
				if (pUVar8 != null) {
					if ((uint)pUVar8.Length <= (uint)index) goto LAB_029c4abc;
					if (this != null) {
						UnityEngine_AudioSource.set_clip(this,pUVar8[index]);
						UnityEngine_AudioSource.set_volume(this,pWVar5.volume);
						UnityEngine_AudioSource.set_spatialBlend(this,1.0);
						UnityEngine_AudioSource.set_dopplerLevel(this,0.0);
						UnityEngine_AudioSource.set_playOnAwake(this,false);
						UnityEngine_AudioSource.set_rolloffMode(this,2);
						UnityEngine_AudioSource.set_minDistance(this,1.0);
						UnityEngine_AudioSource.set_maxDistance(this,pWVar5.maxDistance);
						method_01 = Wardraft_Soundboard_Soundboard_TypeInfo;
						if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
							method_01 = func_0x02600b6c();
						}
						curve = Wardraft_Soundboard_Soundboard.Curve(method_01);
						UnityEngine_AudioSource.SetCustomCurve(this,0,curve);
						UnityEngine_AudioSource.set_priority(this,0x96);
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioMix.Route(this,1);
						UnityEngine_AudioSource.Play(this);
						__this_00 = UnityEngine_AudioSource.get_clip(this);
						if (__this_00 != null) {
							fVar9 = UnityEngine_AudioClip.get_length(__this_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(obj,fVar9 + 0.1);
							return this;
						}
					}
				}
			}
		}
		LAB_029c4ab8:
		ThrowNullReferenceException();
	}

	public static float VolumeAt(float distance)
	{
		Wardraft_Soundboard_SoundboardSettings_o *pWVar1;
		Wardraft_Soundboard_Soundboard_c *method_00;
		UnityEngine_AnimationCurve_o *this;
		float fVar2;
		float fVar3;

		pWVar1 = Wardraft_Soundboard_SoundboardSettings.Get(method);
		if (pWVar1 != null) {
			fVar3 = pWVar1.volume;
			method_00 = Wardraft_Soundboard_Soundboard_TypeInfo;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			this = Wardraft_Soundboard_Soundboard.Curve(method_00);
			if (this != null) {
				fVar2 = distance / pWVar1.maxDistance;
				if (fVar2 < 0.0) {
					fVar2 = 0.0;
				}
				fVar2 = UnityEngine_AnimationCurve.Evaluate(this,fVar2);
				return fVar3 * fVar2;
			}
		}
		ThrowNullReferenceException();
	}

	private static AnimationCurve Curve()
	{
		uint uVar1;
		Wardraft_Soundboard_SoundboardSettings_o *pWVar2;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o **ppUVar3;
		UnityEngine_AnimationCurve_o *pUVar4;
		float fVar5;
		float time;
		UnityEngine_Keyframe_o UStack_a0;
		UnityEngine_Keyframe_o UStack_80;
		UnityEngine_Keyframe_o UStack_60;

		UStack_60.m_Time = 0.0;
		UStack_60.m_Value = 0.0;
		UStack_60.m_InTangent = 0.0;
		UStack_60.m_OutTangent = 0.0;
		UStack_60.m_OutWeight = 0.0;
		UStack_60.m_WeightedMode = 0;
		UStack_60.m_InWeight = 0.0;
		UStack_80.m_Time = 0.0;
		UStack_80.m_Value = 0.0;
		UStack_80.m_InTangent = 0.0;
		UStack_80.m_OutTangent = 0.0;
		UStack_80.m_OutWeight = 0.0;
		UStack_80.m_WeightedMode = 0;
		UStack_80.m_InWeight = 0.0;
		UStack_a0.m_Time = 0.0;
		UStack_a0.m_Value = 0.0;
		UStack_a0.m_InTangent = 0.0;
		UStack_a0.m_OutTangent = 0.0;
		UStack_a0.m_OutWeight = 0.0;
		UStack_a0.m_WeightedMode = 0;
		UStack_a0.m_InWeight = 0.0;
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Soundboard_Soundboard.curve;
		if (pUVar4 != null) {
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pUVar4 = Wardraft_Soundboard_Soundboard.curve;
			}
			return pUVar4;
		}
		pWVar2 = Wardraft_Soundboard_SoundboardSettings.Get(Wardraft_Soundboard_Soundboard_TypeInfo);
		if (pWVar2 != null) {
			fVar5 = pWVar2.fullDistance / pWVar2.maxDistance;
			time = fVar5;
			if (1.0 < fVar5) {
				time = 1.0;
			}
			if (fVar5 < 0.0) {
				time = 0.0;
			}
			UnityEngine_Keyframe.ctor(&UStack_60,0.0,1.0,0.0,0.0);
			fVar5 = -1.0 / (1.0 - time);
			UnityEngine_Keyframe.ctor(&UStack_80,time,1.0,0.0,fVar5);
			UnityEngine_Keyframe.ctor(&UStack_a0,1.0,0.0,fVar5,0.0);
			keys = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,3);
			if (keys != null) {
				uVar1 = *(uint *)(keys + 0x18);
				if (uVar1 != 0) {
					*(ulong *)(keys + 0x34) = CONCAT44(UStack_60.m_OutWeight,UStack_60.m_InWeight);
					*(ulong *)(keys + 0x2c) = CONCAT44(UStack_60.m_WeightedMode,UStack_60.m_OutTangent);
					*(ulong *)(keys + 0x28) = CONCAT44(UStack_60.m_OutTangent,UStack_60.m_InTangent);
					*(undefined8 *)(keys + 0x20) = UStack_60._0_8_;
					if (uVar1 != 1) {
						*(ulong *)(keys + 0x50) = CONCAT44(UStack_80.m_OutWeight,UStack_80.m_InWeight);
						*(ulong *)(keys + 0x48) = CONCAT44(UStack_80.m_WeightedMode,UStack_80.m_OutTangent);
						*(ulong *)(keys + 0x44) = CONCAT44(UStack_80.m_OutTangent,UStack_80.m_InTangent);
						*(undefined8 *)(keys + 0x3c) = UStack_80._0_8_;
						if (2 < uVar1) {
							*(ulong *)(keys + 0x6c) = CONCAT44(UStack_a0.m_OutWeight,UStack_a0.m_InWeight);
							*(ulong *)(keys + 100) = CONCAT44(UStack_a0.m_WeightedMode,UStack_a0.m_OutTangent);
							*(ulong *)(keys + 0x60) = CONCAT44(UStack_a0.m_OutTangent,UStack_a0.m_InTangent);
							*(undefined8 *)(keys + 0x58) = UStack_a0._0_8_;
							pUVar4 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
							UnityEngine_AnimationCurve.ctor(pUVar4,keys);
							if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppUVar3 = &Wardraft_Soundboard_Soundboard.curve;
							*ppUVar3 = pUVar4;
							func_0x026009b8(ppUVar3,pUVar4);
							return pUVar4;
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__float__o *this;
		System_Collections_Generic_Dictionary_int__float__o **ppSVar4;

		Wardraft_Soundboard_Soundboard.lastLocal = -100.0;
		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_float>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_float>__ctor__);
		ppSVar4 = &Wardraft_Soundboard_Soundboard.lastRemote;
		*ppSVar4 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

