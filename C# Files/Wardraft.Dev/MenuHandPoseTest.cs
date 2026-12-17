// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct MenuHandPoseTest.Pose // TypeDefIndex: 1266
{
	// Fields
	public string name; // 0x0
	public Vector3 l; // 0x8
	public Vector3 r; // 0x14
	public Vector3 aim; // 0x20
}

// Namespace: 
[CompilerGenerated]
private struct MenuHandPoseTest.<>c__DisplayClass27_0 // TypeDefIndex: 1267
{
	// Fields
	public Vector3 eye; // 0x0
	public Vector3 right; // 0xC
	public Vector3 f; // 0x18
	public List<MenuHandPoseTest.Pose> list; // 0x28
}

// Namespace: 
[CompilerGenerated]
private sealed class MenuHandPoseTest.<Finish>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1268
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MenuHandPoseTest <>4__this; // 0x20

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
		System_String_o *pSVar2;
		System_Text_StringBuilder_o *pSVar3;
		Wardraft_Dev_MenuHandPoseTest_o *pWVar4;

		if (this.__1__state == 0) {
			pWVar4 = this.__4__this;
			this.__1__state = -1;
			UnityEngine_Time.set_timeScale(1.0);
			if (pWVar4 != null) {
				iVar1 = pWVar4.fails;
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MenuHandPoseTest._Failures_k__BackingField = iVar1;
				pSVar3 = pWVar4.r;
				pSVar2 = "ALL PASS";
				if (pWVar4.fails != 0) {
					pSVar2 = System_Int32.ToString((int)&pWVar4.fails);
					pSVar2 = System_String.Concat(pSVar2," FAIL");
				}
				if (pSVar3 != null) {
					System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
					pSVar3 = pWVar4.r;
					if (pSVar3 != null) {
						pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo);
						}
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_MenuHandPoseTest._LastReport_k__BackingField = pSVar2;
						func_0x026009b8(Wardraft_Dev_MenuHandPoseTest_TypeInfo.static_fields,pSVar2);
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = UnityEngine_Application.get_dataPath();
						if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = System_IO_Path.Combine(pSVar2,"../Logs/menu_handpose.txt");
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText(pSVar2,Wardraft_Dev_MenuHandPoseTest. _LastReport_k__BackingField);
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = Wardraft_Dev_MenuHandPoseTest. _LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar2);
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_MenuHandPoseTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
			ThrowNullReferenceException();
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuHandPoseTest_<Finish>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class MenuHandPoseTest.<PoseRun>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1269
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MenuHandPoseTest <>4__this; // 0x20
	public Vector3 eye; // 0x28
	public Vector3 c; // 0x34
	public List<Vector3> buttons; // 0x40
	public Nullable<Quaternion> headRot; // 0x48
	public Transform root; // 0x60
	public string label; // 0x68
	public ArsenalMirrorPanel panel; // 0x70
	private List<MenuHandPoseTest.Pose> <poses>5__2; // 0x78
	private Color32[] <refPix>5__3; // 0x80
	private int <worst>5__4; // 0x88
	private int <failed>5__5; // 0x8C
	private string <worstName>5__6; // 0x90
	private float <until>5__7; // 0x98
	private int <still>5__8; // 0x9C
	private Vector3 <lp>5__9; // 0xA0
	private Quaternion <lq>5__10; // 0xAC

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
		uint uVar2;
		uint uVar3;
		bool bVar4;
		System_Collections_Generic_List_MenuHandPoseTest_Pose__o *pSVar5;
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		UnityEngine_Camera_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Color32_array *pUVar8;
		System_Boolean_array *pSVar9;
		Wardraft_Dev_MenuHandPoseTest_c *method_00;
		System_Collections_IEnumerator_o *pSVar10;
		System_String_o *pSVar11;
		System_Object_array *args;
		long lVar12;
		Il2CppObject *pIVar13;
		undefined8 uVar14;
		MethodInfo *in_x2;
		MethodInfo *pMVar15;
		MethodInfo *in_x3;
		uint uVar16;
		int iVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		ulong uVar19;
		UnityEngine_Color32_array *pUVar20;
		UnityEngine_Color32_array *pUVar21;
		ulong uVar22;
		UnityEngine_Color32_array **ppUVar23;
		System_String_o *pSVar24;
		Wardraft_Dev_MenuHandPoseTest_o *__this_01;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined8 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		float fVar49;
		UnityEngine_Quaternion_o UVar50;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o forward_00;
		undefined1 auVar52 [16];
		int iStack_1c4;
		Wardraft_Dev_MenuHandPoseTest_Pose_o WStack_1c0;
		Wardraft_Dev_MenuHandPoseTest_Pose_o WStack_190;
		Wardraft_Dev_MenuHandPoseTest_Pose_o WStack_160;
		int iStack_130;
		undefined4 uStack_12c;
		UnityEngine_Vector3_o aUStack_128 [2];
		UnityEngine_Vector3_o UStack_110;
		undefined4 uStack_104;
		System_String_o *pSStack_100;
		UnityEngine_Vector3_o aUStack_f8 [2];
		UnityEngine_Vector3_o UStack_e0;
		undefined4 uStack_d4;
		Wardraft_Dev_MenuHandPoseTest_Pose_o WStack_d0;

		auVar52._8_8_ = method;
		auVar52._0_8_ = this;
		if (9 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar5 = Wardraft_Dev_MenuHandPoseTest.Poses(auVar52._0_8_,this.eye,this.c,this.buttons,in_x2);
				this._poses_5__2 = pSVar5;
				func_0x026009b8();
				pUVar6 = UnityEngine_Camera.get_main();
				if (pUVar6 != null) {
					pUVar7 = UnityEngine_Component.get_transform(pUVar6);
					UVar51 = this.eye;
					if ((this.headRot).hasValue == false) {
						forward.x = (this.c).x - (this.eye).x;
						forward.y = (this.c).y - (this.eye).y;
						forward.z = (this.c).z - (this.eye).z;
						UVar50 = UnityEngine_Quaternion.LookRotation(forward);
						fVar38 = UVar50.w;
						fVar37 = UVar50.z;
						fVar36 = UVar50.y;
						fVar41 = UVar50.x;
					}
					else {
						fVar37 = (this.headRot).value.z;
						fVar38 = (this.headRot).value.w;
						fVar41 = (this.headRot).value.x;
						fVar36 = (this.headRot).value.y;
					}
					if (pUVar7 != null) {
						rotation.y = fVar36;
						rotation.x = fVar41;
						rotation.w = fVar38;
						rotation.z = fVar37;
						UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar51,rotation);
						uVar25 = (this.eye).x;
						uVar29 = (this.eye).y;
						fVar38 = (this.eye).z;
						pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar42 = (pUVar18.downVector).x;
						uVar43 = (pUVar18.downVector).y;
						fVar37 = (pUVar18.downVector).z;
						if (cRam0000000005e091e5 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e091e5 = '\x01';
							pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
							bVar4 = cRam0000000005e09130 == '\0';
						}
						else {
							bVar4 = false;
						}
						uVar45 = (pUVar18.leftVector).x;
						uVar47 = (pUVar18.leftVector).y;
						fVar41 = (pUVar18.leftVector).z;
						uVar39 = (this.eye).x;
						uVar40 = (this.eye).y;
						fVar36 = (this.eye).z;
						if (bVar4) {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						fVar33 = (pUVar18.downVector).z;
						uVar26 = (pUVar18.downVector).x;
						uVar30 = (pUVar18.downVector).y;
						if (cRam0000000005e091e6 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e091e6 = '\x01';
							pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
							bVar4 = cRam0000000005e09130 == '\0';
						}
						else {
							bVar4 = false;
						}
						uVar27 = (pUVar18.rightVector).x;
						uVar31 = (pUVar18.rightVector).y;
						fVar34 = (pUVar18.rightVector).z;
						uVar14._0_4_ = (float)uVar25 + (float)uVar42 * 0.6 + (float)uVar45 * 0.2;
						uVar14._4_4_ = (float)uVar29 + (float)uVar43 * 0.6 + (float)uVar47 * 0.2;
						uVar46 = (this.eye).x;
						uVar48 = (this.eye).y;
						fVar49 = (this.eye).z;
						uVar44._0_4_ = (float)uVar39 + (float)uVar26 * 0.6 + (float)uVar27 * 0.2;
						uVar44._4_4_ = (float)uVar40 + (float)uVar30 * 0.6 + (float)uVar31 * 0.2;
						if (bVar4) {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						uVar28 = (pUVar18.downVector).x;
						uVar32 = (pUVar18.downVector).y;
						fVar35 = (pUVar18.downVector).z;
						WStack_d0.aim.x = (float)uVar46 + (float)uVar28 + (float)uVar28;
						WStack_d0.aim.y = (float)uVar48 + (float)uVar32 + (float)uVar32;
						WStack_d0.aim.z = fVar49 + fVar35 + fVar35;
						WStack_d0.name = 0x0;
						WStack_d0._44_4_ = 0;
						WStack_d0.l._0_8_ = uVar14;
						WStack_d0.l.z = fVar38 + fVar37 * 0.6 + fVar41 * 0.2;
						WStack_d0.r._0_8_ = uVar44;
						WStack_d0.r.z = fVar36 + fVar33 * 0.6 + fVar34 * 0.2;
						Wardraft_Dev_MenuHandPoseTest.SetHands(__this_01,&WStack_d0,in_x2);
						method_00 = Wardraft_Dev_MenuHandPoseTest_TypeInfo;
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pSVar10 = Wardraft_Dev_MenuHandPoseTest.Settle(method_00);
						this.__2__current = pSVar10;
						func_0x026009b8(&this.__2__current,pSVar10);
						this.__1__state = 1;
						return true;
					}
				}
			}
			goto code_r0x02a67268;
		case 1:
			this.__1__state = -1;
			fVar38 = UnityEngine_Time.get_realtimeSinceStartup();
			pUVar7 = this.root;
			this._until_5__7 = fVar38 + 4.0;
			this._still_5__8 = 0;
			goto joined_r0x02a666f8;
		case 2:
			this.__1__state = -1;
			if (this.root == null) goto code_r0x02a67268;
			UVar51 = UnityEngine_Transform.get_position(this.root);
			fVar38 = UVar51.x - (this._lp_5__9).x;
			fVar37 = UVar51.y - (this._lp_5__9).y;
			fVar36 = UVar51.z - (this._lp_5__9).z;
			if (1e-12 <= fVar38 * fVar38 + fVar37 * fVar37 + fVar36 * fVar36) {
		code_r0x02a666f0:
				this._still_5__8 = 0;
			}
			else {
				if (this.root == null) goto code_r0x02a67268;
				UVar50 = UnityEngine_Transform.get_rotation(this.root);
				fVar38 = (float)NEON_fminnm(ABS(UVar50.w * (this._lq_5__10).w + UVar50.z * (this._lq_5__10).z + UVar50.x * (this._lq_5__10).x + UVar50.y * (this._lq_5__10).y),0x3f800000);
				if ((fVar38 <= 0.999999) && (fVar38 = (float)func_0x05699b20(), 0.0001 <= (fVar38 + fVar38) * 57.29578)) goto code_r0x02a666f0;
				this._still_5__8 = this._still_5__8 + 1;
			}
			pUVar7 = this.root;
		joined_r0x02a666f8:
			if (pUVar7 != null) {
				UVar51 = UnityEngine_Transform.get_position(pUVar7);
				pUVar7 = this.root;
				(this._lp_5__9).x = UVar51.x;
				(this._lp_5__9).y = UVar51.y;
				(this._lp_5__9).z = UVar51.z;
				if (pUVar7 != null) {
					UVar50 = UnityEngine_Transform.get_rotation(pUVar7);
					iVar17 = this._still_5__8;
					(this._lq_5__10).x = UVar50.x;
					(this._lq_5__10).y = UVar50.y;
					(this._lq_5__10).z = UVar50.z;
					(this._lq_5__10).w = UVar50.w;
					if ((0xe < iVar17) || (fVar38 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__7 <= fVar38)) {
						(this._lp_5__9).x = 0.0;
						(this._lp_5__9).y = 0.0;
						*(undefined8 *)&(this._lp_5__9).z = 0;
						(this._lq_5__10).w = 0.0;
						(this._lq_5__10).y = 0.0;
						(this._lq_5__10).z = 0.0;
						UnityEngine_Time.set_timeScale(0.0);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar17 = 3;
					}
					else {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar17 = 2;
					}
					break;
				}
			}
		code_r0x02a67268:
			ThrowNullReferenceException();
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 4;
			break;
		case 4:
			this.__1__state = -1;
			if (__this_01 == null) goto code_r0x02a67268;
			pUVar8 = Wardraft_Dev_MenuHandPoseTest.Shot(__this_01,this.root,this.eye,this.c,0x0, in_x3);
			ppUVar23 = &this._refPix_5__3;
			*ppUVar23 = pUVar8;
			func_0x026009b8(ppUVar23,pUVar8);
			if (this.label == null) goto code_r0x02a67268;
			pUVar8 = *ppUVar23;
			pSVar11 = System_String.Replace(this.label,0x20,0x5f);
			in_x3 = 0x0;
			pSVar24 = ".png";
			pSVar11 = System_String.Concat("Logs/menu_handpose_ref_",pSVar11,".png");
			if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo);
			}
			Wardraft_Dev_MenuHandPoseTest.SavePng(pUVar8,pSVar11,pSVar24);
			this._worst_5__4 = 0;
			this._failed_5__5 = 0;
			this._worstName_5__6 = "";
			func_0x026009b8(&this._worstName_5__6);
			iVar17 = 0;
			this._still_5__8 = 0;
			goto code_r0x02a66ffc;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 6;
			break;
		case 6:
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo,auVar52._8_8_);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,0.25);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			this.__1__state = 7;
			return true;
		case 7:
			this.__1__state = -1;
			if (this._poses_5__2 != null) {
				pMVar15 = Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>_get_Item__;
				FUN_0373001c(&iStack_130,this._poses_5__2,this._still_5__8);
				pSStack_100 = CONCAT44(uStack_12c,iStack_130);
				aUStack_f8[0].x = aUStack_128[0].x;
				aUStack_f8[0].y = aUStack_128[0].y;
				aUStack_f8[1].y = aUStack_128[1].y;
				aUStack_f8[1].z = aUStack_128[1].z;
				aUStack_f8[0].z = aUStack_128[0].z;
				aUStack_f8[1].x = aUStack_128[1].x;
				UStack_e0.z = UStack_110.z;
				uStack_d4 = uStack_104;
				UStack_e0.x = UStack_110.x;
				UStack_e0.y = UStack_110.y;
				if (__this_01 != null) {
					WStack_190.l.x = aUStack_128[0].x;
					WStack_190.l.y = aUStack_128[0].y;
					WStack_190.r.y = aUStack_128[1].y;
					WStack_190.r.z = aUStack_128[1].z;
					WStack_190.l.z = aUStack_128[0].z;
					WStack_190.r.x = aUStack_128[1].x;
					WStack_190.aim.z = UStack_110.z;
					WStack_190._44_4_ = uStack_104;
					WStack_190.aim.x = UStack_110.x;
					WStack_190.aim.y = UStack_110.y;
					Wardraft_Dev_MenuHandPoseTest.SetHands(__this_01,&WStack_190,pMVar15);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar17 = 8;
					break;
				}
			}
			goto code_r0x02a67268;
		case 8:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 9;
			break;
		case 9:
			this.__1__state = -1;
			if (this._poses_5__2 == null) goto code_r0x02a67268;
			pMVar15 = Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>_get_Item__;
			FUN_0373001c(&iStack_130,this._poses_5__2,this._still_5__8);
			pSStack_100 = CONCAT44(uStack_12c,iStack_130);
			aUStack_f8[0].x = aUStack_128[0].x;
			aUStack_f8[0].y = aUStack_128[0].y;
			aUStack_f8[1].y = aUStack_128[1].y;
			aUStack_f8[1].z = aUStack_128[1].z;
			aUStack_f8[0].z = aUStack_128[0].z;
			aUStack_f8[1].x = aUStack_128[1].x;
			UStack_e0.z = UStack_110.z;
			uStack_d4 = uStack_104;
			UStack_e0.x = UStack_110.x;
			UStack_e0.y = UStack_110.y;
			if (__this_01 == null) goto code_r0x02a67268;
			WStack_1c0.l.x = aUStack_128[0].x;
			WStack_1c0.l.y = aUStack_128[0].y;
			WStack_1c0.r.y = aUStack_128[1].y;
			WStack_1c0.r.z = aUStack_128[1].z;
			WStack_1c0.l.z = aUStack_128[0].z;
			WStack_1c0.r.x = aUStack_128[1].x;
			WStack_1c0.aim.z = UStack_110.z;
			WStack_1c0._44_4_ = uStack_104;
			WStack_1c0.aim.x = UStack_110.x;
			WStack_1c0.aim.y = UStack_110.y;
			Wardraft_Dev_MenuHandPoseTest.SetHands(__this_01,&WStack_1c0,pMVar15);
			pUVar6 = UnityEngine_Camera.get_main();
			if (pUVar6 == null) goto code_r0x02a67268;
			pUVar7 = UnityEngine_Component.get_transform(pUVar6);
			UVar51 = this.eye;
			if ((this.headRot).hasValue == false) {
				forward_00.x = (this.c).x - (this.eye).x;
				forward_00.y = (this.c).y - (this.eye).y;
				forward_00.z = (this.c).z - (this.eye).z;
				UVar50 = UnityEngine_Quaternion.LookRotation(forward_00);
				fVar38 = UVar50.w;
				fVar37 = UVar50.z;
				fVar36 = UVar50.y;
				fVar41 = UVar50.x;
			}
			else {
				fVar41 = (this.headRot).value.x;
				fVar36 = (this.headRot).value.y;
				fVar37 = (this.headRot).value.z;
				fVar38 = (this.headRot).value.w;
			}
			if (pUVar7 == null) goto code_r0x02a67268;
			UVar50.y = fVar36;
			UVar50.x = fVar41;
			UVar50.w = fVar38;
			UVar50.z = fVar37;
			UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar51,UVar50);
			pUVar8 = Wardraft_Dev_MenuHandPoseTest.Shot(__this_01,this.root,this.eye,this.c,0x0, in_x3);
			pSVar9 = Wardraft_Dev_MenuHandPoseTest.HoverMask(__this_01,this.panel,this.root,this.eye,this.c,in_x3);
			if (pUVar8 == null) goto code_r0x02a67268;
			if ((int)pUVar8.Length < 1) {
				iVar17 = 0;
			}
			else {
				iVar17 = 0;
				uVar22 = 0;
				uVar19 = pUVar8.Length & 0xffffffff;
				do {
					if (pSVar9 == null) {
		code_r0x02a66920:
						if (uVar19 <= uVar22) goto code_r0x02a67264;
						pUVar20 = this._refPix_5__3;
						if (pUVar20 == null) goto code_r0x02a67268;
						if ((uint)pUVar20.Length <= uVar22) goto code_r0x02a67264;
						uVar2 = (&pUVar8[0].rgba)[uVar22];
						uVar16 = (&pUVar20[0].rgba)[uVar22];
						uVar3 = (uVar2 & 0xff) - (uVar16 & 0xff);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar1 = -uVar3;
						if (-1 < (int)uVar3) {
							uVar1 = uVar3;
						}
						if (uVar1 < 3) {
							uVar3 = (uVar2 >> 8 & 0xff) - (uVar16 >> 8 & 0xff);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar1 = -uVar3;
							if (-1 < (int)uVar3) {
								uVar1 = uVar3;
							}
							if (uVar1 < 3) {
								uVar16 = (uVar2 >> 0x10 & 0xff) - (uVar16 >> 0x10 & 0xff);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar2 = -uVar16;
								if (-1 < (int)uVar16) {
									uVar2 = uVar16;
								}
								if (uVar2 < 3) goto code_r0x02a66a1c;
							}
						}
						iVar17 = iVar17 + 1;
					}
					else {
						if ((uint)pSVar9.Length <= uVar22) goto code_r0x02a67264;
						if (pSVar9[uVar22] == false) goto code_r0x02a66920;
					}
		code_r0x02a66a1c:
					uVar16 = (uint)pUVar8.Length;
					uVar19 = (ulong)uVar16;
					uVar22 = uVar22 + 1;
				} while ((long)uVar22 < (long)(int)uVar16);
			}
			if (this._worst_5__4 < iVar17) {
				this._worst_5__4 = iVar17;
				if (this._poses_5__2 == null) goto code_r0x02a67268;
				FUN_0373001c(&pSStack_100,this._poses_5__2,this._still_5__8, Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>_get_Item__);
				this._worstName_5__6 = pSStack_100;
				func_0x026009b8();
				pUVar20 =  func_0x02600adc(UnityEngine_Color32_.TypeInfo,(int)pUVar8.Length);
				if (0 < (int)pUVar8.Length) {
					uVar22 = 0;
					uVar19 = pUVar8.Length & 0xffffffff;
					do {
						if (uVar19 <= uVar22) goto code_r0x02a67264;
						pUVar21 = this._refPix_5__3;
						if (pUVar21 == null) goto code_r0x02a67268;
						if ((uint)pUVar21.Length <= uVar22) goto code_r0x02a67264;
						uVar2 = (&pUVar8[0].rgba)[uVar22];
						uVar16 = (&pUVar21[0].rgba)[uVar22];
						if (pSVar9 == null) {
		code_r0x02a66cfc:
							uVar3 = (uVar2 & 0xff) - (uVar16 & 0xff);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar1 = -uVar3;
							if (-1 < (int)uVar3) {
								uVar1 = uVar3;
							}
							if (uVar1 < 3) {
								uVar3 = (uVar2 >> 8 & 0xff) - (uVar16 >> 8 & 0xff);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar1 = -uVar3;
								if (-1 < (int)uVar3) {
									uVar1 = uVar3;
								}
								if (uVar1 < 3) {
									uVar16 = (uVar2 >> 0x10 & 0xff) - (uVar16 >> 0x10 & 0xff);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar3 = -uVar16;
									if (-1 < (int)uVar16) {
										uVar3 = uVar16;
									}
									if (uVar3 < 3) {
										if (pSVar9 != null) {
											uVar19 = (ulong)(uint)pSVar9.Length;
											goto code_r0x02a66cd8;
										}
										goto code_r0x02a66e18;
									}
								}
							}
							uVar16 = 0xff0000ff;
						}
						else {
							uVar19 = (ulong)(uint)pSVar9.Length;
							if (uVar19 <= uVar22) goto code_r0x02a67264;
							if (pSVar9[uVar22] == false) goto code_r0x02a66cfc;
		code_r0x02a66cd8:
							if (uVar19 <= uVar22) goto code_r0x02a67264;
							if (pSVar9[uVar22] == false) {
		code_r0x02a66e18:
								uVar16 = uVar2 >> 1 & 0x7f7f7f7f | 0xff000000;
							}
							else {
								uVar16 = (uVar2 >> 1 & 0x7f0000) - 0xc40000;
							}
						}
						if (pUVar20 == null) goto code_r0x02a67268;
						if ((uint)pUVar20.Length <= uVar22) goto code_r0x02a67264;
						(&pUVar20[0].rgba)[uVar22] = uVar16;
						uVar16 = (uint)pUVar8.Length;
						uVar19 = (ulong)uVar16;
						uVar22 = uVar22 + 1;
					} while ((long)uVar22 < (long)(int)uVar16);
				}
				if (this.label == null) goto code_r0x02a67268;
				pSVar11 = System_String.Replace(this.label,0x20,0x5f);
				pSVar24 = ".png";
				pSVar11 = System_String.Concat("Logs/menu_handpose_diff_",pSVar11,".png");
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo);
				}
				Wardraft_Dev_MenuHandPoseTest.SavePng(pUVar20,pSVar11,pSVar24);
				if (this.label == null) goto code_r0x02a67268;
				pSVar11 = System_String.Replace(this.label,0x20,0x5f);
				in_x3 = 0x0;
				pSVar24 = ".png";
				pSVar11 = System_String.Concat("Logs/menu_handpose_worst_",pSVar11,".png");
				Wardraft_Dev_MenuHandPoseTest.SavePng(pUVar8,pSVar11,pSVar24);
			}
			if (0 < iVar17) {
				this._failed_5__5 = this._failed_5__5 + 1;
			}
			iVar17 = this._still_5__8;
			if (iVar17 * -0x33333333 + 0x19999999U < 0x33333333) {
				if (__this_01.sheet == null) goto code_r0x02a67268;
				if (__this_01.sheet._size < 0x24) {
					if (this.label == null) goto code_r0x02a67268;
					bVar4 = System_String.StartsWith(this.label,"mirror");
					if ((bVar4) || (iVar17 = this._still_5__8, (iVar17 * -0x33333333 + 0x19999998U >> 1 | iVar17 * -0x80000000) < 0x19999999)) {
						if (this._poses_5__2 == null) goto code_r0x02a67268;
						pSVar11 = this.label;
						FUN_0373001c(&pSStack_100,this._poses_5__2,this._still_5__8, Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>_get_Item__);
						in_x3 = 0x0;
						pSVar24 = pSStack_100;
						pSVar11 = System_String.Concat(pSVar11,": ",pSStack_100);
						Wardraft_Dev_MenuHandPoseTest.Sheet(__this_01,pSVar11,this.eye,this.c,pSVar24);
						iVar17 = this._still_5__8;
					}
				}
			}
			iVar17 = iVar17 + 1;
			this._still_5__8 = iVar17;
		code_r0x02a66ffc:
			if (this._poses_5__2 != null) {
				if (iVar17 < this._poses_5__2._size) {
					pMVar15 = Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>_get_Item__;
					FUN_0373001c(&iStack_130);
					pSStack_100 = CONCAT44(uStack_12c,iStack_130);
					aUStack_f8[0].x = aUStack_128[0].x;
					aUStack_f8[0].y = aUStack_128[0].y;
					aUStack_f8[1].y = aUStack_128[1].y;
					aUStack_f8[1].z = aUStack_128[1].z;
					aUStack_f8[0].z = aUStack_128[0].z;
					aUStack_f8[1].x = aUStack_128[1].x;
					UStack_e0.z = UStack_110.z;
					uStack_d4 = uStack_104;
					UStack_e0.x = UStack_110.x;
					UStack_e0.y = UStack_110.y;
					if (__this_01 != null) {
						WStack_160.l.x = aUStack_128[0].x;
						WStack_160.l.y = aUStack_128[0].y;
						WStack_160.r.y = aUStack_128[1].y;
						WStack_160.r.z = aUStack_128[1].z;
						WStack_160.l.z = aUStack_128[0].z;
						WStack_160.r.x = aUStack_128[1].x;
						WStack_160.aim.z = UStack_110.z;
						WStack_160._44_4_ = uStack_104;
						WStack_160.aim.x = UStack_110.x;
						WStack_160.aim.y = UStack_110.y;
						Wardraft_Dev_MenuHandPoseTest.SetHands(__this_01,&WStack_160,pMVar15);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar17 = 5;
						break;
					}
				}
				else {
					UnityEngine_Time.set_timeScale(1.0);
					iVar17 = this._failed_5__5;
					args = func_0x02600adc(object___TypeInfo,5);
					if (args != null) {
						pSVar24 = this.label;
						if ((pSVar24 != null) && (lVar12 = func_0x02600b70(pSVar24,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02a6726c;
						if ((int)args.Length == 0) goto code_r0x02a67264;
						args[0] = pSVar24;
						func_0x026009b8(args.m_Items,pSVar24);
						if (this._poses_5__2 == null) goto code_r0x02a67268;
						pSStack_100 = CONCAT44(pSStack_100._4_4_,this._poses_5__2._size);
						pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_100);
						if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		code_r0x02a6726c:
							uVar14 = func_0x02600cac();
							FUN_02600b5c(uVar14,0);
						}
						if (1 < (uint)args.Length) {
							args[1] = pIVar13;
							func_0x026009b8(args.m_Items + 1,pIVar13);
							iStack_130 = this._failed_5__5;
							pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_130);
							if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02a6726c;
							if (2 < (uint)args.Length) {
								args[2] = pIVar13;
								func_0x026009b8(args.m_Items + 2,pIVar13);
								iStack_1c4 = this._worst_5__4;
								pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_1c4);
								if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02a6726c;
								if (3 < (uint)args.Length) {
									args[3] = pIVar13;
									func_0x026009b8(args.m_Items + 3,pIVar13);
									pSVar24 = this._worstName_5__6;
									if ((pSVar24 != null) && (lVar12 = func_0x02600b70(pSVar24,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02a6726c;
									if (4 < (uint)args.Length) {
										args[4] = pSVar24;
										func_0x026009b8(args.m_Items + 4,pSVar24);
										pSVar24 = System_String.Format("{0}: {1} hand poses, frames != reference (outside the hovered button) = {2}, worst {3} px ({4})",args);
										if (__this_01 != null) {
											Wardraft_Dev_MenuHandPoseTest.Check(__this_01,iVar17 == 0,pSVar24,in_x3);
											return false;
										}
										goto code_r0x02a67268;
									}
								}
							}
						}
		code_r0x02a67264:
						ThrowIndexOutOfRangeException();
					}
				}
			}
			goto code_r0x02a67268;
		}
		this.__1__state = iVar17;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuHandPoseTest_<PoseRun>d__31_System_Collections_IEnumerator_Reset__);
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
private sealed class MenuHandPoseTest.<Settle>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1270
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private int <i>5__2; // 0x20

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
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		MethodInfo *extraout_x1;
		int iVar2;

		iVar2 = this.__1__state;
		bVar1 = false;
		if (iVar2 == 2) {
			iVar2 = -1;
		}
		else {
			if (iVar2 == 1) {
				this.__1__state = -1;
				iVar2 = this._i_5__2 + 1;
				this._i_5__2 = iVar2;
				if (3 < iVar2) {
					__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
					UnityEngine_WaitForSecondsRealtime.ctor(__this_00,0.5);
					this.__2__current = __this_00;
					func_0x026009b8(&this.__2__current,__this_00);
					bVar1 = true;
					iVar2 = 2;
					goto LAB_02a67394;
				}
			}
			else {
				if (iVar2 != 0) {
					return false;
				}
				this.__1__state = -1;
				this._i_5__2 = 0;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar2 = 1;
			bVar1 = true;
		}
		LAB_02a67394:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuHandPoseTest_<Settle>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class MenuHandPoseTest.<Test>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1271
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MenuHandPoseTest <>4__this; // 0x20
	private bool <gpWas>5__2; // 0x28
	private Transform <headT>5__3; // 0x30
	private Vector3 <headLp>5__4; // 0x38
	private Quaternion <headLr>5__5; // 0x44
	private Vector3 <lLp>5__6; // 0x54
	private Vector3 <rLp>5__7; // 0x60
	private Quaternion <lLr>5__8; // 0x6C
	private Quaternion <rLr>5__9; // 0x7C
	private Rigidbody <gpRb>5__10; // 0x90
	private bool <kinWas>5__11; // 0x98
	private TrackedPoseDriver <tpd>5__12; // 0xA0
	private bool <tpdWas>5__13; // 0xA8
	private GameObject <go>5__14; // 0xB0
	private GameObject <go2>5__15; // 0xB8
	private ArsenalMirrorPanel <panel>5__16; // 0xC0
	private Leaderboard <lb>5__17; // 0xC8
	private AttachmentStation <seq>5__18; // 0xD0
	private StationUi <sui>5__19; // 0xD8
	private Vector3 <eye>5__20; // 0xE0
	private float <until>5__21; // 0xEC
	private Vector3 <c>5__22; // 0xF0
	private Vector3 <n>5__23; // 0xFC
	private ArsenalMirrorPanel.View[] <>7__wrap23; // 0x108
	private int <>7__wrap24; // 0x110
	private ArsenalMirrorPanel.View <v>5__26; // 0x114
	private int <subs>5__27; // 0x118
	private int <s>5__28; // 0x11C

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
		Il2CppType *handle;
		bool bVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Dev_MenuHandPoseTest_o *__this_00;
		Wardraft_Dev_MenuHandPoseTest_c *pWVar5;
		System_String_o *pSVar6;
		System_Text_StringBuilder_o *__this_01;
		System_Collections_Generic_List_Vector3__o *pSVar7;
		System_Object_array *pSVar8;
		Wardraft_Dev_MenuHandPoseTest_o *__this_02;
		long lVar9;
		long lVar10;
		System_Collections_Generic_List_object__o *__this_03;
		Wardraft_CargoPlane_AttachmentStation_o *pWVar11;
		UnityEngine_Camera_o *pUVar12;
		UnityEngine_WaitForSecondsRealtime_o *__this_04;
		UnityEngine_Transform_o *pUVar13;
		System_Collections_IEnumerator_o *pSVar14;
		System_Type_o *pSVar15;
		System_Reflection_FieldInfo_o *left;
		Il2CppObject *pIVar16;
		UnityEngine_GameObject_o *pUVar17;
		UnityEngine_Transform_o *__this_05;
		UnityEngine_Rigidbody_o *pUVar18;
		UnityEngine_Camera_o *pUVar19;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_CargoPlane_StationUi_o *pWVar20;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *pMVar21;
		System_String_o *in_x3;
		UnityEngine_Transform_o *in_x5;
		MethodInfo *in_x7;
		uint uVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		UnityEngine_Vector3_array *pUVar24;
		Wardraft_CargoPlane_ArsenalMirrorPanel_View_array *pWVar25;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o *pWVar26;
		uint uVar27;
		Wardraft_CargoPlane_ArsenalMirrorPanel_o **ppWVar28;
		Wardraft_Match_Leaderboard_o **ppWVar29;
		Wardraft_CargoPlane_AttachmentStation_o **ppWVar30;
		UnityEngine_SpatialTracking_TrackedPoseDriver_o *pUVar31;
		UnityEngine_Object_o *pUVar32;
		Wardraft_Match_Leaderboard_o *pWVar33;
		GorillaLocomotion_Player_o **ppGVar34;
		Wardraft_CargoPlane_StationUi_o **ppWVar35;
		UnityEngine_Rigidbody_o **ppUVar36;
		UnityEngine_SpatialTracking_TrackedPoseDriver_o **ppUVar37;
		UnityEngine_Camera_o **ppUVar38;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Renderer_o *pUVar39;
		UnityEngine_Transform_o **ppUVar40;
		UnityEngine_GameObject_o **ppUVar41;
		ulong uVar42;
		float *pfVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		float fVar46;
		undefined4 uVar48;
		undefined8 uVar47;
		undefined4 uVar49;
		undefined4 uVar50;
		float fVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		float fVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		undefined4 uVar67;
		undefined4 uVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		UnityEngine_Vector3_o UVar75;
		UnityEngine_Vector3_o eye;
		UnityEngine_Vector3_o UVar76;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o item;
		UnityEngine_Quaternion_o UVar77;
		UnityEngine_Vector3_o c;
		System_Nullable_Quaternion__o SStack_128;
		System_Collections_Generic_List_T__o *apSStack_110 [2];
		float fStack_100;
		System_Nullable_Quaternion__o SStack_f0;
		undefined1 auStack_d8 [8];
		undefined8 uStack_d0;
		float fStack_c8;
		float fStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		if (0x14 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_MenuHandPoseTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.fails = 0;
				__this_01 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_01,"=== MenuHandPoseTest (fixes_1122) ===\n");
				__this_00.r = __this_01;
				func_0x026009b8(&__this_00.r,__this_01);
				uVar22 = 0x1f;
				do {
					pSVar6 = UnityEngine_LayerMask.LayerToName(uVar22);
					bVar1 = System_String.IsNullOrEmpty(pSVar6);
					if (bVar1) {
						__this_00.spareLayer = uVar22;
						break;
					}
					bVar1 = 0x14 < uVar22;
					uVar22 = uVar22 - 1;
				} while (bVar1);
				ppGVar34 = &__this_00.gp;
				*ppGVar34 = GorillaLocomotion_Player._instance;
				func_0x026009b8(ppGVar34);
				pUVar12 = UnityEngine_Camera.get_main();
				x = *ppGVar34;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar12,null);
					if (!bVar1) {
						if (*ppGVar34 != null) {
							bVar1 = UnityEngine_Behaviour.get_enabled(*ppGVar34);
							this._gpWas_5__2 = bVar1;
							if ((*ppGVar34 != null) && (UnityEngine_Behaviour.set_enabled(*ppGVar34,false), pUVar12 != null)) {
								pUVar13 = UnityEngine_Component.get_transform(pUVar12);
								ppUVar40 = &this._headT_5__3;
								*ppUVar40 = pUVar13;
								func_0x026009b8(ppUVar40,pUVar13);
								if (*ppUVar40 != null) {
									UVar75 = UnityEngine_Transform.get_localPosition(*ppUVar40);
									pUVar13 = this._headT_5__3;
									(this._headLp_5__4).x = UVar75.x;
									(this._headLp_5__4).y = UVar75.y;
									(this._headLp_5__4).z = UVar75.z;
									if (pUVar13 != null) {
										UVar77 = UnityEngine_Transform.get_localRotation(pUVar13);
										(this._headLr_5__5).x = UVar77.x;
										(this._headLr_5__5).y = UVar77.y;
										(this._headLr_5__5).z = UVar77.z;
										(this._headLr_5__5).w = UVar77.w;
										if ((*ppGVar34 != null) && (pUVar13 = (*ppGVar34).leftHandTransform, pUVar13 != null)) {
											UVar75 = UnityEngine_Transform.get_localPosition(pUVar13);
											(this._lLp_5__6).x = UVar75.x;
											(this._lLp_5__6).y = UVar75.y;
											(this._lLp_5__6).z = UVar75.z;
											if ((*ppGVar34 != null) && (pUVar13 = (*ppGVar34).rightHandTransform, pUVar13 != null)) {
												UVar75 = UnityEngine_Transform.get_localPosition(pUVar13);
												(this._rLp_5__7).x = UVar75.x;
												(this._rLp_5__7).y = UVar75.y;
												(this._rLp_5__7).z = UVar75.z;
												if ((*ppGVar34 != null) && (pUVar13 = (*ppGVar34).leftHandTransform, pUVar13 != null)) {
													UVar77 = UnityEngine_Transform.get_localRotation(pUVar13);
													(this._lLr_5__8).x = UVar77.x;
													(this._lLr_5__8).y = UVar77.y;
													(this._lLr_5__8).z = UVar77.z;
													(this._lLr_5__8).w = UVar77.w;
													if ((*ppGVar34 != null) && (pUVar13 = (*ppGVar34).rightHandTransform, pUVar13 != null)) {
														UVar77 = UnityEngine_Transform.get_localRotation(pUVar13);
														(this._rLr_5__9).x = UVar77.x;
														(this._rLr_5__9).y = UVar77.y;
														(this._rLr_5__9).z = UVar77.z;
														(this._rLr_5__9).w = UVar77.w;
														if (*ppGVar34 != null) {
															pUVar18 =  UnityEngine_Component.GetComponent<object>(*ppGVar34,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
															ppUVar36 = &this._gpRb_5__10;
															*ppUVar36 = pUVar18;
															func_0x026009b8(ppUVar36,pUVar18);
															pUVar32 = *ppUVar36;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar1 = UnityEngine_Object.op_Inequality(pUVar32,null);
															if (bVar1) {
																if (*ppUVar36 == null) goto code_r0x02a69860;
																bVar1 = UnityEngine_Rigidbody.get_isKinematic(*ppUVar36);
															}
															else {
																bVar1 = false;
															}
															this._kinWas_5__11 = bVar1;
															pUVar32 = this._gpRb_5__10;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar1 = UnityEngine_Object.op_Inequality(pUVar32,null);
															if (bVar1) {
																pUVar18 = *ppUVar36;
																if (pUVar18 == null) goto code_r0x02a69860;
																UnityEngine_Rigidbody.set_velocity(pUVar18,UnityEngine_Vector3. zeroVector);
																if (*ppUVar36 == null) goto code_r0x02a69860;
																UnityEngine_Rigidbody.set_isKinematic(*ppUVar36,true);
															}
															pUVar31 =  UnityEngine_Component.GetComponent<object>(pUVar12,  Method_UnityEngine_Component_GetComponent<TrackedPoseDriver>__);
															ppUVar37 = &this._tpd_5__12;
															*ppUVar37 = pUVar31;
															func_0x026009b8(ppUVar37,pUVar31);
															pUVar31 = *ppUVar37;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar1 = UnityEngine_Object.op_Inequality(pUVar31, 0x0);
															if (bVar1) {
																if (*ppUVar37 == null) goto code_r0x02a69860;
																bVar1 = UnityEngine_Behaviour.get_enabled(*ppUVar37);
															}
															else {
																bVar1 = false;
															}
															this._tpdWas_5__13 = bVar1;
															pUVar31 = this._tpd_5__12;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar1 = UnityEngine_Object.op_Inequality(pUVar31, 0x0);
															if (bVar1) {
																if (*ppUVar37 == null) goto code_r0x02a69860;
																UnityEngine_Behaviour.set_enabled(*ppUVar37,false);
															}
															pUVar17 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
															UnityEngine_GameObject.ctor(pUVar17,"[MenuHandPoseCam]");
															ppUVar41 = &this._go_5__14;
															*ppUVar41 = pUVar17;
															func_0x026009b8(ppUVar41,pUVar17);
															if (*ppUVar41 != null) {
																pUVar19 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar41, 

																										Method_UnityEngine_GameObject_AddComponent<Camera>__);
																ppUVar38 = &__this_00.cam;
																*ppUVar38 = pUVar19;
																func_0x026009b8(ppUVar38,pUVar19);
																if (*ppUVar38 != null) {
																	UnityEngine_Camera.CopyFrom(*ppUVar38,pUVar12);
																	if (*ppUVar38 != null) {
																		UnityEngine_Behaviour.set_enabled(*ppUVar38,false);
																		if (*ppUVar38 != null) {
																			UnityEngine_Camera.set_stereoTargetEye(*ppUVar38,0);
																			if (*ppUVar38 != null) {
																				UnityEngine_Camera.set_fieldOfView(*ppUVar38,70.0);
																				if (*ppUVar38 != null) {
																					UnityEngine_Camera.set_aspect(*ppUVar38,1.0);
																					if (*ppUVar38 != null) {
																						UnityEngine_Camera.set_clearFlags(*ppUVar38,2);
																						if (*ppUVar38 != null) {
																							UnityEngine_Camera.set_backgroundColor(*ppUVar38, (UnityEngine_Color_o) (ZEXT816(0x3f80000000000000) << 0x40));
																							if (*ppUVar38 != null) {
																								UnityEngine_Camera.set_cullingMask(*ppUVar38, 1 << (ulong)(__this_00.spareLayer & 0x1f));
																								pUVar17 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																								UnityEngine_GameObject.ctor(pUVar17,"[MenuHandPoseSheetCam]");
																								ppUVar41 = &this._go2_5__15;
																								*ppUVar41 = pUVar17;
																								func_0x026009b8(ppUVar41,pUVar17);
																								if (*ppUVar41 != null) {
																									pUVar19 = 

																										UnityEngine_GameObject.AddComponent<object>(*ppUVar41, 

																										Method_UnityEngine_GameObject_AddComponent<Camera>__);
																									ppUVar38 = &__this_00.sheetCam;
																									*ppUVar38 = pUVar19;
																									func_0x026009b8(ppUVar38,pUVar19);
																									if (*ppUVar38 != null) {
																										UnityEngine_Camera.CopyFrom(*ppUVar38,pUVar12);
																										if (*ppUVar38 != null) {
																											UnityEngine_Behaviour.set_enabled(*ppUVar38, false);
																											if (*ppUVar38 != null) {
																												UnityEngine_Camera.set_stereoTargetEye(*ppUVar38,0);
																												if (*ppUVar38 != null)
																												{
																													UnityEngine_Camera.set_fieldOfView(*ppUVar38,70.0);
																													this.__2__current = 0x0;
																													func_0x026009b8(&this.__2__current,0);
																													iVar4 = 2;
																													break;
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
										}
									}
								}
							}
						}
						goto code_r0x02a69860;
					}
				}
				Wardraft_Dev_MenuHandPoseTest.Check(__this_00,false,"no player / camera",in_x3);
				pSVar14 = Wardraft_Dev_MenuHandPoseTest.Finish(__this_00,method_01);
				this.__2__current = pSVar14;
				func_0x026009b8(&this.__2__current,pSVar14);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02a69860;
		default:
			this.__1__state = -1;
			return false;
		case 2:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02a69860;
			Wardraft_Dev_MenuHandPoseTest.Audit(__this_00,method);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<ArsenalMirrorPanel>__);
			ppWVar28 = &this._panel_5__16;
			*ppWVar28 = pWVar26;
			func_0x026009b8(ppWVar28,pWVar26);
			bVar1 = UnityEngine_Object.op_Equality(*ppWVar28,null);
			if (!bVar1) {
				if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_ArsenalMirror.TestOnPlatform = true;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar32 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<ArsenalPlatform>__);
				bVar1 = UnityEngine_Object.op_Inequality(pUVar32,null);
				if (bVar1) {
					if ((pUVar32 == null) || (pUVar13 = UnityEngine_Component.get_transform(pUVar32), pUVar13 == null)) goto code_r0x02a69860;
					UVar75 = UnityEngine_Transform.get_position(pUVar13);
					fVar70 = UVar75.z;
					fVar69 = UVar75.y;
					fVar66 = UVar75.x;
				}
				else {
					if ((*ppWVar28 == null) || (pUVar13 = UnityEngine_Component.get_transform(*ppWVar28), pUVar13 == null)) goto code_r0x02a69860;
					UVar75 = UnityEngine_Transform.get_position(pUVar13);
					if ((*ppWVar28 == null) || (pUVar13 = UnityEngine_Component.get_transform(*ppWVar28), pUVar13 == null)) goto code_r0x02a69860;
					UVar76 = UnityEngine_Transform.get_forward(pUVar13);
					fVar66 = UVar75.x - UVar76.x * 1.5;
					fVar69 = UVar75.y - UVar76.y * 1.5;
					fVar70 = UVar75.z - UVar76.z * 1.5;
				}
				pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar63 = (pUVar23.upVector).z;
				uVar55 = (pUVar23.upVector).x;
				uVar57 = (pUVar23.upVector).y;
				(this._eye_5__20).x = fVar66 + (float)uVar55 * 1.1;
				(this._eye_5__20).y = fVar69 + (float)uVar57 * 1.1;
				(this._eye_5__20).z = fVar70 + fVar63 * 1.1;
				pUVar12 = UnityEngine_Camera.get_main();
				if ((pUVar12 != null) && (pUVar13 = UnityEngine_Component.get_transform(pUVar12), pUVar13 != null)) {
					UnityEngine_Transform.set_position(pUVar13,this._eye_5__20);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar4 = 3;
					break;
				}
				goto code_r0x02a69860;
			}
			Wardraft_Dev_MenuHandPoseTest.Check(__this_00,false,"A mirror panel missing",in_x3);
			goto code_r0x02a687cc;
		case 3:
			this.__1__state = -1;
			if (this._panel_5__16 == null) goto code_r0x02a69860;
			Wardraft_CargoPlane_ArsenalMirrorPanel.Open(this._panel_5__16);
			fVar66 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__21 = fVar66 + 3.0;
			goto code_r0x02a6787c;
		case 4:
			this.__1__state = -1;
		code_r0x02a6787c:
			pWVar26 = this._panel_5__16;
			if (pWVar26 != null) {
				if (pWVar26._Current_k__BackingField != 2) {
					fVar66 = UnityEngine_Time.get_realtimeSinceStartup();
					if (fVar66 < this._until_5__21) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar4 = 4;
						break;
					}
					pWVar26 = this._panel_5__16;
					if (pWVar26 == null) goto code_r0x02a69860;
				}
				if (__this_00 != null) {
					Wardraft_Dev_MenuHandPoseTest.Check(__this_00,pWVar26._Current_k__BackingField == 2,"A mirror menu open", in_x3);
					Wardraft_Dev_MenuHandPoseTest.Audit(__this_00,method_02);
					if ((this._panel_5__16 != null) && (pUVar13 = UnityEngine_Component.get_transform(this._panel_5__16), pUVar13 != null)) {
						pUVar13 = UnityEngine_Transform.Find(pUVar13,"Content/Ui");
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
						if (bVar1) {
							if ((pUVar13 == null) || (pUVar39 =  UnityEngine_Component.GetComponent<object>(pUVar13,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar39 == null)) goto code_r0x02a69860;
							UnityEngine_Renderer.get_bounds(auStack_d8,pUVar39);
							fVar69 = auStack_d8._0_4_;
							fVar70 = (float)uStack_d0;
							fVar66 = (float)auStack_d8._4_4_;
						}
						else {
							if ((this._panel_5__16 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._panel_5__16), pUVar13 == null)) goto code_r0x02a69860;
							UVar75 = UnityEngine_Transform.get_position(pUVar13);
							fVar70 = UVar75.z;
							fVar66 = UVar75.y;
							fVar69 = UVar75.x;
						}
						fVar63 = (this._eye_5__20).x;
						fVar64 = (this._eye_5__20).z;
						(this._c_5__22).x = fVar69;
						(this._c_5__22).y = fVar66;
						(this._n_5__23).y = 0.0;
						fVar63 = fVar63 - fVar69;
						fVar64 = fVar64 - fVar70;
						(this._c_5__22).z = fVar70;
						(this._n_5__23).x = fVar63;
						(this._n_5__23).z = fVar64;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar66 = SQRT(fVar64 * fVar64 + fVar63 * fVar63 + 0.0);
						if (fVar66 <= 1e-05) {
							pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar47._0_4_ = (pUVar23.zeroVector).x;
							uVar47._4_4_ = (pUVar23.zeroVector).y;
							fVar66 = (pUVar23.zeroVector).z;
						}
						else {
							uVar44 = (this._n_5__23).x;
							uVar48 = (this._n_5__23).y;
							uVar47 = CONCAT44((float)uVar48 / fVar66,(float)uVar44 / fVar66);
							fVar66 = (this._n_5__23).z / fVar66;
						}
						(this._n_5__23).x = (float)(int)uVar47;
						(this._n_5__23).y = (float)(int)((ulong)uVar47 >> 0x20);
						(this._n_5__23).z = fVar66;
						pWVar25 =  func_0x02600adc(Wardraft_CargoPlane_ArsenalMirrorPanel_View___TypeInfo,3);
						if (pWVar25 != null) {
							uVar22 = (uint)pWVar25.Length;
							if ((uVar22 < 2) || (pWVar25[1] = 1, uVar22 == 2)) {
		code_r0x02a69864:
								ThrowIndexOutOfRangeException();
							}
							pWVar25[2] = 2;
							this.__7__wrap23 = pWVar25;
							func_0x026009b8(&this.__7__wrap23);
							uVar22 = 0;
							this.__7__wrap24 = 0;
		code_r0x02a686e4:
							pWVar25 = this.__7__wrap23;
							if (pWVar25 != null) {
								uVar27 = (uint)pWVar25.Length;
								if ((int)uVar22 < (int)uVar27) {
									if (uVar27 <= uVar22) goto code_r0x02a69864;
									iVar4 = pWVar25[(int)uVar22];
									this._v_5__26 = iVar4;
									pWVar26 = this._panel_5__16;
									if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabId(iVar4);
									if (pWVar26 != null) {
										Wardraft_CargoPlane_ArsenalMirrorPanel.TestPress(pWVar26,iVar4);
										pWVar5 = Wardraft_Dev_MenuHandPoseTest_TypeInfo;
										if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
											pWVar5 = func_0x02600b6c();
										}
										pSVar14 = Wardraft_Dev_MenuHandPoseTest.Settle(pWVar5);
										this.__2__current = pSVar14;
										func_0x026009b8(&this.__2__current,pSVar14);
										iVar4 = 5;
										break;
									}
								}
								else {
									this.__7__wrap23 = 0x0;
									func_0x026009b8(&this.__7__wrap23,0);
									if (this._panel_5__16 != null) {
										Wardraft_CargoPlane_ArsenalMirrorPanel.CloseImmediate(this._panel_5__16);
										if ((Wardraft_CargoPlane_ArsenalMirror_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_ArsenalMirror.TestOnPlatform = false;
										(this._eye_5__20).z = 0.0;
										(this._eye_5__20).x = 0.0;
										(this._eye_5__20).y = 0.0;
										*(undefined8 *)&(this._c_5__22).z = 0;
										(this._n_5__23).y = 0.0;
										(this._n_5__23).z = 0.0;
										(this._c_5__22).x = 0.0;
										(this._c_5__22).y = 0.0;
		code_r0x02a687cc:
										ppWVar29 = &this._lb_5__17;
										*ppWVar29 = 0x0;
										func_0x026009b8(ppWVar29,0);
										if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										__this_03 =  Wardraft_Match_Leaderboard.All;
										if (__this_03 != null) {
											System_Collections_Generic_List<object>.GetEnumerator(auStack_d8, __this_03,  Method_System_Collections_Generic_List<Leaderboard>_GetEnumerator__);
											SStack_c0._current = CONCAT44(fStack_c4,fStack_c8);
											SStack_c0._index = (int)(float)uStack_d0;
											SStack_c0._version = (int)uStack_d0._4_4_;
											SStack_c0._list = auStack_d8;
											while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_MoveNext__), pIVar16 = SStack_c0._current, bVar1) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar1 = UnityEngine_Object.op_Inequality(pIVar16,null);
												if (bVar1) {
													bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar16);
													if ((bVar1) && (*(bool *)((long)pIVar16 + 0x150) != false)) {
														*ppWVar29 = pIVar16;
														func_0x026009b8(ppWVar29,pIVar16);
													}
												}
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_Dispose__);
											pWVar33 = *ppWVar29;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Equality(pWVar33,null);
											if (bVar1) {
												if (__this_00 != null) {
													Wardraft_Dev_MenuHandPoseTest.Check(__this_00,false,"B plane board missing",in_x3);
		code_r0x02a688fc:
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar11 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<AttachmentStation>__);
													ppWVar30 = &this._seq_5__18;
													*ppWVar30 = pWVar11;
													func_0x026009b8(ppWVar30,pWVar11);
													bVar1 = UnityEngine_Object.op_Inequality(*ppWVar30, 0x0);
													pWVar20 = 0x0;
													if (bVar1) {
														if (*ppWVar30 == null) goto code_r0x02a69860;
														pWVar20 = (*ppWVar30).ui;
													}
													ppWVar35 = &this._sui_5__19;
													*ppWVar35 = pWVar20;
													func_0x026009b8(ppWVar35);
													pWVar11 = this._seq_5__18;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar1 = UnityEngine_Object.op_Inequality(pWVar11, 0x0);
													if (bVar1) {
														pWVar20 = *ppWVar35;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar1 = UnityEngine_Object.op_Inequality(pWVar20, 0x0);
														if (bVar1) {
															if ((*ppWVar30 != null) && (pUVar13 = UnityEngine_Component.get_transform(*ppWVar30), pUVar13 != null)) {
																UVar75 = UnityEngine_Transform.get_position(pUVar13);
																UVar76 = UnityEngine_Transform.get_forward(pUVar13);
																pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
																uVar45 = (pUVar23.upVector).x;
																uVar49 = (pUVar23.upVector).y;
																fVar66 = (pUVar23.upVector).z;
																(this._n_5__23).x = UVar75.x + UVar76.x * 0.9 + (float)uVar45;
																(this._n_5__23).y = UVar75.y + UVar76.y * 0.9 + (float)uVar49;
																(this._n_5__23).z = UVar75.z + UVar76.z * 0.9 + fVar66;
																pUVar12 = UnityEngine_Camera.get_main();
																if ((pUVar12 != null) && (pUVar13 = UnityEngine_Component.get_transform(pUVar12), pUVar13 != null)) {
																	UnityEngine_Transform.set_position(pUVar13,this._n_5__23);
																	if (this._seq_5__18 != null) {
																		Wardraft_CargoPlane_AttachmentStation.TestDeployNow(this._seq_5__18);
																		__this_04 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
																		UnityEngine_WaitForSecondsRealtime.ctor(__this_04,3.5);
																		this.__2__current = __this_04;
																		func_0x026009b8(&this.__2__current,__this_04);
																		iVar4 = 0x12;
																		break;
																	}
																}
															}
															goto code_r0x02a69860;
														}
													}
													if ((__this_00 != null) && (__this_00.r != null)) {
														System_Text_StringBuilder.AppendLine(__this_00.r,"  (no attachment station in this scene: skipped)");
														pMVar21 = extraout_x1_02;
		code_r0x02a68b0c:
														Wardraft_Dev_MenuHandPoseTest.SaveSheet(__this_00,pMVar21);
														if (__this_00.gp != null) {
															UnityEngine_Behaviour.set_enabled(__this_00.gp,this._gpWas_5__2);
															pUVar31 = this._tpd_5__12;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar1 = UnityEngine_Object.op_Inequality(pUVar31, 0x0);
															if (bVar1) {
																if (this._tpd_5__12 == null) goto code_r0x02a69860;
																UnityEngine_Behaviour.set_enabled(this._tpd_5__12, this._tpdWas_5__13);
															}
															pUVar32 = this._gpRb_5__10;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar1 = UnityEngine_Object.op_Inequality(pUVar32,null);
															if (bVar1) {
																if (this._gpRb_5__10 == null) goto code_r0x02a69860;
																UnityEngine_Rigidbody.set_isKinematic(this._gpRb_5__10,this._kinWas_5__11);
															}
															if (this._headT_5__3 != null) {
																UnityEngine_Transform.set_localPosition(this._headT_5__3,this._headLp_5__4);
																if (this._headT_5__3 != null) {
																	UnityEngine_Transform.set_localRotation(this._headT_5__3,this._headLr_5__5);
																	if ((__this_00.gp != null) && (pUVar13 = __this_00.gp.leftHandTransform, pUVar13 != null)) {
																		UnityEngine_Transform.set_localPosition(pUVar13,this._lLp_5__6);
																		if ((__this_00.gp != null) && (pUVar13 = __this_00.gp.leftHandTransform, pUVar13 != null)) {
																			UnityEngine_Transform.set_localRotation(pUVar13,this._lLr_5__8);
																			if ((__this_00.gp != null) && (pUVar13 = __this_00.gp.rightHandTransform, pUVar13 != null)) {
																				UnityEngine_Transform.set_localPosition(pUVar13,this._rLp_5__7);
																				if ((__this_00.gp != null) && (pUVar13 = __this_00.gp.rightHandTransform, pUVar13 != null)) {
																					UnityEngine_Transform.set_localRotation(pUVar13,this._rLr_5__9);
																					pUVar32 = this._go_5__14;
																					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					UnityEngine_Object.Destroy(pUVar32);
																					UnityEngine_Object.Destroy(this._go2_5__15);
																					pSVar14 = Wardraft_Dev_MenuHandPoseTest.Finish(__this_00,method_03);
																					this.__2__current = pSVar14;
																					func_0x026009b8(&this.__2__current,pSVar14);
																					iVar4 = 0x14;
																					break;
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
											else {
												pUVar12 = UnityEngine_Camera.get_main();
												if (pUVar12 != null) {
													pUVar13 = UnityEngine_Component.get_transform(pUVar12);
													UVar77 = UnityEngine_Quaternion.LookRotation(UnityEngine_Vector3. forwardVector);
													if (pUVar13 != null) {
														position.z = 2.0;
														position.x = 0.0;
														position.y = 1.1;
														UnityEngine_Transform.SetPositionAndRotation(pUVar13,position,UVar77);
														if (*ppWVar29 != null) {
															if ((*ppWVar29).open != false) {
																if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard. TestMenuPresses + 1;
																this.__2__current = 0x0;
																func_0x026009b8(&this.__2__current,0);
																iVar4 = 9;
																break;
															}
		code_r0x02a68d98:
															handle = Wardraft_Match_Leaderboard_var;
															if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
															if (pSVar15 != null) {
																left =  (*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,"followInit",0x24, (pSVar15.klass.vtable)._87_unknown.method);
																bVar1 = System_Reflection_FieldInfo.op_Inequality(left,null);
																if (bVar1) {
																	pWVar33 = this._lb_5__17;
																	auStack_d8 = (undefined1  [8]) ((ulong)auStack_d8 & 0xffffffffffffff00);
																	pIVar16 = func_0x02600b74(bool_TypeInfo,auStack_d8);
																	if (left == null) goto code_r0x02a69860;
																	System_Reflection_FieldInfo.SetValue(left,pWVar33,pIVar16);
																}
																if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard. TestMenuPresses + 1;
																this.__2__current = 0x0;
																func_0x026009b8(&this.__2__current,0);
																iVar4 = 0xb;
																break;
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
		code_r0x02a69860:
			ThrowNullReferenceException();
		case 5:
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<MirrorSkinPreview>__);
			if (pSVar8 == null) goto code_r0x02a69860;
			uVar22 = (uint)pSVar8.Length;
			if (0 < (int)uVar22) {
				uVar27 = 0;
				do {
					if (uVar22 <= uVar27) goto code_r0x02a69864;
					if (pSVar8[(int)uVar27] == null) goto code_r0x02a69860;
					Wardraft_CargoPlane_MirrorSkinPreview.Hide(pSVar8[(int)uVar27]);
					uVar22 = (uint)pSVar8.Length;
					uVar27 = uVar27 + 1;
				} while ((int)uVar27 < (int)uVar22);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 6;
			break;
		case 6:
			this.__1__state = -1;
			auStack_d8 = (undefined1  [8])Wardraft_CargoPlane_ArsenalMirrorPanel_View_TypeInfo;
			uStack_d0._0_4_ = -NAN;
			uStack_d0._4_4_ = -NAN;
			fStack_c8 = (float)this._v_5__26;
			pSVar6 = System_Enum.ToString(auStack_d8);
			pMVar21 = 0x0;
			pSVar6 = System_String.Concat("mirror ",pSVar6);
			if ((this._panel_5__16 == null) || (__this_02 =  UnityEngine_Component.get_transform(this._panel_5__16), __this_00 == null)) goto code_r0x02a69860;
			UVar76 = this._c_5__22;
			UVar75 = this._eye_5__20;
			pSVar7 = Wardraft_Dev_MenuHandPoseTest.PanelButtons(__this_02,this._panel_5__16,pMVar21);
			SStack_f0.value.w = 0.0;
			SStack_f0.hasValue = false;
			SStack_f0._1_3_ = 0;
			SStack_f0.value.x = 0.0;
			SStack_f0.value.y = 0.0;
			SStack_f0.value.z = 0.0;
			pSVar14 = Wardraft_Dev_MenuHandPoseTest.PoseRun(__this_00,pSVar6,__this_02,UVar75,UVar76,pSVar7, this._panel_5__16,in_x5,&SStack_f0,in_x7);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar4 = 7;
			break;
		case 7:
			this.__1__state = -1;
			pWVar26 = this._panel_5__16;
			if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			iVar3 = Wardraft_Dev_MenuHandPoseTest.SubCount(pWVar26,method);
			iVar4 = 0;
			this._subs_5__27 = iVar3;
			this._s_5__28 = 0;
			goto code_r0x02a67ed4;
		case 8:
			this.__1__state = -1;
			auStack_d8 = (undefined1  [8])Wardraft_CargoPlane_ArsenalMirrorPanel_View_TypeInfo;
			uStack_d0._0_4_ = -NAN;
			uStack_d0._4_4_ = -NAN;
			fStack_c8 = (float)this._v_5__26;
			pSVar6 = System_Enum.ToString(auStack_d8);
			in_x3 = System_Int32.ToString((int)this + 0x11c);
			pSVar6 = System_String.Concat("mirror ",pSVar6," sub ",in_x3);
			if ((this._panel_5__16 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._panel_5__16), __this_00 == null)) goto code_r0x02a69860;
			Wardraft_Dev_MenuHandPoseTest.LabelCheck(__this_00,pSVar6,pUVar13,this._eye_5__20,this._c_5__22,in_x3);
			iVar3 = this._subs_5__27;
			iVar4 = this._s_5__28 + 1;
			this._s_5__28 = iVar4;
		code_r0x02a67ed4:
			if (iVar4 < iVar3) {
				pWVar26 = this._panel_5__16;
				if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubId(iVar4);
				if (pWVar26 == null) goto code_r0x02a69860;
				Wardraft_CargoPlane_ArsenalMirrorPanel.TestPress(pWVar26,iVar4);
				pWVar5 = Wardraft_Dev_MenuHandPoseTest_TypeInfo;
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_MenuHandPoseTest.Settle(pWVar5);
				this.__2__current = pSVar14;
				func_0x026009b8(&this.__2__current,pSVar14);
				iVar4 = 8;
				break;
			}
			lVar9 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,5);
			uVar67 = (this._eye_5__20).x;
			uVar68 = (this._eye_5__20).y;
			fVar66 = (this._eye_5__20).z;
			if (lVar9 == 0) goto code_r0x02a69860;
			uVar22 = (uint)*(undefined8 *)(lVar9 + 0x18);
			if (uVar22 == 0) goto code_r0x02a69864;
			pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar50 = (pUVar23.downVector).x;
			uVar52 = (pUVar23.downVector).y;
			fVar69 = (pUVar23.downVector).z;
			*(ulong *)(lVar9 + 0x20) = CONCAT44((float)uVar68 + (float)uVar52 * 0.55,(float)uVar67 + (float)uVar50 * 0.55);
			*(float *)(lVar9 + 0x28) = fVar66 + fVar69 * 0.55;
			if (uVar22 == 1) goto code_r0x02a69864;
			fVar66 = (this._eye_5__20).z;
			*(undefined8 *)(lVar9 + 0x2c) = *(undefined8 *)&this._eye_5__20;
			*(float *)(lVar9 + 0x34) = fVar66;
			fVar66 = (this._eye_5__20).x;
			fVar69 = (this._eye_5__20).y;
			fVar70 = (this._eye_5__20).z;
			if (cRam0000000005e09137 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
				uVar22 = (uint)*(undefined8 *)(lVar9 + 0x18);
			}
			if (uVar22 < 3) goto code_r0x02a69864;
			fVar63 = (this._n_5__23).x;
			fVar64 = (this._n_5__23).y;
			fVar71 = (this._n_5__23).z;
			pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar65 = (pUVar23.upVector).x;
			fVar46 = (pUVar23.upVector).y;
			fVar72 = (pUVar23.upVector).z;
			*(float *)(lVar9 + 0x38) = fVar66 + (fVar46 * fVar71 - fVar72 * fVar64) * 0.5;
			*(float *)(lVar9 + 0x3c) = fVar69 + (fVar72 * fVar63 - fVar65 * fVar71) * 0.5;
			*(float *)(lVar9 + 0x40) = fVar70 + (fVar65 * fVar64 - fVar46 * fVar63) * 0.5;
			if (uVar22 < 4) goto code_r0x02a69864;
			fVar66 = (this._n_5__23).x;
			fVar69 = (this._n_5__23).y;
			fVar70 = (this._n_5__23).z;
			fVar64 = (this._eye_5__20).y;
			fVar63 = (this._eye_5__20).z;
			pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar71 = (pUVar23.upVector).x;
			fVar65 = (pUVar23.upVector).y;
			fVar46 = (pUVar23.upVector).z;
			*(float *)(lVar9 + 0x44) = (this._eye_5__20).x - (fVar65 * fVar70 - fVar46 * fVar69) * 0.5;
			*(float *)(lVar9 + 0x48) = fVar64 - (fVar46 * fVar66 - fVar71 * fVar70) * 0.5;
			*(float *)(lVar9 + 0x4c) = fVar63 - (fVar71 * fVar69 - fVar65 * fVar66) * 0.5;
			if (uVar22 == 4) goto code_r0x02a69864;
			fVar69 = (this._n_5__23).z;
			uVar58 = (this._n_5__23).x;
			uVar59 = (this._n_5__23).y;
			fVar66 = (this._c_5__22).z;
			uVar53 = (this._c_5__22).x;
			uVar56 = (this._c_5__22).y;
			*(ulong *)(lVar9 + 0x50) = CONCAT44((float)uVar56 + (float)uVar59 * 0.45,(float)uVar53 + (float)uVar58 * 0.45);
			*(float *)(lVar9 + 0x58) = fVar66 + fVar69 * 0.45;
			lVar10 = func_0x02600adc(string___TypeInfo,5);
			if (lVar10 == 0) goto code_r0x02a69860;
			if (*(int *)(lVar10 + 0x18) == 0) goto code_r0x02a69864;
			*(undefined8 *)(lVar10 + 0x20) = "crouched";
			func_0x026009b8((undefined8 *)(lVar10 + 0x20));
			if (*(uint *)(lVar10 + 0x18) < 2) goto code_r0x02a69864;
			*(undefined8 *)(lVar10 + 0x28) = "standing";
			func_0x026009b8((undefined8 *)(lVar10 + 0x28));
			if (*(uint *)(lVar10 + 0x18) < 3) goto code_r0x02a69864;
			*(undefined8 *)(lVar10 + 0x30) = "left";
			func_0x026009b8((undefined8 *)(lVar10 + 0x30));
			if (*(uint *)(lVar10 + 0x18) < 4) goto code_r0x02a69864;
			*(undefined8 *)(lVar10 + 0x38) = "right";
			func_0x026009b8((undefined8 *)(lVar10 + 0x38));
			if (*(uint *)(lVar10 + 0x18) < 5) goto code_r0x02a69864;
			*(System_String_o **)(lVar10 + 0x40) = "close";
			func_0x026009b8();
			if (0 < *(int *)(lVar9 + 0x18)) {
				uVar42 = 0;
				pfVar43 = (float *)(lVar9 + 0x28);
				do {
					auStack_d8 = (undefined1  [8])Wardraft_CargoPlane_ArsenalMirrorPanel_View_TypeInfo;
					uStack_d0._0_4_ = -NAN;
					uStack_d0._4_4_ = -NAN;
					fStack_c8 = (float)this._v_5__26;
					pSVar6 = System_Enum.ToString(auStack_d8);
					if (*(uint *)(lVar10 + 0x18) <= uVar42) goto code_r0x02a69864;
					in_x3 = *(System_String_o **)(lVar10 + 0x20 + uVar42 * 8);
					pSVar6 = System_String.Concat("mirror ",pSVar6," head ",in_x3);
					if (this._panel_5__16 == null) goto code_r0x02a69860;
					pUVar13 = UnityEngine_Component.get_transform(this._panel_5__16);
					if (*(uint *)(lVar9 + 0x18) <= uVar42) goto code_r0x02a69864;
					if (__this_00 == null) goto code_r0x02a69860;
					eye.z = *pfVar43;
					eye.x = pfVar43[-2];
					eye.y = pfVar43[-1];
					Wardraft_Dev_MenuHandPoseTest.LabelCheck(__this_00,pSVar6,pUVar13,eye,this._c_5__22,in_x3);
					uVar42 = uVar42 + 1;
					pfVar43 = pfVar43 + 3;
				} while ((long)uVar42 < (long)*(int *)(lVar9 + 0x18));
			}
			uVar22 = this.__7__wrap24 + 1;
			this.__7__wrap24 = uVar22;
			goto code_r0x02a686e4;
		case 9:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 10;
			break;
		case 10:
			this.__1__state = -1;
			goto code_r0x02a68d98;
		case 0xb:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0xc;
			break;
		case 0xc:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0xd;
			break;
		case 0xd:
			this.__1__state = -1;
			pWVar5 = Wardraft_Dev_MenuHandPoseTest_TypeInfo;
			if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
				pWVar5 = func_0x02600b6c();
			}
			pSVar14 = Wardraft_Dev_MenuHandPoseTest.Settle(pWVar5);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar4 = 0xe;
			break;
		case 0xe:
			this.__1__state = -1;
			if ((this._lb_5__17 == null) || (__this_00 == null)) goto code_r0x02a69860;
			Wardraft_Dev_MenuHandPoseTest.Check(__this_00,this._lb_5__17.open,"B plane board open",in_x3);
			Wardraft_Dev_MenuHandPoseTest.Audit(__this_00,method_00);
			if ((this._lb_5__17 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._lb_5__17), pUVar13 == null)) goto code_r0x02a69860;
			pUVar13 = UnityEngine_Transform.Find(pUVar13,"[Leaderboard]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar1) {
				if (pUVar13 == null) goto code_r0x02a69860;
				pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar13,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
			}
			else {
				pSVar8 = func_0x02600adc(UnityEngine_Renderer___TypeInfo,0);
			}
			if (pSVar8 == null) goto code_r0x02a69860;
			uVar22 = (uint)pSVar8.Length;
			if ((int)uVar22 < 1) {
				bVar1 = false;
				fVar69 = 0.0;
				fVar66 = 0.0;
				fVar70 = 0.0;
				fVar63 = 0.0;
				fVar71 = 0.0;
				fVar64 = 0.0;
			}
			else {
				bVar1 = false;
				uVar27 = 0;
				fVar64 = 0.0;
				fVar71 = 0.0;
				fVar63 = 0.0;
				fVar70 = 0.0;
				fVar66 = 0.0;
				fVar69 = 0.0;
				do {
					if (uVar22 <= uVar27) goto code_r0x02a69864;
					pUVar39 = pSVar8[(int)uVar27];
					if (pUVar39 == null) goto code_r0x02a69860;
					bVar2 = UnityEngine_Renderer.get_enabled(pUVar39);
					if (bVar2) {
						pUVar17 = UnityEngine_Component.get_gameObject(pUVar39);
						if (pUVar17 == null) goto code_r0x02a69860;
						bVar2 = UnityEngine_GameObject.get_activeInHierarchy(pUVar17);
						if (bVar2) {
							if (bVar1) {
								UnityEngine_Renderer.get_bounds(auStack_d8,pUVar39);
								fVar72 = (float)auStack_d8._0_4_ - uStack_d0._4_4_;
								fVar73 = (float)auStack_d8._4_4_ - fStack_c8;
								fVar74 = (float)uStack_d0 - fStack_c4;
								fVar46 = (float)auStack_d8._0_4_ + uStack_d0._4_4_;
								fVar65 = fVar69 - fVar63;
								if (fVar72 <= fVar69 - fVar63) {
									fVar65 = fVar72;
								}
								fVar51 = (float)auStack_d8._4_4_ + fStack_c8;
								fVar60 = fVar66 - fVar71;
								if (fVar73 <= fVar66 - fVar71) {
									fVar60 = fVar73;
								}
								fVar54 = (float)uStack_d0 + fStack_c4;
								fVar61 = fVar70 - fVar64;
								if (fVar74 <= fVar70 - fVar64) {
									fVar61 = fVar74;
								}
								fVar62 = fVar63 + fVar69;
								if (fVar63 + fVar69 <= fVar72) {
									fVar62 = fVar72;
								}
								fVar69 = fVar71 + fVar66;
								if (fVar71 + fVar66 <= fVar73) {
									fVar69 = fVar73;
								}
								fVar66 = fVar64 + fVar70;
								if (fVar64 + fVar70 <= fVar74) {
									fVar66 = fVar74;
								}
								fVar63 = (fVar62 - fVar65) * 0.5;
								fVar64 = (fVar69 - fVar60) * 0.5;
								fVar66 = (fVar66 - fVar61) * 0.5;
								fVar69 = (fVar65 + fVar63) - fVar63;
								fVar63 = fVar63 + fVar65 + fVar63;
								fVar70 = (fVar60 + fVar64) - fVar64;
								fVar64 = fVar64 + fVar60 + fVar64;
								fVar65 = (fVar61 + fVar66) - fVar66;
								if (fVar46 <= fVar69) {
									fVar69 = fVar46;
								}
								if (fVar51 <= fVar70) {
									fVar70 = fVar51;
								}
								if (fVar54 <= fVar65) {
									fVar65 = fVar54;
								}
								fVar66 = fVar66 + fVar61 + fVar66;
								if (fVar63 <= fVar46) {
									fVar63 = fVar46;
								}
								if (fVar64 <= fVar51) {
									fVar64 = fVar51;
								}
								if (fVar66 <= fVar54) {
									fVar66 = fVar54;
								}
								fVar63 = (fVar63 - fVar69) * 0.5;
								fVar71 = (fVar64 - fVar70) * 0.5;
								fVar64 = (fVar66 - fVar65) * 0.5;
								fVar66 = fVar70 + fVar71;
								fVar69 = fVar69 + fVar63;
								fVar70 = fVar65 + fVar64;
							}
							else {
								UnityEngine_Renderer.get_bounds(auStack_d8,pUVar39);
								fVar66 = (float)auStack_d8._4_4_;
								fVar69 = (float)auStack_d8._0_4_;
								fVar70 = (float)uStack_d0;
								fVar63 = uStack_d0._4_4_;
								fVar64 = fStack_c4;
								fVar71 = fStack_c8;
							}
							bVar1 = true;
						}
					}
					uVar22 = (uint)pSVar8.Length;
					uVar27 = uVar27 + 1;
				} while ((int)uVar27 < (int)uVar22);
			}
			pUVar12 = UnityEngine_Camera.get_main();
			if ((pUVar12 == null) || (__this_05 = UnityEngine_Component.get_transform(pUVar12), __this_05 == null)) goto code_r0x02a69860;
			UVar75 = UnityEngine_Transform.get_position(__this_05);
			if (bVar1) {
				pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
				System_Collections_Generic_List<Vector3>.ctor(pSVar7, Method_System_Collections_Generic_List<Vector3>__ctor__);
				if (pSVar7 != null) {
					iVar4 = 0;
					do {
						pMVar21 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pUVar24 = pSVar7._items;
						fVar46 = ((float)iVar4 + 0.5) * 0.125;
						fVar65 = fVar46;
						if (1.0 < fVar46) {
							fVar65 = 1.0;
						}
						if (fVar46 < 0.0) {
							fVar65 = 0.0;
						}
						pSVar7._version = pSVar7._version + 1;
						if (pUVar24 == null) goto code_r0x02a69860;
						uVar22 = pSVar7._size;
						item.x = (fVar69 - fVar63) + ((fVar63 + fVar69) - (fVar69 - fVar63)) * fVar65;
						item.y = (fVar66 - fVar71) + ((fVar71 + fVar66) - (fVar66 - fVar71)) * fVar65;
						item.z = (fVar70 - fVar64) + ((fVar64 + fVar70) - (fVar70 - fVar64)) * fVar65;
						if (uVar22 < (uint)pUVar24.Length) {
							pSVar7._size = uVar22 + 1;
							pUVar24[(int)uVar22].x = item.x;
							pUVar24[(int)uVar22].y = item.y;
							pUVar24[(int)uVar22].z = item.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70));
						}
						iVar4 = iVar4 + 1;
					} while (iVar4 != 8);
					UVar77 = UnityEngine_Quaternion.LookRotation(UnityEngine_Vector3.forwardVector);
					auStack_d8 = (undefined1  [8])0x0;
					uStack_d0._0_4_ = 0.0;
					uStack_d0._4_4_ = 0.0;
					fStack_c8 = 0.0;
					System_Nullable<Quaternion>.ctor(auStack_d8,UVar77, Method_System_Nullable<Quaternion>__ctor__);
					apSStack_110[1] = uStack_d0;
					apSStack_110[0] = auStack_d8;
					fStack_100 = fStack_c8;
					c.y = fVar66;
					c.x = fVar69;
					c.z = fVar70;
					pSVar14 = Wardraft_Dev_MenuHandPoseTest.PoseRun(__this_00,"plane board",pUVar13,UVar75,c,pSVar7, 0x0,in_x5, apSStack_110,in_x7);
					this.__2__current = pSVar14;
					func_0x026009b8(&this.__2__current,pSVar14);
					iVar4 = 0xf;
					break;
				}
				goto code_r0x02a69860;
			}
			goto code_r0x02a6924c;
		case 0xf:
			this.__1__state = -1;
		code_r0x02a6924c:
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard.TestMenuPresses + 1;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0x10;
			break;
		case 0x10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0x11;
			break;
		case 0x11:
			this.__1__state = -1;
			goto code_r0x02a688fc;
		case 0x12:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_MenuHandPoseTest.Audit(__this_00,method);
				if ((this._sui_5__19 != null) && (pUVar13 = UnityEngine_Component.get_transform(this._sui_5__19), pUVar13 != null)) {
					UVar75 = UnityEngine_Transform.get_position(pUVar13);
					if (this._sui_5__19 != null) {
						pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar66 = UVar75.z + (pUVar23.upVector).z * 0.1;
						fVar69 = UVar75.y + (pUVar23.upVector).y * 0.1;
						fVar70 = UVar75.x + (pUVar23.upVector).x * 0.1;
						pUVar13 = UnityEngine_Component.get_transform(this._sui_5__19);
						UVar75.y = fVar69;
						UVar75.x = fVar70;
						UVar75.z = fVar66;
						Wardraft_Dev_MenuHandPoseTest.LabelCheck(__this_00,"station",pUVar13,this._n_5__23,UVar75, in_x3);
						pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
						System_Collections_Generic_List<Vector3>.ctor(pSVar7, Method_System_Collections_Generic_List<Vector3>__ctor__);
						if ((this._sui_5__19 != null) && (pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(this._sui_5__19,  Method_UnityEngine_Component_GetComponentsInChildren<TextMeshPro>__), pSVar8 != null)) {
							uVar22 = (uint)pSVar8.Length;
							if (0 < (int)uVar22) {
								uVar27 = 0;
								do {
									if (uVar22 <= uVar27) goto code_r0x02a69864;
									if ((pSVar8[(int)uVar27] == null) || (pUVar13 = TMPro_TextMeshPro.get_transform(pSVar8[(int)uVar27]), pUVar13 == null)) goto code_r0x02a69860;
									UVar75 = UnityEngine_Transform.get_position(pUVar13);
									pMVar21 = Method_System_Collections_Generic_List<Vector3>_Add__;
									if (pSVar7 == null) goto code_r0x02a69860;
									pUVar24 = pSVar7._items;
									pSVar7._version = pSVar7._version + 1;
									if (pUVar24 == null) goto code_r0x02a69860;
									uVar22 = pSVar7._size;
									if (uVar22 < (uint)pUVar24.Length) {
										pSVar7._size = uVar22 + 1;
										pUVar24[(int)uVar22].x = UVar75.x;
										pUVar24[(int)uVar22].y = UVar75.y;
										pUVar24[(int)uVar22].z = UVar75.z;
									}
									else {
										System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,UVar75, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70));
									}
									uVar22 = (uint)pSVar8.Length;
									uVar27 = uVar27 + 1;
								} while ((int)uVar27 < (int)uVar22);
							}
							if (this._sui_5__19 != null) {
								pUVar13 = UnityEngine_Component.get_transform(this._sui_5__19);
								if (this._seq_5__18 != null) {
									UVar75 = this._n_5__23;
									UnityEngine_Component.get_transform(this._seq_5__18);
									SStack_128.hasValue = false;
									SStack_128._1_3_ = 0;
									SStack_128.value.x = 0.0;
									SStack_128.value.y = 0.0;
									SStack_128.value.z = 0.0;
									SStack_128.value.w = 0.0;
									UVar76.y = fVar69;
									UVar76.x = fVar70;
									UVar76.z = fVar66;
									pSVar14 = Wardraft_Dev_MenuHandPoseTest.PoseRun(__this_00,"station",pUVar13,UVar75,UVar76,pSVar7, 0x0,in_x5, &SStack_128,in_x7);
									this.__2__current = pSVar14;
									func_0x026009b8(&this.__2__current,pSVar14);
									iVar4 = 0x13;
									break;
								}
							}
						}
					}
				}
			}
			goto code_r0x02a69860;
		case 0x13:
			this.__1__state = -1;
			if (this._seq_5__18 == null) goto code_r0x02a69860;
			Wardraft_CargoPlane_AttachmentStation.TestClose(this._seq_5__18);
			(this._n_5__23).x = 0.0;
			(this._n_5__23).y = 0.0;
			(this._n_5__23).z = 0.0;
			pMVar21 = extraout_x1_01;
			if (__this_00 == null) goto code_r0x02a69860;
			goto code_r0x02a68b0c;
		}
		this.__1__state = iVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuHandPoseTest_<Test>d__24_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MenuHandPoseTest : MonoBehaviour // TypeDefIndex: 1272
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28
	private const int Size = 512;
	private int spareLayer; // 0x2C
	private Camera cam; // 0x30
	private Camera sheetCam; // 0x38
	private Player gp; // 0x40
	private readonly List<Texture2D> sheet; // 0x48
	private readonly List<string> sheetNames; // 0x50

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MenuHandPoseTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MenuHandPoseTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo,method);
		}
		Wardraft_Dev_MenuHandPoseTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MenuHandPoseTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MenuHandPoseTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo,method);
		}
		Wardraft_Dev_MenuHandPoseTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MenuHandPoseTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo,method);
		}
		Wardraft_Dev_MenuHandPoseTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_MenuHandPoseTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo);
				}
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MenuHandPoseTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_MenuHandPoseTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MenuHandPoseTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MenuHandPoseTest.Test(this,method);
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

	[IteratorStateMachine(typeof(MenuHandPoseTest.<Test>d__24))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MenuHandPoseTest_<Test>d__24_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(MenuHandPoseTest.<Finish>d__25))]
	private IEnumerator Finish()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MenuHandPoseTest_<Finish>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(MenuHandPoseTest.<Settle>d__26))]
	private static IEnumerator Settle()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_MenuHandPoseTest_<Settle>d__26_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	private List<MenuHandPoseTest.Pose> Poses(Vector3 eye, Vector3 c, List<Vector3> buttons)
	{
		int iVar1;
		System_String_o **ppSVar2;
		int iVar3;
		System_Collections_Generic_List_MenuHandPoseTest_Pose__o *__this_00;
		System_String_o *pSVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		undefined4 uVar6;
		float fVar7;
		undefined4 uVar8;
		ulong uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		undefined8 uVar12;
		undefined4 uVar13;
		ulong uVar14;
		undefined8 uVar15;
		undefined8 uVar16;
		undefined8 uVar17;
		undefined8 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		ulong uVar22;
		undefined8 uVar23;
		ulong uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined8 uStack_f0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		System_Collections_Generic_List_MenuHandPoseTest_Pose__o *pSStack_a8;

		fVar30 = c.z;
		fVar28 = c.y;
		fVar26 = c.x;
		uStack_b0 = 0;
		uStack_d8 = 0;
		fStack_c4 = 0.0;
		uStack_b8 = 0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		uStack_d0 = eye._0_8_;
		fStack_c8 = eye.z;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<MenuHandPoseTest_Pose>_TypeInfo);
		System_Collections_Generic_List<MenuHandPoseTest_Pose>.ctor(__this_00,  Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>__ctor__);
		pSStack_a8 = __this_00;
		func_0x026009b8(&pSStack_a8,__this_00);
		fVar33 = fVar30 - fStack_c8;
		uStack_b0 = CONCAT44(uStack_b0._4_4_,fVar33);
		fVar34 = fVar26 - (float)uStack_d0;
		uStack_b8 = (ulong)(uint)fVar34;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar33 = SQRT(fVar33 * fVar33 + fVar34 * fVar34 + 0.0);
		if (fVar33 <= 1e-05) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar9._0_4_ = (pUVar5.zeroVector).x;
			uVar9._4_4_ = (pUVar5.zeroVector).y;
			fVar33 = (pUVar5.zeroVector).z;
		}
		else {
			uVar9 = CONCAT44((float)(uStack_b8 >> 0x20) / fVar33,(float)uStack_b8 / fVar33);
			fVar33 = (float)uStack_b0 / fVar33;
		}
		uStack_b0 = CONCAT44(uStack_b0._4_4_,fVar33);
		uStack_b8 = uVar9;
		if (cRam0000000005e09137 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			uVar9 = uStack_b8 & 0xffffffff;
			cRam0000000005e09137 = '\x01';
			fVar34 = uStack_b8._4_4_;
			fVar33 = (float)uStack_b0;
		}
		else {
			fVar34 = (float)(uVar9 >> 0x20);
		}
		fVar7 = uStack_d0._4_4_;
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar25 = (pUVar5.upVector).y;
		fVar29 = (pUVar5.upVector).z;
		fVar31 = (pUVar5.upVector).x;
		fStack_c4 = fVar25 * fVar33 - fVar29 * fVar34;
		fStack_c0 = fVar29 * (float)uVar9 - fVar31 * fVar33;
		fStack_bc = fVar31 * fVar34 - fVar25 * (float)uVar9;
		if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar35 = 0xbeb33333;
		uVar19 = 0x3e800000;
		uVar13 = uVar35;
		uVar9 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e6147ae,&uStack_d0);
		uVar20 = 0x3e800000;
		uVar6 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe6147ae,&uStack_d0);
		uStack_d8 = uStack_d8 & 0xffffffff00000000;
		if (buttons != null) {
			fVar7 = 0.02 - fVar7;
			uVar36 = (undefined4)uVar9;
			uVar24 = uVar9;
			if (0 < buttons._size) {
				uVar10 = NEON_fmov(0xbe800000,4);
				do {
					pSVar4 = System_Int32.ToString((int)&uStack_d8);
					ppSVar2 = &" L ground";
					if ((uStack_d8 & 1) != 0) {
						ppSVar2 = &" L down";
					}
					pSVar4 = System_String.Concat("point ",pSVar4,*ppSVar2);
					if ((uStack_d8 & 1) == 0) {
						fVar33 = (float)((ulong)uStack_d0 >> 0x20) + fStack_c0 * (float)((ulong)uVar10 >> 0x20) + (float)(uStack_b8 >> 0x20) * 0.2 + fVar7;
						uStack_f0 = CONCAT44(fVar33,(float)uStack_d0 + fStack_c4 * (float)uVar10 + (float)uStack_b8 * 0.2 + 0.0);
						uVar22 = (ulong)(uint)(fStack_c8 + fStack_bc * -0.25 + (float)uStack_b0 * 0.2 + 0.0);
						uVar14 = (ulong)(uint)fVar33;
					}
					else {
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar14 = 0xbf19999a;
						uVar22 = 0x3d4ccccd;
						uStack_f0 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe4ccccd,0xbf19999a,0x3d4ccccd,&uStack_d0);
					}
					System_Collections_Generic_List<Vector3>.get_Item(buttons,(int)uStack_d8, Method_System_Collections_Generic_List<Vector3>_get_Item__);
					if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar24 = uVar9 & 0xffffffff;
					Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uStack_f0,uVar14,uVar22,uVar24,uVar13,uVar19,pSVar4,&uStack_d0);
					iVar1 = (int)uStack_d8 + 1;
					uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar1);
				} while (iVar1 < buttons._size);
			}
			fVar29 = fStack_c4 * -0.15;
			fVar21 = (float)uStack_b8;
			fVar33 = (float)uStack_d0;
			fVar25 = fStack_c8 - fStack_bc * 0.15;
			fVar31 = (float)uStack_b0 * 0.3;
			fVar34 = (float)((ulong)uStack_d0 >> 0x20) + fStack_c0 * -0.15 + (float)(uStack_b8 >> 0x20) * 0.3 + fVar7;
			if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar15 = 0xbe4ccccd;
			uVar11 = 0x3eb33333;
			uVar10 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e800000,0xbe4ccccd,0x3eb33333,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(CONCAT44(fVar34,fVar33 + fVar29 + fVar21 * 0.3 + 0.0),fVar34,fVar25 + fVar31 + 0.0, uVar10,uVar15,uVar11,"L ground R at panel",&uStack_d0);
			fVar29 = fStack_c4 * -0.5;
			fVar21 = (float)uStack_b8;
			fVar33 = (float)uStack_d0;
			fVar25 = fStack_c8 + fStack_bc * -0.5;
			fVar31 = (float)uStack_b0 * 0.6;
			fVar34 = (float)((ulong)uStack_d0 >> 0x20) + fStack_c0 * -0.5 + (float)(uStack_b8 >> 0x20) * 0.6 + fVar7;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(CONCAT44(fVar34,fVar33 + fVar29 + fVar21 * 0.6 + 0.0),fVar34,fVar25 + fVar31 + 0.0, uVar24,uVar13,uVar19,"L ground far",&uStack_d0);
			uVar16 = 0xbeb33333;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe19999a,0xbeb33333,0xbeb33333,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1("L behind back",&uStack_d0);
			uVar10 = uVar16;
			uVar15 = uVar16;
			uVar11 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e19999a,0xbeb33333,0xbeb33333,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,uVar11,uVar10,uVar15,"R behind back",&uStack_d0);
			uVar12 = 0xbe99999a;
			uVar10 = uVar12;
			uVar15 = uVar16;
			uVar8 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe19999a,0xbe99999a,0xbeb33333,&uStack_d0);
			uVar11 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e19999a,0xbe99999a,0xbeb33333,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar8,uVar10,uVar15,uVar11,uVar12,uVar16,"both behind back",&uStack_d0);
			uVar12 = 0x3ee66666;
			uVar16 = 0x3d4ccccd;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe19999a,0x3ee66666,0x3d4ccccd,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1("L above head",&uStack_d0);
			uVar10 = uVar12;
			uVar15 = uVar16;
			uVar8 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe19999a,0x3ee66666,0x3d4ccccd,&uStack_d0);
			uVar11 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e19999a,0x3ee66666,0x3d4ccccd,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar8,uVar10,uVar15,uVar11,uVar12,uVar16,"both above head",&uStack_d0);
			fVar25 = fStack_c8;
			fVar33 = (float)uStack_d0;
			fVar34 = uStack_d0._4_4_;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar10 = NEON_fmov(0x3f400000,4);
			fVar29 = (float)((ulong)uStack_d0 >> 0x20);
			fVar29 = fVar29 + (fVar28 - fVar29) * (float)((ulong)uVar10 >> 0x20) + fStack_c0 * -0.1;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(CONCAT44(fVar29,(float)uStack_d0 + (fVar26 - (float)uStack_d0) * (float)uVar10 + fStack_c4 * -0.1),fVar29, fStack_c8 + (fVar30 - fStack_c8) * 0.75 + fStack_bc * -0.1,uVar36,uVar13,uVar19, "L in front of panel",&uStack_d0);
			fVar29 = (float)((ulong)uStack_d0 >> 0x20);
			fVar29 = fVar29 + (fVar28 - fVar29) * 0.8 + fStack_c0 * 0.12;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20, CONCAT44(fVar29,(float)uStack_d0 + (fVar26 - (float)uStack_d0) * 0.8 + fStack_c4 * 0.12),fVar29, fStack_c8 + (fVar30 - fStack_c8) * 0.8 + fStack_bc * 0.12,"R in front of panel", &uStack_d0);
			fVar29 = (fVar28 - (float)(uStack_b8 >> 0x20) * 0.02) - fStack_c0 * 0.15;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(CONCAT44(fVar29,(fVar26 - (float)uStack_b8 * 0.02) - fStack_c4 * 0.15),fVar29, (fVar30 - (float)uStack_b0 * 0.02) - fStack_bc * 0.15,uVar36,uVar13,uVar19, "L touching panel",&uStack_d0);
			fVar29 = (float)uStack_b8;
			fVar31 = (float)uStack_b0 * 0.02;
			fVar21 = fStack_c4 * 0.15;
			fVar32 = fStack_bc * 0.15;
			fVar27 = (fVar28 - (float)(uStack_b8 >> 0x20) * 0.02) + fStack_c0 * 0.15;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,CONCAT44(fVar27,(fVar26 - fVar29 * 0.02) + fVar21),fVar27, (fVar30 - fVar31) + fVar32,"R touching panel",&uStack_d0);
			fVar29 = fVar26 - (float)uStack_b8 * 0.02;
			fVar31 = fVar28 - uStack_b8._4_4_ * 0.02;
			fVar21 = fVar30 - (float)uStack_b0 * 0.02;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(fVar29 - fStack_c4 * 0.2,fVar31 - fStack_c0 * 0.2,fVar21 - fStack_bc * 0.2, fVar29 + fStack_c4 * 0.2,fVar31 + fStack_c0 * 0.2,fVar21 + fStack_bc * 0.2, "both touching panel",&uStack_d0);
			fVar29 = (fVar28 + (float)(uStack_b8 >> 0x20) * 0.15) - fStack_c0 * 0.1;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(CONCAT44(fVar29,(fVar26 + (float)uStack_b8 * 0.15) - fStack_c4 * 0.1),fVar29, (fVar30 + (float)uStack_b0 * 0.15) - fStack_bc * 0.1,uVar36,uVar13,uVar19, "L behind panel",&uStack_d0);
			fVar29 = fVar28 + (float)(uStack_b8 >> 0x20) * 0.15 + fStack_c0 * 0.1;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20, CONCAT44(fVar29,fVar26 + (float)uStack_b8 * 0.15 + fStack_c4 * 0.1),fVar29, fVar30 + (float)uStack_b0 * 0.15 + fStack_bc * 0.1,"R behind panel",&uStack_d0);
			uVar16 = 0xbf266666;
			uVar18 = 0x3d4ccccd;
			uVar10 = uVar16;
			uVar15 = uVar18;
			uVar8 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe4ccccd,0xbf266666,0x3d4ccccd,&uStack_d0);
			uVar11 = uVar18;
			uVar12 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e4ccccd,0xbf266666,0x3d4ccccd,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar8,uVar10,uVar15,uVar12,uVar16,uVar11,"both down",&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(((float)uStack_d0 - fStack_c4 * 0.25) + (float)uStack_b8 * 0.25 + 0.0, fVar7 + (uStack_d0._4_4_ - fStack_c0 * 0.25) + uStack_b8._4_4_ * 0.25, (fStack_c8 - fStack_bc * 0.25) + (float)uStack_b0 * 0.25 + 0.0, (float)uStack_d0 + fStack_c4 * 0.25 + (float)uStack_b8 * 0.25 + 0.0, fVar7 + uStack_d0._4_4_ + fStack_c0 * 0.25 + uStack_b8._4_4_ * 0.25, fStack_c8 + fStack_bc * 0.25 + (float)uStack_b0 * 0.25 + 0.0,"both on ground", &uStack_d0);
			uVar23 = 0x3e99999a;
			uVar16 = 0xbe800000;
			uVar10 = uVar23;
			uVar11 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e19999a,0xbe800000,0x3e99999a,&uStack_d0);
			uVar17 = 0xbe800000;
			uVar15 = uVar23;
			uVar12 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe19999a,0xbe800000,0x3e99999a,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar11,uVar16,uVar10,uVar12,uVar17,uVar15,"crossed",&uStack_d0);
			uVar10 = uVar18;
			uVar15 = uVar23;
			uVar11 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3e19999a,0x3d4ccccd,0x3e99999a,&uStack_d0);
			uVar12 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe19999a,0x3d4ccccd,0x3e99999a,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar11,uVar10,uVar15,uVar12,uVar18,uVar23,"crossed high",&uStack_d0);
			NEON_fmov(0xc0400000,4);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,uVar36,uVar13,uVar19,"R pointing away",&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,uVar36,uVar13,uVar19,"R pointing at floor",&uStack_d0);
			NEON_fmov(0x40400000,4);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,uVar36,uVar13,uVar19,"R pointing at ceiling",&uStack_d0);
			uVar11 = 0x3df5c28f;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbda3d70a,0,0x3df5c28f,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1("L near face",&uStack_d0);
			uVar15 = 0;
			uVar10 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3da3d70a,0,0x3df5c28f,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,uVar10,uVar15,uVar11,"R near face",&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe800000,0xbf0ccccd,0xbd4ccccd,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1("L at hip",&uStack_d0);
			uVar15 = 0xbdcccccd;
			uVar11 = 0;
			uVar10 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0x3f400000,0xbdcccccd,0,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20,uVar10,uVar15,uVar11,"R side stretch",&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbf400000,0xbdcccccd,0,&uStack_d0);
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1("L side stretch",&uStack_d0);
			fVar26 = SQRT((fVar25 - fVar30) * (fVar25 - fVar30) + (fVar33 - fVar26) * (fVar33 - fVar26) + (fVar34 - fVar28) * (fVar34 - fVar28)) * 0.9;
			fVar28 = (float)((ulong)uStack_d0 >> 0x20) + (float)(uStack_b8 >> 0x20) * fVar26 + fStack_c0 * 0.3;
			Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uVar6,uVar35,uVar20, CONCAT44(fVar28,(float)uStack_d0 + (float)uStack_b8 * fVar26 + fStack_c4 * 0.3), fVar28,fStack_c8 + fVar26 * (float)uStack_b0 + fStack_bc * 0.3,"R far forward", &uStack_d0);
			uStack_d8 = uStack_d8 & 0xffffffff;
			if (pSStack_a8 != null) {
				uVar10 = NEON_fmov(0xbe800000,4);
				do {
					if (0x33 < pSStack_a8._size) {
						return pSStack_a8;
					}
					pSVar4 = System_Int32.ToString((int)&uStack_d8 + 4);
					pSVar4 = System_String.Concat("point again ",pSVar4);
					if ((uStack_d8 & 0x100000000) == 0) {
						if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar24 = 0x3d4ccccd;
						uVar9 = 0xbf19999a;
						uStack_f0 = Wardraft_Dev_MenuHandPoseTest.<Poses>g__L_27_0(0xbe4ccccd,0xbf19999a,0x3d4ccccd,&uStack_d0);
					}
					else {
						fVar26 = (float)((ulong)uStack_d0 >> 0x20) + fStack_c0 * (float)((ulong)uVar10 >> 0x20) + (float)(uStack_b8 >> 0x20) * 0.2 + fVar7;
						uStack_f0 = CONCAT44(fVar26,(float)uStack_d0 + fStack_c4 * (float)uVar10 + (float)uStack_b8 * 0.2 + 0.0);
						uVar24 = (ulong)(uint)(fStack_c8 + fStack_bc * -0.25 + (float)uStack_b0 * 0.2 + 0.0);
						uVar9 = (ulong)(uint)fVar26;
					}
					iVar1 = buttons._size;
					if (0 < iVar1) {
						iVar3 = 0;
						if (iVar1 != 0) {
							iVar3 = uStack_d8._4_4_ / iVar1;
						}
						System_Collections_Generic_List<Vector3>.get_Item(buttons,uStack_d8._4_4_ - iVar3 * iVar1,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
					}
					if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_MenuHandPoseTest.<Poses>g__Add_27_1(uStack_f0,uVar9,uVar24,uVar36,uVar13,uVar19,pSVar4,&uStack_d0);
					uStack_d8 = CONCAT44(uStack_d8._4_4_ + 1,(int)uStack_d8);
				} while (pSStack_a8 != null);
			}
		}
		ThrowNullReferenceException();
	}

	private List<Vector3> PanelButtons(ArsenalMirrorPanel p)
	{
		uint uVar1;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o item_02;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_Vector3__o *__this_00;
		UnityEngine_Vector3_array *pUVar5;
		int iVar6;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o UStack_70;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Vector3_o UStack_50;

		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		iVar6 = 0;
		do {
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.TabId(iVar6);
			if (p == null) goto LAB_02a619f0;
			bVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.LaserButtonPoint(p,iVar4,&UStack_60);
			pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (bVar3) {
				if (__this_00 == null) goto LAB_02a619f0;
				item_01.y = UStack_60.y;
				item_01.x = UStack_60.x;
				item_01.z = UStack_60.z;
				pUVar5 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar5 == null) goto LAB_02a619f0;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pUVar5.Length) {
					__this_00._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = UStack_60.x;
					pUVar5[(int)uVar1].y = UStack_60.y;
					pUVar5[(int)uVar1].z = UStack_60.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_01, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			iVar6 = iVar6 + 1;
		} while (iVar6 != 3);
		iVar6 = 0;
		do {
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.SubId(iVar6);
			bVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.LaserButtonPoint(p,iVar4,&UStack_70);
			pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (bVar3) {
				if (__this_00 == null) goto LAB_02a619f0;
				item_00.y = UStack_70.y;
				item_00.x = UStack_70.x;
				item_00.z = UStack_70.z;
				pUVar5 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar5 == null) goto LAB_02a619f0;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pUVar5.Length) {
					__this_00._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = UStack_70.x;
					pUVar5[(int)uVar1].y = UStack_70.y;
					pUVar5[(int)uVar1].z = UStack_70.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_00, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			iVar6 = iVar6 + 1;
		} while (iVar6 != 6);
		bVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.LaserButtonPoint(p,0x28,&UStack_50);
		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (bVar3) {
			if (__this_00 != null) {
				item_02.y = UStack_50.y;
				item_02.x = UStack_50.x;
				item_02.z = UStack_50.z;
				pUVar5 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar5 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pUVar5.Length) {
						__this_00._size = uVar1 + 1;
						pUVar5[(int)uVar1].x = UStack_50.x;
						pUVar5[(int)uVar1].y = UStack_50.y;
						pUVar5[(int)uVar1].z = UStack_50.z;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item_02, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					goto LAB_02a6192c;
				}
			}
		LAB_02a619f0:
			ThrowNullReferenceException();
		}
		LAB_02a6192c:
		iVar6 = 0;
		do {
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_ArsenalMirrorPanel.TileId(iVar6);
			bVar3 = Wardraft_CargoPlane_ArsenalMirrorPanel.LaserButtonPoint(p,iVar4,&UStack_80);
			pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
			if (bVar3) {
				if (__this_00 == null) goto LAB_02a619f0;
				item.y = UStack_80.y;
				item.x = UStack_80.x;
				item.z = UStack_80.z;
				pUVar5 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar5 == null) goto LAB_02a619f0;
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pUVar5.Length) {
					__this_00._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = UStack_80.x;
					pUVar5[(int)uVar1].y = UStack_80.y;
					pUVar5[(int)uVar1].z = UStack_80.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			iVar6 = iVar6 + 1;
			if (iVar6 == 0xc) {
				return __this_00;
			}
		} while( true );
	}

	private static int SubCount(ArsenalMirrorPanel p)
	{
		bool bVar1;
		int button;
		int iVar2;
		int s;
		UnityEngine_Vector3_o UStack_40;

		iVar2 = 0;
		s = 0;
		UStack_40.z = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		do {
			if ((Wardraft_CargoPlane_ArsenalMirrorPanel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			button = Wardraft_CargoPlane_ArsenalMirrorPanel.SubId(s);
			bVar1 = Wardraft_CargoPlane_ArsenalMirrorPanel.LaserButtonPoint(p,button,&UStack_40);
			if (bVar1) {
				iVar2 = s + 1;
			}
			s = s + 1;
		} while (s != 6);
		return iVar2;
	}

	private void SetHands(MenuHandPoseTest.Pose p)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Quaternion_o value;

		if ((this.gp != null) && (pUVar1 = this.gp.leftHandTransform, pUVar1 != null)) {
			UnityEngine_Transform.set_position(pUVar1,p.l);
			if (this.gp != null) {
				pUVar1 = this.gp.leftHandTransform;
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar8 = (pUVar2.downVector).x;
				uVar9 = (pUVar2.downVector).y;
				fVar7 = (pUVar2.downVector).z;
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				uVar3 = (pUVar2.forwardVector).x;
				uVar4 = (pUVar2.forwardVector).y;
				forward.x = (float)uVar8 + (float)uVar3 * 0.01;
				forward.z = fVar7 + (pUVar2.forwardVector).z * 0.01;
				forward.y = (float)uVar9 + (float)uVar4 * 0.01;
				value = UnityEngine_Quaternion.LookRotation(forward);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_rotation(pUVar1,value);
					if ((this.gp != null) && (pUVar1 = this.gp.rightHandTransform, pUVar1 != null)) {
						UnityEngine_Transform.set_position(pUVar1,p.r);
						fVar7 = (p.aim).x - (p.r).x;
						fVar5 = (p.aim).y - (p.r).y;
						fVar6 = (p.aim).z - (p.r).z;
						if (fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6 < 1e-06) {
							pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar7 = (pUVar2.forwardVector).x;
							fVar5 = (pUVar2.forwardVector).y;
							fVar6 = (pUVar2.forwardVector).z;
						}
						if (this.gp != null) {
							pUVar1 = this.gp.rightHandTransform;
							forward_00.y = fVar5;
							forward_00.x = fVar7;
							forward_00.z = fVar6;
							UnityEngine_Quaternion.LookRotation(forward_00);
							if (pUVar1 != null) {
								if (pcRam0000000005e1b348 == (code *)0x0) {
									pcRam0000000005e1b348 = (code *)func_0x026009d0(&UNK_0118d6df /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b348)(pUVar1,&stack0xffffffffffffffd0);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MenuHandPoseTest.<PoseRun>d__31))]
	private IEnumerator PoseRun(string label, Transform root, Vector3 eye, Vector3 c, List<Vector3> buttons, ArsenalMirrorPanel panel, Transform staticHolo, Nullable<Quaternion> headRot)
	{
		System_Collections_IEnumerator_o *__this_00;
		System_Collections_IEnumerator_c *pSVar1;
		void *pvVar2;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MenuHandPoseTest_<PoseRun>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[4].monitor = label;
		func_0x026009b8(&__this_00[4].monitor,label);
		__this_00[4].klass = root;
		func_0x026009b8(__this_00 + 4,root);
		*(float *)&__this_00[1].field_0x10 = eye.x;
		*(float *)&__this_00[1].field_0x14 = eye.y;
		*(float *)&__this_00[2].klass = eye.z;
		*(float *)((long)&__this_00[2].klass + 4) = c.x;
		*(float *)&__this_00[2].monitor = c.y;
		*(float *)((long)&__this_00[2].monitor + 4) = c.z;
		*(System_Collections_Generic_List_Vector3__o **)&__this_00[2].field_0x10 = buttons;
		func_0x026009b8(&__this_00[2].field_0x10,buttons);
		*(Wardraft_CargoPlane_ArsenalMirrorPanel_o **)&__this_00[4].field_0x10 = panel;
		func_0x026009b8(&__this_00[4].field_0x10,panel);
		pvVar2 = *(void **)&(headRot.value).y;
		pSVar1 = *(System_Collections_IEnumerator_c **)headRot;
		*(float *)&__this_00[3].field_0x10 = (headRot.value).w;
		__this_00[3].monitor = pvVar2;
		__this_00[3].klass = pSVar1;
		return __this_00;
	}

	private bool[] HoverMask(ArsenalMirrorPanel panel, Transform root, Vector3 eye, Vector3 c)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		System_String_o **ppSVar5;
		int button;
		byte bVar6;
		ulonglong uVar7;
		Il2CppType *pIVar8;
		bool bVar9;
		bool bVar10;
		bool bVar11;
		UnityEngine_Transform_o *pUVar12;
		System_Boolean_array *pSVar13;
		long lVar14;
		System_Type_o *pSVar15;
		long *plVar16;
		Il2CppObject *pIVar17;
		System_Reflection_FieldInfo_o *pSVar18;
		undefined8 uVar19;
		long *plVar20;
		UnityEngine_Object_o *x;
		undefined8 *puVar21;
		float *pfVar22;
		int *piVar23;
		Wardraft_Match_Leaderboard_o *__this_00;
		System_Object_array *pSVar24;
		UnityEngine_GameObject_o *__this_01;
		ulong uVar25;
		long lVar26;
		uint uVar27;
		ulong uVar28;
		UnityEngine_Renderer_o *__this_02;
		uint uVar29;
		System_String_o *a;
		UnityEngine_Camera_o *__this_03;
		uint uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Quaternion_o rotation;
		float fStack_138;
		float fStack_134;
		float fStack_ec;
		UnityEngine_Bounds_o UStack_e8;
		UnityEngine_Vector3_o UStack_d0;
		undefined8 uStack_c0;
		float fStack_b8;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		fStack_b8 = 0.0;
		uStack_c0 = 0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		if (this.cam == null) goto LAB_02a6307c;
		pUVar12 = UnityEngine_Component.get_transform(this.cam);
		UVar47.x = c.x - eye.x;
		UVar47.y = c.y - eye.y;
		UVar47.z = c.z - eye.z;
		rotation = UnityEngine_Quaternion.LookRotation(UVar47);
		if (pUVar12 == null) goto LAB_02a6307c;
		UnityEngine_Transform.SetPositionAndRotation(pUVar12,eye,rotation);
		pSVar13 = func_0x02600adc(bool___TypeInfo,0x40000);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar9 = UnityEngine_Object.op_Inequality(panel,null);
		if (bVar9) {
			lVar14 = func_0x02600adc(string___TypeInfo,2);
			if (lVar14 == 0) goto LAB_02a6307c;
			if (*(int *)(lVar14 + 0x18) == 0) {
		LAB_02a63080:
				ThrowIndexOutOfRangeException();
			}
			*(undefined8 *)(lVar14 + 0x20) = "main";
			func_0x026009b8((undefined8 *)(lVar14 + 0x20));
			if (*(uint *)(lVar14 + 0x18) < 2) goto LAB_02a63080;
			*(undefined8 *)(lVar14 + 0x28) = "list";
			func_0x026009b8((undefined8 *)(lVar14 + 0x28));
			if ((int)*(ulong *)(lVar14 + 0x18) < 1) goto LAB_02a62b08;
			bVar9 = false;
			fStack_134 = -1e+09;
			uVar28 = 0;
			fStack_138 = 1e+09;
			uVar25 = *(ulong *)(lVar14 + 0x18) & 0xffffffff;
			do {
				pIVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel_var;
				if (uVar25 <= uVar28) goto LAB_02a63080;
				a = *(System_String_o **)(lVar14 + uVar28 * 8 + 0x20);
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar8);
				if (pSVar15 == null) goto LAB_02a6307c;
				plVar16 = (long *)(*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,a,0x24,(pSVar15.klass.vtable)._87_unknown.method);
				uVar19 = 0;
				if (plVar16 != (long *)0x0) {
					if (plVar16 == (long *)0x0) goto LAB_02a6307c;
					pIVar17 =  (**(code **)(*plVar16 + 0x2c8))(plVar16,panel,*(undefined8 *)(*plVar16 + 0x2d0));
					uVar19 = 0;
					if (pIVar17 != null) {
						pSVar15 = System_Object.GetType(pIVar17);
						if (pSVar15 == null) goto LAB_02a6307c;
						pSVar18 = System_Type.GetField(pSVar15,"els");
						if (pSVar18 == null) {
							uVar19 = 0;
						}
						else {
							if (pSVar18 == null) goto LAB_02a6307c;
							uVar19 = (*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,pIVar17,(pSVar18.klass.vtable)._25_unknown.method);
						}
					}
				}
				plVar16 = (long *)func_0x02600b70(uVar19,System_Collections_IList_TypeInfo);
				pIVar8 = Wardraft_CargoPlane_ArsenalMirrorPanel_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_Type_TypeInfo);
				}
				pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar8);
				bVar10 = System_String.op_Equality(a,"main");
				if (pSVar15 == null) goto LAB_02a6307c;
				ppSVar5 = &"contentR";
				if (!bVar10) {
					ppSVar5 = &"listR";
				}
				plVar20 = (long *)(*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,*ppSVar5,0x24,(pSVar15.klass.vtable)._87_unknown.method);
				if (plVar20 == (long *)0x0) {
		LAB_02a622b0:
					x = 0x0;
				}
				else {
					if (plVar20 == (long *)0x0) goto LAB_02a6307c;
					x =  (**(code **)(*plVar20 + 0x2c8))(plVar20,panel,*(undefined8 *)(*plVar20 + 0x2d0));
					if (x == null) goto LAB_02a622b0;
					bVar6 = (UnityEngine_Renderer_TypeInfo._2).naturalAligment;
					if ((x.klass._2).naturalAligment < bVar6) goto LAB_02a622b0;
					if ((x.klass._2).typeHierarchy[(ulong)bVar6 - 1] != UnityEngine_Renderer_TypeInfo) {
						x = 0x0;
					}
				}
				if (plVar16 != (long *)0x0) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar10) {
						lVar26 = *plVar16;
						uVar25 = (ulong)*(ushort *)(lVar26 + 0x12e);
						if (uVar25 != 0) {
							piVar23 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerable_c **)(piVar23 + -2) == System_Collections_IEnumerable_TypeInfo) {
									puVar21 = (undefined8 *)(lVar26 + (long)*piVar23 * 0x10 + 0x138);
									goto LAB_02a6234c;
								}
								uVar25 = uVar25 - 1;
								piVar23 = piVar23 + 4;
							} while (uVar25 != 0);
						}
						puVar21 = (undefined8 *)func_0x025e35b8(plVar16,System_Collections_IEnumerable_TypeInfo,0);
		LAB_02a6234c:
						plVar16 = (long *)(*(code *)*puVar21)(plVar16,puVar21[1]);
						fStack_ec = (float)uStack_c0;
		LAB_02a6236c:
						lVar26 = *plVar16;
						uVar25 = (ulong)*(ushort *)(lVar26 + 0x12e);
						if (uVar25 != 0) {
							piVar23 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar23 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar21 = (undefined8 *)(lVar26 + (long)*piVar23 * 0x10 + 0x138);
									goto LAB_02a623b8;
								}
								uVar25 = uVar25 - 1;
								piVar23 = piVar23 + 4;
							} while (uVar25 != 0);
						}
						puVar21 = (undefined8 *)func_0x025e35b8(plVar16,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a623b8:
						uVar25 = (*(code *)*puVar21)(plVar16,puVar21[1]);
						if ((uVar25 & 1) != 0) {
							lVar26 = *plVar16;
							uVar25 = (ulong)*(ushort *)(lVar26 + 0x12e);
							if (uVar25 != 0) {
								piVar23 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar23 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar21 = (undefined8 *)(lVar26 + (long)(*piVar23 + 1) * 0x10 + 0x138);
										goto LAB_02a62418;
									}
									uVar25 = uVar25 - 1;
									piVar23 = piVar23 + 4;
								} while (uVar25 != 0);
							}
							puVar21 = (undefined8 *) func_0x025e35b8(plVar16,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02a62418:
							pIVar17 = (*(code *)*puVar21)(plVar16,puVar21[1]);
							if (pIVar17 == null) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowNullReferenceException();
							}
							pSVar15 = System_Object.GetType(pIVar17);
							if (pSVar15 == null) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowNullReferenceException();
							}
							pSVar18 = System_Type.GetField(pSVar15,"hover");
							if (pSVar18 == null) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowNullReferenceException();
							}
							plVar20 = (long *)(*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,pIVar17,(pSVar18.klass.vtable)._25_unknown.method);
							if (plVar20 == (long *)0x0) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowNullReferenceException();
							}
							if (*(long *)(*plVar20 + 0x40) != *(long *)(float_TypeInfo + 0x40)) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowInvalidCastException();
							}
							pfVar22 = (float *)func_0x02600b78();
							fVar38 = *pfVar22;
							pSVar18 = System_Type.GetField(pSVar15,"flashAt");
							if (pSVar18 == null) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowNullReferenceException();
							}
							plVar20 = (long *)(*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,pIVar17,(pSVar18.klass.vtable)._25_unknown.method);
							if (plVar20 == (long *)0x0) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowNullReferenceException();
							}
							if (*(long *)(*plVar20 + 0x40) != *(long *)(float_TypeInfo + 0x40)) {
								uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
								ThrowInvalidCastException();
							}
							pfVar22 = (float *)func_0x02600b78();
							if ((0.002 <= fVar38) || (fVar39 = *pfVar22, fVar38 = UnityEngine_Time.get_unscaledTime(), fVar38 - fVar39 <= 1.0)) {
								pSVar18 = System_Type.GetField(pSVar15,"id");
								if (pSVar18 == null) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowNullReferenceException();
								}
								plVar20 = (long *)(*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,pIVar17, (pSVar18.klass.vtable)._25_unknown.method);
								if (plVar20 == (long *)0x0) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowNullReferenceException();
								}
								if (*(long *)(*plVar20 + 0x40) != *(long *)(int_TypeInfo + 0x40)) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowInvalidCastException();
								}
								piVar23 = (int *)func_0x02600b78();
								button = *piVar23;
								pSVar18 = System_Type.GetField(pSVar15,"size");
								if (pSVar18 == null) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowNullReferenceException();
								}
								plVar20 = (long *)(*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,pIVar17, (pSVar18.klass.vtable)._25_unknown.method);
								if (plVar20 == (long *)0x0) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowNullReferenceException();
								}
								if (*(Il2CppClass **)(*plVar20 + 0x40) != (UnityEngine_Vector2_TypeInfo._1).element_class) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowInvalidCastException();
								}
								pfVar22 = (float *)func_0x02600b78();
								if (panel == null) {
									uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
									ThrowNullReferenceException();
								}
								fVar38 = *pfVar22;
								fVar39 = pfVar22[1];
								bVar10 = Wardraft_CargoPlane_ArsenalMirrorPanel.LaserButtonPoint(panel,button,&UStack_b0);
								if (bVar10) {
									pUVar12 = UnityEngine_Component.get_transform(panel);
									if (pUVar12 == null) {
										uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
										ThrowNullReferenceException();
									}
									UVar48.z = UStack_b0.z;
									UVar48.x = UStack_b0.x;
									UVar48.y = UStack_b0.y;
									UVar47 = UnityEngine_Transform.InverseTransformPoint(pUVar12,UVar48);
									fVar36 = UVar47.z;
									fVar40 = fVar38 * 0.5 + 0.01;
									fVar41 = fVar39 * 0.5 + 0.01;
									uVar30 = 0;
									fVar38 = fStack_134;
									fVar39 = fStack_134;
									fVar43 = fStack_138;
									fVar37 = fStack_138;
									do {
										__this_03 = this.cam;
										fStack_ec = -fVar40;
										if ((uVar30 & 1) != 0) {
											fStack_ec = fVar40;
										}
										fStack_ec = UVar47.x + fStack_ec;
										fVar42 = -fVar41;
										if (1 < uVar30) {
											fVar42 = fVar41;
										}
										fVar42 = UVar47.y + fVar42;
										pUVar12 = UnityEngine_Component.get_transform(panel);
										if (pUVar12 == null) {
											uStack_c0 = CONCAT44(fVar42,fStack_ec);
											fStack_b8 = fVar36;
											ThrowNullReferenceException();
										}
										UVar48 = UnityEngine_Transform.TransformPoint(pUVar12,fStack_ec,fVar42,fVar36);
										if (__this_03 == null) {
											uStack_c0 = CONCAT44(fVar42,fStack_ec);
											fStack_b8 = fVar36;
											ThrowNullReferenceException();
										}
										UVar48 = UnityEngine_Camera.WorldToViewportPoint(__this_03,UVar48);
										fVar45 = UVar48.y;
										fVar44 = UVar48.x;
										if (fVar44 <= fVar37) {
											fVar37 = fVar44;
										}
										if (fVar39 <= fVar44) {
											fVar39 = fVar44;
										}
										uVar30 = uVar30 + 1;
										if (fVar45 <= fVar43) {
											fVar43 = fVar45;
										}
										if (fVar38 <= fVar45) {
											fVar38 = fVar45;
										}
									} while (uVar30 != 4);
									uVar30 = 0x7ffffffe;
									if (fVar43 * 512.0 != INFINITY) {
										uVar30 = (int)(fVar43 * 512.0) - 2;
									}
									uVar29 = uVar30;
									if (0x1ff < (int)uVar30) {
										uVar29 = 0x200;
									}
									uVar3 = 0x80000002;
									if (fVar38 * 512.0 != INFINITY) {
										uVar3 = (int)(fVar38 * 512.0) + 2;
									}
									if (0x1ff < (int)uVar3) {
										uVar3 = 0x200;
									}
									uVar29 = uVar29 & ((int)uVar29 >> 0x1f ^ 0xffffffffU);
									uVar3 = uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
									uStack_c0 = CONCAT44(fVar42,(float)uStack_c0);
									fStack_b8 = fVar36;
									if ((int)uVar29 < (int)uVar3) {
										uVar4 = 0x7ffffffe;
										if (fVar37 * 512.0 != INFINITY) {
											uVar4 = (int)(fVar37 * 512.0) - 2;
										}
										if (0x1ff < (int)uVar4) {
											uVar4 = 0x200;
										}
										uVar27 = 0x80000002;
										if (fVar39 * 512.0 != INFINITY) {
											uVar27 = (int)(fVar39 * 512.0) + 2;
										}
										if (0x1ff < (int)uVar27) {
											uVar27 = 0x200;
										}
										if (0x1ff < (int)uVar30) {
											uVar30 = 0x200;
										}
										uVar4 = uVar4 & ((int)uVar4 >> 0x1f ^ 0xffffffffU);
										uVar27 = uVar27 & ((int)uVar27 >> 0x1f ^ 0xffffffffU);
										uVar30 = uVar4 + (uVar30 & ((int)uVar30 >> 0x1f ^ 0xffffffffU)) * 0x200;
										do {
											lVar26 = (ulong)uVar27 - (ulong)uVar4;
											uVar2 = uVar30;
											if ((int)uVar4 < (int)uVar27) {
												do {
													if (pSVar13 == null) {
														uStack_c0 = CONCAT44(fVar42,fStack_ec);
														ThrowNullReferenceException();
													}
													if ((uint)pSVar13.Length <= uVar2) {
														uStack_c0 = CONCAT44(fVar42,fStack_ec);
														ThrowIndexOutOfRangeException();
													}
													lVar1 = (long)(int)uVar2;
													bVar9 = true;
													lVar26 = lVar26 + -1;
													uVar2 = uVar2 + 1;
													pSVar13[lVar1] = true;
												} while (lVar26 != 0);
											}
											uVar29 = uVar29 + 1;
											uVar30 = uVar30 + 0x200;
										} while (uVar29 != uVar3);
									}
								}
							}
							goto LAB_02a6236c;
						}
						uStack_c0 = CONCAT44(uStack_c0._4_4_,fStack_ec);
						plVar16 = (long *)func_0x02600b70(plVar16,System_IDisposable_TypeInfo);
						if (plVar16 != (long *)0x0) {
							lVar26 = *plVar16;
							uVar25 = (ulong)*(ushort *)(lVar26 + 0x12e);
							if (uVar25 != 0) {
								piVar23 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
								do {
									if (*(System_IDisposable_c **)(piVar23 + -2) == System_IDisposable_TypeInfo) {
										puVar21 = (undefined8 *)(lVar26 + (long)*piVar23 * 0x10 + 0x138);
										goto LAB_02a6288c;
									}
									uVar25 = uVar25 - 1;
									piVar23 = piVar23 + 4;
								} while (uVar25 != 0);
							}
							puVar21 = (undefined8 *)func_0x025e35b8(plVar16,System_IDisposable_TypeInfo,0);
		LAB_02a6288c:
							(*(code *)*puVar21)(plVar16,puVar21[1]);
						}
					}
				}
				uVar28 = uVar28 + 1;
				uVar25 = (ulong)*(uint *)(lVar14 + 0x18);
			} while ((long)uVar28 < (long)(int)*(uint *)(lVar14 + 0x18));
		}
		else {
		LAB_02a62b08:
			bVar9 = false;
		}
		if (root == null) {
		LAB_02a6307c:
			ThrowNullReferenceException();
		}
		__this_00 =  UnityEngine_Component.GetComponentInParent<object>(root,  Method_UnityEngine_Component_GetComponentInParent<Leaderboard>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar10 = UnityEngine_Object.op_Inequality(__this_00,null);
		pIVar8 = Wardraft_Match_Leaderboard_var;
		if (bVar10) {
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar8);
			if (pSVar15 == null) goto LAB_02a6307c;
			pSVar18 =  (*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,"hovered",0x24, (pSVar15.klass.vtable)._87_unknown.method);
			bVar10 = System_Reflection_FieldInfo.op_Inequality(pSVar18,null);
			if (bVar10) {
				if ((pSVar18 == null) || (plVar16 = (long *)(*(pSVar18.klass.vtable)._25_unknown.methodPtr) (pSVar18,__this_00,(pSVar18.klass.vtable)._25_unknown.method), plVar16 == (long *)0x0)) goto LAB_02a6307c;
				if (*(long *)(*plVar16 + 0x40) != *(long *)(int_TypeInfo + 0x40)) {
					ThrowInvalidCastException();
				}
				piVar23 = (int *)func_0x02600b78();
				if (-1 < *piVar23) {
					if (__this_00 == null) goto LAB_02a6307c;
					bVar10 = Wardraft_Match_Leaderboard.LaserButtonPoint(__this_00,*piVar23,&UStack_d0);
					if (bVar10) {
						pSVar24 = UnityEngine_Component.GetComponentsInChildren<object>(root,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
						if (pSVar24 == null) goto LAB_02a6307c;
						uVar30 = (uint)pSVar24.Length;
						if ((int)uVar30 < 1) {
							bVar10 = false;
							fVar43 = 0.0;
							fVar39 = 0.0;
							fVar38 = 0.0;
						}
						else {
							bVar10 = false;
							uVar29 = 0;
							fVar38 = 0.0;
							fVar39 = 0.0;
							fVar43 = 0.0;
							fVar37 = 0.0;
							fVar36 = 0.0;
							fVar40 = 0.0;
							do {
								if (uVar30 <= uVar29) goto LAB_02a63080;
								__this_02 = pSVar24[(int)uVar29];
								if (__this_02 == null) goto LAB_02a6307c;
								bVar11 = UnityEngine_Renderer.get_enabled(__this_02);
								if (bVar11) {
									__this_01 = UnityEngine_Component.get_gameObject(__this_02);
									if (__this_01 == null) goto LAB_02a6307c;
									bVar11 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
									if (bVar11) {
										if (bVar10) {
											UnityEngine_Renderer.get_bounds(&UStack_e8,__this_02);
											fVar44 = UStack_e8.m_Center.x - UStack_e8.m_Extents.x;
											fVar45 = UStack_e8.m_Center.y - UStack_e8.m_Extents.y;
											fVar46 = UStack_e8.m_Center.z - UStack_e8.m_Extents.z;
											fVar42 = UStack_e8.m_Center.x + UStack_e8.m_Extents.x;
											fVar41 = fVar40 - fVar43;
											if (fVar44 <= fVar40 - fVar43) {
												fVar41 = fVar44;
											}
											fVar31 = UStack_e8.m_Center.y + UStack_e8.m_Extents.y;
											fVar33 = fVar36 - fVar39;
											if (fVar45 <= fVar36 - fVar39) {
												fVar33 = fVar45;
											}
											fVar32 = UStack_e8.m_Center.z + UStack_e8.m_Extents.z;
											fVar34 = fVar37 - fVar38;
											if (fVar46 <= fVar37 - fVar38) {
												fVar34 = fVar46;
											}
											fVar35 = fVar43 + fVar40;
											if (fVar43 + fVar40 <= fVar44) {
												fVar35 = fVar44;
											}
											fVar43 = fVar39 + fVar36;
											if (fVar39 + fVar36 <= fVar45) {
												fVar43 = fVar45;
											}
											fVar39 = fVar38 + fVar37;
											if (fVar38 + fVar37 <= fVar46) {
												fVar39 = fVar46;
											}
											fVar44 = (fVar35 - fVar41) * 0.5;
											fVar45 = (fVar43 - fVar33) * 0.5;
											fVar38 = (fVar39 - fVar34) * 0.5;
											fVar40 = (fVar41 + fVar44) - fVar44;
											fVar44 = fVar44 + fVar41 + fVar44;
											fVar36 = (fVar33 + fVar45) - fVar45;
											fVar45 = fVar45 + fVar33 + fVar45;
											fVar37 = (fVar34 + fVar38) - fVar38;
											if (fVar42 <= fVar40) {
												fVar40 = fVar42;
											}
											if (fVar31 <= fVar36) {
												fVar36 = fVar31;
											}
											if (fVar32 <= fVar37) {
												fVar37 = fVar32;
											}
											fVar38 = fVar38 + fVar34 + fVar38;
											if (fVar44 <= fVar42) {
												fVar44 = fVar42;
											}
											if (fVar45 <= fVar31) {
												fVar45 = fVar31;
											}
											if (fVar38 <= fVar32) {
												fVar38 = fVar32;
											}
											fVar43 = (fVar44 - fVar40) * 0.5;
											fVar39 = (fVar45 - fVar36) * 0.5;
											fVar38 = (fVar38 - fVar37) * 0.5;
											fVar37 = fVar37 + fVar38;
											fVar36 = fVar36 + fVar39;
											fVar40 = fVar40 + fVar43;
										}
										else {
											UnityEngine_Renderer.get_bounds(&UStack_e8,__this_02);
											fVar37 = UStack_e8.m_Center.z;
											fVar36 = UStack_e8.m_Center.y;
											fVar40 = UStack_e8.m_Center.x;
											fVar38 = UStack_e8.m_Extents.z;
											fVar39 = UStack_e8.m_Extents.y;
											fVar43 = UStack_e8.m_Extents.x;
										}
										bVar10 = true;
									}
								}
								uVar30 = (uint)pSVar24.Length;
								uVar29 = uVar29 + 1;
							} while ((int)uVar29 < (int)uVar30);
						}
						UVar47 = UnityEngine_Transform.get_right(root);
						UVar48 = UnityEngine_Transform.get_up(root);
						fVar37 = 0.5;
						if (bVar10) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar37 = SQRT(fVar38 * fVar38 + fVar39 * fVar39 + fVar43 * fVar43);
						}
						fVar38 = -1e+09;
						fVar43 = 1e+09;
						uVar30 = 0;
						fVar39 = fVar38;
						fVar36 = fVar43;
						do {
							fVar40 = -fVar37;
							if ((uVar30 & 1) != 0) {
								fVar40 = fVar37;
							}
							if (this.cam == null) goto LAB_02a6307c;
							fVar41 = *(float *)(&UNK_01156b20 /* constant table: float[] {0.017, -0.017, 20.25, 1.3} or int[] {1015759766, -1131723882, 1101135872, 1067869798} */ + (ulong)(uVar30 < 2) * 4);
							UVar49.z = UVar48.z * fVar41 + UVar47.z * fVar40 + UStack_d0.z;
							UVar49.y = UVar48.y * fVar41 + UVar47.y * fVar40 + UStack_d0.y;
							UVar49.x = UVar48.x * fVar41 + UVar47.x * fVar40 + UStack_d0.x;
							UVar49 = UnityEngine_Camera.WorldToViewportPoint(this.cam,UVar49);
							fVar41 = UVar49.y;
							fVar40 = UVar49.x;
							if (fVar40 <= fVar43) {
								fVar43 = fVar40;
							}
							if (fVar38 <= fVar40) {
								fVar38 = fVar40;
							}
							uVar30 = uVar30 + 1;
							if (fVar41 <= fVar36) {
								fVar36 = fVar41;
							}
							if (fVar39 <= fVar41) {
								fVar39 = fVar41;
							}
						} while (uVar30 != 4);
						uVar30 = 0x7ffffffe;
						if (fVar43 * 512.0 != INFINITY) {
							uVar30 = (int)(fVar43 * 512.0) - 2;
						}
						if (0x1ff < (int)uVar30) {
							uVar30 = 0x200;
						}
						uVar29 = 0x80000002;
						if (fVar38 * 512.0 != INFINITY) {
							uVar29 = (int)(fVar38 * 512.0) + 2;
						}
						if (0x1ff < (int)uVar29) {
							uVar29 = 0x200;
						}
						uVar3 = 0x7ffffffe;
						if (fVar36 * 512.0 != INFINITY) {
							uVar3 = (int)(fVar36 * 512.0) - 2;
						}
						if (0x1ff < (int)uVar3) {
							uVar3 = 0x200;
						}
						uVar4 = 0x80000002;
						if (fVar39 * 512.0 != INFINITY) {
							uVar4 = (int)(fVar39 * 512.0) + 2;
						}
						if (0x1ff < (int)uVar4) {
							uVar4 = 0x200;
						}
						uVar3 = uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
						uVar4 = uVar4 & ((int)uVar4 >> 0x1f ^ 0xffffffffU);
						if ((int)uVar3 < (int)uVar4) {
							uVar29 = uVar29 & ((int)uVar29 >> 0x1f ^ 0xffffffffU);
							uVar30 = uVar30 & ((int)uVar30 >> 0x1f ^ 0xffffffffU);
							uVar27 = uVar30 + uVar3 * 0x200;
							do {
								if ((int)uVar30 < (int)uVar29) {
									if (pSVar13 == null) goto LAB_02a6307c;
									uVar7 = pSVar13.Length;
									lVar14 = (ulong)uVar29 - (ulong)uVar30;
									uVar2 = uVar27;
									do {
										if ((uint)uVar7 <= uVar2) goto LAB_02a63080;
										lVar26 = (long)(int)uVar2;
										bVar9 = true;
										lVar14 = lVar14 + -1;
										uVar2 = uVar2 + 1;
										pSVar13[lVar26] = true;
									} while (lVar14 != 0);
								}
								uVar3 = uVar3 + 1;
								uVar27 = uVar27 + 0x200;
							} while (uVar3 != uVar4);
						}
					}
				}
			}
		}
		if (!bVar9) {
			pSVar13 = 0x0;
		}
		return pSVar13;
	}

	private Color32[] Shot(Transform root, Vector3 eye, Vector3 c, Renderer skip)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_Transform_o *__this_00;
		System_Object_array *pSVar4;
		long lVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_RenderTexture_o *value_00;
		UnityEngine_Texture2D_o *__this_01;
		UnityEngine_Color32_array *pUVar7;
		UnityEngine_Object_o *x;
		uint uVar8;
		long lVar9;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o forward;

		if (this.cam != null) {
			__this_00 = UnityEngine_Component.get_transform(this.cam);
			forward.x = c.x - eye.x;
			forward.y = c.y - eye.y;
			forward.z = c.z - eye.z;
			rotation = UnityEngine_Quaternion.LookRotation(forward);
			if (((__this_00 != null) && (UnityEngine_Transform.SetPositionAndRotation(__this_00,eye,rotation), root != null)) && (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(root,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar4 != null)) {
				lVar5 = func_0x02600adc(int_.TypeInfo,(int)pSVar4.Length);
				uVar1 = (uint)pSVar4.Length;
				if (0 < (int)uVar1) {
					lVar9 = 0;
					do {
						uVar8 = (uint)lVar9;
						if (uVar1 <= uVar8) goto LAB_02a634e8;
						if (((pSVar4[lVar9] == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pSVar4[lVar9]), pUVar6 == null)) || (iVar3 = UnityEngine_GameObject.get_layer(pUVar6), lVar5 == 0)) goto LAB_02a634e4;
						if (*(uint *)(lVar5 + 0x18) <= uVar8) goto LAB_02a634e8;
						*(int *)(lVar5 + 0x20 + lVar9 * 4) = iVar3;
						if ((uint)pSVar4.Length <= uVar8) goto LAB_02a634e8;
						if (pSVar4[lVar9] == null) goto LAB_02a634e4;
						pUVar6 = UnityEngine_Component.get_gameObject(pSVar4[lVar9]);
						if ((uint)pSVar4.Length <= uVar8) goto LAB_02a634e8;
						x = pSVar4[lVar9];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,skip);
						if (bVar2) {
							iVar3 = 0;
						}
						else {
							iVar3 = this.spareLayer;
						}
						if (pUVar6 == null) goto LAB_02a634e4;
						UnityEngine_GameObject.set_layer(pUVar6,iVar3);
						uVar1 = (uint)pSVar4.Length;
						lVar9 = lVar9 + 1;
					} while ((int)lVar9 < (int)uVar1);
				}
				value = UnityEngine_RenderTexture.GetTemporary(0x200,0x200,0x18,0,2,1);
				if (this.cam != null) {
					UnityEngine_Camera.set_targetTexture(this.cam,value);
					if (this.cam != null) {
						UnityEngine_Camera.Render(this.cam);
						if (this.cam != null) {
							UnityEngine_Camera.set_targetTexture(this.cam,null);
							uVar1 = (uint)pSVar4.Length;
							if (0 < (int)uVar1) {
								lVar9 = 0;
								do {
									if (uVar1 <= (uint)lVar9) {
		LAB_02a634e8:
										ThrowIndexOutOfRangeException();
									}
									if ((pSVar4[lVar9] == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pSVar4[lVar9]), lVar5 == 0)) goto LAB_02a634e4;
									if (*(uint *)(lVar5 + 0x18) <= (uint)lVar9) goto LAB_02a634e8;
									if (pUVar6 == null) goto LAB_02a634e4;
									UnityEngine_GameObject.set_layer(pUVar6,*(int *)(lVar5 + 0x20 + lVar9 * 4));
									uVar1 = (uint)pSVar4.Length;
									lVar9 = lVar9 + 1;
								} while ((int)lVar9 < (int)uVar1);
							}
							value_00 = UnityEngine_RenderTexture.get_active();
							UnityEngine_RenderTexture.set_active(value);
							__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
							UnityEngine_Texture2D.ctor(__this_01,0x200,0x200,4,false);
							if (__this_01 != null) {
								UnityEngine_Texture2D.ReadPixels(__this_01,(UnityEngine_Rect_o)(ZEXT816(0x4400000044000000) << 0x40),0,0);
								UnityEngine_Texture2D.Apply(__this_01);
								UnityEngine_RenderTexture.set_active(value_00);
								UnityEngine_RenderTexture.ReleaseTemporary(value);
								pUVar7 = UnityEngine_Texture2D.GetPixels32(__this_01);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								UnityEngine_Object.Destroy(__this_01);
								return pUVar7;
							}
						}
					}
				}
			}
		}
		LAB_02a634e4:
		ThrowNullReferenceException();
	}

	private void LabelCheck(string label, Transform root, Vector3 eye, Vector3 c)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		float y;
		float z;
		float fVar4;
		float fVar5;
		bool bVar6;
		UnityEngine_Color32_array *px;
		System_Text_StringBuilder_o *__this_00;
		System_Object_array *pSVar7;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Object_o *x_00;
		UnityEngine_Color32_array *pUVar10;
		System_String_o *pSVar11;
		Il2CppObject *pIVar12;
		System_String_o *str0;
		System_String_o *pSVar13;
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
		MethodInfo *pMVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		ulong uVar16;
		uint uVar17;
		uint uVar18;
		int iVar19;
		float fVar20;
		int iVar21;
		int iVar22;
		TMPro_TextMeshPro_o *__this_02;
		int iVar23;
		float fVar24;
		undefined4 uVar25;
		float fVar26;
		undefined4 uVar28;
		ulong uVar27;
		ulong uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Color_o UVar39;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o position;
		int iStack_fc;
		UnityEngine_Bounds_o UStack_b8;

		fVar30 = c.x;
		uVar29 = (ulong)(uint)fVar30;
		px = Wardraft_Dev_MenuHandPoseTest.Shot(this,root,eye,c,0x0,method);
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00);
		if ((root != null) && (pSVar7 = UnityEngine_Component.GetComponentsInChildren<object>(root,  Method_UnityEngine_Component_GetComponentsInChildren<TextMeshPro>__), pSVar7 != null)) {
			uVar18 = (uint)pSVar7.Length;
			if ((int)uVar18 < 1) {
				iStack_fc = 0;
				fVar20 = 0.0;
			}
			else {
				iStack_fc = 0;
				uVar17 = 0;
				fVar20 = 0.0;
				do {
					if (uVar18 <= uVar17) {
		LAB_02a64044:
						ThrowIndexOutOfRangeException();
					}
					__this_02 = pSVar7[(int)uVar17];
					if ((__this_02 == null) || (__this_01 = UnityEngine_Component.get_gameObject(__this_02), __this_01 == null)) goto LAB_02a64040;
					bVar6 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
					if (bVar6) {
						x =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar6) {
							if (x == null) goto LAB_02a64040;
							bVar6 = UnityEngine_Renderer.get_enabled(x);
							if (((bVar6) && ((*(__this_02.klass.vtable)._22_get_color.methodPtr) (__this_02,(__this_02.klass.vtable)._22_get_color.method), 0.02 <= (float)uVar29)) && (fVar24 = TMPro_TMP_Text.get_alpha(__this_02), 0.02 <= fVar24)) {
								pUVar8 =  UnityEngine_Renderer.get_sharedMaterial(x);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar6 = UnityEngine_Object.op_Inequality(pUVar8,null);
								if (bVar6) {
									if (pUVar8 == null) goto LAB_02a64040;
									bVar6 = UnityEngine_Material.HasProperty(pUVar8,"_FaceColor");
									if (bVar6) {
										UVar39 = UnityEngine_Material.GetColor(pUVar8,"_FaceColor");
										uVar29 = (ulong)(uint)UVar39.a;
										if (UVar39.a < 0.02) goto LAB_02a63eb8;
									}
								}
								pSVar11 =  (*(__this_02.klass.vtable)._65_get_text.methodPtr) (__this_02,(__this_02.klass.vtable)._65_get_text.method);
								pSVar13 = "";
								if (pSVar11 != null) {
									pSVar13 = pSVar11;
								}
								if ((pSVar13 == null) || (pSVar11 = System_String.Trim(pSVar13), pSVar11 == null)) goto LAB_02a64040;
								fVar20 = (float)((int)fVar20 + 1);
								if (pSVar11._stringLength != 0) {
									if (this.cam == null) goto LAB_02a64040;
									pUVar9 = UnityEngine_Component.get_transform(this.cam);
									UVar40.y = c.y - eye.y;
									UVar40.x = fVar30 - eye.x;
									UVar40.z = c.z - eye.z;
									rotation = UnityEngine_Quaternion.LookRotation(UVar40);
									if (pUVar9 == null) goto LAB_02a64040;
									UnityEngine_Transform.SetPositionAndRotation(pUVar9,eye,rotation);
									TMPro_TMP_Text.get_textBounds(&UStack_b8,__this_02);
									fVar5 = UStack_b8.m_Extents.y;
									fVar4 = UStack_b8.m_Extents.x;
									z = UStack_b8.m_Center.z;
									y = UStack_b8.m_Center.y;
									fVar24 = UStack_b8.m_Center.x;
									pUVar9 = TMPro_TextMeshPro.get_transform(__this_02);
									if (pUVar9 == null) goto LAB_02a64040;
									UVar40 = UnityEngine_Transform.TransformPoint(pUVar9,fVar24,y,z);
									fVar38 = UVar40.z;
									uVar18 = 0;
									pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar29 = UVar40._0_8_;
									uVar25 = (pUVar15.zeroVector).x;
									uVar28 = (pUVar15.zeroVector).y;
									fVar35 = (float)uVar25 * 0.5;
									fVar36 = (float)uVar28 * 0.5;
									fVar37 = (pUVar15.zeroVector).z * 0.5;
									do {
										pUVar9 = TMPro_TextMeshPro.get_transform(__this_02);
										if (pUVar9 == null) goto LAB_02a64040;
										fVar26 = -fVar5;
										if ((uVar18 & 2) != 0) {
											fVar26 = fVar5;
										}
										fVar32 = -fVar4;
										if ((uVar18 & 1) != 0) {
											fVar32 = fVar4;
										}
										UVar40 = UnityEngine_Transform.TransformPoint(pUVar9,fVar24 + fVar32,y + fVar26,z + 0.0);
										fVar32 = UVar40.z;
										uVar27 = UVar40._0_8_;
										fVar31 = (float)uVar29 - fVar35;
										fVar34 = (float)(uVar29 >> 0x20);
										fVar33 = fVar34 - fVar36;
										fVar35 = (float)uVar29 + fVar35;
										fVar34 = fVar34 + fVar36;
										fVar26 = fVar38 - fVar37;
										if (fVar32 <= fVar38 - fVar37) {
											fVar26 = fVar32;
										}
										uVar29 = uVar27 ^ (uVar27 ^ CONCAT44(fVar33,fVar31)) & CONCAT44(-(uint)(fVar33 < UVar40.y),-(uint)(fVar31 < UVar40.x));
										uVar27 = uVar27 ^ (uVar27 ^ CONCAT44(fVar34,fVar35)) & CONCAT44(-(uint)(UVar40.y < fVar34),-(uint)(UVar40.x < fVar35));
										fVar31 = fVar38 + fVar37;
										if (fVar38 + fVar37 <= fVar32) {
											fVar31 = fVar32;
										}
										fVar32 = (float)uVar29;
										fVar33 = (float)(uVar29 >> 0x20);
										fVar35 = ((float)uVar27 - fVar32) * 0.5;
										fVar36 = ((float)(uVar27 >> 0x20) - fVar33) * 0.5;
										uVar18 = uVar18 + 1;
										fVar37 = (fVar31 - fVar26) * 0.5;
										fVar32 = fVar32 + fVar35;
										fVar33 = fVar33 + fVar36;
										uVar29 = CONCAT44(fVar33,fVar32);
										fVar38 = fVar26 + fVar37;
									} while (uVar18 != 4);
									uVar18 = 0;
									bVar6 = true;
									do {
										if (this.cam == null) goto LAB_02a64040;
										fVar24 = -fVar37;
										if ((uVar18 & 4) != 0) {
											fVar24 = fVar37;
										}
										position.z = fVar38 + fVar24;
										uVar27 = CONCAT44(uVar18,uVar18) & 0x200000001;
										position.x = fVar32 + (float)((uint)fVar35 ^ ((uint)fVar35 ^ (uint)-fVar35) & -(uint)((int)uVar27 == 0));
										position.y = fVar33 + (float)((uint)fVar36 ^ ((uint)fVar36 ^ (uint)-fVar36) & -(uint)((int)(uVar27 >> 0x20) == 0));
										UVar40 = UnityEngine_Camera.WorldToViewportPoint(this.cam,position);
										if (this.cam == null) goto LAB_02a64040;
										fVar24 = UnityEngine_Camera.get_nearClipPlane(this.cam);
										uVar18 = uVar18 + 1;
										bVar6 = (bool)(bVar6 & (UVar40.y <= 1.0 && (0.0 <= UVar40.y && (UVar40.x <= 1.0 && (0.0 <= UVar40.x && fVar24 < UVar40.z)))));
									} while (uVar18 != 8);
									if (bVar6) {
										pUVar8 =  UnityEngine_Renderer.get_sharedMaterial(x);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar6 = UnityEngine_Object.op_Inequality(pUVar8,null);
										if (bVar6) {
											if (pUVar8 == null) goto LAB_02a64040;
											bVar6 = UnityEngine_Material.HasProperty(pUVar8,"_HoloClip");
											if ((bVar6) && (fVar24 = UnityEngine_Material.GetFloat(pUVar8,"_HoloClip"), 0.5 < fVar24)) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												x_00 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<ArsenalMirrorPanel>__);
												bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
												if (bVar6) {
													pMVar14 = extraout_x1;
													if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
														pMVar14 = extraout_x1_00;
													}
													bVar6 = Wardraft_Dev_MenuHandPoseTest.LabelInWindow(__this_02,pMVar14);
													if (!bVar6) goto LAB_02a63eb8;
												}
											}
										}
										uVar29 = (ulong)(uint)fVar30;
										pUVar10 = Wardraft_Dev_MenuHandPoseTest.Shot(this,root,eye,c,x,method);
										if (px == null) goto LAB_02a64040;
										pMVar14 = extraout_x1_01;
										if (0 < (int)px.Length) {
											iVar23 = 0;
											uVar27 = 0;
											uVar16 = px.Length & 0xffffffff;
											do {
												if (uVar16 <= uVar27) goto LAB_02a64044;
												if (pUVar10 == null) goto LAB_02a64040;
												if ((uint)pUVar10.Length <= uVar27) goto LAB_02a64044;
												uVar18 = (&px[0].rgba)[uVar27];
												uVar2 = (&pUVar10[0].rgba)[uVar27];
												iVar21 = (uVar18 & 0xff) - (uVar2 & 0xff);
												uVar3 = uVar18 >> 8 & 0xff;
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													iVar19 = -iVar21;
													if (-1 < iVar21) {
														iVar19 = iVar21;
													}
													iVar21 = uVar3 - (uVar2 >> 8 & 0xff);
													pMVar14 = extraout_x1_03;
												}
												else {
													iVar19 = -iVar21;
													if (-1 < iVar21) {
														iVar19 = iVar21;
													}
													iVar21 = uVar3 - (uVar2 >> 8 & 0xff);
												}
												uVar18 = uVar18 >> 0x10 & 0xff;
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													iVar22 = -iVar21;
													if (-1 < iVar21) {
														iVar22 = iVar21;
													}
													iVar21 = uVar18 - (uVar2 >> 0x10 & 0xff);
													pMVar14 = extraout_x1_05;
												}
												else {
													iVar22 = -iVar21;
													if (-1 < iVar21) {
														iVar22 = iVar21;
													}
													iVar21 = uVar18 - (uVar2 >> 0x10 & 0xff);
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													pMVar14 = extraout_x1_07;
												}
												uVar18 = (uint)px.Length;
												uVar16 = (ulong)uVar18;
												iVar1 = -iVar21;
												if (-1 < iVar21) {
													iVar1 = iVar21;
												}
												uVar27 = uVar27 + 1;
												if (6 < (uint)(iVar22 + iVar19 + iVar1)) {
													iVar23 = iVar23 + 1;
												}
											} while ((long)uVar27 < (long)(int)uVar18);
											if (iVar23 != 0) goto LAB_02a63eb8;
										}
										if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pMVar14 = extraout_x1_08;
										}
										pSVar13 = Wardraft_Dev_MenuHandPoseTest.Short(pSVar13,pMVar14);
										UStack_b8.m_Center.x = 0.0;
										pIVar12 = func_0x02600b74(int_TypeInfo,&UStack_b8);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar6 = UnityEngine_Object.op_Implicit(pUVar8);
										pSVar11 = " '{0}'(px {1}, q {2})";
										if (bVar6) {
											if (pUVar8 == null) goto LAB_02a64040;
											UStack_b8.m_Center.x = (float)UnityEngine_Material.get_renderQueue(pUVar8);
										}
										else {
											UStack_b8.m_Center.x = -NAN;
										}
										method = func_0x02600b74(int_TypeInfo,&UStack_b8);
										pSVar13 = System_String.Format(pSVar11,pSVar13,pIVar12, method);
										if (__this_00 == null) goto LAB_02a64040;
										iStack_fc = iStack_fc + 1;
										System_Text_StringBuilder.Append(__this_00,pSVar13);
									}
								}
							}
						}
					}
		LAB_02a63eb8:
					uVar18 = (uint)pSVar7.Length;
					uVar17 = uVar17 + 1;
				} while ((int)uVar17 < (int)uVar18);
			}
			if (0 < iStack_fc) {
				if (label == null) goto LAB_02a64040;
				pSVar11 = System_String.Replace(label,0x20,0x5f);
				pSVar13 = ".png";
				pSVar11 = System_String.Concat("Logs/menu_handpose_",pSVar11,".png");
				if ((Wardraft_Dev_MenuHandPoseTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuHandPoseTest_TypeInfo);
				}
				Wardraft_Dev_MenuHandPoseTest.SavePng(px,pSVar11,pSVar13);
			}
			UStack_b8.m_Center.x = fVar20;
			pIVar12 = func_0x02600b74(int_TypeInfo,&UStack_b8);
			pMVar14 = 0x0;
			str0 = System_String.Format("{0}: {1} labels active with text, every one draws > 0 px",label,pIVar12);
			pSVar13 = " -- NOT SHOWN:";
			pSVar11 = "";
			if (0 < iStack_fc) {
				if (__this_00 == null) {
					pSVar11 = 0x0;
				}
				else {
					pSVar11 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
				}
				pSVar11 = System_String.Concat(pSVar13,pSVar11);
			}
			pSVar13 = System_String.Concat(str0,pSVar11);
			if (this != null) {
				Wardraft_Dev_MenuHandPoseTest.Check(this,0 < (int)fVar20 && iStack_fc == 0,pSVar13,pMVar14);
				return;
			}
		}
		LAB_02a64040:
		ThrowNullReferenceException();
	}

	private static void SavePng(Color32[] px, string rel)
	{
		UnityEngine_Texture2D_o *this;
		System_String_o *pSVar1;
		System_String_o *path2;
		System_Byte_array *bytes;

		this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x200,0x200,4,false);
		if (this != null) {
			UnityEngine_Texture2D.SetPixels32(this,px);
			UnityEngine_Texture2D.Apply(this);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = UnityEngine_Application.get_dataPath();
			path2 = System_String.Concat("../",rel);
			if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = System_IO_Path.Combine(pSVar1,path2);
			bytes = UnityEngine_ImageConversion.EncodeToPNG(this);
			System_IO_File.WriteAllBytes(pSVar1,bytes);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,this);
			return;
		}
		ThrowNullReferenceException();
	}

	private static bool LabelInWindow(TextMeshPro t)
	{
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector4_o UVar2;
		UnityEngine_Matrix4x4_o UStack_c0;
		UnityEngine_Matrix4x4_o UStack_80;

		UStack_80.m22 = 0.0;
		UStack_80.m32 = 0.0;
		UStack_80.m02 = 0.0;
		UStack_80.m12 = 0.0;
		UStack_80.m23 = 0.0;
		UStack_80.m33 = 0.0;
		UStack_80.m03 = 0.0;
		UStack_80.m13 = 0.0;
		UStack_80.m20 = 0.0;
		UStack_80.m30 = 0.0;
		UStack_80.m00 = 0.0;
		UStack_80.m10 = 0.0;
		UStack_80.m21 = 0.0;
		UStack_80.m31 = 0.0;
		UStack_80.m01 = 0.0;
		UStack_80.m11 = 0.0;
		UnityEngine_Shader.GetGlobalMatrix(&UStack_c0,"_HoloClipMatrix");
		UStack_80.m20 = UStack_c0.m20;
		UStack_80.m30 = UStack_c0.m30;
		UStack_80.m00 = UStack_c0.m00;
		UStack_80.m10 = UStack_c0.m10;
		UStack_80.m21 = UStack_c0.m21;
		UStack_80.m31 = UStack_c0.m31;
		UStack_80.m01 = UStack_c0.m01;
		UStack_80.m11 = UStack_c0.m11;
		UStack_80.m22 = UStack_c0.m22;
		UStack_80.m32 = UStack_c0.m32;
		UStack_80.m02 = UStack_c0.m02;
		UStack_80.m12 = UStack_c0.m12;
		UStack_80.m23 = UStack_c0.m23;
		UStack_80.m33 = UStack_c0.m33;
		UStack_80.m03 = UStack_c0.m03;
		UStack_80.m13 = UStack_c0.m13;
		UVar2 = UnityEngine_Shader.GetGlobalVector("_HoloClipY");
		if ((t != null) && (this = TMPro_TextMeshPro.get_transform(t), this != null)) {
			UVar1 = UnityEngine_Transform.get_position(this);
			UVar1 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_80,UVar1);
			return UVar2.x + 0.01 < UVar1.y && UVar1.y < UVar2.y + -0.01;
		}
		ThrowNullReferenceException();
	}

	private static string Short(string s)
	{
		int iVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o **ppSVar4;
		undefined8 uVar5;
		System_String_o *pSVar6;

		if (s._stringLength < 0x13) {
			return s;
		}
		iVar1 = s._stringLength;
		if (iVar1 < 0) {
			func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
			uVar2 = func_0x02600c80();
			uVar3 = func_0x02600a20(&"startIndex");
			ppSVar4 = &"startIndex cannot be larger than length of string.";
		}
		else {
			if (-1 < iVar1 + -0x12) {
				if (iVar1 == 0x12) {
					return s;
				}
				pSVar6 = func_0x026167fc(0x12);
				FUN_04b7d82c(&pSVar6._firstChar,&s._firstChar,0x24,0);
				return pSVar6;
			}
			func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
			uVar2 = func_0x02600c80();
			uVar3 = func_0x02600a20(&"length");
			ppSVar4 = &"Index and length must refer to a location within the string.";
		}
		uVar5 = func_0x02600a20(ppSVar4);
		FUN_04aa2428(uVar2,uVar3,uVar5,0);
		uVar3 = func_0x02600a20(&Method_System_String_Substring__);
		FUN_02600b5c(uVar2,uVar3);
	}

	private void Audit()
	{
		int iVar1;
		int index;
		System_ValueTuple_object__object__o item;
		System_ValueTuple_object__object__o item_00;
		System_ValueTuple_object__object__o item_01;
		System_ValueTuple_object__object__o item_02;
		System_ValueTuple_object__object__o item_03;
		System_ValueTuple_object__object__o item_04;
		MethodInfo *pMVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Component_o *__this_00;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		System_Collections_Generic_List_T__o *__this_01;
		System_Object_array *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Collections_Generic_List_object__o *pSVar10;
		System_Text_StringBuilder_o *__this_02;
		UnityEngine_GameObject_o *__this_03;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_Material_o *pUVar12;
		UnityEngine_Object_o *__this_04;
		UnityEngine_Object_o *pUVar13;
		long lVar14;
		System_String_o *pSVar15;
		Il2CppObject *pIVar16;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *str1;
		undefined8 uVar17;
		MethodInfo *extraout_x1;
		uint uVar18;
		System_Object_array *pSVar19;
		UnityEngine_LineRenderer_c *pUVar20;
		uint uVar21;
		int index_00;
		UnityEngine_Renderer_o *__this_05;
		int iStack_120;
		int iStack_11c;
		undefined1 auStack_110 [4];
		float fStack_10c;
		Il2CppObject *pIStack_108;
		UnityEngine_Object_o *pUStack_100;
		UnityEngine_Component_o *pUStack_f8;
		undefined1 auStack_f0 [8];
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined1 auStack_b0 [8];
		Il2CppObject *pIStack_a8;
		UnityEngine_Object_o *pUStack_a0;
		UnityEngine_Component_o *pUStack_98;
		undefined1 auStack_90 [8];
		Il2CppObject *pIStack_88;
		UnityEngine_Object_o *pUStack_80;
		int iStack_68;
		int iStack_64;

		auStack_90 = (undefined1  [8])0x0;
		pIStack_88 = 0x0;
		pUStack_80 = 0x0;
		auStack_d0._0_4_ = 0.0;
		auStack_d0._4_4_ = 0.0;
		uStack_c8 = 0x0;
		uStack_c0 = 0x0;
		pIStack_a8 = 0x0;
		auStack_b0 = (undefined1  [8])0x0;
		pUStack_98 = 0x0;
		pUStack_a0 = 0x0;
		auStack_f0._0_4_ = 0.0;
		auStack_f0._4_4_ = 0.0;
		uStack_e8 = 0x0;
		uStack_e0 = 0x0;
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Transform>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>__ctor__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ArsenalMirrorPanel>__);
		if (pSVar8 != null) {
			uVar18 = (uint)pSVar8.Length;
			if (0 < (int)uVar18) {
				uVar21 = 0;
				do {
					if (uVar18 <= uVar21) goto LAB_02a653ac;
					if (pSVar8[(int)uVar21] == null) goto LAB_02a6539c;
					pUVar9 = UnityEngine_Component.get_transform(pSVar8[(int)uVar21]);
					auStack_110 = (undefined1  [4])0x0;
					fStack_10c = 0.0;
					pIStack_108 = 0x0;
					System_ValueTuple<object,_object>.ctor(auStack_110, "mirror",pUVar9, Method_System_ValueTuple<string,_Transform>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_Add__;
					if (__this_01 == null) goto LAB_02a6539c;
					item.Item1._4_4_ = fStack_10c;
					item.Item1._0_4_ = auStack_110;
					item.Item2 = pIStack_108;
					pSVar19 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					if (pSVar19 == null) goto LAB_02a6539c;
					uVar18 = __this_01._size;
					if (uVar18 < (uint)pSVar19.Length) {
						__this_01._size = uVar18 + 1;
						pSVar19[(long)(int)uVar18 * 2] = CONCAT44(fStack_10c,auStack_110);
						pSVar19[(long)(int)uVar18 * 2 + 1] = pIStack_108;
						func_0x026009b8(pSVar19.m_Items + (long)(int)uVar18 * 2,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_01,item, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					uVar18 = (uint)pSVar8.Length;
					uVar21 = uVar21 + 1;
				} while ((int)uVar21 < (int)uVar18);
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 =  Wardraft_Match_Leaderboard.All;
			if (pSVar10 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_110,pSVar10,  Method_System_Collections_Generic_List<Leaderboard>_GetEnumerator__);
				auStack_90 = (undefined1  [8])CONCAT44(fStack_10c,auStack_110);
				pIStack_88 = pIStack_108;
				pUStack_80 = pUStack_100;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_MoveNext__), pUVar3 = pUStack_80, bVar4) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar3,null);
					if (bVar4) {
						bVar4 = UnityEngine_Behaviour.get_isActiveAndEnabled(pUVar3);
						if (bVar4) {
							pUVar9 = UnityEngine_Component.get_transform(pUVar3);
							pUVar9 = UnityEngine_Transform.Find(pUVar9,"[Leaderboard]");
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
							if (bVar4) {
								pUVar9 = UnityEngine_Component.get_transform(pUVar3);
								pUVar9 = UnityEngine_Transform.Find(pUVar9,"[Leaderboard]");
								auStack_110 = (undefined1  [4])0x0;
								fStack_10c = 0.0;
								pIStack_108 = 0x0;
								System_ValueTuple<object,_object>.ctor(auStack_110, "board",pUVar9, Method_System_ValueTuple<string,_Transform>__ctor__);
								pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_Add__;
								item_00.Item1._4_4_ = fStack_10c;
								item_00.Item1._0_4_ = auStack_110;
								item_00.Item2 = pIStack_108;
								pSVar8 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								uVar18 = __this_01._size;
								if (uVar18 < (uint)pSVar8.Length) {
									__this_01._size = uVar18 + 1;
									pSVar8[(long)(int)uVar18 * 2] = CONCAT44(fStack_10c,auStack_110);
									pSVar8[(long)(int)uVar18 * 2 + 1] = pIStack_108;
									func_0x026009b8(pSVar8.m_Items + (long)(int)uVar18 * 2,0);
								}
								else {
									System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_01,item_00, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_Dispose__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<StationUi>__);
				if (pSVar8 != null) {
					uVar18 = (uint)pSVar8.Length;
					if (0 < (int)uVar18) {
						uVar21 = 0;
						do {
							if (uVar18 <= uVar21) goto LAB_02a653ac;
							if (pSVar8[(int)uVar21] == null) goto LAB_02a6539c;
							pUVar9 = UnityEngine_Component.get_transform(pSVar8[(int)uVar21]);
							auStack_110 = (undefined1  [4])0x0;
							fStack_10c = 0.0;
							pIStack_108 = 0x0;
							System_ValueTuple<object,_object>.ctor(auStack_110, "station ui",pUVar9, Method_System_ValueTuple<string,_Transform>__ctor__);
							pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_Add__;
							if (__this_01 == null) goto LAB_02a6539c;
							item_01.Item1._4_4_ = fStack_10c;
							item_01.Item1._0_4_ = auStack_110;
							item_01.Item2 = pIStack_108;
							pSVar19 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pSVar19 == null) goto LAB_02a6539c;
							uVar18 = __this_01._size;
							if (uVar18 < (uint)pSVar19.Length) {
								__this_01._size = uVar18 + 1;
								pSVar19[(long)(int)uVar18 * 2] = CONCAT44(fStack_10c,auStack_110);
								pSVar19[(long)(int)uVar18 * 2 + 1] = pIStack_108;
								func_0x026009b8(pSVar19.m_Items + (long)(int)uVar18 * 2,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_01,item_01, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							uVar18 = (uint)pSVar8.Length;
							uVar21 = uVar21 + 1;
						} while ((int)uVar21 < (int)uVar18);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<StationPanel>__);
					if (pSVar8 != null) {
						uVar18 = (uint)pSVar8.Length;
						if (0 < (int)uVar18) {
							uVar21 = 0;
							do {
								if (uVar18 <= uVar21) goto LAB_02a653ac;
								if (pSVar8[(int)uVar21] == null) goto LAB_02a6539c;
								pUVar9 = UnityEngine_Component.get_transform(pSVar8[(int)uVar21]);
								auStack_110 = (undefined1  [4])0x0;
								fStack_10c = 0.0;
								pIStack_108 = 0x0;
								System_ValueTuple<object,_object>.ctor(auStack_110, "station panel",pUVar9, Method_System_ValueTuple<string,_Transform>__ctor__);
								pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_Add__;
								if (__this_01 == null) goto LAB_02a6539c;
								item_02.Item1._4_4_ = fStack_10c;
								item_02.Item1._0_4_ = auStack_110;
								item_02.Item2 = pIStack_108;
								pSVar19 = __this_01._items;
								__this_01._version = __this_01._version + 1;
								if (pSVar19 == null) goto LAB_02a6539c;
								uVar18 = __this_01._size;
								if (uVar18 < (uint)pSVar19.Length) {
									__this_01._size = uVar18 + 1;
									pSVar19[(long)(int)uVar18 * 2] = CONCAT44(fStack_10c,auStack_110);
									pSVar19[(long)(int)uVar18 * 2 + 1] = pIStack_108;
									func_0x026009b8(pSVar19.m_Items + (long)(int)uVar18 * 2,0);
								}
								else {
									System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_01,item_02, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								uVar18 = (uint)pSVar8.Length;
								uVar21 = uVar21 + 1;
							} while ((int)uVar21 < (int)uVar18);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<BundleStation>__);
						if (pSVar8 != null) {
							uVar18 = (uint)pSVar8.Length;
							if (0 < (int)uVar18) {
								uVar21 = 0;
								do {
									if (uVar18 <= uVar21) goto LAB_02a653ac;
									if (pSVar8[(int)uVar21] == null) goto LAB_02a6539c;
									pUVar9 = UnityEngine_Component.get_transform(pSVar8[(int)uVar21]);
									auStack_110 = (undefined1  [4])0x0;
									fStack_10c = 0.0;
									pIStack_108 = 0x0;
									System_ValueTuple<object,_object>.ctor(auStack_110, "bundle station",pUVar9, Method_System_ValueTuple<string,_Transform>__ctor__);
									pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_Add__;
									if (__this_01 == null) goto LAB_02a6539c;
									item_03.Item1._4_4_ = fStack_10c;
									item_03.Item1._0_4_ = auStack_110;
									item_03.Item2 = pIStack_108;
									pSVar19 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									if (pSVar19 == null) goto LAB_02a6539c;
									uVar18 = __this_01._size;
									if (uVar18 < (uint)pSVar19.Length) {
										__this_01._size = uVar18 + 1;
										pSVar19[(long)(int)uVar18 * 2] = CONCAT44(fStack_10c,auStack_110);
										pSVar19[(long)(int)uVar18 * 2 + 1] = pIStack_108;
										func_0x026009b8(pSVar19.m_Items + (long)(int)uVar18 * 2,0);
									}
									else {
										System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_01,item_03, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
									uVar18 = (uint)pSVar8.Length;
									uVar21 = uVar21 + 1;
								} while ((int)uVar21 < (int)uVar18);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar8 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HealthWatch>__);
							if (pSVar8 != null) {
								uVar18 = (uint)pSVar8.Length;
								if (0 < (int)uVar18) {
									uVar21 = 0;
									do {
										if (uVar18 <= uVar21) {
		LAB_02a653ac:
											ThrowIndexOutOfRangeException();
										}
										if (pSVar8[(int)uVar21] == null) goto LAB_02a6539c;
										pUVar9 = UnityEngine_Component.get_transform(pSVar8[(int)uVar21]);
										auStack_110 = (undefined1  [4])0x0;
										fStack_10c = 0.0;
										pIStack_108 = 0x0;
										System_ValueTuple<object,_object>.ctor(auStack_110, "watch",pUVar9,  Method_System_ValueTuple<string,_Transform>__ctor__);
										pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_Add__;
										if (__this_01 == null) goto LAB_02a6539c;
										item_04.Item1._4_4_ = fStack_10c;
										item_04.Item1._0_4_ = auStack_110;
										item_04.Item2 = pIStack_108;
										pSVar19 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar19 == null) goto LAB_02a6539c;
										uVar18 = __this_01._size;
										if (uVar18 < (uint)pSVar19.Length) {
											__this_01._size = uVar18 + 1;
											pSVar19[(long)(int)uVar18 * 2] = CONCAT44(fStack_10c,auStack_110);
											pSVar19[(long)(int)uVar18 * 2 + 1] = pIStack_108;
											func_0x026009b8(pSVar19.m_Items + (long)(int)uVar18 * 2,0);
										}
										else {
											System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_01,item_04, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										uVar18 = (uint)pSVar8.Length;
										uVar21 = uVar21 + 1;
									} while ((int)uVar21 < (int)uVar18);
								}
								__this_02 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
								System_Text_StringBuilder.ctor(__this_02);
								if (__this_01 != null) {
									System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_110,__this_01,  Method_System_Collections_Generic_List<ValueTuple<string,_Transform>>_GetEnumerator__);
									auStack_b0 = (undefined1  [8])CONCAT44(fStack_10c,auStack_110);
									iStack_120 = 0;
									iStack_11c = 0;
									pIStack_a8 = pIStack_108;
									pUStack_98 = pUStack_f8;
									pUStack_a0 = pUStack_100;
									while (bVar4 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext( auStack_b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Transform>>_MoveNext__), __this_00 = pUStack_98, pUVar3 = pUStack_a0, bVar4) {
										pSVar10 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
										System_Collections_Generic_List<object>.ctor(pSVar10, Method_System_Collections_Generic_List<Renderer>__ctor__);
										pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
										uVar18 = (uint)pSVar8.Length;
										if (0 < (int)uVar18) {
											uVar21 = 0;
											do {
												__this_05 = pSVar8[(int)uVar21];
												bVar4 = UnityEngine_Renderer.get_enabled(__this_05);
												if (bVar4) {
													__this_03 = UnityEngine_Component.get_gameObject(__this_05);
													bVar4 = UnityEngine_GameObject.get_activeInHierarchy(__this_03);
													if (bVar4) {
														pUVar11 =  UnityEngine_Renderer.get_sharedMaterial(__this_05);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
														if (!bVar4) {
															pUVar12 = UnityEngine_Renderer.get_sharedMaterial(__this_05);
															iVar6 = UnityEngine_Material.get_renderQueue(pUVar12);
															pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
															if ((((0x9c3 < iVar6) && (pUVar20 = __this_05.klass, pUVar20 !=  UnityEngine_ParticleSystemRenderer_TypeInfo)) && (pUVar20 != UnityEngine_LineRenderer_TypeInfo)) && (pUVar20 != UnityEngine_TrailRenderer_TypeInfo)) {
																pSVar19 = pSVar10._items;
																pSVar10._version = pSVar10._version + 1;
																uVar18 = pSVar10._size;
																if (uVar18 < (uint)pSVar19.Length) {
																	pSVar10._size = uVar18 + 1;
																	pSVar19[(int)uVar18] = __this_05;
																	func_0x026009b8(pSVar19.m_Items + (int)uVar18,__this_05);
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(pSVar10,__this_05, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																}
															}
														}
													}
												}
												uVar18 = (uint)pSVar8.Length;
												uVar21 = uVar21 + 1;
											} while ((int)uVar21 < (int)uVar18);
										}
										iVar6 = pSVar10._size;
										iStack_11c = iVar6 + iStack_11c;
										if (0 < iVar6) {
											index_00 = 0;
											do {
												iVar1 = index_00 + 1;
												index = iVar1;
												if (iVar1 < iVar6) {
													do {
														pUVar11 =  System_Collections_Generic_List<object>.get_Item(pSVar10,index_00,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
														__this_04 =  System_Collections_Generic_List<object>.get_Item(pSVar10,index,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
														pUVar13 =  UnityEngine_Component.GetComponent<object>(pUVar11,  Method_UnityEngine_Component_GetComponent<TMP_Text>__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
														if (bVar4) {
															bVar4 = true;
														}
														else {
															pUVar13 =  UnityEngine_Component.GetComponent<object>(pUVar11,  Method_UnityEngine_Component_GetComponent<TMP_SubMesh>__);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar4 = UnityEngine_Object.op_Inequality(pUVar13,null);
														}
														pUVar13 =  UnityEngine_Component.GetComponent<object>(__this_04,  Method_UnityEngine_Component_GetComponent<TMP_Text>__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar5 = UnityEngine_Object.op_Inequality(pUVar13,null);
														if (bVar5) {
															bVar5 = true;
														}
														else {
															pUVar13 =  UnityEngine_Component.GetComponent<object>(__this_04,  Method_UnityEngine_Component_GetComponent<TMP_SubMesh>__);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar5 = UnityEngine_Object.op_Inequality(pUVar13,null);
														}
														if ((bVar5 & bVar4) == 0) {
															pUVar12 = UnityEngine_Renderer.get_sharedMaterial(pUVar11);
															iVar6 = UnityEngine_Material.get_renderQueue(pUVar12);
															pUVar12 = UnityEngine_Renderer.get_sharedMaterial(__this_04);
															iVar7 = UnityEngine_Material.get_renderQueue(pUVar12);
															if (iVar6 == iVar7) {
																UnityEngine_Renderer.get_bounds(auStack_110, pUVar11);
																auStack_d0._0_4_ = auStack_110;
																auStack_d0._4_4_ = fStack_10c;
																uStack_c8 = pIStack_108;
																uStack_c0 = pUStack_100;
																UnityEngine_Renderer.get_bounds(auStack_110, __this_04);
																auStack_f0._0_4_ = auStack_110;
																auStack_f0._4_4_ = fStack_10c;
																uStack_e8 = pIStack_108;
																uStack_e0 = pUStack_100;
																UnityEngine_Bounds.Expand(auStack_d0,0.004);
																UnityEngine_Bounds.Expand(auStack_f0,0.004);
																if ((float)auStack_d0._0_4_ - uStack_c8._4_4_ <= (float)auStack_f0._0_4_ + uStack_e8._4_4_) {
																	if ((((float)auStack_f0._4_4_ - (float)uStack_e0 <= (float)auStack_d0._4_4_ + (float)uStack_c0) && ((float)auStack_f0._0_4_ - uStack_e8._4_4_ <= (float)auStack_d0._0_4_ + uStack_c8._4_4_)) && ((float)auStack_d0._4_4_ - (float)uStack_c0 <= (float)auStack_f0._4_4_ + (float)uStack_e0)) {
																		if ((((float)uStack_c8 - uStack_c0._4_4_ <= (float)uStack_e8 + uStack_e0._4_4_) && ((float)uStack_e8 - uStack_e0._4_4_ <= (float)uStack_c8 + uStack_c0._4_4_)) && (iStack_120 = iStack_120 + 1, iStack_120 < 0xc)) {
																			pSVar8 =  func_0x02600adc(object___TypeInfo,4);
																			pSVar8[0] = pUVar3;
																			func_0x026009b8(pSVar8.m_Items,pUVar3);
																			pSVar15 = UnityEngine_Object.get_name(pUVar11);
																			pSVar8[1] = pSVar15;
																			func_0x026009b8(pSVar8.m_Items + 1,pSVar15);
																			pSVar15 = UnityEngine_Object.get_name(__this_04);
																			pSVar8[2] = pSVar15;
																			func_0x026009b8(pSVar8.m_Items + 2,pSVar15);
																			pUVar12 = UnityEngine_Renderer.get_sharedMaterial(pUVar11);
																			auStack_110 = (undefined1  [4]) UnityEngine_Material.get_renderQueue(pUVar12);
																			pIVar16 =  func_0x02600b74(int_TypeInfo,auStack_110);
																			pSVar8[3] = pIVar16;
																			func_0x026009b8(pSVar8.m_Items + 3,pIVar16);
																			pSVar15 = System_String.Format(" [{0}: {1} / {2} q{3}]",pSVar8);
																			System_Text_StringBuilder.Append(__this_02,pSVar15);
																		}
																	}
																}
															}
														}
														iVar6 = pSVar10._size;
														index = index + 1;
													} while (index < iVar6);
												}
												index_00 = iVar1;
											} while (iVar1 < iVar6);
										}
									}
									System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Transform>>_Dispose__);
									auStack_110 = (undefined1  [4])__this_01._size;
									pIVar16 = func_0x02600b74(int_TypeInfo,auStack_110);
									iStack_64 = iStack_11c;
									arg1 = func_0x02600b74(int_TypeInfo,&iStack_64);
									iStack_68 = iStack_120;
									arg2 = func_0x02600b74(int_TypeInfo,&iStack_68);
									pSVar15 = System_String.Format("queue audit: {0} menus, {1} transparent renderers, overlapping same-queue pairs (= sorted by distance) = {2}",pIVar16,arg1,arg2);
									if (__this_02 == null) {
										str1 = 0x0;
									}
									else {
										str1 =  (*(__this_02.klass.vtable)._3_ToString.methodPtr) (__this_02,(__this_02.klass.vtable)._3_ToString.method);
									}
									pSVar15 = System_String.Concat(pSVar15,str1);
									if (this != null) {
										Wardraft_Dev_MenuHandPoseTest.Check(this,iStack_120 == 0,pSVar15,arg2);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02a6539c:
		ThrowNullReferenceException();
	}

	private void Sheet(string name, Vector3 eye, Vector3 c)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		System_String_o **ppSVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_RenderTexture_o *value_00;
		System_String_o *__this_01;
		System_Collections_Generic_List_Texture2D__o *__this_02;
		System_Collections_Generic_List_string__o *pSVar7;
		UnityEngine_Texture2D_array *pUVar8;
		System_String_array *pSVar9;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o forward;

		if (this.sheetCam != null) {
			__this_00 = UnityEngine_Component.get_transform(this.sheetCam);
			forward.x = c.x - eye.x;
			forward.y = c.y - eye.y;
			forward.z = c.z - eye.z;
			rotation = UnityEngine_Quaternion.LookRotation(forward);
			if (__this_00 != null) {
				UnityEngine_Transform.SetPositionAndRotation(__this_00,eye,rotation);
				value = UnityEngine_RenderTexture.GetTemporary(0x180,0x180,0x18,0,2,1);
				if (this.sheetCam != null) {
					UnityEngine_Camera.set_targetTexture(this.sheetCam,value);
					if (this.sheetCam != null) {
						UnityEngine_Camera.Render(this.sheetCam);
						if (this.sheetCam != null) {
							UnityEngine_Camera.Render(this.sheetCam);
							if (this.sheetCam != null) {
								UnityEngine_Camera.set_targetTexture(this.sheetCam,null);
								value_00 = UnityEngine_RenderTexture.get_active();
								UnityEngine_RenderTexture.set_active(value);
								__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
								UnityEngine_Texture2D.ctor(__this_01,0x180,0x180,3,false);
								if (__this_01 != null) {
									UnityEngine_Texture2D.ReadPixels(__this_01, (UnityEngine_Rect_o)(ZEXT816(0x43c0000043c00000) << 0x40),0,0);
									UnityEngine_Texture2D.Apply(__this_01);
									UnityEngine_RenderTexture.set_active(value_00);
									UnityEngine_RenderTexture.ReleaseTemporary(value);
									pMVar5 = Method_System_Collections_Generic_List<Texture2D>_Add__;
									__this_02 = this.sheet;
									if (__this_02 != null) {
										pUVar8 = __this_02._items;
										__this_02._version = __this_02._version + 1;
										if (pUVar8 != null) {
											uVar2 = __this_02._size;
											if (uVar2 < (uint)pUVar8.Length) {
												__this_02._size = uVar2 + 1;
												ppSVar6 = (System_String_o **)(pUVar8.m_Items + (int)uVar2);
												*ppSVar6 = __this_01;
		code_r0x026009b8:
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
											System_Collections_Generic_List<object>.AddWithResize(__this_02, __this_01, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
											pMVar5 = Method_System_Collections_Generic_List<string>_Add__;
											pSVar7 = this.sheetNames;
											if (pSVar7 != null) {
												pSVar9 = pSVar7._items;
												pSVar7._version = pSVar7._version + 1;
												if (pSVar9 != null) {
													uVar2 = pSVar7._size;
													if (uVar2 < (uint)pSVar9.Length) {
														pSVar7._size = uVar2 + 1;
														ppSVar6 = pSVar9.m_Items + (int)uVar2;
														*ppSVar6 = name;
													}
													else {
														uVar2 = pSVar7._size;
														FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
														pSVar9 = pSVar7._items;
														pSVar7._size = uVar2 + 1;
														ppSVar6 = pSVar9.m_Items + (int)uVar2;
														*ppSVar6 = name;
													}
													goto code_r0x026009b8;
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
		ThrowNullReferenceException();
	}

	private void SaveSheet()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Texture2D_o *__this_00;
		UnityEngine_Color32_array *pUVar4;
		System_Collections_Generic_List_Texture2D__o *pSVar5;
		UnityEngine_Texture2D_o *__this_01;
		UnityEngine_Object_o *obj;
		System_String_o *pSVar6;
		System_String_o *path;
		System_Byte_array *bytes;
		UnityEngine_Texture2D_array *__this_02;
		System_IndexOutOfRangeException_o *__this_03;
		System_String_o **ppSVar7;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		uint index;

		if (this.sheet != null) {
			iVar1 = this.sheet._size;
			if (iVar1 == 0) {
				return;
			}
			iVar1 = (iVar1 + 5) / 6;
			__this_00 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo,method);
			UnityEngine_Texture2D.ctor(__this_00,0x900,iVar1 * 0x180,3,false);
			if (__this_00 != null) {
				iVar2 = (*(__this_00.klass.vtable)._4_get_width.methodPtr) (__this_00,(__this_00.klass.vtable)._4_get_width.method);
				iVar3 = (*(__this_00.klass.vtable)._6_get_height.methodPtr) (__this_00,(__this_00.klass.vtable)._6_get_height.method);
				pUVar4 =  func_0x02600adc(UnityEngine_Color32___TypeInfo,iVar3 * iVar2);
				UnityEngine_Texture2D.SetPixels32(__this_00,pUVar4);
				pSVar5 = this.sheet;
				if (pSVar5 != null) {
					iVar2 = 0;
					index = 0;
					do {
						if (pSVar5._size <= (int)index) {
							UnityEngine_Texture2D.Apply(__this_00);
							if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar6 = UnityEngine_Application.get_dataPath();
							if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(System_IO_Path_TypeInfo);
							}
							pSVar6 = System_IO_Path.Combine(pSVar6,"../References/fixes_1122/for_user");
							System_IO_Directory.CreateDirectory(pSVar6);
							path = System_IO_Path.Combine(pSVar6,"menu_poses_sheet.png");
							bytes = UnityEngine_ImageConversion.EncodeToPNG(__this_00);
							System_IO_File.WriteAllBytes(path,bytes);
							pSVar6 = System_IO_Path.Combine(pSVar6,"menu_poses_sheet.txt");
							System_IO_File.WriteAllLines(pSVar6,this.sheetNames);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(__this_00);
							pSVar5 = this.sheet;
							if (pSVar5 != null) {
								iVar1 = pSVar5._size;
								pSVar5._size = 0;
								pSVar5._version = pSVar5._version + 1;
								if (iVar1 < 1) {
									return;
								}
								__this_02 = pSVar5._items;
								if (__this_02 == null) {
									func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
									__this_03 = func_0x02600c80();
									uVar8 = func_0x02600a20(&"array");
									FUN_04a9ebd0(__this_03,uVar8,0);
								}
								else {
									if (iVar1 < 0) {
										func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
										__this_03 = func_0x02600c80();
										ppSVar7 = &"length < 0";
									}
									else {
										iVar2 = func_0x025b41e4(__this_02,0);
										if (iVar2 < 1) {
											iVar3 = System_Array.get_Length(__this_02,method_00);
											if (-iVar2 <= iVar3 - iVar1) {
												iVar3 = func_0x0569a350((__this_02.obj).klass);
												memset((UnityEngine_Texture2D_o **) ((long)__this_02.m_Items + (long)iVar3 * (long)-iVar2),0, (long)(iVar3 * iVar1));
												return;
											}
											func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
											__this_03 = func_0x02600c80();
											ppSVar7 = &"index + length > size";
										}
										else {
											func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
											__this_03 = func_0x02600c80();
											ppSVar7 = &"index < lower bound";
										}
									}
									pSVar6 = func_0x02600a20(ppSVar7);
									System_IndexOutOfRangeException.ctor(__this_03,pSVar6);
								}
								uVar8 = func_0x02600a20(&Method_System_Array_Clear__);
								FUN_02600b5c(__this_03,uVar8);
							}
							break;
						}
						__this_01 =  System_Collections_Generic_List<object>.get_Item(pSVar5,index,  Method_System_Collections_Generic_List<Texture2D>_get_Item__);
						if (__this_01 == null) break;
						pUVar4 = UnityEngine_Texture2D.GetPixels32(__this_01);
						UnityEngine_Texture2D.SetPixels32(__this_00,iVar2 + (index / 6) * -0x900,(iVar1 + ~(index / 6)) * 0x180,0x180, 0x180,pUVar4);
						if (this.sheet == null) break;
						obj =  System_Collections_Generic_List<object>.get_Item(this.sheet,index,  Method_System_Collections_Generic_List<Texture2D>_get_Item__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(obj);
						pSVar5 = this.sheet;
						index = index + 1;
						iVar2 = iVar2 + 0x180;
					} while (pSVar5 != null);
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Texture2D__o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;
		MethodInfo *extraout_x1;

		this.spareLayer = 0x1f;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Texture2D>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Texture2D>__ctor__);
		this.sheet = __this_00;
		func_0x026009b8(&this.sheet,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
		this.sheetNames = __this_01;
		func_0x026009b8(&this.sheetNames,__this_01);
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
		Wardraft_Dev_MenuHandPoseTest_StaticFields *pWVar4;

		Wardraft_Dev_MenuHandPoseTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MenuHandPoseTest_TypeInfo.static_fields;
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
	internal static Vector3 <Poses>g__L|27_0(float x, float y, float z, ref MenuHandPoseTest.<>c__DisplayClass27_0 )
	{
		return;
	}

	[CompilerGenerated]
	internal static void <Poses>g__Add|27_1(string n, Vector3 l, Vector3 rr, Vector3 aim, ref MenuHandPoseTest.<>c__DisplayClass27_0 )
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_MenuHandPoseTest_Pose_array *pWVar3;
		System_Collections_Generic_List_MenuHandPoseTest_Pose__o *this;
		float fStack0000000000000000;
		float fStack0000000000000004;
		float in_stack_00000008;
		System_String_o *pSStack_100;
		undefined1 auStack_f8 [12];
		float fStack_ec;
		undefined8 uStack_e8;
		undefined1 auStack_e0 [16];
		System_String_o *pSStack_d0;
		UnityEngine_Vector3_o aUStack_c8 [2];
		UnityEngine_Vector3_o UStack_b0;
		Wardraft_Dev_MenuHandPoseTest_Pose_o WStack_a0;

		this = *(System_Collections_Generic_List_MenuHandPoseTest_Pose__o **)(param_8 + 0x28);
		auStack_e0._8_8_ = 0;
		auStack_e0._0_8_ = 0;
		uStack_e8 = 0;
		stack0xffffffffffffff10 = 0;
		auStack_f8._0_8_ = 0;
		pSStack_100 = param_7;
		func_0x026009b8(&pSStack_100,param_7);
		pMVar2 = Method_System_Collections_Generic_List<MenuHandPoseTest_Pose>_Add__;
		auStack_f8._4_4_ = param_2;
		auStack_f8._0_4_ = param_1;
		fStack_ec = param_4;
		auStack_f8._8_4_ = param_3;
		auStack_e0._0_8_ = _fStack0000000000000000;
		uStack_e8._4_4_ = param_6;
		uStack_e8._0_4_ = param_5;
		auStack_e0._8_4_ = in_stack_00000008;
		if (this != null) {
			aUStack_c8[0].x = param_1;
			aUStack_c8[0].y = param_2;
			pSStack_d0 = pSStack_100;
			aUStack_c8[1].y = param_5;
			aUStack_c8[1].z = param_6;
			aUStack_c8[0].z = param_3;
			aUStack_c8[1].x = param_4;
			stack0xffffffffffffff58 = auStack_e0._8_8_;
			UStack_b0._0_8_ = _fStack0000000000000000;
			pWVar3 = this._items;
			this._version = this._version + 1;
			if (pWVar3 != null) {
				uVar1 = this._size;
				if (uVar1 < (uint)pWVar3.Length) {
					this._size = uVar1 + 1;
					pWVar3[(int)uVar1].r.y = param_5;
					pWVar3[(int)uVar1].r.z = param_6;
					*(undefined8 *)&pWVar3[(int)uVar1].l.z = stack0xffffffffffffff10;
					*(undefined8 *)&pWVar3[(int)uVar1].aim.z = auStack_e0._8_8_;
					pWVar3[(int)uVar1].aim.x = fStack0000000000000000;
					pWVar3[(int)uVar1].aim.y = fStack0000000000000004;
					pWVar3[(int)uVar1].l.x = param_1;
					pWVar3[(int)uVar1].l.y = param_2;
					pWVar3[(int)uVar1].name = pSStack_100;
					func_0x026009b8(pWVar3.m_Items + (int)uVar1,0);
				}
				else {
					WStack_a0.l.x = param_1;
					WStack_a0.l.y = param_2;
					WStack_a0.name = pSStack_100;
					WStack_a0.r.y = param_5;
					WStack_a0.r.z = param_6;
					WStack_a0.l.z = param_3;
					WStack_a0.r.x = param_4;
					WStack_a0._40_8_ = auStack_e0._8_8_;
					WStack_a0.aim._0_8_ = _fStack0000000000000000;
					System_Collections_Generic_List<MenuHandPoseTest_Pose>.AddWithResize(this,&WStack_a0, *(MethodInfo_36303D8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

