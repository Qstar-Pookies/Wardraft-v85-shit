// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum AttachmentAimSelfTest.Sight // TypeDefIndex: 760
{
	// Fields
	public int value__; // 0x0
	public const AttachmentAimSelfTest.Sight Iron = 0;
	public const AttachmentAimSelfTest.Sight Reflex = 1;
	public const AttachmentAimSelfTest.Sight RedDot = 2;
	public const AttachmentAimSelfTest.Sight Holo = 3;
	public const AttachmentAimSelfTest.Sight Scope25 = 4;
}

// Namespace: 
[CompilerGenerated]
private sealed class AttachmentAimSelfTest.<Test>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 761
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AttachmentAimSelfTest <>4__this; // 0x20
	private ItemPrefabLibrary <lib>5__2; // 0x28
	private int <k>5__3; // 0x30
	private string[] <>7__wrap3; // 0x38
	private int <>7__wrap4; // 0x40
	private GameObject <prefab>5__6; // 0x48
	private GunSpec <spec>5__7; // 0x50
	private List.Enumerator<AttachmentAimSelfTest.Sight> <>7__wrap7; // 0x58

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
		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		int sight;
		byte bVar2;
		System_Action_Bullet__Vector3__c *pSVar3;
		Wardraft_Weapons_SightEye_c *pWVar4;
		Wardraft_Dev_AttachmentAimSelfTest__Test_d__29_o *pWVar5;
		bool bVar6;
		int iVar7;
		System_Text_StringBuilder_o *pSVar8;
		System_Action_T1__T2__o *pSVar9;
		System_Delegate_o *pSVar10;
		long lVar11;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar12;
		UnityEngine_GameObject_o *pUVar13;
		Il2CppObject *pIVar14;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar15;
		System_Collections_Generic_List_T__o *__this_00;
		System_Collections_IEnumerator_o *pSVar16;
		UnityEngine_Transform_o **ppUVar17;
		System_String_o **ppSVar18;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *pMVar19;
		MethodInfo *in_x5;
		System_String_array **ppSVar20;
		System_Object_array *pSVar21;
		ulong uVar22;
		Wardraft_Weapons_SightEye_StaticFields *pWVar23;
		uint uVar24;
		System_String_array *pSVar25;
		Wardraft_Dev_AttachmentAimSelfTest_o *__this_01;
		System_Action_Bullet__Vector3__o *pSVar26;
		System_String_o *pSVar27;
		System_Action_Bullet__Vector3__o **ppSVar28;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar29;
		ulong uVar30;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_T__o *pSStack_70;
		int iStack_68;
		int iStack_64;
		Il2CppObject *pIStack_60;
		undefined8 uStack_58;
		Wardraft_Dev_AttachmentAimSelfTest__Test_d__29_o **ppWStack_50;
		Wardraft_Dev_AttachmentAimSelfTest__Test_d__29_o *pWStack_48;

		pWStack_48 = this;
		ppWStack_50 = &pWStack_48;
		uStack_58 = 0;
		__this_01 = this.__4__this;
		if (this.__1__state == 1) goto LAB_028acc3c;
		if (this.__1__state == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_AttachmentAimSelfTest._Running_k__BackingField = true;
			__this_01.failures = 0;
			pSVar8 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar8,"=== Attachment aim test (point of aim = point of impact, 2 cm) ===\n");
			__this_01.report = pSVar8;
			func_0x026009b8(&__this_01.report,pSVar8);
			pSVar8 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar8,"GUN        SIGHT     |    5 m     |    15 m    |    30 m    |    50 m    |\n");
			__this_01.table = pSVar8;
			func_0x026009b8(&__this_01.table,pSVar8);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar26 = Wardraft_Weapons_Bullet.DevHit;
			pSVar9 = func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
			System_Action<object,_Vector3>.ctor(pSVar9,__this_01, (longlong)Method_Wardraft_Dev_AttachmentAimSelfTest_OnHit__,null);
			pSVar10 = System_Delegate.Combine(pSVar26,pSVar9);
			pSVar3 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar10 == null) {
				lVar11 = 0;
				ppSVar28 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar28 = 0x0;
			}
			else {
				pSVar26 =  func_0x02600b70(pSVar10,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar26 == null) {
					ThrowInvalidCastException(pSVar10,pSVar3);
				}
				ppSVar28 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar28 = pSVar26;
				pSVar3 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar11 = func_0x02600b70(pSVar10,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar11 == 0) {
					ThrowInvalidCastException(pSVar10,pSVar3);
				}
			}
			func_0x026009b8(ppSVar28,lVar11);
			pWVar12 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pWStack_48._lib_5__2 = pWVar12;
			func_0x026009b8();
			pWStack_48._k_5__3 = 0;
			pWStack_48.__7__wrap3 = Wardraft_Dev_AttachmentAimSelfTest.Keys;
			func_0x026009b8();
			uVar24 = 0;
			pWStack_48.__7__wrap4 = 0;
			while( true ) {
				ppSVar20 = &pWStack_48.__7__wrap3;
				pSVar25 = *ppSVar20;
				uVar1 = (uint)pSVar25.Length;
				if ((int)uVar1 <= (int)uVar24) break;
				pSVar27 = pSVar25[(int)uVar24];
				pWVar12 = pWStack_48._lib_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar12,null);
				pWVar5 = pWStack_48;
				if (bVar6) {
					pWVar12 = pWStack_48._lib_5__2;
					iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar12,pSVar27);
					pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar12,iVar7);
				}
				else {
					pUVar13 = 0x0;
				}
				pWVar5._prefab_5__6 = pUVar13;
				func_0x026009b8(&pWVar5._prefab_5__6);
				x = pWStack_48._prefab_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(x,null);
				if (bVar6) {
					pMVar19 = 0x0;
					pSVar27 = System_String.Concat(pSVar27,": prefab missing");
					Wardraft_Dev_AttachmentAimSelfTest.Fail(__this_01,pSVar27,pMVar19);
				}
				else {
					pIVar14 = UnityEngine_GameObject.GetComponent<object>(pWStack_48._prefab_5__6, Method_UnityEngine_GameObject_GetComponent<Gun>__);
					pSVar27 = UnityEngine_Object.get_name(pIVar14[2].klass);
					if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar27);
					pWStack_48._spec_5__7 = pWVar15;
					func_0x026009b8();
					__this_00 =  func_0x02600c80(System_Collections_Generic_List<AttachmentAimSelfTest_Sight>_TypeInfo);
					System_Collections_Generic_List<Int32Enum>.ctor(__this_00,  Method_System_Collections_Generic_List<AttachmentAimSelfTest_Sight>__ctor__);
					pMVar19 = Method_System_Collections_Generic_List<AttachmentAimSelfTest_Sight>_Add__;
					pSVar21 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					uVar24 = __this_00._size;
					if (uVar24 < (uint)pSVar21.Length) {
						__this_00._size = uVar24 + 1;
						*(undefined4 *)((long)pSVar21.m_Items + (long)(int)uVar24 * 4) = 0;
					}
					else {
						System_Collections_Generic_List<Int32Enum>.AddWithResize(__this_00,0, *(MethodInfo_34F5B30 **)(*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
					}
					pWVar29 = pWStack_48._spec_5__7.optics;
					if (0 < (int)pWVar29.Length) {
						uVar30 = 0;
						uVar22 = pWVar29.Length & 0xffffffff;
						do {
							pMVar19 = Method_System_Collections_Generic_List<AttachmentAimSelfTest_Sight>_Add__;
							bVar2 = pWVar29[uVar30];
							if (bVar2 == 1) {
								iVar7 = 2;
							}
							else if (bVar2 == 10) {
								iVar7 = 1;
							}
							else {
								iVar7 = 3;
								if (bVar2 != 2) {
									iVar7 = 4;
								}
							}
							pSVar21 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							uVar24 = __this_00._size;
							if (uVar24 < (uint)pSVar21.Length) {
								__this_00._size = uVar24 + 1;
								*(int *)((long)pSVar21.m_Items + (long)(int)uVar24 * 4) = iVar7;
							}
							else {
								System_Collections_Generic_List<Int32Enum>.AddWithResize(__this_00,iVar7, *(MethodInfo_34F5B30 **) (*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
							}
							uVar24 = (uint)pWVar29.Length;
							uVar22 = (ulong)uVar24;
							uVar30 = uVar30 + 1;
						} while ((long)uVar30 < (long)(int)uVar24);
					}
					System_Collections_Generic_List<Int32Enum>.GetEnumerator(&SStack_88,__this_00,  Method_System_Collections_Generic_List<AttachmentAimSelfTest_Sight>_GetEnumerator__);
					iStack_68 = SStack_88._index;
					iStack_64 = SStack_88._version;
					pSStack_70 = SStack_88._list;
					pIStack_60 = SStack_88._current;
					*(Il2CppObject **)&(pWStack_48.__7__wrap7)._current = SStack_88._current;
					(pWStack_48.__7__wrap7)._index = SStack_88._index;
					(pWStack_48.__7__wrap7)._version = SStack_88._version;
					(pWStack_48.__7__wrap7)._list = SStack_88._list;
					func_0x026009b8(&pWStack_48.__7__wrap7,0);
					this = pWStack_48;
		LAB_028acc3c:
					this.__1__state = -3;
					bVar6 = System_Collections_Generic_List_Enumerator<Int32Enum>.MoveNext(&this.__7__wrap7,  Method_System_Collections_Generic_List_Enumerator<AttachmentAimSelfTest_Sight>_MoveNext__);
					if (bVar6) {
						iVar7 = pWStack_48._k_5__3;
						sight = (pWStack_48.__7__wrap7)._current;
						pWStack_48._k_5__3 = iVar7 + 1;
						pSVar16 = Wardraft_Dev_AttachmentAimSelfTest.TestOne(__this_01,pWStack_48._prefab_5__6,pWStack_48._spec_5__7,sight,iVar7,in_x5);
						pWStack_48.__2__current = pSVar16;
						func_0x026009b8();
						pWStack_48.__1__state = 1;
						return true;
					}
					Wardraft_Dev_AttachmentAimSelfTest_<Test>d__29.<>m__Finally1(pWStack_48,method_00);
					pWStack_48._prefab_5__6 = 0x0;
					(pWStack_48.__7__wrap7)._list = 0x0;
					(pWStack_48.__7__wrap7)._index = 0;
					(pWStack_48.__7__wrap7)._version = 0;
					*(undefined8 *)&(pWStack_48.__7__wrap7)._current = 0;
					func_0x026009b8(&pWStack_48._prefab_5__6,0);
					pWStack_48._spec_5__7 = 0x0;
					func_0x026009b8(&pWStack_48._spec_5__7,0);
				}
				uVar24 = pWStack_48.__7__wrap4 + 1;
				pWStack_48.__7__wrap4 = uVar24;
			}
			*ppSVar20 = 0x0;
			func_0x026009b8(ppSVar20,0);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar26 = Wardraft_Weapons_Bullet.DevHit;
			pSVar9 = func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
			System_Action<object,_Vector3>.ctor(pSVar9,__this_01, (longlong)Method_Wardraft_Dev_AttachmentAimSelfTest_OnHit__,null);
			pSVar10 = System_Delegate.Remove(pSVar26,pSVar9);
			pSVar3 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar10 == null) {
				lVar11 = 0;
				ppSVar28 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar28 = 0x0;
			}
			else {
				pSVar26 =  func_0x02600b70(pSVar10,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar26 == null) {
					ThrowInvalidCastException(pSVar10,pSVar3);
				}
				ppSVar28 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar28 = pSVar26;
				pSVar3 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar11 = func_0x02600b70(pSVar10,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar11 == 0) {
					ThrowInvalidCastException(pSVar10,pSVar3);
				}
			}
			func_0x026009b8(ppSVar28,lVar11);
			pWVar4 = Wardraft_Weapons_SightEye_TypeInfo;
			pWVar23 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar23.TestRight).hasValue = false;
			*(undefined3 *)&(pWVar23.TestRight).field_0x1 = 0;
			(pWVar23.TestRight).value.x = 0.0;
			(pWVar23.TestRight).value.y = 0.0;
			(pWVar23.TestRight).value.z = 0.0;
			pWVar23 = pWVar4.static_fields;
			(pWVar23.TestLeft).hasValue = false;
			*(undefined3 *)&(pWVar23.TestLeft).field_0x1 = 0;
			(pWVar23.TestLeft).value.x = 0.0;
			(pWVar23.TestLeft).value.y = 0.0;
			(pWVar23.TestLeft).value.z = 0.0;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar17 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar17 = 0x0;
			func_0x026009b8(ppUVar17,0);
			iVar7 = __this_01.failures;
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_AttachmentAimSelfTest._Failures_k__BackingField = iVar7;
			pSVar8 = System_Text_StringBuilder.AppendLine(__this_01.report);
			System_Text_StringBuilder.Append(pSVar8,__this_01.table);
			pSVar8 = __this_01.report;
			pSVar27 = "ALL PASSED";
			if (__this_01.failures != 0) {
				pSVar27 = System_Int32.ToString((int)&__this_01.failures);
				pSVar27 = System_String.Concat(pSVar27," FAILED");
			}
			System_Text_StringBuilder.AppendLine(pSVar8,pSVar27);
			pSVar8 = __this_01.report;
			pSVar27 =  (*(pSVar8.klass.vtable)._3_ToString.methodPtr) (pSVar8,(pSVar8.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_AttachmentAimSelfTest._LastReport_k__BackingField = pSVar27;
			func_0x026009b8(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo.static_fields,pSVar27);
			pSVar8 = __this_01.table;
			pSVar27 =  (*(pSVar8.klass.vtable)._3_ToString.methodPtr) (pSVar8,(pSVar8.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar18 = &Wardraft_Dev_AttachmentAimSelfTest._Table_k__BackingField;
			*ppSVar18 = pSVar27;
			func_0x026009b8(ppSVar18,pSVar27);
			System_IO_Directory.CreateDirectory("Logs");
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_IO_File.WriteAllText("Logs/attachment_aim.txt", Wardraft_Dev_AttachmentAimSelfTest. _LastReport_k__BackingField);
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar27 = Wardraft_Dev_AttachmentAimSelfTest. _LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar27);
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo);
			}
			Wardraft_Dev_AttachmentAimSelfTest._Running_k__BackingField = false;
		}
		return false;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AttachmentAimSelfTest_<Test>d__29_System_Collections_IEnumerator_Reset__);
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
private sealed class AttachmentAimSelfTest.<TestOne>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 762
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject prefab; // 0x20
	public AttachmentAimSelfTest.Sight sight; // 0x28
	public int seedBase; // 0x2C
	public AttachmentAimSelfTest <>4__this; // 0x30
	public GunSpec spec; // 0x38
	private GameObject <holder>5__2; // 0x40
	private GameObject <go>5__3; // 0x48
	private Gun <gun>5__4; // 0x50
	private GunAttachments <att>5__5; // 0x58
	private Transform <rearT>5__6; // 0x60
	private Transform <frontT>5__7; // 0x68
	private int <pellets>5__8; // 0x70
	private Random <rng>5__9; // 0x78
	private GameObject <optic>5__10; // 0x80
	private OpticZero <zero>5__11; // 0x88
	private ScopeView <scope>5__12; // 0x90
	private ScopeView <builtIn>5__13; // 0x98
	private Transform <eyeT>5__14; // 0xA0
	private float[] <>7__wrap14; // 0xA8
	private int <>7__wrap15; // 0xB0
	private float <range>5__17; // 0xB4
	private float <worst>5__18; // 0xB8
	private int <got>5__19; // 0xBC
	private int <want>5__20; // 0xC0
	private bool <windowOk>5__21; // 0xC4
	private int <s>5__22; // 0xC8
	private Vector3 <viewDir>5__23; // 0xCC
	private Vector3 <planeP>5__24; // 0xD8
	private GameObject <wall>5__25; // 0xE8
	private Vector3 <poa>5__26; // 0xF0
	private ushort <seed>5__27; // 0xFC
	private Vector3 <o>5__28; // 0x100
	private Vector3 <ad>5__29; // 0x10C
	private List<Bullet> <mine>5__30; // 0x118
	private float <until>5__31; // 0x120
	private int <f>5__32; // 0x124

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
		int iVar1;
		byte id;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o n;
		Wardraft_Weapons_SightEye_c *pWVar2;
		bool bVar3;
		ushort uVar4;
		uint uVar5;
		System_Type_o *pSVar6;
		Wardraft_Weapons_Gun_o *pWVar7;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar8;
		System_Object_array *pSVar9;
		System_String_o *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		System_Single_array **ppSVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_GameObject_o *pUVar16;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Mesh_o *__this_02;
		Wardraft_Dev_AttachmentAimSelfTest_c *pWVar17;
		System_Collections_Generic_HashSet_object__o *__this_03;
		System_Collections_Generic_List_Bullet__o *pSVar18;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar19;
		int iVar20;
		System_String_o **ppSVar21;
		System_Random_o *pSVar22;
		Wardraft_Weapons_OpticZero_o *pWVar23;
		UnityEngine_Vector3_StaticFields *pUVar24;
		ulong uVar25;
		Wardraft_Weapons_Bullet_array *pWVar26;
		Wardraft_Weapons_GunData_o *pWVar27;
		System_Single_array *pSVar28;
		Wardraft_Weapons_SightEye_StaticFields *pWVar29;
		Wardraft_Dev_AttachmentAimSelfTest_o *__this_04;
		UnityEngine_GameObject_o **ppUVar30;
		Wardraft_Weapons_Gun_o **ppWVar31;
		UnityEngine_Object_o *pUVar32;
		UnityEngine_GameObject_o **ppUVar33;
		UnityEngine_Camera_o *x;
		Wardraft_Weapons_Attachments_GunAttachments_o **ppWVar34;
		System_Text_StringBuilder_o *pSVar35;
		Wardraft_Weapons_ScopeView_o *pWVar36;
		Wardraft_Weapons_OpticZero_o **ppWVar37;
		uint uVar38;
		UnityEngine_Rigidbody_o *__this_05;
		Wardraft_Weapons_ScopeView_o **ppWVar39;
		UnityEngine_Transform_o **ppUVar40;
		System_String_o *pSVar41;
		Wardraft_Weapons_ScopeView_o **ppWVar42;
		Wardraft_Weapons_Bullet_o *item;
		ulong uVar43;
		float *pfVar44;
		undefined8 *puVar45;
		float fVar46;
		double dVar47;
		double dVar48;
		double dVar49;
		float fVar50;
		float fVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		float fVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		float fVar57;
		undefined8 uVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		undefined4 uVar62;
		undefined4 uVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		float fVar67;
		UnityEngine_Vector3_o UVar68;
		UnityEngine_Vector3_o UVar69;
		UnityEngine_Vector3_o UVar70;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o o;
		UnityEngine_Vector3_o UVar71;
		UnityEngine_Quaternion_o UVar72;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o point;
		float fStack_11c;
		int iStack_118;
		float fStack_114;
		System_Collections_Generic_List_T__o *apSStack_110 [3];
		undefined1 auStack_f8 [20];
		float fStack_e4;
		UnityEngine_Vector3_o UStack_e0;
		uint uStack_d4;
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_a8 [4];

		aWStack_a8[0].code = 0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_d0.z = 0.0;
		UStack_e0.z = 0.0;
		uStack_d4 = 0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.prefab != null) {
				pSVar10 = UnityEngine_Object.get_name(this.prefab);
				pSVar10 = System_String.Concat("__AttAim_",pSVar10);
				pUVar16 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar16,pSVar10);
				ppUVar30 = &this._holder_5__2;
				*ppUVar30 = pUVar16;
				func_0x026009b8(ppUVar30,pUVar16);
				if (*ppUVar30 != null) {
					UnityEngine_GameObject.SetActive(*ppUVar30,false);
					if (this._holder_5__2 != null) {
						pUVar16 = this.prefab;
						pUVar14 = UnityEngine_GameObject.get_transform(this._holder_5__2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pUVar16 =  UnityEngine_Object.Instantiate<object>(pUVar16,pUVar14,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						ppUVar33 = &this._go_5__3;
						*ppUVar33 = pUVar16;
						func_0x026009b8(ppUVar33,pUVar16);
						if ((*ppUVar33 != null) && (pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar33,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar9 != null)) {
							uVar38 = (uint)pSVar9.Length;
							if (0 < (int)uVar38) {
								uVar5 = 0;
								do {
									if (uVar38 <= uVar5) goto code_r0x028afd54;
									pUVar32 = pSVar9[(int)uVar5];
									if ((pUVar32 == null) || (pSVar6 = System_Object.GetType(pUVar32), pSVar6 == null)) goto code_r0x028afd4c;
									lVar11 = (*(pSVar6.klass.vtable)._24_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._24_unknown.method);
									if (lVar11 != 0) {
										pSVar6 = System_Object.GetType(pUVar32);
										if ((pSVar6 == null) || (pSVar10 =  (*(pSVar6.klass.vtable)._24_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._24_unknown.method), pSVar10 == null)) goto code_r0x028afd4c;
										bVar3 = System_String.StartsWith(pSVar10,"Wardraft.Network");
										if (bVar3) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(pUVar32);
										}
									}
									uVar38 = (uint)pSVar9.Length;
									uVar5 = uVar5 + 1;
								} while ((int)uVar5 < (int)uVar38);
							}
							if ((*ppUVar33 != null) && (pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar33,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pSVar9 != null)) {
								uVar38 = (uint)pSVar9.Length;
								if (0 < (int)uVar38) {
									uVar5 = 0;
									do {
										if (uVar38 <= uVar5) goto code_r0x028afd54;
										__this_05 = pSVar9[(int)uVar5];
										if (__this_05 == null) goto code_r0x028afd4c;
										UnityEngine_Rigidbody.set_isKinematic(__this_05,true);
										UnityEngine_Rigidbody.set_useGravity(__this_05,false);
										uVar38 = (uint)pSVar9.Length;
										uVar5 = uVar5 + 1;
									} while ((int)uVar5 < (int)uVar38);
								}
								if ((*ppUVar33 != null) && (pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar33,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar9 != null)) {
									uVar38 = (uint)pSVar9.Length;
									if (0 < (int)uVar38) {
										uVar5 = 0;
										do {
											if (uVar38 <= uVar5) goto code_r0x028afd54;
											if (pSVar9[(int)uVar5] == null) goto code_r0x028afd4c;
											UnityEngine_Collider.set_enabled(pSVar9[(int)uVar5],false);
											uVar38 = (uint)pSVar9.Length;
											uVar5 = uVar5 + 1;
										} while ((int)uVar5 < (int)uVar38);
									}
									if (*ppUVar30 != null) {
										UnityEngine_GameObject.SetActive(*ppUVar30,true);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										this.__1__state = 1;
										return true;
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x028afd4c;
		case 1:
			this.__1__state = -1;
			if (this._go_5__3 != null) {
				pWVar7 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__3, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				ppWVar31 = &this._gun_5__4;
				*ppWVar31 = pWVar7;
				func_0x026009b8(ppWVar31,pWVar7);
				if (this._go_5__3 != null) {
					pWVar8 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__3,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
					ppWVar34 = &this._att_5__5;
					*ppWVar34 = pWVar8;
					func_0x026009b8(ppWVar34,pWVar8);
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					aWStack_a8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
					iVar20 = this.sight;
					if (iVar20 != 0) {
						if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar38 = iVar20 - 1;
						id = (byte)(0x2010a >> (ulong)((uVar38 & 3) << 3));
						if (2 < uVar38) {
							id = 0xc;
						}
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aWStack_a8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_a8,0,id);
					}
					if (*ppWVar34 != null) {
						Wardraft_Weapons_Attachments_GunAttachments.Apply(*ppWVar34,aWStack_a8[0]);
						if (*ppWVar31 != null) {
							(*ppWVar31).TestEyeAim = true;
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 2;
							return true;
						}
					}
				}
			}
			goto code_r0x028afd4c;
		case 2:
			this.__1__state = -1;
			if ((this._go_5__3 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._go_5__3), pUVar14 == null)) goto code_r0x028afd4c;
			pUVar14 = UnityEngine_Transform.Find(pUVar14,"SightRear");
			this._rearT_5__6 = pUVar14;
			func_0x026009b8(&this._rearT_5__6,pUVar14);
			if ((this._go_5__3 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._go_5__3), pUVar14 == null)) goto code_r0x028afd4c;
			pUVar14 = UnityEngine_Transform.Find(pUVar14,"SightFront");
			this._frontT_5__7 = pUVar14;
			func_0x026009b8(&this._frontT_5__7,pUVar14);
			if ((this._gun_5__4 == null) || (pWVar27 = this._gun_5__4.data, pWVar27 == null)) goto code_r0x028afd4c;
			iVar20 = pWVar27.pelletsPerShot;
			iVar1 = this.seedBase;
			if (iVar20 < 2) {
				iVar20 = 1;
			}
			this._pellets_5__8 = iVar20;
			pSVar22 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(pSVar22,iVar1 * 7 + 0x10e1);
			this._rng_5__9 = pSVar22;
			func_0x026009b8(&this._rng_5__9,pSVar22);
			if (this._att_5__5 == null) goto code_r0x028afd4c;
			pUVar16 = Wardraft_Weapons_Attachments_GunAttachments.Instance(this._att_5__5,0);
			ppUVar30 = &this._optic_5__10;
			*ppUVar30 = pUVar16;
			func_0x026009b8(ppUVar30,pUVar16);
			pUVar32 = *ppUVar30;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar32,null);
			pWVar23 = 0x0;
			if (bVar3) {
				if (*ppUVar30 == null) goto code_r0x028afd4c;
				pWVar23 =  UnityEngine_GameObject.GetComponentInChildren<object>(*ppUVar30,true,  Method_UnityEngine_GameObject_GetComponentInChildren<OpticZero>__);
			}
			ppWVar37 = &this._zero_5__11;
			*ppWVar37 = pWVar23;
			func_0x026009b8(ppWVar37);
			pUVar32 = this._optic_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar32,null);
			pWVar36 = 0x0;
			if (bVar3) {
				if (*ppUVar30 == null) goto code_r0x028afd4c;
				pWVar36 =  UnityEngine_GameObject.GetComponentInChildren<object>(*ppUVar30,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
			}
			ppWVar39 = &this._scope_5__12;
			*ppWVar39 = pWVar36;
			func_0x026009b8(ppWVar39);
			if (this.sight == 0) {
				if (this._go_5__3 == null) goto code_r0x028afd4c;
				pWVar36 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
			}
			else {
				pWVar36 = 0x0;
			}
			ppWVar42 = &this._builtIn_5__13;
			*ppWVar42 = pWVar36;
			func_0x026009b8(ppWVar42);
			pWVar36 = *ppWVar42;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar3) {
				*ppWVar39 = *ppWVar42;
				func_0x026009b8(ppWVar39);
			}
			pUVar16 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar16,"__TestEye");
			if (pUVar16 == null) goto code_r0x028afd4c;
			pUVar14 = UnityEngine_GameObject.get_transform(pUVar16);
			ppUVar40 = &this._eyeT_5__14;
			*ppUVar40 = pUVar14;
			func_0x026009b8(ppUVar40,pUVar14);
			fVar46 = (float)this.sight;
			if (fVar46 == 0.0) {
				if (this.prefab == null) goto code_r0x028afd4c;
				pSVar10 = UnityEngine_Object.get_name(this.prefab);
				bVar3 = System_String.op_Equality(pSVar10,"Osprey50");
				pSVar10 = "5x(built)";
				if (!bVar3) {
					fVar46 = (float)this.sight;
					goto code_r0x028ae460;
				}
			}
			else {
		code_r0x028ae460:
				auStack_f8._0_8_ = Wardraft_Dev_AttachmentAimSelfTest_Sight_TypeInfo;
				auStack_f8._8_4_ = -NAN;
				auStack_f8._12_4_ = -NAN;
				auStack_f8._16_4_ = fVar46;
				pSVar10 = System_Enum.ToString(auStack_f8);
			}
			if ((__this_04 == null) || (this.prefab == null)) goto code_r0x028afd4c;
			pSVar35 = __this_04.table;
			pSVar41 = UnityEngine_Object.get_name(this.prefab);
			pSVar10 = System_String.Format("{0,-10} {1,-8} |",pSVar41,pSVar10);
			if (pSVar35 == null) goto code_r0x028afd4c;
			System_Text_StringBuilder.Append(pSVar35,pSVar10);
			if (this.sight != 0) {
				pUVar32 = *ppUVar30;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar32,null);
				if (!bVar3) {
					pWVar23 = *ppWVar37;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar23,null);
					if (!bVar3) goto code_r0x028ae5e4;
				}
				if (this.prefab != null) {
					pSVar10 = UnityEngine_Object.get_name(this.prefab);
					auStack_f8._0_4_ = this.sight;
					pIVar12 =  func_0x02600b74(Wardraft_Dev_AttachmentAimSelfTest_Sight_TypeInfo,auStack_f8);
					pSVar10 = System_String.Format("{0} {1}: attachment missing on the gun",pSVar10,pIVar12);
					Wardraft_Dev_AttachmentAimSelfTest.Fail(__this_04,pSVar10,pIVar12);
					if (__this_04.table != null) {
						System_Text_StringBuilder.AppendLine(__this_04.table," (missing)");
						pUVar32 = this._holder_5__2;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar32);
						if (*ppUVar40 != null) {
							pUVar32 =  UnityEngine_Component.get_gameObject(*ppUVar40);
							UnityEngine_Object.Destroy(pUVar32);
							return false;
						}
					}
				}
				goto code_r0x028afd4c;
			}
		code_r0x028ae5e4:
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.__7__wrap14 = Wardraft_Dev_AttachmentAimSelfTest.Ranges;
			func_0x026009b8(&this.__7__wrap14);
			uVar38 = 0;
			this.__7__wrap15 = 0;
		code_r0x028ae620:
			ppSVar13 = &this.__7__wrap14;
			pSVar28 = *ppSVar13;
			if (pSVar28 == null) goto code_r0x028afd4c;
			uVar5 = (uint)pSVar28.Length;
			if ((int)uVar5 <= (int)uVar38) {
				*ppSVar13 = 0x0;
				func_0x026009b8(ppSVar13,0);
				if (__this_04.table == null) goto code_r0x028afd4c;
				System_Text_StringBuilder.AppendLine(__this_04.table);
				if (this._eyeT_5__14 == null) goto code_r0x028afd4c;
				pUVar32 =  UnityEngine_Component.get_gameObject(this._eyeT_5__14);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar32);
				UnityEngine_Object.Destroy(this._holder_5__2);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 6;
				goto code_r0x028afd10;
			}
			if (uVar5 <= uVar38) {
		code_r0x028afd54:
				ThrowIndexOutOfRangeException();
			}
			fVar46 = pSVar28[(int)uVar38];
			this._want_5__20 = 0;
			this._worst_5__18 = 0.0;
			this._got_5__19 = 0;
			this._windowOk_5__21 = true;
			this._range_5__17 = fVar46;
			this._s_5__22 = 0;
			break;
		case 3:
			this.__1__state = -1;
			iVar20 = this._f_5__32 + 1;
			this._f_5__32 = iVar20;
			if (0x1d < iVar20) {
				if (this._scope_5__12 == null) goto code_r0x028afd4c;
				x = this._scope_5__12.cam;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if (this._scope_5__12 == null) goto code_r0x028afd4c;
					if (this._scope_5__12._Active_k__BackingField == false) goto code_r0x028adf48;
					if ((x == null) || (pUVar14 = UnityEngine_Component.get_transform(x), pUVar14 == null)) goto code_r0x028afd4c;
					UVar68 = UnityEngine_Transform.get_position(pUVar14);
					fVar50 = UVar68.z;
					fVar57 = UVar68.y;
					fVar46 = UVar68.x;
					pUVar14 = UnityEngine_Component.get_transform(x);
					if (pUVar14 == null) goto code_r0x028afd4c;
					UVar68 = UnityEngine_Transform.get_forward(pUVar14);
					fVar64 = UVar68.z;
					fVar54 = UVar68.y;
					fVar60 = UVar68.x;
					fVar51 = (this._planeP_5__24).y;
					fVar59 = (this._planeP_5__24).z;
					fVar61 = (this._viewDir_5__23).x;
					fVar65 = (this._viewDir_5__23).y;
					fVar66 = (this._viewDir_5__23).z;
					fVar67 = (this._planeP_5__24).x;
					pWVar17 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo;
					if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar17 = func_0x02600b6c();
					}
					goto code_r0x028af51c;
				}
		code_r0x028adf48:
				if (this.prefab == null) goto code_r0x028afd4c;
				pSVar10 = UnityEngine_Object.get_name(this.prefab);
				pMVar19 = 0x0;
				pSVar10 = System_String.Concat(pSVar10," scope: the scope did not switch on at the eye");
				if (__this_04 == null) goto code_r0x028afd4c;
				Wardraft_Dev_AttachmentAimSelfTest.Fail(__this_04,pSVar10,pMVar19);
				fVar57 = (this._planeP_5__24).y;
				fVar46 = (this._planeP_5__24).z;
				(this._poa_5__26).x = (this._planeP_5__24).x;
				(this._poa_5__26).y = fVar57;
				(this._poa_5__26).z = fVar46;
				goto code_r0x028af52c;
			}
			goto code_r0x028af130;
		case 4:
			this.__1__state = -1;
			goto code_r0x028af71c;
		case 5:
			this._wall_5__25 = 0x0;
			this.__1__state = -1;
			(this._viewDir_5__23).x = 0.0;
			(this._viewDir_5__23).y = 0.0;
			(this._planeP_5__24).y = 0.0;
			(this._planeP_5__24).z = 0.0;
			*(undefined8 *)&(this._viewDir_5__23).z = 0;
			func_0x026009b8(&this._wall_5__25,0);
			(this._poa_5__26).z = 0.0;
			(this._poa_5__26).x = 0.0;
			(this._poa_5__26).y = 0.0;
			*(undefined8 *)&(this._o_5__28).z = 0;
			(this._o_5__28).x = 0.0;
			(this._o_5__28).y = 0.0;
			this._mine_5__30 = 0x0;
			(this._ad_5__29).y = 0.0;
			(this._ad_5__29).z = 0.0;
			func_0x026009b8(&this._mine_5__30,0);
			iVar20 = this._s_5__22 + 1;
			this._s_5__22 = iVar20;
			if (4 < iVar20) {
				if (this._got_5__19 == this._want_5__20) {
					bVar3 = this._worst_5__18 <= 0.02;
				}
				else {
					bVar3 = false;
				}
				if ((bVar3 & this._windowOk_5__21) == 0) {
					pSVar9 = func_0x02600adc(object___TypeInfo,7);
					if ((this.prefab == null) || (pSVar10 = UnityEngine_Object.get_name(this.prefab), pSVar9 == null)) goto code_r0x028afd4c;
					if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) {
		code_r0x028af8dc:
						uVar58 = func_0x02600cac();
						FUN_02600b5c(uVar58,0);
					}
					if ((int)pSVar9.Length == 0) goto code_r0x028afd54;
					pSVar9[0] = pSVar10;
					func_0x026009b8(pSVar9.m_Items,pSVar10);
					auStack_f8._0_4_ = this.sight;
					pIVar12 =  func_0x02600b74(Wardraft_Dev_AttachmentAimSelfTest_Sight_TypeInfo,auStack_f8);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 2) goto code_r0x028afd54;
					pSVar9[1] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 1,pIVar12);
					apSStack_110[0] =  CONCAT44(apSStack_110[0]._4_4_,this._range_5__17);
					pIVar12 = func_0x02600b74(float_TypeInfo,apSStack_110);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 3) goto code_r0x028afd54;
					pSVar9[2] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 2,pIVar12);
					fStack_114 = (float)this._got_5__19;
					pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_114);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 4) goto code_r0x028afd54;
					pSVar9[3] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 3,pIVar12);
					iStack_118 = this._want_5__20;
					pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_118);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 5) goto code_r0x028afd54;
					pSVar9[4] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 4,pIVar12);
					fStack_11c = this._worst_5__18 * 1000.0;
					pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_11c);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 6) goto code_r0x028afd54;
					pSVar9[5] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 5,pIVar12);
					pSVar10 = "{0} {1} {2} m: {3}/{4} hits, worst {5:F1} mm{6}";
					ppSVar21 = &", dot OUTSIDE the window";
					if (this._windowOk_5__21 != false) {
						ppSVar21 = &"";
					}
					pSVar41 = *ppSVar21;
					if ((pSVar41 != null) && (lVar11 = func_0x02600b70(pSVar41,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 7) goto code_r0x028afd54;
					pSVar9[6] = pSVar41;
					func_0x026009b8(pSVar9.m_Items + 6,pSVar41);
					pMVar19 = 0x0;
					pSVar10 = System_String.Format(pSVar10,pSVar9);
					if (__this_04 == null) goto code_r0x028afd4c;
					Wardraft_Dev_AttachmentAimSelfTest.Fail(__this_04,pSVar10,pMVar19);
					pSVar35 = __this_04.table;
					fVar46 = this._worst_5__18 * 1000.0;
					if (999.0 < fVar46) {
						fVar46 = 999.0;
					}
					auStack_f8._0_4_ = fVar46;
					pIVar12 = func_0x02600b74(float_TypeInfo,auStack_f8);
					ppSVar21 = &" FAIL {0,4:F1}mm|";
				}
				else {
					if (__this_04 == null) goto code_r0x028afd4c;
					pSVar35 = __this_04.report;
					pSVar9 = func_0x02600adc(object___TypeInfo,4);
					if ((this.prefab == null) || (pSVar10 = UnityEngine_Object.get_name(this.prefab), pSVar9 == null)) goto code_r0x028afd4c;
					if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((int)pSVar9.Length == 0) goto code_r0x028afd54;
					pSVar9[0] = pSVar10;
					func_0x026009b8(pSVar9.m_Items,pSVar10);
					auStack_f8._0_4_ = this.sight;
					pIVar12 =  func_0x02600b74(Wardraft_Dev_AttachmentAimSelfTest_Sight_TypeInfo,auStack_f8);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 2) goto code_r0x028afd54;
					pSVar9[1] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 1,pIVar12);
					apSStack_110[0] =  CONCAT44(apSStack_110[0]._4_4_,this._range_5__17);
					pIVar12 = func_0x02600b74(float_TypeInfo,apSStack_110);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 3) goto code_r0x028afd54;
					pSVar9[2] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 2,pIVar12);
					fStack_114 = this._worst_5__18 * 1000.0;
					pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_114);
					if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x028af8dc;
					if ((uint)pSVar9.Length < 4) goto code_r0x028afd54;
					pSVar9[3] = pIVar12;
					func_0x026009b8(pSVar9.m_Items + 3,pIVar12);
					pSVar10 = System_String.Format("  PASS  {0} {1} {2} m: worst {3:F1} mm",pSVar9);
					if (pSVar35 == null) goto code_r0x028afd4c;
					System_Text_StringBuilder.AppendLine(pSVar35,pSVar10);
					pSVar35 = __this_04.table;
					auStack_f8._0_4_ = this._worst_5__18 * 1000.0;
					pIVar12 = func_0x02600b74(float_TypeInfo,auStack_f8);
					ppSVar21 = &" PASS {0,4:F1}mm|";
				}
				pSVar10 = System_String.Format(*ppSVar21,pIVar12);
				if (pSVar35 == null) goto code_r0x028afd4c;
				System_Text_StringBuilder.Append(pSVar35,pSVar10);
				uVar38 = this.__7__wrap15 + 1;
				this.__7__wrap15 = uVar38;
				goto code_r0x028ae620;
			}
			break;
		case 6:
			this.__1__state = -1;
			return false;
		}
		if ((this._go_5__3 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._go_5__3), pUVar14 == null)) goto code_r0x028afd4c;
		UVar68.y = (float)(this.seedBase % 4) * 100.0 + 400.0;
		UVar68.x = (float)this._s_5__22 * 250.0 + -600.0;
		UVar68.z = 0.0;
		UnityEngine_Transform.set_position(pUVar14,UVar68);
		if (this._go_5__3 == null) goto code_r0x028afd4c;
		pUVar14 = UnityEngine_GameObject.get_transform(this._go_5__3);
		pSVar22 = this._rng_5__9;
		if (pSVar22 == null) goto code_r0x028afd4c;
		dVar47 = (double)(*(pSVar22.klass.vtable)._8_NextDouble.methodPtr) (pSVar22,(pSVar22.klass.vtable)._8_NextDouble.method);
		pSVar22 = this._rng_5__9;
		if (pSVar22 == null) goto code_r0x028afd4c;
		dVar48 = (double)(*(pSVar22.klass.vtable)._8_NextDouble.methodPtr) (pSVar22,(pSVar22.klass.vtable)._8_NextDouble.method);
		pSVar22 = this._rng_5__9;
		if (pSVar22 == null) goto code_r0x028afd4c;
		dVar49 = (double)(*(pSVar22.klass.vtable)._8_NextDouble.methodPtr) (pSVar22,(pSVar22.klass.vtable)._8_NextDouble.method);
		UVar69.x = (float)(dVar47 * 40.0 + -20.0) * 0.017453292;
		UVar69.y = (float)(dVar48 * 360.0) * 0.017453292;
		UVar69.z = (float)(dVar49 * 30.0 + -15.0) * 0.017453292;
		UVar72 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar69);
		if (pUVar14 == null) goto code_r0x028afd4c;
		UnityEngine_Transform.set_rotation(pUVar14,UVar72);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		pSVar22 = this._rng_5__9;
		if (pSVar22 == null) goto code_r0x028afd4c;
		dVar47 = (double)(*(pSVar22.klass.vtable)._8_NextDouble.methodPtr) (pSVar22,(pSVar22.klass.vtable)._8_NextDouble.method);
		pSVar22 = this._rng_5__9;
		if (pSVar22 == null) goto code_r0x028afd4c;
		dVar48 = (double)(*(pSVar22.klass.vtable)._8_NextDouble.methodPtr) (pSVar22,(pSVar22.klass.vtable)._8_NextDouble.method);
		fVar46 = (float)(dVar47 + dVar47 + -1.0);
		fVar57 = (float)(dVar48 + dVar48 + -1.0);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar50 = SQRT(fVar46 * fVar46 + fVar57 * fVar57 + 0.0);
		if (fVar50 <= 1e-05) {
			pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar46 = (pUVar24.zeroVector).x;
			fVar57 = (pUVar24.zeroVector).y;
			fVar50 = (pUVar24.zeroVector).z;
		}
		else {
			fVar46 = fVar46 / fVar50;
			fVar57 = fVar57 / fVar50;
			fVar50 = 0.0 / fVar50;
		}
		pSVar22 = this._rng_5__9;
		if (pSVar22 == null) goto code_r0x028afd4c;
		dVar47 = (double)(*(pSVar22.klass.vtable)._8_NextDouble.methodPtr) (pSVar22,(pSVar22.klass.vtable)._8_NextDouble.method);
		pWVar36 = this._builtIn_5__13;
		fVar60 = (float)(dVar47 * 0.003);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar46 = fVar46 * fVar60;
		fVar57 = fVar57 * fVar60;
		fVar50 = fVar50 * fVar60;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
		if (bVar3) {
			if ((this._go_5__3 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._go_5__3), pUVar14 == null)) goto code_r0x028afd4c;
			pUVar14 = UnityEngine_Transform.Find(pUVar14,"ScopeLens");
			if ((this._gun_5__4 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._gun_5__4), pUVar15 == null)) goto code_r0x028afd4c;
			UVar68 = UnityEngine_Transform.get_forward(pUVar15);
			fVar54 = UVar68.z;
			fVar51 = UVar68.y;
			fVar60 = UVar68.x;
			if (pUVar14 == null) goto code_r0x028afd4c;
			UVar68 = UnityEngine_Transform.get_position(pUVar14);
			if ((this._gun_5__4 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._gun_5__4), pUVar14 == null)) goto code_r0x028afd4c;
			UVar72 = UnityEngine_Transform.get_rotation(pUVar14);
			point.y = fVar57;
			point.x = fVar46;
			point.z = fVar50;
			UVar69 = UnityEngine_Quaternion.op_Multiply(UVar72,point);
			fVar46 = (UVar68.x - fVar60 * 0.07) + UVar69.x;
			fVar57 = (UVar68.y - fVar51 * 0.07) + UVar69.y;
			fVar50 = (UVar68.z - fVar54 * 0.07) + UVar69.z;
		}
		else if (this.sight == 0) {
			if (this._rearT_5__6 == null) goto code_r0x028afd4c;
			UVar68 = UnityEngine_Transform.get_position(this._rearT_5__6);
			if (this._frontT_5__7 == null) goto code_r0x028afd4c;
			UVar69 = UnityEngine_Transform.get_position(this._frontT_5__7);
			fVar60 = UVar69.x - UVar68.x;
			fVar51 = UVar69.y - UVar68.y;
			fVar54 = UVar69.z - UVar68.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar64 = SQRT(fVar54 * fVar54 + fVar60 * fVar60 + fVar51 * fVar51);
			if (fVar64 <= 1e-05) {
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar60 = (pUVar24.zeroVector).x;
				fVar51 = (pUVar24.zeroVector).y;
				fVar54 = (pUVar24.zeroVector).z;
			}
			else {
				fVar60 = fVar60 / fVar64;
				fVar51 = fVar51 / fVar64;
				fVar54 = fVar54 / fVar64;
			}
			if ((this._gun_5__4 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._gun_5__4), pUVar14 == null)) goto code_r0x028afd4c;
			UVar72 = UnityEngine_Transform.get_rotation(pUVar14);
			UVar70.x = fVar46 * 0.4;
			UVar70.y = fVar57 * 0.4;
			UVar70.z = fVar50 * 0.4;
			UVar70 = UnityEngine_Quaternion.op_Multiply(UVar72,UVar70);
			fVar46 = (UVar68.x - fVar60 * 0.3) + UVar70.x;
			fVar57 = (UVar68.y - fVar51 * 0.3) + UVar70.y;
			fVar50 = (UVar68.z - fVar54 * 0.3) + UVar70.z;
			fVar54 = UVar69.z - fVar50;
			fVar60 = UVar69.x - fVar46;
			fVar51 = UVar69.y - fVar57;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar64 = SQRT(fVar54 * fVar54 + fVar60 * fVar60 + fVar51 * fVar51);
			if (fVar64 <= 1e-05) {
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar60 = (pUVar24.zeroVector).x;
				fVar51 = (pUVar24.zeroVector).y;
				fVar54 = (pUVar24.zeroVector).z;
			}
			else {
				fVar60 = fVar60 / fVar64;
				fVar51 = fVar51 / fVar64;
				fVar54 = fVar54 / fVar64;
			}
		}
		else {
			if ((this._optic_5__10 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._optic_5__10), pUVar14 == null)) goto code_r0x028afd4c;
			pUVar14 = UnityEngine_Transform.Find(pUVar14,"AxisRear");
			if ((this._optic_5__10 == null) || ((pUVar15 = UnityEngine_GameObject.get_transform(this._optic_5__10), pUVar15 == 0x0 || (pUVar15 = UnityEngine_Transform.Find(pUVar15,"AxisFront"), pUVar15 == null)))) goto code_r0x028afd4c;
			UVar68 = UnityEngine_Transform.get_position(pUVar15);
			if (pUVar14 == null) goto code_r0x028afd4c;
			UVar69 = UnityEngine_Transform.get_position(pUVar14);
			fVar60 = UVar68.x - UVar69.x;
			fVar51 = UVar68.y - UVar69.y;
			fVar54 = UVar68.z - UVar69.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar64 = SQRT(fVar54 * fVar54 + fVar60 * fVar60 + fVar51 * fVar51);
			if (fVar64 <= 1e-05) {
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar60 = (pUVar24.zeroVector).x;
				fVar51 = (pUVar24.zeroVector).y;
				fVar54 = (pUVar24.zeroVector).z;
			}
			else {
				fVar60 = fVar60 / fVar64;
				fVar51 = fVar51 / fVar64;
				fVar54 = fVar54 / fVar64;
			}
			iVar20 = this.sight;
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar20 == 4) {
				fVar64 = 0.07;
			}
			else {
				if (this.spec == null) goto code_r0x028afd4c;
				uVar38 = this.spec.kind;
				if (uVar38 < 7) {
					fVar64 = *(float *)(&UNK_0118fde4 /* constant table: float[] {0.45, 0.45, 0.16, 0.16} or int[] {1055286886, 1055286886, 1042536202, 1042536202} */ + (long)(int)uVar38 * 4);
				}
				else {
					fVar64 = 0.16;
				}
			}
			UVar68 = UnityEngine_Transform.get_position(pUVar14);
			if ((this._gun_5__4 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._gun_5__4), pUVar14 == null)) goto code_r0x028afd4c;
			UVar72 = UnityEngine_Transform.get_rotation(pUVar14);
			UVar71.y = fVar57;
			UVar71.x = fVar46;
			UVar71.z = fVar50;
			UVar69 = UnityEngine_Quaternion.op_Multiply(UVar72,UVar71);
			fVar46 = (UVar68.x - fVar60 * fVar64) + UVar69.x;
			fVar57 = (UVar68.y - fVar51 * fVar64) + UVar69.y;
			fVar50 = (UVar68.z - fVar54 * fVar64) + UVar69.z;
		}
		(this._viewDir_5__23).x = fVar60;
		(this._viewDir_5__23).y = fVar51;
		(this._viewDir_5__23).z = fVar54;
		auStack_f8._0_8_ = 0x0;
		auStack_f8._8_4_ = 0.0;
		auStack_f8._12_4_ = 0.0;
		value.y = fVar57;
		value.x = fVar46;
		value.z = fVar50;
		System_Nullable<Vector3>.ctor(auStack_f8,value, Method_System_Nullable<Vector3>__ctor__);
		pWVar2 = Wardraft_Weapons_SightEye_TypeInfo;
		apSStack_110[1] = auStack_f8._8_8_;
		apSStack_110[0] = auStack_f8._0_8_;
		pWVar29 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
		(pWVar29.TestRight).value.y = (float)auStack_f8._8_4_;
		(pWVar29.TestRight).value.z = (float)auStack_f8._12_4_;
		(pWVar29.TestRight).hasValue = (bool)auStack_f8[0];
		*(undefined3 *)&(pWVar29.TestRight).field_0x1 = auStack_f8._1_3_;
		(pWVar29.TestRight).value.x = (float)auStack_f8._4_4_;
		pWVar29 = pWVar2.static_fields;
		(pWVar29.TestLeft).value.y = (float)auStack_f8._8_4_;
		(pWVar29.TestLeft).value.z = (float)auStack_f8._12_4_;
		(pWVar29.TestLeft).hasValue = (bool)auStack_f8[0];
		*(undefined3 *)&(pWVar29.TestLeft).field_0x1 = auStack_f8._1_3_;
		(pWVar29.TestLeft).value.x = (float)auStack_f8._4_4_;
		if (this._gun_5__4 == null) goto code_r0x028afd4c;
		pUVar15 = this._eyeT_5__14;
		UVar68 = this._viewDir_5__23;
		pUVar14 = UnityEngine_Component.get_transform(this._gun_5__4);
		if (pUVar14 == null) goto code_r0x028afd4c;
		UVar69 = UnityEngine_Transform.get_up(pUVar14);
		UVar72 = UnityEngine_Quaternion.LookRotation(UVar68,UVar69);
		if (pUVar15 == null) goto code_r0x028afd4c;
		position.y = fVar57;
		position.x = fVar46;
		position.z = fVar50;
		UnityEngine_Transform.SetPositionAndRotation(pUVar15,position,UVar72);
		fVar60 = this._range_5__17;
		fVar51 = (this._viewDir_5__23).y;
		fVar54 = (this._viewDir_5__23).z;
		(this._planeP_5__24).x = fVar46 + (this._viewDir_5__23).x * fVar60;
		(this._planeP_5__24).y = fVar57 + fVar51 * fVar60;
		(this._planeP_5__24).z = fVar50 + fVar54 * fVar60;
		pUVar16 = UnityEngine_GameObject.CreatePrimitive(3);
		ppUVar30 = &this._wall_5__25;
		*ppUVar30 = pUVar16;
		func_0x026009b8(ppUVar30,pUVar16);
		if (*ppUVar30 == null) goto code_r0x028afd4c;
		UnityEngine_Object.set_name(*ppUVar30,"__AimWall");
		if ((*ppUVar30 == null) || (__this_00 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar30,  Method_UnityEngine_GameObject_GetComponent<Renderer>__), __this_00 == null)) goto code_r0x028afd4c;
		UnityEngine_Renderer.set_enabled(__this_00,false);
		if (*ppUVar30 == null) goto code_r0x028afd4c;
		pUVar14 = UnityEngine_GameObject.get_transform(*ppUVar30);
		UVar72 = UnityEngine_Quaternion.LookRotation(this._viewDir_5__23);
		if (pUVar14 == null) goto code_r0x028afd4c;
		UnityEngine_Transform.set_rotation(pUVar14,UVar72);
		if ((*ppUVar30 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(*ppUVar30), pUVar14 == null)) goto code_r0x028afd4c;
		value_00.z = 0.2;
		value_00.x = 8.0;
		value_00.y = 8.0;
		UnityEngine_Transform.set_localScale(pUVar14,value_00);
		if ((*ppUVar30 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(*ppUVar30), pUVar14 == null)) goto code_r0x028afd4c;
		uVar55 = (this._viewDir_5__23).x;
		uVar56 = (this._viewDir_5__23).y;
		uVar52 = (this._planeP_5__24).x;
		uVar53 = (this._planeP_5__24).y;
		value_01.x = (float)uVar52 + (float)uVar55 * 0.1;
		value_01.z = (this._planeP_5__24).z + (this._viewDir_5__23).z * 0.1;
		value_01.y = (float)uVar53 + (float)uVar56 * 0.1;
		UnityEngine_Transform.set_position(pUVar14,value_01);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		pWVar36 = this._builtIn_5__13;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
		if (!bVar3) {
			iVar20 = this.sight;
			if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((iVar20 != 4) && (iVar20 = this.sight, iVar20 != 4)) {
				if (iVar20 == 3) {
					if (this._zero_5__11 == null) goto code_r0x028afd4c;
					Wardraft_Weapons_OpticZero.Predict(this._zero_5__11,-1.0);
					pWVar23 = this._zero_5__11;
					if (pWVar23 == null) goto code_r0x028afd4c;
					fVar60 = (pWVar23._TargetWorld_k__BackingField).x;
					fVar54 = (pWVar23._TargetWorld_k__BackingField).y;
					fVar64 = (pWVar23._TargetWorld_k__BackingField).z;
		code_r0x028af254:
					if (((this._optic_5__10 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._optic_5__10), pUVar14 == null)) || (pUVar14 = UnityEngine_Transform.Find(pUVar14,"Lens"), pUVar14 == null)) goto code_r0x028afd4c;
					UnityEngine_Component.GetComponent<object>(pUVar14, Method_UnityEngine_Component_GetComponent<Renderer>__);
					fVar60 = fVar60 - fVar46;
					fVar54 = fVar54 - fVar57;
					fVar64 = fVar64 - fVar50;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar51 = SQRT(fVar64 * fVar64 + fVar60 * fVar60 + fVar54 * fVar54);
					if (fVar51 <= 1e-05) {
						pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar60 = (pUVar24.zeroVector).x;
						fVar54 = (pUVar24.zeroVector).y;
						fVar64 = (pUVar24.zeroVector).z;
					}
					else {
						fVar60 = fVar60 / fVar51;
						fVar54 = fVar54 / fVar51;
						fVar64 = fVar64 / fVar51;
					}
					UVar68 = UnityEngine_Transform.get_forward(pUVar14);
					fVar51 = fVar64 * UVar68.z + fVar60 * UVar68.x + fVar54 * UVar68.y;
					UVar69 = UnityEngine_Transform.get_position(pUVar14);
					if (ABS(fVar51) <= 1e-06) {
						fVar51 = 1e-06;
					}
					fVar51 = (UVar68.z * (UVar69.z - fVar50) + UVar68.x * (UVar69.x - fVar46) + UVar68.y * (UVar69.y - fVar57)) / fVar51;
					position_00.x = fVar46 + fVar60 * fVar51;
					position_00.y = fVar57 + fVar54 * fVar51;
					position_00.z = fVar50 + fVar64 * fVar51;
					UVar68 = UnityEngine_Transform.InverseTransformPoint(pUVar14,position_00);
					__this_01 =  UnityEngine_Component.GetComponent<object>(pUVar14,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
					if ((__this_01 == null) || (__this_02 = UnityEngine_MeshFilter.get_sharedMesh(__this_01), __this_02 == null)) goto code_r0x028afd4c;
					UnityEngine_Mesh.get_bounds(auStack_f8,__this_02);
					if (((float)auStack_f8._12_4_ < ABS(UVar68.x)) || ((float)auStack_f8._16_4_ < ABS(UVar68.y))) {
						this._windowOk_5__21 = false;
					}
					fVar51 = (this._planeP_5__24).y;
					fVar59 = (this._planeP_5__24).z;
					fVar61 = (this._viewDir_5__23).x;
					fVar65 = (this._viewDir_5__23).y;
					fVar66 = (this._viewDir_5__23).z;
					fVar67 = (this._planeP_5__24).x;
					pWVar17 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo;
					if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar17 = func_0x02600b6c();
					}
				}
				else {
					if (iVar20 != 0) {
						if (((this._optic_5__10 == null) || (pUVar14 = UnityEngine_GameObject.get_transform(this._optic_5__10), pUVar14 == null)) || (pUVar14 = UnityEngine_Transform.Find(pUVar14,"Lens"), pUVar14 == null)) goto code_r0x028afd4c;
						UVar68 = UnityEngine_Transform.get_position(pUVar14);
						fVar64 = UVar68.z;
						fVar54 = UVar68.y;
						fVar60 = UVar68.x;
						goto code_r0x028af254;
					}
					if (this._frontT_5__7 == null) goto code_r0x028afd4c;
					UVar68 = UnityEngine_Transform.get_position(this._frontT_5__7);
					fVar60 = UVar68.x - fVar46;
					fVar54 = UVar68.y - fVar57;
					fVar64 = UVar68.z - fVar50;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar51 = SQRT(fVar64 * fVar64 + fVar60 * fVar60 + fVar54 * fVar54);
					if (fVar51 <= 1e-05) {
						pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar60 = (pUVar24.zeroVector).x;
						fVar54 = (pUVar24.zeroVector).y;
						fVar64 = (pUVar24.zeroVector).z;
					}
					else {
						fVar60 = fVar60 / fVar51;
						fVar54 = fVar54 / fVar51;
						fVar64 = fVar64 / fVar51;
					}
					fVar51 = (this._planeP_5__24).y;
					fVar59 = (this._planeP_5__24).z;
					fVar61 = (this._viewDir_5__23).x;
					fVar65 = (this._viewDir_5__23).y;
					fVar66 = (this._viewDir_5__23).z;
					fVar67 = (this._planeP_5__24).x;
					pWVar17 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo;
					if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar17 = func_0x02600b6c();
					}
				}
		code_r0x028af51c:
				p.y = fVar51;
				p.x = fVar67;
				p.z = fVar59;
				n.y = fVar65;
				n.x = fVar61;
				n.z = fVar66;
				o.y = fVar57;
				o.x = fVar46;
				o.z = fVar50;
				d.y = fVar54;
				d.x = fVar60;
				d.z = fVar64;
				UVar68 = Wardraft_Dev_AttachmentAimSelfTest.Plane(o,d,p,n,pWVar17);
				(this._poa_5__26).x = UVar68.x;
				(this._poa_5__26).y = UVar68.y;
				(this._poa_5__26).z = UVar68.z;
				if (__this_04 == null) {
		code_r0x028afd4c:
					ThrowNullReferenceException();
				}
		code_r0x028af52c:
				if (__this_04.hits == null) goto code_r0x028afd4c;
				FUN_0434ca28(__this_04.hits, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_Clear__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				__this_03 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(__this_03,pSVar9, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
				pSVar22 = this._rng_5__9;
				if (pSVar22 == null) goto code_r0x028afd4c;
				uVar4 = (*(pSVar22.klass.vtable)._6_Next.methodPtr) (pSVar22,0,0x10000,(pSVar22.klass.vtable)._6_Next.method);
				this._seed_5__27 = uVar4;
				if (this._gun_5__4 == null) goto code_r0x028afd4c;
				Wardraft_Weapons_Gun.GetAimRay(this._gun_5__4,&this._o_5__28,&this._ad_5__29);
				if (this._gun_5__4 == null) goto code_r0x028afd4c;
				Wardraft_Weapons_Gun.FireTestAimShot(this._gun_5__4,this._seed_5__27,(ushort)this._s_5__22);
				pSVar18 =  func_0x02600c80(System_Collections_Generic_List<Bullet>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar18, Method_System_Collections_Generic_List<Bullet>__ctor__);
				this._mine_5__30 = pSVar18;
				func_0x026009b8(&this._mine_5__30,pSVar18);
				pSVar9 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				if (pSVar9 == null) goto code_r0x028afd4c;
				if (0 < (int)pSVar9.Length) {
					uVar43 = 0;
					uVar25 = pSVar9.Length & 0xffffffff;
					do {
						if (uVar25 <= uVar43) goto code_r0x028afd54;
						if (__this_03 == null) goto code_r0x028afd4c;
						item = pSVar9[uVar43];
						bVar3 = System_Collections_Generic_HashSet<object>.Contains(__this_03,item,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
						pMVar19 = Method_System_Collections_Generic_List<Bullet>_Add__;
						if (!bVar3) {
							pSVar18 = this._mine_5__30;
							if (pSVar18 == null) goto code_r0x028afd4c;
							pWVar26 = pSVar18._items;
							pSVar18._version = pSVar18._version + 1;
							if (pWVar26 == null) goto code_r0x028afd4c;
							uVar38 = pSVar18._size;
							if (uVar38 < (uint)pWVar26.Length) {
								pSVar18._size = uVar38 + 1;
								pWVar26[(int)uVar38] = item;
								func_0x026009b8(pWVar26.m_Items + (int)uVar38,item);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar18,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar38 = (uint)pSVar9.Length;
						uVar25 = (ulong)uVar38;
						uVar43 = uVar43 + 1;
					} while ((long)uVar43 < (long)(int)uVar38);
				}
				this._want_5__20 = this._pellets_5__8 + this._want_5__20;
				fVar46 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__31 = fVar46 + 3.0;
		code_r0x028af71c:
				fVar46 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar46 < this._until_5__31) {
					if (this._mine_5__30 == null) goto code_r0x028afd4c;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_f8, this._mine_5__30,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					SStack_c0._current = CONCAT44(fStack_e4,auStack_f8._16_4_);
					SStack_c0._index = auStack_f8._8_4_;
					SStack_c0._version = auStack_f8._12_4_;
					SStack_c0._list = auStack_f8._0_8_;
					uVar38 = 1;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar3) {
						uVar5 = FUN_0434ca94(__this_04.hits,SStack_c0._current, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_ContainsKey__);
						uVar38 = uVar38 & uVar5;
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
					if (uVar38 == 0) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar20 = 4;
						goto code_r0x028afd10;
					}
				}
				if (this._pellets_5__8 == 1) {
					if (this._mine_5__30 == null) goto code_r0x028afd4c;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_f8, this._mine_5__30,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					SStack_c0._current = CONCAT44(fStack_e4,auStack_f8._16_4_);
					SStack_c0._index = auStack_f8._8_4_;
					SStack_c0._version = auStack_f8._12_4_;
					SStack_c0._list = auStack_f8._0_8_;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar3) {
						bVar3 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue( __this_04.hits,SStack_c0._current,&UStack_d0,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
						fVar50 = UStack_d0.z;
						fVar57 = UStack_d0.y;
						fVar46 = UStack_d0.x;
						if (bVar3) {
							fVar60 = this._worst_5__18;
							fVar51 = (this._poa_5__26).x;
							uVar62 = (this._poa_5__26).y;
							uVar63 = (this._poa_5__26).z;
							this._got_5__19 = this._got_5__19 + 1;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar46 = fVar46 - fVar51;
							fVar46 = SQRT((fVar50 - (float)uVar63) * (fVar50 - (float)uVar63) + fVar46 * fVar46 + (fVar57 - (float)uVar62) * (fVar57 - (float)uVar62));
							if (fVar60 <= fVar46) {
								fVar60 = fVar46;
							}
							this._worst_5__18 = fVar60;
						}
					}
				}
				else {
					fVar46 = this._worst_5__18;
					UVar71 = this._o_5__28;
					UVar70 = this._ad_5__29;
					UVar69 = this._viewDir_5__23;
					UVar68 = this._planeP_5__24;
					pWVar17 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo;
					if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar17 = func_0x02600b6c();
					}
					UVar68 = Wardraft_Dev_AttachmentAimSelfTest.Plane(UVar71,UVar70,UVar68,UVar69,pWVar17);
					fVar60 = (this._poa_5__26).x;
					fVar50 = (this._poa_5__26).y;
					fVar57 = (this._poa_5__26).z;
					fVar60 = UVar68.x - fVar60;
					fVar50 = UVar68.y - fVar50;
					fVar57 = UVar68.z - fVar57;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar57 = SQRT(fVar57 * fVar57 + fVar60 * fVar60 + fVar50 * fVar50);
					uStack_d4 = this._seed_5__27 ^ 0x9e3779b9;
					if (fVar46 <= fVar57) {
						fVar46 = fVar57;
					}
					this._worst_5__18 = fVar46;
					UVar72 = UnityEngine_Quaternion.LookRotation(this._ad_5__29);
					lVar11 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,this._pellets_5__8);
					if (0 < this._pellets_5__8) {
						uVar43 = 0;
						pfVar44 = (float *)(lVar11 + 0x28);
						do {
							if ((this._gun_5__4 == null) || (pWVar27 = this._gun_5__4.data, pWVar27 == null)) goto code_r0x028afd4c;
							fVar46 = pWVar27.pelletSpread;
							UVar68 = this._o_5__28;
							if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar69 = Wardraft_Weapons_Gun.PelletDirection(&uStack_d4,fVar46);
							UVar71 = UnityEngine_Quaternion.op_Multiply(UVar72,UVar69);
							UVar70 = this._viewDir_5__23;
							UVar69 = this._planeP_5__24;
							pWVar17 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo;
							if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
								pWVar17 = func_0x02600b6c();
							}
							UVar68 = Wardraft_Dev_AttachmentAimSelfTest.Plane(UVar68,UVar71,UVar69,UVar70,pWVar17);
							if (lVar11 == 0) goto code_r0x028afd4c;
							if (*(uint *)(lVar11 + 0x18) <= uVar43) goto code_r0x028afd54;
							pfVar44[-2] = UVar68.x;
							pfVar44[-1] = UVar68.y;
							*pfVar44 = UVar68.z;
							uVar43 = uVar43 + 1;
							pfVar44 = pfVar44 + 3;
						} while ((long)uVar43 < (long)this._pellets_5__8);
					}
					if (this._mine_5__30 == null) goto code_r0x028afd4c;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_f8, this._mine_5__30,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					SStack_c0._current = CONCAT44(fStack_e4,auStack_f8._16_4_);
					SStack_c0._index = auStack_f8._8_4_;
					SStack_c0._version = auStack_f8._12_4_;
					SStack_c0._list = auStack_f8._0_8_;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar3) {
						bVar3 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue( __this_04.hits,SStack_c0._current,&UStack_e0,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
						if (bVar3) {
							this._got_5__19 = this._got_5__19 + 1;
							if ((int)*(ulong *)(lVar11 + 0x18) < 1) {
								fVar46 = 3.4028235e+38;
							}
							else {
								uVar43 = 0;
								uVar25 = *(ulong *)(lVar11 + 0x18) & 0xffffffff;
								fVar46 = 3.4028235e+38;
								puVar45 = (undefined8 *)(lVar11 + 0x24);
								do {
									fVar60 = UStack_e0.z;
									fVar50 = UStack_e0.y;
									fVar57 = UStack_e0.x;
									fVar51 = *(float *)((long)puVar45 + -4);
									uVar58 = *puVar45;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar57 = fVar57 - fVar51;
									fVar50 = fVar50 - (float)uVar58;
									fVar60 = fVar60 - (float)((ulong)uVar58 >> 0x20);
									uVar25 = (ulong)*(uint *)(lVar11 + 0x18);
									fVar57 = SQRT(fVar60 * fVar60 + fVar57 * fVar57 + fVar50 * fVar50);
									uVar43 = uVar43 + 1;
									if (fVar57 <= fVar46) {
										fVar46 = fVar57;
									}
									puVar45 = (undefined8 *)((long)puVar45 + 0xc);
								} while ((long)uVar43 < (long)(int)*(uint *)(lVar11 + 0x18));
							}
							fVar57 = this._worst_5__18;
							if (this._worst_5__18 <= fVar46) {
								fVar57 = fVar46;
							}
							this._worst_5__18 = fVar57;
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
				pUVar32 = this._wall_5__25;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar32);
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppUVar40 = &Wardraft_Weapons_ScopeView.TestEye;
				*ppUVar40 = 0x0;
				func_0x026009b8(ppUVar40,0);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar20 = 5;
				goto code_r0x028afd10;
			}
		}
		pUVar14 = this._eyeT_5__14;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppUVar40 = &Wardraft_Weapons_ScopeView.TestEye;
		*ppUVar40 = pUVar14;
		func_0x026009b8(ppUVar40,pUVar14);
		this._f_5__32 = 0;
		code_r0x028af130:
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar20 = 3;
		code_r0x028afd10:
		this.__1__state = iVar20;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AttachmentAimSelfTest_<TestOne>d__31_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class AttachmentAimSelfTest : MonoBehaviour // TypeDefIndex: 763
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <Table>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x14
	private static readonly string[] Keys; // 0x18
	private static readonly float[] Ranges; // 0x20
	private const int ShotsPerRange = 5;
	private const float Tolerance = 0.02;
	private StringBuilder report; // 0x20
	private StringBuilder table; // 0x28
	private int failures; // 0x30
	private readonly Dictionary<Bullet, Vector3> hits; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static string Table { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentAimSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_AttachmentAimSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AttachmentAimSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo.static_fields;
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
	public static string get_Table()
	{
		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentAimSelfTest._Table_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Table(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_AttachmentAimSelfTest._Table_k__BackingField;
		*ppSVar4 = value;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentAimSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AttachmentAimSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentAimSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentAimSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AttachmentAimSelfTest._Failures_k__BackingField = value;
		return;
	}

	private static bool Magnified(AttachmentAimSelfTest.Sight s)
	{
		return s == 4;
	}

	private static AttachmentId IdOf(AttachmentAimSelfTest.Sight s)
	{
		if (s - 1U < 3) {
			return (byte)(0x2010a >> (ulong)((s - 1U & 3) << 3));
		}
		return 0xc;
	}

	private void OnHit(Bullet b, Vector3 p)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		uint uVar4;
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *pSVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		Il2CppClass *pIVar8;
		long lVar9;
		uint uVar10;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar11;
		System_Int32_array *pSVar12;
		ulonglong uVar13;
		ulong uVar14;
		int *piVar15;
		int *piVar16;
		undefined8 *puVar17;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar18;
		undefined8 uVar19;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar20;
		int iVar21;
		uint uVar22;
		long lVar23;

		pSVar5 = this.hits;
		lVar9 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_set_Item__ + 0x20) + 0xc0) + 0x100);
		if (b == null) {
			FUN_04b6142c(5);
		}
		pSVar5._version = pSVar5._version + 1;
		if (pSVar5._buckets == null) {
			FUN_0434d234(pSVar5,0,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x10));
		}
		pSVar18 = pSVar5._comparer;
		pSVar20 = pSVar5._entries;
		if (pSVar18 == null) {
			if (b == null) goto LAB_0434d748;
			uVar4 = (*(b.klass.vtable)._2_GetHashCode.methodPtr) (b,(b.klass.vtable)._2_GetHashCode.method);
		}
		else {
			pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 8);
			if (((pIVar8._2).field_0x6d & 1) == 0) {
				pIVar8 = func_0x025e34b4(pIVar8);
			}
			pSVar11 = pSVar18.klass;
			uVar1._0_1_ = (pSVar11._2).rank;
			uVar1._1_1_ = (pSVar11._2).minimumAlignment;
			uVar14 = (ulong)uVar1;
			if (uVar14 != 0) {
				piVar15 = &((pSVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == pIVar8) {
						pVVar6 = pSVar11.vtable + (*piVar15 + 1);
						goto LAB_0434d418;
					}
					uVar14 = uVar14 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar14 != 0);
			}
			pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar8,1);
		LAB_0434d418:
			uVar4 = (*pVVar6.methodPtr)(pSVar18,b,pVVar6.method);
		}
		pSVar12 = pSVar5._buckets;
		if (pSVar12 == null) goto LAB_0434d748;
		uVar22 = (uint)pSVar12.Length;
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar22 != 0) {
			iVar21 = (int)uVar4 / (int)uVar22;
		}
		uVar10 = uVar4 - iVar21 * uVar22;
		if (uVar10 < uVar22) {
			piVar15 = pSVar12.m_Items + uVar10;
			uVar22 = *piVar15 - 1;
			if (pSVar18 == null) {
				plVar7 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x18));
				if (pSVar20 == null) goto LAB_0434d748;
				uVar13 = pSVar20.Length;
				uVar10 = (uint)uVar13;
				if (uVar22 < uVar10) {
					iVar21 = 0;
					do {
						uVar10 = (uint)uVar13;
						lVar23 = (long)(int)uVar22;
						if (*(uint *)((long)pSVar20.m_Items + lVar23 * 0x20) == uVar4) {
							if (plVar7 == (long *)0x0) goto LAB_0434d748;
							uVar14 = (**(code **)(*plVar7 + 0x1b8)) (plVar7,*(undefined8 *)((long)pSVar20.m_Items + lVar23 * 0x20 + 8),b,*(undefined8 *)(*plVar7 + 0x1c0));
							if ((uVar14 & 1) != 0) {
								if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
								goto LAB_0434d724;
							}
							uVar10 = (uint)pSVar20.Length;
						}
						if (uVar10 <= uVar22) goto LAB_0434d744;
						uVar22 = *(uint *)((long)pSVar20.m_Items + lVar23 * 0x20 + 4);
						if ((int)uVar10 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = pSVar20.Length;
						iVar21 = iVar21 + 1;
						uVar10 = (uint)uVar13;
					} while (uVar22 < uVar10);
				}
			}
			else {
				if (pSVar20 == null) goto LAB_0434d748;
				uVar13 = pSVar20.Length;
				uVar10 = (uint)uVar13;
				if (uVar22 < uVar10) {
					iVar21 = 0;
					do {
						uVar10 = (uint)uVar13;
						lVar23 = (long)(int)uVar22;
						if (*(uint *)((long)pSVar20.m_Items + lVar23 * 0x20) == uVar4) {
							uVar19 = *(undefined8 *)((long)pSVar20.m_Items + lVar23 * 0x20 + 8);
							pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 8);
							if (((pIVar8._2).field_0x6d & 1) == 0) {
								pIVar8 = func_0x025e34b4(pIVar8);
							}
							pSVar11 = pSVar18.klass;
							uVar2._0_1_ = (pSVar11._2).rank;
							uVar2._1_1_ = (pSVar11._2).minimumAlignment;
							uVar14 = (ulong)uVar2;
							if (uVar14 != 0) {
								piVar16 = &((pSVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == pIVar8) {
										pVVar6 = pSVar11.vtable + *piVar16;
										goto LAB_0434d4ec;
									}
									uVar14 = uVar14 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar14 != 0);
							}
							pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar8,0);
		LAB_0434d4ec:
							uVar14 = (*pVVar6.methodPtr)(pSVar18,uVar19,b,pVVar6.method);
							if ((uVar14 & 1) != 0) {
								if (uVar22 < (uint)pSVar20.Length) {
		LAB_0434d724:
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x10) = p.x;
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x14) = p.y;
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x18) = p.z;
									return;
								}
								goto LAB_0434d744;
							}
							uVar10 = (uint)pSVar20.Length;
						}
						if (uVar10 <= uVar22) goto LAB_0434d744;
						uVar22 = *(uint *)((long)pSVar20.m_Items + lVar23 * 0x20 + 4);
						if ((int)uVar10 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = pSVar20.Length;
						iVar21 = iVar21 + 1;
						uVar10 = (uint)uVar13;
					} while (uVar22 < uVar10);
				}
			}
			if (pSVar5._freeCount < 1) {
				uVar22 = pSVar5._count;
				if (uVar22 == uVar10) {
					FUN_0434db0c(pSVar5,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x1a0));
					pSVar12 = pSVar5._buckets;
					pSVar5._count = uVar22 + 1;
					if (pSVar12 == null) goto LAB_0434d748;
					uVar10 = (uint)pSVar12.Length;
					iVar21 = 0;
					if (uVar10 != 0) {
						iVar21 = (int)uVar4 / (int)uVar10;
					}
					uVar3 = uVar4 - iVar21 * uVar10;
					if (uVar10 <= uVar3) goto LAB_0434d744;
					pSVar20 = pSVar5._entries;
					piVar15 = pSVar12.m_Items + uVar3;
				}
				else {
					pSVar20 = pSVar5._entries;
					pSVar5._count = uVar22 + 1;
				}
				if (pSVar20 == null) {
		LAB_0434d748:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
				lVar9 = (long)(int)uVar22;
			}
			else {
				pSVar5._freeCount = pSVar5._freeCount + -1;
				uVar22 = pSVar5._freeList;
				if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
				lVar9 = (long)(int)uVar22;
				pSVar5._freeList = *(int *)((long)pSVar20.m_Items + lVar9 * 0x20 + 4);
			}
			*(uint *)((long)pSVar20.m_Items + lVar9 * 0x20) = uVar4;
			iVar21 = *piVar15;
			puVar17 = (undefined8 *)((long)pSVar20.m_Items + lVar9 * 0x20 + 8);
			*puVar17 = b;
			*(int *)((long)pSVar20.m_Items + lVar9 * 0x20 + 4) = iVar21 + -1;
			func_0x026009b8(puVar17,b);
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x10) = p.x;
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x14) = p.y;
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x18) = p.z;
			*piVar15 = uVar22 + 1;
			return;
		}
		LAB_0434d744:
		ThrowIndexOutOfRangeException();
	}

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

		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AttachmentAimSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_AttachmentAimSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_AttachmentAimSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(AttachmentAimSelfTest.<Test>d__29))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AttachmentAimSelfTest_<Test>d__29_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Fail(string s)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.failures = this.failures + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL  ",s);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(AttachmentAimSelfTest.<TestOne>d__31))]
	private IEnumerator TestOne(GameObject prefab, GunSpec spec, AttachmentAimSelfTest.Sight sight, int seedBase)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AttachmentAimSelfTest_<TestOne>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = prefab;
		func_0x026009b8(&__this_00[1].monitor,prefab);
		__this_00[2].monitor = spec;
		func_0x026009b8(&__this_00[2].monitor,spec);
		*(int *)&__this_00[1].field_0x10 = sight;
		*(int *)&__this_00[1].field_0x14 = seedBase;
		return __this_00;
	}

	private static Vector3 Plane(Vector3 o, Vector3 d, Vector3 p, Vector3 n)
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		fVar1 = d.z * n.z + d.x * n.x + d.y * n.y;
		if (ABS(fVar1) <= 1e-06) {
			fVar1 = 1e-06;
		}
		fVar1 = ((p.z - o.z) * n.z + (p.x - o.x) * n.x + (p.y - o.y) * n.y) / fVar1;
		UVar2.x = o.x + d.x * fVar1;
		UVar2.y = o.y + d.y * fVar1;
		UVar2.z = o.z + d.z * fVar1;
		return UVar2;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Bullet,_Vector3>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_Vector3>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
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
		Wardraft_Dev_AttachmentAimSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_AttachmentAimSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_AttachmentAimSelfTest_TypeInfo.static_fields;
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

