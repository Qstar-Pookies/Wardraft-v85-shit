// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct CombatSoundsSelfTest.Heard // TypeDefIndex: 855
{
	// Fields
	public AudioClip clip; // 0x0
	public SoundSet set; // 0x8
	public float blend; // 0x10
	public float volume; // 0x14
	public float time; // 0x18
	public Vector3 pos; // 0x1C
	public string group; // 0x28
	public AudioSource src; // 0x30
}

// Namespace: 
private class CombatSoundsSelfTest.CWorld // TypeDefIndex: 856
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeCombatServer.Client client; // 0x28
	public CombatNetwork core; // 0x30
	public Transform root; // 0x38
	public readonly Dictionary<int, PlayerCombatState> models; // 0x40

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_PlayerCombatState>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>__ctor__);
		this.models = __this_00;
		func_0x026009b8(&this.models,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class CombatSoundsSelfTest.<>c // TypeDefIndex: 857
{
	// Fields
	public static readonly CombatSoundsSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__29_0; // 0x8
	public static Func<AudioClip, string> <>9__32_13; // 0x10
	public static Func<CombatSoundsSelfTest.Heard, string> <>9__32_1; // 0x18
	public static Func<CombatSoundsSelfTest.Heard, string> <>9__32_4; // 0x20
	public static Func<CombatSoundsSelfTest.Heard, string> <>9__32_5; // 0x28
	public static Func<CombatSoundsSelfTest.Heard, bool> <>9__32_10; // 0x30
	public static Func<CombatSoundsSelfTest.Heard, AudioSource> <>9__32_15; // 0x38

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_CombatSoundsSelfTest___c_o *this;
		Wardraft_Dev_CombatSoundsSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_CombatSoundsSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <MakeWorld>b__29_0(int _)
	{
		return 0x0;
	}

	internal string <Test>b__32_13(AudioClip c)
	{
		bool bVar1;
		System_String_o *pSVar2;
		Il2CppObject *arg1;
		float fStack_24;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		pSVar2 = "null";
		if (bVar1) {
			pSVar2 = UnityEngine_Object.get_name(c);
			fStack_24 = UnityEngine_AudioClip.get_length(c);
			fStack_24 = fStack_24 * 1000.0;
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_24);
			pSVar2 = System_String.Format("{0} {1:F0} ms",pSVar2,arg1);
		}
		return pSVar2;
	}

	internal string <Test>b__32_1(CombatSoundsSelfTest.Heard h)
	{
		System_String_o *pSVar1;
		Il2CppObject *arg1;
		float fStack_24;

		if (h.clip != null) {
			pSVar1 = UnityEngine_Object.get_name(h.clip);
			fStack_24 = h.blend;
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_24);
			pSVar1 = System_String.Format("{0} blend {1} {2}",pSVar1,arg1,h.group);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal string <Test>b__32_4(CombatSoundsSelfTest.Heard h)
	{
		UnityEngine_AudioClip_o *pUVar1;
		System_String_o *pSVar2;

		pUVar1 = h.clip;
		if (pUVar1 != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar2 = (*pcRam0000000005e1afe8)(pUVar1);
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	internal string <Test>b__32_5(CombatSoundsSelfTest.Heard h)
	{
		UnityEngine_AudioClip_o *pUVar1;
		System_String_o *pSVar2;

		pUVar1 = h.clip;
		if (pUVar1 != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar2 = (*pcRam0000000005e1afe8)(pUVar1);
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__32_10(CombatSoundsSelfTest.Heard h)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		UnityEngine_AudioClip_o *x;

		x = h.clip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return false;
		}
		if ("glass_" == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar6,uVar7,0);
			uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar6,uVar7);
		}
		if (pSVar1 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar6,uVar7,0);
			uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar6,uVar7);
		}
		if ((pSVar4 == pSVar1) || (pSVar1._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar5 = (long *)FUN_04b03eb8(0);
		if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8))(plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
			uVar3 = (**(code **)(*plVar5 + 0x1c8))(plVar5,pSVar4,pSVar1,0,*(undefined8 *)(*plVar5 + 0x1d0));
			return (bool)uVar3;
		}
		ThrowNullReferenceException();
	}

	internal AudioSource <Test>b__32_15(CombatSoundsSelfTest.Heard h)
	{
		return h.src;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSoundsSelfTest.<>c__DisplayClass23_0 // TypeDefIndex: 858
{
	// Fields
	public SoundSet set; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Since>b__0(CombatSoundsSelfTest.Heard h)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		undefined1 uVar4;
		byte bVar5;
		UnityEngine_AudioClip_array *pUVar6;
		long *plVar7;
		undefined8 *puVar8;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		undefined8 uVar11;
		Il2CppClass *pIVar12;
		long lVar13;
		long lVar14;
		Il2CppClass *pIVar15;
		long lVar16;
		ulong uVar17;
		int *piVar18;
		Wardraft_Audio_SoundSet_o *pWVar19;
		UnityEngine_AudioClip_o *x;

		x = h.clip;
		pWVar19 = this.set;
		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		pMVar2 = Method_System_Linq_Enumerable_Contains<AudioClip>__;
		if (((pWVar19 == null) || (!bVar3)) || (pUVar6 = pWVar19.clips, pUVar6 == null)) {
			return false;
		}
		lVar13 = *(long *)(Method_System_Linq_Enumerable_Contains<AudioClip>__ + 0x38);
		if (lVar13 == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_Contains<AudioClip>__);
			lVar13 = *(long *)(pMVar2 + 0x38);
		}
		lVar13 = *(long *)(lVar13 + 8);
		if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
			lVar13 = func_0x025e34b4(lVar13);
		}
		plVar7 = (long *)func_0x02600b70(pUVar6,lVar13);
		if (plVar7 != (long *)0x0) {
			lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 8);
			if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
				lVar13 = func_0x025e34b4(lVar13);
			}
			lVar14 = *plVar7;
			uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar13) {
						puVar8 = (undefined8 *)(lVar14 + (long)(*piVar18 + 4) * 0x10 + 0x138);
						goto LAB_03162a84;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar13,4);
		LAB_03162a84:
			uVar4 = (*(code *)*puVar8)(plVar7,x,puVar8[1]);
			return (bool)uVar4;
		}
		lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x20);
		if (*(long *)(lVar13 + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(lVar13 + 0x38) == 0) {
				func_0x025e3510(lVar13);
			}
		}
		plVar7 = (long *)func_0x02d31dc0(*(undefined8 *)(*(long *)(lVar13 + 0x38) + 8));
		if (pUVar6 == null) {
			uVar11 = func_0x02600a20(&"source");
			uVar11 = FUN_04e41aec(uVar11,0);
			FUN_02600b5c(uVar11,lVar13);
		}
		pIVar12 = *(Il2CppClass **)(*(long *)(lVar13 + 0x38) + 0x20);
		if (((pIVar12._2).field_0x6d & 1) == 0) {
			pIVar12 = func_0x025e34b4(pIVar12);
		}
		pIVar15 = (pUVar6.obj).klass;
		uVar1._0_1_ = (pIVar15._2).rank;
		uVar1._1_1_ = (pIVar15._2).minimumAlignment;
		uVar17 = (ulong)uVar1;
		if (uVar17 != 0) {
			piVar18 = &((pIVar15._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar12) {
					pVVar9 = pIVar15.vtable + *piVar18;
					goto LAB_0316358c;
				}
				uVar17 = uVar17 - 1;
				piVar18 = piVar18 + 4;
			} while (uVar17 != 0);
		}
		pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,pIVar12,0);
		LAB_0316358c:
		plVar10 = (long *)(*pVVar9.methodPtr)(pUVar6,pVVar9.method);
		do {
			lVar14 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar14 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_031635f4;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_031635f4:
			bVar5 = (*(code *)*puVar8)(plVar10,puVar8[1]);
			if ((bVar5 & 1) == 0) {
				bVar5 = 0;
				break;
			}
			lVar14 = *(long *)(*(long *)(lVar13 + 0x38) + 0x30);
			if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
				lVar14 = func_0x025e34b4(lVar14);
			}
			lVar16 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar14) {
						puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_0316366c;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,lVar14,0);
		LAB_0316366c:
			uVar11 = (*(code *)*puVar8)(plVar10,puVar8[1]);
			lVar14 = **(long **)(lVar13 + 0x38);
			if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
				lVar14 = func_0x025e34b4(lVar14);
			}
			lVar16 = *plVar7;
			uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar14) {
						puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_031636e4;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar14,0);
		LAB_031636e4:
			uVar17 = (*(code *)*puVar8)(plVar7,uVar11,x,puVar8[1]);
		} while ((uVar17 & 1) == 0);
		if (plVar10 != (long *)0x0) {
			lVar13 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
						puVar8 = (undefined8 *)(lVar13 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_03163768;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_03163768:
			(*(code *)*puVar8)(plVar10,puVar8[1]);
		}
		return (bool)(bVar5 & 1);
	}
}

// Namespace: 
[CompilerGenerated]
private struct CombatSoundsSelfTest.<>c__DisplayClass28_0 // TypeDefIndex: 859
{
	// Fields
	public CombatSoundsSelfTest.CWorld w; // 0x0
	public GameObject go; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSoundsSelfTest.<>c__DisplayClass32_0 // TypeDefIndex: 860
{
	// Fields
	public CombatSoundsSelfTest <>4__this; // 0x10
	public Vector3 torsoA; // 0x18
	public Vector3 torsoC; // 0x24
	public Vector3 aOnB; // 0x30
	public Vector3 aOnC; // 0x3C
	public Vector3 aOwn; // 0x48
	public CombatSettings cs; // 0x58
	public Transform head; // 0x60
	public GunData glock; // 0x68
	public Func<AudioSource, bool> <>9__16; // 0x70

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>g__SetOk|0(string what, SoundSet s, string prefix)
	{
		bool ok;
		Il2CppObject *pIVar1;
		System_Func_object__bool__o *__this_00;
		System_Object_array *args;
		long lVar2;
		System_Func_AudioClip__string__o **ppSVar3;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		undefined8 uVar6;
		System_String_o *method_00;
		undefined4 uVar7;
		UnityEngine_AudioClip_array *pUVar8;
		System_Func_AudioClip__string__o *__this_01;
		Wardraft_Dev_CombatSoundsSelfTest_o *__this_02;
		Wardraft_Dev_CombatSoundsSelfTest___c_o *object;
		System_Nullable_float__o SStack_68;

		method_00 = prefix;
		pIVar1 =  func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_1_TypeInfo);
		System_Object.ctor(pIVar1);
		if (pIVar1 == null) goto LAB_02911710;
		pIVar1[1].klass = prefix;
		func_0x026009b8(pIVar1 + 1,prefix);
		if (((s == null) || (pUVar8 = s.clips, pUVar8 == null)) || ((int)pUVar8.Length != 3)) {
			ok = false;
		}
		else {
			__this_00 =  func_0x02600c80(System_Func<AudioClip,_bool>_TypeInfo);
			method_00 = 0x0;
			System_Func<object,_bool>.ctor(__this_00,pIVar1, (longlong) Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_1_<Test>b__12__, 0x0);
			ok = System_Linq_Enumerable.All<object>(pUVar8, __this_00, Method_System_Linq_Enumerable_All<AudioClip>__);
		}
		__this_02 = this.__4__this;
		args = func_0x02600adc(object___TypeInfo,6);
		if (args == null) goto LAB_02911710;
		if ((what != null) && (lVar2 = func_0x02600b70(what,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02911714;
		if ((int)args.Length == 0) goto LAB_0291170c;
		args[0] = what;
		func_0x026009b8(args.m_Items,what);
		pSVar5 = "{0}: {1} clips ({2}), vol {3:F2}, pitch ±{4:F2}, vol -{5:F2}";
		if (s == null) {
			uVar7 = 0;
		}
		else {
			uVar7 = 0;
			if (s.clips != null) {
				uVar7 = (undefined4)s.clips.Length;
			}
		}
		SStack_68._0_4_ = uVar7;
		pIVar1 = func_0x02600b74(int_TypeInfo,&SStack_68);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02911714;
		if ((uint)args.Length < 2) goto LAB_0291170c;
		args[1] = pIVar1;
		func_0x026009b8(args.m_Items + 1,pIVar1);
		pSVar4 = ", ";
		if (s == null) {
		LAB_02911508:
			values =  func_0x02600adc(string___TypeInfo,0);
		}
		else {
			pUVar8 = s.clips;
			if (pUVar8 == null) goto LAB_02911508;
			if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ok = (bool)(ok & pUVar8 != null);
			__this_01 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_13;
			if (__this_01 == null) {
				if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
				__this_01 =  func_0x02600c80(System_Func<AudioClip,_string>_TypeInfo);
				method_00 = 0x0;
				System_Func<object,_object>.ctor(__this_01,object, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<Test>b__32_13__, 0x0);
				ppSVar3 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_13;
				*ppSVar3 = __this_01;
				func_0x026009b8(ppSVar3,__this_01);
			}
			values =  System_Linq_Enumerable.Select<object,_object>(pUVar8, __this_01,  Method_System_Linq_Enumerable_Select<AudioClip,_string>__);
			if (values == null) goto LAB_02911508;
		}
		pSVar4 = System_String.Join(pSVar4,values);
		if (args == null) {
		LAB_02911710:
			ThrowNullReferenceException();
		}
		if ((pSVar4 != null) && (lVar2 = func_0x02600b70(pSVar4,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02911714:
			uVar6 = func_0x02600cac();
			FUN_02600b5c(uVar6,0);
		}
		if (2 < (uint)args.Length) {
			args[2] = pSVar4;
			func_0x026009b8(args.m_Items + 2,pSVar4);
			if (s == null) {
				SStack_68.hasValue = false;
				SStack_68._1_3_ = 0;
				SStack_68.value = 0.0;
			}
			else {
				SStack_68.hasValue = false;
				SStack_68._1_3_ = 0;
				SStack_68.value = 0.0;
				System_Nullable<float>.ctor(&SStack_68,s.volume,Method_System_Nullable<float>__ctor__);
			}
			pIVar1 = func_0x02600b74(System_Nullable<float>_TypeInfo,&SStack_68);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02911714;
			if (3 < (uint)args.Length) {
				args[3] = pIVar1;
				func_0x026009b8(args.m_Items + 3,pIVar1);
				if (s == null) {
					SStack_68.hasValue = false;
					SStack_68._1_3_ = 0;
					SStack_68.value = 0.0;
				}
				else {
					SStack_68.hasValue = false;
					SStack_68._1_3_ = 0;
					SStack_68.value = 0.0;
					System_Nullable<float>.ctor(&SStack_68,s.pitchRandom, Method_System_Nullable<float>__ctor__);
				}
				pIVar1 = func_0x02600b74(System_Nullable<float>_TypeInfo,&SStack_68);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02911714;
				if (4 < (uint)args.Length) {
					args[4] = pIVar1;
					func_0x026009b8(args.m_Items + 4,pIVar1);
					if (s == null) {
						SStack_68.hasValue = false;
						SStack_68._1_3_ = 0;
						SStack_68.value = 0.0;
					}
					else {
						SStack_68.hasValue = false;
						SStack_68._1_3_ = 0;
						SStack_68.value = 0.0;
						System_Nullable<float>.ctor(&SStack_68,s.volumeRandom, Method_System_Nullable<float>__ctor__);
					}
					pIVar1 = func_0x02600b74(System_Nullable<float>_TypeInfo,&SStack_68);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02911714;
					if (5 < (uint)args.Length) {
						args[5] = pIVar1;
						func_0x026009b8(args.m_Items + 5,pIVar1);
						pSVar5 = System_String.Format(pSVar5,args);
						if (__this_02 != null) {
							Wardraft_Dev_CombatSoundsSelfTest.Check(__this_02,ok,pSVar5,method_00);
							return;
						}
						goto LAB_02911710;
					}
				}
			}
		}
		LAB_0291170c:
		ThrowIndexOutOfRangeException();
	}

	internal bool <Test>b__2(CombatSoundsSelfTest.Heard h)
	{
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;

		fVar1 = (h.pos).x;
		uVar2 = (h.pos).y;
		uVar3 = (h.pos).z;
		fVar4 = (this.torsoA).x;
		uVar5 = (this.torsoA).y;
		uVar6 = (this.torsoA).z;
		fVar1 = fVar1 - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar1 * fVar1 + ((float)uVar2 - (float)uVar5) * ((float)uVar2 - (float)uVar5) + ((float)uVar3 - (float)uVar6) * ((float)uVar3 - (float)uVar6)) < 1.0;
	}

	internal bool <Test>b__3(CombatSoundsSelfTest.Heard h)
	{
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;

		fVar1 = (h.pos).x;
		uVar2 = (h.pos).y;
		uVar3 = (h.pos).z;
		fVar4 = (this.torsoC).x;
		uVar5 = (this.torsoC).y;
		uVar6 = (this.torsoC).z;
		fVar1 = fVar1 - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar1 * fVar1 + ((float)uVar2 - (float)uVar5) * ((float)uVar2 - (float)uVar5) + ((float)uVar3 - (float)uVar6) * ((float)uVar3 - (float)uVar6)) < 1.0;
	}

	internal bool <Test>b__6(CombatSoundsSelfTest.Heard h)
	{
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;

		fVar1 = (h.pos).x;
		uVar2 = (h.pos).y;
		uVar3 = (h.pos).z;
		fVar4 = (this.aOnB).x;
		uVar5 = (this.aOnB).y;
		uVar6 = (this.aOnB).z;
		fVar1 = fVar1 - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar1 * fVar1 + ((float)uVar2 - (float)uVar5) * ((float)uVar2 - (float)uVar5) + ((float)uVar3 - (float)uVar6) * ((float)uVar3 - (float)uVar6)) < 1.0;
	}

	internal bool <Test>b__7(CombatSoundsSelfTest.Heard h)
	{
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;

		fVar1 = (h.pos).x;
		uVar2 = (h.pos).y;
		uVar3 = (h.pos).z;
		fVar4 = (this.aOnC).x;
		uVar5 = (this.aOnC).y;
		uVar6 = (this.aOnC).z;
		fVar1 = fVar1 - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar1 * fVar1 + ((float)uVar2 - (float)uVar5) * ((float)uVar2 - (float)uVar5) + ((float)uVar3 - (float)uVar6) * ((float)uVar3 - (float)uVar6)) < 1.0;
	}

	internal bool <Test>b__8(CombatSoundsSelfTest.Heard h)
	{
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		undefined4 uVar5;
		undefined4 uVar6;

		fVar1 = (h.pos).x;
		uVar2 = (h.pos).y;
		uVar3 = (h.pos).z;
		fVar4 = (this.aOwn).x;
		uVar5 = (this.aOwn).y;
		uVar6 = (this.aOwn).z;
		fVar1 = fVar1 - fVar4;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar1 * fVar1 + ((float)uVar2 - (float)uVar5) * ((float)uVar2 - (float)uVar5) + ((float)uVar3 - (float)uVar6) * ((float)uVar3 - (float)uVar6)) < 2.0;
	}

	internal bool <Test>b__9(CombatSoundsSelfTest.Heard h)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		undefined1 uVar4;
		byte bVar5;
		UnityEngine_AudioClip_array *pUVar6;
		long *plVar7;
		undefined8 *puVar8;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		undefined8 uVar11;
		Il2CppClass *pIVar12;
		long lVar13;
		long lVar14;
		Il2CppClass *pIVar15;
		long lVar16;
		ulong uVar17;
		int *piVar18;
		UnityEngine_AudioClip_o *x;
		Wardraft_Audio_SoundSet_o *pWVar19;

		x = h.clip;
		pWVar19 = this.cs.headshotHit;
		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		pMVar2 = Method_System_Linq_Enumerable_Contains<AudioClip>__;
		if (((pWVar19 == null) || (!bVar3)) || (pUVar6 = pWVar19.clips, pUVar6 == null)) {
			return false;
		}
		lVar13 = *(long *)(Method_System_Linq_Enumerable_Contains<AudioClip>__ + 0x38);
		if (lVar13 == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_Contains<AudioClip>__);
			lVar13 = *(long *)(pMVar2 + 0x38);
		}
		lVar13 = *(long *)(lVar13 + 8);
		if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
			lVar13 = func_0x025e34b4(lVar13);
		}
		plVar7 = (long *)func_0x02600b70(pUVar6,lVar13);
		if (plVar7 != (long *)0x0) {
			lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 8);
			if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
				lVar13 = func_0x025e34b4(lVar13);
			}
			lVar14 = *plVar7;
			uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar13) {
						puVar8 = (undefined8 *)(lVar14 + (long)(*piVar18 + 4) * 0x10 + 0x138);
						goto LAB_03162a84;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar13,4);
		LAB_03162a84:
			uVar4 = (*(code *)*puVar8)(plVar7,x,puVar8[1]);
			return (bool)uVar4;
		}
		lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x20);
		if (*(long *)(lVar13 + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(lVar13 + 0x38) == 0) {
				func_0x025e3510(lVar13);
			}
		}
		plVar7 = (long *)func_0x02d31dc0(*(undefined8 *)(*(long *)(lVar13 + 0x38) + 8));
		if (pUVar6 == null) {
			uVar11 = func_0x02600a20(&"source");
			uVar11 = FUN_04e41aec(uVar11,0);
			FUN_02600b5c(uVar11,lVar13);
		}
		pIVar12 = *(Il2CppClass **)(*(long *)(lVar13 + 0x38) + 0x20);
		if (((pIVar12._2).field_0x6d & 1) == 0) {
			pIVar12 = func_0x025e34b4(pIVar12);
		}
		pIVar15 = (pUVar6.obj).klass;
		uVar1._0_1_ = (pIVar15._2).rank;
		uVar1._1_1_ = (pIVar15._2).minimumAlignment;
		uVar17 = (ulong)uVar1;
		if (uVar17 != 0) {
			piVar18 = &((pIVar15._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar12) {
					pVVar9 = pIVar15.vtable + *piVar18;
					goto LAB_0316358c;
				}
				uVar17 = uVar17 - 1;
				piVar18 = piVar18 + 4;
			} while (uVar17 != 0);
		}
		pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,pIVar12,0);
		LAB_0316358c:
		plVar10 = (long *)(*pVVar9.methodPtr)(pUVar6,pVVar9.method);
		do {
			lVar14 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar14 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_031635f4;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_031635f4:
			bVar5 = (*(code *)*puVar8)(plVar10,puVar8[1]);
			if ((bVar5 & 1) == 0) {
				bVar5 = 0;
				break;
			}
			lVar14 = *(long *)(*(long *)(lVar13 + 0x38) + 0x30);
			if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
				lVar14 = func_0x025e34b4(lVar14);
			}
			lVar16 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar14) {
						puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_0316366c;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,lVar14,0);
		LAB_0316366c:
			uVar11 = (*(code *)*puVar8)(plVar10,puVar8[1]);
			lVar14 = **(long **)(lVar13 + 0x38);
			if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
				lVar14 = func_0x025e34b4(lVar14);
			}
			lVar16 = *plVar7;
			uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar14) {
						puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_031636e4;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar14,0);
		LAB_031636e4:
			uVar17 = (*(code *)*puVar8)(plVar7,uVar11,x,puVar8[1]);
		} while ((uVar17 & 1) == 0);
		if (plVar10 != (long *)0x0) {
			lVar13 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
						puVar8 = (undefined8 *)(lVar13 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_03163768;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_03163768:
			(*(code *)*puVar8)(plVar10,puVar8[1]);
		}
		return (bool)(bVar5 & 1);
	}

	internal void <Test>g__Pass|14(float side, bool own)
	{
		UnityEngine_LayerMask_o mask;
		UnityEngine_Vector3_StaticFields *pUVar1;
		Wardraft_Weapons_Bullet_o *pWVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Weapons_ShotContext_o WStack_a0;

		WStack_a0.canDamage = false;
		WStack_a0._33_7_ = 0;
		WStack_a0.gun = 0x0;
		WStack_a0.data = 0x0;
		WStack_a0.origin.y = 0.0;
		WStack_a0.origin.z = 0.0;
		WStack_a0.sequence = 0;
		WStack_a0._18_2_ = 0;
		WStack_a0.origin.x = 0.0;
		if (this.head != null) {
			UVar10 = UnityEngine_Transform.get_right(this.head);
			if (this.head != null) {
				UVar11 = UnityEngine_Transform.get_position(this.head);
				if (this.head != null) {
					UVar12 = UnityEngine_Transform.get_forward(this.head);
					if (this.head != null) {
						UVar13 = UnityEngine_Transform.get_position(this.head);
						if (this.head != null) {
							UVar14 = UnityEngine_Transform.get_forward(this.head);
							if (this.glock != null) {
								fVar3 = UVar10.x * side;
								fVar4 = UVar10.y * side;
								fVar5 = UVar10.z * side;
								pWVar2 = this.glock.bulletPrefab;
								fVar8 = fVar3 + UVar11.x + UVar12.x * 25.0;
								fVar7 = fVar4 + UVar11.y + UVar12.y * 25.0;
								fVar6 = fVar5 + UVar11.z + UVar12.z * 25.0;
								fVar3 = (fVar3 + (UVar13.x - UVar14.x * 5.0)) - fVar8;
								UVar10.y = (fVar4 + (UVar13.y - UVar14.y * 5.0)) - fVar7;
								UVar10.z = (fVar5 + (UVar13.z - UVar14.z * 5.0)) - fVar6;
								UVar10.x = fVar3;
								rotation = UnityEngine_Quaternion.LookRotation(UVar10);
								if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar11.y = fVar7;
								UVar11.x = fVar8;
								UVar11.z = fVar6;
								pWVar2 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar2,UVar11,rotation,8,  Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar4 = SQRT(UVar10.z * UVar10.z + fVar3 * fVar3 + UVar10.y * UVar10.y);
								if (fVar4 <= 1e-05) {
									pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar3 = (pUVar1.zeroVector).x;
									fVar5 = (pUVar1.zeroVector).y;
									fVar4 = (pUVar1.zeroVector).z;
								}
								else {
									fVar3 = fVar3 / fVar4;
									fVar5 = UVar10.y / fVar4;
									fVar4 = UVar10.z / fVar4;
								}
								if (this.glock != null) {
									fVar9 = this.glock.bulletSpeed;
									mask = UnityEngine_LayerMask.op_Implicit(0);
									WStack_a0.sequence = 0;
									WStack_a0._18_2_ = 0;
									WStack_a0.origin.x = 0.0;
									WStack_a0.gun = 0x0;
									WStack_a0.canDamage = false;
									WStack_a0._33_7_ = 0;
									WStack_a0.origin.y = 0.0;
									WStack_a0.origin.z = 0.0;
									WStack_a0.data = this.glock;
									func_0x026009b8(&WStack_a0);
									WStack_a0.origin.x = fVar8;
									WStack_a0.origin.z = fVar6;
									WStack_a0.origin.y = fVar7;
									WStack_a0.canDamage = own;
									if (pWVar2 != null) {
										UVar12.z = fVar4 * fVar9;
										UVar12.y = fVar5 * fVar9;
										UVar12.x = fVar3 * fVar9;
										Wardraft_Weapons_Bullet.Launch(pWVar2,UVar12,0.2,mask,&WStack_a0);
										return;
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

	internal bool <Test>b__16(AudioSource s)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		undefined1 uVar4;
		byte bVar5;
		UnityEngine_AudioClip_array *pUVar6;
		UnityEngine_AudioClip_o *x;
		long *plVar7;
		undefined8 *puVar8;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		undefined8 uVar11;
		Il2CppClass *pIVar12;
		long lVar13;
		long lVar14;
		Il2CppClass *pIVar15;
		long lVar16;
		ulong uVar17;
		int *piVar18;
		Wardraft_Audio_SoundSet_o *pWVar19;

		if (s != null) {
			bVar3 = UnityEngine_AudioSource.get_isPlaying(s);
			if (!bVar3) {
				return false;
			}
			x = UnityEngine_AudioSource.get_clip(s);
			if (this.cs != null) {
				pWVar19 = this.cs.hitmarker;
				if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				pMVar2 = Method_System_Linq_Enumerable_Contains<AudioClip>__;
				if (((pWVar19 == null) || (!bVar3)) || (pUVar6 = pWVar19.clips, pUVar6 == null)) {
					return false;
				}
				lVar13 = *(long *)(Method_System_Linq_Enumerable_Contains<AudioClip>__ + 0x38);
				if (lVar13 == 0) {
					func_0x025e3510(Method_System_Linq_Enumerable_Contains<AudioClip>__);
					lVar13 = *(long *)(pMVar2 + 0x38);
				}
				lVar13 = *(long *)(lVar13 + 8);
				if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
					lVar13 = func_0x025e34b4(lVar13);
				}
				plVar7 = (long *)func_0x02600b70(pUVar6,lVar13);
				if (plVar7 != (long *)0x0) {
					lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 8);
					if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
						lVar13 = func_0x025e34b4(lVar13);
					}
					lVar14 = *plVar7;
					uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
						do {
							if (*(long *)(piVar18 + -2) == lVar13) {
								puVar8 = (undefined8 *)(lVar14 + (long)(*piVar18 + 4) * 0x10 + 0x138);
								goto LAB_03162a84;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar13,4);
		LAB_03162a84:
					uVar4 = (*(code *)*puVar8)(plVar7,x,puVar8[1]);
					return (bool)uVar4;
				}
				lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x20);
				if (*(long *)(lVar13 + 0x38) == 0) {
					func_0x02600a0c(&System_IDisposable_TypeInfo);
					func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
					if (*(long *)(lVar13 + 0x38) == 0) {
						func_0x025e3510(lVar13);
					}
				}
				plVar7 = (long *)func_0x02d31dc0(*(undefined8 *)(*(long *)(lVar13 + 0x38) + 8));
				if (pUVar6 == null) {
					uVar11 = func_0x02600a20(&"source");
					uVar11 = FUN_04e41aec(uVar11,0);
					FUN_02600b5c(uVar11,lVar13);
				}
				pIVar12 = *(Il2CppClass **)(*(long *)(lVar13 + 0x38) + 0x20);
				if (((pIVar12._2).field_0x6d & 1) == 0) {
					pIVar12 = func_0x025e34b4(pIVar12);
				}
				pIVar15 = (pUVar6.obj).klass;
				uVar1._0_1_ = (pIVar15._2).rank;
				uVar1._1_1_ = (pIVar15._2).minimumAlignment;
				uVar17 = (ulong)uVar1;
				if (uVar17 != 0) {
					piVar18 = &((pIVar15._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar12) {
							pVVar9 = pIVar15.vtable + *piVar18;
							goto LAB_0316358c;
						}
						uVar17 = uVar17 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar17 != 0);
				}
				pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,pIVar12,0);
		LAB_0316358c:
				plVar10 = (long *)(*pVVar9.methodPtr)(pUVar6,pVVar9.method);
				do {
					lVar14 = *plVar10;
					uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar8 = (undefined8 *)(lVar14 + (long)*piVar18 * 0x10 + 0x138);
								goto LAB_031635f4;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_031635f4:
					bVar5 = (*(code *)*puVar8)(plVar10,puVar8[1]);
					if ((bVar5 & 1) == 0) {
						bVar5 = 0;
						break;
					}
					lVar14 = *(long *)(*(long *)(lVar13 + 0x38) + 0x30);
					if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
						lVar14 = func_0x025e34b4(lVar14);
					}
					lVar16 = *plVar10;
					uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
						do {
							if (*(long *)(piVar18 + -2) == lVar14) {
								puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
								goto LAB_0316366c;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar10,lVar14,0);
		LAB_0316366c:
					uVar11 = (*(code *)*puVar8)(plVar10,puVar8[1]);
					lVar14 = **(long **)(lVar13 + 0x38);
					if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
						lVar14 = func_0x025e34b4(lVar14);
					}
					lVar16 = *plVar7;
					uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
						do {
							if (*(long *)(piVar18 + -2) == lVar14) {
								puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
								goto LAB_031636e4;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar14,0);
		LAB_031636e4:
					uVar17 = (*(code *)*puVar8)(plVar7,uVar11,x,puVar8[1]);
				} while ((uVar17 & 1) == 0);
				if (plVar10 != (long *)0x0) {
					lVar13 = *plVar10;
					uVar17 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
								puVar8 = (undefined8 *)(lVar13 + (long)*piVar18 * 0x10 + 0x138);
								goto LAB_03163768;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_03163768:
					(*(code *)*puVar8)(plVar10,puVar8[1]);
				}
				return (bool)(bVar5 & 1);
			}
		}
		ThrowNullReferenceException();
	}

	internal float <Test>b__11(AudioClip c)
	{
		Wardraft_Audio_SoundSet_o *pWVar1;
		float fVar2;

		if (c != null) {
			fVar2 = UnityEngine_AudioClip.get_length(c);
			if ((this.cs != null) && (pWVar1 = this.cs.hitmarker, pWVar1 != null)) {
				return fVar2 / (pWVar1.pitch * (1.0 - pWVar1.pitchRandom));
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSoundsSelfTest.<>c__DisplayClass32_1 // TypeDefIndex: 861
{
	// Fields
	public string prefix; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__12(AudioClip c)
	{
		bool bVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *pSVar7;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar1) {
			return false;
		}
		pSVar7 = this.prefix;
		if (pSVar7 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
			uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar5,uVar6);
		}
		if (pSVar7 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar5,uVar6,0);
			uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar5,uVar6);
		}
		if ((pSVar3 == pSVar7) || (pSVar7._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar4 = (long *)FUN_04b03eb8(0);
		if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
			uVar2 = (**(code **)(*plVar4 + 0x1c8))(plVar4,pSVar3,pSVar7,0,*(undefined8 *)(*plVar4 + 0x1d0));
			return (bool)uVar2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSoundsSelfTest.<Shoot>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 862
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSoundsSelfTest.CWorld w; // 0x20
	public int targetActor; // 0x28
	public int hitbox; // 0x2C
	public GunData gun; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *p;
		Il2CppObject *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		int iVar2;
		Wardraft_Weapons_GunData_o *data;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o direction;

		bVar1 = false;
		if (this.__1__state == 1) {
			iVar2 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((this.w == null) || (__this_00 = this.w.models, __this_00 == null)) {
				ThrowNullReferenceException(0,method);
			}
			method_00 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
			p =  System_Collections_Generic_Dictionary<int,_object>.get_Item(__this_00, this.targetActor,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			iVar2 = this.hitbox;
			if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo);
			}
			UVar6 = Wardraft_Dev_CombatSoundsSelfTest.HitboxCenter(p,iVar2,method_00);
			fVar5 = UVar6.x + 0.0;
			fVar3 = UVar6.y + 0.05;
			fVar4 = UVar6.z + -2.5;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			data = this.gun;
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			origin.y = fVar3;
			origin.x = fVar5;
			origin.z = fVar4;
			direction.y = UVar6.y - fVar3;
			direction.x = UVar6.x - fVar5;
			direction.z = UVar6.z - fVar4;
			Wardraft_Weapons_Gun.FireTestBullet(data,origin,direction,0);
			__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_01,0.35);
			this.__2__current = __this_01;
			func_0x026009b8(&this.__2__current,__this_01);
			iVar2 = 1;
			bVar1 = true;
		}
		this.__1__state = iVar2;
		return bVar1;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSoundsSelfTest_<Shoot>d__31_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSoundsSelfTest.<Test>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 863
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSoundsSelfTest <>4__this; // 0x20
	private CombatSoundsSelfTest.<>c__DisplayClass32_0 <>8__1; // 0x28
	private SurfaceAudio <sa>5__2; // 0x30
	private CombatNetwork <oldMain>5__3; // 0x38
	private CombatFeedback <feedback>5__4; // 0x40
	private bool <addedFeedback>5__5; // 0x48
	private CombatSoundsSelfTest.CWorld <A>5__6; // 0x50
	private CombatSoundsSelfTest.CWorld <B>5__7; // 0x58
	private CombatSoundsSelfTest.CWorld <C>5__8; // 0x60
	private int <m>5__9; // 0x68
	private int <bodyHp>5__10; // 0x6C
	private int <head0>5__11; // 0x70
	private int <body0>5__12; // 0x74
	private MethodInfo <onHit>5__13; // 0x78
	private float <gap>5__14; // 0x80
	private int <maxAtOnce>5__15; // 0x84
	private int <cutOff>5__16; // 0x88
	private List<CombatSoundsSelfTest.Heard> <w1>5__17; // 0x90
	private List<CombatSoundsSelfTest.Heard> <w2>5__18; // 0x98
	private int <i>5__19; // 0xA0
	private float <t0>5__20; // 0xA4

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		long lVar1;
		UnityEngine_Vector2_o *pUVar2;
		Il2CppType *pIVar3;
		UnityEngine_Object_o *x;
		bool bVar4;
		byte bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		Wardraft_Audio_SurfaceAudio_o *pWVar9;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Weapons_GunData_o **ppWVar10;
		System_Reflection_FieldInfo_o *left;
		Wardraft_Dev_FakeCombatServer_o *__this_01;
		System_Int32_array *everyone;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_o *pWVar11;
		Wardraft_Combat_CombatNetwork_o **ppWVar12;
		Wardraft_Combat_ScreenFx_o *x_00;
		Wardraft_Audio_SurfaceAudio_c *__this_02;
		System_Func_CombatSoundsSelfTest_Heard__bool__o *pSVar13;
		System_Action_AudioSource__SoundSet__o *pSVar14;
		UnityEngine_Application_LogCallback_o *pUVar15;
		System_Collections_Generic_List_string__o *pSVar16;
		System_Collections_Generic_IEnumerable_string__o *pSVar17;
		System_String_o *pSVar18;
		UnityEngine_Transform_o *pUVar19;
		Il2CppObject *arg2;
		System_String_o *pSVar20;
		Il2CppObject *pIVar21;
		Wardraft_Dev_CombatSoundsSelfTest_c *pWVar22;
		System_Func_CombatSoundsSelfTest_Heard__string__o **ppSVar23;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o *__this_03;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *pSVar24;
		UnityEngine_Component_o *__this_04;
		Wardraft_Combat_PlayerCombatState_o *pWVar25;
		Wardraft_Combat_CombatFeedback_c *__this_05;
		System_Collections_IEnumerator_o *pSVar26;
		System_Func_CombatSoundsSelfTest_Heard__bool__o **ppSVar27;
		System_Type_o *pSVar28;
		System_Collections_Generic_List_object__o *__this_06;
		Wardraft_Dev_CombatSoundsSelfTest_o *__this_07;
		UnityEngine_AudioClip_o *c;
		System_Object_array *pSVar29;
		long lVar30;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o *pSVar31;
		System_Func_CombatSoundsSelfTest_Heard__AudioSource__o **ppSVar32;
		System_Collections_Generic_IEnumerable_TResult__o *source;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar33;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o *pSVar34;
		System_Func_T__TResult__o *__this_08;
		Il2CppObject *pIVar35;
		undefined8 uVar36;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *pMVar37;
		MethodInfo *in_x3;
		MethodInfo *pMVar38;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		Wardraft_Dev_CombatSoundsSelfTest_StaticFields *pWVar39;
		UnityEngine_Vector2_StaticFields *pUVar40;
		UnityEngine_Vector3_StaticFields *pUVar41;
		Wardraft_Combat_CombatSettings_o *pWVar42;
		Wardraft_Audio_SoundSet_o *pWVar43;
		System_Collections_Generic_List_CombatSoundsSelfTest_CWorld__o *pSVar44;
		Wardraft_Dev_CombatSoundsSelfTest_o *__this_09;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar45;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar46;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar47;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar48;
		System_Text_StringBuilder_o *pSVar49;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_o **ppWVar50;
		Wardraft_Combat_CombatSettings_o **ppWVar51;
		Wardraft_Audio_SurfaceAudio_o **ppWVar52;
		Wardraft_Weapons_GunData_o *x_01;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_o **ppWVar53;
		Wardraft_Combat_CombatNetwork_o *pWVar54;
		UnityEngine_Object_o *pUVar55;
		Wardraft_Dev_CombatSoundsSelfTest___c__DisplayClass32_0_o **ppWVar56;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_o **ppWVar57;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o **ppSVar58;
		UnityEngine_Transform_o **ppUVar59;
		System_Func_CombatSoundsSelfTest_Heard__AudioSource__o *__this_10;
		Wardraft_Dev_CombatSoundsSelfTest___c__DisplayClass32_0_o *pWVar60;
		System_Text_StringBuilder_o **ppSVar61;
		Wardraft_Dev_CombatSoundsSelfTest___c_o *pWVar62;
		UnityEngine_AudioClip_array *source_00;
		Wardraft_Combat_CombatFeedback_o **ppWVar63;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o **ppSVar64;
		System_Reflection_MethodInfo_o *pSVar65;
		Wardraft_Combat_CombatFeedback_o *pWVar66;
		System_Func_AudioSource__bool__o *__this_11;
		System_Func_CombatSoundsSelfTest_Heard__string__o *pSVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		undefined8 uVar72;
		undefined8 uVar73;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o UVar74;
		UnityEngine_Vector3_o position;
		undefined1 auStack_1a0 [36];
		int iStack_17c;
		undefined1 auStack_178 [36];
		int iStack_154;
		undefined1 auStack_150 [36];
		int iStack_12c;
		float afStack_128 [3];
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		int iStack_ec;
		float fStack_e8;
		undefined2 uStack_e4;
		undefined1 auStack_e0 [8];
		int iStack_d8;
		int iStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		System_String_o *pSStack_b8;
		UnityEngine_Object_o *pUStack_b0;
		System_Collections_Generic_List_T__o *pSStack_a8;
		int iStack_a0;
		long lStack_98;

		lVar1 = tpidr_el0;
		lStack_98 = *(long *)(lVar1 + 0x28);
		iStack_ec = 0;
		fStack_e8 = 0.0;
		uStack_e4._0_1_ = 0;
		uStack_e4._1_1_ = false;
		pSStack_a8 = 0x0;
		iStack_a0 = 0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		if (10 < (uint)this.__1__state) {
			bVar6 = false;
			goto LAB_02915db4;
		}
		__this_09 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar60 =  func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_TypeInfo, method);
			System_Object.ctor(pWVar60);
			ppWVar56 = &this.__8__1;
			*ppWVar56 = pWVar60;
			func_0x026009b8(ppWVar56,pWVar60);
			if (*ppWVar56 != null) {
				(*ppWVar56).__4__this = this.__4__this;
				func_0x026009b8();
				if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar39 = Wardraft_Dev_CombatSoundsSelfTest_TypeInfo.static_fields;
				pWVar39._Running_k__BackingField = true;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar39 = Wardraft_Dev_CombatSoundsSelfTest_TypeInfo.static_fields;
				}
				pWVar45 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
				pWVar39.keepSanity = pWVar45.HitSanityChecks;
				pWVar45.HitSanityChecks = false;
				if (__this_09 != null) {
					pSVar34 = __this_09.heard;
					__this_09.failures = 0;
					if (pSVar34 != null) {
						iVar7 = pSVar34._size;
						pSVar34._size = 0;
						pSVar34._version = pSVar34._version + 1;
						if (0 < iVar7) {
							System_Array.Clear(pSVar34._items,0,iVar7);
						}
						pSVar16 = __this_09.errors;
						if (pSVar16 != null) {
							iVar7 = pSVar16._size;
							pSVar16._size = 0;
							pSVar16._version = pSVar16._version + 1;
							if (0 < iVar7) {
								System_Array.Clear(pSVar16._items,0,iVar7);
							}
							pSVar49 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
							System_Text_StringBuilder.ctor(pSVar49,"=== Combat sounds self-test ===\n");
							ppSVar61 = &__this_09.report;
							*ppSVar61 = pSVar49;
							func_0x026009b8(ppSVar61,pSVar49);
							pWVar60 = *ppWVar56;
							pWVar42 = Wardraft_Combat_CombatSettings.Get();
							if (pWVar60 != null) {
								ppWVar51 = &pWVar60.cs;
								*ppWVar51 = pWVar42;
								func_0x026009b8(ppWVar51,pWVar42);
								if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar9 = Wardraft_Audio_SurfaceAudio.Get();
								ppWVar52 = &this._sa_5__2;
								*ppWVar52 = pWVar9;
								func_0x026009b8(ppWVar52,pWVar9);
								pSVar14 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
								System_Action<object,_object>.ctor(pSVar14,__this_09, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_OnPlayed__, 0x0);
								Wardraft_Audio_SfxPool.add_Played(pSVar14);
								pUVar15 =  func_0x02600c80(UnityEngine_Application_LogCallback_TypeInfo);
								UnityEngine_Application_LogCallback.ctor(pUVar15,__this_09, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_OnLog__);
								if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Application.add_logMessageReceived(pUVar15);
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this._oldMain_5__3 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
								func_0x026009b8();
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar66 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<CombatFeedback>__);
								ppWVar63 = &this._feedback_5__4;
								*ppWVar63 = pWVar66;
								func_0x026009b8(ppWVar63,pWVar66);
								bVar6 = UnityEngine_Object.op_Equality(*ppWVar63,null);
								this._addedFeedback_5__5 = bVar6;
								if (bVar6) {
									__this_00 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(__this_00,"__CombatSoundsTest_Feedback");
									if (__this_00 == null) goto LAB_029154c8;
									pWVar66 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<CombatFeedback>__);
									*ppWVar63 = pWVar66;
									func_0x026009b8(ppWVar63,pWVar66);
								}
								if (*ppWVar56 != null) {
									ppWVar10 = &(*ppWVar56).glock;
									*ppWVar10 = 0x0;
									func_0x026009b8(ppWVar10,0);
									if (*ppSVar61 != null) {
										System_Text_StringBuilder.AppendLine(*ppSVar61,"7. Assets");
										pWVar60 = *ppWVar56;
										if ((pWVar60 != null) && (pWVar60.cs != null)) {
											Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__SetOk_0(pWVar60,"hitmarker",pWVar60.cs.hitmarker, "Hitmarker_",in_x4);
											pWVar60 = *ppWVar56;
											if ((pWVar60 != null) && (pWVar60.cs != null)) {
												Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__SetOk_0(pWVar60,"hurt (burn ticks)",pWVar60.cs.hurt, "Hurt_",in_x4);
												pWVar60 = *ppWVar56;
												if ((pWVar60 != null) && (pWVar60.cs != null)) {
													Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__SetOk_0(pWVar60,"hit taken",pWVar60.cs.hitTaken, "HitTaken_",in_x4);
													pWVar60 = *ppWVar56;
													if ((pWVar60 != null) && (pWVar60.cs != null)) {
														Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__SetOk_0(pWVar60,"hit taken (kill)",pWVar60.cs.hitTakenKill, "HitTakenKill_",in_x4);
														pWVar60 = *ppWVar56;
														if ((pWVar60 != null) && (pWVar60.cs != null)) {
															Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__SetOk_0(pWVar60,"bullet crack + whiz",pWVar60.cs.whiz, "BulletCrack_",in_x4);
															pWVar60 = *ppWVar56;
															pWVar9 = *ppWVar52;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar6 = UnityEngine_Object.op_Inequality(pWVar9, 0x0);
															pWVar43 = 0x0;
															if (bVar6) {
																if (*ppWVar52 == null) goto LAB_029154c8;
																pWVar43 = (*ppWVar52).fleshImpact;
															}
															if (pWVar60 != null) {
																pSVar20 = "BulletFlesh_";
																Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__SetOk_0(pWVar60,"flesh impact",pWVar43,"BulletFlesh_",in_x4);
																pIVar3 = Wardraft_Combat_CombatSettings_var;
																if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																pSVar28 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
																if (pSVar28 != null) {
																	left = System_Type.GetField(pSVar28,"headshot");
																	bVar6 = System_Reflection_FieldInfo.op_Equality(left,null);
																	Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,"the headshot sound setting is gone (headshots = kill sound)", pSVar20);
																	if (*ppWVar56 != null) {
																		x_01 = (*ppWVar56).glock;
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar6 = UnityEngine_Object.op_Inequality(x_01, 0x0);
																		Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,"Glock data found", pSVar20);
																		__this_01 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
																		Wardraft_Dev_FakeCombatServer.ctor(__this_01);
																		__this_09.server = __this_01;
																		func_0x026009b8(&__this_09.server,__this_01);
																		everyone = func_0x02600adc(int___TypeInfo,3);
																		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(everyone, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
																		UVar74.z = 5000.0;
																		UVar74.x = 5000.0;
																		UVar74.y = 300.0;
																		pWVar11 = Wardraft_Dev_CombatSoundsSelfTest.MakeWorld(__this_09,"A",1,UVar74, everyone,in_x4);
																		ppWVar53 = &this._A_5__6;
																		*ppWVar53 = pWVar11;
																		func_0x026009b8(ppWVar53);
																		origin.z = 5000.0;
																		origin.x = 5100.0;
																		origin.y = 300.0;
																		pWVar11 = Wardraft_Dev_CombatSoundsSelfTest.MakeWorld(__this_09,"B",2,origin, everyone,in_x4);
																		ppWVar57 = &this._B_5__7;
																		*ppWVar57 = pWVar11;
																		func_0x026009b8(ppWVar57,pWVar11);
																		origin_00.z = 5000.0;
																		origin_00.x = 5200.0;
																		origin_00.y = 300.0;
																		pWVar11 = Wardraft_Dev_CombatSoundsSelfTest.MakeWorld(__this_09,"C",3,origin_00, everyone,in_x4);
																		ppWVar50 = &this._C_5__8;
																		*ppWVar50 = pWVar11;
																		func_0x026009b8(ppWVar50,pWVar11);
																		pWVar11 = *ppWVar53;
																		if ((((pWVar11 != null) && (*ppWVar57 != null)) && (*ppWVar50 != null)) && (pWVar47 = (*ppWVar50).client, pWVar47 != null)) {
																			pWVar48 = (*ppWVar57).client;
																			pWVar46 = pWVar11.client;
																			pWVar47.Connected = true;
																			if ((pWVar48 != null) && (pWVar48.Connected = true, pWVar46 != null))
																			{
																				pWVar46.Connected = true;
																				pWVar54 = pWVar11.core;
																				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				ppWVar12 = &Wardraft_Combat_CombatNetwork_TypeInfo. static_fields._Main_k__BackingField;
																				*ppWVar12 = pWVar54;
																				func_0x026009b8(ppWVar12,pWVar54);
																				if (*ppWVar53 != null) {
																					Wardraft_Combat_CombatNetwork. TestLandedOnly = (*ppWVar53).core;
																					func_0x026009b8();
																					pIVar21 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																					UnityEngine_WaitForSeconds.ctor(pIVar21,0.4);
																					this.__2__current = pIVar21;
																					func_0x026009b8(&this.__2__current,pIVar21);
																					bVar6 = true;
																					this.__1__state = 1;
																					goto LAB_02915db4;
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
								}
							}
						}
					}
				}
			}
			goto LAB_029154c8;
		case 1:
			this.__1__state = -1;
			if ((__this_09 != null) && (__this_09.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_09.report,"1. A shoots B in the body (A = this machine)");
				if (__this_09.heard != null)
				{
					this._m_5__9 = __this_09.heard._size;
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_02 = Wardraft_Audio_SurfaceAudio_TypeInfo;
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						__this_02 = func_0x02600b6c();
					}
					if (this.__8__1 != null) {
						bVar6 = true;
						pSVar26 = Wardraft_Dev_CombatSoundsSelfTest.Shoot(__this_02,this._A_5__6,2,1, this.__8__1.glock,in_x5);
						this.__2__current = pSVar26;
						func_0x026009b8(&this.__2__current,pSVar26);
						this.__1__state = 2;
						goto LAB_02915db4;
					}
				}
			}
			goto LAB_029154c8;
		case 2:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) goto LAB_029154c8;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitmarker,in_x3);
			if (this.__8__1 == null) goto LAB_029154c8;
			iVar7 = Wardraft_Combat_WeaponDamage.Compute(this.__8__1.glock,0,1,2.5);
			this._bodyHp_5__10 = 100 - iVar7;
			if ((this._B_5__7 == null) || (pWVar54 = this._B_5__7.core, pWVar54 == null)) goto LAB_029154c8;
			iVar8 = pWVar54._LocalHealth_k__BackingField;
			auStack_e0._0_4_ = iVar8;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			afStack_128[0] = (float)this._bodyHp_5__10;
			pIVar35 = func_0x02600b74(int_TypeInfo,afStack_128);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format("B took the hit (HP {0}, expected {1} = 100 - the active profile's pistol body damage)",pIVar21,pIVar35);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar8 == 100 - iVar7,pSVar20,pMVar38);
			if (pSVar34 == null) goto LAB_029154c8;
			if ((pSVar34._size == 1) && (System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar34,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__), fStack_d0 == 0.0)) {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar34,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				bVar6 = System_String.op_Equality(pSStack_b8,"UI");
			}
			else {
				bVar6 = false;
			}
			auStack_e0._0_4_ = pSVar34._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
			}
			pSVar18 = "A hears ONE hitmarker, 2D, UI group (2B: was Feedback) ({0}: {1})";
			pSVar20 = ", ";
			pSVar67 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_1;
			if (pSVar67 == null) {
				if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
				}
				pWVar62 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
				pSVar67 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_string>_TypeInfo);
				System_Func<CombatSoundsSelfTest_Heard,_object>.ctor(pSVar67,pWVar62, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<Test>b__32_1__, 0x0);
				ppSVar23 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_1;
				*ppSVar23 = pSVar67;
				func_0x026009b8(ppSVar23,pSVar67);
			}
			pSVar17 =  System_Linq_Enumerable.Select<CombatSoundsSelfTest_Heard,_object>(pSVar34, pSVar67,  Method_System_Linq_Enumerable_Select<CombatSoundsSelfTest_Heard,_string>__);
			pSVar20 = System_String.Join(pSVar20,pSVar17);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format(pSVar18,pIVar21,pSVar20);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			if (this._sa_5__2 == null) goto LAB_029154c8;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,this._sa_5__2.fleshImpact,pMVar38);
			if ((this._A_5__6 == null) || (pSVar24 = this._A_5__6.models, pSVar24 == null)) goto LAB_029154c8;
			pWVar60 = this.__8__1;
			pMVar38 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
			pWVar25 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar24,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo);
			}
			UVar74 = Wardraft_Dev_CombatSoundsSelfTest.HitboxCenter(pWVar25,1,pMVar38);
			if (pWVar60 == null) goto LAB_029154c8;
			(pWVar60.torsoA).x = UVar74.x;
			(pWVar60.torsoA).y = UVar74.y;
			(pWVar60.torsoA).z = UVar74.z;
			if ((this._C_5__8 == null) || (pSVar24 = this._C_5__8.models, pSVar24 == null)) goto LAB_029154c8;
			pWVar60 = this.__8__1;
			pMVar38 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
			pWVar25 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar24,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			UVar74 = Wardraft_Dev_CombatSoundsSelfTest.HitboxCenter(pWVar25,1,pMVar38);
			if (pWVar60 == null) goto LAB_029154c8;
			(pWVar60.torsoC).x = UVar74.x;
			(pWVar60.torsoC).y = UVar74.y;
			(pWVar60.torsoC).z = UVar74.z;
			pWVar60 = this.__8__1;
			pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
			System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar60, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__2__,null);
			pSVar33 = System_Linq_Enumerable.Where<CombatSoundsSelfTest_Heard>(pSVar34, pSVar13,  Method_System_Linq_Enumerable_Where<CombatSoundsSelfTest_Heard>__);
			pSVar31 =  FUN_03181f18(pSVar33, Method_System_Linq_Enumerable_ToList<CombatSoundsSelfTest_Heard>__);
			pWVar60 = this.__8__1;
			pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
			System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar60, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__3__,null);
			pSVar33 = System_Linq_Enumerable.Where<CombatSoundsSelfTest_Heard>(pSVar34, pSVar13,  Method_System_Linq_Enumerable_Where<CombatSoundsSelfTest_Heard>__);
			__this_03 =  FUN_03181f18(pSVar33, Method_System_Linq_Enumerable_ToList<CombatSoundsSelfTest_Heard>__);
			if (pSVar31 == null) goto LAB_029154c8;
			if ((pSVar31._size == 1) && (System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__), fStack_d0 == 1.0)) {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				bVar6 = System_String.op_Equality(pSStack_b8,"Impacts");
			}
			else {
				bVar6 = false;
			}
			auStack_e0._0_4_ = pSVar31._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
			}
			pSVar18 = "flesh impact on the shooter's machine: ONCE, 3D at B's torso, Gunshots group ({0}, {1}; the victim's confirmation doesn't repeat it)";
			pSVar20 = ", ";
			pSVar67 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_4;
			if (pSVar67 == null) {
				if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
				}
				pWVar62 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
				pSVar67 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_string>_TypeInfo);
				System_Func<CombatSoundsSelfTest_Heard,_object>.ctor(pSVar67,pWVar62, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<Test>b__32_4__, 0x0);
				ppSVar23 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_4;
				*ppSVar23 = pSVar67;
				func_0x026009b8(ppSVar23,pSVar67);
			}
			pSVar17 =  System_Linq_Enumerable.Select<CombatSoundsSelfTest_Heard,_object>(pSVar31, pSVar67,  Method_System_Linq_Enumerable_Select<CombatSoundsSelfTest_Heard,_string>__);
			pSVar20 = System_String.Join(pSVar20,pSVar17);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format(pSVar18,pIVar21,pSVar20);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			if (__this_03 == null) goto LAB_029154c8;
			iVar7 = __this_03._size;
			if (iVar7 == 1) {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,__this_03,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				iVar7 = __this_03._size;
				bVar6 = fStack_d0 == 1.0;
			}
			else {
				bVar6 = false;
			}
			auStack_e0._0_4_ = iVar7;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = System_String.Format("bystander C's machine plays the flesh impact at B's body too ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			if (pSVar34 == null) goto LAB_029154c8;
			fVar69 = (float)pSVar34._size;
			afStack_128[0] = fVar69;
			pIVar21 = func_0x02600b74(int_TypeInfo,afStack_128);
			pSVar20 = System_String.Format("flesh sounds in total: shooter + bystander = 2 ({0}; the victim has the hurt sound instead)",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,fVar69 == 2.8026e-45,pSVar20,pMVar38);
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitTaken,pMVar38), pSVar34 == null)) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,pSVar34._size == 0,"no hit-taken sound on this machine (B got hit, not A)",pMVar38);
			if (__this_09.report == null) goto LAB_029154c8;
			__this_07 =  System_Text_StringBuilder.AppendLine(__this_09.report,"2. B shoots A (A = this machine gets hit)");
			if (__this_09.heard == null) goto LAB_029154c8;
			this._m_5__9 = __this_09.heard._size;
			if (this.__8__1 == null) goto LAB_029154c8;
			pSVar26 = Wardraft_Dev_CombatSoundsSelfTest.Shoot(__this_07,this._B_5__7,1,1,this.__8__1.glock,in_x5);
			this.__2__current = pSVar26;
			func_0x026009b8(&this.__2__current,pSVar26);
			iVar7 = 3;
			goto code_r0x029154a8;
		case 3:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) goto LAB_029154c8;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitTaken,in_x3);
			if ((this._A_5__6 == null) || (pWVar54 = this._A_5__6.core, pWVar54 == null)) goto LAB_029154c8;
			iVar7 = pWVar54._LocalHealth_k__BackingField;
			iVar8 = this._bodyHp_5__10;
			auStack_e0._0_4_ = iVar7;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			afStack_128[0] = (float)this._bodyHp_5__10;
			pIVar35 = func_0x02600b74(int_TypeInfo,afStack_128);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format("A took the hit (HP {0}, expected {1})",pIVar21,pIVar35);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar7 == iVar8,pSVar20,pMVar38);
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x_00 = Wardraft_Combat_ScreenFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar6) {
				if (x_00 == null) goto LAB_029154c8;
				if (x_00.indicator <= 0.1) goto code_r0x029138ec;
				fVar69 = (x_00.hurtDir).x;
				fVar71 = (x_00.hurtDir).y;
				bVar6 = 0.9 < fVar69 * fVar69 + fVar71 * fVar71;
			}
			else {
		code_r0x029138ec:
				bVar6 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			pSVar20 = "A sees the hit direction marker ({0:F2}, dir {1})";
			fVar69 = -1.0;
			if (bVar4) {
				if (x_00 == null) goto LAB_029154c8;
				fVar69 = x_00.indicator;
			}
			auStack_e0._0_4_ = fVar69;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_e0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar4) {
				if (x_00 == null) goto LAB_029154c8;
				pUVar2 = &x_00.hurtDir;
				pUVar40 = (UnityEngine_Vector2_StaticFields *)&x_00.hurtDir;
			}
			else {
				pUVar40 = UnityEngine_Vector2_TypeInfo.static_fields;
				pUVar2 = &pUVar40.zeroVector;
			}
			auStack_e0._4_4_ = pUVar2.y;
			auStack_e0._0_4_ = (pUVar40.zeroVector).x;
			pIVar35 = func_0x02600b74(UnityEngine_Vector2_TypeInfo,auStack_e0);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format(pSVar20,pIVar21,pIVar35);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar69 = Wardraft_Combat_CombatFeedback.HurtFlashStrength(0x1e,false);
			fVar71 = Wardraft_Combat_CombatFeedback.HurtFlashStrength(0xf,false);
			fVar70 = Wardraft_Combat_CombatFeedback.HurtFlashStrength(10,true);
			fStack_114 = fVar71;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_114);
			fStack_118 = fVar69;
			pIVar35 = func_0x02600b74(float_TypeInfo,&fStack_118);
			fStack_11c = fVar70;
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_11c);
			pSVar20 = System_String.Format("edge flash scales with damage: 15 dmg {0:F2} < 30 dmg {1:F2} < kill {2:F2}",pIVar21,pIVar35,arg2);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,fVar71 < fVar69 && fVar69 < fVar70,pSVar20,arg2);
			uStack_e4._0_1_ = 0;
			uStack_e4._1_1_ = false;
			fStack_e8 = 0.0;
			pSStack_a8 = 0x0;
			iStack_a0 = 0;
			pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar36._0_4_ = (pUVar41.oneVector).x;
			uVar36._4_4_ = (pUVar41.oneVector).y;
			fVar69 = (pUVar41.oneVector).z;
			afStack_128[1]._0_1_ = (byte)uStack_e4;
			afStack_128[1]._1_1_ = uStack_e4._1_1_;
			afStack_128[0] = fStack_e8;
			auStack_e0 = (undefined1  [8])pSStack_a8;
			iStack_d8 = iStack_a0;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_150._0_4_ = 0;
			auStack_150._4_4_ = 0;
			auStack_150[0xe] = 2;
			auStack_150[0xf] = true;
			auStack_150._8_4_ = afStack_128[0];
			auStack_150[0xc] = afStack_128[1]._0_1_;
			auStack_150[0xd] = afStack_128[1]._1_1_;
			auStack_150._28_8_ = auStack_e0;
			iStack_12c = iStack_d8;
			auStack_150._16_8_ = uVar36;
			auStack_150._24_4_ = fVar69;
			bVar6 = Wardraft_Combat_CombatFeedback.ShowsIndicator(auStack_150);
			bVar4 = false;
			if (!bVar6) {
				uStack_e4._0_1_ = 0;
				uStack_e4._1_1_ = false;
				fStack_e8 = 0.0;
				pSStack_a8 = 0x0;
				iStack_a0 = 0;
				pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar72._0_4_ = (pUVar41.oneVector).x;
				uVar72._4_4_ = (pUVar41.oneVector).y;
				fVar69 = (pUVar41.oneVector).z;
				afStack_128[1]._0_1_ = (byte)uStack_e4;
				afStack_128[1]._1_1_ = uStack_e4._1_1_;
				afStack_128[0] = fStack_e8;
				auStack_e0 = (undefined1  [8])pSStack_a8;
				iStack_d8 = iStack_a0;
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_178[0xe] = 3;
				auStack_178[0xf] = false;
				auStack_178._8_4_ = afStack_128[0];
				auStack_178[0xc] = afStack_128[1]._0_1_;
				auStack_178[0xd] = afStack_128[1]._1_1_;
				auStack_178._28_8_ = auStack_e0;
				auStack_178._0_4_ = 0;
				auStack_178._4_4_ = 2;
				iStack_154 = iStack_d8;
				auStack_178._16_8_ = uVar72;
				auStack_178._24_4_ = fVar69;
				bVar6 = Wardraft_Combat_CombatFeedback.ShowsIndicator(auStack_178);
				if (bVar6) {
					bVar4 = false;
				}
				else {
					uStack_e4._0_1_ = 0;
					uStack_e4._1_1_ = false;
					fStack_e8 = 0.0;
					pSStack_a8 = 0x0;
					iStack_a0 = 0;
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar73._0_4_ = (pUVar41.oneVector).x;
					uVar73._4_4_ = (pUVar41.oneVector).y;
					fVar69 = (pUVar41.oneVector).z;
					afStack_128[1]._0_1_ = (byte)uStack_e4;
					afStack_128[1]._1_1_ = uStack_e4._1_1_;
					afStack_128[0] = fStack_e8;
					auStack_e0 = (undefined1  [8])pSStack_a8;
					iStack_d8 = iStack_a0;
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					auStack_1a0._0_4_ = 0;
					auStack_1a0._4_4_ = 2;
					auStack_1a0[0xe] = 2;
					auStack_1a0[0xf] = false;
					auStack_1a0._8_4_ = afStack_128[0];
					auStack_1a0[0xc] = afStack_128[1]._0_1_;
					auStack_1a0[0xd] = afStack_128[1]._1_1_;
					auStack_1a0._28_8_ = auStack_e0;
					iStack_17c = iStack_d8;
					auStack_1a0._16_8_ = uVar73;
					auStack_1a0._24_4_ = fVar69;
					bVar4 = Wardraft_Combat_CombatFeedback.ShowsIndicator(auStack_1a0);
				}
			}
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar4,"no direction marker for own damage / fire; enemy grenade gets one",arg2);
			if (pSVar34 == null) goto LAB_029154c8;
			if ((pSVar34._size == 1) && (System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar34,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__), fStack_d0 == 0.0)) {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar34,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				bVar6 = System_String.op_Equality(pSStack_b8,"UI");
			}
			else {
				bVar6 = false;
			}
			auStack_e0._0_4_ = pSVar34._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
			}
			pSVar18 = "A hears ONE hit-taken thump, 2D, UI group ({0}: {1})";
			pSVar20 = ", ";
			pSVar67 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_5;
			if (pSVar67 == null) {
				if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
				}
				pWVar62 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
				pSVar67 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_string>_TypeInfo);
				System_Func<CombatSoundsSelfTest_Heard,_object>.ctor(pSVar67,pWVar62, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<Test>b__32_5__, 0x0);
				ppSVar23 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_5;
				*ppSVar23 = pSVar67;
				func_0x026009b8(ppSVar23,pSVar67);
			}
			pSVar17 =  System_Linq_Enumerable.Select<CombatSoundsSelfTest_Heard,_object>(pSVar34, pSVar67,  Method_System_Linq_Enumerable_Select<CombatSoundsSelfTest_Heard,_string>__);
			pSVar20 = System_String.Join(pSVar20,pSVar17);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format(pSVar18,pIVar21,pSVar20);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitmarker,pMVar38), pSVar34 == null)) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,pSVar34._size == 0,"no hitmarker on this machine (B shot, not A)",pMVar38);
			if (this._sa_5__2 == null) goto LAB_029154c8;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,this._sa_5__2.fleshImpact,pMVar38);
			if ((this._A_5__6 == null) || (pSVar24 = this._A_5__6.models, pSVar24 == null)) goto LAB_029154c8;
			pWVar60 = this.__8__1;
			__this_04 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar24,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			if ((__this_04 == null) || (pUVar19 = UnityEngine_Component.get_transform(__this_04), pUVar19 == null)) goto LAB_029154c8;
			UVar74 = UnityEngine_Transform.get_position(pUVar19);
			if (pWVar60 == null) goto LAB_029154c8;
			(pWVar60.aOwn).x = UVar74.x;
			(pWVar60.aOwn).y = UVar74.y;
			(pWVar60.aOwn).z = UVar74.z;
			if ((this._B_5__7 == null) || (pSVar24 = this._B_5__7.models, pSVar24 == null)) goto LAB_029154c8;
			pWVar60 = this.__8__1;
			pMVar37 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
			pWVar25 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar24,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo);
			}
			UVar74 = Wardraft_Dev_CombatSoundsSelfTest.HitboxCenter(pWVar25,1,pMVar37);
			if (pWVar60 == null) goto LAB_029154c8;
			(pWVar60.aOnB).x = UVar74.x;
			(pWVar60.aOnB).y = UVar74.y;
			(pWVar60.aOnB).z = UVar74.z;
			if ((this._C_5__8 == null) || (pSVar24 = this._C_5__8.models, pSVar24 == null)) goto LAB_029154c8;
			pWVar60 = this.__8__1;
			pMVar37 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
			pWVar25 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar24,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
			UVar74 = Wardraft_Dev_CombatSoundsSelfTest.HitboxCenter(pWVar25,1,pMVar37);
			if (pWVar60 == null) goto LAB_029154c8;
			(pWVar60.aOnC).x = UVar74.x;
			(pWVar60.aOnC).y = UVar74.y;
			(pWVar60.aOnC).z = UVar74.z;
			if (pSVar34 == null) goto LAB_029154c8;
			if (pSVar34._size == 2) {
				pWVar60 = this.__8__1;
				pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
				pMVar38 = 0x0;
				System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar60, (longlong) Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__6__, 0x0);
				iVar7 = FUN_03168ec4(pSVar34,pSVar13, Method_System_Linq_Enumerable_Count<CombatSoundsSelfTest_Heard>__);
				if (iVar7 == 1) {
					pWVar60 = this.__8__1;
					pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
					pMVar38 = 0x0;
					System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar60, (longlong) Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__7__, 0x0);
					iVar7 = FUN_03168ec4(pSVar34,pSVar13, Method_System_Linq_Enumerable_Count<CombatSoundsSelfTest_Heard>__);
					if (iVar7 == 1) {
						pWVar60 = this.__8__1;
						pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
						pMVar38 = 0x0;
						System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar60, (longlong) Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__8__, 0x0);
						bVar5 = FUN_031522e8(pSVar34,pSVar13, Method_System_Linq_Enumerable_Any<CombatSoundsSelfTest_Heard>__);
						bVar5 = bVar5 ^ 1;
						goto code_r0x02914f08;
					}
				}
				bVar5 = 0;
			}
			else {
				bVar5 = 0;
			}
		code_r0x02914f08:
			auStack_e0._0_4_ = pSVar34._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = System_String.Format("flesh on the shooter B's + bystander C's machines, NOT on the victim A's (A hears the hurt sound; {0})",pIVar21);
			if (__this_09 == null) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,(bool)(bVar5 & 1),pSVar20,pMVar38);
			if (__this_09.report == null) goto LAB_029154c8;
			System_Text_StringBuilder.AppendLine(__this_09.report,"3. A headshots B");
			if (__this_09.heard == null) goto LAB_029154c8;
			this._m_5__9 = __this_09.heard._size;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_05 = Wardraft_Combat_CombatFeedback_TypeInfo;
			this._head0_5__11 = Wardraft_Combat_CombatFeedback._HeadHitSounds_k__BackingField;
			if ((__this_05._2).cctor_finished == 0) {
				func_0x02600b6c();
				__this_05 = Wardraft_Combat_CombatFeedback_TypeInfo;
			}
			this._body0_5__12 = __this_05.static_fields._BodyHitSounds_k__BackingField;
			if (this.__8__1 == null) goto LAB_029154c8;
			pSVar26 = Wardraft_Dev_CombatSoundsSelfTest.Shoot(__this_05,this._A_5__6,2,0, this.__8__1.glock,in_x5);
			this.__2__current = pSVar26;
			func_0x026009b8(&this.__2__current,pSVar26);
			iVar7 = 4;
			break;
		case 4:
			this.__1__state = -1;
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar21,0.2);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			this.__1__state = 5;
			goto code_r0x02915db0;
		case 5:
			this.__1__state = -1;
			if (((this._B_5__7 == null) || (pWVar54 = this._B_5__7.core, pWVar54 == null)) || (__this_09 == null)) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,pWVar54._LocalDead_k__BackingField,"B is dead (headshot = kill)",in_x3);
			if ((((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.killConfirm,in_x3), pSVar34 == null)) || ((this.__8__1 == 0x0 || (pWVar42 = this.__8__1.cs, pWVar42 == null)))) goto LAB_029154c8;
			iVar7 = pSVar34._size;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.killConfirm,in_x3);
			if (pSVar34 == null) goto LAB_029154c8;
			auStack_e0._0_4_ = pSVar34._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = System_String.Format("kill sound plays once ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar7 == 1,pSVar20,in_x3);
			pSVar33 = System_Linq_Enumerable.Skip<CombatSoundsSelfTest_Heard>(__this_09.heard, this._m_5__9,  Method_System_Linq_Enumerable_Skip<CombatSoundsSelfTest_Heard>__);
			pWVar60 = this.__8__1;
			pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
			pMVar38 = 0x0;
			System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar60, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__9__,null);
			pSVar33 = System_Linq_Enumerable.Where<CombatSoundsSelfTest_Heard>(pSVar33,pSVar13,  Method_System_Linq_Enumerable_Where<CombatSoundsSelfTest_Heard>__);
			pSVar34 =  FUN_03181f18(pSVar33, Method_System_Linq_Enumerable_ToList<CombatSoundsSelfTest_Heard>__);
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (pWVar43 = pWVar42.headshotHitLayer, pWVar43 == null)) goto LAB_029154c8;
			if ((pWVar43.clips == null) || (pWVar43.clips.Length == 0))
			{
				pSVar31 = 0x0;
			}
			else {
				pSVar31 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar43,pMVar38);
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_CombatFeedback._HeadHitSounds_k__BackingField - this._head0_5__11 == 1) {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = Wardraft_Combat_CombatFeedback._BodyHitSounds_k__BackingField == this._body0_5__12;
			}
			else {
				bVar6 = false;
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_e0._0_4_ = Wardraft_Combat_CombatFeedback._HeadHitSounds_k__BackingField - this._head0_5__11;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			afStack_128[0] = (float)(Wardraft_Combat_CombatFeedback. _BodyHitSounds_k__BackingField - this._body0_5__12);
			pIVar35 = func_0x02600b74(int_TypeInfo,afStack_128);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format("ONE headshot sound, no body tick ({0} head / {1} body)",pIVar21,pIVar35);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			if (pSVar34 == null) goto LAB_029154c8;
			if ((pSVar34._size == 1) && (System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar34,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__), fStack_d0 == 0.0)) {
				if (pSVar31 == null) {
					bVar6 = true;
				}
				else {
					if (pSVar31._size != 1) goto code_r0x02914830;
					System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
					bVar6 = fStack_d0 == 0.0;
				}
			}
			else {
		code_r0x02914830:
				bVar6 = false;
			}
			auStack_e0._0_4_ = pSVar34._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = "headshot tick heard once, 2D ({0} tick, {1})";
			pSVar18 = "no layer";
			if (pSVar31 != null) {
				iStack_ec = pSVar31._size;
				pSVar18 = System_Int32.ToString((int)&iStack_ec);
				pSVar18 = System_String.Concat(pSVar18," layer");
			}
			pMVar38 = 0x0;
			pSVar20 = System_String.Format(pSVar20,pIVar21,pSVar18);
			if (__this_09 == null) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			pSVar33 = System_Linq_Enumerable.Skip<CombatSoundsSelfTest_Heard>(__this_09.heard, this._m_5__9,  Method_System_Linq_Enumerable_Skip<CombatSoundsSelfTest_Heard>__);
			if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
			}
			pSVar13 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_10;
			if (pSVar13 == null) {
				if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo);
				}
				pWVar62 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
				pSVar13 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
				pMVar38 = 0x0;
				System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(pSVar13,pWVar62, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<Test>b__32_10__, 0x0);
				ppSVar27 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_10;
				*ppSVar27 = pSVar13;
				func_0x026009b8(ppSVar27,pSVar13);
			}
			bVar5 = FUN_031522e8(pSVar33,pSVar13, Method_System_Linq_Enumerable_Any<CombatSoundsSelfTest_Heard>__);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,(bool)(~bVar5 & 1),"no glass headshot ding",pMVar38);
			if (__this_09.report == null) goto LAB_029154c8;
			pMVar37 = 0x0;
			System_Text_StringBuilder.AppendLine(__this_09.report,"4. Bullets passing your head");
			pWVar60 = this.__8__1;
			pUVar19 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pMVar37);
			if (pWVar60 == null) goto LAB_029154c8;
			ppUVar59 = &pWVar60.head;
			*ppUVar59 = pUVar19;
			func_0x026009b8(ppUVar59,pUVar19);
			if (this.__8__1 == null) goto LAB_029154c8;
			pUVar19 = this.__8__1.head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar37 = 0x0;
			bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
			if (bVar6) {
				Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,false,"no local player head in the scene (whiz needs it)",pMVar38);
				goto code_r0x02915158;
			}
			if (__this_09.heard == null) goto LAB_029154c8;
			this._m_5__9 = __this_09.heard._size;
			if (this.__8__1 == null) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__Pass_14(this.__8__1,0.3,false,pMVar37);
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar21,0.25);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			iVar7 = 6;
			break;
		case 6:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) goto LAB_029154c8;
			pWVar43 = pWVar42.whiz;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar43,in_x3);
			this._w1_5__17 = pSVar34;
			func_0x026009b8();
			if (__this_09.heard == null) goto LAB_029154c8;
			this._m_5__9 = __this_09.heard._size;
			if (this.__8__1 == null) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__Pass_14(this.__8__1,1.5,false,pWVar43);
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar21,0.25);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			iVar7 = 7;
			break;
		case 7:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) goto LAB_029154c8;
			pWVar43 = pWVar42.whiz;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar43,in_x3);
			this._w2_5__18 = pSVar34;
			func_0x026009b8();
			if (__this_09.heard == null) goto LAB_029154c8;
			this._m_5__9 = __this_09.heard._size;
			if (this.__8__1 == null) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0.<Test>g__Pass_14(this.__8__1,0.3,true,pWVar43);
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar21,0.25);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			iVar7 = 8;
		code_r0x029154a8:
			bVar6 = true;
			this.__1__state = iVar7;
			goto LAB_02915db4;
		case 8:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) goto LAB_029154c8;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.whiz,in_x3);
			ppSVar58 = &this._w1_5__17;
			pSVar31 = *ppSVar58;
			if (pSVar31 == null) goto LAB_029154c8;
			if (pSVar31._size == 1) {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				if (fStack_d0 == 1.0) {
					if (*ppSVar58 == null) goto LAB_029154c8;
					System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,*ppSVar58,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
					bVar6 = System_String.op_Equality(pSStack_b8,"Guns");
					if (bVar6) {
						if (*ppSVar58 == null) goto LAB_029154c8;
						System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,*ppSVar58,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
						fVar70 = fStack_bc;
						fVar71 = fStack_c0;
						fVar69 = fStack_c4;
						if ((this.__8__1 == null) || (pUVar19 = this.__8__1.head, pUVar19 == null)) goto LAB_029154c8;
						UVar74 = UnityEngine_Transform.get_position(pUVar19);
						fVar69 = fVar69 - UVar74.x;
						fVar71 = fVar71 - UVar74.y;
						fVar70 = fVar70 - UVar74.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = SQRT(fVar70 * fVar70 + fVar69 * fVar69 + fVar71 * fVar71) < 0.5;
						goto code_r0x02914300;
					}
				}
				bVar6 = false;
			}
			else {
				bVar6 = false;
			}
		code_r0x02914300:
			if (*ppSVar58 == null) goto LAB_029154c8;
			auStack_e0._0_4_ = (*ppSVar58)._size;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = "0.3 m pass: ONE crack/whiz, 3D at the closest point, Gunshots group ({0}{1})";
			pSVar31 = *ppSVar58;
			if (pSVar31 == null) goto LAB_029154c8;
			pSVar18 = "";
			if (0 < pSVar31._size) {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				if (auStack_e0 == (undefined1  [8])0x0) goto LAB_029154c8;
				pSVar18 = UnityEngine_Object.get_name(auStack_e0);
				if (*ppSVar58 == null) goto LAB_029154c8;
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,*ppSVar58,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				if ((this.__8__1 == null) || (pUVar19 = this.__8__1.head, pUVar19 == null)) goto LAB_029154c8;
				UVar74 = UnityEngine_Transform.get_position(pUVar19);
				fVar70 = fStack_c4 - UVar74.x;
				fVar71 = fStack_c0 - UVar74.y;
				fVar69 = fStack_bc - UVar74.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_e0._0_4_ = SQRT(fVar69 * fVar69 + fVar70 * fVar70 + fVar71 * fVar71);
				pIVar35 = func_0x02600b74(float_TypeInfo,auStack_e0);
				pSVar18 = System_String.Format(", {0}, {1:F2} m from the head",pSVar18,pIVar35);
			}
			pMVar38 = 0x0;
			pSVar20 = System_String.Format(pSVar20,pIVar21,pSVar18);
			if (__this_09 == null) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38);
			ppSVar64 = &this._w2_5__18;
			if (*ppSVar64 == null) goto LAB_029154c8;
			iVar7 = (*ppSVar64)._size;
			auStack_e0._0_4_ = iVar7;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = System_String.Format("1.5 m pass: one crack/whiz ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar7 == 1,pSVar20,pMVar38);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar69 = Wardraft_Combat_CombatFeedback.WhizVolume(0.3);
			fVar71 = Wardraft_Combat_CombatFeedback.WhizVolume(1.5);
			pSVar31 = *ppSVar58;
			if (pSVar31 == null) goto LAB_029154c8;
			if (pSVar31._size == 1) {
				if (*ppSVar64 == null) goto LAB_029154c8;
				if ((*ppSVar64)._size != 1) goto code_r0x02914608;
				if (fVar69 <= fVar71) {
					bVar6 = false;
				}
				else {
					if ((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) goto LAB_029154c8;
					fVar70 = 1.5 / pWVar42.whizDistance;
					bVar6 = fVar70 < 0.0;
					if (1.0 < fVar70) {
						fVar70 = 1.0;
					}
					fVar70 = 1.0 - fVar70;
					if (bVar6) {
						fVar70 = 1.0;
					}
					fVar68 = fVar70;
					if (1.0 < fVar70) {
						fVar68 = 1.0;
					}
					if (fVar70 < 0.0) {
						fVar68 = 0.0;
					}
					if (0.01 <= ABS(fVar71 - (pWVar42.whizFarVolume + (1.0 - pWVar42.whizFarVolume) * fVar68))) goto code_r0x02914608;
					System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
					fVar70 = fStack_cc;
					if (*ppSVar64 == null) goto LAB_029154c8;
					System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,*ppSVar64,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
					bVar6 = fStack_cc < fVar70;
				}
			}
			else {
		code_r0x02914608:
				bVar6 = false;
			}
			pSVar29 = func_0x02600adc(object___TypeInfo,4);
			auStack_e0._0_4_ = fVar69;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_e0);
			if (pSVar29 == null) goto LAB_029154c8;
			if ((pIVar21 != null) && (lVar30 = func_0x02600b70(pIVar21,(((pSVar29.obj).klass)._1).element_class), lVar30 == 0))
			{
		LAB_02915dfc:
				uVar36 = func_0x02600cac();
				FUN_02600b5c(uVar36,0);
			}
			if ((int)pSVar29.Length == 0) {
		LAB_02915df4:
				ThrowIndexOutOfRangeException();
			}
			pSVar29[0] = pIVar21;
			func_0x026009b8(pSVar29.m_Items,pIVar21);
			afStack_128[0] = fVar71;
			pIVar21 = func_0x02600b74(float_TypeInfo,afStack_128);
			if ((pIVar21 != null) && (lVar30 = func_0x02600b70(pIVar21,(((pSVar29.obj).klass)._1).element_class), lVar30 == 0)) goto LAB_02915dfc;
			if ((uint)pSVar29.Length < 2) goto LAB_02915df4;
			pSVar29[1] = pIVar21;
			func_0x026009b8(pSVar29.m_Items + 1,pIVar21);
			pSVar20 = "closer = louder: scale {0:F2} at 0.3 m vs {1:F2} at 1.5 m (played {2:F2} vs {3:F2})";
			pSVar31 = *ppSVar58;
			if (pSVar31 == null) goto LAB_029154c8;
			if (pSVar31._size < 1) {
				fVar69 = 0.0;
			}
			else {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				fVar69 = fStack_cc;
			}
			auStack_e0._0_4_ = fVar69;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_e0);
			if ((pIVar21 != null) && (lVar30 = func_0x02600b70(pIVar21,(((pSVar29.obj).klass)._1).element_class), lVar30 == 0)) goto LAB_02915dfc;
			if ((uint)pSVar29.Length < 3) goto LAB_02915df4;
			pSVar29[2] = pIVar21;
			func_0x026009b8(pSVar29.m_Items + 2,pIVar21);
			pSVar31 = *ppSVar64;
			if (pSVar31 == null) goto LAB_029154c8;
			if (pSVar31._size < 1) {
				fVar69 = 0.0;
			}
			else {
				System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31,0,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
				fVar69 = fStack_cc;
			}
			auStack_e0._0_4_ = fVar69;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_e0);
			if ((pIVar21 != null) && (lVar30 = func_0x02600b70(pIVar21,(((pSVar29.obj).klass)._1).element_class), lVar30 == 0)) goto LAB_02915dfc;
			if ((uint)pSVar29.Length < 4) goto LAB_02915df4;
			pSVar29[3] = pIVar21;
			func_0x026009b8(pSVar29.m_Items + 3,pIVar21);
			pSVar20 = System_String.Format(pSVar20,pSVar29);
			if ((__this_09 == null) || (Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,bVar6,pSVar20,pMVar38), pSVar34 == null)) goto LAB_029154c8;
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,pSVar34._size == 0,"your own bullet never whizzes at you",pMVar38);
			*ppSVar58 = 0x0;
			func_0x026009b8(ppSVar58,0);
			*ppSVar64 = 0x0;
			func_0x026009b8(ppSVar64,0);
		code_r0x02915158:
			if (__this_09.report == null) goto LAB_029154c8;
			System_Text_StringBuilder.AppendLine(__this_09.report,"5. Hitmarkers at 950 rpm");
			pIVar3 = Wardraft_Combat_CombatFeedback_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar28 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
			if (pSVar28 == null) goto LAB_029154c8;
			in_x3 = 0x0;
			pSVar65 = System_Type.GetMethod(pSVar28,"OnHitLanded",0x24);
			this._onHit_5__13 = pSVar65;
			func_0x026009b8();
			if (__this_09.heard == null) goto LAB_029154c8;
			iVar7 = __this_09.heard._size;
			this._maxAtOnce_5__15 = 0;
			this._cutOff_5__16 = 0;
			this._gap_5__14 = 0.06315789;
			this._m_5__9 = iVar7;
			__this_06 =  func_0x02600c80(System_Collections_Generic_List<AudioSource>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_06, Method_System_Collections_Generic_List<AudioSource>__ctor__);
			iVar7 = 0;
			this._i_5__19 = 0;
			while (iVar7 < 0xc) {
				fVar69 = UnityEngine_Time.get_realtimeSinceStartup();
				this._t0_5__20 = fVar69;
				if ((((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) || (pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitmarker,in_x3), pSVar34 == null)) goto LAB_029154c8;
				if (pSVar34._size < 1) {
					pUVar55 = 0x0;
				}
				else {
					System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar34, pSVar34._size + -1,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
					pUVar55 = pUStack_b0;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar38 = 0x0;
				bVar6 = UnityEngine_Object.op_Inequality(pUVar55,null);
				if (bVar6) {
					if (pUVar55 == null) goto LAB_029154c8;
					bVar6 = UnityEngine_AudioSource.get_isPlaying(pUVar55);
					if (!bVar6) goto LAB_029155b4;
					c = UnityEngine_AudioSource.get_clip(pUVar55);
					if ((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) goto LAB_029154c8;
					pWVar43 = pWVar42.hitmarker;
					if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = Wardraft_Dev_CombatSoundsSelfTest.IsIn(c,pWVar43,pMVar38);
				}
				else {
		LAB_029155b4:
					bVar6 = false;
				}
				pSVar65 = this._onHit_5__13;
				pWVar66 = this._feedback_5__4;
				pSVar29 = func_0x02600adc(object___TypeInfo,2);
				auStack_e0 = (undefined1  [8])((ulong)auStack_e0 & 0xffffffffffffff00);
				pIVar21 = func_0x02600b74(Wardraft_Combat_HitZone_TypeInfo,auStack_e0);
				if (pSVar29 == null) goto LAB_029154c8;
				if ((pIVar21 != null) && (lVar30 = func_0x02600b70(pIVar21,(((pSVar29.obj).klass)._1).element_class), lVar30 == 0)) goto LAB_02915dfc;
				if ((int)pSVar29.Length == 0) goto LAB_02915df4;
				pSVar29[0] = pIVar21;
				func_0x026009b8(pSVar29.m_Items,pIVar21);
				if (pSVar65 == null) goto LAB_029154c8;
				in_x3 = 0x0;
				System_Reflection_MethodBase.Invoke(pSVar65,pWVar66,pSVar29);
				if ((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) goto LAB_029154c8;
				pSVar31 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitmarker,in_x3);
				if (bVar6 != false) {
					if (pSVar31 == null) goto LAB_029154c8;
					if (pSVar34._size < pSVar31._size) {
						System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.get_Item(auStack_e0,pSVar31, pSVar31._size + -1,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_get_Item__);
						x = pUStack_b0;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(x,pUVar55);
						if (bVar6) {
							iStack_ec = this._cutOff_5__16;
							this._cutOff_5__16 = iStack_ec + 1;
						}
					}
				}
				if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_10 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_15;
				if (__this_10 == null) {
					if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar62 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
					__this_10 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_AudioSource>_TypeInfo);
					in_x3 = 0x0;
					System_Func<CombatSoundsSelfTest_Heard,_object>.ctor(__this_10,pWVar62, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<Test>b__32_15__, 0x0);
					ppSVar32 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__32_15;
					*ppSVar32 = __this_10;
					func_0x026009b8(ppSVar32,__this_10);
				}
				source = System_Linq_Enumerable.Select<CombatSoundsSelfTest_Heard,_object>(pSVar31, __this_10,  Method_System_Linq_Enumerable_Select<CombatSoundsSelfTest_Heard,_AudioSource>__);
				pSVar33 = System_Linq_Enumerable.Distinct<object>(source,  Method_System_Linq_Enumerable_Distinct<AudioSource>__);
				pWVar60 = this.__8__1;
				if (pWVar60 == null) goto LAB_029154c8;
				__this_11 = pWVar60.__9__16;
				if (__this_11 == null) {
					__this_11 =  func_0x02600c80(System_Func<AudioSource,_bool>_TypeInfo);
					in_x3 = 0x0;
					System_Func<object,_bool>.ctor(__this_11,pWVar60, (longlong) Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__16__, 0x0);
					pWVar60.__9__16 = __this_11;
					func_0x026009b8(&pWVar60.__9__16,__this_11);
				}
				iVar8 = System_Linq_Enumerable.Count<object>(pSVar33,__this_11, Method_System_Linq_Enumerable_Count<AudioSource>__);
				iVar7 = this._maxAtOnce_5__15;
				if (this._maxAtOnce_5__15 <= iVar8) {
					iVar7 = iVar8;
				}
				this._maxAtOnce_5__15 = iVar7;
		code_r0x02915808:
				fVar69 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar69 - this._t0_5__20 < this._gap_5__14) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 9;
					goto LAB_02915dac;
				}
				iStack_ec = this._i_5__19;
				iVar7 = iStack_ec + 1;
				this._i_5__19 = iVar7;
			}
			if (((this.__8__1 == null) || (pWVar42 = this.__8__1.cs, pWVar42 == null)) || (__this_09 == null)) goto LAB_029154c8;
			pSVar34 = Wardraft_Dev_CombatSoundsSelfTest.Since(__this_09,this._m_5__9,pWVar42.hitmarker,in_x3);
			pWVar60 = this.__8__1;
			if (((pWVar60 == null) || (pWVar60.cs == null)) || (pWVar43 = pWVar60.cs.hitmarker, pWVar43 == null)) goto LAB_029154c8;
			source_00 = pWVar43.clips;
			__this_08 = func_0x02600c80(System_Func<AudioClip,_float>_TypeInfo);
			pMVar38 = 0x0;
			System_Func<object,_float>.ctor(__this_08,pWVar60, (longlong) Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass32_0_<Test>b__11__, 0x0);
			fVar69 = System_Linq_Enumerable.Max<object>(source_00, __this_08, Method_System_Linq_Enumerable_Max<AudioClip>__);
			if (pSVar34 == null) goto LAB_029154c8;
			iVar7 = pSVar34._size;
			auStack_e0._0_4_ = iVar7;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
			pSVar20 = System_String.Format("12 of 12 hitmarkers played ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar7 == 0xc,pSVar20,pMVar38);
			fVar71 = (float)this._cutOff_5__16;
			afStack_128[0] = fVar71;
			pIVar21 = func_0x02600b74(int_TypeInfo,afStack_128);
			pSVar20 = System_String.Format("no hitmarker cut off by the next one ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,fVar71 == 0.0,pSVar20,pMVar38);
			fVar71 = (float)this._maxAtOnce_5__15;
			fStack_114 = fVar71;
			pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_114);
			pSVar20 = System_String.Format("at most 2 hitmarker voices at once ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,(int)fVar71 < 3,pSVar20,pMVar38);
			fVar71 = this._gap_5__14;
			fStack_118 = fVar69 * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_118);
			fStack_11c = this._gap_5__14 * 1000.0;
			pIVar35 = func_0x02600b74(float_TypeInfo,&fStack_11c);
			pMVar38 = 0x0;
			pSVar20 = System_String.Format("longest hitmarker at the lowest pitch {0:F0} ms vs {1:F0} ms between shots (tail overlap ≤ 35%, measured -46 dB or less by combat_feedback_mix.py verify)",pIVar21,pIVar35);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,fVar69 <= fVar71 * 1.35,pSVar20,pMVar38);
			if (__this_09.report == null) goto LAB_029154c8;
			System_Text_StringBuilder.AppendLine(__this_09.report,"6. Shotgun: 9 pellets in one body");
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_Audio_SurfaceAudio._FleshImpactsPlayed_k__BackingField;
			iVar8 = 9;
			do {
				UVar74 = UnityEngine_Random.get_insideUnitSphere();
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				position.x = UVar74.x * 0.2 + 6000.0;
				position.y = UVar74.y * 0.2 + 300.0;
				position.z = UVar74.z * 0.2 + 6000.0;
				Wardraft_Audio_SurfaceAudio.PlayFleshImpact(position);
				iVar8 = iVar8 + -1;
			} while (iVar8 != 0);
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				iVar8 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField;
			}
			else {
				iVar8 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField;
			}
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			afStack_128[0] = (float)(Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField - iVar7);
			pIVar21 = func_0x02600b74(int_TypeInfo,afStack_128);
			pSVar20 = System_String.Format("9 pellets = ONE flesh sound ({0})",pIVar21);
			Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar8 == iVar7 + 1,pSVar20,pMVar38);
			pWVar54 = this._oldMain_5__3;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar12 = &Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			*ppWVar12 = pWVar54;
			func_0x026009b8(ppWVar12,pWVar54);
			ppWVar12 = &Wardraft_Combat_CombatNetwork.TestLandedOnly;
			*ppWVar12 = 0x0;
			func_0x026009b8(ppWVar12,0);
			if (__this_09.worlds == null) goto LAB_029154c8;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_e0, __this_09.worlds,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_CWorld>_GetEnumerator__);
			SStack_110._version = iStack_d4;
			SStack_110._index = iStack_d8;
			SStack_110._current = CONCAT44(fStack_cc,fStack_d0);
			SStack_110._list = auStack_e0;
			while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<CombatSoundsSelfTest_CWorld>_MoveNext__), pIVar21 = SStack_110._current, bVar6) {
				pUVar55 = SStack_110._current[3].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar55,null);
				if (bVar6) {
					pUVar55 =  UnityEngine_Component.get_gameObject(pIVar21[3].monitor);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar55);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<CombatSoundsSelfTest_CWorld>_Dispose__);
			pSVar44 = __this_09.worlds;
			if (pSVar44 == null) goto LAB_029154c8;
			iVar7 = pSVar44._size;
			pSVar44._size = 0;
			pSVar44._version = pSVar44._version + 1;
			if (0 < iVar7) {
				System_Array.Clear(pSVar44._items,0,iVar7);
			}
			__this_09.server = 0x0;
			func_0x026009b8(&__this_09.server,0);
			if (this._addedFeedback_5__5 != false) {
				if (this._feedback_5__4 == null) goto LAB_029154c8;
				pUVar55 =  UnityEngine_Component.get_gameObject(this._feedback_5__4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar55);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 10;
			break;
		case 9:
			this.__1__state = -1;
			goto code_r0x02915808;
		case 10:
			this.__1__state = -1;
			pSVar14 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo,method);
			System_Action<object,_object>.ctor(pSVar14,__this_09, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_OnPlayed__, 0x0);
			Wardraft_Audio_SfxPool.remove_Played(pSVar14);
			pUVar15 =  func_0x02600c80(UnityEngine_Application_LogCallback_TypeInfo);
			pMVar38 = 0x0;
			UnityEngine_Application_LogCallback.ctor(pUVar15,__this_09, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_OnLog__);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Application.remove_logMessageReceived(pUVar15);
			pSVar20 = "no errors / exceptions during the test";
			if ((__this_09 != null) && (pSVar16 = __this_09.errors, pSVar16 != null)) {
				iVar7 = pSVar16._size;
				pSVar18 = "";
				if (0 < iVar7) {
					pSVar17 =  System_Linq_Enumerable.Take<object>(pSVar16,5, Method_System_Linq_Enumerable_Take<string>__);
					pSVar18 = System_String.Join(" | ",pSVar17);
					pSVar18 = System_String.Concat(": ",pSVar18);
				}
				pSVar20 = System_String.Concat(pSVar20,pSVar18);
				Wardraft_Dev_CombatSoundsSelfTest.Check(__this_09,iVar7 == 0,pSVar20,pMVar38);
				pSVar49 = __this_09.report;
				pSVar20 = "ALL PASSED";
				if (__this_09.failures != 0) {
					auStack_e0._0_4_ = __this_09.failures;
					pIVar21 = func_0x02600b74(int_TypeInfo,auStack_e0);
					pSVar20 = System_String.Format("{0} FAILED",pIVar21);
				}
				if (pSVar49 != null) {
					System_Text_StringBuilder.AppendLine(pSVar49,pSVar20);
					pSVar49 = __this_09.report;
					if (pSVar49 != null) {
						pSVar20 =  (*(pSVar49.klass.vtable)._3_ToString.methodPtr) (pSVar49,(pSVar49.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_CombatSoundsSelfTest._LastReport_k__BackingField = pSVar20;
						func_0x026009b8(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo.static_fields,pSVar20);
						iVar7 = __this_09.failures;
						if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar22 = Wardraft_Dev_CombatSoundsSelfTest_TypeInfo;
						Wardraft_Dev_CombatSoundsSelfTest._Failures_k__BackingField = iVar7;
						if ((pWVar22._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar22 = Wardraft_Dev_CombatSoundsSelfTest_TypeInfo;
						}
						pSVar20 = pWVar22.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar20);
						bVar6 = Wardraft_Dev_CombatSoundsSelfTest.keepSanity;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar6;
						if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = false;
						Wardraft_Dev_CombatSoundsSelfTest._Running_k__BackingField = false;
						goto LAB_02915db4;
					}
				}
			}
		LAB_029154c8:
			ThrowNullReferenceException();
		}
		LAB_02915dac:
		this.__1__state = iVar7;
		code_r0x02915db0:
		bVar6 = true;
		LAB_02915db4:
		if (*(long *)(lVar1 + 0x28) == lStack_98) {
			return bVar6;
		}
		FUN_05699c00();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSoundsSelfTest_<Test>d__32_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class CombatSoundsSelfTest : MonoBehaviour // TypeDefIndex: 864
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly List<CombatSoundsSelfTest.Heard> heard; // 0x30
	private readonly List<string> errors; // 0x38
	private FakeCombatServer server; // 0x40
	private readonly List<CombatSoundsSelfTest.CWorld> worlds; // 0x48

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CombatSoundsSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_CombatSoundsSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CombatSoundsSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_CombatSoundsSelfTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CombatSoundsSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CombatSoundsSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CombatSoundsSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CombatSoundsSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_CombatSoundsSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_CombatSoundsSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_CombatSoundsSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_CombatSoundsSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_CombatSoundsSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnPlayed(AudioSource s, SoundSet set)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_CombatSoundsSelfTest_Heard_array *pWVar6;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o *__this_01;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_AudioClip_o *pUStack_e8;
		Wardraft_Audio_SoundSet_o *pWStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		System_String_o *pSStack_c0;
		UnityEngine_AudioSource_o *pUStack_b8;
		UnityEngine_AudioClip_o *pUStack_b0;
		Wardraft_Audio_SoundSet_o *pWStack_a8;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;
		float fStack_90;
		float fStack_8c;
		System_String_o *pSStack_88;
		UnityEngine_AudioSource_o *pUStack_80;
		Wardraft_Dev_CombatSoundsSelfTest_Heard_o WStack_70;

		__this_01 = this.heard;
		uStack_c8._0_4_ = 0.0;
		uStack_c8._4_4_ = 0.0;
		uStack_d0._0_4_ = 0.0;
		uStack_d0._4_4_ = 0.0;
		pUStack_b8 = 0x0;
		pSStack_c0 = 0x0;
		uStack_d8._0_4_ = 0.0;
		uStack_d8._4_4_ = 0.0;
		pWStack_e0 = 0x0;
		if (s != null) {
			pUStack_e8 = UnityEngine_AudioSource.get_clip(s);
			func_0x026009b8(&pUStack_e8,pUStack_e8);
			pWStack_e0 = set;
			func_0x026009b8(&pWStack_e0,set);
			fVar7 = UnityEngine_AudioSource.get_spatialBlend(s);
			uStack_d8 = CONCAT44(uStack_d8._4_4_,fVar7);
			fVar7 = UnityEngine_AudioSource.get_volume(s);
			uStack_d8._4_4_ = fVar7;
			fVar7 = UnityEngine_Time.get_time();
			uStack_d0._0_4_ = fVar7;
			__this_00 = UnityEngine_Component.get_transform(s);
			if (__this_00 != null) {
				UVar8 = UnityEngine_Transform.get_position(__this_00);
				uStack_d0._4_4_ = UVar8.x;
				uStack_c8 = UVar8._4_8_;
				pUVar4 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
				pSVar5 = "";
				if (bVar3) {
					pUVar4 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(s);
					if (pUVar4 == null) goto LAB_0290f9ec;
					pSVar5 = UnityEngine_Object.get_name(pUVar4);
				}
				pSStack_c0 = pSVar5;
				func_0x026009b8(&pSStack_c0);
				pUStack_b8 = s;
				func_0x026009b8(&pUStack_b8,s);
				pMVar2 = Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_Add__;
				if (__this_01 != null) {
					pWStack_a8 = pWStack_e0;
					pUStack_b0 = pUStack_e8;
					fStack_98 = (float)uStack_d0;
					fStack_94 = uStack_d0._4_4_;
					fStack_a0 = (float)uStack_d8;
					fStack_9c = uStack_d8._4_4_;
					pSStack_88 = pSStack_c0;
					fStack_90 = (float)uStack_c8;
					fStack_8c = uStack_c8._4_4_;
					pUStack_80 = pUStack_b8;
					pWVar6 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					if (pWVar6 != null) {
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pWVar6.Length) {
							__this_01._size = uVar1 + 1;
							pWVar6[(int)uVar1].src = pUStack_b8;
							pWVar6[(int)uVar1].time = (float)uStack_d0;
							pWVar6[(int)uVar1].pos.x = uStack_d0._4_4_;
							pWVar6[(int)uVar1].blend = (float)uStack_d8;
							pWVar6[(int)uVar1].volume = uStack_d8._4_4_;
							pWVar6[(int)uVar1].group = pSStack_c0;
							pWVar6[(int)uVar1].pos.y = (float)uStack_c8;
							pWVar6[(int)uVar1].pos.z = uStack_c8._4_4_;
							pWVar6[(int)uVar1].set = pWStack_e0;
							pWVar6[(int)uVar1].clip = pUStack_e8;
							func_0x026009b8(pWVar6.m_Items + (int)uVar1,0);
						}
						else {
							WStack_70.set = pWStack_e0;
							WStack_70.clip = pUStack_e8;
							WStack_70.time = (float)uStack_d0;
							WStack_70.pos.x = uStack_d0._4_4_;
							WStack_70.blend = (float)uStack_d8;
							WStack_70.volume = uStack_d8._4_4_;
							WStack_70.group = pSStack_c0;
							WStack_70.pos.y = (float)uStack_c8;
							WStack_70.pos.z = uStack_c8._4_4_;
							WStack_70.src = pUStack_b8;
							System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.AddWithResize(__this_01,&WStack_70, *(MethodInfo_35EC1A0 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						return;
					}
				}
			}
		}
		LAB_0290f9ec:
		ThrowNullReferenceException();
	}

	private void OnLog(string msg, string stack, LogType type)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		System_String_o **ppSVar6;
		System_Collections_Generic_List_string__o *pSVar7;
		System_String_array *pSVar8;

		pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
		if ((4 < (uint)type) || ((1 << (ulong)(type & 0x1f) & 0x13U) == 0)) {
			return;
		}
		pSVar7 = this.errors;
		if (pSVar7 != null) {
			pSVar8 = pSVar7._items;
			pSVar7._version = pSVar7._version + 1;
			if (pSVar8 != null) {
				uVar2 = pSVar7._size;
				if (uVar2 < (uint)pSVar8.Length) {
					pSVar7._size = uVar2 + 1;
					ppSVar6 = pSVar8.m_Items + (int)uVar2;
					*ppSVar6 = msg;
				}
				else {
					uVar2 = pSVar7._size;
					FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
					pSVar8 = pSVar7._items;
					pSVar7._size = uVar2 + 1;
					ppSVar6 = pSVar8.m_Items + (int)uVar2;
					*ppSVar6 = msg;
				}
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool IsIn(AudioClip c, SoundSet set)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		undefined1 uVar4;
		byte bVar5;
		UnityEngine_AudioClip_array *pUVar6;
		long *plVar7;
		undefined8 *puVar8;
		VirtualInvokeData *pVVar9;
		long *plVar10;
		undefined8 uVar11;
		Il2CppClass *pIVar12;
		long lVar13;
		long lVar14;
		Il2CppClass *pIVar15;
		long lVar16;
		ulong uVar17;
		int *piVar18;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(c,null);
		pMVar2 = Method_System_Linq_Enumerable_Contains<AudioClip>__;
		if (((set == null) || (!bVar3)) || (pUVar6 = set.clips, pUVar6 == null)) {
			return false;
		}
		lVar13 = *(long *)(Method_System_Linq_Enumerable_Contains<AudioClip>__ + 0x38);
		if (lVar13 == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_Contains<AudioClip>__);
			lVar13 = *(long *)(pMVar2 + 0x38);
		}
		lVar13 = *(long *)(lVar13 + 8);
		if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
			lVar13 = func_0x025e34b4(lVar13);
		}
		plVar7 = (long *)func_0x02600b70(pUVar6,lVar13);
		if (plVar7 != (long *)0x0) {
			lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 8);
			if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
				lVar13 = func_0x025e34b4(lVar13);
			}
			lVar14 = *plVar7;
			uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar13) {
						puVar8 = (undefined8 *)(lVar14 + (long)(*piVar18 + 4) * 0x10 + 0x138);
						goto LAB_03162a84;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar13,4);
		LAB_03162a84:
			uVar4 = (*(code *)*puVar8)(plVar7,c,puVar8[1]);
			return (bool)uVar4;
		}
		lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x20);
		if (*(long *)(lVar13 + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(lVar13 + 0x38) == 0) {
				func_0x025e3510(lVar13);
			}
		}
		plVar7 = (long *)func_0x02d31dc0(*(undefined8 *)(*(long *)(lVar13 + 0x38) + 8));
		if (pUVar6 == null) {
			uVar11 = func_0x02600a20(&"source");
			uVar11 = FUN_04e41aec(uVar11,0);
			FUN_02600b5c(uVar11,lVar13);
		}
		pIVar12 = *(Il2CppClass **)(*(long *)(lVar13 + 0x38) + 0x20);
		if (((pIVar12._2).field_0x6d & 1) == 0) {
			pIVar12 = func_0x025e34b4(pIVar12);
		}
		pIVar15 = (pUVar6.obj).klass;
		uVar1._0_1_ = (pIVar15._2).rank;
		uVar1._1_1_ = (pIVar15._2).minimumAlignment;
		uVar17 = (ulong)uVar1;
		if (uVar17 != 0) {
			piVar18 = &((pIVar15._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == pIVar12) {
					pVVar9 = pIVar15.vtable + *piVar18;
					goto LAB_0316358c;
				}
				uVar17 = uVar17 - 1;
				piVar18 = piVar18 + 4;
			} while (uVar17 != 0);
		}
		pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,pIVar12,0);
		LAB_0316358c:
		plVar10 = (long *)(*pVVar9.methodPtr)(pUVar6,pVVar9.method);
		do {
			lVar14 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar14 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_031635f4;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_031635f4:
			bVar5 = (*(code *)*puVar8)(plVar10,puVar8[1]);
			if ((bVar5 & 1) == 0) {
				bVar5 = 0;
				break;
			}
			lVar14 = *(long *)(*(long *)(lVar13 + 0x38) + 0x30);
			if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
				lVar14 = func_0x025e34b4(lVar14);
			}
			lVar16 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar14) {
						puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_0316366c;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,lVar14,0);
		LAB_0316366c:
			uVar11 = (*(code *)*puVar8)(plVar10,puVar8[1]);
			lVar14 = **(long **)(lVar13 + 0x38);
			if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
				lVar14 = func_0x025e34b4(lVar14);
			}
			lVar16 = *plVar7;
			uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
				do {
					if (*(long *)(piVar18 + -2) == lVar14) {
						puVar8 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_031636e4;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,lVar14,0);
		LAB_031636e4:
			uVar17 = (*(code *)*puVar8)(plVar7,uVar11,c,puVar8[1]);
		} while ((uVar17 & 1) == 0);
		if (plVar10 != (long *)0x0) {
			lVar13 = *plVar10;
			uVar17 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar17 != 0) {
				piVar18 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
						puVar8 = (undefined8 *)(lVar13 + (long)*piVar18 * 0x10 + 0x138);
						goto LAB_03163768;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_03163768:
			(*(code *)*puVar8)(plVar10,puVar8[1]);
		}
		return (bool)(bVar5 & 1);
	}

	private List<CombatSoundsSelfTest.Heard> Since(int mark, SoundSet set)
	{
		MethodInfo *pMVar1;
		Il2CppObject *__this_00;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar2;
		System_Func_CombatSoundsSelfTest_Heard__bool__o *__this_01;
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o *pSVar3;
		undefined8 uVar4;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass23_0_TypeInfo);
		System_Object.ctor(__this_00);
		__this_00[1].klass = set;
		func_0x026009b8(__this_00 + 1,set);
		pSVar2 = System_Linq_Enumerable.Skip<CombatSoundsSelfTest_Heard>(this.heard,mark,  Method_System_Linq_Enumerable_Skip<CombatSoundsSelfTest_Heard>__);
		__this_01 =  func_0x02600c80(System_Func<CombatSoundsSelfTest_Heard,_bool>_TypeInfo);
		System_Func<CombatSoundsSelfTest_Heard,_bool>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c__DisplayClass23_0_<Since>b__0__, 0x0);
		pSVar2 = System_Linq_Enumerable.Where<CombatSoundsSelfTest_Heard>(pSVar2,__this_01,  Method_System_Linq_Enumerable_Where<CombatSoundsSelfTest_Heard>__);
		pMVar1 = Method_System_Linq_Enumerable_ToList<CombatSoundsSelfTest_Heard>__;
		if (*(long *)(Method_System_Linq_Enumerable_ToList<CombatSoundsSelfTest_Heard>__ + 0x38) == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_ToList<CombatSoundsSelfTest_Heard>__);
		}
		if (pSVar2 != null) {
			if ((*(byte *)(*(long *)(*(long *)(pMVar1 + 0x38) + 8) + 0x135) & 1) == 0) {
				func_0x025e34b4();
			}
			pSVar3 = func_0x02600c80();
			FUN_036eb95c(pSVar3,pSVar2,*(undefined8 *)(*(long *)(pMVar1 + 0x38) + 0x10));
			return pSVar3;
		}
		uVar4 = func_0x02600a20(&"source");
		uVar4 = FUN_04e41aec(uVar4,0);
		FUN_02600b5c(uVar4,pMVar1);
	}

	private void Update()
	{
		bool bVar1;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.server != null) {
			Wardraft_Dev_FakeCombatServer.Pump(this.server);
		}
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_CWorld>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CombatSoundsSelfTest_CWorld>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CombatSoundsSelfTest_CWorld>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[3].klass);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private PlayerCombatState MakeModel(CombatSoundsSelfTest.CWorld w, int actor, bool local)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar5;
		System_Object_array *pSVar6;
		System_Type_o *pSVar7;
		Il2CppClass *pIVar8;
		void *pvVar9;
		System_Reflection_FieldInfo_o *__this_00;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		ulong uVar10;
		System_String_o *pSVar11;
		UnityEngine_Object_o *pUVar12;
		ulong uVar13;
		UnityEngine_Vector3_o value_00;
		int iStack_74;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_o *pWStack_70;
		UnityEngine_Object_o *pUStack_68;
		int iStack_58;
		int iStack_54;

		iStack_54 = actor;
		pUStack_68 = 0x0;
		pWStack_70 = w;
		func_0x026009b8(&pWStack_70,w);
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if (pWStack_70 != null) {
			pSVar11 = pWStack_70.name;
			iStack_58 = actor;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
			pSVar11 = System_String.Format("{0}_holder{1}",pSVar11,pIVar4);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,pSVar11);
			if (obj != null) {
				UnityEngine_GameObject.SetActive(obj,false);
				pUVar5 = UnityEngine_GameObject.get_transform(obj);
				if ((((pWStack_70 != null) && (pUVar5 != null)) && (UnityEngine_Transform.SetParent(pUVar5,pWStack_70.root,false), pUVar3 != null)) && ((pUVar5 = UnityEngine_GameObject.get_transform(pUVar3), pUVar5 != 0x0 && (pUVar5 = UnityEngine_Transform.Find(pUVar5,"PlayerModel"), pUVar5 != null)))) {
					pUVar3 = UnityEngine_Component.get_gameObject(pUVar5);
					pUVar5 = UnityEngine_GameObject.get_transform(obj);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pUStack_68 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar5,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					func_0x026009b8(&pUStack_68,pUStack_68);
					pUVar12 = pUStack_68;
					if (pWStack_70 != null) {
						pSVar11 = pWStack_70.name;
						iStack_74 = iStack_54;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_74);
						pSVar11 = System_String.Format("{0}_Player{1}",pSVar11,pIVar4);
						if (pUVar12 != null) {
							UnityEngine_Object.set_name(pUVar12,pSVar11);
							if ((pUStack_68 != null) && (pSVar6 = UnityEngine_GameObject.GetComponents<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar6 != null)) {
								if (0 < (int)pSVar6.Length) {
									uVar13 = 0;
									uVar10 = pSVar6.Length & 0xffffffff;
									do {
										pUVar12 = pSVar6[uVar13];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
										if (bVar2) {
											if ((pUVar12 == null) || (pSVar7 = System_Object.GetType(pUVar12), pSVar7 == null)) goto LAB_02910554;
											pSVar11 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
											bVar2 = System_String.op_Equality(pSVar11,"PlayerModelNetwork");
											if (!bVar2) {
												pSVar7 = System_Object.GetType(pUVar12);
												if (pSVar7 == null) goto LAB_02910554;
												pSVar11 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
												bVar2 = System_String.op_Equality(pSVar11,"LocalHandInput");
												if (!bVar2) goto LAB_02910238;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(pUVar12);
										}
		LAB_02910238:
										uVar1 = (uint)pSVar6.Length;
										uVar10 = (ulong)uVar1;
										uVar13 = uVar13 + 1;
									} while ((long)uVar13 < (long)(int)uVar1);
								}
								if (pUStack_68 != null) {
									pUVar5 = UnityEngine_GameObject.get_transform(pUStack_68);
									if ((pWStack_70 != null) && (pUVar5 != null)) {
										value_00.z = (pWStack_70.origin).z + 0.0;
										value_00.y = (pWStack_70.origin).y + 0.0;
										value_00.x = (pWStack_70.origin).x + (float)iStack_54 * 3.0;
										UnityEngine_Transform.set_position(pUVar5,value_00);
										if (pUStack_68 != null) {
											pUVar5 = UnityEngine_GameObject.get_transform(pUStack_68);
											if ((pWStack_70 != null) && (pUVar5 != null)) {
												UnityEngine_Transform.SetParent(pUVar5,pWStack_70.root,true);
												if (pUStack_68 != null) {
													pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
													pSVar11 = System_Int32.ToString((int)&iStack_54);
													pSVar11 = System_String.Concat("Head",pSVar11);
													if ((Wardraft_Dev_CombatSoundsSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo);
													}
													pIVar8 =  Wardraft_Dev_CombatSoundsSelfTest.<MakeModel>g__Target_28_0(0,0x3ee66666,0,pSVar11,&pWStack_70);
													if (pIVar4 != null) {
														pIVar4[2].klass = pIVar8;
														func_0x026009b8();
														pSVar11 = System_Int32.ToString((int)&iStack_54);
														pSVar11 = System_String.Concat("LHand",pSVar11);
														pvVar9 = (void *)Wardraft_Dev_CombatSoundsSelfTest.<MakeModel>g__Target_28_0(0xbe99999a,0xbd4ccccd,0x3e800000,pSVar11, &pWStack_70);
														pIVar4[2].monitor = pvVar9;
														func_0x026009b8();
														pSVar11 = System_Int32.ToString((int)&iStack_54);
														pSVar11 = System_String.Concat("RHand",pSVar11);
														pIVar8 =  Wardraft_Dev_CombatSoundsSelfTest.<MakeModel>g__Target_28_0(0x3e99999a,0xbd4ccccd,0x3e800000,pSVar11,&pWStack_70);
														pIVar4[3].klass = pIVar8;
														func_0x026009b8(pIVar4 + 3,pIVar8);
														handle = Wardraft_Combat_PlayerCombatState_var;
														if ((System_Type_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar7 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
														if (pSVar7 != null) {
															__this_00 =  (*(pSVar7.klass.vtable)._87_unknown.methodPtr) (pSVar7,"hideWhenDead",0x24, (pSVar7.klass.vtable)._87_unknown.method);
															if (pUStack_68 != null) {
																pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																if (__this_00 != null) {
																	System_Reflection_FieldInfo.SetValue(__this_00,pIVar4,value);
																	UnityEngine_GameObject.SetActive(obj,true);
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	UnityEngine_Object.Destroy(obj);
																	if (pUStack_68 != null) {
																		__this_01 =  UnityEngine_GameObject.GetComponent<object>(pUStack_68, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																		if ((pWStack_70 != null) && (__this_01 != null)) {
																			Wardraft_Combat_PlayerCombatState.Init(__this_01,pWStack_70.core,iStack_54,local);
																			if ((pWStack_70 != null) && (pWStack_70.models != null)) {
																				System_Collections_Generic_Dictionary<int,_object>.set_Item(pWStack_70.models,iStack_54, __this_01,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
																				return __this_01;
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
							}
						}
					}
				}
			}
		}
		LAB_02910554:
		ThrowNullReferenceException();
	}

	private CombatSoundsSelfTest.CWorld MakeWorld(string name, int actor, Vector3 origin, int[] everyone)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_o *__this_00;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar5;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Func_int__GunData__o **ppSVar6;
		Wardraft_Combat_PlayerCombatState_o *__this_03;
		System_Collections_Generic_List_CombatSoundsSelfTest_CWorld__o *__this_04;
		ulong uVar7;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld_array *pWVar8;
		ulong uVar9;
		Wardraft_Dev_FakeCombatServer_Client_o **ppWVar10;
		System_Func_int__GunData__o *__this_05;
		Wardraft_Combat_CombatNetwork_o **ppWVar11;
		Wardraft_Dev_CombatSoundsSelfTest___c_o *object;
		undefined1 auVar12 [16];

		auVar12 = func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_CWorld_TypeInfo);
		__this_00 = auVar12._0_8_;
		Wardraft_Dev_CombatSoundsSelfTest_CWorld.ctor(__this_00,auVar12._8_8_);
		if (__this_00 != null) {
			__this_00.name = name;
			func_0x026009b8(&__this_00.name,name);
			(__this_00.origin).x = origin.x;
			(__this_00.origin).y = origin.y;
			(__this_00.origin).z = origin.z;
			pSVar3 = System_String.Concat("__CombatSoundsTest_",name);
			__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_01,pSVar3);
			if (__this_01 != null) {
				pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
				__this_00.root = pUVar4;
				func_0x026009b8();
				if (this.server != null) {
					pWVar5 = Wardraft_Dev_FakeCombatServer.AddClient(this.server,actor);
					ppWVar10 = &__this_00.client;
					*ppWVar10 = pWVar5;
					func_0x026009b8(ppWVar10,pWVar5);
					pWVar5 = *ppWVar10;
					pSVar3 = System_String.Concat("CombatSounds-",name);
					__this_02 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
					Wardraft_Combat_CombatNetwork.ctor(__this_02,pWVar5,pSVar3);
					if (__this_02 != null) {
						(__this_02._WorldOrigin_k__BackingField).x = origin.x;
						(__this_02._WorldOrigin_k__BackingField).y = origin.y;
						(__this_02._WorldOrigin_k__BackingField).z = origin.z;
						if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_05 = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__29_0;
						if (__this_05 == null) {
							if ((Wardraft_Dev_CombatSoundsSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							object = Wardraft_Dev_CombatSoundsSelfTest_<>c.__9;
							__this_05 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
							System_Func<int,_object>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_CombatSoundsSelfTest_<>c_<MakeWorld>b__29_0__, 0x0);
							ppSVar6 = &Wardraft_Dev_CombatSoundsSelfTest_<>c.__9__29_0;
							*ppSVar6 = __this_05;
							func_0x026009b8(ppSVar6,__this_05);
						}
						__this_02.GunLookup = __this_05;
						func_0x026009b8(&__this_02.GunLookup,__this_05);
						ppWVar11 = &__this_00.core;
						*ppWVar11 = __this_02;
						func_0x026009b8(ppWVar11,__this_02);
						if (__this_00.client != null) {
							__this_00.client.Core = *ppWVar11;
							__this_03 = func_0x026009b8();
							if (everyone != null) {
								if (0 < (int)everyone.Length) {
									uVar9 = 0;
									uVar7 = everyone.Length & 0xffffffff;
									do {
										__this_03 = Wardraft_Dev_CombatSoundsSelfTest.MakeModel(__this_03,__this_00, everyone[uVar9],everyone[uVar9] == actor, method);
										uVar1 = (uint)everyone.Length;
										uVar7 = (ulong)uVar1;
										uVar9 = uVar9 + 1;
									} while ((long)uVar9 < (long)(int)uVar1);
								}
								pMVar2 = Method_System_Collections_Generic_List<CombatSoundsSelfTest_CWorld>_Add__;
								__this_04 = this.worlds;
								if (__this_04 != null) {
									pWVar8 = __this_04._items;
									__this_04._version = __this_04._version + 1;
									if (pWVar8 != null) {
										uVar1 = __this_04._size;
										if (uVar1 < (uint)pWVar8.Length) {
											__this_04._size = uVar1 + 1;
											pWVar8[(int)uVar1] = __this_00;
											func_0x026009b8(pWVar8.m_Items + (int)uVar1,__this_00);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_04, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										return __this_00;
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

	private static Vector3 HitboxCenter(PlayerCombatState p, int index)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		System_String_o *pSVar3;
		UnityEngine_Collider_o *this;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Bounds_o UStack_40;
		int iStack_24;

		iStack_24 = index;
		if ((p != null) && (p.hitboxes != null)) {
			Wardraft_Combat_PlayerHitboxes.Sync(p.hitboxes);
			if (p.hitboxes != null) {
				pUVar2 = UnityEngine_Component.get_transform(p.hitboxes);
				pSVar3 = System_Int32.ToString((int)&iStack_24);
				pSVar3 = System_String.Concat("Hitboxes/HB_",pSVar3);
				if (pUVar2 != null) {
					pUVar2 = UnityEngine_Transform.Find(pUVar2,pSVar3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
					if (bVar1) {
						if ((pUVar2 == null) || (this =  UnityEngine_Component.GetComponent<object>(pUVar2,  Method_UnityEngine_Component_GetComponent<Collider>__), this == null)) goto LAB_02910b78;
						UnityEngine_Collider.get_bounds(&UStack_40,this);
					}
					else {
						pUVar2 = UnityEngine_Component.get_transform(p);
						if (pUVar2 == null) goto LAB_02910b78;
						UVar4 = UnityEngine_Transform.get_position(pUVar2);
						UStack_40.m_Center.z = UVar4.z;
						UStack_40.m_Center.y = UVar4.y;
						UStack_40.m_Center.x = UVar4.x;
					}
					UVar4.y = UStack_40.m_Center.y;
					UVar4.x = UStack_40.m_Center.x;
					UVar4.z = UStack_40.m_Center.z;
					return UVar4;
				}
			}
		}
		LAB_02910b78:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CombatSoundsSelfTest.<Shoot>d__31))]
	private IEnumerator Shoot(CombatSoundsSelfTest.CWorld w, int targetActor, int hitbox, GunData gun)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_<Shoot>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = targetActor;
		*(int *)&__this_00[1].field_0x14 = hitbox;
		__this_00[2].klass = gun;
		func_0x026009b8(__this_00 + 2,gun);
		return __this_00;
	}

	[IteratorStateMachine(typeof(CombatSoundsSelfTest.<Test>d__32))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSoundsSelfTest_<Test>d__32_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_CombatSoundsSelfTest_Heard__o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;
		System_Collections_Generic_List_CombatSoundsSelfTest_CWorld__o *__this_02;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CombatSoundsSelfTest_Heard>_TypeInfo, method);
		System_Collections_Generic_List<CombatSoundsSelfTest_Heard>.ctor(__this_00,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_Heard>__ctor__);
		this.heard = __this_00;
		func_0x026009b8(&this.heard,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
		this.errors = __this_01;
		func_0x026009b8(&this.errors,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<CombatSoundsSelfTest_CWorld>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<CombatSoundsSelfTest_CWorld>__ctor__);
		this.worlds = __this_02;
		func_0x026009b8(&this.worlds,__this_02);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_CombatSoundsSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_CombatSoundsSelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_CombatSoundsSelfTest.keepSanity = true;
		return;
	}

	[CompilerGenerated]
	internal static Transform <MakeModel>g__Target|28_0(string n, Vector3 local, ref CombatSoundsSelfTest.<>c__DisplayClass28_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != 0) && (__this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,*(UnityEngine_Transform_o **)(*param_5 + 0x38),false);
				if ((param_5[1] != null) && (__this_01 = UnityEngine_GameObject.get_transform(param_5[1]), __this_01 != null)) {
					UVar1 = UnityEngine_Transform.get_position(__this_01);
					value.x = param_1 + UVar1.x;
					value.y = param_2 + UVar1.y;
					value.z = param_3 + UVar1.z;
					UnityEngine_Transform.set_position(__this_00,value);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

