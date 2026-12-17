// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MuzzleFlashSelfTest.<>c // TypeDefIndex: 1293
{
	// Fields
	public static readonly MuzzleFlashSelfTest.<>c <>9; // 0x0
	public static Predicate<Renderer> <>9__21_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MuzzleFlashSelfTest___c_o *this;
		Wardraft_Dev_MuzzleFlashSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_MuzzleFlashSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_MuzzleFlashSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_MuzzleFlashSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <OneGun>b__21_0(Renderer r)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (r == null) {
			bVar1 = 1;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = FUN_05467298(r);
			bVar1 = bVar1 ^ 1;
		}
		return (bool)(bVar1 & 1);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MuzzleFlashSelfTest.<Guarded>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1294
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleFlashSelfTest <>4__this; // 0x20
	private IEnumerator <e>5__2; // 0x28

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
		ushort uVar1;
		ushort uVar2;
		System_Collections_IEnumerator_o *pSVar3;
		VirtualInvokeData *pVVar4;
		Il2CppObject *pIVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Collections_IEnumerator_c *pSVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Dev_MuzzleFlashSelfTest_o *__this_00;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Dev_MuzzleFlashSelfTest._Running_k__BackingField = true;
			pSVar3 = Wardraft_Dev_MuzzleFlashSelfTest.Test(__this_00,method);
			this._e_5__2 = pSVar3;
			func_0x026009b8();
		}
		pSVar3 = this._e_5__2;
		pSVar6 = pSVar3.klass;
		uVar1._0_1_ = (pSVar6._2).rank;
		uVar1._1_1_ = (pSVar6._2).minimumAlignment;
		uVar7 = (ulong)uVar1;
		if (uVar7 != 0) {
			piVar8 = &((pSVar6._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
					pVVar4 = pSVar6.vtable + *piVar8;
					goto LAB_02a77ff0;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		pVVar4 = (VirtualInvokeData *)func_0x025e35b8(pSVar3,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a77ff0:
		uVar7 = (*pVVar4.methodPtr)(pSVar3,pVVar4.method);
		if ((uVar7 & 1) == 0) {
			return false;
		}
		pSVar3 = this._e_5__2;
		pSVar6 = pSVar3.klass;
		uVar2._0_1_ = (pSVar6._2).rank;
		uVar2._1_1_ = (pSVar6._2).minimumAlignment;
		uVar7 = (ulong)uVar2;
		if (uVar7 != 0) {
			piVar8 = &((pSVar6._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
					pVVar4 = pSVar6.vtable + (*piVar8 + 1);
					goto LAB_02a78060;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		pVVar4 = (VirtualInvokeData *)func_0x025e35b8(pSVar3,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02a78060:
		pIVar5 = (*pVVar4.methodPtr)(pSVar3,pVVar4.method);
		this.__2__current = pIVar5;
		func_0x026009b8(&this.__2__current);
		this.__1__state = 1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleFlashSelfTest_<Guarded>d__19_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleFlashSelfTest.<OneGun>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1295
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string key; // 0x20
	public GameObject prefab; // 0x28
	public MuzzleFlashSelfTest <>4__this; // 0x30
	private GameObject <holder>5__2; // 0x38
	private GameObject <go>5__3; // 0x40
	private Gun <gun>5__4; // 0x48
	private GunAttachments <att>5__5; // 0x50
	private MuzzleEffects <fx>5__6; // 0x58
	private List<AttachmentId> <devices>5__7; // 0x60
	private GameObject <camGo>5__8; // 0x68
	private Camera <cam>5__9; // 0x70
	private RenderTexture <rt>5__10; // 0x78
	private Texture2D <tex>5__11; // 0x80
	private Dictionary<AttachmentId, float> <energy>5__12; // 0x88
	private List<Renderer> <gunRenderers>5__13; // 0x90
	private List.Enumerator<AttachmentId> <>7__wrap13; // 0x98
	private AttachmentId <dev>5__15; // 0xB0
	private string <dname>5__16; // 0xB8
	private float <until>5__17; // 0xC0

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
		uint uVar1;

		uVar1 = this.__1__state + 3;
		if ((uVar1 < 7) && ((1 << (ulong)(uVar1 & 0x1f) & 0x61U) != 0)) {
			this.__1__state = -1;
			return;
		}
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		long lVar2;
		Wardraft_Dev_MuzzleFlashSelfTest__OneGun_d__21_o *pWVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Weapons_Attachments_Loadout_o l;
		System_Type_o *pSVar6;
		System_Object_array *pSVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Weapons_MuzzleEffects_o *pWVar9;
		System_String_o *pSVar10;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_Predicate_Renderer__o **ppSVar11;
		System_Collections_Generic_List_bool__o *pSVar12;
		UnityEngine_Renderer_o *pUVar13;
		UnityEngine_Color_array *pUVar14;
		Il2CppObject *pIVar15;
		Il2CppObject *pIVar16;
		UnityEngine_Object_o *pUVar17;
		UnityEngine_Shader_o *__this_01;
		System_String_o *pSVar18;
		System_String_o *str2;
		UnityEngine_Texture_o *t;
		Wardraft_Weapons_Attachments_GunSpec_o *__this_02;
		System_Collections_Generic_List_T__o *pSVar19;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar20;
		UnityEngine_GameObject_o *pUVar21;
		UnityEngine_Camera_o *pUVar22;
		UnityEngine_RenderTexture_o *__this_03;
		System_String_array *values;
		System_Collections_Generic_Dictionary_AttachmentId__float__o *pSVar23;
		byte bVar24;
		MethodInfo *pMVar25;
		System_Collections_Generic_List_Renderer__o *pSVar26;
		UnityEngine_Renderer_array *pUVar27;
		UnityEngine_Vector3_StaticFields *pUVar28;
		ulong uVar29;
		System_Boolean_array *pSVar30;
		UnityEngine_Color_o *pUVar31;
		Wardraft_Weapons_GunData_o *pWVar32;
		int iVar33;
		long lVar34;
		float *pfVar35;
		Wardraft_Dev_MuzzleFlashSelfTest_o *__this_04;
		System_Text_StringBuilder_o *pSVar36;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar37;
		int iVar38;
		UnityEngine_Rigidbody_o *__this_05;
		Wardraft_Weapons_GunRecoil_o *pWVar39;
		Wardraft_Weapons_Gun_o *pWVar40;
		UnityEngine_Object_o *pUVar41;
		System_String_o *pSVar42;
		Wardraft_Weapons_Bullet_o *x;
		UnityEngine_Texture2D_o *pUVar43;
		UnityEngine_Component_o *pUVar44;
		System_Predicate_object__o *__this_06;
		uint uVar45;
		ulong uVar46;
		Wardraft_Dev_MuzzleFlashSelfTest___c_o *object;
		UnityEngine_Transform_o *pUVar47;
		float fVar48;
		float fVar49;
		undefined8 uVar50;
		undefined8 uVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		ulong uVar57;
		UnityEngine_Quaternion_o UVar58;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar59;
		UnityEngine_Vector3_o UVar60;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		undefined1 auVar61 [16];
		Wardraft_Weapons_ShotInfo_o WStack_1b0;
		float fStack_170;
		int iStack_16c;
		float fStack_168;
		float fStack_164;
		float fStack_160;
		float fStack_15c;
		float fStack_158;
		undefined4 uStack_154;
		int iStack_150;
		int iStack_14c;
		UnityEngine_Renderer_o *pUStack_148;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		undefined8 uStack_120;
		Wardraft_Dev_MuzzleFlashSelfTest__OneGun_d__21_o **ppWStack_118;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_f0 [4];
		System_String_o *pSStack_e8;
		float fStack_dc;
		undefined8 uStack_d8;
		Wardraft_Dev_MuzzleFlashSelfTest__OneGun_d__21_o *pWStack_d0;
		undefined8 uStack_c8;
		undefined6 uStack_c0;
		undefined2 uStack_ba;
		undefined6 uStack_b8;
		undefined2 uStack_b2;
		undefined6 uStack_b0;
		long lStack_a8;

		auVar61._8_8_ = method;
		auVar61._0_8_ = this;
		lVar2 = tpidr_el0;
		lStack_a8 = *(long *)(lVar2 + 0x28);
		pWStack_d0 = this;
		uVar51 = auVar61._8_8_;
		uVar50 = auVar61._0_8_;
		ppWStack_118 = &pWStack_d0;
		uStack_d8 = 0;
		fStack_dc = 0.0;
		pSStack_e8 = 0x0;
		aWStack_f0[0].code = 0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		uStack_c8 = 0;
		uStack_c0 = 0;
		uStack_ba = 0;
		uStack_b0 = 0;
		uStack_b8 = 0;
		uStack_b2 = 0;
		uStack_120 = 0;
		if (6 < (uint)this.__1__state) {
		LAB_02a7bf84:
			bVar4 = false;
			goto LAB_02a7bf88;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pSVar10 = System_String.Concat("__Muzzle_",this.key);
			pUVar21 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar21,pSVar10);
			pWStack_d0._holder_5__2 = pUVar21;
			func_0x026009b8(&pWStack_d0._holder_5__2,pUVar21);
			UnityEngine_GameObject.SetActive(pWStack_d0._holder_5__2,false);
			pUVar21 = pWStack_d0.prefab;
			pUVar8 = UnityEngine_GameObject.get_transform(pWStack_d0._holder_5__2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar21 =  UnityEngine_Object.Instantiate<object>(pUVar21,pUVar8, Method_UnityEngine_Object_Instantiate<GameObject>__);
			pWStack_d0._go_5__3 = pUVar21;
			func_0x026009b8();
			pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_d0._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					pUVar41 = pSVar7[(int)uVar45];
					pSVar6 = System_Object.GetType(pUVar41);
					lVar34 = (*(pSVar6.klass.vtable)._24_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._24_unknown.method);
					if (lVar34 != 0) {
						pSVar6 = System_Object.GetType(pUVar41);
						pSVar10 =  (*(pSVar6.klass.vtable)._24_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._24_unknown.method);
						bVar4 = System_String.StartsWith(pSVar10,"Wardraft.Network");
						if (bVar4) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar41);
						}
					}
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_d0._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					__this_05 = pSVar7[(int)uVar45];
					UnityEngine_Rigidbody.set_isKinematic(__this_05,true);
					UnityEngine_Rigidbody.set_useGravity(__this_05,false);
					UnityEngine_Rigidbody.set_interpolation(__this_05,0);
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_d0._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					if (pSVar7[(int)uVar45] == null)
					{
						ThrowNullReferenceException();
					}
					UnityEngine_Collider.set_enabled(pSVar7[(int)uVar45],false);
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			UnityEngine_GameObject.SetActive(pWStack_d0._holder_5__2,true);
			pUVar8 = UnityEngine_GameObject.get_transform(pWStack_d0._go_5__3);
			position.z = -260.0;
			position.x = 120.0;
			position.y = 420.0;
			UnityEngine_Transform.SetPositionAndRotation(pUVar8,position,UnityEngine_Quaternion.identityQuaternion);
			pWStack_d0.__2__current = 0x0;
			func_0x026009b8(&pWStack_d0.__2__current,0);
			bVar4 = true;
			pWStack_d0.__1__state = 1;
			goto LAB_02a7bf88;
		case 1:
			this.__1__state = -1;
			if (this._go_5__3 == null) {
				ThrowNullReferenceException(0,uVar51);
			}
			pWVar40 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__3, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			pWStack_d0._gun_5__4 = pWVar40;
			func_0x026009b8();
			pWVar37 =  UnityEngine_GameObject.GetComponent<object>(pWStack_d0._go_5__3,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			pWStack_d0._att_5__5 = pWVar37;
			func_0x026009b8();
			pWVar39 = pWStack_d0._gun_5__4.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar39,null);
			if (bVar4) {
				pWVar39 = pWStack_d0._gun_5__4.recoil;
				UnityEngine_Behaviour.set_enabled(pWVar39,false);
			}
			pWVar9 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWStack_d0._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentInChildren<MuzzleEffects>__);
			pWStack_d0._fx_5__6 = pWVar9;
			func_0x026009b8();
			pWVar9 = pWStack_d0._fx_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar9,null);
			if (bVar4) {
		code_r0x02a7940c:
				pMVar25 = 0x0;
				pSVar10 = System_String.Concat(pWStack_d0.key,": no muzzle flash");
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pMVar25);
				pUVar41 = pWStack_d0._holder_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar41);
				goto LAB_02a7bf84;
			}
			pUVar8 = pWStack_d0._fx_5__6.flash;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar4) goto code_r0x02a7940c;
			pWVar32 = pWStack_d0._gun_5__4.data;
			x = pWVar32.bulletPrefab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				pSVar7 = UnityEngine_Component.GetComponentsInChildren<object>(x,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
				uVar1 = (uint)pSVar7.Length;
				if ((int)uVar1 < 1) goto code_r0x02a7a15c;
				uVar45 = 0;
				iVar38 = 0;
				do {
					if (pSVar7[(int)uVar45] == null)
					{
						ThrowNullReferenceException();
					}
					bVar4 = UnityEngine_Renderer.get_enabled(pSVar7[(int)uVar45]);
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
					iVar38 = iVar38 + (uint)bVar4;
				} while ((int)uVar45 < (int)uVar1);
			}
			else {
		code_r0x02a7a15c:
				iVar38 = 0;
			}
			pSVar10 = pWStack_d0.key;
			SStack_140._list = CONCAT44(SStack_140._list._4_4_,iVar38);
			pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_140);
			pSVar10 = System_String.Format("{0}: the bullet prefab still draws {1} renderer(s) (the white ball)",pSVar10,pIVar15);
			__this_04.checks = __this_04.checks + 1;
			if (iVar38 != 0) {
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pIVar15);
			}
			pUVar8 = pWStack_d0._fx_5__6.flash;
			pUVar41 =  UnityEngine_Component.GetComponent<object>(pUVar8, Method_UnityEngine_Component_GetComponent<Renderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar41,null);
			if (bVar4) {
				pUVar41 =  UnityEngine_Renderer.get_sharedMaterial(pUVar41);
			}
			else {
				pUVar41 = 0x0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar41,null);
			if (bVar4) {
				pUVar17 =  UnityEngine_Material.get_shader(pUVar41);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar17,null);
				if (!bVar4) goto code_r0x02a7a880;
				__this_01 = UnityEngine_Material.get_shader(pUVar41);
				bVar4 = UnityEngine_Shader.get_isSupported(__this_01);
				if (!bVar4) goto code_r0x02a7a880;
				pUVar17 =  UnityEngine_Material.get_shader(pUVar41);
				pSVar10 = UnityEngine_Object.get_name(pUVar17);
				bVar4 = System_String.Contains(pSVar10,"Additive");
			}
			else {
		code_r0x02a7a880:
				bVar4 = false;
			}
			pSVar10 = pWStack_d0.key;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar41,null);
			pSVar42 = ": flash material ";
			pSVar18 = "none";
			if (bVar5) {
				pSVar18 = UnityEngine_Object.get_name(pUVar41);
				pUVar17 =  UnityEngine_Material.get_shader(pUVar41);
				str2 = UnityEngine_Object.get_name(pUVar17);
				pSVar18 = System_String.Concat(pSVar18,"/",str2);
			}
			pSVar10 = System_String.Concat(pSVar10,pSVar42,pSVar18," (want a supported additive particle shader)");
			__this_04.checks = __this_04.checks + 1;
			if (bVar4 == false) {
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pSVar18);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar25 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(pUVar41,null);
			if (bVar4) {
				t = UnityEngine_Material.get_mainTexture(pUVar41);
				if ((t != null) && (t.klass == UnityEngine_Texture2D_TypeInfo)) {
					if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Dev_MuzzleFlashSelfTest.WarmTexture(t,&pSStack_e8,pMVar25);
					pSVar10 = pSStack_e8;
					pSVar42 = System_String.Concat(pWStack_d0.key,": flash texture not orange-yellow (",pSStack_e8,")");
					__this_04.checks = __this_04.checks + 1;
					if (!bVar4) {
						Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar42,pSVar10);
					}
				}
			}
			pWVar32 = pWStack_d0._gun_5__4.data;
			pSVar10 = UnityEngine_Object.get_name(pWVar32);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar10);
			pSVar19 =  func_0x02600c80(System_Collections_Generic_List<AttachmentId>_TypeInfo);
			System_Collections_Generic_List<ByteEnum>.ctor(pSVar19, Method_System_Collections_Generic_List<AttachmentId>__ctor__);
			pMVar25 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
			pSVar7 = pSVar19._items;
			pSVar19._version = pSVar19._version + 1;
			uVar1 = pSVar19._size;
			if (uVar1 < (uint)pSVar7.Length) {
				pSVar19._size = uVar1 + 1;
				*(undefined1 *)((long)pSVar7.m_Items + (long)(int)uVar1) = 0;
			}
			else {
				System_Collections_Generic_List<ByteEnum>.AddWithResize(pSVar19,0, *(MethodInfo_34BFE28 **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
			}
			pWStack_d0._devices_5__7 = pSVar19;
			func_0x026009b8(&pWStack_d0._devices_5__7,pSVar19);
			if (__this_02 != null) {
				pWVar20 = Wardraft_Weapons_Attachments_GunSpec.Options(__this_02,1);
				if (0 < (int)pWVar20.Length) {
					uVar46 = 0;
					uVar29 = pWVar20.Length & 0xffffffff;
					do {
						pMVar25 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
						bVar24 = pWVar20[uVar46];
						if (bVar24 != 0) {
							pSVar19 = pWStack_d0._devices_5__7;
							pSVar7 = pSVar19._items;
							pSVar19._version = pSVar19._version + 1;
							uVar1 = pSVar19._size;
							if (uVar1 < (uint)pSVar7.Length) {
								pSVar19._size = uVar1 + 1;
								*(byte *)((long)pSVar7.m_Items + (long)(int)uVar1) = bVar24;
							}
							else {
								System_Collections_Generic_List<ByteEnum>.AddWithResize(pSVar19,bVar24, *(MethodInfo_34BFE28 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar1 = (uint)pWVar20.Length;
						uVar29 = (ulong)uVar1;
						uVar46 = uVar46 + 1;
					} while ((long)uVar46 < (long)(int)uVar1);
				}
			}
			pUVar21 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar21,"__MuzzleCam");
			pWStack_d0._camGo_5__8 = pUVar21;
			func_0x026009b8(&pWStack_d0._camGo_5__8,pUVar21);
			pUVar22 =  UnityEngine_GameObject.AddComponent<object>(pWStack_d0._camGo_5__8, Method_UnityEngine_GameObject_AddComponent<Camera>__);
			pWStack_d0._cam_5__9 = pUVar22;
			func_0x026009b8();
			UnityEngine_Behaviour.set_enabled(pWStack_d0._cam_5__9,false);
			UnityEngine_Camera.set_clearFlags(pWStack_d0._cam_5__9,2);
			UnityEngine_Camera.set_backgroundColor(pWStack_d0._cam_5__9,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
			UnityEngine_Camera.set_nearClipPlane(pWStack_d0._cam_5__9,0.01);
			UnityEngine_Camera.set_farClipPlane(pWStack_d0._cam_5__9,5.0);
			UnityEngine_Camera.set_fieldOfView(pWStack_d0._cam_5__9,30.0);
			UnityEngine_Camera.set_allowMSAA(pWStack_d0._cam_5__9,false);
			UnityEngine_Camera.set_allowHDR(pWStack_d0._cam_5__9,false);
			UnityEngine_Camera.set_cullingMask(pWStack_d0._cam_5__9,-1);
			__this_03 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
			UnityEngine_RenderTexture.ctor(__this_03,0x80,0x80,0x10);
			pWStack_d0._rt_5__10 = __this_03;
			func_0x026009b8(&pWStack_d0._rt_5__10,__this_03);
			pUVar43 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(pUVar43,0x80,0x80,3,false);
			pWStack_d0._tex_5__11 = pUVar43;
			func_0x026009b8(&pWStack_d0._tex_5__11,pUVar43);
			UnityEngine_Camera.set_targetTexture(pWStack_d0._cam_5__9,pWStack_d0._rt_5__10);
			pSVar23 =  func_0x02600c80(System_Collections_Generic_Dictionary<AttachmentId,_float>_TypeInfo);
			FUN_041fe828(pSVar23,Method_System_Collections_Generic_Dictionary<AttachmentId,_float>__ctor__);
			pWStack_d0._energy_5__12 = pSVar23;
			func_0x026009b8(&pWStack_d0._energy_5__12,pSVar23);
			pSVar26 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar26, Method_System_Collections_Generic_List<Renderer>__ctor__);
			pWStack_d0._gunRenderers_5__13 = pSVar26;
			func_0x026009b8(&pWStack_d0._gunRenderers_5__13,pSVar26);
			pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_d0._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					pUVar44 = pSVar7[(int)uVar45];
					pUVar8 = UnityEngine_Component.get_transform(pUVar44);
					pUVar47 = pWStack_d0._fx_5__6.flash;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar8,pUVar47);
					if (bVar4) {
						pUVar8 = UnityEngine_Component.get_transform(pUVar44);
						bVar4 = UnityEngine_Transform.IsChildOf(pUVar8,pWStack_d0._fx_5__6.flash);
						pMVar25 = Method_System_Collections_Generic_List<Renderer>_Add__;
						if (!bVar4) {
							pSVar26 = pWStack_d0._gunRenderers_5__13;
							pUVar27 = pSVar26._items;
							pSVar26._version = pSVar26._version + 1;
							uVar1 = pSVar26._size;
							if (uVar1 < (uint)pUVar27.Length) {
								pSVar26._size = uVar1 + 1;
								pUVar27[(int)uVar1] = pUVar44;
								func_0x026009b8(pUVar27.m_Items + (int)uVar1,pUVar44);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar26, pUVar44, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			FUN_035c0900(&fStack_158,pWStack_d0._devices_5__7, Method_System_Collections_Generic_List<AttachmentId>_GetEnumerator__);
			SStack_140._list = CONCAT44(uStack_154,fStack_158);
			SStack_140._index = iStack_150;
			SStack_140._version = iStack_14c;
			SStack_140._current = pUStack_148;
			*(UnityEngine_Renderer_o **)&(pWStack_d0.__7__wrap13)._current = pUStack_148;
			(pWStack_d0.__7__wrap13)._index = iStack_150;
			(pWStack_d0.__7__wrap13)._version = iStack_14c;
			(pWStack_d0.__7__wrap13)._list = SStack_140._list;
			func_0x026009b8(&pWStack_d0.__7__wrap13,0);
			pWStack_d0.__1__state = -3;
			goto code_r0x02a7b318;
		case 2:
			pSVar26 = this._gunRenderers_5__13;
			this.__1__state = -3;
			if (pSVar26 == null) {
				ThrowNullReferenceException(uVar50,uVar51);
			}
			iVar38 = pSVar26._size;
			pSVar26._size = 0;
			pSVar26._version = pSVar26._version + 1;
			if (0 < iVar38) {
				System_Array.Clear(pSVar26._items,0,iVar38);
				this = pWStack_d0;
			}
			pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					pUVar44 = pSVar7[(int)uVar45];
					pUVar8 = UnityEngine_Component.get_transform(pUVar44);
					pUVar47 = pWStack_d0._fx_5__6.flash;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar8,pUVar47);
					if (bVar4) {
						pUVar8 = UnityEngine_Component.get_transform(pUVar44);
						bVar4 = UnityEngine_Transform.IsChildOf(pUVar8,pWStack_d0._fx_5__6.flash);
						pMVar25 = Method_System_Collections_Generic_List<Renderer>_Add__;
						if (!bVar4) {
							pSVar26 = pWStack_d0._gunRenderers_5__13;
							pUVar27 = pSVar26._items;
							pSVar26._version = pSVar26._version + 1;
							uVar1 = pSVar26._size;
							if (uVar1 < (uint)pUVar27.Length) {
								pSVar26._size = uVar1 + 1;
								pUVar27[(int)uVar1] = pUVar44;
								func_0x026009b8(pUVar27.m_Items + (int)uVar1,pUVar44);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar26, pUVar44, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			UVar59 = Wardraft_Weapons_Gun.get_BoreTip(pWStack_d0._gun_5__4);
			pUVar8 = Wardraft_Weapons_Gun.get_BoreTipTransform(pWStack_d0._gun_5__4);
			UVar60 = UnityEngine_Transform.get_forward(pUVar8);
			fVar53 = UVar60.z;
			fVar52 = UVar60.y;
			fVar49 = UVar60.x;
			pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar54 = (pUVar28.upVector).x;
			fVar55 = (pUVar28.upVector).y;
			fVar56 = (pUVar28.upVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar48 = fVar52 * fVar56 - fVar53 * fVar55;
			fVar56 = fVar53 * fVar54 - fVar49 * fVar56;
			fVar54 = fVar49 * fVar55 - fVar52 * fVar54;
			fVar55 = SQRT(fVar54 * fVar54 + fVar48 * fVar48 + fVar56 * fVar56);
			if (fVar55 <= 1e-05) {
				pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar48 = (pUVar28.zeroVector).x;
				fVar56 = (pUVar28.zeroVector).y;
				fVar54 = (pUVar28.zeroVector).z;
			}
			else {
				fVar48 = fVar48 / fVar55;
				fVar56 = fVar56 / fVar55;
				fVar54 = fVar54 / fVar55;
			}
			pUVar8 = UnityEngine_Component.get_transform(pWStack_d0._cam_5__9);
			pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar49 = UVar59.x + fVar49 * 0.08;
			fVar52 = UVar59.y + fVar52 * 0.08;
			fVar53 = UVar59.z + fVar53 * 0.08;
			fVar48 = fVar49 + fVar48 * 0.6 + (pUVar28.upVector).x * 0.15;
			fVar55 = fVar52 + fVar56 * 0.6 + (pUVar28.upVector).y * 0.15;
			fVar54 = fVar53 + fVar54 * 0.6 + (pUVar28.upVector).z * 0.15;
			UVar59.x = fVar49 - fVar48;
			UVar59.y = fVar52 - fVar55;
			UVar59.z = fVar53 - fVar54;
			UVar58 = UnityEngine_Quaternion.LookRotation(UVar59);
			position_01.y = fVar55;
			position_01.x = fVar48;
			position_01.z = fVar54;
			UnityEngine_Transform.SetPositionAndRotation(pUVar8,position_01,UVar58);
			FUN_0545e740(0x45e,0);
			Wardraft_Weapons_MuzzleEffects.Play(pWStack_d0._fx_5__6,pWStack_d0._gun_5__4.data);
			bVar4 = Wardraft_Weapons_MuzzleEffects.get_FlashShowing(pWStack_d0._fx_5__6);
			pSVar12 =  func_0x02600c80(System_Collections_Generic_List<bool>_TypeInfo);
			System_Collections_Generic_List<bool>.ctor(pSVar12,Method_System_Collections_Generic_List<bool>__ctor__);
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_140, pWStack_d0._gunRenderers_5__13,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
			SStack_110._index = SStack_140._index;
			SStack_110._version = SStack_140._version;
			SStack_110._list = SStack_140._list;
			SStack_110._current = SStack_140._current;
			while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar15 = SStack_110._current, bVar5) {
				bVar5 = UnityEngine_Renderer.get_enabled(SStack_110._current);
				pMVar25 = Method_System_Collections_Generic_List<bool>_Add__;
				pSVar30 = pSVar12._items;
				pSVar12._version = pSVar12._version + 1;
				uVar1 = pSVar12._size;
				if (uVar1 < (uint)pSVar30.Length) {
					pSVar12._size = uVar1 + 1;
					pSVar30[(int)uVar1] = bVar5;
				}
				else {
					System_Collections_Generic_List<bool>.AddWithResize(pSVar12,bVar5, *(MethodInfo_34B802C **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
				}
				UnityEngine_Renderer.set_enabled(pIVar15,false);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
			UnityEngine_Camera.Render(pWStack_d0._cam_5__9);
			pSVar26 = pWStack_d0._gunRenderers_5__13;
			if (pSVar26 == null) {
		code_r0x02a7b6b0:
				ThrowNullReferenceException();
			}
			if (0 < pSVar26._size) {
				iVar38 = 0;
				do {
					pUVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar26,iVar38,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
					bVar5 = System_Collections_Generic_List<bool>.get_Item(pSVar12,iVar38,  Method_System_Collections_Generic_List<bool>_get_Item__);
					UnityEngine_Renderer.set_enabled(pUVar13,bVar5);
					pSVar26 = pWStack_d0._gunRenderers_5__13;
					if (pSVar26 == null) goto code_r0x02a7b6b0;
					iVar38 = iVar38 + 1;
				} while (iVar38 < pSVar26._size);
			}
			UnityEngine_RenderTexture.set_active(pWStack_d0._rt_5__10);
			UnityEngine_Texture2D.ReadPixels(pWStack_d0._tex_5__11,(UnityEngine_Rect_o)(ZEXT816(0x4300000043000000) << 0x40),0,0);
			UnityEngine_Texture2D.Apply(pWStack_d0._tex_5__11);
			UnityEngine_RenderTexture.set_active(null);
			pUVar14 = UnityEngine_Texture2D.GetPixels(pWStack_d0._tex_5__11);
			iVar38 = 0;
			uVar50 = 0xffffffffffffffff;
			uVar51 = 0x8000000080;
			uVar46 = pUVar14.Length & 0xffffffff;
			fVar49 = 0.0;
			iVar33 = (int)pUVar14.Length;
			if (uVar46 == 0) {
				fVar54 = 0.0;
				fVar53 = 0.0;
				fVar52 = 0.0;
			}
			else {
				fVar54 = 0.0;
				fVar53 = 0.0;
				fVar52 = 0.0;
				if (0 < iVar33) {
					iVar38 = 0;
					uVar29 = 0;
					pfVar35 = &pUVar14[0].b;
					uVar50 = 0xffffffffffffffff;
					uVar51 = 0x8000000080;
					fVar52 = 0.0;
					fVar53 = 0.0;
					fVar54 = 0.0;
					fVar49 = 0.0;
					do {
						fVar56 = ((pfVar35 + -2)).r;
						fVar48 = pfVar35[-1];
						fVar55 = *pfVar35;
						if (0.06 < fVar56) {
							uVar57 = CONCAT44((uint)uVar29 >> 7,(uint)uVar29) & 0xffffffff0000007f;
							uVar51 = NEON_smin(uVar51,uVar57,4);
							uVar50 = NEON_smax(uVar50,uVar57,4);
						}
						fVar52 = fVar52 + fVar55;
						uVar29 = uVar29 + 1;
						fVar54 = fVar54 + fVar56;
						fVar53 = fVar53 + fVar48;
						iVar38 = iVar38 + (uint)((0.92 < fVar56 && 0.92 < fVar48) && 0.85 < fVar55);
						fVar49 = fVar49 + (fVar56 + fVar48 + fVar55) / 3.0;
						pfVar35 = pfVar35 + 4;
					} while (uVar46 != uVar29);
				}
			}
			if (iVar33 < 1) {
		code_r0x02a7a288:
				iVar33 = 0;
			}
			else {
				fVar55 = 0.0;
				pUVar31 = pUVar14.m_Items;
				uVar29 = uVar46;
				do {
					if (fVar55 <= pUVar31.r) {
						fVar55 = pUVar31.r;
					}
					uVar29 = uVar29 - 1;
					pUVar31 = pUVar31 + 1;
				} while (uVar29 != 0);
				if (iVar33 < 1) goto code_r0x02a7a288;
				iVar33 = 0;
				pUVar31 = pUVar14.m_Items;
				do {
					uVar46 = uVar46 - 1;
					iVar33 = iVar33 + (uint)(fVar55 * 0.5 <= pUVar31.r);
					pUVar31 = pUVar31 + 1;
				} while (uVar46 != 0);
			}
			fVar55 = 1.0;
			if ((int)uVar51 <= (int)uVar50) {
				fVar55 = (float)((((int)uVar50 - (int)uVar51) + 1) * (((int)((ulong)uVar50 >> 0x20) - (int)((ulong)uVar51 >> 0x20)) + 1));
			}
			FUN_041ff11c(fVar49,pWStack_d0._energy_5__12,pWStack_d0._dev_5__15, Method_System_Collections_Generic_Dictionary<AttachmentId,_float>_set_Item__);
			pWVar3 = pWStack_d0;
			pSVar10 = "Bare";
			if (pWStack_d0._dev_5__15 != 0) {
				SStack_140._current = CONCAT71(SStack_140._current._1_7_,pWStack_d0._dev_5__15);
				SStack_140._list =  Wardraft_Weapons_Attachments_AttachmentId_TypeInfo;
				SStack_140._index = -1;
				SStack_140._version = -1;
				pSVar10 = System_Enum.ToString(&SStack_140);
			}
			pWVar3._dname_5__16 = pSVar10;
			func_0x026009b8(&pWVar3._dname_5__16);
			pSVar36 = __this_04.report;
			pSVar7 = func_0x02600adc(object___TypeInfo,10);
			pSVar10 = pWStack_d0.key;
			pSVar7[0] = pSVar10;
			func_0x026009b8(pSVar7.m_Items,pSVar10);
			pSVar10 = pWStack_d0._dname_5__16;
			pSVar7[1] = pSVar10;
			func_0x026009b8(pSVar7.m_Items + 1,pSVar10);
			pWVar32 = pWStack_d0._gun_5__4.data;
			SStack_140._list =  CONCAT44(SStack_140._list._4_4_,(pWVar32.muzzleFlashSize).x);
			pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_140);
			pSVar7[2] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 2,pIVar15);
			pWVar32 = pWStack_d0._gun_5__4.data;
			fStack_158 = (pWVar32.muzzleFlashSize).y;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_158);
			pSVar7[3] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 3,pIVar15);
			fStack_15c = fVar49;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_15c);
			pSVar7[4] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 4,pIVar15);
			fStack_160 = fVar54;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_160);
			pSVar7[5] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 5,pIVar15);
			fStack_164 = fVar53;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_164);
			pSVar7[6] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 6,pIVar15);
			fStack_168 = fVar52;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_168);
			pSVar7[7] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 7,pIVar15);
			iStack_16c = iVar38;
			pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_16c);
			pSVar7[8] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 8,pIVar15);
			fVar55 = (float)iVar33 / fVar55;
			fStack_170 = fVar55;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_170);
			pSVar7[9] = pIVar15;
			func_0x026009b8(pSVar7.m_Items + 9,pIVar15);
			pSVar10 = System_String.Format("    {0} {1}: flash size {2:F3}-{3:F3}, rendered energy {4:F1}, rgb sums {5:F0}/{6:F0}/{7:F0}, white px {8}, box filled {9:P0}",pSVar7);
			System_Text_StringBuilder.AppendLine(pSVar36,pSVar10);
			pSVar42 = pWStack_d0._dname_5__16;
			pSVar10 = System_String.Concat(pWStack_d0.key," ",pSVar42,": flash not shown after Play");
			__this_04.checks = __this_04.checks + 1;
			if (!bVar4) {
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pSVar42);
			}
			if (pWStack_d0._dev_5__15 != 4) {
				pSVar10 = pWStack_d0.key;
				pSVar42 = pWStack_d0._dname_5__16;
				SStack_140._list = CONCAT44(SStack_140._list._4_4_,fVar55);
				pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_140);
				pSVar10 = System_String.Format("{0} {1}: the flash fills its quads ({2:P0} of its box at half its peak or brighter: hard-edged rectangles)",pSVar10,pSVar42, pIVar15);
				__this_04.checks = __this_04.checks + 1;
				if (0.45 <= fVar55) {
					Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pSVar42);
				}
			}
			pSVar10 = pWStack_d0.key;
			pSVar42 = pWStack_d0._dname_5__16;
			SStack_140._list = CONCAT44(SStack_140._list._4_4_,iVar38);
			pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_140);
			pSVar10 = System_String.Format("{0} {1}: {2} white pixels in the flash render",pSVar10,pSVar42, pIVar15);
			__this_04.checks = __this_04.checks + 1;
			if (iVar38 != 0) {
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pSVar42);
			}
			if (pWStack_d0._dev_5__15 != 4) {
				bVar4 = false;
				if ((3.0 < fVar49) && (fVar53 < fVar54)) {
					if (fVar53 <= fVar52) {
						bVar4 = false;
					}
					else {
						bVar4 = fVar52 < fVar54 * 0.6;
					}
				}
				pSVar7 = func_0x02600adc(object___TypeInfo,6);
				pSVar10 = pWStack_d0.key;
				if ((pSVar10 != null) && (lVar34 = func_0x02600b70(pSVar10,(((pSVar7.obj).klass)._1).element_class), lVar34 == 0))
				{
					uVar50 = func_0x02600cac();
					FUN_02600b5c(uVar50,0);
				}
				pSVar7[0] = pSVar10;
				func_0x026009b8(pSVar7.m_Items,pSVar10);
				pSVar10 = pWStack_d0._dname_5__16;
				if ((pSVar10 != null) && (lVar34 = func_0x02600b70(pSVar10,(((pSVar7.obj).klass)._1).element_class), lVar34 == 0))
				{
					uVar50 = func_0x02600cac();
					FUN_02600b5c(uVar50,0);
				}
				pSVar7[1] = pSVar10;
				func_0x026009b8(pSVar7.m_Items + 1,pSVar10);
				SStack_140._list = CONCAT44(SStack_140._list._4_4_,fVar49);
				pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_140);
				if ((pIVar15 != null) && (lVar34 = func_0x02600b70(pIVar15,(((pSVar7.obj).klass)._1).element_class), lVar34 == 0))
				{
					uVar50 = func_0x02600cac();
					FUN_02600b5c(uVar50,0);
				}
				pSVar7[2] = pIVar15;
				func_0x026009b8(pSVar7.m_Items + 2,pIVar15);
				fStack_158 = fVar54;
				pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_158);
				if ((pIVar15 != null) && (lVar34 = func_0x02600b70(pIVar15,(((pSVar7.obj).klass)._1).element_class), lVar34 == 0))
				{
					uVar50 = func_0x02600cac();
					FUN_02600b5c(uVar50,0);
				}
				pSVar7[3] = pIVar15;
				func_0x026009b8(pSVar7.m_Items + 3,pIVar15);
				fStack_15c = fVar53;
				pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_15c);
				if ((pIVar15 != null) && (lVar34 = func_0x02600b70(pIVar15,(((pSVar7.obj).klass)._1).element_class), lVar34 == 0))
				{
					uVar50 = func_0x02600cac();
					FUN_02600b5c(uVar50,0);
				}
				pSVar7[4] = pIVar15;
				func_0x026009b8(pSVar7.m_Items + 4,pIVar15);
				fStack_160 = fVar52;
				pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_160);
				if ((pIVar15 != null) && (lVar34 = func_0x02600b70(pIVar15,(((pSVar7.obj).klass)._1).element_class), lVar34 == 0))
				{
					uVar50 = func_0x02600cac();
					FUN_02600b5c(uVar50,0);
				}
				pSVar7[5] = pIVar15;
				func_0x026009b8(pSVar7.m_Items + 5,pIVar15);
				pSVar42 = 0x0;
				pSVar10 = System_String.Format("{0} {1}: flash not a visible orange-yellow (energy {2:F1}, r/g/b {3:F0}/{4:F0}/{5:F0})",pSVar7);
				__this_04.checks = __this_04.checks + 1;
				if (!bVar4) {
					Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pSVar42);
				}
			}
			pUVar43 = pWStack_d0._tex_5__11;
			values = func_0x02600adc(string___TypeInfo,5);
			values[0] = "muzzle_";
			func_0x026009b8();
			values[1] = pWStack_d0.key;
			func_0x026009b8();
			values[2] = "_";
			func_0x026009b8();
			values[3] = pWStack_d0._dname_5__16;
			func_0x026009b8();
			values[4] = ".png";
			func_0x026009b8();
			pSVar10 = System_String.Concat(values);
			if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_MuzzleFlashSelfTest.SavePng(pUVar43,pSVar10,pSVar42);
			fVar49 = UnityEngine_Time.get_realtimeSinceStartup();
			pWStack_d0._until_5__17 = fVar49 + 0.15;
			goto code_r0x02a7b274;
		case 3:
			this.__1__state = -3;
		code_r0x02a7b274:
			fVar49 = UnityEngine_Time.get_realtimeSinceStartup();
			if (pWStack_d0._until_5__17 <= fVar49) {
				bVar4 = Wardraft_Weapons_MuzzleEffects.get_FlashShowing(pWStack_d0._fx_5__6);
				pSVar42 = pWStack_d0._dname_5__16;
				pSVar10 = System_String.Concat(pWStack_d0.key," ",pSVar42,": the flash stays on (should be a few frames)");
				__this_04.checks = __this_04.checks + 1;
				if (bVar4) {
					Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pSVar42);
				}
				pWStack_d0._dname_5__16 = 0x0;
				func_0x026009b8(&pWStack_d0._dname_5__16,0);
		code_r0x02a7b318:
				auVar61 = FUN_04451504(&pWStack_d0.__7__wrap13, Method_System_Collections_Generic_List_Enumerator<AttachmentId>_MoveNext__);
				if ((auVar61._0_8_ & 1) == 0) {
					Wardraft_Dev_MuzzleFlashSelfTest_<OneGun>d__21.<>m__Finally1(pWStack_d0,auVar61._8_8_);
					pSVar23 = pWStack_d0._energy_5__12;
					(pWStack_d0.__7__wrap13)._list = 0x0;
					(pWStack_d0.__7__wrap13)._index = 0;
					(pWStack_d0.__7__wrap13)._version = 0;
					*(undefined8 *)&(pWStack_d0.__7__wrap13)._current = 0;
					fVar49 = (float)FUN_041ff094(pSVar23,0, Method_System_Collections_Generic_Dictionary<AttachmentId,_float>_get_Item__);
					uVar46 = FUN_04200ab8(pWStack_d0._energy_5__12,0xe,(long)&uStack_d8 + 4, Method_System_Collections_Generic_Dictionary<AttachmentId,_float>_TryGetValue__);
					if ((uVar46 & 1) != 0) {
						fVar52 = uStack_d8._4_4_;
						pSVar10 = pWStack_d0.key;
						SStack_140._list =  CONCAT44(SStack_140._list._4_4_,uStack_d8._4_4_);
						pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_140);
						fStack_158 = fVar49;
						pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_158);
						pSVar10 = System_String.Format("{0}: compensator flash ({1:F1}) not bigger than bare ({2:F1})",pSVar10,pIVar15,pIVar16);
						__this_04.checks = __this_04.checks + 1;
						if (fVar52 <= fVar49 * 1.15) {
							Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pIVar15);
						}
					}
					uVar46 = FUN_04200ab8(pWStack_d0._energy_5__12,0xd,&uStack_d8, Method_System_Collections_Generic_Dictionary<AttachmentId,_float>_TryGetValue__);
					if ((uVar46 & 1) != 0) {
						fVar52 = (float)uStack_d8;
						pSVar10 = pWStack_d0.key;
						SStack_140._list =  CONCAT44(SStack_140._list._4_4_,(float)uStack_d8);
						pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_140);
						fStack_158 = fVar49;
						pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_158);
						pSVar10 = System_String.Format("{0}: flash hider flash ({1:F1}) not smaller than bare ({2:F1})",pSVar10,pIVar15,pIVar16);
						__this_04.checks = __this_04.checks + 1;
						if (fVar49 * 0.8 <= fVar52) {
							Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pIVar15);
						}
					}
					uVar46 = FUN_04200ab8(pWStack_d0._energy_5__12,4,&fStack_dc, Method_System_Collections_Generic_Dictionary<AttachmentId,_float>_TryGetValue__);
					fVar52 = fStack_dc;
					if ((uVar46 & 1) != 0) {
						pSVar10 = pWStack_d0.key;
						SStack_140._list = CONCAT44(SStack_140._list._4_4_,fStack_dc);
						pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_140);
						fStack_158 = fVar49;
						pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_158);
						pSVar10 = System_String.Format("{0}: suppressor flash ({1:F1}) not almost none (bare {2:F1})",pSVar10,pIVar15,pIVar16);
						__this_04.checks = __this_04.checks + 1;
						if (fVar49 * 0.25 < fVar52) {
							Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pIVar15);
						}
					}
					pWVar37 = pWStack_d0._att_5__5;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar37,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code);
					pWStack_d0.__2__current = 0x0;
					func_0x026009b8(&pWStack_d0.__2__current,0);
					iVar38 = 4;
				}
				else {
					bVar24 = (pWStack_d0.__7__wrap13)._current;
					pWStack_d0._dev_5__15 = bVar24;
					pWVar37 = pWStack_d0._att_5__5;
					uVar1 = (Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished;
					if (bVar24 == 0) {
						if (uVar1 == 0) {
							func_0x02600b6c();
						}
						l.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
					}
					else {
						if (uVar1 == 0) {
							func_0x02600b6c();
							bVar24 = pWStack_d0._dev_5__15;
						}
						aWStack_f0[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
						l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_f0,1,bVar24);
					}
					Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar37,l);
					pWStack_d0.__2__current = 0x0;
					func_0x026009b8(&pWStack_d0.__2__current,0);
					iVar38 = 2;
				}
			}
			else {
				pWStack_d0.__2__current = 0x0;
				func_0x026009b8(&pWStack_d0.__2__current,0);
				iVar38 = 3;
			}
			break;
		case 4:
			pSVar26 = this._gunRenderers_5__13;
			this.__1__state = -1;
			if (pSVar26 == null) {
				ThrowNullReferenceException(uVar50,uVar51);
			}
			iVar38 = pSVar26._size;
			pSVar26._size = 0;
			pSVar26._version = pSVar26._version + 1;
			if (0 < iVar38) {
				System_Array.Clear(pSVar26._items,0,iVar38);
				this = pWStack_d0;
			}
			pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar45 = 0;
				do {
					pUVar44 = pSVar7[(int)uVar45];
					pUVar8 = UnityEngine_Component.get_transform(pUVar44);
					pUVar47 = pWStack_d0._fx_5__6.flash;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar8,pUVar47);
					if (bVar4) {
						pUVar8 = UnityEngine_Component.get_transform(pUVar44);
						bVar4 = UnityEngine_Transform.IsChildOf(pUVar8,pWStack_d0._fx_5__6.flash);
						pMVar25 = Method_System_Collections_Generic_List<Renderer>_Add__;
						if (!bVar4) {
							pSVar26 = pWStack_d0._gunRenderers_5__13;
							pUVar27 = pSVar26._items;
							pSVar26._version = pSVar26._version + 1;
							uVar1 = pSVar26._size;
							if (uVar1 < (uint)pUVar27.Length) {
								pSVar26._size = uVar1 + 1;
								pUVar27[(int)uVar1] = pUVar44;
								func_0x026009b8(pUVar27.m_Items + (int)uVar1,pUVar44);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar26, pUVar44, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar1 = (uint)pSVar7.Length;
					uVar45 = uVar45 + 1;
				} while ((int)uVar45 < (int)uVar1);
			}
			UVar59 = Wardraft_Weapons_Gun.get_BoreTip(pWStack_d0._gun_5__4);
			pUVar8 = Wardraft_Weapons_Gun.get_BoreTipTransform(pWStack_d0._gun_5__4);
			UVar60 = UnityEngine_Transform.get_forward(pUVar8);
			fVar53 = UVar60.z;
			fVar52 = UVar60.y;
			fVar49 = UVar60.x;
			pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar54 = (pUVar28.upVector).x;
			fVar55 = (pUVar28.upVector).y;
			fVar56 = (pUVar28.upVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar48 = fVar52 * fVar56 - fVar53 * fVar55;
			fVar56 = fVar53 * fVar54 - fVar49 * fVar56;
			fVar54 = fVar49 * fVar55 - fVar52 * fVar54;
			fVar55 = SQRT(fVar54 * fVar54 + fVar48 * fVar48 + fVar56 * fVar56);
			if (fVar55 <= 1e-05) {
				pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar48 = (pUVar28.zeroVector).x;
				fVar56 = (pUVar28.zeroVector).y;
				fVar54 = (pUVar28.zeroVector).z;
			}
			else {
				fVar48 = fVar48 / fVar55;
				fVar56 = fVar56 / fVar55;
				fVar54 = fVar54 / fVar55;
			}
			pUVar8 = UnityEngine_Component.get_transform(pWStack_d0._cam_5__9);
			UVar60.x = fVar49 * 0.2 - fVar48;
			UVar60.y = fVar52 * 0.2 - fVar56;
			UVar60.z = fVar53 * 0.2 - fVar54;
			UVar58 = UnityEngine_Quaternion.LookRotation(UVar60);
			position_00.x = UVar59.x + fVar49 * 0.3 + fVar48 * 0.5;
			position_00.y = UVar59.y + fVar52 * 0.3 + fVar56 * 0.5;
			position_00.z = UVar59.z + fVar53 * 0.3 + fVar54 * 0.5;
			UnityEngine_Transform.SetPositionAndRotation(pUVar8,position_00,UVar58);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(__this_00,pSVar7, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
			Wardraft_Weapons_Gun.FireTestAimShot(pWStack_d0._gun_5__4,7,1);
			pSVar7 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			if ((int)pSVar7.Length < 1) {
				fVar49 = 0.0;
			}
			else {
				fVar49 = 0.0;
				uVar46 = 0;
				uVar29 = pSVar7.Length & 0xffffffff;
				do {
					bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_00,pSVar7[uVar46],  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
					uVar1 = (uint)pSVar7.Length;
					uVar29 = (ulong)uVar1;
					uVar46 = uVar46 + 1;
					fVar49 = (float)((int)fVar49 + (~(uint)bVar4 & 1));
				} while ((long)uVar46 < (long)(int)uVar1);
			}
			pSVar26 = pWStack_d0._gunRenderers_5__13;
			if ((Wardraft_Dev_MuzzleFlashSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_<>c_TypeInfo);
			}
			__this_06 =  Wardraft_Dev_MuzzleFlashSelfTest_<>c.__9__21_0;
			if (__this_06 == null) {
				if ((Wardraft_Dev_MuzzleFlashSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_<>c_TypeInfo);
				}
				object = Wardraft_Dev_MuzzleFlashSelfTest_<>c.__9;
				__this_06 = func_0x02600c80(System_Predicate<Renderer>_TypeInfo);
				System_Predicate<object>.ctor(__this_06,object, (longlong)Method_Wardraft_Dev_MuzzleFlashSelfTest_<>c_<OneGun>b__21_0__, 0x0);
				ppSVar11 = &Wardraft_Dev_MuzzleFlashSelfTest_<>c.__9__21_0;
				*ppSVar11 = __this_06;
				func_0x026009b8(ppSVar11,__this_06);
			}
			System_Collections_Generic_List<object>.RemoveAll(pSVar26, __this_06, Method_System_Collections_Generic_List<Renderer>_RemoveAll__);
			pSVar12 =  func_0x02600c80(System_Collections_Generic_List<bool>_TypeInfo);
			System_Collections_Generic_List<bool>.ctor(pSVar12,Method_System_Collections_Generic_List<bool>__ctor__);
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_140, pWStack_d0._gunRenderers_5__13,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
			SStack_110._index = SStack_140._index;
			SStack_110._version = SStack_140._version;
			SStack_110._list = SStack_140._list;
			SStack_110._current = SStack_140._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar15 = SStack_110._current, bVar4) {
				bVar4 = UnityEngine_Renderer.get_enabled(SStack_110._current);
				pMVar25 = Method_System_Collections_Generic_List<bool>_Add__;
				pSVar30 = pSVar12._items;
				pSVar12._version = pSVar12._version + 1;
				uVar1 = pSVar12._size;
				if (uVar1 < (uint)pSVar30.Length) {
					pSVar12._size = uVar1 + 1;
					pSVar30[(int)uVar1] = bVar4;
				}
				else {
					System_Collections_Generic_List<bool>.AddWithResize(pSVar12,bVar4, *(MethodInfo_34B802C **)(*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
				}
				UnityEngine_Renderer.set_enabled(pIVar15,false);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
			UnityEngine_Camera.Render(pWStack_d0._cam_5__9);
			pSVar26 = pWStack_d0._gunRenderers_5__13;
			if (pSVar26 == null) {
		LAB_02a7b6b4:
				ThrowNullReferenceException();
			}
			if (0 < pSVar26._size) {
				iVar38 = 0;
				do {
					pUVar13 =  System_Collections_Generic_List<object>.get_Item(pSVar26,iVar38,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
					bVar4 = System_Collections_Generic_List<bool>.get_Item(pSVar12,iVar38,  Method_System_Collections_Generic_List<bool>_get_Item__);
					UnityEngine_Renderer.set_enabled(pUVar13,bVar4);
					pSVar26 = pWStack_d0._gunRenderers_5__13;
					if (pSVar26 == null) goto LAB_02a7b6b4;
					iVar38 = iVar38 + 1;
				} while (iVar38 < pSVar26._size);
			}
			UnityEngine_RenderTexture.set_active(pWStack_d0._rt_5__10);
			UnityEngine_Texture2D.ReadPixels(pWStack_d0._tex_5__11,(UnityEngine_Rect_o)(ZEXT816(0x4300000043000000) << 0x40),0,0);
			UnityEngine_Texture2D.Apply(pWStack_d0._tex_5__11);
			UnityEngine_RenderTexture.set_active(null);
			pUVar14 = UnityEngine_Texture2D.GetPixels(pWStack_d0._tex_5__11);
			uVar1 = (uint)pUVar14.Length;
			uVar46 = (ulong)uVar1;
			if ((long)(uVar46 << 0x20) < 1) {
				iVar38 = 0;
			}
			else {
				iVar38 = 0;
				lVar34 = (long)(int)uVar1;
				pfVar35 = &pUVar14[0].b;
				do {
					lVar34 = lVar34 + -1;
					uVar46 = uVar46 - 1;
					iVar38 = iVar38 + (uint)(0.15 < ((pfVar35 + -2)).r + pfVar35[-1] + *pfVar35);
					pfVar35 = pfVar35 + 4;
				} while (lVar34 != 0);
			}
			pSVar10 = pWStack_d0.key;
			SStack_140._list = CONCAT44(SStack_140._list._4_4_,iVar38);
			pIVar15 = func_0x02600b74(int_TypeInfo,&SStack_140);
			fStack_158 = fVar49;
			pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_158);
			pSVar10 = System_String.Format("{0}: a bullet on its first frame is visible ({1} lit px, {2} bullets)",pSVar10,pIVar15,pIVar16);
			__this_04.checks = __this_04.checks + 1;
			if ((int)fVar49 < 1 || iVar38 != 0) {
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pIVar15);
			}
			pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar15,0.1);
			pWStack_d0.__2__current = pIVar15;
			func_0x026009b8(&pWStack_d0.__2__current,pIVar15);
			iVar38 = 5;
			break;
		case 5:
			this.__1__state = -1;
			if (this._fx_5__6 == null) {
				ThrowNullReferenceException(uVar50,uVar51);
			}
			iVar38 = this._fx_5__6._Plays_k__BackingField;
			pWVar40 = this._gun_5__4;
			uStack_c8 = 0;
			uStack_c0 = 0;
			uStack_ba = 0;
			uStack_b0 = 0;
			uStack_b8 = 0;
			uStack_b2 = 0;
			if (pWVar40 == null) {
				ThrowNullReferenceException(uVar50,uVar51);
			}
			UVar59 = Wardraft_Weapons_Gun.get_BoreTip(pWVar40);
			pUVar8 = Wardraft_Weapons_Gun.get_BoreTipTransform(pWStack_d0._gun_5__4);
			UVar60 = UnityEngine_Transform.get_forward(pUVar8);
			WStack_1b0.direction.z = UVar60.z;
			WStack_1b0.direction.y = UVar60.y;
			WStack_1b0.direction.x = UVar60.x;
			WStack_1b0._54_6_ = uStack_b0;
			WStack_1b0.blockNormal.z._0_2_ = uStack_b2;
			WStack_1b0.sequence = 0;
			WStack_1b0._2_2_ = 0;
			WStack_1b0.blocked = true;
			WStack_1b0.hasBlockHit = false;
			WStack_1b0.blockPoint._6_6_ = uStack_c0;
			WStack_1b0._30_8_ = uStack_c8;
			WStack_1b0.blockNormal.x._0_2_ = uStack_ba;
			WStack_1b0.blockNormal._2_6_ = uStack_b8;
			WStack_1b0.origin.x = UVar59.x;
			WStack_1b0.origin.y = UVar59.y;
			WStack_1b0.origin.z = UVar59.z;
			Wardraft_Weapons_Gun.PlayRemoteShot(pWVar40,&WStack_1b0);
			pWVar9 = pWStack_d0._fx_5__6;
			if (pWVar9._Plays_k__BackingField == iVar38 + 1) {
				bVar4 = Wardraft_Weapons_MuzzleEffects.get_FlashShowing(pWVar9);
			}
			else {
				bVar4 = false;
			}
			pMVar25 = 0x0;
			pSVar10 = System_String.Concat(pWStack_d0.key,": a remote copy's shot shows no flash");
			__this_04.checks = __this_04.checks + 1;
			if (bVar4 == false) {
				Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_04,pSVar10,pMVar25);
			}
			pUVar41 = pWStack_d0._camGo_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar41);
			UnityEngine_RenderTexture.Release(pWStack_d0._rt_5__10);
			UnityEngine_Object.Destroy(pWStack_d0._tex_5__11);
			UnityEngine_Object.Destroy(pWStack_d0._holder_5__2);
			pSVar36 = __this_04.report;
			pSVar42 = pWStack_d0.key;
			pSVar10 =  FUN_0328f8c4(", ",pWStack_d0._devices_5__7, Method_System_String_Join<AttachmentId>__);
			pSVar10 = System_String.Concat("  ",pSVar42,": devices ",pSVar10);
			System_Text_StringBuilder.AppendLine(pSVar36,pSVar10);
			pWStack_d0.__2__current = 0x0;
			func_0x026009b8(&pWStack_d0.__2__current,0);
			iVar38 = 6;
			break;
		case 6:
			bVar4 = false;
			this.__1__state = -1;
			goto LAB_02a7bf88;
		}
		pWStack_d0.__1__state = iVar38;
		bVar4 = true;
		LAB_02a7bf88:
		if (*(long *)(lVar2 + 0x28) != lStack_a8) {
			FUN_05699c00();
		}
		return bVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleFlashSelfTest_<OneGun>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleFlashSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1296
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleFlashSelfTest <>4__this; // 0x20
	private ItemPrefabLibrary <lib>5__2; // 0x28
	private string[] <>7__wrap2; // 0x30
	private int <>7__wrap3; // 0x38
	private IEnumerator <one>5__5; // 0x40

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
		uint uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		System_Text_StringBuilder_o *pSVar6;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar7;
		System_Collections_IEnumerator_o *pSVar8;
		VirtualInvokeData *pVVar9;
		System_String_array **ppSVar10;
		Il2CppObject *pIVar11;
		Il2CppObject *arg1;
		System_String_o *pSVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		uint uVar13;
		System_Collections_IEnumerator_c *pSVar14;
		ulong uVar15;
		System_String_array *pSVar16;
		int *piVar17;
		Wardraft_Dev_MuzzleFlashSelfTest_o *__this_00;
		System_Collections_IEnumerator_o **ppSVar18;
		UnityEngine_Object_o *x;
		int iStack_3c;
		int iStack_38;
		int iStack_34;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			goto LAB_02a7c448;
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleFlashSelfTest._Running_k__BackingField = true;
		if (__this_00 != null) {
			__this_00.failures = 0;
			__this_00.checks = 0;
			pSVar6 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar6,"=== Muzzle flash test (2026-11-18 visuals_1118): no white ball, orange-yellow flash, size by attachment, remote ===\n");
			__this_00.report = pSVar6;
			func_0x026009b8(&__this_00.report,pSVar6);
			pWVar7 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			this._lib_5__2 = pWVar7;
			func_0x026009b8();
			this.__7__wrap2 = Wardraft_Dev_MuzzleFlashSelfTest.Keys;
			func_0x026009b8(&this.__7__wrap2);
			uVar13 = 0;
			this.__7__wrap3 = 0;
			while( true ) {
				ppSVar10 = &this.__7__wrap2;
				pSVar16 = *ppSVar10;
				if (pSVar16 == null) break;
				uVar1 = (uint)pSVar16.Length;
				if ((int)uVar1 <= (int)uVar13) {
					*ppSVar10 = 0x0;
					func_0x026009b8(ppSVar10,0);
					if (__this_00 != null) {
						iVar5 = __this_00.failures;
						if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_MuzzleFlashSelfTest._Failures_k__BackingField = iVar5;
						pSVar6 = __this_00.report;
						if (__this_00.failures == 0) {
							iStack_3c = __this_00.checks;
							pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_3c);
							pSVar12 = System_String.Format("ALL PASSED ({0} checks)",pIVar11);
						}
						else {
							iStack_34 = __this_00.failures;
							pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_34);
							iStack_38 = __this_00.checks;
							arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
							pSVar12 = System_String.Format("{0} FAILED of {1} checks",pIVar11,arg1);
						}
						if (pSVar6 != null) {
							System_Text_StringBuilder.AppendLine(pSVar6,pSVar12);
							pSVar6 = __this_00.report;
							if (pSVar6 != null) {
								pSVar12 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo);
								}
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_MuzzleFlashSelfTest._LastReport_k__BackingField = pSVar12;
								func_0x026009b8(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo.static_fields,pSVar12);
								System_IO_Directory.CreateDirectory("Logs");
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_IO_File.WriteAllText("Logs/muzzle_flash.txt", Wardraft_Dev_MuzzleFlashSelfTest. _LastReport_k__BackingField);
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar12 = Wardraft_Dev_MuzzleFlashSelfTest. _LastReport_k__BackingField;
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar12);
								if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo);
								}
								Wardraft_Dev_MuzzleFlashSelfTest._Running_k__BackingField = false;
								return false;
							}
						}
					}
					break;
				}
				pSVar12 = pSVar16[(int)uVar13];
				pWVar7 = this._lib_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar7,null);
				x = 0x0;
				if (bVar4) {
					pWVar7 = this._lib_5__2;
					if (pWVar7 == null) break;
					iVar5 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar7,pSVar12);
					x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar7,iVar5);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (bVar4) {
					method_00 = 0x0;
					pSVar12 = System_String.Concat(pSVar12,": prefab missing");
					if (__this_00 == null) break;
					Wardraft_Dev_MuzzleFlashSelfTest.Fail(__this_00,pSVar12,method_00);
				}
				else {
					if (__this_00 == null) break;
					pSVar8 = Wardraft_Dev_MuzzleFlashSelfTest.OneGun(__this_00,pSVar12,x,in_x3);
					this._one_5__5 = pSVar8;
					func_0x026009b8();
		LAB_02a7c448:
					ppSVar18 = &this._one_5__5;
					pSVar8 = *ppSVar18;
					if (pSVar8 == null) break;
					pSVar14 = pSVar8.klass;
					uVar2._0_1_ = (pSVar14._2).rank;
					uVar2._1_1_ = (pSVar14._2).minimumAlignment;
					uVar15 = (ulong)uVar2;
					if (uVar15 != 0) {
						piVar17 = &((pSVar14._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
								pVVar9 = pSVar14.vtable + *piVar17;
								goto LAB_02a7c4a8;
							}
							uVar15 = uVar15 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar15 != 0);
					}
					pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pSVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a7c4a8:
					uVar15 = (*pVVar9.methodPtr)(pSVar8,pVVar9.method);
					if ((uVar15 & 1) != 0) {
						pSVar8 = *ppSVar18;
						if (pSVar8 != null) {
							pSVar14 = pSVar8.klass;
							uVar3._0_1_ = (pSVar14._2).rank;
							uVar3._1_1_ = (pSVar14._2).minimumAlignment;
							uVar15 = (ulong)uVar3;
							if (uVar15 == 0) goto LAB_02a7c5ec;
							piVar17 = &((pSVar14._1).interfaceOffsets).offset;
							goto LAB_02a7c5d4;
						}
						break;
					}
					*ppSVar18 = 0x0;
					func_0x026009b8(ppSVar18,0);
				}
				uVar13 = this.__7__wrap3 + 1;
				this.__7__wrap3 = uVar13;
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar15 = uVar15 - 1;
			piVar17 = piVar17 + 4;
			if (uVar15 == 0) break;
		LAB_02a7c5d4:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
				pVVar9 = pSVar14.vtable + (*piVar17 + 1);
				goto LAB_02a7c800;
			}
		}
		LAB_02a7c5ec:
		pVVar9 = (VirtualInvokeData *)func_0x025e35b8(pSVar8,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02a7c800:
		pIVar11 = (*pVVar9.methodPtr)(pSVar8,pVVar9.method);
		this.__2__current = pIVar11;
		func_0x026009b8(&this.__2__current,pIVar11);
		this.__1__state = 1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleFlashSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MuzzleFlashSelfTest : MonoBehaviour // TypeDefIndex: 1297
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly string[] Keys; // 0x10
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private int checks; // 0x2C

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleFlashSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MuzzleFlashSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleFlashSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleFlashSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleFlashSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleFlashSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleFlashSelfTest._Failures_k__BackingField = value;
		return;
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

	private void Check(bool ok, string what)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.checks = this.checks + 1;
		if (ok) {
			return;
		}
		this.failures = this.failures + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL  ",what);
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

		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MuzzleFlashSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MuzzleFlashSelfTest.Guarded(this,method);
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

	[IteratorStateMachine(typeof(MuzzleFlashSelfTest.<Guarded>d__19))]
	private IEnumerator Guarded()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleFlashSelfTest_<Guarded>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(MuzzleFlashSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleFlashSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(MuzzleFlashSelfTest.<OneGun>d__21))]
	private IEnumerator OneGun(string key, GameObject prefab)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleFlashSelfTest_<OneGun>d__21_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = key;
		func_0x026009b8(&__this_00[1].monitor,key);
		*(UnityEngine_GameObject_o **)&__this_00[1].field_0x10 = prefab;
		func_0x026009b8(&__this_00[1].field_0x10,prefab);
		return __this_00;
	}

	private static bool WarmTexture(Texture2D t, out string why)
	{
		bool bVar1;
		UnityEngine_Color_array *pUVar2;
		System_Object_array *args;
		Il2CppObject *pIVar3;
		long lVar4;
		System_String_o *pSVar5;
		undefined8 uVar6;
		ulong uVar7;
		float *pfVar8;
		int iVar9;
		int iVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		int iStack_6c;
		float fStack_68;
		float fStack_64;
		float fStack_58;
		int iStack_54;

		*why = "";
		func_0x026009b8(why,"");
		pUVar2 = UnityEngine_Texture2D.GetPixels(t);
		if (pUVar2 != null) {
			iVar9 = 0;
			fVar13 = 0.0;
			if ((int)pUVar2.Length < 1) {
				fVar14 = 0.0;
				fVar12 = 0.0;
				iVar10 = 0;
			}
			else {
				uVar7 = pUVar2.Length & 0xffffffff;
				fVar14 = 0.0;
				fVar12 = 0.0;
				iVar10 = 0;
				fVar13 = 0.0;
				if (uVar7 != 0) {
					iVar10 = 0;
					iVar9 = 0;
					pfVar8 = &pUVar2[0].a;
					fVar12 = 0.0;
					fVar14 = 0.0;
					fVar13 = 0.0;
					do {
						if (uVar7 == 0) goto LAB_02a778a0;
						fVar11 = *pfVar8;
						if (0.2 <= fVar11) {
							iVar10 = iVar10 + 1;
							fVar13 = fVar13 + ((pfVar8 + -3)).r * fVar11;
							fVar14 = fVar14 + pfVar8[-2] * fVar11;
							fVar12 = fVar12 + pfVar8[-1] * fVar11;
							iVar9 = iVar9 + (uint)(((0.95 < ((pfVar8 + -3)).r && 0.95 < pfVar8[-2]) && 0.9 < pfVar8[-1]) && 0.5 < fVar11);
						}
						uVar7 = uVar7 - 1;
						pfVar8 = pfVar8 + 4;
					} while (uVar7 != 0);
				}
			}
			args = func_0x02600adc(object___TypeInfo,5);
			iStack_54 = iVar10;
			pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_54);
			if (args != null) {
				if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02a778a4:
					uVar6 = func_0x02600cac();
					FUN_02600b5c(uVar6,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar3;
					func_0x026009b8(args.m_Items,pIVar3);
					fStack_58 = fVar13;
					pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_58);
					if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a778a4;
					if (1 < (uint)args.Length) {
						args[1] = pIVar3;
						func_0x026009b8(args.m_Items + 1,pIVar3);
						fStack_64 = fVar14;
						pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_64);
						if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a778a4;
						if (2 < (uint)args.Length) {
							args[2] = pIVar3;
							func_0x026009b8(args.m_Items + 2,pIVar3);
							fStack_68 = fVar12;
							pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_68);
							if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a778a4;
							if (3 < (uint)args.Length) {
								args[3] = pIVar3;
								func_0x026009b8(args.m_Items + 3,pIVar3);
								iStack_6c = iVar9;
								pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_6c);
								if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a778a4;
								if (4 < (uint)args.Length) {
									args[4] = pIVar3;
									func_0x026009b8(args.m_Items + 4,pIVar3);
									pSVar5 = System_String.Format("lit texels {0}, rgb {1:F0}/{2:F0}/{3:F0}, white {4}",args);
									*why = pSVar5;
									func_0x026009b8(why,pSVar5);
									bVar1 = false;
									if (((fVar12 < fVar14) && (0 < iVar10)) && (fVar14 < fVar13)) {
										bVar1 = iVar9 == 0 && fVar12 < fVar13 * 0.5;
									}
									return bVar1;
								}
							}
						}
					}
				}
		LAB_02a778a0:
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	private static void SavePng(Texture2D tex, string name)
	{
		System_String_o *pSVar1;
		System_Byte_array *bytes;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = UnityEngine_Application.get_dataPath();
		if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = System_IO_Path.GetDirectoryName(pSVar1);
		pSVar1 = System_IO_Path.Combine(pSVar1,"References","visuals_1118");
		System_IO_Directory.CreateDirectory(pSVar1);
		pSVar1 = System_IO_Path.Combine(pSVar1,name);
		bytes = UnityEngine_ImageConversion.EncodeToPNG(tex);
		System_IO_File.WriteAllBytes(pSVar1,bytes);
		return;
	}

	public void .ctor()
	{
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
		Wardraft_Dev_MuzzleFlashSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_MuzzleFlashSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MuzzleFlashSelfTest_TypeInfo.static_fields;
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

