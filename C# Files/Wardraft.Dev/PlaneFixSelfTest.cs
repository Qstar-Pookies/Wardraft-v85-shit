// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct PlaneFixSelfTest.Heard // TypeDefIndex: 1366
{
	// Fields
	public Vector3 pos; // 0x0
	public SoundSet set; // 0x10
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class PlaneFixSelfTest.<>c // TypeDefIndex: 1367
{
	// Fields
	public static readonly PlaneFixSelfTest.<>c <>9; // 0x0
	public static Predicate<BoxCollider> <>9__28_0; // 0x8
	public static Predicate<BoxCollider> <>9__28_1; // 0x10
	public static Predicate<BoxCollider> <>9__28_2; // 0x18
	public static Predicate<BoxCollider> <>9__28_3; // 0x20

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_PlaneFixSelfTest___c_o *this;
		Wardraft_Dev_PlaneFixSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_PlaneFixSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__28_0(BoxCollider x)
	{
		byte extraout_var;
		System_String_o *pSVar1;

		if ((x != null) && (pSVar1 = UnityEngine_Object.get_name(x), this = 0x0, pSVar1 != null)) {
			FUN_049b5e44(pSVar1,"Duffel_RearL",0,pSVar1._stringLength,4);
			return (bool)((byte)~extraout_var >> 7);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Test>b__28_1(BoxCollider x)
	{
		bool bVar1;
		byte extraout_var;
		System_String_o *pSVar2;

		if ((x != null) && (pSVar2 = UnityEngine_Object.get_name(x), this = 0x0, pSVar2 != null)) {
			bVar1 = System_String.Contains(pSVar2,"Crate_Front");
			if (bVar1) {
				return true;
			}
			pSVar2 = UnityEngine_Object.get_name(x);
			this = 0x0;
			if (pSVar2 != null) {
				FUN_049b5e44(pSVar2,"AmmoBox",0,pSVar2._stringLength,4);
				return (bool)((byte)~extraout_var >> 7);
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Test>b__28_2(BoxCollider x)
	{
		byte extraout_var;
		System_String_o *pSVar1;

		if ((x != null) && (pSVar1 = UnityEngine_Object.get_name(x), this = 0x0, pSVar1 != null)) {
			FUN_049b5e44(pSVar1,"Wreath",0,pSVar1._stringLength,4);
			return (bool)((byte)~extraout_var >> 7);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <Test>b__28_3(BoxCollider x)
	{
		byte extraout_var;
		System_String_o *pSVar1;

		if ((x != null) && (pSVar1 = UnityEngine_Object.get_name(x), this = 0x0, pSVar1 != null)) {
			FUN_049b5e44(pSVar1,"RearL",0,pSVar1._stringLength,4);
			return (bool)((byte)~extraout_var >> 7);
		}
		ThrowNullReferenceException(this);
	}
}

// Namespace: 
[CompilerGenerated]
private struct PlaneFixSelfTest.<>c__DisplayClass28_0 // TypeDefIndex: 1368
{
	// Fields
	public List<ValueTuple<string, Bounds>> keep; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class PlaneFixSelfTest.<Drive>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1369
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlaneFixSelfTest <>4__this; // 0x20
	public bool side; // 0x28
	public Vector3 contact; // 0x2C
	public Vector3 dir; // 0x38
	public Player loco; // 0x48
	public Transform right; // 0x50
	public Transform left; // 0x58
	private Vector3 <look>5__2; // 0x60
	private Transform <par>5__3; // 0x70
	private Vector3 <lStart>5__4; // 0x78
	private Vector3 <rRest>5__5; // 0x84
	private float <settle>5__6; // 0x90
	private Vector3 <rLocal>5__7; // 0x94
	private Vector3 <dLocal>5__8; // 0xA0
	private int <taps0>5__9; // 0xAC
	private float <speed>5__10; // 0xB0
	private float <moved>5__11; // 0xB4
	private Vector3 <bodyAtTouch>5__12; // 0xB8
	private Collider <keepContact>5__13; // 0xC8
	private bool <keepKnown>5__14; // 0xD0
	private Vector3 <lastBody>5__15; // 0xD4
	private int <still>5__16; // 0xE0
	private float <waitUntil>5__17; // 0xE4
	private float <best>5__18; // 0xE8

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
		Wardraft_Audio_SoundSet_o *pWVar1;
		GorillaLocomotion_Player_o *pGVar2;
		UnityEngine_Component_o *pUVar3;
		ulong uVar4;
		UnityEngine_Transform_o *pUVar5;
		Il2CppObject *__this_00;
		char cVar6;
		int iVar7;
		System_Collections_Generic_List_PlaneFixSelfTest_Heard__o *pSVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Dev_PlaneFixSelfTest_o *pWVar10;
		float fVar11;
		float fVar12;
		undefined8 uVar13;
		undefined8 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		ulong uVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		float fVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o direction;
		UnityEngine_Quaternion_o UVar53;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		Wardraft_Audio_SoundSet_o *pWStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		undefined4 uStack_a4;
		Wardraft_Audio_SoundSet_o *pWStack_a0;
		ulong uVar29;

		pWStack_a0 = 0x0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		fStack_a8 = 0.0;
		uStack_a4 = 0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		if (8 < (uint)this.__1__state) {
			return false;
		}
		pWVar10 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (pWVar10 == null) goto code_r0x02ac41b4;
			pWVar10.touched = false;
			pWVar10.heardSet = 0x0;
			pWVar10.pushed = 0.0;
			pWVar10.climbed = 0.0;
			func_0x026009b8(&pWVar10.heardSet,0);
			pWVar10.tapContact = 0x0;
			func_0x026009b8(&pWVar10.tapContact,0);
			pWVar10.tapKnown = false;
			fVar34 = (this.contact).x;
			fVar43 = (this.contact).z;
			fVar11 = fVar34;
			fVar12 = fVar43;
			if (this.side == false) {
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					fVar11 = (this.contact).x;
					fVar12 = (this.contact).z;
					cVar6 = this.side;
				}
				else {
					cVar6 = '\0';
				}
				fVar35 = 0.5;
				forward.x = -0.5;
				if (fVar11 < 0.0) {
					forward.x = 0.5;
				}
				if (-2.5 <= fVar12) {
					fVar35 = 0.0;
				}
				fVar34 = (fVar34 - (UnityEngine_Vector3.forwardVector).x * 0.0) + forward.x;
				fVar43 = (fVar43 - (UnityEngine_Vector3.forwardVector).z * 0.0) + fVar35;
				if ((cVar6 == '\0') && (-2.5 <= fVar12)) {
					fVar34 = -0.5;
					if (fVar11 < 0.0) {
						fVar34 = 0.5;
					}
					fVar34 = fVar11 + fVar34;
					fVar43 = fVar12 + 0.0;
				}
			}
			else {
				fVar34 = fVar34 + (this.dir).x * 0.55;
				fVar43 = fVar43 + (this.dir).z * 0.55;
			}
			forward.x = fVar11 - fVar34;
			forward.z = fVar12 - fVar43;
			uVar29 = (ulong)(uint)forward.z;
			fVar11 = (this.contact).y;
			uVar4 = (ulong)(uint)fVar11;
			if (fVar11 <= 0.2) {
				fVar11 = 0.2;
			}
			(this._look_5__2).x = forward.x;
			(this._look_5__2).z = forward.z;
			(this._look_5__2).y = 0.0;
			uVar40 = 0;
			if (0.0001 < forward.z * forward.z + forward.x * forward.x + 0.0) {
				forward.y = 0.0;
				UVar53 = UnityEngine_Quaternion.LookRotation(forward);
				UVar52 = UnityEngine_Quaternion.Internal_ToEulerRad(UVar53);
				euler.x = UVar52.x * 57.29578;
				euler.y = UVar52.y * 57.29578;
				euler.z = UVar52.z * 57.29578;
				uVar31 = 0;
				uVar23 = 0;
				UVar52 = UnityEngine_Quaternion.Internal_MakePositive(euler);
				uVar29 = CONCAT44(uVar31,UVar52.z);
				uVar4 = CONCAT44(uVar23,UVar52.y);
				forward.x = UVar52.x;
				uVar40 = uVar4;
			}
			pGVar2 = this.loco;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(forward.x,uVar4,uVar29);
			}
			headPosition.y = fVar11 + 0.35;
			headPosition.x = fVar34;
			headPosition.z = fVar43;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar2,headPosition,(float)uVar40);
			if (this.right == null) goto code_r0x02ac41b4;
			pUVar5 = UnityEngine_Transform.get_parent(this.right);
			this._par_5__3 = pUVar5;
			func_0x026009b8(&this._par_5__3,pUVar5);
			if (((this.loco == null) || (pUVar3 = this.loco.headCollider, pUVar3 == null)) || (pUVar5 = UnityEngine_Component.get_transform(pUVar3), pUVar5 == null)) goto code_r0x02ac41b4;
			UVar52 = UnityEngine_Transform.get_position(pUVar5);
			pUVar5 = this.left;
			uVar38 = (this._look_5__2).x;
			uVar41 = (this._look_5__2).y;
			fVar11 = (this._look_5__2).z;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar48 = (pUVar9.upVector).x;
			uVar49 = (pUVar9.upVector).y;
			fVar12 = (pUVar9.upVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = SQRT(fVar11 * fVar11 + (float)uVar38 * (float)uVar38 + (float)uVar41 * (float)uVar41);
			if (fVar34 <= 1e-05) {
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar13._0_4_ = (pUVar9.zeroVector).x;
				uVar13._4_4_ = (pUVar9.zeroVector).y;
				fVar11 = (pUVar9.zeroVector).z;
			}
			else {
				uVar13 = CONCAT44((float)uVar41 / fVar34,(float)uVar38 / fVar34);
				fVar11 = fVar11 / fVar34;
			}
			if (pUVar5 == null) goto code_r0x02ac41b4;
			value.x = UVar52.x + (float)uVar48 * 0.12 + (float)uVar13 * -0.12;
			value.z = UVar52.z + fVar12 * 0.12 + fVar11 * -0.12;
			value.y = UVar52.y + (float)uVar49 * 0.12 + (float)((ulong)uVar13 >> 0x20) * -0.12;
			UnityEngine_Transform.set_position(pUVar5,value);
			pUVar5 = this.right;
			uVar50 = (this._look_5__2).x;
			uVar51 = (this._look_5__2).y;
			fVar11 = (this._look_5__2).z;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar45 = (pUVar9.upVector).x;
			uVar47 = (pUVar9.upVector).y;
			fVar12 = (pUVar9.upVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = SQRT(fVar11 * fVar11 + (float)uVar50 * (float)uVar50 + (float)uVar51 * (float)uVar51);
			if (fVar34 <= 1e-05) {
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar14._0_4_ = (pUVar9.zeroVector).x;
				uVar14._4_4_ = (pUVar9.zeroVector).y;
				fVar11 = (pUVar9.zeroVector).z;
			}
			else {
				uVar14 = CONCAT44((float)uVar51 / fVar34,(float)uVar50 / fVar34);
				fVar11 = fVar11 / fVar34;
			}
			if (pUVar5 == null) goto code_r0x02ac41b4;
			value_00.z = UVar52.z + fVar12 * 0.12 + fVar11 * -0.12;
			value_00.x = UVar52.x + (float)uVar45 * 0.12 + (float)uVar14 * -0.12;
			value_00.y = UVar52.y + (float)uVar47 * 0.12 + (float)((ulong)uVar14 >> 0x20) * -0.12;
			UnityEngine_Transform.set_position(pUVar5,value_00);
			if (this.left == null) goto code_r0x02ac41b4;
			UVar52 = UnityEngine_Transform.get_localPosition(this.left);
			pUVar5 = this.right;
			(this._lStart_5__4).x = UVar52.x;
			(this._lStart_5__4).y = UVar52.y;
			(this._lStart_5__4).z = UVar52.z;
			if (pUVar5 == null) goto code_r0x02ac41b4;
			UVar52 = UnityEngine_Transform.get_localPosition(pUVar5);
			(this._rRest_5__5).x = UVar52.x;
			(this._rRest_5__5).y = UVar52.y;
			(this._rRest_5__5).z = UVar52.z;
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			this._settle_5__6 = fVar11;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			if ((this.loco == null) || (pUVar5 = UnityEngine_Component.get_transform(this.loco), pUVar5 == null)) goto code_r0x02ac41b4;
			UVar52 = UnityEngine_Transform.get_position(pUVar5);
			fVar11 = UVar52.x - (this._lastBody_5__15).x;
			fVar12 = UVar52.y - (this._lastBody_5__15).y;
			fVar34 = UVar52.z - (this._lastBody_5__15).z;
			if (1e-06 <= fVar11 * fVar11 + fVar12 * fVar12 + fVar34 * fVar34) {
				iVar7 = 0;
			}
			else {
				iVar7 = this._still_5__16 + 1;
			}
			this._still_5__16 = iVar7;
			if ((this.loco == null) || (pUVar5 = UnityEngine_Component.get_transform(this.loco), pUVar5 == null)) goto code_r0x02ac41b4;
			UVar52 = UnityEngine_Transform.get_position(pUVar5);
			(this._lastBody_5__15).x = UVar52.x;
			(this._lastBody_5__15).y = UVar52.y;
			(this._lastBody_5__15).z = UVar52.z;
			goto code_r0x02ac3d54;
		case 3:
			this.__1__state = -1;
			iVar7 = this._still_5__16 + 1;
			this._still_5__16 = iVar7;
			if (5 < iVar7) {
				pGVar2 = this.loco;
				if ((pGVar2 == null) || (pWVar10 == null)) goto code_r0x02ac41b4;
				fVar11 = (pGVar2.lastRightHandPosition).y;
				fVar12 = (pGVar2.lastRightHandPosition).z;
				(pWVar10.startSphere).x = (pGVar2.lastRightHandPosition).x;
				(pWVar10.startSphere).y = fVar11;
				(pWVar10.startSphere).z = fVar12;
				if ((this.loco == null) || ((pUVar3 = this.loco.headCollider, pUVar3 == 0x0 || (pUVar5 = UnityEngine_Component.get_transform(pUVar3), pUVar5 == null)))) goto code_r0x02ac41b4;
				UVar52 = UnityEngine_Transform.get_position(pUVar5);
				pSVar8 = pWVar10.heard;
				(pWVar10.headAt).x = UVar52.x;
				(pWVar10.headAt).y = UVar52.y;
				(pWVar10.headAt).z = UVar52.z;
				if (pSVar8 == null) goto code_r0x02ac41b4;
				iVar7 = pSVar8._size;
				pSVar8._size = 0;
				pSVar8._version = pSVar8._version + 1;
				if (0 < iVar7) {
					System_Array.Clear(pSVar8._items,0,iVar7);
				}
				this._taps0_5__9 = pWVar10.taps;
				this._speed_5__10 = 1.5;
				this._moved_5__11 = 0.0;
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar9.zeroVector).x;
				fVar12 = (pUVar9.zeroVector).y;
				fVar34 = (pUVar9.zeroVector).z;
				this._still_5__16 = 0;
				(this._bodyAtTouch_5__12).x = fVar11;
				(this._bodyAtTouch_5__12).y = fVar12;
				(this._bodyAtTouch_5__12).z = fVar34;
		code_r0x02ac33f8:
				fVar12 = this._speed_5__10;
				fVar11 = UnityEngine_Time.get_deltaTime();
				uVar28 = (this._dLocal_5__8).x;
				uVar30 = (this._dLocal_5__8).y;
				fVar34 = (this._dLocal_5__8).z;
				uVar15 = (this._rLocal_5__7).x;
				uVar21 = (this._rLocal_5__7).y;
				fVar43 = this._moved_5__11;
				pUVar5 = this.left;
				fVar12 = fVar12 * fVar11;
				(this._rLocal_5__7).x = (float)uVar15 + (float)uVar28 * fVar12;
				(this._rLocal_5__7).y = (float)uVar21 + (float)uVar30 * fVar12;
				(this._rLocal_5__7).z = (this._rLocal_5__7).z + fVar12 * fVar34;
				this._moved_5__11 = fVar12 + fVar43;
				if (pUVar5 == null) goto code_r0x02ac41b4;
				UnityEngine_Transform.set_localPosition(pUVar5,this._lStart_5__4);
				if (this.right == null) goto code_r0x02ac41b4;
				UnityEngine_Transform.set_localPosition(this.right,this._rLocal_5__7);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 4;
				goto code_r0x02ac4180;
			}
			goto code_r0x02ac413c;
		case 4:
			pGVar2 = this.loco;
			this.__1__state = -1;
			if (pGVar2 == null) goto code_r0x02ac41b4;
			if (pGVar2.wasRightHandTouching == false) {
				if (pWVar10 == null) goto code_r0x02ac41b4;
				fVar11 = (pGVar2.lastRightHandPosition).y;
				fVar12 = (pGVar2.lastRightHandPosition).z;
				(pWVar10.lastSphere).x = (pGVar2.lastRightHandPosition).x;
				(pWVar10.lastSphere).y = fVar11;
				(pWVar10.lastSphere).z = fVar12;
				if ((this._moved_5__11 <= 0.6) && (iVar7 = this._still_5__16 + 1, this._still_5__16 = iVar7, iVar7 < 400)) goto code_r0x02ac33f8;
			}
			else {
				if (pWVar10 == null) goto code_r0x02ac41b4;
				pWVar10.touched = true;
				pUVar5 = UnityEngine_Component.get_transform(pGVar2);
				if (pUVar5 == null) goto code_r0x02ac41b4;
				UVar52 = UnityEngine_Transform.get_position(pUVar5);
				(this._bodyAtTouch_5__12).x = UVar52.x;
				(this._bodyAtTouch_5__12).y = UVar52.y;
				(this._bodyAtTouch_5__12).z = UVar52.z;
			}
			if (pWVar10.touched != false) {
				this._waitUntil_5__17 = 0.0;
				this._best_5__18 = 0.0;
		code_r0x02ac3778:
				fVar11 = UnityEngine_Time.get_deltaTime();
				uVar32 = (this._dLocal_5__8).x;
				uVar33 = (this._dLocal_5__8).y;
				fVar12 = (this._dLocal_5__8).z;
				fVar11 = fVar11 * 0.75;
				uVar16 = (this._rLocal_5__7).x;
				uVar22 = (this._rLocal_5__7).y;
				fVar34 = (this._rLocal_5__7).z;
				pUVar5 = this.left;
				this._waitUntil_5__17 = this._waitUntil_5__17 + fVar11;
				(this._rLocal_5__7).x = (float)uVar16 + (float)uVar32 * fVar11;
				(this._rLocal_5__7).y = (float)uVar22 + (float)uVar33 * fVar11;
				(this._rLocal_5__7).z = fVar34 + fVar11 * fVar12;
				if (pUVar5 == null) goto code_r0x02ac41b4;
				UnityEngine_Transform.set_localPosition(pUVar5,this._lStart_5__4);
				if (this.right == null) goto code_r0x02ac41b4;
				UnityEngine_Transform.set_localPosition(this.right,this._rLocal_5__7);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 5;
				goto code_r0x02ac4180;
			}
			goto code_r0x02ac3824;
		case 5:
			this.__1__state = -1;
			if ((this.loco == null) || (pUVar5 = UnityEngine_Component.get_transform(this.loco), pUVar5 == null)) goto code_r0x02ac41b4;
			UVar52 = UnityEngine_Transform.get_position(pUVar5);
			fVar12 = (UVar52.z - (this._bodyAtTouch_5__12).z) * (this.dir).z + (UVar52.x - (this._bodyAtTouch_5__12).x) * (this.dir).x + (UVar52.y - (this._bodyAtTouch_5__12).y) * (this.dir).y;
			fVar11 = this._best_5__18;
			if (this._best_5__18 <= fVar12) {
				fVar11 = fVar12;
			}
			this._best_5__18 = fVar11;
			if (this._waitUntil_5__17 < 0.15) goto code_r0x02ac3778;
			if (pWVar10 == null) goto code_r0x02ac41b4;
			if (this.side == false) {
				pWVar10.climbed = fVar11;
			}
			else {
				pWVar10.pushed = fVar11;
			}
		code_r0x02ac3824:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 6;
			goto code_r0x02ac4180;
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 7;
			goto code_r0x02ac4180;
		case 7:
			this.__1__state = -1;
			if ((pWVar10 != null) && (pWVar10.heard != null)) {
				FUN_0376e0d8(&uStack_e8,pWVar10.heard, Method_System_Collections_Generic_List<PlaneFixSelfTest_Heard>_GetEnumerator__);
				uStack_b8 = uStack_e0;
				uStack_c0 = uStack_e8;
				fStack_a8 = (float)uStack_d0;
				uStack_a4 = (undefined4)((ulong)uStack_d0 >> 0x20);
				fStack_b0 = (float)uStack_d8;
				fStack_ac = (float)((ulong)uStack_d8 >> 0x20);
				pWStack_a0 = pWStack_c8;
				while (uVar4 = FUN_04477900(&uStack_c0, Method_System_Collections_Generic_List_Enumerator<PlaneFixSelfTest_Heard>_MoveNext__), pWVar1 = pWStack_a0, fVar34 = fStack_a8, fVar12 = fStack_ac, fVar11 = fStack_b0, (uVar4 & 1) != 0) {
					fVar43 = (this.contact).x;
					uVar44 = (this.contact).y;
					uVar46 = (this.contact).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar11 = fVar11 - fVar43;
					if (SQRT(fVar11 * fVar11 + (fVar12 - (float)uVar44) * (fVar12 - (float)uVar44) + (fVar34 - (float)uVar46) * (fVar34 - (float)uVar46)) < 0.3) {
						pWVar10.heardSet = pWVar1;
						func_0x026009b8(&pWVar10.heardSet,pWVar1);
					}
				}
				FUN_044778fc(&uStack_c0, Method_System_Collections_Generic_List_Enumerator<PlaneFixSelfTest_Heard>_Dispose__);
				if (pWVar10.taps == this._taps0_5__9) {
					pWVar10.tapContact = 0x0;
					func_0x026009b8(&pWVar10.tapContact,0);
				}
				this._keepContact_5__13 = pWVar10.tapContact;
				func_0x026009b8(&this._keepContact_5__13);
				this._keepKnown_5__14 = pWVar10.tapKnown;
				if (this.right != null) {
					UVar52.z = (this._lStart_5__4).z + 0.0;
					UVar52.y = (this._lStart_5__4).y + 0.0;
					UVar52.x = (this._lStart_5__4).x + 0.3;
					UnityEngine_Transform.set_localPosition(this.right,UVar52);
					__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(__this_00,0.3);
					this.__2__current = __this_00;
					func_0x026009b8(&this.__2__current,__this_00);
					iVar7 = 8;
					goto code_r0x02ac4180;
				}
			}
			goto code_r0x02ac41b4;
		case 8:
			this.__1__state = -1;
			if (pWVar10 != null) {
				pWVar10.tapContact = this._keepContact_5__13;
				func_0x026009b8(&pWVar10.tapContact);
				pWVar10.tapKnown = this._keepKnown_5__14;
				return false;
			}
			goto code_r0x02ac41b4;
		}
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar11 - this._settle_5__6 < 1.0) {
		code_r0x02ac3ccc:
			if (this.left != null) {
				UnityEngine_Transform.set_localPosition(this.left,this._lStart_5__4);
				if (this.right != null) {
					UnityEngine_Transform.set_localPosition(this.right,this._rRest_5__5);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			goto code_r0x02ac41b4;
		}
		pGVar2 = this.loco;
		if (pGVar2 == null) goto code_r0x02ac41b4;
		if (pGVar2.wasRightHandTouching != false) {
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar11 - this._settle_5__6 < 3.0) goto code_r0x02ac3ccc;
			pGVar2 = this.loco;
			if (pGVar2 == null) goto code_r0x02ac41b4;
		}
		pUVar5 = UnityEngine_Component.get_transform(pGVar2);
		if (pUVar5 == null) goto code_r0x02ac41b4;
		UVar52 = UnityEngine_Transform.get_position(pUVar5);
		(this._lastBody_5__15).x = UVar52.x;
		(this._lastBody_5__15).y = UVar52.y;
		(this._lastBody_5__15).z = UVar52.z;
		this._still_5__16 = 0;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		this._waitUntil_5__17 = fVar11 + 3.0;
		code_r0x02ac3d54:
		if ((this._still_5__16 < 10) && (fVar11 = UnityEngine_Time.get_realtimeSinceStartup(), fVar11 < this._waitUntil_5__17)) {
			if (this.left == null) goto code_r0x02ac41b4;
			UnityEngine_Transform.set_localPosition(this.left,this._lStart_5__4);
			if (this.right == null) goto code_r0x02ac41b4;
			UnityEngine_Transform.set_localPosition(this.right,this._rRest_5__5);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 2;
			goto code_r0x02ac4180;
		}
		(this._lastBody_5__15).z = 0.0;
		(this._lastBody_5__15).x = 0.0;
		(this._lastBody_5__15).y = 0.0;
		fVar11 = (this.dir).x;
		uVar17 = (this.dir).y;
		uVar24 = (this.dir).z;
		pUVar5 = this.right;
		pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar18 = (pUVar9.upVector).y;
		uVar25 = (pUVar9.upVector).z;
		fVar11 = -fVar11 - (pUVar9.upVector).x;
		if ((-(float)uVar24 - (float)uVar25) * (-(float)uVar24 - (float)uVar25) + fVar11 * fVar11 + (-(float)uVar17 - (float)uVar18) * (-(float)uVar17 - (float)uVar18) < 9.9999994e-11) {
		code_r0x02ac3ea4:
			fVar11 = (this._look_5__2).x;
			fVar12 = (this._look_5__2).y;
			fVar34 = (this._look_5__2).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar43 = SQRT(fVar34 * fVar34 + fVar11 * fVar11 + fVar12 * fVar12);
			if (fVar43 <= 1e-05) {
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar9.zeroVector).x;
				fVar12 = (pUVar9.zeroVector).y;
				fVar34 = (pUVar9.zeroVector).z;
			}
			else {
				fVar11 = fVar11 / fVar43;
				fVar12 = fVar12 / fVar43;
				fVar34 = fVar34 / fVar43;
			}
		}
		else {
			fVar11 = (this.dir).x;
			uVar19 = (this.dir).y;
			uVar26 = (this.dir).z;
			if (cRam0000000005e09130 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			uVar20 = (pUVar9.downVector).y;
			uVar27 = (pUVar9.downVector).z;
			fVar11 = -fVar11 - (pUVar9.downVector).x;
			if ((-(float)uVar26 - (float)uVar27) * (-(float)uVar26 - (float)uVar27) + fVar11 * fVar11 + (-(float)uVar19 - (float)uVar20) * (-(float)uVar19 - (float)uVar20) < 9.9999994e-11) goto code_r0x02ac3ea4;
			fVar11 = -(this.dir).x;
			fVar12 = -(this.dir).y;
			fVar34 = -(this.dir).z;
		}
		forward_00.y = fVar12;
		forward_00.x = fVar11;
		forward_00.z = fVar34;
		UVar53 = UnityEngine_Quaternion.LookRotation(forward_00,UnityEngine_Vector3.upVector);
		if (pUVar5 != null) {
			UnityEngine_Transform.set_rotation(pUVar5,UVar53);
			pUVar5 = this.right;
			if (pUVar5 != null) {
				uVar36 = (this.contact).x;
				uVar37 = (this.contact).y;
				fVar11 = (this.contact).z;
				uVar39 = (this.dir).x;
				uVar42 = (this.dir).y;
				fVar12 = (this.dir).z;
				UVar53 = UnityEngine_Transform.get_rotation(pUVar5);
				if (this.loco != null) {
					UVar52 = UnityEngine_Quaternion.op_Multiply(UVar53,this.loco.rightHandOffset);
					value_01.z = (fVar11 + fVar12 * 0.22) - UVar52.z;
					value_01.x = ((float)uVar36 + (float)uVar39 * 0.22) - UVar52.x;
					value_01.y = ((float)uVar37 + (float)uVar42 * 0.22) - UVar52.y;
					UnityEngine_Transform.set_position(pUVar5,value_01);
					if (this.right != null) {
						UVar52 = UnityEngine_Transform.get_localPosition(this.right);
						pUVar5 = this._par_5__3;
						(this._rLocal_5__7).x = UVar52.x;
						(this._rLocal_5__7).y = UVar52.y;
						(this._rLocal_5__7).z = UVar52.z;
						if (pUVar5 != null) {
							direction.z = -(this.dir).z;
							direction.y = -(this.dir).y;
							direction.x = -(this.dir).x;
							UVar52 = UnityEngine_Transform.InverseTransformDirection(pUVar5,direction);
							fVar34 = UVar52.z;
							fVar12 = UVar52.y;
							fVar11 = UVar52.x;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar43 = SQRT(fVar34 * fVar34 + fVar11 * fVar11 + fVar12 * fVar12);
							if (fVar43 <= 1e-05) {
								pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar11 = (pUVar9.zeroVector).x;
								fVar12 = (pUVar9.zeroVector).y;
								fVar34 = (pUVar9.zeroVector).z;
							}
							else {
								fVar11 = fVar11 / fVar43;
								fVar12 = fVar12 / fVar43;
								fVar34 = fVar34 / fVar43;
							}
							(this._dLocal_5__8).x = fVar11;
							(this._dLocal_5__8).y = fVar12;
							(this._dLocal_5__8).z = fVar34;
							pGVar2 = this.loco;
							if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Player_LocomotionTeleport.ResetState(pGVar2);
							this._still_5__16 = 0;
		code_r0x02ac413c:
							if (this.left != null) {
								UnityEngine_Transform.set_localPosition(this.left,this._lStart_5__4);
								if (this.right != null) {
									UnityEngine_Transform.set_localPosition(this.right,this._rLocal_5__7);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar7 = 3;
		code_r0x02ac4180:
									this.__1__state = iVar7;
									return true;
								}
							}
						}
					}
				}
			}
		}
		code_r0x02ac41b4:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PlaneFixSelfTest_<Drive>d__42_System_Collections_IEnumerator_Reset__);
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
private sealed class PlaneFixSelfTest.<SwitchLimitRows>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1370
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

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
		if (this.__1__state == 0) {
			this.__1__state = -1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PlaneFixSelfTest_<SwitchLimitRows>d__29_System_Collections_IEnumerator_Reset__);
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
private sealed class PlaneFixSelfTest.<Test>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1371
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlaneFixSelfTest <>4__this; // 0x20
	private float <until>5__2; // 0x28
	private Player <loco>5__3; // 0x30
	private GameObject <colRoot>5__4; // 0x38
	private GameObject <decor>5__5; // 0x40
	private int <mask>5__6; // 0x48
	private List<BoxCollider> <all>5__7; // 0x50
	private SurfaceAudio <lib>5__8; // 0x58
	private NetworkDemoDriver <demo>5__9; // 0x60
	private Transform <left>5__10; // 0x68
	private Transform <right>5__11; // 0x70
	private Behaviour[] <tracking>5__12; // 0x78
	private Vector3 <oldL>5__13; // 0x80
	private Vector3 <oldR>5__14; // 0x8C
	private Vector3 <oldHead>5__15; // 0x98
	private float <oldYaw>5__16; // 0xA4
	private Quaternion <oldLr>5__17; // 0xA8
	private Quaternion <oldRr>5__18; // 0xB8
	private bool <afk>5__19; // 0xC8
	private List.Enumerator<BoxCollider> <>7__wrap19; // 0xD0
	private BoxCollider <b>5__21; // 0xE8
	private SurfaceType <want>5__22; // 0xF0
	private Bounds <bb>5__23; // 0xF4
	private bool <wreath>5__24; // 0x10C
	private Vector3 <dir>5__25; // 0x110
	private Vector3 <contact>5__26; // 0x11C
	private List<Collider> <lifted>5__27; // 0x128
	private LobbyMusicSettings <settings>5__28; // 0x130
	private BundleStation[] <stations>5__29; // 0x138
	private int <worstAll>5__30; // 0x140
	private string <wdAll>5__31; // 0x148
	private BundleStation[] <>7__wrap31; // 0x150
	private int <>7__wrap32; // 0x158
	private BundleStation <st>5__34; // 0x160
	private int <worst>5__35; // 0x168
	private string <wd>5__36; // 0x170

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
		if ((3 < this.__1__state - 3U) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o *pUVar1;
		Wardraft_Dev_PlaneFixSelfTest_o *pWVar2;
		byte bVar3;
		System_String_c *pSVar4;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o position_02;
		byte bVar5;
		byte bVar6;
		Wardraft_Dev_PlaneFixSelfTest_c *pWVar7;
		bool bVar8;
		bool bVar9;
		byte bVar10;
		bool bVar11;
		bool bVar12;
		int iVar13;
		uint uVar14;
		uint uVar15;
		int iVar16;
		undefined8 uVar17;
		System_Collections_Generic_List_T__o *pSVar18;
		Il2CppObject *pIVar19;
		Il2CppObject *pIVar20;
		System_Text_StringBuilder_o *pSVar21;
		System_String_o *pSVar22;
		long lVar23;
		System_Object_array *pSVar24;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar25;
		System_String_o *pSVar26;
		System_String_o *pSVar27;
		System_Predicate_BoxCollider__o **ppSVar28;
		System_Collections_Generic_List_object__o *pSVar29;
		System_Collections_Generic_List_object__o *pSVar30;
		UnityEngine_Collider_o *pUVar31;
		UnityEngine_Transform_o *pUVar32;
		UnityEngine_Object_o *pUVar33;
		UnityEngine_Collider_array *pUVar34;
		System_String_array *values;
		Wardraft_CargoPlane_Shop_BundleStation_o *pWVar35;
		Wardraft_Dev_PlaneFixSelfTest_o *pWVar36;
		System_Nullable_SurfaceType__o SVar37;
		System_Action_AudioSource__SoundSet__o *pSVar38;
		System_Action_bool__bool__SurfaceType__Collider__o *pSVar39;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *pWVar40;
		Il2CppObject *pIVar41;
		System_Collections_IEnumerator_o *pSVar42;
		System_Collections_Generic_List_BoxCollider__o *__this_00;
		UnityEngine_GameObject_o *pUVar43;
		UnityEngine_Object_o *pUVar44;
		System_Collections_Generic_List_Vector3__o *__this_01;
		UnityEngine_Transform_o *pUVar45;
		UnityEngine_Mesh_o *__this_02;
		UnityEngine_Vector3_array *pUVar46;
		System_Collections_Generic_List_Collider__o *pSVar47;
		UnityEngine_Component_o *pUVar48;
		UnityEngine_WaitForFixedUpdate_o *__this_03;
		Wardraft_Audio_SurfaceAudio_o *pWVar49;
		UnityEngine_Behaviour_o *pUVar50;
		undefined8 uVar51;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		System_String_c *in_x2;
		System_String_o *in_x3;
		MethodInfo *pMVar52;
		MethodInfo *in_x5;
		System_Object_array *pSVar53;
		GorillaLocomotion_Player_o *pGVar54;
		ulong uVar55;
		UnityEngine_Vector3_StaticFields *pUVar56;
		System_String_o **ppSVar57;
		long lVar58;
		UnityEngine_Vector3_array *pUVar59;
		Wardraft_Player_AfkMonitor_StaticFields *pWVar60;
		Wardraft_CargoPlane_Shop_BundleStation_StaticFields *pWVar61;
		char cVar62;
		Wardraft_Dev_PlaneFixSelfTest_o *__this_04;
		int *piVar63;
		Wardraft_Audio_SoundSet_o *pWVar64;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar65;
		Wardraft_CargoPlane_Shop_BundleStation_array *pWVar66;
		Wardraft_Audio_LobbyMusicSettings_o *pWVar67;
		UnityEngine_Behaviour_array *pUVar68;
		UnityEngine_Object_o *pUVar69;
		System_String_c *pSVar70;
		Wardraft_Dev_PlaneFixSelfTest__Test_d__28_o *pWVar71;
		byte bVar72;
		byte bVar73;
		ulong uVar74;
		float *pfVar75;
		undefined8 *puVar76;
		Wardraft_Arsenal_BundleDefinition_o *x;
		Wardraft_Dev_PlaneFixSelfTest_o *pWVar77;
		Wardraft_Dev_PlaneFixSelfTest_o *__this_05;
		System_Predicate_object__o *pSVar78;
		System_String_o *pSVar79;
		Wardraft_Dev_PlaneFixSelfTest___c_o *pWVar80;
		System_Collections_Generic_List_object__o *__this_06;
		byte bVar81;
		float fVar82;
		float fVar83;
		float fVar84;
		undefined4 uVar86;
		undefined1 auVar85 [8];
		float fVar87;
		float fVar88;
		undefined4 uVar89;
		undefined4 uVar90;
		undefined4 uVar91;
		undefined4 uVar92;
		undefined4 uVar93;
		float fVar94;
		float fVar95;
		float fVar96;
		float fVar97;
		float fVar98;
		float fVar99;
		UnityEngine_Vector3_o item2;
		UnityEngine_Vector3_o item2_00;
		UnityEngine_Vector3_o item2_01;
		UnityEngine_Vector3_o item2_02;
		UnityEngine_Vector3_o position_03;
		UnityEngine_Vector3_o contact;
		UnityEngine_Vector3_o UVar100;
		UnityEngine_Vector3_o UVar101;
		UnityEngine_Quaternion_o UVar102;
		UnityEngine_Vector3_o item3;
		UnityEngine_Vector3_o item3_00;
		UnityEngine_Vector3_o item3_01;
		UnityEngine_Vector3_o item3_02;
		undefined1 auVar103 [16];
		System_String_c *pSStack_418;
		Il2CppObject *pIStack_410;
		System_String_o *pSStack_408;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_3f8;
		System_String_o *pSStack_3f0;
		System_String_c *pSStack_3e8;
		Il2CppObject *pIStack_3e0;
		System_String_o *pSStack_3d8;
		System_String_o *pSStack_3c8;
		System_String_c *pSStack_3c0;
		Il2CppObject *pIStack_3b8;
		System_String_o *pSStack_3b0;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_3a0;
		System_String_c *pSStack_398;
		Il2CppObject *pIStack_390;
		System_String_o *pSStack_388;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_378;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_370;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_368;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_348;
		System_String_o *pSStack_338;
		System_String_c *pSStack_330;
		Il2CppObject *pIStack_328;
		Wardraft_Dev_PlaneFixSelfTest_o *pWStack_310;
		float fStack_2f4;
		System_ValueTuple_float__float__float__o SStack_2f0;
		UnityEngine_Bounds_o UStack_2e0;
		UnityEngine_Bounds_o UStack_2c8;
		undefined1 auStack_2b0 [8];
		undefined8 uStack_2a8;
		undefined8 uStack_2a0;
		Il2CppObject *pIStack_298;
		undefined8 uStack_290;
		undefined8 uStack_288;
		undefined1 auStack_280 [8];
		Il2CppObject *pIStack_278;
		System_String_c *pSStack_270;
		Il2CppObject *pIStack_268;
		undefined1 auStack_260 [8];
		Il2CppObject *pIStack_258;
		System_String_c *pSStack_250;
		Il2CppObject *pIStack_248;
		long lStack_240;
		Wardraft_Dev_PlaneFixSelfTest__Test_d__28_o **ppWStack_238;
		System_String_o *pSStack_230;
		System_String_o *pSStack_228;
		System_String_o *pSStack_220;
		System_String_o *pSStack_218;
		System_String_o *pSStack_210;
		System_String_o *pSStack_208;
		UnityEngine_RaycastHit_o UStack_200;
		undefined1 auStack_1d0 [8];
		Il2CppObject *pIStack_1c8;
		System_String_c *pSStack_1c0;
		float fStack_1b8;
		float fStack_1b4;
		float fStack_1b0;
		float fStack_1ac;
		undefined8 uStack_1a8;
		undefined1 auStack_1a0 [8];
		Il2CppObject *pIStack_198;
		System_String_c *pSStack_190;
		UnityEngine_Bounds_o UStack_188;
		float fStack_170;
		float fStack_16c;
		float fStack_168;
		System_String_c *pSStack_160;
		Il2CppObject *pIStack_158;
		System_String_c *pSStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		System_String_c *pSStack_130;
		Il2CppObject *pIStack_128;
		System_String_c *pSStack_120;
		System_Collections_Generic_List_T__o *pSStack_118;
		undefined1 auStack_110 [8];
		Il2CppObject *pIStack_108;
		System_String_c *pSStack_100;
		float fStack_f8;
		undefined4 uStack_f4;
		System_Nullable_Int32Enum__o SStack_e8;
		undefined1 auStack_e0 [8];
		Il2CppObject *pIStack_d8;
		System_String_c *pSStack_d0;
		Wardraft_Dev_PlaneFixSelfTest__Test_d__28_o *pWStack_c8;
		undefined1 auStack_c0 [8];
		Il2CppObject *pIStack_b8;
		System_String_c *pSStack_b0;
		Il2CppObject *pIStack_a8;

		auVar103._8_8_ = method;
		auVar103._0_8_ = this;
		pWStack_c8 = this;
		uVar51 = auVar103._8_8_;
		uVar17 = auVar103._0_8_;
		ppWStack_238 = &pWStack_c8;
		pIStack_d8 = 0x0;
		pSStack_d0 = 0x0;
		SStack_e8.hasValue = false;
		SStack_e8._1_3_ = 0;
		SStack_e8.value = 0;
		auStack_e0 = (undefined1  [8])0x0;
		pSStack_130 = 0x0;
		pIStack_128 = 0x0;
		pSStack_120 = 0x0;
		pSStack_118 = 0x0;
		fStack_168 = 0.0;
		fStack_170 = 0.0;
		fStack_16c = 0.0;
		UStack_188.m_Center.z = 0.0;
		UStack_188.m_Extents.x = 0.0;
		UStack_188.m_Extents.y = 0.0;
		UStack_188.m_Extents.z = 0.0;
		auStack_1a0 = (undefined1  [8])0x0;
		pIStack_198 = 0x0;
		pSStack_190 = 0x0;
		UStack_188.m_Center.x = 0.0;
		UStack_188.m_Center.y = 0.0;
		pSStack_210 = 0x0;
		pSStack_208 = 0x0;
		pSStack_220 = 0x0;
		pSStack_218 = 0x0;
		pSStack_230 = 0x0;
		pSStack_228 = 0x0;
		fStack_f8 = 0.0;
		uStack_f4 = 0;
		pSStack_100 = 0x0;
		pIStack_108 = 0x0;
		auStack_110 = (undefined1  [8])0x0;
		uStack_138 = 0;
		uStack_140 = 0;
		uStack_148 = 0x0;
		pSStack_150 = 0x0;
		pIStack_158 = 0x0;
		pSStack_160 = 0x0;
		fStack_1b8 = 0.0;
		fStack_1b4 = 0.0;
		pSStack_1c0 = 0x0;
		uStack_1a8 = 0;
		fStack_1b0 = 0.0;
		fStack_1ac = 0.0;
		pIStack_1c8 = 0x0;
		auStack_1d0 = (undefined1  [8])0x0;
		UStack_200.m_UV.y = 0.0;
		UStack_200.m_Collider = 0;
		UStack_200.m_UV.x = 0.0;
		UStack_200.m_Point.z = 0.0;
		UStack_200.m_Normal.x = 0.0;
		UStack_200.m_Point.x = 0.0;
		UStack_200.m_Point.y = 0.0;
		UStack_200.m_FaceID = 0;
		UStack_200.m_Distance = 0.0;
		UStack_200.m_Normal.y = 0.0;
		UStack_200.m_Normal.z = 0.0;
		lStack_240 = 0;
		if (0x11 < (uint)pWStack_c8.__1__state) goto LAB_02acb0d0;
		__this_04 = pWStack_c8.__4__this;
		switch(pWStack_c8.__1__state) {
		case 0:
			pWStack_c8.__1__state = -1;
			if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar51 = extraout_x1;
			}
			if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar51 = extraout_x1_01;
			}
			pWVar7 = Wardraft_Dev_PlaneFixSelfTest_TypeInfo;
			Wardraft_Dev_PlaneFixSelfTest._Running_k__BackingField = true;
			if (__this_04 == null) {
				ThrowNullReferenceException(pWVar7,uVar51);
			}
			__this_04.fails = 0;
			pSVar21 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar21,"=== Plane fix self-test (planefix_1121) ===\n");
			__this_04.r = pSVar21;
			func_0x026009b8(&__this_04.r,pSVar21);
			fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
			pWStack_c8._until_5__2 = fVar83 + 60.0;
			break;
		case 1:
			pWStack_c8.__1__state = -1;
			break;
		case 2:
			pWStack_c8.__1__state = -1;
			pSVar29 =  func_0x02600c80(System_Collections_Generic_List<BoxCollider>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar29, Method_System_Collections_Generic_List<BoxCollider>__ctor__);
			pSVar24 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_c8._colRoot_5__4,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<BoxCollider>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pMVar52 = Method_System_Collections_Generic_List<BoxCollider>_Add__;
					pIVar41 = pSVar24[uVar74];
					pSVar53 = pSVar29._items;
					pSVar29._version = pSVar29._version + 1;
					uVar15 = pSVar29._size;
					if (uVar15 < (uint)pSVar53.Length) {
						pSVar29._size = uVar15 + 1;
						pSVar53[(int)uVar15] = pIVar41;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar29,pIVar41, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
					}
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			pUVar32 = UnityEngine_GameObject.get_transform(pWStack_c8._decor_5__5);
			pUVar32 = UnityEngine_Transform.Find(pUVar32,"MapCrates");
			pSVar30 =  func_0x02600c80(System_Collections_Generic_List<BoxCollider>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar30, Method_System_Collections_Generic_List<BoxCollider>__ctor__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar32,null);
			if (bVar8) {
				pSVar24 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar32,true,  Method_UnityEngine_Component_GetComponentsInChildren<BoxCollider>__);
				if (0 < (int)pSVar24.Length) {
					uVar74 = 0;
					uVar55 = pSVar24.Length & 0xffffffff;
					do {
						pMVar52 = Method_System_Collections_Generic_List<BoxCollider>_Add__;
						pIVar41 = pSVar24[uVar74];
						pSVar53 = pSVar30._items;
						pSVar30._version = pSVar30._version + 1;
						uVar15 = pSVar30._size;
						if (uVar15 < (uint)pSVar53.Length) {
							pSVar30._size = uVar15 + 1;
							pSVar53[(int)uVar15] = pIVar41;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar30,pIVar41, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
						}
						uVar15 = (uint)pSVar24.Length;
						uVar55 = (ulong)uVar15;
						uVar74 = uVar74 + 1;
					} while ((long)uVar74 < (long)(int)uVar15);
				}
			}
			iVar13 = UnityEngine_LayerMask.get_value(&pWStack_c8._loco_5__3.locomotionEnabledLayers);
			pWStack_c8._mask_5__6 = iVar13;
			pUVar33 =  UnityEngine_GameObject.Find("C_Wall");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
			if (bVar8) {
				pWStack_310._0_4_ = (float)UnityEngine_GameObject.get_layer(pUVar33);
			}
			else {
				pWStack_310._0_4_ = -NAN;
			}
			if (pSVar29._size == 0xb) {
				if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
				}
				pSVar78 =  Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_0;
				if (pSVar78 == null) {
					if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
					}
					pWVar80 = Wardraft_Dev_PlaneFixSelfTest_<>c.__9;
					pSVar78 =  func_0x02600c80(System_Predicate<BoxCollider>_TypeInfo);
					in_x3 = 0x0;
					System_Predicate<object>.ctor(pSVar78,pWVar80, (longlong)Method_Wardraft_Dev_PlaneFixSelfTest_<>c_<Test>b__28_0__, 0x0);
					ppSVar28 = &Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_0;
					*ppSVar28 = pSVar78;
					func_0x026009b8(ppSVar28,pSVar78);
				}
				uVar74 = FUN_03655e64(pSVar29,pSVar78, Method_System_Collections_Generic_List<BoxCollider>_Exists__);
				pWVar36 = 0x0;
				if ((uVar74 & 1) == 0) {
					pWVar36 = __this_04;
				}
				if ((uVar74 & 1) == 0) {
					if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
					}
					pSVar78 =  Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_1;
					if (pSVar78 == null) {
						if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
						}
						pWVar80 = Wardraft_Dev_PlaneFixSelfTest_<>c.__9;
						pSVar78 =  func_0x02600c80(System_Predicate<BoxCollider>_TypeInfo);
						in_x3 = 0x0;
						System_Predicate<object>.ctor(pSVar78,pWVar80, (longlong)Method_Wardraft_Dev_PlaneFixSelfTest_<>c_<Test>b__28_1__, 0x0);
						ppSVar28 = &Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_1;
						*ppSVar28 = pSVar78;
						func_0x026009b8(ppSVar28,pSVar78);
					}
					uVar74 = FUN_03655e64(pSVar29,pSVar78, Method_System_Collections_Generic_List<BoxCollider>_Exists__);
					if ((uVar74 & 1) == 0) {
						if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
						}
						pSVar78 =  Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_2;
						if (pSVar78 == null) {
							if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo);
							}
							pWVar80 = Wardraft_Dev_PlaneFixSelfTest_<>c.__9;
							pSVar78 =  func_0x02600c80(System_Predicate<BoxCollider>_TypeInfo);
							in_x3 = 0x0;
							System_Predicate<object>.ctor(pSVar78,pWVar80, (longlong)Method_Wardraft_Dev_PlaneFixSelfTest_<>c_<Test>b__28_2__, 0x0);
							ppSVar28 = &Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_2;
							*ppSVar28 = pSVar78;
							func_0x026009b8(ppSVar28,pSVar78);
						}
						lVar23 = FUN_03655f48(pSVar29,pSVar78, Method_System_Collections_Generic_List<BoxCollider>_FindAll__);
						bVar8 = *(int *)(lVar23 + 0x18) == 4;
						goto code_r0x02ac8728;
					}
				}
				bVar8 = false;
				pWVar36 = __this_04;
			}
			else {
				bVar8 = false;
				pWVar36 = __this_04;
			}
		code_r0x02ac8728:
			auStack_2b0._0_4_ = pSVar29._size;
			pIVar41 = func_0x02600b74(int_TypeInfo,auStack_2b0);
			pSVar27 = System_String.Format("A {0} décor colliders (want 11: 4 wreaths, 1 duffel, 4 blankets, 2 cargo nets; (v66) the rear-left duffel by the game-mode stand + the front corners' crate + ammo box are gone)",pIVar41);
			Wardraft_Dev_PlaneFixSelfTest.Check(pWVar36,bVar8,pSVar27,in_x3);
			auStack_c0._0_4_ = pSVar30._size;
			if (auStack_c0._0_4_ == 2) {
				if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar78 =  Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_3;
				if (pSVar78 == null) {
					if ((Wardraft_Dev_PlaneFixSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar80 = Wardraft_Dev_PlaneFixSelfTest_<>c.__9;
					pSVar78 =  func_0x02600c80(System_Predicate<BoxCollider>_TypeInfo);
					in_x3 = 0x0;
					System_Predicate<object>.ctor(pSVar78,pWVar80, (longlong)Method_Wardraft_Dev_PlaneFixSelfTest_<>c_<Test>b__28_3__, 0x0);
					ppSVar28 = &Wardraft_Dev_PlaneFixSelfTest_<>c.__9__28_3;
					*ppSVar28 = pSVar78;
					func_0x026009b8(ppSVar28,pSVar78);
				}
				bVar10 = FUN_03655e64(pSVar30,pSVar78, Method_System_Collections_Generic_List<BoxCollider>_Exists__);
				auStack_c0._0_4_ = pSVar30._size;
				bVar8 = (bool)(~bVar10 & 1);
			}
			else {
				bVar8 = false;
			}
			pIVar41 = func_0x02600b74(int_TypeInfo,auStack_c0);
			pSVar27 = System_String.Format("A {0} map crates by the jump door (want 2: (v66) the stacked rear-left pair made room for the game-mode stand)",pIVar41);
			Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,in_x3);
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<BoxCollider>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_00, pSVar29, Method_System_Collections_Generic_List<BoxCollider>__ctor__);
			pWStack_c8._all_5__7 = __this_00;
			func_0x026009b8(&pWStack_c8._all_5__7,__this_00);
			System_Collections_Generic_List<object>.AddRange(pWStack_c8._all_5__7, pSVar30, Method_System_Collections_Generic_List<BoxCollider>_AddRange__);
			System_Collections_Generic_List<object>.GetEnumerator(auStack_2b0, pWStack_c8._all_5__7,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
			pIStack_d8 = uStack_2a8;
			auStack_e0 = auStack_2b0;
			pSStack_d0 = uStack_2a0;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__), pSVar4 = pSStack_d0, bVar8) {
				pSVar27 = UnityEngine_Object.get_name(pSStack_d0);
				pMVar52 = extraout_x1_12;
				if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar52 = extraout_x1_13;
				}
				SStack_e8 = (System_Nullable_Int32Enum__o) Wardraft_Dev_PlaneFixSelfTest.Expected(pSVar27,pMVar52);
				pUVar33 =  UnityEngine_Component.GetComponent<object>(pSVar4,  Method_UnityEngine_Component_GetComponent<ImpactSurface>__);
				uVar15 = pWStack_c8._mask_5__6;
				pUVar43 = UnityEngine_Component.get_gameObject(pSVar4);
				uVar14 = UnityEngine_GameObject.get_layer(pUVar43);
				if ((uVar15 >> (ulong)(uVar14 & 0x1f) & 1) == 0) {
					bVar8 = false;
				}
				else {
					pUVar43 = UnityEngine_Component.get_gameObject(pSVar4);
					uVar15 = UnityEngine_GameObject.get_layer(pUVar43);
					bVar8 = (float)uVar15 == pWStack_310._0_4_;
				}
				pUVar69 =  UnityEngine_Collider.get_attachedRigidbody(pSVar4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Equality(pUVar69,null);
				if ((bVar9) && (bVar9 = UnityEngine_Collider.get_enabled(pSVar4), bVar9)) {
					bVar9 = UnityEngine_Collider.get_isTrigger(pSVar4);
					bVar10 = ~bVar9 & 1;
				}
				else {
					bVar10 = 0;
				}
				if ((bVar10 & bVar8) == 0) {
		code_r0x02ac8aac:
					bVar8 = false;
				}
				else {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
					if (!bVar8) goto code_r0x02ac8aac;
					if (SStack_e8.hasValue == false) {
						bVar8 = false;
					}
					else {
						iVar13 = *(int *)&pUVar33[1].monitor;
						iVar16 = System_Nullable<Int32Enum>.get_Value(&SStack_e8, Method_System_Nullable<SurfaceType>_get_Value__);
						bVar8 = iVar13 == iVar16;
					}
				}
				pSVar24 = func_0x02600adc(object___TypeInfo,7);
				pSVar27 = UnityEngine_Object.get_name(pSVar4);
				pSVar24[0] = pSVar27;
				func_0x026009b8(pSVar24.m_Items,pSVar27);
				pUVar43 = UnityEngine_Component.get_gameObject(pSVar4);
				iVar13 = UnityEngine_GameObject.get_layer(pUVar43);
				pSVar27 = UnityEngine_LayerMask.LayerToName(iVar13);
				pSVar24[1] = pSVar27;
				func_0x026009b8(pSVar24.m_Items + 1,pSVar27);
				pSVar27 = UnityEngine_LayerMask.LayerToName((uint)pWStack_310._0_4_ & ((int)pWStack_310._0_4_ >> 0x1f ^ 0xffffffffU));
				pSVar24[2] = pSVar27;
				func_0x026009b8(pSVar24.m_Items + 2,pSVar27);
				uVar15 = pWStack_c8._mask_5__6;
				pUVar43 = UnityEngine_Component.get_gameObject(pSVar4);
				uVar14 = UnityEngine_GameObject.get_layer(pUVar43);
				auStack_2b0 = (undefined1  [8]) (CONCAT71(auStack_2b0._1_7_,(char)(uVar15 >> (ulong)(uVar14 & 0x1f))) & 0xffffffffffffff01);
				pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_2b0);
				pSVar24[3] = pIVar41;
				func_0x026009b8(pSVar24.m_Items + 3,pIVar41);
				auStack_c0[0] = bVar10;
				pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_c0);
				pSVar24[4] = pIVar41;
				func_0x026009b8(pSVar24.m_Items + 4,pIVar41);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar33,null);
				pSVar26 = "A {0}: layer {1} (walls {2}, locomotion {3}), static solid {4}, surface {5} (want {6})";
				pSVar27 = "none";
				if (bVar9) {
					auStack_2b0 = (undefined1  [8])Wardraft_Effects_SurfaceType_TypeInfo;
					uStack_2a0 =  CONCAT44(uStack_2a0._4_4_,*(undefined4 *)&pUVar33[1].monitor);
					uStack_2a8 = 0xffffffffffffffff;
					pSVar27 = System_Enum.ToString(auStack_2b0);
				}
				pSVar24[5] = pSVar27;
				func_0x026009b8(pSVar24.m_Items + 5,pSVar27);
				auStack_2b0[0] = SStack_e8.hasValue;
				auStack_2b0._1_3_ = SStack_e8._1_3_;
				auStack_2b0._4_4_ = SStack_e8.value;
				pIVar41 = func_0x02600b74(System_Nullable<SurfaceType>_TypeInfo,auStack_2b0);
				pSVar24[6] = pIVar41;
				func_0x026009b8(pSVar24.m_Items + 6,pIVar41);
				pSVar27 = System_String.Format(pSVar26,pSVar24);
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,in_x3);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
			System_Collections_Generic_List<object>.GetEnumerator(auStack_2b0,pSVar30,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
			pIStack_d8 = uStack_2a8;
			auStack_e0 = auStack_2b0;
			pSStack_d0 = uStack_2a0;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__), pSVar4 = pSStack_d0, bVar8) {
				pUVar33 =  UnityEngine_Component.GetComponent<object>(pSStack_d0,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
				pUVar69 =  UnityEngine_Component.GetComponent<object>(pSVar4,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
				if (bVar8) {
					pUVar44 =  UnityEngine_Renderer.get_sharedMaterial(pUVar33);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar44,null);
					if (!bVar8) goto code_r0x02ac8fb4;
					pUVar44 =  UnityEngine_Renderer.get_sharedMaterial(pUVar33);
					pSVar27 = UnityEngine_Object.get_name(pUVar44);
					bVar8 = System_String.StartsWith(pSVar27,"Mat_Planks_In");
					if (!bVar8) goto code_r0x02ac8fb4;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar69,null);
					if (!bVar8) goto code_r0x02ac8fb4;
					pUVar44 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar69);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar44,null);
					if (!bVar8) goto code_r0x02ac8fb4;
					pUVar44 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar69);
					pSVar27 = UnityEngine_Object.get_name(pUVar44);
					bVar8 = System_String.op_Equality(pSVar27,"Cube");
					if (bVar8) {
						bVar8 = true;
					}
					else {
						pUVar69 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar69);
						pSVar27 = UnityEngine_Object.get_name(pUVar69);
						bVar8 = System_String.StartsWith(pSVar27,"Combined Mesh");
					}
				}
				else {
		code_r0x02ac8fb4:
					bVar8 = false;
				}
				UVar101 = UnityEngine_BoxCollider.get_size(pSVar4);
				pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar83 = UVar101.x - (pUVar56.oneVector).x;
				fVar95 = UVar101.y - (pUVar56.oneVector).y;
				fVar96 = UVar101.z - (pUVar56.oneVector).z;
				if (9.9999994e-11 <= fVar96 * fVar96 + fVar83 * fVar83 + fVar95 * fVar95) {
					bVar9 = false;
				}
				else {
					UVar101 = UnityEngine_BoxCollider.get_center(pSVar4);
					pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar83 = UVar101.x - (pUVar56.zeroVector).x;
					fVar95 = UVar101.y - (pUVar56.zeroVector).y;
					fVar96 = UVar101.z - (pUVar56.zeroVector).z;
					bVar9 = fVar96 * fVar96 + fVar83 * fVar83 + fVar95 * fVar95 < 9.9999994e-11;
				}
				uVar91 = 0;
				uVar86 = 0;
				pUVar69 =  UnityEngine_Component.GetComponent<object>(pSVar4,  Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar11 = UnityEngine_Object.op_Equality(pUVar69,null);
				if (bVar11) {
					pSVar24 = UnityEngine_Component.GetComponents<object>(pSVar4,  Method_UnityEngine_Component_GetComponents<MonoBehaviour>__);
					bVar11 = (int)pSVar24.Length == 1;
				}
				else {
					bVar11 = false;
				}
				pSVar24 = func_0x02600adc(object___TypeInfo,5);
				pSVar27 = UnityEngine_Object.get_name(pSVar4);
				pSVar24[0] = pSVar27;
				func_0x026009b8(pSVar24.m_Items,pSVar27);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(pUVar33,null);
				pSVar26 = "A {0}: the map's crate (cube + {1}), collider = the visible cube {2}, nothing but its surface (never breaks) {3}, size {4:F2} m";
				pSVar27 = "none";
				if (bVar12) {
					pUVar69 =  UnityEngine_Renderer.get_sharedMaterial(pUVar33);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(pUVar69,null);
					pSVar27 = "none";
					if (bVar12) {
						pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar33);
						pSVar27 = UnityEngine_Object.get_name(pUVar33);
					}
				}
				pSVar24[1] = pSVar27;
				func_0x026009b8(pSVar24.m_Items + 1,pSVar27);
				auStack_c0[0] = bVar9;
				pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_c0);
				pSVar24[2] = pIVar41;
				func_0x026009b8(pSVar24.m_Items + 2,pIVar41);
				auStack_260[0] = bVar11;
				pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_260);
				pSVar24[3] = pIVar41;
				func_0x026009b8(pSVar24.m_Items + 3,pIVar41);
				pUVar32 = UnityEngine_Component.get_transform(pSVar4);
				UVar101 = UnityEngine_Transform.get_lossyScale(pUVar32);
				auStack_2b0._0_4_ = UVar101.x;
				pIVar41 =  func_0x02600b74(UVar101.x,CONCAT44(uVar86,UVar101.y),CONCAT44(uVar91,UVar101.z), float_TypeInfo,auStack_2b0);
				pSVar24[4] = pIVar41;
				func_0x026009b8(pSVar24.m_Items + 4,pIVar41);
				pSVar27 = System_String.Format(pSVar26,pSVar24);
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,(bool)(bVar9 & bVar8 & bVar11),pSVar27,in_x3);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
			pSVar24 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_c8._decor_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
			iVar13 = pSVar30._size;
			pSVar53 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_c8._decor_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
			auStack_2b0._0_4_ = (int)pSVar53.Length - pSVar30._size;
			pIVar41 = func_0x02600b74(int_TypeInfo,auStack_2b0);
			pSVar27 = System_String.Format("A no collider on the décor meshes (lamps, lanterns, garlands, lights, wreaths): {0} extra",pIVar41);
			Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,iVar13 == (int)pSVar24.Length,pSVar27,in_x3);
			__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
			System_Collections_Generic_List<Vector3>.ctor(__this_01, Method_System_Collections_Generic_List<Vector3>__ctor__);
			pSVar24 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_c8._decor_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
			uVar15 = (uint)pSVar24.Length;
			if (0 < (int)uVar15) {
				uVar14 = 0;
				do {
					pUVar33 = pSVar24[(int)uVar14];
					pUVar69 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar33);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Equality(pUVar69,null);
					if (!bVar8) {
						pSVar27 = UnityEngine_Object.get_name(pUVar33);
						bVar8 = System_String.op_Equality(pSVar27,"DecorGlow");
						if (!bVar8) {
							pUVar32 = UnityEngine_Component.get_transform(pUVar33);
							pUVar32 = UnityEngine_Transform.get_parent(pUVar32);
							pUVar45 = UnityEngine_GameObject.get_transform(pWStack_c8._decor_5__5);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = UnityEngine_Object.op_Inequality(pUVar32,pUVar45);
							if (!bVar8) {
								__this_02 = UnityEngine_MeshFilter.get_sharedMesh(pUVar33);
								pUVar46 = UnityEngine_Mesh.get_vertices(__this_02);
								if (0 < (int)pUVar46.Length) {
									uVar74 = 0;
									uVar55 = pUVar46.Length & 0xffffffff;
									pfVar75 = &pUVar46[0].z;
									do {
										fVar83 = ((pfVar75 + -2)).x;
										fVar95 = pfVar75[-1];
										fVar96 = *pfVar75;
										pUVar32 = UnityEngine_Component.get_transform(pUVar33);
										UVar101 = UnityEngine_Transform.TransformPoint(pUVar32,fVar83,fVar95,fVar96);
										pMVar52 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar59 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										uVar15 = __this_01._size;
										if (uVar15 < (uint)pUVar59.Length) {
											__this_01._size = uVar15 + 1;
											pUVar59[(int)uVar15].x = UVar101.x;
											pUVar59[(int)uVar15].y = UVar101.y;
											pUVar59[(int)uVar15].z = UVar101.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,UVar101, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
										}
										uVar15 = (uint)pUVar46.Length;
										uVar55 = (ulong)uVar15;
										uVar74 = uVar74 + 1;
										pfVar75 = pfVar75 + 3;
									} while ((long)uVar74 < (long)(int)uVar15);
								}
							}
						}
					}
					uVar15 = (uint)pSVar24.Length;
					uVar14 = uVar14 + 1;
				} while ((int)uVar14 < (int)uVar15);
			}
			System_Collections_Generic_List<object>.GetEnumerator(auStack_2b0,pSVar29,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
			pIStack_d8 = uStack_2a8;
			auStack_e0 = auStack_2b0;
			pSStack_d0 = uStack_2a0;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__), pSVar4 = pSStack_d0, bVar8) {
				UVar101 = UnityEngine_BoxCollider.get_size(pSStack_d0);
				pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar83 = (pUVar56.oneVector).x;
				fVar95 = (pUVar56.oneVector).y;
				fVar82 = (pUVar56.oneVector).z;
				System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_2b0,__this_01,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
				fVar98 = UVar101.x * 0.5;
				fVar87 = UVar101.y * 0.5;
				fVar84 = UVar101.z * 0.5;
				fVar96 = fVar83 * 9.0;
				fVar97 = fVar95 * 9.0;
				pWStack_310._0_4_ = fVar82 * 9.0;
				fVar83 = fVar83 * -9.0;
				fVar95 = fVar95 * -9.0;
				iVar13 = 0;
				pIStack_108 = uStack_2a8;
				auStack_110 = auStack_2b0;
				fStack_f8 = SUB84(pIStack_298,0);
				uStack_f4 = (undefined4)((ulong)pIStack_298 >> 0x20);
				pSStack_100 = uStack_2a0;
				fVar82 = fVar82 * -9.0;
				while (bVar8 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar8) {
					position_02.z = fStack_f8;
					position_02._0_8_ = pSStack_100;
					pUVar32 = UnityEngine_Component.get_transform(pSVar4);
					UVar101 = UnityEngine_Transform.InverseTransformPoint(pUVar32,position_02);
					UVar100 = UnityEngine_BoxCollider.get_center(pSVar4);
					if (((ABS(UVar101.x - UVar100.x) <= fVar98 + 0.003) && (ABS(UVar101.y - UVar100.y) <= fVar87 + 0.003)) && (ABS(UVar101.z - UVar100.z) <= fVar84 + 0.003)) {
						fVar99 = UVar101.x - UVar100.x;
						fVar94 = UVar101.y - UVar100.y;
						fVar88 = UVar101.z - UVar100.z;
						if (fVar99 <= fVar96) {
							fVar96 = fVar99;
						}
						iVar13 = iVar13 + 1;
						if (fVar94 <= fVar97) {
							fVar97 = fVar94;
						}
						if (fVar88 <= pWStack_310._0_4_) {
							pWStack_310._0_4_ = fVar88;
						}
						if (fVar83 <= fVar99) {
							fVar83 = fVar99;
						}
						if (fVar95 <= fVar94) {
							fVar95 = fVar94;
						}
						if (fVar82 <= fVar88) {
							fVar82 = fVar88;
						}
					}
				}
				System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_110,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
				if (iVar13 == 0) {
					fVar99 = 9.0;
				}
				else {
					fVar99 = fVar98 - fVar83;
					if (fVar98 - fVar83 <= fVar98 + fVar96) {
						fVar99 = fVar98 + fVar96;
					}
					fVar83 = fVar87 - fVar95;
					if (fVar87 - fVar95 <= fVar87 + fVar97) {
						fVar83 = fVar87 + fVar97;
					}
					fVar95 = fVar84 - fVar82;
					if (fVar84 - fVar82 <= fVar84 + pWStack_310._0_4_) {
						fVar95 = fVar84 + pWStack_310._0_4_;
					}
					if (fVar83 <= fVar95) {
						fVar83 = fVar95;
					}
					if (fVar99 <= fVar83) {
						fVar99 = fVar83;
					}
				}
				pSVar27 = UnityEngine_Object.get_name(pSVar4);
				auStack_2b0._0_4_ = iVar13;
				pIVar41 = func_0x02600b74(int_TypeInfo,auStack_2b0);
				auStack_c0._0_4_ = fVar99 * 100.0;
				pIVar19 = func_0x02600b74(float_TypeInfo,auStack_c0);
				pSVar27 = System_String.Format("B {0} tight: {1} prop vertices inside, the emptiest face {2:F1} cm from the prop (<= 2.5)",pSVar27,pIVar41,pIVar19);
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,fVar99 <= 0.025 && 0x13 < iVar13,pSVar27,pIVar19);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
			pSVar18 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Bounds>>_TypeInfo);
			FUN_0354edd8(pSVar18,Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>__ctor__);
			pSStack_118 = pSVar18;
			func_0x026009b8(&pSStack_118,pSVar18);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<BundleStation>__);
			uVar15 = (uint)pSVar24.Length;
			if (0 < (int)uVar15) {
				uVar14 = 0;
				do {
					pUVar33 = pSVar24[(int)uVar14];
					pUVar32 = UnityEngine_Component.get_transform(pUVar33);
					UVar101 = UnityEngine_Transform.TransformPoint(pUVar32,*(float *)&pUVar33[3].monitor, *(float *)((long)&pUVar33[3].monitor + 4), *(float *)&pUVar33[3].m_CachedPtr);
					pUVar32 = UnityEngine_Component.get_transform(pUVar33);
					UVar100 = UnityEngine_Transform.TransformVector(pUVar32,*(float *)((long)&pUVar33[3].m_CachedPtr + 4),0.0, *(float *)&pUVar33[4].klass);
					pSVar18 = pSStack_118;
					pSVar27 = UnityEngine_Object.get_name(pUVar33);
					pSVar27 = System_String.Concat("rug ",pSVar27);
					pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar89 = (pUVar56.upVector).x;
					uVar92 = (pUVar56.upVector).y;
					auStack_2b0 = (undefined1  [8]) CONCAT44(UVar101.y + (float)uVar92 * 1.1,UVar101.x + (float)uVar89 * 1.1);
					pIStack_258 = 0x0;
					auStack_260 = (undefined1  [8])0x0;
					pIStack_248 = 0x0;
					pSStack_250 = 0x0;
					uStack_2a8 =  CONCAT44(ABS(UVar100.x) * 0.5,UVar101.z + (pUVar56.upVector).z * 1.1);
					uStack_2a0 = CONCAT44(ABS(UVar100.z) * 0.5,0x3f8ccccd);
					System_ValueTuple<object,_Bounds>.ctor(auStack_260,pSVar27, auStack_2b0, Method_System_ValueTuple<string,_Bounds>__ctor__);
					pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_Add__;
					pIStack_b8 = pIStack_258;
					auStack_c0 = auStack_260;
					pIStack_a8 = pIStack_248;
					pSStack_b0 = pSStack_250;
					pSVar53 = pSVar18._items;
					pSVar18._version = pSVar18._version + 1;
					uVar15 = pSVar18._size;
					if (uVar15 < (uint)pSVar53.Length) {
						pSVar18._size = uVar15 + 1;
						pSVar53[(long)(int)uVar15 * 4 + 1] = pIStack_258;
						pSVar53[(long)(int)uVar15 * 4] = auStack_260;
						pSVar53[(long)(int)uVar15 * 4 + 3] = pIStack_248;
						pSVar53[(long)(int)uVar15 * 4 + 2] = pSStack_250;
						func_0x026009b8(pSVar53.m_Items + (long)(int)uVar15 * 4,0);
					}
					else {
						uStack_2a8 = pIStack_258;
						auStack_2b0 = auStack_260;
						pIStack_298 = pIStack_248;
						uStack_2a0 = pSStack_250;
						System_Collections_Generic_List<ValueTuple<object,_Bounds>>.AddWithResize(pSVar18,auStack_2b0, *(MethodInfo_344F6AC **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
					}
					pSVar53 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar33,true,  Method_UnityEngine_Component_GetComponentsInChildren<ConsoleButton>__);
					if (0 < (int)pSVar53.Length) {
						uVar74 = 0;
						uVar55 = pSVar53.Length & 0xffffffff;
						do {
							pIVar41 = pSVar53[uVar74];
							pSVar27 = UnityEngine_Object.get_name(pUVar33);
							pSVar27 = System_String.Concat("button ",pSVar27);
							if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4(pSVar27,pIVar41,&pSStack_118);
							uVar15 = (uint)pSVar53.Length;
							uVar55 = (ulong)uVar15;
							uVar74 = uVar74 + 1;
						} while ((long)uVar74 < (long)(int)uVar15);
					}
					uVar15 = (uint)pSVar24.Length;
					uVar14 = uVar14 + 1;
				} while ((int)uVar14 < (int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<AttachmentStation>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("attachment station",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<StationZone>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("attachment carpet",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ArsenalMirror>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("mirror",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<PlaneMirror>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("mirror glass",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ArsenalPlatform>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("try-on platform",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<TabletDock>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("tablet dock",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<ConsoleButton>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("button",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<PlaneButton>__);
			if (0 < (int)pSVar24.Length) {
				uVar74 = 0;
				uVar55 = pSVar24.Length & 0xffffffff;
				do {
					pIVar41 = pSVar24[uVar74];
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PlaneFixSelfTest.<Test>g__AddR_28_4("button",pIVar41,&pSStack_118);
					uVar15 = (uint)pSVar24.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			pUVar33 =  UnityEngine_GameObject.Find("C_CockpitDoor");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
			if (bVar8) {
				pUVar31 =  UnityEngine_GameObject.GetComponent<object>(pUVar33,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
				UnityEngine_Collider.get_bounds(auStack_2b0,pUVar31);
				pIStack_128 = uStack_2a8;
				pSStack_130 = auStack_2b0;
				pSStack_120 = uStack_2a0;
				UnityEngine_Bounds.Expand(&pSStack_130,0.1);
				pSVar18 = pSStack_118;
				pIStack_258 = 0x0;
				auStack_260 = (undefined1  [8])0x0;
				pIStack_248 = 0x0;
				pSStack_250 = 0x0;
				uStack_2a8 = pIStack_128;
				auStack_2b0 = (undefined1  [8])pSStack_130;
				uStack_2a0 = pSStack_120;
				System_ValueTuple<object,_Bounds>.ctor(auStack_260, "cockpit door",auStack_2b0, Method_System_ValueTuple<string,_Bounds>__ctor__);
				pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_Add__;
				pIStack_b8 = pIStack_258;
				auStack_c0 = auStack_260;
				pIStack_a8 = pIStack_248;
				pSStack_b0 = pSStack_250;
				pSVar24 = pSVar18._items;
				pSVar18._version = pSVar18._version + 1;
				uVar15 = pSVar18._size;
				if (uVar15 < (uint)pSVar24.Length) {
					pSVar18._size = uVar15 + 1;
					pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_258;
					pSVar24[(long)(int)uVar15 * 4] = auStack_260;
					pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_248;
					pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_250;
					func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
				}
				else {
					uStack_2a8 = pIStack_258;
					auStack_2b0 = auStack_260;
					pIStack_298 = pIStack_248;
					uStack_2a0 = pSStack_250;
					System_Collections_Generic_List<ValueTuple<object,_Bounds>>.AddWithResize(pSVar18,auStack_2b0, *(MethodInfo_344F6AC **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
				}
			}
			pSVar18 = pSStack_118;
			pIStack_258 = 0x0;
			auStack_260 = (undefined1  [8])0x0;
			pIStack_248 = 0x0;
			pSStack_250 = 0x0;
			uStack_2a8 = (void *)0x40400000c0e00000;
			auStack_2b0 = (undefined1  [8])0x3fc0000000000000;
			uStack_2a0 = 0x4049999a40000000;
			System_ValueTuple<object,_Bounds>.ctor(auStack_260, "ramp / jump path",auStack_2b0, Method_System_ValueTuple<string,_Bounds>__ctor__);
			pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_Add__;
			pIStack_b8 = pIStack_258;
			auStack_c0 = auStack_260;
			pIStack_a8 = pIStack_248;
			pSStack_b0 = pSStack_250;
			pSVar24 = pSVar18._items;
			pSVar18._version = pSVar18._version + 1;
			uVar15 = pSVar18._size;
			if (uVar15 < (uint)pSVar24.Length) {
				pSVar18._size = uVar15 + 1;
				pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_258;
				pSVar24[(long)(int)uVar15 * 4] = auStack_260;
				pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_248;
				pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_250;
				func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
			}
			else {
				uStack_2a8 = pIStack_258;
				auStack_2b0 = auStack_260;
				pIStack_298 = pIStack_248;
				uStack_2a0 = pSStack_250;
				System_Collections_Generic_List<ValueTuple<object,_Bounds>>.AddWithResize(pSVar18,auStack_2b0, *(MethodInfo_344F6AC **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
			}
			pSVar18 = pSStack_118;
			uVar51 = 0x40e000003fc00000;
			pIStack_268 = 0x0;
			pSStack_270 = 0x0;
			pIStack_278 = 0x0;
			auStack_280 = (undefined1  [8])0x0;
			uStack_2a8 = 0x3f80000040400000;
			auStack_2b0 = (undefined1  [8])0x3fc0000000000000;
			uStack_2a0 = 0x40e000003fc00000;
			pSVar27 = auStack_2b0;
			in_x3 = Method_System_ValueTuple<string,_Bounds>__ctor__;
			System_ValueTuple<object,_Bounds>.ctor(auStack_280, "aisle",pSVar27, Method_System_ValueTuple<string,_Bounds>__ctor__);
			pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_Add__;
			pIStack_b8 = pIStack_278;
			auStack_c0 = auStack_280;
			pIStack_a8 = pIStack_268;
			pSStack_b0 = pSStack_270;
			pSVar24 = pSVar18._items;
			pSVar18._version = pSVar18._version + 1;
			uVar15 = pSVar18._size;
			if (uVar15 < (uint)pSVar24.Length) {
				pSVar18._size = uVar15 + 1;
				pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_278;
				pSVar24[(long)(int)uVar15 * 4] = auStack_280;
				pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_268;
				pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_270;
				auVar85 = auStack_280;
				func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
			}
			else {
				pSVar27 = *(System_String_o **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70);
				uStack_2a8 = pIStack_278;
				auStack_2b0 = auStack_280;
				pIStack_298 = pIStack_268;
				uStack_2a0 = pSStack_270;
				auVar85 = (undefined1  [8])pSStack_270;
				System_Collections_Generic_List<ValueTuple<object,_Bounds>>.AddWithResize(pSVar18,auStack_2b0, pSVar27);
			}
			System_Collections_Generic_List<object>.GetEnumerator(auStack_2b0, pWStack_c8._all_5__7,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
			pIStack_d8 = uStack_2a8;
			auStack_e0 = auStack_2b0;
			pSStack_d0 = uStack_2a0;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__), pSVar4 = pSStack_d0, bVar8) {
				pSVar29 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar29, Method_System_Collections_Generic_List<string>__ctor__);
				UnityEngine_Collider.get_bounds(auStack_2b0,pSVar4);
				uVar86 = auStack_2b0._0_4_;
				uVar91 = auStack_2b0._4_4_;
				fVar83 = (float)uStack_2a8;
				fVar95 = uStack_2a8._4_4_;
				fVar96 = (float)uStack_2a0;
				fVar97 = uStack_2a0._4_4_;
				FUN_03550348(auStack_2b0,pSStack_118, Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_GetEnumerator__);
				pIStack_158 = uStack_2a8;
				pSStack_160 = auStack_2b0;
				uStack_148 = pIStack_298;
				pSStack_150 = uStack_2a0;
				uStack_138 = uStack_288;
				uStack_140 = uStack_290;
				auVar85 = (undefined1  [8])uStack_2a0;
				uVar51 = uStack_290;
				while (uVar74 = FUN_04449d9c(&pSStack_160, Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Bounds>>_MoveNext__), pSVar70 = pSStack_150, (uVar74 & 1) != 0) {
					fVar82 = (float)uStack_148;
					fVar84 = uStack_140._4_4_;
					if ((float)uStack_148 - uStack_140._4_4_ <= (float)uVar86 + fVar95) {
						fVar87 = uStack_148._4_4_;
						fVar98 = (float)uStack_138;
						if ((((float)uVar91 - fVar96 <= uStack_148._4_4_ + (float)uStack_138) && (auVar85 = (undefined1  [8])0x0, (float)uVar86 - fVar95 <= (float)uStack_148 + uStack_140._4_4_)) && (auVar85 = (undefined1  [8])0x0, uStack_148._4_4_ - (float)uStack_138 <= (float)uVar91 + fVar96)) {
							fVar99 = (float)uStack_140;
							fVar94 = uStack_138._4_4_;
							auVar85 = (undefined1  [8])0x0;
							if (((float)uStack_140 - uStack_138._4_4_ <= fVar83 + fVar97) && (auVar85 = (undefined1  [8])0x0, fVar83 - fVar97 <= (float)uStack_140 + uStack_138._4_4_)) {
								if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UStack_2c8.m_Center.x = fVar82;
								UStack_2e0.m_Center.x = (float)uVar86;
								UStack_2c8.m_Center.y = fVar87;
								UStack_2c8.m_Center.z = fVar99;
								UStack_2c8.m_Extents.x = fVar84;
								UStack_2e0.m_Center.y = (float)uVar91;
								UStack_2c8.m_Extents.y = fVar98;
								UStack_2c8.m_Extents.z = fVar94;
								UStack_2e0.m_Center.z = fVar83;
								UStack_2e0.m_Extents.x = fVar95;
								UStack_2e0.m_Extents.y = fVar96;
								UStack_2e0.m_Extents.z = fVar97;
								fVar82 = Wardraft_Dev_PlaneFixSelfTest.Overlap(&UStack_2c8,&UStack_2e0,pSVar27);
								auVar85 = (undefined1  [8])0x0;
								if (0.0005 < fVar82) {
									auVar85 = (undefined1  [8])0x0;
									auStack_2b0._0_4_ = fVar82 * 1000.0;
									pSVar27 = func_0x02600b74(float_TypeInfo,auStack_2b0);
									pSVar26 = System_String.Format("{0} ({1:F1} L)",pSVar70, pSVar27);
									pMVar52 = Method_System_Collections_Generic_List<string>_Add__;
									pSVar24 = pSVar29._items;
									pSVar29._version = pSVar29._version + 1;
									uVar15 = pSVar29._size;
									if (uVar15 < (uint)pSVar24.Length) {
										pSVar29._size = uVar15 + 1;
										pSVar24[(int)uVar15] = pSVar26;
										func_0x026009b8();
									}
									else {
										pSVar27 = *(System_String_o **) (*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<object>.AddWithResize(pSVar29,pSVar26,pSVar27);
									}
								}
							}
						}
					}
				}
				FUN_04449d98(&pSStack_160, Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Bounds>>_Dispose__);
				iVar13 = pSVar29._size;
				pSVar27 = UnityEngine_Object.get_name(pSVar4);
				auStack_2b0._4_4_ = (float)uVar91 - fVar96;
				auStack_2b0._0_4_ = (float)uVar86 - fVar95;
				uStack_2a8 = CONCAT44(uStack_2a8._4_4_,fVar83 - fVar97);
				pIVar41 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_2b0);
				auStack_c0._4_4_ = (float)uVar91 + fVar96;
				auStack_c0._0_4_ = (float)uVar86 + fVar95;
				pIStack_b8 = CONCAT44(pIStack_b8._4_4_,fVar83 + fVar97);
				in_x3 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_c0);
				pSVar26 = System_String.Format("C {0} ({1:F2}..{2:F2}) clear of rugs / stations / mirror / dock / buttons / doors / jump path / aisle",pSVar27,pIVar41, in_x3);
				pSVar27 = "";
				if (0 < pSVar29._size) {
					pSVar27 = System_String.Join(", ", pSVar29);
					pSVar27 = System_String.Concat(": ",pSVar27);
				}
				pSVar27 = System_String.Concat(pSVar26,pSVar27);
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,iVar13 == 0,pSVar27,in_x3);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandTapSounds>__);
			uVar15 = (uint)pSVar24.Length;
			if ((int)uVar15 < 1) {
				pUVar33 = 0x0;
			}
			else {
				pUVar33 = 0x0;
				uVar14 = 0;
				do {
					pUVar69 = pSVar24[(int)uVar14];
					pUVar44 =  UnityEngine_Component.GetComponent<object>(pUVar69,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar44,null);
					if (bVar8) {
						if (*(char *)((long)&pUVar44[2].monitor + 4) != '\0') {
							pUVar33 = pUVar69;
						}
					}
					uVar15 = (uint)pSVar24.Length;
					uVar14 = uVar14 + 1;
				} while ((int)uVar14 < (int)uVar15);
			}
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar49 = Wardraft_Audio_SurfaceAudio.Get();
			pWStack_c8._lib_5__8 = pWVar49;
			func_0x026009b8();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pUVar33,null);
			if (bVar8) {
		code_r0x02acb16c:
				in_x2 = "D needs the local HandTapSounds + SurfaceAudio";
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,false,"D needs the local HandTapSounds + SurfaceAudio",in_x3);
				goto code_r0x02ac53d4;
			}
			pWVar49 = pWStack_c8._lib_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pWVar49,null);
			if (bVar8) goto code_r0x02acb16c;
			*(undefined1 *)((long)&pUVar33[5].monitor + 5) = 0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar65 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			pWStack_c8._demo_5__9 = pWVar65;
			func_0x026009b8();
			bVar8 = UnityEngine_Object.op_Inequality(pWStack_c8._demo_5__9,null);
			if (bVar8) {
				UnityEngine_Behaviour.set_enabled(pWStack_c8._demo_5__9,false);
			}
			pWStack_c8._left_5__10 = pWStack_c8._loco_5__3.leftHandTransform;
			func_0x026009b8();
			pWStack_c8._right_5__11 = pWStack_c8._loco_5__3.rightHandTransform;
			func_0x026009b8();
			pUVar48 = pWStack_c8._loco_5__3.headCollider;
			pUVar32 = UnityEngine_Component.get_transform(pUVar48);
			pUVar68 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
			pUVar50 =  FUN_05461088(pWStack_c8._left_5__10,"XRController",0);
			if (pUVar50 == null) {
		code_r0x02acb2f8:
				pUVar50 = 0x0;
			}
			else {
				if ((byte)pUVar50.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02acb2f8;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar50.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar50 = 0x0;
				}
			}
			pUVar68[0] = pUVar50;
			func_0x026009b8();
			pUVar50 =  FUN_05461088(pWStack_c8._right_5__11,"XRController",0);
			if (pUVar50 == null) {
		code_r0x02acb3a0:
				pUVar50 = 0x0;
			}
			else {
				if ((byte)pUVar50.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02acb3a0;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar50.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar50 = 0x0;
				}
			}
			pUVar68[1] = pUVar50;
			func_0x026009b8();
			pUVar50 = FUN_05461088(pUVar32,"TrackedPoseDriver",0);
			if (pUVar50 == null) {
		code_r0x02acb450:
				pUVar50 = 0x0;
			}
			else {
				if ((byte)pUVar50.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02acb450;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar50.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar50 = 0x0;
				}
			}
			pUVar68[2] = pUVar50;
			func_0x026009b8();
			pWStack_c8._tracking_5__12 = pUVar68;
			func_0x026009b8(&pWStack_c8._tracking_5__12,pUVar68);
			uVar91 = (undefined4)((ulong)uVar51 >> 0x20);
			uVar86 = (undefined4)((ulong)auVar85 >> 0x20);
			pUVar68 = pWStack_c8._tracking_5__12;
			if (0 < (int)pUVar68.Length) {
				uVar74 = 0;
				uVar55 = pUVar68.Length & 0xffffffff;
				do {
					pUVar33 = pUVar68[uVar74];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
					if (bVar8) {
						UnityEngine_Behaviour.set_enabled(pUVar33,false);
					}
					uVar91 = (undefined4)((ulong)uVar51 >> 0x20);
					uVar86 = (undefined4)((ulong)auVar85 >> 0x20);
					uVar15 = (uint)pUVar68.Length;
					uVar55 = (ulong)uVar15;
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)uVar15);
			}
			UVar101 = UnityEngine_Transform.get_localPosition(pWStack_c8._left_5__10);
			pUVar45 = pWStack_c8._right_5__11;
			(pWStack_c8._oldL_5__13).x = UVar101.x;
			(pWStack_c8._oldL_5__13).y = UVar101.y;
			(pWStack_c8._oldL_5__13).z = UVar101.z;
			UVar101 = UnityEngine_Transform.get_localPosition(pUVar45);
			(pWStack_c8._oldR_5__14).x = UVar101.x;
			(pWStack_c8._oldR_5__14).y = UVar101.y;
			(pWStack_c8._oldR_5__14).z = UVar101.z;
			UVar101 = UnityEngine_Transform.get_position(pUVar32);
			(pWStack_c8._oldHead_5__15).x = UVar101.x;
			(pWStack_c8._oldHead_5__15).y = UVar101.y;
			(pWStack_c8._oldHead_5__15).z = UVar101.z;
			UVar101 = UnityEngine_Transform.get_eulerAngles(pUVar32);
			pWStack_c8._oldYaw_5__16 = UVar101.y;
			if (pWStack_c8._left_5__10 == null) {
				ThrowNullReferenceException(UVar101.x,CONCAT44(uVar86,UVar101.y),CONCAT44(uVar91,UVar101.z));
			}
			UVar102 = UnityEngine_Transform.get_localRotation(pWStack_c8._left_5__10);
			pUVar32 = pWStack_c8._right_5__11;
			(pWStack_c8._oldLr_5__17).x = UVar102.x;
			(pWStack_c8._oldLr_5__17).y = UVar102.y;
			(pWStack_c8._oldLr_5__17).z = UVar102.z;
			(pWStack_c8._oldLr_5__17).w = UVar102.w;
			UVar102 = UnityEngine_Transform.get_localRotation(pUVar32);
			(pWStack_c8._oldRr_5__18).x = UVar102.x;
			(pWStack_c8._oldRr_5__18).y = UVar102.y;
			(pWStack_c8._oldRr_5__18).z = UVar102.z;
			(pWStack_c8._oldRr_5__18).w = UVar102.w;
			pSVar38 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
			System_Action<object,_object>.ctor(pSVar38,__this_04, (longlong)Method_Wardraft_Dev_PlaneFixSelfTest_OnPlayed__,null);
			Wardraft_Audio_SfxPool.add_Played(pSVar38);
			pSVar39 =  func_0x02600c80(System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo);
			FUN_04440694(pSVar39,__this_04,Method_Wardraft_Dev_PlaneFixSelfTest_OnTap__,0);
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_HandTapSounds.add_LocalTap(pSVar39);
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar60 = Wardraft_Player_AfkMonitor_TypeInfo.static_fields;
			pWStack_c8._afk_5__19 = pWVar60.Enabled;
			pWVar60.Enabled = false;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_c0, pWStack_c8._all_5__7,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
			uStack_2a8 = pIStack_b8;
			auStack_2b0 = auStack_c0;
			uStack_2a0 = pSStack_b0;
			(pWStack_c8.__7__wrap19)._current = pSStack_b0;
			*(Il2CppObject **)&(pWStack_c8.__7__wrap19)._index = pIStack_b8;
			(pWStack_c8.__7__wrap19)._list = auStack_c0;
			func_0x026009b8(&pWStack_c8.__7__wrap19,0);
			pWStack_c8.__1__state = -3;
			goto code_r0x02ac7ff4;
		case 3:
			pWStack_c8.__1__state = -3;
			goto code_r0x02aca878;
		case 4:
			pWStack_c8.__1__state = -3;
			if (pWStack_c8._lifted_5__27 == null) {
				ThrowNullReferenceException(uVar17,uVar51);
			}
			if (pWStack_c8._lifted_5__27._size < 1) goto code_r0x02ac5eec;
			if (__this_04 == null) {
				ThrowNullReferenceException(uVar17,uVar51);
			}
			if (__this_04.touched != false) {
				pUVar33 = __this_04.tapContact;
				pUVar69 = pWStack_c8._b_5__21;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(pUVar33,pUVar69);
				if ((!bVar8) || (0.08 <= __this_04.pushed)) goto code_r0x02ac5ef4;
				pSVar21 = __this_04.r;
				pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
				auStack_2b0._0_4_ = __this_04.pushed * 100.0;
				pIVar41 = func_0x02600b74(float_TypeInfo,auStack_2b0);
				pSVar27 = System_String.Format("        D note: {0} side push-off read {1:F0} cm next to the stand: retried once",pSVar27,pIVar41);
				System_Text_StringBuilder.AppendLine(pSVar21,pSVar27);
				pSVar42 = Wardraft_Dev_PlaneFixSelfTest.Drive(__this_04,pWStack_c8._loco_5__3,pWStack_c8._left_5__10, pWStack_c8._right_5__11,pWStack_c8._contact_5__26, pWStack_c8._dir_5__25,true,in_x5);
				pWStack_c8.__2__current = pSVar42;
				func_0x026009b8();
				iVar13 = 5;
				goto code_r0x02accaf0;
			}
			goto code_r0x02ac5ef4;
		case 5:
			pWStack_c8.__1__state = -3;
		code_r0x02ac5eec:
			if (__this_04 == null) {
				ThrowNullReferenceException(uVar17,uVar51);
			}
		code_r0x02ac5ef4:
			pWVar64 = __this_04.heardSet;
			bVar8 = false;
			if (pWVar64 != null) {
				pWVar25 = Wardraft_Audio_SurfaceAudio.Find(pWStack_c8._lib_5__8,pWStack_c8._want_5__22);
				bVar8 = pWVar64 == pWVar25.tap;
			}
			if (__this_04.touched == false) {
				bVar9 = false;
			}
			else {
				bVar9 = false;
				if (__this_04.tapKnown != false) {
					pUVar33 = __this_04.tapContact;
					pUVar69 = pWStack_c8._b_5__21;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = UnityEngine_Object.op_Equality(pUVar33,pUVar69);
				}
			}
			if ((bVar9 & bVar8) == 0) {
				bVar8 = false;
			}
			else {
				bVar8 = 0.08 <= __this_04.pushed;
			}
			pSVar24 = func_0x02600adc(object___TypeInfo,6);
			pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
			if ((pSVar27 != null) && (lVar23 = func_0x02600b70(pSVar27,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[0] = pSVar27;
			func_0x026009b8(pSVar24.m_Items,pSVar27);
			auStack_2b0[0] = __this_04.touched;
			pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_2b0);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[1] = pIVar41;
			func_0x026009b8(pSVar24.m_Items + 1,pIVar41);
			pUVar33 = __this_04.tapContact;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = UnityEngine_Object.op_Inequality(pUVar33,null);
			pSVar26 = "D {0} side: hand touched {1}, contact {2}, tap {3} (want {4}), body pushed off {5:F0} cm";
			pSVar27 = "none";
			if (bVar9) {
				pSVar27 = UnityEngine_Object.get_name(__this_04.tapContact);
			}
			if ((pSVar27 != null) && (lVar23 = func_0x02600b70(pSVar27,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[2] = pSVar27;
			pWVar36 = func_0x026009b8(pSVar24.m_Items + 2,pSVar27);
			pSVar27 = Wardraft_Dev_PlaneFixSelfTest.Name(pWVar36,__this_04.heardSet,pWStack_c8._lib_5__8,in_x3);
			if ((pSVar27 != null) && (lVar23 = func_0x02600b70(pSVar27,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[3] = pSVar27;
			func_0x026009b8(pSVar24.m_Items + 3,pSVar27);
			auStack_2b0._0_4_ = pWStack_c8._want_5__22;
			pIVar41 = func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,auStack_2b0);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[4] = pIVar41;
			func_0x026009b8(pSVar24.m_Items + 4,pIVar41);
			auStack_c0._0_4_ = __this_04.pushed * 100.0;
			pIVar41 = func_0x02600b74(float_TypeInfo,auStack_c0);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[5] = pIVar41;
			func_0x026009b8(pSVar24.m_Items + 5,pIVar41);
			pSVar27 = System_String.Format(pSVar26,pSVar24);
			pMVar52 = extraout_x1_02;
			if (__this_04.touched == false) {
		code_r0x02ac69d8:
				pSVar26 = Wardraft_Dev_PlaneFixSelfTest.get_where(__this_04,pMVar52);
			}
			else {
				pUVar33 = __this_04.tapContact;
				pUVar69 = pWStack_c8._b_5__21;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Equality(pUVar33,pUVar69);
				pSVar26 = "";
				pMVar52 = extraout_x1_03;
				if (!bVar9) goto code_r0x02ac69d8;
			}
			pSVar27 = System_String.Concat(pSVar27,pSVar26);
			Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,in_x3);
			pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
			bVar8 = System_String.Contains(pSVar27,"Blanket");
			if (bVar8) {
		code_r0x02ac7ed0:
				System_Collections_Generic_List<object>.GetEnumerator(auStack_2b0, pWStack_c8._lifted_5__27,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
				pIStack_198 = uStack_2a8;
				auStack_1a0 = auStack_2b0;
				pSStack_190 = uStack_2a0;
				do {
					while( true ) {
						bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_1a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
						pSVar4 = pSStack_190;
						if (!bVar8) {
							iVar13 = 0xac;
							goto code_r0x02ac7f90;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Object.op_Inequality(pSVar4,null);
						iVar13 = 0;
						if (!bVar8) {
							iVar13 = 0xaa;
						}
						if (iVar13 != 0) break;
						UnityEngine_Collider.set_enabled(pSVar4,true);
					}
				} while (iVar13 == 0xaa);
		code_r0x02ac7f90:
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_1a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
				if ((iVar13 != 0xac) && (iVar13 != 0)) {
		LAB_02acb0d0:
					bVar8 = false;
					goto LAB_02accaf8;
				}
				(pWStack_c8._bb_5__23).m_Center.x = 0.0;
				(pWStack_c8._bb_5__23).m_Center.y = 0.0;
				*(undefined8 *)&(pWStack_c8._bb_5__23).m_Center.z = 0;
				(pWStack_c8._bb_5__23).m_Extents.y = 0.0;
				(pWStack_c8._bb_5__23).m_Extents.z = 0.0;
				*(undefined8 *)&(pWStack_c8._dir_5__25).z = 0;
				(pWStack_c8._dir_5__25).x = 0.0;
				(pWStack_c8._dir_5__25).y = 0.0;
				pWStack_c8._lifted_5__27 = 0x0;
				(pWStack_c8._contact_5__26).y = 0.0;
				(pWStack_c8._contact_5__26).z = 0.0;
				func_0x026009b8(&pWStack_c8._lifted_5__27,0);
				pWStack_c8._b_5__21 = 0x0;
				func_0x026009b8(&pWStack_c8._b_5__21,0);
		code_r0x02ac7ff4:
				bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&pWStack_c8.__7__wrap19, Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__);
				if (!bVar8) {
					Wardraft_Dev_PlaneFixSelfTest_<Test>d__28.<>m__Finally1(pWStack_c8,method_00);
					(pWStack_c8.__7__wrap19)._list = 0x0;
					(pWStack_c8.__7__wrap19)._index = 0;
					(pWStack_c8.__7__wrap19)._version = 0;
					(pWStack_c8.__7__wrap19)._current = 0x0;
					bVar8 = pWStack_c8._afk_5__19;
					if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_AfkMonitor.Enabled = bVar8;
					pSVar38 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
					System_Action<object,_object>.ctor(pSVar38,__this_04, (longlong)Method_Wardraft_Dev_PlaneFixSelfTest_OnPlayed__, 0x0);
					Wardraft_Audio_SfxPool.remove_Played(pSVar38);
					pSVar39 =  func_0x02600c80(System_Action<bool,_bool,_SurfaceType,_Collider>_TypeInfo);
					FUN_04440694(pSVar39,__this_04,Method_Wardraft_Dev_PlaneFixSelfTest_OnTap__,0);
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_HandTapSounds.remove_LocalTap(pSVar39);
					UnityEngine_Transform.set_localPosition(pWStack_c8._left_5__10,pWStack_c8._oldL_5__13);
					UnityEngine_Transform.set_localPosition(pWStack_c8._right_5__11,pWStack_c8._oldR_5__14);
					UnityEngine_Transform.set_localRotation(pWStack_c8._left_5__10,pWStack_c8._oldLr_5__17);
					UnityEngine_Transform.set_localRotation(pWStack_c8._right_5__11,pWStack_c8._oldRr_5__18);
					pGVar54 = pWStack_c8._loco_5__3;
					UVar101 = pWStack_c8._oldHead_5__15;
					fVar83 = pWStack_c8._oldYaw_5__16;
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar54,UVar101,fVar83);
					pUVar68 = pWStack_c8._tracking_5__12;
					if (0 < (int)pUVar68.Length) {
						uVar74 = 0;
						uVar55 = pUVar68.Length & 0xffffffff;
						do {
							pUVar33 = pUVar68[uVar74];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = UnityEngine_Object.op_Inequality(pUVar33,null);
							if (bVar8) {
								UnityEngine_Behaviour.set_enabled(pUVar33,true);
							}
							uVar15 = (uint)pUVar68.Length;
							uVar55 = (ulong)uVar15;
							uVar74 = uVar74 + 1;
						} while ((long)uVar74 < (long)(int)uVar15);
					}
					pWVar65 = pWStack_c8._demo_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pWVar65,null);
					if (bVar8) {
						UnityEngine_Behaviour.set_enabled(pWStack_c8._demo_5__9,true);
					}
					pIVar41 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar41,0.5);
					pWStack_c8.__2__current = pIVar41;
					func_0x026009b8(&pWStack_c8.__2__current,pIVar41);
					iVar13 = 7;
					goto code_r0x02accaf0;
				}
				pWStack_c8._b_5__21 = (pWStack_c8.__7__wrap19)._current;
				func_0x026009b8();
				pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
				pMVar52 = extraout_x1_10;
				if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar52 = extraout_x1_11;
				}
				SVar37 = Wardraft_Dev_PlaneFixSelfTest.Expected(pSVar27,pMVar52);
				iVar13 = SVar37.value;
				if (((ulong)SVar37 & 0xff) == 0) {
					iVar13 = 1;
				}
				pWStack_c8._want_5__22 = iVar13;
				UnityEngine_Collider.get_bounds(auStack_c0,pWStack_c8._b_5__21);
				uStack_2a8 = pIStack_b8;
				auStack_2b0 = auStack_c0;
				uStack_2a0 = pSStack_b0;
				*(System_String_c **)&(pWStack_c8._bb_5__23).m_Extents.y = pSStack_b0;
				pUVar33 = pWStack_c8._b_5__21;
				*(Il2CppObject **)&(pWStack_c8._bb_5__23).m_Center.z = pIStack_b8;
				(pWStack_c8._bb_5__23).m_Center.x = (float)auStack_c0._0_4_;
				(pWStack_c8._bb_5__23).m_Center.y = (float)auStack_c0._4_4_;
				pSVar27 = UnityEngine_Object.get_name(pUVar33);
				bVar8 = System_String.Contains(pSVar27,"Wreath");
				fVar83 = (pWStack_c8._bb_5__23).m_Center.z;
				pWStack_c8._wreath_5__24 = bVar8;
				if (-2.5 <= fVar83) {
		code_r0x02ac8154:
					fVar83 = 1.0;
					uVar51 = 0;
					if ((pWStack_c8._bb_5__23).m_Center.x < 0.0) {
						fVar83 = -1.0;
					}
					fVar83 = -fVar83;
					bVar8 = true;
					pWVar71 = pWStack_c8;
				}
				else {
					pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
					bVar8 = System_String.Contains(pSVar27,"Blanket");
					if (bVar8) goto code_r0x02ac8154;
					pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
					bVar8 = System_String.Contains(pSVar27,"CargoNet");
					pWVar71 = pWStack_c8;
					if ((bVar8) || (pWStack_c8._wreath_5__24 == true)) goto code_r0x02ac8154;
					bVar8 = false;
					pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar83 = (pUVar56.forwardVector).x;
					uVar51._0_4_ = (pUVar56.forwardVector).y;
					uVar51._4_4_ = (pUVar56.forwardVector).z;
				}
				(pWVar71._dir_5__25).x = fVar83;
				(pWVar71._dir_5__25).y = (float)(int)uVar51;
				(pWVar71._dir_5__25).z = (float)(int)((ulong)uVar51 >> 0x20);
				if (pWStack_c8._wreath_5__24 == false) {
					fVar83 = (pWStack_c8._bb_5__23).m_Center.y;
		code_r0x02aca434:
					fVar95 = 0.12;
					if ((0.12 <= fVar83) && (fVar95 = fVar83, 1.2 < fVar83)) {
						fVar95 = 1.2;
					}
				}
				else {
					if ((pWStack_c8._bb_5__23).m_Center.z <= 9.5) {
						fVar83 = (pWStack_c8._bb_5__23).m_Center.y;
					}
					else {
						if (cRam0000000005e09255 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09255 = '\x01';
							cVar62 = pWStack_c8._wreath_5__24;
						}
						else {
							cVar62 = '\x01';
						}
						fVar83 = (pWStack_c8._bb_5__23).m_Center.y;
						pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar95 = (pUVar56.backVector).y;
						fVar96 = (pUVar56.backVector).z;
						(pWStack_c8._dir_5__25).x = (pUVar56.backVector).x;
						(pWStack_c8._dir_5__25).y = fVar95;
						(pWStack_c8._dir_5__25).z = fVar96;
						if (cVar62 == '\0') goto code_r0x02aca434;
					}
					fVar95 = fVar83 + 0.05;
				}
				fVar83 = (pWStack_c8._bb_5__23).m_Center.z;
				pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
				bVar9 = System_String.Contains(pSVar27,"CargoNet");
				if (bVar9) {
					fVar95 = 1.05;
					fVar83 = (pWStack_c8._bb_5__23).m_Center.z + 0.45;
				}
				pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
				bVar9 = System_String.Contains(pSVar27,"Blanket");
				fStack_170 = (pWStack_c8._bb_5__23).m_Center.x;
				fStack_16c = 0.92;
				if (!bVar9) {
					fStack_16c = fVar95;
				}
				if (bVar8) {
					fStack_168 = (pWStack_c8._dir_5__25).z;
					fStack_170 = fStack_170 + (pWStack_c8._dir_5__25).x;
				}
				else {
					fVar83 = (pWStack_c8._bb_5__23).m_Center.z;
					fStack_168 = 1.0;
				}
				fStack_168 = fVar83 + fStack_168;
				position_01.y = fStack_16c;
				position_01.x = fStack_170;
				position_01.z = fStack_168;
				UVar101 = UnityEngine_Collider.ClosestPoint(pWStack_c8._b_5__21,position_01);
				(pWStack_c8._contact_5__26).x = UVar101.x;
				(pWStack_c8._contact_5__26).y = UVar101.y;
				(pWStack_c8._contact_5__26).z = UVar101.z;
				pSVar47 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar47, Method_System_Collections_Generic_List<Collider>__ctor__);
				pWStack_c8._lifted_5__27 = pSVar47;
				func_0x026009b8(&pWStack_c8._lifted_5__27,pSVar47);
				fVar83 = (pWStack_c8._contact_5__26).x;
				fVar95 = (pWStack_c8._contact_5__26).z;
				fVar97 = (pWStack_c8._dir_5__25).x;
				fVar96 = (pWStack_c8._dir_5__25).z;
				iVar13 = pWStack_c8._mask_5__6;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar83 = fVar83 + fVar97 * 0.55;
				fVar95 = fVar95 + fVar96 * 0.55;
				lVar23 = FUN_054ab7cc(fVar83,0x3e800000,fVar95,fVar83,0x3ff33333,fVar95,0x3ea3d70a,iVar13,1,0);
				uVar15 = *(uint *)(lVar23 + 0x18);
				if ((int)uVar15 < 1) {
					bVar10 = 0;
				}
				else {
					bVar10 = 0;
					uVar14 = 0;
					do {
						pUVar48 = *(UnityEngine_Component_o **)(lVar23 + (long)(int)uVar14 * 8 + 0x20);
						pUVar32 = UnityEngine_Component.get_transform(pUVar48);
						pMVar52 = extraout_x1_14;
						if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar52 = extraout_x1_15;
						}
						bVar8 = Wardraft_Dev_PlaneFixSelfTest.IsStandPart(pUVar32,pMVar52);
						uVar15 = *(uint *)(lVar23 + 0x18);
						uVar14 = uVar14 + 1;
						bVar10 = bVar8 | bVar10;
					} while ((int)uVar14 < (int)uVar15);
				}
				if (bVar10 == 0) {
		code_r0x02aca878:
					pSVar42 = Wardraft_Dev_PlaneFixSelfTest.Drive(__this_04,pWStack_c8._loco_5__3,pWStack_c8._left_5__10, pWStack_c8._right_5__11,pWStack_c8._contact_5__26, pWStack_c8._dir_5__25,true,in_x5);
					pWStack_c8.__2__current = pSVar42;
					func_0x026009b8();
					iVar13 = 4;
				}
				else {
					uVar90 = (pWStack_c8._bb_5__23).m_Extents.x;
					uVar93 = (pWStack_c8._bb_5__23).m_Extents.y;
					fVar83 = (pWStack_c8._bb_5__23).m_Extents.z;
					UStack_188.m_Center.x = (pWStack_c8._bb_5__23).m_Center.x;
					UStack_188.m_Center.y = (pWStack_c8._bb_5__23).m_Center.y;
					UStack_188.m_Center.z = (pWStack_c8._bb_5__23).m_Center.z;
					UStack_188.m_Extents.x = ((float)uVar90 + (float)uVar90) * 0.5;
					UStack_188.m_Extents.y = ((float)uVar93 + (float)uVar93) * 0.5;
					UStack_188.m_Extents.z = (fVar83 + fVar83) * 0.5;
					UnityEngine_Bounds.Expand(&UStack_188,2.4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Collider>__);
					uVar15 = (uint)pSVar24.Length;
					if (0 < (int)uVar15) {
						uVar14 = 0;
						do {
							pUVar31 = pSVar24[(int)uVar14];
							bVar8 = UnityEngine_Collider.get_enabled(pUVar31);
							if (bVar8) {
								pUVar32 = UnityEngine_Component.get_transform(pUVar31);
								pMVar52 = extraout_x1_16;
								if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar52 = extraout_x1_17;
								}
								bVar8 = Wardraft_Dev_PlaneFixSelfTest.IsStandPart(pUVar32,pMVar52);
								if (bVar8) {
									UnityEngine_Collider.get_bounds(auStack_2b0,pUVar31);
									if (UStack_188.m_Center.x - UStack_188.m_Extents.x <= (float)auStack_2b0._0_4_ + uStack_2a8._4_4_) {
										if ((((float)auStack_2b0._4_4_ - (float)uStack_2a0 <= UStack_188.m_Center.y + UStack_188.m_Extents.y) && ((float)auStack_2b0._0_4_ - uStack_2a8._4_4_ <= UStack_188.m_Center.x + UStack_188.m_Extents.x)) && (UStack_188.m_Center.y - UStack_188.m_Extents.y <= (float)auStack_2b0._4_4_ + (float)uStack_2a0)) {
											if ((UStack_188.m_Center.z - UStack_188.m_Extents.z <= (float)uStack_2a8 + uStack_2a0._4_4_) && ((float)uStack_2a8 - uStack_2a0._4_4_ <= UStack_188.m_Center.z + UStack_188.m_Extents.z)) {
												UnityEngine_Collider.set_enabled(pUVar31,false);
												pMVar52 = Method_System_Collections_Generic_List<Collider>_Add__;
												pSVar47 = pWStack_c8._lifted_5__27;
												pUVar34 = pSVar47._items;
												pSVar47._version = pSVar47._version + 1;
												uVar15 = pSVar47._size;
												if (uVar15 < (uint)pUVar34.Length) {
													pSVar47._size = uVar15 + 1;
													pUVar34[(int)uVar15] = pUVar31;
													func_0x026009b8(pUVar34.m_Items + (int)uVar15,pUVar31);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar47, pUVar31, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
												}
											}
										}
									}
								}
							}
							uVar15 = (uint)pSVar24.Length;
							uVar14 = uVar14 + 1;
						} while ((int)uVar14 < (int)uVar15);
					}
					pSVar21 = __this_04.r;
					pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
					auStack_2b0._0_4_ = pWStack_c8._lifted_5__27._size;
					pIVar41 = func_0x02600b74(int_TypeInfo,auStack_2b0);
					pSVar27 = System_String.Format("        D note: the test's spot in front of {0} is inside the v65 game-mode stand: its {1} colliders are off for this prop's checks only",pSVar27,pIVar41);
					System_Text_StringBuilder.AppendLine(pSVar21,pSVar27);
					__this_03 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
					UnityEngine_WaitForFixedUpdate.ctor(__this_03);
					pWStack_c8.__2__current = __this_03;
					func_0x026009b8(&pWStack_c8.__2__current,__this_03);
					iVar13 = 3;
				}
			}
			else {
				pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
				bVar8 = System_String.Contains(pSVar27,"CargoNet");
				if ((bVar8) || (pWStack_c8._wreath_5__24 != false)) goto code_r0x02ac7ed0;
				fVar83 = (pWStack_c8._bb_5__23).m_Center.x;
				fVar96 = (pWStack_c8._bb_5__23).m_Center.y;
				fVar95 = (pWStack_c8._bb_5__23).m_Center.z;
				fVar97 = (pWStack_c8._bb_5__23).m_Extents.y;
				pUVar31 = pWStack_c8._b_5__21;
				pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar101.z = fVar95 + (pUVar56.upVector).z * 0.5;
				UVar101.y = fVar96 + fVar97 + (pUVar56.upVector).y * 0.5;
				UVar101.x = fVar83 + (pUVar56.upVector).x * 0.5;
				UVar101 = UnityEngine_Collider.ClosestPoint(pUVar31,UVar101);
				fVar96 = UVar101.z;
				fVar95 = UVar101.y;
				fVar83 = UVar101.x;
				pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar84 = (pUVar56.upVector).x;
				fVar82 = (pUVar56.upVector).y;
				fVar97 = (pUVar56.upVector).z;
				iVar13 = pWStack_c8._mask_5__6;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar100.x = fVar83 + fVar84 * 0.05;
				UVar100.y = fVar95 + fVar82 * 0.05;
				UVar100.z = fVar96 + fVar97 * 0.05;
				bVar8 = UnityEngine_Physics.CheckSphere(UVar100,0.03,iVar13,1);
				if (bVar8) {
					fVar82 = (pWStack_c8._bb_5__23).m_Center.x;
					fVar97 = (pWStack_c8._bb_5__23).m_Center.y;
					fVar83 = (pWStack_c8._bb_5__23).m_Center.z;
					fVar95 = (pWStack_c8._bb_5__23).m_Extents.x;
					fVar99 = (pWStack_c8._bb_5__23).m_Extents.y;
					fVar96 = (pWStack_c8._bb_5__23).m_Extents.z;
					fVar84 = (pWStack_c8._dir_5__25).x;
					fVar87 = (pWStack_c8._dir_5__25).y;
					fVar98 = (pWStack_c8._dir_5__25).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar31 = pWStack_c8._b_5__21;
					fVar95 = fVar95 * ABS(fVar84);
					fVar94 = fVar99 * 0.0;
					fVar96 = fVar96 * ABS(fVar98);
					pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar95 = SQRT(fVar94 * fVar94 + fVar95 * fVar95 + fVar96 * fVar96) + -0.04;
					position_03.z = fVar83 + fVar98 * fVar95 + (pUVar56.upVector).z * 0.5;
					position_03.y = fVar97 + fVar99 + fVar87 * fVar95 + (pUVar56.upVector).y * 0.5;
					position_03.x = fVar82 + fVar84 * fVar95 + (pUVar56.upVector).x * 0.5;
					UVar101 = UnityEngine_Collider.ClosestPoint(pUVar31,position_03);
					fVar96 = UVar101.z;
					fVar95 = UVar101.y;
					fVar83 = UVar101.x;
				}
				pGVar54 = pWStack_c8._loco_5__3;
				pUVar32 = pWStack_c8._left_5__10;
				pUVar45 = pWStack_c8._right_5__11;
				contact.y = fVar95;
				contact.x = fVar83;
				contact.z = fVar96;
				pSVar42 = Wardraft_Dev_PlaneFixSelfTest.Drive(__this_04,pGVar54,pUVar32,pUVar45,contact, UnityEngine_Vector3.upVector,false,in_x5);
				pWStack_c8.__2__current = pSVar42;
				func_0x026009b8();
				iVar13 = 6;
			}
			goto code_r0x02accaf0;
		case 6:
			pWStack_c8.__1__state = -3;
			if (__this_04 == null) {
				ThrowNullReferenceException(uVar17,uVar51);
			}
			pWVar64 = __this_04.heardSet;
			bVar8 = false;
			if (pWVar64 != null) {
				if (pWStack_c8._lib_5__8 == null) {
					ThrowNullReferenceException(0,uVar51);
				}
				pWVar25 = Wardraft_Audio_SurfaceAudio.Find(pWStack_c8._lib_5__8,pWStack_c8._want_5__22);
				bVar8 = pWVar64 == pWVar25.tap;
			}
			bVar9 = false;
			if (__this_04.touched != false) {
				pUVar33 = __this_04.tapContact;
				pUVar69 = pWStack_c8._b_5__21;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Equality(pUVar33,pUVar69);
			}
			if ((bVar9 & bVar8) == 0) {
				bVar8 = false;
			}
			else {
				bVar8 = 0.08 <= __this_04.climbed;
			}
			pSVar24 = func_0x02600adc(object___TypeInfo,4);
			pSVar27 = UnityEngine_Object.get_name(pWStack_c8._b_5__21);
			if ((pSVar27 != null) && (lVar23 = func_0x02600b70(pSVar27,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[0] = pSVar27;
			func_0x026009b8(pSVar24.m_Items,pSVar27);
			pUVar33 = __this_04.tapContact;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = UnityEngine_Object.op_Inequality(pUVar33,null);
			pSVar27 = "D {0} top: contact {1}, tap {2}, the body climbed {3:F0} cm";
			pSVar26 = "none";
			if (bVar9) {
				pSVar26 = UnityEngine_Object.get_name(__this_04.tapContact);
			}
			if ((pSVar26 != null) && (lVar23 = func_0x02600b70(pSVar26,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[1] = pSVar26;
			pWVar36 = func_0x026009b8(pSVar24.m_Items + 1,pSVar26);
			pSVar26 = Wardraft_Dev_PlaneFixSelfTest.Name(pWVar36,__this_04.heardSet,pWStack_c8._lib_5__8,in_x3);
			if ((pSVar26 != null) && (lVar23 = func_0x02600b70(pSVar26,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[2] = pSVar26;
			func_0x026009b8(pSVar24.m_Items + 2,pSVar26);
			auStack_2b0._0_4_ = __this_04.climbed * 100.0;
			pIVar41 = func_0x02600b74(float_TypeInfo,auStack_2b0);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[3] = pIVar41;
			func_0x026009b8(pSVar24.m_Items + 3,pIVar41);
			pSVar27 = System_String.Format(pSVar27,pSVar24);
			pMVar52 = extraout_x1_08;
			if (__this_04.touched == false) {
		code_r0x02ac7ea4:
				pSVar26 = Wardraft_Dev_PlaneFixSelfTest.get_where(__this_04,pMVar52);
			}
			else {
				pUVar33 = __this_04.tapContact;
				pUVar69 = pWStack_c8._b_5__21;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Equality(pUVar33,pUVar69);
				pSVar26 = "";
				pMVar52 = extraout_x1_09;
				if (!bVar9) goto code_r0x02ac7ea4;
			}
			pSVar27 = System_String.Concat(pSVar27,pSVar26);
			Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,in_x3);
			goto code_r0x02ac7ed0;
		case 7:
			pWStack_c8._demo_5__9 = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8._demo_5__9,0);
			pWStack_c8._left_5__10 = 0x0;
			func_0x026009b8(&pWStack_c8._left_5__10,0);
			pWStack_c8._right_5__11 = 0x0;
			func_0x026009b8(&pWStack_c8._right_5__11,0);
			pWStack_c8._tracking_5__12 = 0x0;
			func_0x026009b8(&pWStack_c8._tracking_5__12,0);
			(pWStack_c8._oldHead_5__15).z = 0.0;
			*(undefined8 *)&(pWStack_c8._oldL_5__13).z = 0;
			(pWStack_c8._oldL_5__13).x = 0.0;
			(pWStack_c8._oldL_5__13).y = 0.0;
			(pWStack_c8._oldHead_5__15).x = 0.0;
			(pWStack_c8._oldHead_5__15).y = 0.0;
			(pWStack_c8._oldR_5__14).y = 0.0;
			(pWStack_c8._oldR_5__14).z = 0.0;
			(pWStack_c8._oldLr_5__17).z = 0.0;
			(pWStack_c8._oldLr_5__17).w = 0.0;
			(pWStack_c8._oldLr_5__17).x = 0.0;
			(pWStack_c8._oldLr_5__17).y = 0.0;
			(pWStack_c8._oldRr_5__18).z = 0.0;
			(pWStack_c8._oldRr_5__18).w = 0.0;
			(pWStack_c8._oldRr_5__18).x = 0.0;
			(pWStack_c8._oldRr_5__18).y = 0.0;
		code_r0x02ac53d4:
			pWStack_c8._lib_5__8 = 0x0;
			func_0x026009b8(&pWStack_c8._lib_5__8,0);
			pGVar54 = pWStack_c8._loco_5__3;
			fVar83 = pGVar54.minimumRaycastDistance;
			iVar13 = UnityEngine_LayerMask.get_value(&pGVar54.locomotionEnabledLayers);
			pSVar18 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.ctor(pSVar18, Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>__ctor__);
			lVar23 = func_0x02600adc(float___TypeInfo,2);
			iVar16 = (int)*(ulong *)(lVar23 + 0x18);
			*(undefined4 *)(lVar23 + 0x20) = 0xbf800000;
			*(undefined4 *)(lVar23 + 0x24) = 0x3f800000;
			if (0 < iVar16) {
				uVar74 = 0;
				uVar55 = *(ulong *)(lVar23 + 0x18) & 0xffffffff;
				do {
					fVar95 = *(float *)(lVar23 + 0x20 + uVar74 * 4);
					ppSVar57 = &"L";
					if (0.0 <= fVar95) {
						ppSVar57 = &"R";
					}
					pSVar27 = System_String.Concat("lantern ",*ppSVar57," (through it, across)");
					item3.x = fVar95 * 0.55;
					item2.x = fVar95 * 1.35;
					pIStack_258 = 0x0;
					auStack_260 = (undefined1  [8])0x0;
					pIStack_248 = 0x0;
					pSStack_250 = 0x0;
					item2.y = 2.5;
					item2.z = 9.45;
					item3.y = 2.5;
					item3.z = 9.45;
					System_ValueTuple<object,_Vector3,_Vector3>.ctor(auStack_260, pSVar27,item2,item3, Method_System_ValueTuple<string,_Vector3,_Vector3>__ctor__);
					pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>_Add__;
					pIStack_b8 = pIStack_258;
					auStack_c0 = auStack_260;
					pIStack_a8 = pIStack_248;
					pSStack_b0 = pSStack_250;
					pSVar24 = pSVar18._items;
					pSVar18._version = pSVar18._version + 1;
					uVar15 = pSVar18._size;
					if (uVar15 < (uint)pSVar24.Length) {
						pSVar18._size = uVar15 + 1;
						pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_258;
						pSVar24[(long)(int)uVar15 * 4] = auStack_260;
						pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_248;
						pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_250;
						func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
					}
					else {
						uStack_2a8 = pIStack_258;
						auStack_2b0 = auStack_260;
						pIStack_298 = pIStack_248;
						uStack_2a0 = pSStack_250;
						System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(pSVar18,auStack_2b0, *(MethodInfo_3496D6C **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
					}
					ppSVar57 = &"L";
					if (0.0 <= fVar95) {
						ppSVar57 = &"R";
					}
					pSVar27 = System_String.Concat("lantern ",*ppSVar57," (through it, along)");
					item2_00.x = fVar95 * 0.95;
					pIStack_258 = 0x0;
					auStack_260 = (undefined1  [8])0x0;
					pIStack_248 = 0x0;
					pSStack_250 = 0x0;
					item2_00.y = 2.47;
					item2_00.z = 8.9;
					item3_00.y = 2.47;
					item3_00.x = item2_00.x;
					item3_00.z = 9.8;
					System_ValueTuple<object,_Vector3,_Vector3>.ctor(auStack_260, pSVar27,item2_00,item3_00, Method_System_ValueTuple<string,_Vector3,_Vector3>__ctor__);
					pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>_Add__;
					pIStack_b8 = pIStack_258;
					auStack_c0 = auStack_260;
					pIStack_a8 = pIStack_248;
					pSStack_b0 = pSStack_250;
					pSVar24 = pSVar18._items;
					pSVar18._version = pSVar18._version + 1;
					uVar15 = pSVar18._size;
					if (uVar15 < (uint)pSVar24.Length) {
						pSVar18._size = uVar15 + 1;
						pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_258;
						pSVar24[(long)(int)uVar15 * 4] = auStack_260;
						pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_248;
						pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_250;
						func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
					}
					else {
						uStack_2a8 = pIStack_258;
						auStack_2b0 = auStack_260;
						pIStack_298 = pIStack_248;
						uStack_2a0 = pSStack_250;
						System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(pSVar18,auStack_2b0, *(MethodInfo_3496D6C **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70));
					}
					ppSVar57 = &"L";
					if (0.0 <= fVar95) {
						ppSVar57 = &"R";
					}
					in_x3 = 0x0;
					pSVar27 = System_String.Concat("fairy lights ",*ppSVar57," (along the beam, through the bulbs)");
					item2_01.x = fVar95 * 1.01;
					pIStack_258 = 0x0;
					auStack_260 = (undefined1  [8])0x0;
					pIStack_248 = 0x0;
					pSStack_250 = 0x0;
					item2_01.y = 2.72;
					item2_01.z = -3.6;
					item3_01.y = 2.72;
					item3_01.x = item2_01.x;
					item3_01.z = 9.6;
					in_x2 = Method_System_ValueTuple<string,_Vector3,_Vector3>__ctor__;
					System_ValueTuple<object,_Vector3,_Vector3>.ctor(auStack_260, pSVar27,item2_01,item3_01, Method_System_ValueTuple<string,_Vector3,_Vector3>__ctor__);
					pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>_Add__;
					pIStack_b8 = pIStack_258;
					auStack_c0 = auStack_260;
					pIStack_a8 = pIStack_248;
					pSStack_b0 = pSStack_250;
					pSVar24 = pSVar18._items;
					pSVar18._version = pSVar18._version + 1;
					uVar15 = pSVar18._size;
					if (uVar15 < (uint)pSVar24.Length) {
						pSVar18._size = uVar15 + 1;
						pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_258;
						pSVar24[(long)(int)uVar15 * 4] = auStack_260;
						pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_248;
						pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_250;
						func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
					}
					else {
						in_x2 = *(System_String_c **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70);
						uStack_2a8 = pIStack_258;
						auStack_2b0 = auStack_260;
						pIStack_298 = pIStack_248;
						uStack_2a0 = pSStack_250;
						System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(pSVar18,auStack_2b0, in_x2);
					}
					uVar55 = (ulong)*(uint *)(lVar23 + 0x18);
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)*(uint *)(lVar23 + 0x18));
			}
			lVar23 = func_0x02600adc(System_ValueTuple<float,_float,_float>___TypeInfo,5);
			uStack_2a8 = ((ulong)uStack_2a8 & 0xffffffff00000000);
			auStack_2b0 = (undefined1  [8])0x0;
			System_ValueTuple<float,_float,_float>.ctor(auStack_2b0,-2.08,-3.6,-2.4, Method_System_ValueTuple<float,_float,_float>__ctor__);
			*(undefined1 (*) [8])(lVar23 + 0x20) = auStack_2b0;
			*(float *)(lVar23 + 0x28) = (float)uStack_2a8;
			pIStack_b8 = ((ulong)pIStack_b8 & 0xffffffff00000000);
			auStack_c0 = (undefined1  [8])0x0;
			System_ValueTuple<float,_float,_float>.ctor(auStack_c0,-2.08,0.4,1.6, Method_System_ValueTuple<float,_float,_float>__ctor__);
			*(undefined1 (*) [8])(lVar23 + 0x2c) = auStack_c0;
			*(float *)(lVar23 + 0x34) = pIStack_b8._0_4_;
			pIStack_258 = ((ulong)pIStack_258 & 0xffffffff00000000);
			auStack_260 = (undefined1  [8])0x0;
			System_ValueTuple<float,_float,_float>.ctor(auStack_260,-2.08,4.4,5.6, Method_System_ValueTuple<float,_float,_float>__ctor__);
			*(undefined1 (*) [8])(lVar23 + 0x38) = auStack_260;
			*(float *)(lVar23 + 0x40) = pIStack_258._0_4_;
			pIStack_278 = ((ulong)pIStack_278 & 0xffffffff00000000);
			auStack_280 = (undefined1  [8])0x0;
			System_ValueTuple<float,_float,_float>.ctor(auStack_280,2.08,-3.6,-2.4, Method_System_ValueTuple<float,_float,_float>__ctor__);
			*(undefined1 (*) [8])(lVar23 + 0x44) = auStack_280;
			*(float *)(lVar23 + 0x4c) = pIStack_278._0_4_;
			SStack_2f0.Item3 = 0.0;
			SStack_2f0.Item1 = 0.0;
			SStack_2f0.Item2 = 0.0;
			System_ValueTuple<float,_float,_float>.ctor(&SStack_2f0,2.08,6.4,7.6, Method_System_ValueTuple<float,_float,_float>__ctor__);
			uVar15 = (uint)*(ulong *)(lVar23 + 0x18);
			*(undefined8 *)(lVar23 + 0x50) = SStack_2f0._0_8_;
			*(float *)(lVar23 + 0x58) = SStack_2f0.Item3;
			if ((int)uVar15 < 1) {
				pSVar27 = in_x3;
			}
			else {
				uVar74 = 0;
				uVar55 = *(ulong *)(lVar23 + 0x18) & 0xffffffff;
				pfVar75 = (float *)(lVar23 + 0x28);
				do {
					fVar95 = pfVar75[-2];
					fVar97 = pfVar75[-1];
					fVar96 = *pfVar75;
					auStack_280._0_4_ = fVar95;
					pIVar41 = func_0x02600b74(float_TypeInfo,auStack_280);
					SStack_2f0.Item1 = fVar97;
					pIVar19 = func_0x02600b74(float_TypeInfo,&SStack_2f0);
					fStack_2f4 = fVar96;
					pSVar27 = func_0x02600b74(float_TypeInfo,&fStack_2f4);
					pSVar26 = System_String.Format("garland x {0:F2} z {1:F1}..{2:F1}",pIVar41,pIVar19,pSVar27);
					pIStack_258 = 0x0;
					auStack_260 = (undefined1  [8])0x0;
					pIStack_248 = 0x0;
					pSStack_250 = 0x0;
					item2_02.y = 1.86;
					item2_02.x = fVar95;
					item2_02.z = fVar97;
					item3_02.y = 1.86;
					item3_02.x = fVar95;
					item3_02.z = fVar96;
					in_x2 = Method_System_ValueTuple<string,_Vector3,_Vector3>__ctor__;
					System_ValueTuple<object,_Vector3,_Vector3>.ctor(auStack_260, pSVar26,item2_02,item3_02, Method_System_ValueTuple<string,_Vector3,_Vector3>__ctor__);
					pMVar52 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>_Add__;
					pIStack_b8 = pIStack_258;
					auStack_c0 = auStack_260;
					pIStack_a8 = pIStack_248;
					pSStack_b0 = pSStack_250;
					pSVar24 = pSVar18._items;
					pSVar18._version = pSVar18._version + 1;
					uVar15 = pSVar18._size;
					if (uVar15 < (uint)pSVar24.Length) {
						pSVar18._size = uVar15 + 1;
						pSVar24[(long)(int)uVar15 * 4 + 1] = pIStack_258;
						pSVar24[(long)(int)uVar15 * 4] = auStack_260;
						pSVar24[(long)(int)uVar15 * 4 + 3] = pIStack_248;
						pSVar24[(long)(int)uVar15 * 4 + 2] = pSStack_250;
						func_0x026009b8(pSVar24.m_Items + (long)(int)uVar15 * 4,0);
					}
					else {
						in_x2 = *(System_String_c **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70);
						uStack_2a8 = pIStack_258;
						auStack_2b0 = auStack_260;
						pIStack_298 = pIStack_248;
						uStack_2a0 = pSStack_250;
						System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.AddWithResize(pSVar18,auStack_2b0, in_x2);
					}
					uVar55 = (ulong)*(uint *)(lVar23 + 0x18);
					uVar74 = uVar74 + 1;
					pfVar75 = pfVar75 + 3;
				} while ((long)uVar74 < (long)(int)*(uint *)(lVar23 + 0x18));
			}
			System_Collections_Generic_List<ValueTuple<object,_Vector3,_Vector3>>.GetEnumerator(auStack_2b0,pSVar18,  Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_Vector3>>_GetEnumerator__);
			pIStack_1c8 = uStack_2a8;
			auStack_1d0 = auStack_2b0;
			fStack_1b8 = SUB84(pIStack_298,0);
			fStack_1b4 = (float)((ulong)pIStack_298 >> 0x20);
			pSStack_1c0 = uStack_2a0;
			pWStack_3f8 = 0x0;
			pSStack_3f0 = 0x0;
			bVar5 = 0;
			pIStack_3e0 = 0x0;
			pSStack_3d8 = 0x0;
			pSStack_3e8 = 0x0;
			pWStack_3a0 = 0x0;
			pSStack_398 = 0x0;
			bVar6 = 0;
			pIStack_3b8 = 0x0;
			pSStack_3b0 = 0x0;
			pSStack_3c8 = 0x0;
			pSStack_3c0 = 0x0;
			pIStack_410 = 0x0;
			pSStack_408 = 0x0;
			pSStack_418 = 0x0;
			pWStack_378 = 0x0;
			pWStack_370 = 0x0;
			pIStack_390 = 0x0;
			pSStack_388 = 0x0;
			pWStack_310 = 0x0;
			bVar10 = 0;
			pSStack_338 = 0x0;
			pSStack_330 = 0x0;
			pIStack_328 = 0x0;
			pWStack_368 = 0x0;
			uStack_1a8 = uStack_288;
			fStack_1b0 = (float)uStack_290;
			fStack_1ac = (float)((ulong)uStack_290 >> 0x20);
			pWStack_348 = 0x0;
			bVar81 = 0;
			bVar73 = 0;
			while (bVar8 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_Vector3>>.MoveNext(auStack_1d0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Vector3,_Vector3>>_MoveNext__), fVar82 = fStack_1ac, fVar97 = fStack_1b0, fVar96 = fStack_1b4, fVar95 = fStack_1b8, pSVar4 = pSStack_1c0, in_x3 = pSVar27, bVar8) {
				position_00.y = fStack_1b4;
				position_00.x = fStack_1b8;
				position_00.z = fStack_1b0;
				position.y = fStack_1b4;
				position.x = fStack_1b8;
				position.z = fStack_1b0;
				fVar84 = (float)uStack_1a8;
				fVar87 = uStack_1a8._4_4_;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar82 = fVar82 - fVar95;
				fVar84 = fVar84 - fVar96;
				fVar87 = fVar87 - fVar97;
				fVar98 = SQRT(fVar87 * fVar87 + fVar82 * fVar82 + fVar84 * fVar84);
				if (fVar98 <= 1e-05) {
					pUVar56 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar82 = (pUVar56.zeroVector).x;
					fVar84 = (pUVar56.zeroVector).y;
					fVar87 = (pUVar56.zeroVector).z;
				}
				else {
					fVar82 = fVar82 / fVar98;
					fVar84 = fVar84 / fVar98;
					fVar87 = fVar87 / fVar98;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				lVar23 = FUN_054ab528(fVar95,fVar96,fVar97,fVar83,fVar82,fVar84,fVar87,fVar98,iVar13,1,0);
				in_x2 = 0x0;
				bVar8 = UnityEngine_Physics.CheckSphere(position,fVar83,iVar13,1);
				pSVar29 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar29, Method_System_Collections_Generic_List<string>__ctor__);
				pSVar30 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar30, Method_System_Collections_Generic_List<string>__ctor__);
				if (0 < (int)*(ulong *)(lVar23 + 0x18)) {
					uVar74 = 0;
					uVar55 = *(ulong *)(lVar23 + 0x18) & 0xffffffff;
					puVar76 = (undefined8 *)(lVar23 + 0x20);
					do {
						UStack_200.m_Collider = *(int *)(puVar76 + 5);
						UStack_200._8_8_ = puVar76[1];
						UStack_200.m_Point._0_8_ = *puVar76;
						UStack_200.m_Normal._4_8_ = puVar76[2];
						UStack_200.m_UV.x = (float)puVar76[4];
						UStack_200.m_UV.y = (float)((ulong)puVar76[4] >> 0x20);
						UStack_200.m_FaceID = (uint)puVar76[3];
						UStack_200.m_Distance = (float)((ulong)puVar76[3] >> 0x20);
						pUVar31 = UnityEngine_RaycastHit.get_collider(&UStack_200);
						pUVar32 = UnityEngine_Component.get_transform(pUVar31);
						pMVar52 = extraout_x1_04;
						if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar52 = extraout_x1_05;
						}
						bVar9 = Wardraft_Dev_PlaneFixSelfTest.IsRevamp(pUVar32,pMVar52);
						iVar16 = 0xbf;
						if (!bVar9) {
							iVar16 = 0;
						}
						__this_06 = pSVar29;
						if ((iVar16 != 0) && (__this_06 = pSVar30, iVar16 != 0xbf)) goto code_r0x02ac7680;
						pUVar33 =  UnityEngine_RaycastHit.get_collider(&UStack_200);
						pSVar27 = UnityEngine_Object.get_name(pUVar33);
						pMVar52 = Method_System_Collections_Generic_List<string>_Add__;
						pSVar24 = __this_06._items;
						__this_06._version = __this_06._version + 1;
						uVar15 = __this_06._size;
						if (uVar15 < (uint)pSVar24.Length) {
							__this_06._size = uVar15 + 1;
							pSVar24[(int)uVar15] = pSVar27;
							func_0x026009b8();
						}
						else {
							in_x2 = *(System_String_c **)(*(long *)(*(long *)(pMVar52 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(__this_06,pSVar27,in_x2);
						}
						uVar55 = (ulong)*(uint *)(lVar23 + 0x18);
						uVar74 = uVar74 + 1;
						puVar76 = (undefined8 *)((long)puVar76 + 0x2c);
					} while ((long)uVar74 < (long)(int)*(uint *)(lVar23 + 0x18));
				}
				iVar16 = 0;
				if (!bVar8) {
					iVar16 = 0xc1;
				}
				if (iVar16 != 0xc1) {
					if (iVar16 != 0) goto code_r0x02ac7680;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_x2 = 0x0;
					pUVar34 = UnityEngine_Physics.OverlapSphere(position_00,fVar83,iVar13,1);
					uVar15 = (uint)pUVar34.Length;
					if ((int)uVar15 < 1) {
						bVar8 = false;
					}
					else {
						bVar8 = false;
						uVar14 = 0;
						do {
							pUVar32 = UnityEngine_Component.get_transform(pUVar34[(int)uVar14]);
							pMVar52 = extraout_x1_06;
							if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar52 = extraout_x1_07;
							}
							bVar9 = Wardraft_Dev_PlaneFixSelfTest.IsRevamp(pUVar32,pMVar52);
							iVar16 = 0xc4;
							if (!bVar9) {
								iVar16 = 0;
							}
							if (iVar16 == 0) {
								bVar8 = true;
							}
							else if (iVar16 != 0xc4) goto code_r0x02ac7680;
							uVar15 = (uint)pUVar34.Length;
							uVar14 = uVar14 + 1;
						} while ((int)uVar14 < (int)uVar15);
					}
				}
				iVar16 = 0;
				if (pSVar30._size < 1) {
					iVar16 = 0xc5;
				}
				if (iVar16 == 0) {
					pSVar21 = __this_04.r;
					values = func_0x02600adc(string___TypeInfo,5);
					values[0] = "        E note: the ";
					func_0x026009b8();
					values[1] = pSVar4;
					func_0x026009b8();
					values[2] = " path also meets the v65 revamp's solid ";
					func_0x026009b8();
					pSVar27 = System_String.Join(", ", pSVar30);
					values[3] = pSVar27;
					func_0x026009b8();
					values[4] = " (a real object, not décor)";
					func_0x026009b8();
					pSVar27 = System_String.Concat(values);
					in_x2 = 0x0;
					System_Text_StringBuilder.AppendLine(pSVar21,pSVar27);
				}
				else if (iVar16 != 0xc5) goto code_r0x02ac7680;
				iVar16 = 0;
				pWVar36 = __this_04;
				if (pSVar29._size != 0) {
					iVar16 = 0xc6;
					pWStack_370 = __this_04;
					pWVar36 = pWStack_368;
				}
				if (iVar16 == 0) {
					bVar72 = ~bVar8 & 1;
					pWVar77 = pWVar36;
				}
				else {
					bVar72 = 0;
					pWVar77 = pWStack_370;
					if (iVar16 != 0xc6) goto code_r0x02ac7680;
				}
				auStack_2b0._0_4_ = fVar83 * 100.0;
				pIVar19 = func_0x02600b74(float_TypeInfo,auStack_2b0);
				iVar16 = 0;
				pIVar41 = pIStack_328;
				pWVar2 = pWStack_310;
				pSVar26 = "E hand sphere (r {0:F1} cm) through the {1}: touches {2}";
				bVar3 = bVar10;
				if (pSVar29._size != 0) {
					iVar16 = 200;
					pSStack_330 = pSVar4;
					pIVar41 = pIVar19;
					pSStack_338 = "E hand sphere (r {0:F1} cm) through the {1}: touches {2}";
					pWVar2 = pWVar77;
					pSVar4 = pSStack_398;
					pIVar19 = pIStack_390;
					pSVar26 = pSStack_388;
					pWVar77 = pWStack_378;
					bVar3 = bVar72;
					bVar72 = bVar73;
				}
				if (iVar16 == 0) {
					iVar16 = 0;
					in_x2 = pSVar4;
					pIStack_328 = pIVar19;
					pSVar22 = pSVar26;
					pSVar70 = pSStack_418;
					pIVar20 = pIStack_410;
					pSVar79 = pSStack_408;
					pWStack_310 = pWVar77;
					__this_05 = pWStack_348;
					bVar10 = bVar72;
					bVar73 = bVar81;
					if (bVar8 == false) {
						iVar16 = 0xc9;
						in_x2 = pSStack_330;
						pIStack_328 = pIVar41;
						pSVar22 = pSStack_338;
						pSVar70 = pSVar4;
						pIVar20 = pIVar19;
						pSVar79 = pSVar26;
						pWStack_310 = pWVar2;
						__this_05 = pWVar77;
						bVar10 = bVar3;
						bVar73 = bVar72;
					}
					pSVar27 = "nothing";
					pWStack_348 = __this_05;
					pSStack_418 = pSVar70;
					pIStack_410 = pIVar20;
					pSStack_408 = pSVar79;
					pSStack_338 = pSVar22;
					pSStack_330 = in_x2;
					bVar81 = bVar73;
					if (iVar16 != 0xc9) {
						bVar3 = bVar10;
						if (iVar16 == 0) goto code_r0x02ac7530;
						goto code_r0x02ac7680;
					}
				}
				else {
					in_x2 = pSStack_330;
					pIStack_328 = pIVar41;
					pWStack_310 = pWVar2;
					if (iVar16 != 200) goto code_r0x02ac7680;
		code_r0x02ac7530:
					in_x2 = 0x0;
					pSVar27 = System_String.Join(", ", pSVar29);
					pWVar2 = pWStack_310;
					if (bVar8 == false) {
						pWVar2 = pWStack_3a0;
					}
					iVar16 = 0xca;
					pSVar22 = pSVar27;
					pSVar70 = pSStack_330;
					pIVar41 = pIStack_328;
					pSVar79 = pSStack_338;
					bVar10 = bVar3;
					if (bVar8 == false) {
						iVar16 = 0;
						pSVar22 = pSStack_3c8;
						pSStack_3f0 = pSVar27;
						pSVar70 = pSStack_3c0;
						pSStack_3e8 = pSStack_330;
						pIStack_3e0 = pIStack_328;
						pSStack_3d8 = pSStack_338;
						pIVar41 = pIStack_3b8;
						pSVar79 = pSStack_3b0;
						pWStack_3f8 = pWStack_310;
						bVar10 = bVar6;
						bVar5 = bVar3;
					}
					pSStack_3b0 = pSVar79;
					pIStack_3b8 = pIVar41;
					pSStack_3c0 = pSVar70;
					ppSVar57 = &"";
					pSVar27 = pSStack_3f0;
					pSVar70 = pSStack_3e8;
					__this_05 = pWStack_3f8;
					pSVar79 = pSStack_3d8;
					pIVar20 = pIStack_3e0;
					bVar73 = bVar5;
					if (iVar16 != 0) {
						if (iVar16 != 0xca) goto code_r0x02ac7680;
						ppSVar57 = &" (start)";
						pSVar27 = pSVar22;
						pSVar70 = pSStack_3c0;
						__this_05 = pWVar2;
						pSVar79 = pSStack_3b0;
						pIVar20 = pIStack_3b8;
						bVar73 = bVar10;
					}
					pSVar27 = System_String.Concat(pSVar27,*ppSVar57);
					pSStack_3c8 = pSVar22;
					pWStack_3a0 = pWVar2;
					bVar6 = bVar10;
					bVar10 = bVar3;
				}
				in_x2 =  System_String.Format(pSVar79,pIVar20,pSVar70,pSVar27);
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_05,bVar73 != 0,in_x2,pSVar27);
				pSStack_398 = pSVar4;
				pIStack_390 = pIVar19;
				pSStack_388 = pSVar26;
				pWStack_378 = pWVar77;
				pWStack_368 = pWVar36;
				bVar73 = bVar72;
			}
			iVar16 = 0xcd;
		code_r0x02ac7680:
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_Vector3>>.Dispose(auStack_1d0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Vector3,_Vector3>>_Dispose__);
			if ((iVar16 != 0xcd) && (iVar16 != 0)) goto LAB_02acb0d0;
			lVar23 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
			uVar15 = (uint)*(ulong *)(lVar23 + 0x18);
			*(undefined4 *)(lVar23 + 0x28) = 0xbf800000;
			*(undefined8 *)(lVar23 + 0x20) = 0x4009999abfe66666;
			*(undefined4 *)(lVar23 + 0x34) = 0xbf800000;
			*(undefined8 *)(lVar23 + 0x2c) = 0x4009999a3fe66666;
			*(undefined8 *)(lVar23 + 0x38) = 0x4009999abfe66666;
			*(undefined4 *)(lVar23 + 0x40) = 0x40400000;
			*(undefined8 *)(lVar23 + 0x44) = 0x4009999abfe66666;
			*(undefined4 *)(lVar23 + 0x4c) = 0x40e00000;
			*(undefined8 *)(lVar23 + 0x50) = 0x4009999a3fe66666;
			*(undefined4 *)(lVar23 + 0x58) = 0x40e00000;
			*(undefined8 *)(lVar23 + 0x5c) = 0x40200000bf733333;
			*(undefined4 *)(lVar23 + 100) = 0x41173333;
			*(undefined4 *)(lVar23 + 0x70) = 0x41173333;
			*(undefined8 *)(lVar23 + 0x68) = 0x402000003f733333;
			*(undefined4 *)(lVar23 + 0x7c) = 0x41300000;
			*(undefined8 *)(lVar23 + 0x74) = 0x3ff70a3d3f0ccccd;
			if (0 < (int)uVar15) {
				uVar74 = 0;
				uVar55 = *(ulong *)(lVar23 + 0x18) & 0xffffffff;
				do {
					lVar58 = lVar23 + uVar74 * 0xc;
					pUVar1 = (lVar58 + 0x20);
					fVar83 = pUVar1.x;
					fVar95 = *(float *)(lVar58 + 0x24);
					pSVar4 = *(System_String_c **)pUVar1;
					fVar96 = *(float *)(lVar58 + 0x28);
					UVar101 = *pUVar1;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_2b0, pWStack_c8._all_5__7,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
					pIStack_d8 = uStack_2a8;
					auStack_e0 = auStack_2b0;
					pSStack_d0 = uStack_2a0;
					bVar8 = true;
					while (bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__), bVar9) {
						UVar100 = UnityEngine_Collider.ClosestPoint(pSStack_d0,UVar101);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar97 = UVar100.x - fVar83;
						fVar82 = UVar100.y - fVar95;
						fVar84 = UVar100.z - fVar96;
						iVar13 = 0;
						if (0.25 <= SQRT(fVar84 * fVar84 + fVar97 * fVar97 + fVar82 * fVar82)) {
							iVar13 = 0xd0;
						}
						if (iVar13 != 0xd0) {
							if (iVar13 != 0) goto code_r0x02ac78a4;
							bVar8 = false;
						}
					}
					iVar13 = 0xd2;
		code_r0x02ac78a4:
					System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
					if ((iVar13 != 0xd2) && (iVar13 != 0)) goto LAB_02acb0d0;
					uStack_2a8 = CONCAT44(uStack_2a8._4_4_,fVar96);
					auStack_2b0 = (undefined1  [8])pSVar4;
					pIVar41 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_2b0);
					in_x2 =  System_String.Format("E no décor collider within 25 cm of the hanging lamp / lantern at {0:F2}",pIVar41);
					Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,in_x2,in_x3);
					uVar55 = (ulong)*(uint *)(lVar23 + 0x18);
					uVar74 = uVar74 + 1;
				} while ((long)uVar74 < (long)(int)*(uint *)(lVar23 + 0x18));
			}
			pWVar67 = Wardraft_Audio_LobbyMusicSettings.Get();
			pWStack_c8._settings_5__28 = pWVar67;
			func_0x026009b8(&pWStack_c8._settings_5__28);
			fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
			pWStack_c8._oldYaw_5__16 = fVar83;
			goto code_r0x02ac7990;
		case 8:
			pWStack_c8.__1__state = -1;
		code_r0x02ac7990:
			fVar83 = Wardraft_Audio_LobbyMusic.get_Gain();
			if ((0.999 <= fVar83) || (fVar83 = UnityEngine_Time.get_realtimeSinceStartup(), 8.0 <= fVar83 - pWStack_c8._oldYaw_5__16)) {
				pWVar67 = pWStack_c8._settings_5__28;
				if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo);
				}
				iVar13 = Wardraft_Dev_PlaneFixSelfTest.MusicCount(pWVar67,&pSStack_208,in_x2);
				if (iVar13 == 1) {
					bVar8 = Wardraft_Audio_LobbyMusic.get_Playing();
				}
				else {
					bVar8 = false;
				}
				pSVar27 = System_String.Concat("F idle in the plane: ",pSStack_208);
				Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,in_x3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar66 =  UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<BundleStation>__);
				pWStack_c8._stations_5__29 = pWVar66;
				func_0x026009b8(&pWStack_c8._stations_5__29);
				pWStack_c8.__7__wrap31 = pWStack_c8._stations_5__29;
				func_0x026009b8(&pWStack_c8.__7__wrap31);
				uVar15 = 0;
				pWStack_c8.__7__wrap32 = 0;
				while( true ) {
					pWVar66 = pWStack_c8.__7__wrap31;
					uVar14 = (uint)pWVar66.Length;
					if ((int)uVar14 <= (int)uVar15) break;
					pWStack_c8._st_5__34 = pWVar66[(int)uVar15];
					func_0x026009b8(&pWStack_c8._st_5__34);
					pWVar40 = pWStack_c8._st_5__34._monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Equality(pWVar40,null);
					if (!bVar8) {
						pWVar40 = pWStack_c8._st_5__34._monitor;
						Wardraft_CargoPlane_Shop_BundleMonitor.SetOn(pWVar40,true);
						fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
						pWStack_c8._oldYaw_5__16 = fVar83;
						pWStack_c8._worst_5__35 = 0;
						pWStack_c8._wd_5__36 = "";
						func_0x026009b8(&pWStack_c8._wd_5__36);
		code_r0x02accbec:
						fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
						if (fVar83 - pWStack_c8._oldYaw_5__16 < 4.0) {
							pWStack_c8.__2__current = 0x0;
							func_0x026009b8(&pWStack_c8.__2__current,0);
							iVar13 = 9;
							goto code_r0x02accaf0;
						}
						if (pWStack_c8._worst_5__35 == 0) {
							pWVar40 = pWStack_c8._st_5__34._monitor;
							bVar8 = Wardraft_CargoPlane_Shop_BundleMonitor.get_ClipsSilent(pWVar40);
						}
						else {
							bVar8 = false;
						}
						pSVar24 = func_0x02600adc(object___TypeInfo,4);
						x = pWStack_c8._st_5__34.bundle;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = UnityEngine_Object.op_Inequality(x,null);
						pSVar27 = "F monitor '{0}' on ({1}): one music source the whole 4 s {2}, clips silent {3}";
						pWVar35 = pWStack_c8._st_5__34;
						if (bVar9) {
							pSVar26 = pWVar35.bundle.title;
						}
						else {
							pSVar26 = UnityEngine_Object.get_name(pWVar35);
						}
						pSVar24[0] = pSVar26;
						func_0x026009b8(pSVar24.m_Items,pSVar26);
						pWVar40 = pWStack_c8._st_5__34._monitor;
						ppSVar57 = &"no clips";
						if (pWVar40.playing != false) {
							ppSVar57 = &"clips playing";
						}
						pSVar26 = *ppSVar57;
						pSVar24[1] = pSVar26;
						func_0x026009b8(pSVar24.m_Items + 1,pSVar26);
						pSVar26 = "yes";
						if (pWStack_c8._worst_5__35 != 0) {
							pSVar26 = System_String.Concat("NO: ",pWStack_c8._wd_5__36);
						}
						pSVar24[2] = pSVar26;
						func_0x026009b8(pSVar24.m_Items + 2,pSVar26);
						pWVar40 = pWStack_c8._st_5__34._monitor;
						bVar9 = Wardraft_CargoPlane_Shop_BundleMonitor.get_ClipsSilent(pWVar40);
						auStack_2b0[0] = bVar9;
						pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_2b0);
						pSVar24[3] = pIVar41;
						func_0x026009b8(pSVar24.m_Items + 3,pIVar41);
						pSVar27 = System_String.Format(pSVar27,pSVar24);
						Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,in_x3);
						pWVar40 = pWStack_c8._st_5__34._monitor;
						Wardraft_CargoPlane_Shop_BundleMonitor.SetOn(pWVar40,false);
						pWStack_c8._wd_5__36 = 0x0;
						func_0x026009b8(&pWStack_c8._wd_5__36,0);
						pWStack_c8._st_5__34 = 0x0;
						func_0x026009b8(&pWStack_c8._st_5__34,0);
					}
					uVar15 = pWStack_c8.__7__wrap32 + 1;
					pWStack_c8.__7__wrap32 = uVar15;
				}
				pWStack_c8.__7__wrap31 = 0x0;
				func_0x026009b8(&pWStack_c8.__7__wrap31,0);
				auStack_2b0 = (undefined1  [8])((ulong)auStack_2b0 & 0xffffffffffff0000);
				System_Nullable<bool>.ctor(auStack_2b0,true, Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auVar85 = auStack_2b0;
				pWVar61 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo.static_fields;
				(pWVar61.ForceNear).hasValue = (bool)auStack_2b0[0];
				(pWVar61.ForceNear).value = (bool)auStack_2b0[1];
				auStack_2b0 = auVar85;
				fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
				pWStack_c8._oldYaw_5__16 = fVar83;
				pWStack_c8._worstAll_5__30 = 0;
				pWStack_c8._wdAll_5__31 = "";
				func_0x026009b8(&pWStack_c8._wdAll_5__31);
		code_r0x02accf58:
				fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
				if (4.0 <= fVar83 - pWStack_c8._oldYaw_5__16) {
					pWVar66 = pWStack_c8._stations_5__29;
					uVar15 = (uint)pWVar66.Length;
					if ((int)uVar15 < 1) {
						bVar8 = true;
					}
					else {
						uVar14 = 0;
						bVar8 = true;
						do {
							pWVar35 = pWVar66[(int)uVar14];
							pWVar40 = pWVar35._monitor;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar9 = UnityEngine_Object.op_Inequality(pWVar40,null);
							if (bVar9) {
								bVar9 = Wardraft_CargoPlane_Shop_BundleMonitor.get_ClipsSilent(pWVar35._monitor);
								bVar8 = (bool)(bVar8 & bVar9);
							}
							uVar15 = (uint)pWVar66.Length;
							uVar14 = uVar14 + 1;
						} while ((int)uVar14 < (int)uVar15);
					}
					pSVar27 = "F every station forced on at once: one music source {0}, every clip player silent {1}";
					pSVar26 = "yes";
					bVar9 = bVar8;
					if (pWStack_c8._worstAll_5__30 != 0) {
						pSVar26 = System_String.Concat("NO: ",pWStack_c8._wdAll_5__31);
						bVar9 = false;
					}
					auStack_2b0[0] = bVar8;
					pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_2b0);
					pMVar52 = 0x0;
					pSVar27 = System_String.Format(pSVar27,pSVar26,pIVar41);
					Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar9,pSVar27,pMVar52);
					if ((Wardraft_CargoPlane_Shop_BundleStation_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar61 = Wardraft_CargoPlane_Shop_BundleStation_TypeInfo.static_fields;
					(pWVar61.ForceNear).hasValue = false;
					(pWVar61.ForceNear).value = false;
					pIVar41 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar41,1.5);
					pWStack_c8.__2__current = pIVar41;
					func_0x026009b8(&pWStack_c8.__2__current,pIVar41);
					iVar13 = 0xb;
				}
				else {
					pWStack_c8.__2__current = 0x0;
					func_0x026009b8(&pWStack_c8.__2__current,0);
					iVar13 = 10;
				}
			}
			else {
				pWStack_c8.__2__current = 0x0;
				func_0x026009b8(&pWStack_c8.__2__current,0);
				iVar13 = 8;
			}
			goto code_r0x02accaf0;
		case 9:
			pWStack_c8.__1__state = -1;
			pWVar67 = pWStack_c8._settings_5__28;
			if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar13 = Wardraft_Dev_PlaneFixSelfTest.MusicCount(pWVar67,&pSStack_210,in_x2);
			if (iVar13 == 1) goto code_r0x02accbec;
			pWStack_c8._worst_5__35 = iVar13;
			pWStack_c8._wd_5__36 = pSStack_210;
			func_0x026009b8(&pWStack_c8._wd_5__36);
			goto code_r0x02accbec;
		case 10:
			pWStack_c8.__1__state = -1;
			pWVar67 = pWStack_c8._settings_5__28;
			if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar13 = Wardraft_Dev_PlaneFixSelfTest.MusicCount(pWVar67,&pSStack_218,in_x2);
			if (iVar13 != 1) {
				pWStack_c8._worstAll_5__30 = iVar13;
				pWStack_c8._wdAll_5__31 = pSStack_218;
				func_0x026009b8(&pWStack_c8._wdAll_5__31);
			}
			goto code_r0x02accf58;
		case 0xb:
			pWStack_c8.__1__state = -1;
			if (__this_04 == null) {
				ThrowNullReferenceException(uVar17,uVar51);
			}
			if (__this_04.skipTrip == false) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Travel(4);
				fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
				pWStack_c8._oldYaw_5__16 = fVar83;
				goto code_r0x02ac4fc4;
			}
			goto code_r0x02ac8540;
		case 0xc:
			pWStack_c8.__1__state = -1;
		code_r0x02ac4fc4:
			fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
			if (60.0 <= fVar83 - pWStack_c8._oldYaw_5__16) {
		code_r0x02ac6460:
				pIVar41 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar41,2.0);
				pWStack_c8.__2__current = pIVar41;
				func_0x026009b8(&pWStack_c8.__2__current,pIVar41);
				iVar13 = 0xd;
			}
			else {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (!bVar8) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (!bVar8) {
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = Wardraft_Loading_LoadingScreen.get_Active();
						if (!bVar8) goto code_r0x02ac6460;
					}
				}
				pWStack_c8.__2__current = 0x0;
				func_0x026009b8(&pWStack_c8.__2__current,0);
				iVar13 = 0xc;
			}
			goto code_r0x02accaf0;
		case 0xd:
			pWStack_c8.__1__state = -1;
			pWVar67 = pWStack_c8._settings_5__28;
			if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar13 = Wardraft_Dev_PlaneFixSelfTest.MusicCount(pWVar67,&pSStack_220,in_x2);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = Wardraft_CargoPlane_Destinations.get_InPlane();
			pSVar24 = func_0x02600adc(object___TypeInfo,4);
			bVar9 = Wardraft_CargoPlane_Destinations.get_InPlane();
			auStack_260 = (undefined1  [8])(CONCAT71(auStack_260._1_7_,~bVar9) & 0xffffffffffffff01);
			pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_260);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[0] = pIVar41;
			func_0x026009b8(pSVar24.m_Items,pIVar41);
			auStack_2b0._0_4_ = Wardraft_CargoPlane_Destinations.get_Current();
			pIVar41 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,auStack_2b0);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[1] = pIVar41;
			func_0x026009b8(pSVar24.m_Items + 1,pIVar41);
			auStack_c0._0_4_ = iVar13;
			pIVar41 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if ((pIVar41 != null) && (lVar23 = func_0x02600b70(pIVar41,(((pSVar24.obj).klass)._1).element_class), lVar23 == 0))
			{
				uVar51 = func_0x02600cac();
				FUN_02600b5c(uVar51,0);
			}
			pSVar24[2] = pIVar41;
			func_0x026009b8(pSVar24.m_Items + 2,pIVar41);
			pSVar27 = pSStack_220;
			pSVar24[3] = pSVar27;
			func_0x026009b8(pSVar24.m_Items + 3,pSVar27);
			in_x2 =  System_String.Format("F trip to a match: arrived {0} ({1}); music sources there {2} ({3})",pSVar24);
			Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,(bool)(~bVar8 & 1),in_x2,in_x3);
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.TravelBackToPlane();
			fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
			pWStack_c8._oldYaw_5__16 = fVar83;
			goto code_r0x02ac6194;
		case 0xe:
			pWStack_c8.__1__state = -1;
		code_r0x02ac6194:
			fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
			if (60.0 <= fVar83 - pWStack_c8._oldYaw_5__16) {
		code_r0x02ac6240:
				fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
				pWStack_c8._oldYaw_5__16 = fVar83;
		code_r0x02ac6250:
				fVar83 = Wardraft_Audio_LobbyMusic.get_Gain();
				if ((0.999 <= fVar83) || (fVar83 = UnityEngine_Time.get_realtimeSinceStartup(), 8.0 <= fVar83 - pWStack_c8._oldYaw_5__16)) {
					pWVar67 = pWStack_c8._settings_5__28;
					if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo);
					}
					iVar13 = Wardraft_Dev_PlaneFixSelfTest.MusicCount(pWVar67,&pSStack_228,in_x2);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_CargoPlane_Destinations.get_InPlane();
					if (bVar8) {
						if (iVar13 == 1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<LobbyMusic>__);
							bVar8 = (int)pSVar24.Length == 1;
						}
						else {
							bVar8 = false;
						}
					}
					else {
						bVar8 = false;
					}
					pSVar27 = pSStack_228;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar24 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<LobbyMusic>__);
					auStack_2b0._0_4_ = (int)pSVar24.Length;
					pIVar41 = func_0x02600b74(int_TypeInfo,auStack_2b0);
					pMVar52 = 0x0;
					pSVar27 = System_String.Format("F back in the plane after the match: {0}, LobbyMusic objects {1}",pSVar27,pIVar41);
					Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,pMVar52);
					pWVar35 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<BundleStation>__);
					pWStack_c8._st_5__34 = pWVar35;
					func_0x026009b8(&pWStack_c8._st_5__34);
					bVar8 = UnityEngine_Object.op_Inequality(pWStack_c8._st_5__34,null);
					if (bVar8) {
						pWVar40 = pWStack_c8._st_5__34._monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Object.op_Inequality(pWVar40,null);
						if (bVar8) {
							pWVar40 = pWStack_c8._st_5__34._monitor;
							Wardraft_CargoPlane_Shop_BundleMonitor.SetOn(pWVar40,true);
							fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
							pWStack_c8._oldYaw_5__16 = fVar83;
							pWStack_c8.__7__wrap32 = 0;
							pWStack_c8._wd_5__36 = "";
							func_0x026009b8(&pWStack_c8._wd_5__36);
		code_r0x02ac7c14:
							fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
							if (fVar83 - pWStack_c8._oldYaw_5__16 < 4.0) {
								pWStack_c8.__2__current = 0x0;
								func_0x026009b8(&pWStack_c8.__2__current,0);
								iVar13 = 0x10;
								goto code_r0x02accaf0;
							}
							if (pWStack_c8.__7__wrap32 == 0) {
								pWVar40 = pWStack_c8._st_5__34._monitor;
								bVar8 = Wardraft_CargoPlane_Shop_BundleMonitor.get_ClipsSilent(pWVar40);
								pSVar27 = "F after the return, a monitor on: one music source {0}, clips silent {1}";
								pSVar26 = "yes";
								if (pWStack_c8.__7__wrap32 != 0) goto code_r0x02ac8474;
							}
							else {
								bVar8 = false;
		code_r0x02ac8474:
								pSVar27 = "F after the return, a monitor on: one music source {0}, clips silent {1}";
								pSVar26 = System_String.Concat("NO: ",pWStack_c8._wd_5__36);
							}
							pWVar40 = pWStack_c8._st_5__34._monitor;
							bVar9 = Wardraft_CargoPlane_Shop_BundleMonitor.get_ClipsSilent(pWVar40);
							auStack_2b0[0] = bVar9;
							pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_2b0);
							pMVar52 = 0x0;
							pSVar27 = System_String.Format(pSVar27,pSVar26,pIVar41);
							Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,bVar8,pSVar27,pMVar52);
							pWVar40 = pWStack_c8._st_5__34._monitor;
							Wardraft_CargoPlane_Shop_BundleMonitor.SetOn(pWVar40,false);
							pWStack_c8._wd_5__36 = 0x0;
							func_0x026009b8(&pWStack_c8._wd_5__36,0);
						}
					}
					pWStack_c8._st_5__34 = 0x0;
					func_0x026009b8(&pWStack_c8._st_5__34,0);
		code_r0x02ac8540:
					pWStack_c8._settings_5__28 = 0x0;
					func_0x026009b8(&pWStack_c8._settings_5__28,0);
					pWStack_c8._stations_5__29 = 0x0;
					func_0x026009b8(&pWStack_c8._stations_5__29,0);
					pWStack_c8._wdAll_5__31 = 0x0;
					auVar103 = func_0x026009b8(&pWStack_c8._wdAll_5__31,0);
					pSVar42 = Wardraft_Dev_PlaneFixSelfTest.SwitchLimitRows(auVar103._0_8_,auVar103._8_8_);
					pWStack_c8.__2__current = pSVar42;
					func_0x026009b8();
					iVar13 = 0x11;
				}
				else {
					pWStack_c8.__2__current = 0x0;
					func_0x026009b8(&pWStack_c8.__2__current,0);
					iVar13 = 0xf;
				}
			}
			else {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (bVar8) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (!bVar8) {
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = Wardraft_Loading_LoadingScreen.get_Active();
						if (!bVar8) goto code_r0x02ac6240;
					}
				}
				pWStack_c8.__2__current = 0x0;
				func_0x026009b8(&pWStack_c8.__2__current,0);
				iVar13 = 0xe;
			}
			goto code_r0x02accaf0;
		case 0xf:
			pWStack_c8.__1__state = -1;
			goto code_r0x02ac6250;
		case 0x10:
			pWStack_c8.__1__state = -1;
			pWVar67 = pWStack_c8._settings_5__28;
			if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar13 = Wardraft_Dev_PlaneFixSelfTest.MusicCount(pWVar67,&pSStack_230,in_x2);
			if (iVar13 != 1) {
				pWStack_c8.__7__wrap32 = iVar13;
				pWStack_c8._wd_5__36 = pSStack_230;
				func_0x026009b8(&pWStack_c8._wd_5__36);
			}
			goto code_r0x02ac7c14;
		case 0x11:
			pWStack_c8.__1__state = -1;
			if (__this_04 == null) {
				ThrowNullReferenceException(uVar17,uVar51);
			}
			goto code_r0x02ac5e70;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if (bVar8) {
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = Wardraft_Loading_LoadingScreen.get_Active();
			if (bVar8) goto code_r0x02ac5c04;
			pGVar54 = GorillaLocomotion_Player._instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pGVar54,null);
			if (bVar8) goto code_r0x02ac5c04;
			pUVar33 =  UnityEngine_GameObject.Find("CozyColliders");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pUVar33,null);
			if (bVar8) goto code_r0x02ac5c04;
		}
		else {
		code_r0x02ac5c04:
			fVar83 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar83 < pWStack_c8._until_5__2) {
				pWStack_c8.__2__current = 0x0;
				func_0x026009b8(&pWStack_c8.__2__current,0);
				bVar8 = true;
				pWStack_c8.__1__state = 1;
				goto LAB_02accaf8;
			}
		}
		pWStack_c8._loco_5__3 = GorillaLocomotion_Player._instance;
		func_0x026009b8();
		pUVar43 = UnityEngine_GameObject.Find("CozyColliders");
		pWStack_c8._colRoot_5__4 = pUVar43;
		func_0x026009b8();
		pUVar43 = UnityEngine_GameObject.Find("CozyDecor");
		pWStack_c8._decor_5__5 = pUVar43;
		func_0x026009b8();
		pGVar54 = pWStack_c8._loco_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Equality(pGVar54,null);
		if (!bVar8) {
			pUVar33 = pWStack_c8._colRoot_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pUVar33,null);
			if (!bVar8) {
				pUVar33 = pWStack_c8._decor_5__5;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(pUVar33,null);
				if (!bVar8) {
					pIVar41 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar41,1.0);
					pWStack_c8.__2__current = pIVar41;
					func_0x026009b8(&pWStack_c8.__2__current,pIVar41);
					iVar13 = 2;
		code_r0x02accaf0:
					pWStack_c8.__1__state = iVar13;
					bVar8 = true;
					goto LAB_02accaf8;
				}
			}
		}
		pGVar54 = pWStack_c8._loco_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pGVar54,null);
		auStack_2b0[0] = bVar8;
		pIVar41 = func_0x02600b74(bool_TypeInfo,auStack_2b0);
		bVar8 = UnityEngine_Object.op_Inequality(pWStack_c8._colRoot_5__4,null);
		auStack_c0[0] = bVar8;
		pIVar19 = func_0x02600b74(bool_TypeInfo,auStack_c0);
		bVar8 = UnityEngine_Object.op_Inequality(pWStack_c8._decor_5__5,null);
		auStack_260[0] = bVar8;
		pIVar20 = func_0x02600b74(bool_TypeInfo,auStack_260);
		pSVar27 = System_String.Format("plane not up (loco {0}, CozyColliders {1}, CozyDecor {2})",pIVar41,pIVar19,pIVar20);
		Wardraft_Dev_PlaneFixSelfTest.Check(__this_04,false,pSVar27,pIVar20);
		code_r0x02ac5e70:
		pSVar21 = __this_04.r;
		pSVar22 =  (*(pSVar21.klass.vtable)._3_ToString.methodPtr) (pSVar21,(pSVar21.klass.vtable)._3_ToString.method);
		pSVar27 = "=== ";
		piVar63 = &__this_04.fails;
		pSVar26 = "PASS";
		if (*piVar63 != 0) {
			pSVar26 = System_Int32.ToString((int)piVar63);
			pSVar26 = System_String.Concat(pSVar26," FAIL");
		}
		pSVar27 = System_String.Concat(pSVar22,pSVar27,pSVar26," ===\n");
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_PlaneFixSelfTest._LastReport_k__BackingField = pSVar27;
		func_0x026009b8(Wardraft_Dev_PlaneFixSelfTest_TypeInfo.static_fields,pSVar27);
		iVar13 = *piVar63;
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_PlaneFixSelfTest._Failures_k__BackingField = iVar13;
		System_IO_Directory.CreateDirectory("Logs");
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_IO_File.WriteAllText("Logs/planefix_selftest.txt", Wardraft_Dev_PlaneFixSelfTest._LastReport_k__BackingField);
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar27 = System_String.Concat("[PlaneFixSelfTest]\n", Wardraft_Dev_PlaneFixSelfTest. _LastReport_k__BackingField);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log(pSVar27);
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo);
		}
		bVar8 = false;
		Wardraft_Dev_PlaneFixSelfTest._Running_k__BackingField = false;
		LAB_02accaf8:
		lVar23 = lStack_240;
		if (lStack_240 == 0) {
			return bVar8;
		}
		func_0x02292a6c(&ppWStack_238);
		FUN_025c48c0(lVar23);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PlaneFixSelfTest_<Test>d__28_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class PlaneFixSelfTest : MonoBehaviour // TypeDefIndex: 1372
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public bool skipTrip; // 0x20
	private StringBuilder r; // 0x28
	private int fails; // 0x30
	private readonly List<PlaneFixSelfTest.Heard> heard; // 0x38
	private Collider tapContact; // 0x40
	private bool tapKnown; // 0x48
	private SurfaceType tapSurface; // 0x4C
	private int taps; // 0x50
	private bool touched; // 0x54
	private float pushed; // 0x58
	private float climbed; // 0x5C
	private SoundSet heardSet; // 0x60
	private Vector3 lastSphere; // 0x68
	private Vector3 startSphere; // 0x74
	private Vector3 headAt; // 0x80

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	private string where { get; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PlaneFixSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_PlaneFixSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PlaneFixSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_PlaneFixSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PlaneFixSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PlaneFixSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PlaneFixSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PlaneFixSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_PlaneFixSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PlaneFixSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PlaneFixSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_PlaneFixSelfTest_TypeInfo.static_fields;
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

	private static bool IsRevamp(Transform t)
	{
		bool bVar1;
		bool bVar2;
		System_String_o *this;

		while( true ) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(t,null);
			if (!bVar2) break;
			bVar1 = System_String.StartsWith(this,"Revamp");
			if (bVar1) {
				return bVar2;
			}
			t = UnityEngine_Transform.get_parent(t);
		}
		return bVar2;
	}

	private static bool IsStandPart(Transform t)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar1 = Wardraft_Dev_PlaneFixSelfTest.IsRevamp(t,method);
		if (!bVar1) {
			x =  UnityEngine_Component.GetComponentInParent<object>(t,  Method_UnityEngine_Component_GetComponentInParent<TabletDock>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				pIVar3 = UnityEngine_Component.GetComponentInParent<object>(t,  Method_UnityEngine_Component_GetComponentInParent<TabletDevice>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pIVar3,0);
				return (bool)(~bVar2 & 1);
			}
		}
		return true;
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

		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_PlaneFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_PlaneFixSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_PlaneFixSelfTest.Test(this,method);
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

	private static Nullable<SurfaceType> Expected(string n)
	{
		bool bVar1;
		System_Nullable_SurfaceType__o SVar2;
		int value;
		undefined1 auVar4 [16];
		System_Nullable_Int32Enum__o SStack_18;
		System_Nullable_SurfaceType__o SVar3;

		auVar4._8_8_ = method;
		auVar4._0_8_ = n;
		if (n == null) {
			ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
		}
		bVar1 = System_String.Contains(n,"MapCrate");
		if (bVar1) {
		LAB_02ac1c14:
			value = 2;
		}
		else {
			bVar1 = System_String.Contains(n,"AmmoBox");
			if (bVar1) {
				value = 5;
				goto LAB_02ac1cf4;
			}
			bVar1 = System_String.Contains(n,"Wreath");
			if (!bVar1) {
				bVar1 = System_String.Contains(n,"Crate");
				if (bVar1) goto LAB_02ac1c14;
				bVar1 = System_String.Contains(n,"Duffel");
				if (((!bVar1) && (bVar1 = System_String.Contains(n,"Blanket"), !bVar1)) && (bVar1 = System_String.Contains(n,"CargoNet"), !bVar1)) {
					SVar3.hasValue = false;
					SVar3._1_3_ = 0;
					SVar3.value = 0;
					return SVar3;
				}
			}
			value = 7;
		}
		LAB_02ac1cf4:
		SStack_18.hasValue = false;
		SStack_18._1_3_ = 0;
		SStack_18.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_18,value,Method_System_Nullable<SurfaceType>__ctor__);
		SVar2.hasValue = SStack_18.hasValue;
		SVar2._1_3_ = SStack_18._1_3_;
		SVar2.value = SStack_18.value;
		return SVar2;
	}

	private void OnPlayed(AudioSource s, SoundSet set)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Audio_SoundSet_o **ppWVar3;
		Wardraft_Dev_PlaneFixSelfTest_Heard_array *pWVar4;
		System_Collections_Generic_List_PlaneFixSelfTest_Heard__o *__this_01;
		UnityEngine_Vector3_o UVar5;
		undefined1 auStack_88 [16];
		Wardraft_Audio_SoundSet_o *pWStack_78;
		undefined1 auStack_70 [16];
		Wardraft_Audio_SoundSet_o *pWStack_60;
		Wardraft_Dev_PlaneFixSelfTest_Heard_o WStack_50;

		__this_01 = this.heard;
		if ((s != null) && (__this_00 = UnityEngine_Component.get_transform(s), __this_00 != null)) {
			UVar5 = UnityEngine_Transform.get_position(__this_00);
			auStack_88._0_8_ = UVar5._0_8_;
			auStack_88._12_4_ = 0;
			auStack_88._8_4_ = UVar5.z;
			pWStack_78 = set;
			func_0x026009b8(&pWStack_78,set);
			pMVar2 = Method_System_Collections_Generic_List<PlaneFixSelfTest_Heard>_Add__;
			if (__this_01 != null) {
				auStack_70._8_8_ = auStack_88._8_8_;
				auStack_70._0_8_ = auStack_88._0_8_;
				pWStack_60 = pWStack_78;
				pWVar4 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pWVar4 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pWVar4.Length) {
						__this_01._size = uVar1 + 1;
						ppWVar3 = &pWVar4[(int)uVar1].set;
						*ppWVar3 = pWStack_78;
						*(undefined8 *)&pWVar4[(int)uVar1].pos.z = auStack_88._8_8_;
						pWVar4[(int)uVar1].pos.x = (float)auStack_88._0_4_;
						pWVar4[(int)uVar1].pos.y = (float)auStack_88._4_4_;
						func_0x026009b8(ppWVar3,0);
					}
					else {
						WStack_50._8_8_ = auStack_88._8_8_;
						WStack_50.pos.x = (float)auStack_88._0_4_;
						WStack_50.pos.y = (float)auStack_88._4_4_;
						WStack_50.set = pWStack_78;
						System_Collections_Generic_List<PlaneFixSelfTest_Heard>.AddWithResize(__this_01,&WStack_50, *(MethodInfo_366D344 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnTap(bool left, bool known, SurfaceType s, Collider c)
	{
		if (!left) {
			this.tapContact = c;
			func_0x026009b8(&this.tapContact,c);
			this.tapKnown = known;
			this.tapSurface = s;
			this.taps = this.taps + 1;
		}
		return;
	}

	[IteratorStateMachine(typeof(PlaneFixSelfTest.<Test>d__28))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PlaneFixSelfTest_<Test>d__28_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(PlaneFixSelfTest.<SwitchLimitRows>d__29))]
	private IEnumerator SwitchLimitRows()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PlaneFixSelfTest_<SwitchLimitRows>d__29_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	private static float Overlap(Bounds a, Bounds b)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar10;
		ulong uVar9;
		float fVar11;
		ulong uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;

		fVar7 = (a.m_Center).x;
		uVar8 = (a.m_Center).y;
		uVar10 = (a.m_Center).z;
		fVar11 = (a.m_Extents).x;
		uVar13 = (a.m_Extents).y;
		uVar14 = (a.m_Extents).z;
		fVar15 = (b.m_Center).x;
		uVar16 = (b.m_Center).y;
		uVar17 = (b.m_Center).z;
		fVar18 = (b.m_Extents).x;
		uVar19 = (b.m_Extents).y;
		uVar20 = (b.m_Extents).z;
		fVar21 = fVar7 - fVar11;
		fVar22 = fVar15 - fVar18;
		fVar7 = fVar7 + fVar11;
		uVar12 = CONCAT44((float)uVar17 - (float)uVar20,(float)uVar16 - (float)uVar19);
		uVar9 = CONCAT44((float)uVar10 + (float)uVar14,(float)uVar8 + (float)uVar13);
		fVar15 = fVar15 + fVar18;
		uVar12 = uVar12 ^ (uVar12 ^ CONCAT44((float)uVar10 - (float)uVar14,(float)uVar8 - (float)uVar13)) & CONCAT44(-(uint)((float)uVar17 - (float)uVar20 < (float)uVar10 - (float)uVar14),-(uint)((float)uVar16 - (float)uVar19 < (float)uVar8 - (float)uVar13));
		uVar9 = uVar9 ^ (uVar9 ^ CONCAT44((float)uVar17 + (float)uVar20,(float)uVar16 + (float)uVar19)) & ~CONCAT44(-(uint)((float)uVar10 + (float)uVar14 < (float)uVar17 + (float)uVar20), -(uint)((float)uVar8 + (float)uVar13 < (float)uVar16 + (float)uVar19));
		if (fVar21 <= fVar22) {
			fVar21 = fVar22;
		}
		fVar18 = (float)uVar9 - (float)uVar12;
		fVar11 = (float)(uVar9 >> 0x20) - (float)(uVar12 >> 0x20);
		if (fVar15 <= fVar7) {
			fVar7 = fVar15;
		}
		fVar7 = fVar7 - fVar21;
		bVar1 = false;
		bVar3 = true;
		bVar5 = false;
		if (0.0 < fVar11) {
			bVar1 = false;
			bVar3 = false;
			bVar5 = true;
			if (!NAN(fVar18)) {
				bVar1 = fVar18 < 0.0;
				bVar3 = fVar18 == 0.0;
				bVar5 = false;
			}
		}
		bVar2 = false;
		bVar4 = true;
		bVar6 = false;
		if (!bVar3 && bVar1 == bVar5) {
			bVar2 = false;
			bVar4 = false;
			bVar6 = true;
			if (!NAN(fVar7)) {
				bVar2 = fVar7 < 0.0;
				bVar4 = fVar7 == 0.0;
				bVar6 = false;
			}
		}
		fVar11 = fVar7 * fVar18 * fVar11;
		if (bVar4 || bVar2 != bVar6) {
			fVar11 = 0.0;
		}
		return fVar11;
	}

	private static int MusicCount(LobbyMusicSettings s, out string detail)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		System_Text_StringBuilder_o *this;
		System_Object_array *pSVar5;
		UnityEngine_AudioClip_o *pUVar6;
		System_String_o *pSVar7;
		System_String_array *values;
		Wardraft_CargoPlane_Shop_BundleMonitor_o *pWVar8;
		Il2CppObject *pIVar9;
		uint uVar10;
		int iVar11;
		UnityEngine_Video_VideoPlayer_o *__this_00;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_AudioClip_o *y;
		int iStack_68;
		int iStack_64;

		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
		if (pSVar5 != null) {
			uVar2 = (uint)pSVar5.Length;
			if ((int)uVar2 < 1) {
				iVar11 = 0;
			}
			else {
				uVar10 = 0;
				iVar11 = 0;
				do {
					if (uVar2 <= uVar10) goto LAB_02ac26a0;
					pUVar12 = pSVar5[(int)uVar10];
					if (pUVar12 == null) goto LAB_02ac269c;
					bVar3 = UnityEngine_AudioSource.get_isPlaying(pUVar12);
					if (bVar3) {
						pUVar6 = UnityEngine_AudioSource.get_clip(pUVar12);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
						if (!bVar3) {
							pUVar6 = UnityEngine_AudioSource.get_clip(pUVar12);
							if ((pUVar6 == null) || (pSVar7 = UnityEngine_Object.get_name(pUVar6), pSVar7 == null)) goto LAB_02ac269c;
							pSVar7 = System_String.ToLowerInvariant(pSVar7);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(s,null);
							if (bVar3) {
								pUVar6 = UnityEngine_AudioSource.get_clip(pUVar12);
								if (s == null) goto LAB_02ac269c;
								y = s.clip;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar6,y);
								if (!bVar3) goto LAB_02ac2240;
							}
							else {
		LAB_02ac2240:
								if (pSVar7 == null) goto LAB_02ac269c;
								bVar3 = System_String.Contains(pSVar7,"theme");
								if ((!bVar3) && (bVar3 = System_String.Contains(pSVar7,"music"), !bVar3)) goto LAB_02ac23c8;
							}
							values = func_0x02600adc(string___TypeInfo,6);
							if (values == null) goto LAB_02ac269c;
							if ((int)values.Length == 0) goto LAB_02ac26a0;
							values[0] = "[";
							func_0x026009b8(values.m_Items);
							pSVar7 = UnityEngine_Object.get_name(pUVar12);
							if ((uint)values.Length < 2) goto LAB_02ac26a0;
							values[1] = pSVar7;
							func_0x026009b8(values.m_Items + 1,pSVar7);
							if ((uint)values.Length < 3) goto LAB_02ac26a0;
							values[2] = ": ";
							func_0x026009b8();
							pUVar6 = UnityEngine_AudioSource.get_clip(pUVar12);
							if (pUVar6 == null) goto LAB_02ac269c;
							pSVar7 = UnityEngine_Object.get_name(pUVar6);
							if ((uint)values.Length < 4) goto LAB_02ac26a0;
							values[3] = pSVar7;
							func_0x026009b8(values.m_Items + 3,pSVar7);
							bVar3 = UnityEngine_AudioSource.get_mute(pUVar12);
							ppSVar1 = &" muted";
							if (!bVar3) {
								ppSVar1 = &"";
							}
							if ((uint)values.Length < 5) goto LAB_02ac26a0;
							values[4] = *ppSVar1;
							func_0x026009b8(values.m_Items + 4);
							if ((uint)values.Length < 6) goto LAB_02ac26a0;
							values[5] = "]";
							func_0x026009b8();
							pSVar7 = System_String.Concat(values);
							if (this == null) goto LAB_02ac269c;
							iVar11 = iVar11 + 1;
							System_Text_StringBuilder.Append(this,pSVar7);
						}
					}
		LAB_02ac23c8:
					uVar2 = (uint)pSVar5.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar2);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<VideoPlayer>__);
			if (pSVar5 != null) {
				uVar2 = (uint)pSVar5.Length;
				if (0 < (int)uVar2) {
					uVar10 = 0;
					do {
						if (uVar2 <= uVar10) goto LAB_02ac26a0;
						__this_00 = pSVar5[(int)uVar10];
						if (__this_00 == null) goto LAB_02ac269c;
						bVar3 = UnityEngine_Video_VideoPlayer.get_isPlaying(__this_00);
						if ((bVar3) && (iVar4 = UnityEngine_Video_VideoPlayer.get_audioOutputMode(__this_00), iVar4 != 0)) {
							pUVar12 =  UnityEngine_Component.GetComponentInParent<object>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<BundleMonitor>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
							if (bVar3) {
								pWVar8 =  UnityEngine_Component.GetComponentInParent<object>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<BundleMonitor>__);
								if (pWVar8 == null) goto LAB_02ac269c;
								bVar3 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(pWVar8);
								if (bVar3) goto LAB_02ac2518;
							}
							pSVar7 = UnityEngine_Object.get_name(__this_00);
							iStack_64 = UnityEngine_Video_VideoPlayer.get_audioOutputMode(__this_00);
							pIVar9 =  func_0x02600b74(UnityEngine_Video_VideoAudioOutputMode_TypeInfo,&iStack_64);
							pSVar7 = System_String.Format("[clip player {0} audio {1}]",pSVar7,pIVar9);
							if (this == null) goto LAB_02ac269c;
							iVar11 = iVar11 + 1;
							System_Text_StringBuilder.Append(this,pSVar7);
						}
		LAB_02ac2518:
						uVar2 = (uint)pSVar5.Length;
						uVar10 = uVar10 + 1;
					} while ((int)uVar10 < (int)uVar2);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<BundleMonitor>__);
				if (pSVar5 != null) {
					uVar2 = (uint)pSVar5.Length;
					if (0 < (int)uVar2) {
						uVar10 = 0;
						do {
							if (uVar2 <= uVar10) {
		LAB_02ac26a0:
								ThrowIndexOutOfRangeException();
							}
							pWVar8 = pSVar5[(int)uVar10];
							if (pWVar8 == null) goto LAB_02ac269c;
							bVar3 = Wardraft_CargoPlane_Shop_BundleMonitor.get_WithAudio(pWVar8);
							if (!bVar3) {
								pUVar12 = pWVar8.clipAudio;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
								if (bVar3) {
									if (pWVar8.clipAudio == null) goto LAB_02ac269c;
									bVar3 = UnityEngine_AudioSource.get_isPlaying(pWVar8.clipAudio);
									if (bVar3) {
										if (pWVar8.clipAudio == null) goto LAB_02ac269c;
										bVar3 = UnityEngine_AudioSource.get_mute(pWVar8.clipAudio);
										if (!bVar3) {
											pSVar7 = UnityEngine_Object.get_name(pWVar8);
											pSVar7 = System_String.Concat("[",pSVar7," clip audio]");
											if (this == null) goto LAB_02ac269c;
											iVar11 = iVar11 + 1;
											System_Text_StringBuilder.Append(this,pSVar7);
										}
									}
								}
							}
							uVar2 = (uint)pSVar5.Length;
							uVar10 = uVar10 + 1;
						} while ((int)uVar10 < (int)uVar2);
					}
					iStack_68 = iVar11;
					pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_68);
					pSVar7 = System_String.Format("{0} music source(s) {1}",pIVar9,this);
					*detail = pSVar7;
					func_0x026009b8();
					return iVar11;
				}
			}
		}
		LAB_02ac269c:
		ThrowNullReferenceException();
	}

	private string Name(SoundSet set, SurfaceAudio lib)
	{
		int iVar1;
		System_String_o *pSVar2;
		Wardraft_Audio_SurfaceAudio_Entry_array *pWVar3;
		System_String_o **ppSVar4;
		int iVar5;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar6;
		Wardraft_Effects_SurfaceType_c *pWStack_38;
		undefined8 uStack_30;
		int iStack_28;

		if (set == null) {
			ppSVar4 = &"none";
		}
		else {
			if ((lib == null) || (pWVar3 = lib.surfaces, pWVar3 == null)) {
		LAB_02ac2790:
				ThrowNullReferenceException();
			}
			iVar1 = (int)pWVar3.Length;
			if (0 < iVar1) {
				iVar5 = 0;
				do {
					if (iVar1 == iVar5) {
						ThrowIndexOutOfRangeException(this);
					}
					pWVar6 = pWVar3[iVar5];
					if (pWVar6 == null) goto LAB_02ac2790;
					if (pWVar6.tap == set) {
						pWStack_38 = Wardraft_Effects_SurfaceType_TypeInfo;
						uStack_30 = 0xffffffffffffffff;
						iStack_28 = pWVar6.surface;
						pSVar2 = System_Enum.ToString(&pWStack_38);
						return pSVar2;
					}
					iVar5 = iVar5 + 1;
				} while (iVar1 != iVar5);
			}
			ppSVar4 = &"other";
		}
		return *ppSVar4;
	}

	private string get_where()
	{
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar1;
		undefined8 uStack_60;
		float fStack_58;
		undefined8 uStack_50;
		float fStack_48;
		undefined8 uStack_40;
		float fStack_38;

		fStack_38 = (this.startSphere).z;
		uStack_40._0_4_ = (this.startSphere).x;
		uStack_40._4_4_ = (this.startSphere).y;
		arg0 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_40);
		fStack_48 = (this.lastSphere).z;
		uStack_50._0_4_ = (this.lastSphere).x;
		uStack_50._4_4_ = (this.lastSphere).y;
		arg1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_50);
		fStack_58 = (this.headAt).z;
		uStack_60._0_4_ = (this.headAt).x;
		uStack_60._4_4_ = (this.headAt).y;
		arg2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_60);
		pSVar1 = System_String.Format(" [hand {0:F2} -> {1:F2}, head {2:F2}]",arg0,arg1,arg2);
		return pSVar1;
	}

	[IteratorStateMachine(typeof(PlaneFixSelfTest.<Drive>d__42))]
	private IEnumerator Drive(Player loco, Transform left, Transform right, Vector3 contact, Vector3 dir, bool side)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PlaneFixSelfTest_<Drive>d__42_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[3].klass = loco;
		func_0x026009b8(__this_00 + 3,loco);
		*(UnityEngine_Transform_o **)&__this_00[3].field_0x10 = left;
		func_0x026009b8(&__this_00[3].field_0x10,left);
		__this_00[3].monitor = right;
		func_0x026009b8(&__this_00[3].monitor,right);
		*(float *)&__this_00[1].field_0x14 = contact.x;
		*(float *)&__this_00[2].klass = contact.y;
		*(float *)((long)&__this_00[2].klass + 4) = contact.z;
		*(float *)&__this_00[2].monitor = dir.x;
		*(float *)((long)&__this_00[2].monitor + 4) = dir.y;
		*(float *)&__this_00[2].field_0x10 = dir.z;
		__this_00[1].field_0x10 = side;
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_PlaneFixSelfTest_Heard__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PlaneFixSelfTest_Heard>_TypeInfo, method);
		System_Collections_Generic_List<PlaneFixSelfTest_Heard>.ctor(__this_00,  Method_System_Collections_Generic_List<PlaneFixSelfTest_Heard>__ctor__);
		this.heard = __this_00;
		func_0x026009b8(&this.heard,__this_00);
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
		Wardraft_Dev_PlaneFixSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_PlaneFixSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_PlaneFixSelfTest_TypeInfo.static_fields;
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
	internal static void <Test>g__AddR|28_4(string n, Component c, ref PlaneFixSelfTest.<>c__DisplayClass28_0 )
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		System_String_o *pSVar5;
		System_Object_array *pSVar6;
		UnityEngine_Object_o *pUVar7;
		System_Collections_Generic_List_T__o *pSVar8;
		uint uVar9;
		undefined1 auStack_110 [8];
		Il2CppObject *pIStack_108;
		Il2CppObject *pIStack_100;
		Il2CppObject *pIStack_f8;
		Il2CppObject *pIStack_f0;
		Il2CppObject *pIStack_e8;
		Il2CppObject *pIStack_e0;
		Il2CppObject *pIStack_d0;
		Il2CppObject *pIStack_c8;
		Il2CppObject *pIStack_c0;
		Il2CppObject *pIStack_b0;
		Il2CppObject *pIStack_a8;
		Il2CppObject *pIStack_a0;
		Il2CppObject *pIStack_98;
		undefined1 auStack_90 [16];
		Il2CppObject *pIStack_80;
		Il2CppObject *pIStack_78;

		pIStack_d0 = 0x0;
		pIStack_c8 = 0x0;
		pIStack_c0 = 0x0;
		pIStack_f0 = 0x0;
		pIStack_e8 = 0x0;
		pIStack_e0 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(param_2,null);
		if (bVar3) {
			return;
		}
		if ((param_2 != null) && (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(param_2,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar4 != null)) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar9 = 0;
				do {
					if (uVar1 <= uVar9) goto LAB_02ac2ef4;
					pUVar7 = pSVar4[(int)uVar9];
					if (pUVar7 == null) goto LAB_02ac2ef0;
					bVar3 = UnityEngine_Renderer.get_enabled(pUVar7);
					if (bVar3) {
						pSVar5 = UnityEngine_Object.get_name(pUVar7);
						bVar3 = System_String.op_Equality(pSVar5,"Beam");
						if (!bVar3) {
							pSVar5 = UnityEngine_Object.get_name(pUVar7);
							bVar3 = System_String.op_Equality(pSVar5,"Dot");
							if (!bVar3) {
								pSVar5 = UnityEngine_Object.get_name(pUVar7);
								bVar3 = System_String.op_Equality(pSVar5,"Flash");
								if (!bVar3) {
									UnityEngine_Renderer.get_bounds(auStack_90,pUVar7);
									pIStack_c8 = auStack_90._8_8_;
									pIStack_d0 = auStack_90._0_8_;
									pIStack_c0 = pIStack_80;
									UnityEngine_Bounds.Expand(&pIStack_d0,0.04);
									pSVar8 = *param_3;
									pSVar5 = UnityEngine_Object.get_name(pUVar7);
									pSVar5 = System_String.Concat(param_1,"/",pSVar5);
									pIStack_108 = 0x0;
									auStack_110 = (undefined1  [8])0x0;
									pIStack_f8 = 0x0;
									pIStack_100 = 0x0;
									auStack_90._8_8_ = pIStack_c8;
									auStack_90._0_8_ = pIStack_d0;
									pIStack_80 = pIStack_c0;
									System_ValueTuple<object,_Bounds>.ctor(auStack_110,pSVar5,auStack_90, Method_System_ValueTuple<string,_Bounds>__ctor__);
									pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_Add__;
									if (pSVar8 == null) goto LAB_02ac2ef0;
									pIStack_a8 = pIStack_108;
									pIStack_b0 = auStack_110;
									pIStack_98 = pIStack_f8;
									pIStack_a0 = pIStack_100;
									pSVar6 = pSVar8._items;
									pSVar8._version = pSVar8._version + 1;
									if (pSVar6 == null) goto LAB_02ac2ef0;
									uVar1 = pSVar8._size;
									if (uVar1 < (uint)pSVar6.Length) {
										pSVar8._size = uVar1 + 1;
										pSVar6[(long)(int)uVar1 * 4 + 1] = pIStack_108;
										pSVar6[(long)(int)uVar1 * 4] = auStack_110;
										pSVar6[(long)(int)uVar1 * 4 + 3] = pIStack_f8;
										pSVar6[(long)(int)uVar1 * 4 + 2] = pIStack_100;
										func_0x026009b8(pSVar6.m_Items + (long)(int)uVar1 * 4,0);
									}
									else {
										auStack_90._8_8_ = pIStack_108;
										auStack_90._0_8_ = auStack_110;
										pIStack_78 = pIStack_f8;
										pIStack_80 = pIStack_100;
										System_Collections_Generic_List<ValueTuple<object,_Bounds>>.AddWithResize(pSVar8,auStack_90, *(MethodInfo_344F6AC **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar9 = uVar9 + 1;
				} while ((int)uVar9 < (int)uVar1);
			}
			pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(param_2,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if (pSVar4 != null) {
				uVar1 = (uint)pSVar4.Length;
				if ((int)uVar1 < 1) {
					return;
				}
				uVar9 = 0;
				do {
					if (uVar1 <= uVar9) {
		LAB_02ac2ef4:
						ThrowIndexOutOfRangeException();
					}
					pUVar7 = pSVar4[(int)uVar9];
					if (pUVar7 == null) break;
					UnityEngine_Collider.get_bounds(auStack_90,pUVar7);
					pIStack_e8 = auStack_90._8_8_;
					pIStack_f0 = auStack_90._0_8_;
					pIStack_e0 = pIStack_80;
					UnityEngine_Bounds.Expand(&pIStack_f0,0.04);
					pSVar8 = *param_3;
					pSVar5 = UnityEngine_Object.get_name(pUVar7);
					pSVar5 = System_String.Concat(param_1,"/",pSVar5);
					pIStack_108 = 0x0;
					auStack_110 = (undefined1  [8])0x0;
					pIStack_f8 = 0x0;
					pIStack_100 = 0x0;
					auStack_90._8_8_ = pIStack_e8;
					auStack_90._0_8_ = pIStack_f0;
					pIStack_80 = pIStack_e0;
					System_ValueTuple<object,_Bounds>.ctor(auStack_110,pSVar5, auStack_90, Method_System_ValueTuple<string,_Bounds>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Bounds>>_Add__;
					if (pSVar8 == null) break;
					pIStack_a8 = pIStack_108;
					pIStack_b0 = auStack_110;
					pIStack_98 = pIStack_f8;
					pIStack_a0 = pIStack_100;
					pSVar6 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar6 == null) break;
					uVar1 = pSVar8._size;
					if (uVar1 < (uint)pSVar6.Length) {
						pSVar8._size = uVar1 + 1;
						pSVar6[(long)(int)uVar1 * 4 + 1] = pIStack_108;
						pSVar6[(long)(int)uVar1 * 4] = auStack_110;
						pSVar6[(long)(int)uVar1 * 4 + 3] = pIStack_f8;
						pSVar6[(long)(int)uVar1 * 4 + 2] = pIStack_100;
						func_0x026009b8(pSVar6.m_Items + (long)(int)uVar1 * 4,0);
					}
					else {
						auStack_90._8_8_ = pIStack_108;
						auStack_90._0_8_ = auStack_110;
						pIStack_78 = pIStack_f8;
						pIStack_80 = pIStack_100;
						System_Collections_Generic_List<ValueTuple<object,_Bounds>>.AddWithResize(pSVar8,auStack_90, *(MethodInfo_344F6AC **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					uVar1 = (uint)pSVar4.Length;
					uVar9 = uVar9 + 1;
					if ((int)uVar1 <= (int)uVar9) {
						return;
					}
				} while( true );
			}
		}
		LAB_02ac2ef0:
		ThrowNullReferenceException();
	}
}

