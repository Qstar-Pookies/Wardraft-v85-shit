// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MenuProbe.<>c // TypeDefIndex: 1273
{
	// Fields
	public static readonly MenuProbe.<>c <>9; // 0x0
	public static Func<bool> <>9__3_0; // 0x8
	public static Func<bool> <>9__3_1; // 0x10
	public static Func<bool> <>9__3_2; // 0x18
	public static Func<bool> <>9__3_3; // 0x20

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MenuProbe___c_o *this;
		Wardraft_Dev_MenuProbe___c_StaticFields *pWVar4;

		this = func_0x02600c80(Wardraft_Dev_MenuProbe_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_MenuProbe_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_MenuProbe_<>c_TypeInfo.static_fields;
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

	internal bool <Run>b__3_0()
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_CargoPlane_TabletSettings_c *pWVar2;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
		}
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		if (Wardraft_CargoPlane_TabletSettings.musicOn < 0) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_music_on",1);
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
			}
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			Wardraft_CargoPlane_TabletSettings.musicOn = (uint)(iVar1 == 1);
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		}
		return pWVar2.static_fields.musicOn == 1;
	}

	internal bool <Run>b__3_1()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo,method);
		}
		bVar1 = Wardraft_Voice_VoiceSelfMute.get_Muted();
		return (bool)(~bVar1 & 1);
	}

	internal bool <Run>b__3_2()
	{
		bool bVar1;
		int iVar2;

		bVar1 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
		if (bVar1) {
			iVar2 = UnityEngine_PlayerPrefs.GetInt("wd_gore_on",1);
			return iVar2 == 1;
		}
		return false;
	}

	internal bool <Run>b__3_3()
	{
		int iVar1;
		MethodInfo *extraout_x1;

		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo,method);
		}
		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_sb_hear",1);
		return iVar1 == 1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MenuProbe.<Leave>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1274
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StringBuilder r; // 0x20
	public Action<bool> done; // 0x28
	private float <until>5__2; // 0x30
	private Leaderboard <lb>5__3; // 0x38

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
		int iVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *pSVar3;
		longlong lVar4;
		longlong lVar5;
		MethodInfo *in_x4;
		System_String_o **ppSVar6;
		System_Action_bool__o *pSVar7;
		code *pcVar8;
		Wardraft_Match_Leaderboard_o **ppWVar9;
		Wardraft_Match_Leaderboard_o *pWVar10;
		System_Text_StringBuilder_o *pSVar11;
		float fVar12;
		undefined1 auStack_28 [4];
		int iStack_24;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			this._lb_5__3 = 0x0;
			this._until_5__2 = fVar12 + 6.0;
			func_0x026009b8(&this._lb_5__3,0);
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar2 = 3;
			goto code_r0x02a6a7a8;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar2 = 4;
			goto code_r0x02a6a7a8;
		case 4:
			pWVar10 = this._lb_5__3;
			this.__1__state = -1;
			if (pWVar10 == null) goto code_r0x02a6a98c;
			goto code_r0x02a6a6cc;
		case 5:
			this.__1__state = -1;
			goto code_r0x02a6a738;
		default:
			goto LAB_02a6a92c;
		}
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		method_01 = method_00;
		if (fVar12 < this._until_5__2) {
			pWVar10 = Wardraft_Dev_MenuProbe.Board(method_00);
			ppWVar9 = &this._lb_5__3;
			*ppWVar9 = pWVar10;
			func_0x026009b8(ppWVar9,pWVar10);
			pWVar10 = *ppWVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (!bVar1) {
		code_r0x02a6a800:
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if (*ppWVar9 == null) goto code_r0x02a6a98c;
			method_01 = 0x1;
			if ((*ppWVar9).built == false) goto code_r0x02a6a800;
		}
		pSVar11 = this.r;
		pSVar3 = Wardraft_Dev_MenuProbe.Where(method_01);
		pSVar3 = System_String.Concat("menuleave[",pSVar3,"]:");
		if (pSVar11 == null) goto code_r0x02a6a98c;
		System_Text_StringBuilder.Append(pSVar11,pSVar3);
		pWVar10 = this._lb_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar1) {
		code_r0x02a6a668:
			pSVar11 = this.r;
			if (pSVar11 == null) goto code_r0x02a6a98c;
			ppSVar6 = &" no match board";
		code_r0x02a6a82c:
			System_Text_StringBuilder.Append(pSVar11,*ppSVar6);
		code_r0x02a6a838:
			pSVar7 = this.done;
			if (pSVar7 == null) {
		code_r0x02a6a98c:
				ThrowNullReferenceException();
			}
			pcVar8 = (code *)pSVar7.invoke_impl;
			lVar4 = pSVar7.method_code;
			lVar5 = pSVar7.method;
			bVar1 = false;
		}
		else {
			pWVar10 = this._lb_5__3;
			if (pWVar10 == null) goto code_r0x02a6a98c;
			if (pWVar10.planeMode != false) goto code_r0x02a6a668;
			if (pWVar10.open == false) {
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard.TestMenuPresses + 1;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar2 = 2;
				goto code_r0x02a6a7a8;
			}
		code_r0x02a6a6cc:
			if (pWVar10.open == false) {
				pSVar11 = this.r;
				if (pSVar11 == null) goto code_r0x02a6a98c;
				ppSVar6 = &" did not open";
				goto code_r0x02a6a82c;
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Match_Leaderboard.get_TestLeave();
			bVar1 = Wardraft_Dev_MenuProbe.Click(pWVar10,iVar2,this.r,"leave",in_x4);
			if (!bVar1) goto code_r0x02a6a838;
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar12 + 60.0;
		code_r0x02a6a738:
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar12 < this._until_5__2) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (bVar1) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (!bVar1) goto code_r0x02a6a7b4;
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar2 = 5;
		code_r0x02a6a7a8:
				this.__1__state = iVar2;
				return true;
			}
		code_r0x02a6a7b4:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (bVar1) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			pSVar11 = this.r;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Wardraft_CargoPlane_Destinations.get_Current();
			arg0 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_24);
			auStack_28[0] = bVar1;
			arg1 = func_0x02600b74(bool_TypeInfo,auStack_28);
			pSVar3 = System_String.Format(" now={0} inPlane={1}",arg0,arg1);
			if (pSVar11 == null) goto code_r0x02a6a98c;
			System_Text_StringBuilder.Append(pSVar11,pSVar3);
			if (this.r == null) goto code_r0x02a6a98c;
			ppSVar6 = &" menuleave: PASS";
			if (bVar1 == false) {
				ppSVar6 = &" menuleave: FAIL";
			}
			System_Text_StringBuilder.Append(this.r,*ppSVar6);
			pSVar7 = this.done;
			if (pSVar7 == null) goto code_r0x02a6a98c;
			pcVar8 = (code *)pSVar7.invoke_impl;
			lVar4 = pSVar7.method_code;
			lVar5 = pSVar7.method;
		}
		(*pcVar8)(lVar4,bVar1,lVar5);
		LAB_02a6a92c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuProbe_<Leave>d__4_System_Collections_IEnumerator_Reset__);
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
private sealed class MenuProbe.<Run>d__3 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1275
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StringBuilder r; // 0x20
	public Action<bool> done; // 0x28
	private bool <ok>5__2; // 0x30
	private float <until>5__3; // 0x34
	private Leaderboard <lb>5__4; // 0x38
	private BindingFlags <bf>5__5; // 0x40
	private int <selfBtn>5__6; // 0x44
	private string[] <keys>5__7; // 0x48
	private string[] <tn>5__8; // 0x50
	private Func<bool>[] <tg>5__9; // 0x58
	private bool <m0>5__10; // 0x60
	private bool <m1>5__11; // 0x61
	private int <ch>5__12; // 0x64
	private TabletSettings.Channel <c>5__13; // 0x68
	private float <v0>5__14; // 0x6C
	private float <v1>5__15; // 0x70
	private float <saved>5__16; // 0x74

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
		System_String_o **ppSVar1;
		Il2CppType *handle;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		int iVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar7;
		System_Type_o *pSVar8;
		long *plVar9;
		uint *puVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		longlong lVar13;
		System_Object_array *args;
		long lVar14;
		System_Func_bool__o **ppSVar15;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		Il2CppObject *arg1;
		undefined8 uVar16;
		undefined1 uVar17;
		MethodInfo *extraout_x1;
		longlong lVar18;
		MethodInfo *in_x4;
		byte bVar19;
		uint uVar20;
		System_Func_bool__array *pSVar21;
		System_Func_bool__o *pSVar22;
		System_Action_bool__o *pSVar23;
		UnityEngine_Vector3_StaticFields *pUVar24;
		code *pcVar25;
		System_String_array *pSVar26;
		Wardraft_Match_Leaderboard_o **ppWVar27;
		UnityEngine_Transform_o *x_00;
		Wardraft_Match_Leaderboard_o *pWVar28;
		System_Text_StringBuilder_o *pSVar29;
		System_String_o *pSVar30;
		Wardraft_Dev_MenuProbe___c_o *pWVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		float fStack_98;
		float fStack_94;
		UnityEngine_Vector3_o UStack_90;
		float fStack_48;
		uint uStack_44;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			this._ok_5__2 = true;
			fVar32 = UnityEngine_Time.get_realtimeSinceStartup();
			this._lb_5__4 = 0x0;
			this._until_5__3 = fVar32 + 6.0;
			func_0x026009b8(&this._lb_5__4,0);
			goto code_r0x02a6ad60;
		case 1:
			this.__1__state = -1;
		code_r0x02a6ad60:
			fVar32 = UnityEngine_Time.get_realtimeSinceStartup();
			method_01 = method_00;
			if (fVar32 < this._until_5__3) {
				pWVar28 = Wardraft_Dev_MenuProbe.Board(method_00);
				ppWVar27 = &this._lb_5__4;
				*ppWVar27 = pWVar28;
				func_0x026009b8(ppWVar27,pWVar28);
				pWVar28 = *ppWVar27;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar28,null);
				if (!bVar2) {
		code_r0x02a6b848:
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				if (*ppWVar27 == null) goto code_r0x02a6c5ac;
				method_01 = 0x1;
				if ((*ppWVar27).built == false) goto code_r0x02a6b848;
			}
			pSVar29 = this.r;
			pSVar12 = Wardraft_Dev_MenuProbe.Where(method_01);
			pSVar12 = System_String.Concat("menu[",pSVar12,"]:");
			if (pSVar29 != null) {
				System_Text_StringBuilder.Append(pSVar29,pSVar12);
				pWVar28 = this._lb_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar28,null);
				if (bVar2) {
					pWVar28 = this._lb_5__4;
				}
				else {
					pWVar28 = this._lb_5__4;
					if (pWVar28 == null) goto code_r0x02a6c5ac;
					if (pWVar28.built != false) {
						if (pWVar28.open == false) {
		code_r0x02a6ae70:
							if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard.TestMenuPresses + 1;
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar5 = 4;
						}
						else {
							if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard.TestMenuPresses + 1;
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar5 = 2;
						}
						break;
					}
				}
				pSVar29 = this.r;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar28,null);
				if (pSVar29 != null) {
					ppSVar1 = &" NO BOARD";
					if (!bVar2) {
						ppSVar1 = &" NOT BUILT";
					}
					System_Text_StringBuilder.Append(pSVar29,*ppSVar1);
		code_r0x02a6c4d8:
					pSVar23 = this.done;
					if (pSVar23 != null) {
						pcVar25 = (code *)pSVar23.invoke_impl;
						lVar13 = pSVar23.method_code;
						lVar18 = pSVar23.method;
						uVar17 = 0;
		code_r0x02a6c4f0:
						(*pcVar25)(lVar13,uVar17,lVar18);
		LAB_02a6c4f4:
						return false;
					}
				}
			}
			goto code_r0x02a6c5ac;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 3;
			break;
		case 3:
			this.__1__state = -1;
			goto code_r0x02a6ae70;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 5;
			break;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 6;
			break;
		case 6:
			this.__1__state = -1;
			if ((this._lb_5__4 == null) || (pUVar6 = UnityEngine_Component.get_transform(this._lb_5__4), pUVar6 == null)) goto code_r0x02a6c5ac;
			pUVar6 = UnityEngine_Transform.Find(pUVar6,"[Leaderboard]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			x_00 = 0x0;
			if (bVar2) {
				if (pUVar6 == null) goto code_r0x02a6c5ac;
				x_00 = UnityEngine_Transform.Find(pUVar6,"Glass");
			}
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (!bVar2) goto code_r0x02a6b840;
				if ((x == null) || (pUVar7 = UnityEngine_Component.get_transform(x), pUVar7 == null)) goto code_r0x02a6c5ac;
				UVar36 = UnityEngine_Transform.get_forward(pUVar7);
				if (pUVar6 == null) goto code_r0x02a6c5ac;
				UVar37 = UnityEngine_Transform.get_position(pUVar6);
				pUVar7 = UnityEngine_Component.get_transform(x);
				if (pUVar7 == null) goto code_r0x02a6c5ac;
				UVar38 = UnityEngine_Transform.get_position(pUVar7);
				fVar32 = UVar37.x - UVar38.x;
				fVar33 = UVar37.y - UVar38.y;
				fVar35 = UVar37.z - UVar38.z;
				UStack_90.y = fVar33;
				UStack_90.x = fVar32;
				UStack_90.z = fVar35;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = SQRT(fVar35 * fVar35 + fVar32 * fVar32 + fVar33 * fVar33);
				if (fVar34 <= 1e-05) {
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar32 = (pUVar24.zeroVector).x;
					fVar33 = (pUVar24.zeroVector).y;
					fVar35 = (pUVar24.zeroVector).z;
				}
				else {
					fVar32 = fVar32 / fVar34;
					fVar33 = fVar33 / fVar34;
					fVar35 = fVar35 / fVar34;
				}
				bVar2 = 0.5 < UVar36.z * fVar35 + UVar36.x * fVar32 + UVar36.y * fVar33;
			}
			else {
		code_r0x02a6b840:
				bVar2 = false;
			}
			if (this._lb_5__4 == null) goto code_r0x02a6c5ac;
			bVar3 = 0;
			if (this._lb_5__4.open != false) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar4) {
					if ((pUVar6 == null) || (__this_00 = UnityEngine_Component.get_gameObject(pUVar6), __this_00 == null)) goto code_r0x02a6c5ac;
					bVar4 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
					if (bVar4) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar4) {
							if ((x_00 == null) || (__this_01 =  UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<Renderer>__), __this_01 == null)) goto code_r0x02a6c5ac;
							bVar4 = UnityEngine_Renderer.get_enabled(__this_01);
							if (bVar4) {
								if (this._lb_5__4 == null) goto code_r0x02a6c5ac;
								bVar3 = this._lb_5__4.open;
								goto code_r0x02a6c3d0;
							}
						}
					}
				}
				bVar3 = 0;
			}
		code_r0x02a6c3d0:
			if (this._lb_5__4 == null) goto code_r0x02a6c5ac;
			pSVar29 = this.r;
			uStack_44 = CONCAT31(uStack_44._1_3_,this._lb_5__4.open);
			pIVar11 = func_0x02600b74(bool_TypeInfo,&uStack_44);
			fStack_48 = (float)CONCAT31(fStack_48._1_3_,bVar3 & bVar2);
			arg1 = func_0x02600b74(bool_TypeInfo,&fStack_48);
			pSVar12 = System_String.Format(" open={0} drawn={1}",pIVar11,arg1);
			if (pSVar29 == null) goto code_r0x02a6c5ac;
			System_Text_StringBuilder.Append(pSVar29,pSVar12);
			if ((bVar3 & bVar2) != 0) {
				this._bf_5__5 = 0x24;
				this._selfBtn_5__6 = 1000;
				if (this._lb_5__4 == null) goto code_r0x02a6c5ac;
				bVar2 = Wardraft_Match_Leaderboard.LaserButtonPoint(this._lb_5__4,1000,&UStack_90);
				if (bVar2) {
					if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Voice_VoiceSelfMute.get_Muted();
					this._m0_5__10 = bVar2;
					bVar2 = this._ok_5__2;
					bVar4 = Wardraft_Dev_MenuProbe.Click(this._lb_5__4,this._selfBtn_5__6,this.r,"selfmute", in_x4);
					this._ok_5__2 = (bool)(bVar4 & bVar2);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 7;
					break;
				}
				pSVar29 = this.r;
				pSVar12 = " selfmute=n/a(no own row)";
				goto joined_r0x02a6b984;
			}
			goto code_r0x02a6c4d8;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo,method);
			}
			bVar2 = Wardraft_Voice_VoiceSelfMute.get_Muted();
			this._m1_5__11 = bVar2;
			bVar2 = this._ok_5__2;
			bVar4 = Wardraft_Dev_MenuProbe.Click(this._lb_5__4,this._selfBtn_5__6,this.r,"selfmute2",in_x4);
			this._ok_5__2 = (bool)(bVar4 & bVar2);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 8;
			break;
		case 8:
			this.__1__state = -1;
			if (this._m1_5__11 == this._m0_5__10) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo,method);
				}
				bVar2 = Wardraft_Voice_VoiceSelfMute.get_Muted();
				bVar2 = this._m0_5__10 == bVar2;
			}
			pSVar29 = this.r;
			this._ok_5__2 = (bool)(this._ok_5__2 & bVar2);
			ppSVar1 = &"ok";
			if (!bVar2) {
				ppSVar1 = &"BAD";
			}
			pSVar12 = System_String.Concat(" selfmute=",*ppSVar1);
		joined_r0x02a6b984:
			if (pSVar29 != null) {
				System_Text_StringBuilder.Append(pSVar29,pSVar12);
				bVar2 = this._ok_5__2;
				pWVar28 = this._lb_5__4;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar5 = Wardraft_Match_Leaderboard.get_TestSettings();
				bVar4 = Wardraft_Dev_MenuProbe.Click(pWVar28,iVar5,this.r,"settings",in_x4);
				this.__2__current = 0x0;
				this._ok_5__2 = (bool)(bVar4 & bVar2);
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 9;
				break;
			}
			goto code_r0x02a6c5ac;
		case 9:
			this.__1__state = -1;
			if (this._lb_5__4 == null) goto code_r0x02a6c5ac;
			bVar2 = this._lb_5__4.settingsPage;
			pSVar29 = this.r;
			this._ok_5__2 = (bool)(bVar2 & this._ok_5__2);
			uStack_44 = CONCAT31(uStack_44._1_3_,bVar2);
			pIVar11 = func_0x02600b74(bool_TypeInfo,&uStack_44);
			pSVar12 = System_String.Format(" settingsPage={0}",pIVar11);
			if (pSVar29 == null) goto code_r0x02a6c5ac;
			System_Text_StringBuilder.Append(pSVar29,pSVar12);
			pSVar26 = func_0x02600adc(string___TypeInfo,4);
			if (pSVar26 == null) goto code_r0x02a6c5ac;
			if ((int)pSVar26.Length == 0) goto code_r0x02a6c5b0;
			pSVar26[0] = "wd_vol_master";
			func_0x026009b8(pSVar26.m_Items);
			if ((uint)pSVar26.Length < 2) goto code_r0x02a6c5b0;
			pSVar26[1] = "wd_vol_sfx";
			func_0x026009b8(pSVar26.m_Items + 1);
			if ((uint)pSVar26.Length < 3) goto code_r0x02a6c5b0;
			pSVar26[2] = "wd_vol_voice";
			func_0x026009b8(pSVar26.m_Items + 2);
			if ((uint)pSVar26.Length < 4) goto code_r0x02a6c5b0;
			pSVar26[3] = "wd_music_vol";
			func_0x026009b8();
			this._keys_5__7 = pSVar26;
			func_0x026009b8(&this._keys_5__7,pSVar26);
			iVar5 = 0;
			this._ch_5__12 = 0;
		code_r0x02a6bc24:
			this._c_5__13 = iVar5;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = Wardraft_CargoPlane_TabletSettings.Get(iVar5);
			this._v0_5__14 = fVar32;
			this._m1_5__11 = 0.05 < fVar32;
			bVar2 = this._ok_5__2;
			pWVar28 = this._lb_5__4;
			iVar5 = this._ch_5__12;
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar32 <= 0.05) {
				iVar5 = Wardraft_Match_Leaderboard.TestPlus(iVar5);
			}
			else {
				iVar5 = Wardraft_Match_Leaderboard.TestMinus(iVar5);
			}
			pSVar29 = this.r;
			pSVar12 = System_Int32.ToString((int)this + 100);
			pSVar12 = System_String.Concat("vol",pSVar12,"a");
			bVar4 = Wardraft_Dev_MenuProbe.Click(pWVar28,iVar5,pSVar29,pSVar12,in_x4);
			this.__2__current = 0x0;
			this._ok_5__2 = bVar2 != false && bVar4;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 10;
			break;
		case 10:
			this.__1__state = -1;
			iVar5 = this._c_5__13;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			}
			fVar32 = Wardraft_CargoPlane_TabletSettings.Get(iVar5);
			uVar20 = this._ch_5__12;
			pSVar26 = this._keys_5__7;
			this._v1_5__15 = fVar32;
			if (pSVar26 != null) {
				if ((uint)pSVar26.Length <= uVar20) goto code_r0x02a6c5b0;
				fVar32 = UnityEngine_PlayerPrefs.GetFloat(pSVar26[(int)uVar20],-1.0);
				this._saved_5__16 = fVar32;
				bVar2 = this._ok_5__2;
				pWVar28 = this._lb_5__4;
				bVar4 = this._m1_5__11;
				iVar5 = this._ch_5__12;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (bVar4 == false) {
					iVar5 = Wardraft_Match_Leaderboard.TestMinus(iVar5);
				}
				else {
					iVar5 = Wardraft_Match_Leaderboard.TestPlus(iVar5);
				}
				pSVar29 = this.r;
				pSVar12 = System_Int32.ToString((int)&this._ch_5__12);
				pSVar12 = System_String.Concat("vol",pSVar12,"b");
				bVar4 = Wardraft_Dev_MenuProbe.Click(pWVar28,iVar5,pSVar29,pSVar12,in_x4);
				this.__2__current = 0x0;
				this._ok_5__2 = bVar2 != false && bVar4;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 0xb;
				break;
			}
			goto code_r0x02a6c5ac;
		case 0xb:
			this.__1__state = -1;
			iVar5 = this._c_5__13;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			}
			fVar32 = Wardraft_CargoPlane_TabletSettings.Get(iVar5);
			fVar33 = this._v1_5__15;
			if (this._m1_5__11 == false) {
				bVar2 = false;
				if (fVar32 < fVar33 + -0.099) {
					fVar35 = 0.04;
					goto code_r0x02a6b9cc;
				}
			}
			else {
				bVar2 = false;
				if ((fVar33 + 0.099 < fVar32) && (fVar33 < this._v0_5__14 + -0.04)) {
					fVar35 = -0.101;
		code_r0x02a6b9cc:
					bVar2 = false;
					if (this._v0_5__14 + fVar35 < fVar33) {
						bVar2 = ABS(this._saved_5__16 - fVar33) < 0.001;
					}
				}
			}
			pSVar29 = this.r;
			this._ok_5__2 = (bool)(this._ok_5__2 & bVar2);
			args = func_0x02600adc(object___TypeInfo,5);
			uStack_44 = this._c_5__13;
			pIVar11 =  func_0x02600b74(Wardraft_CargoPlane_TabletSettings_Channel_TypeInfo,&uStack_44);
			if (args == null) goto code_r0x02a6c5ac;
			if ((pIVar11 != null) && (lVar14 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar14 == 0)) {
		code_r0x02a6c5b4:
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			if ((int)args.Length == 0) goto code_r0x02a6c5b0;
			args[0] = pIVar11;
			func_0x026009b8(args.m_Items,pIVar11);
			fStack_48 = this._v0_5__14;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_48);
			if ((pIVar11 != null) && (lVar14 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a6c5b4;
			if ((uint)args.Length < 2) goto code_r0x02a6c5b0;
			args[1] = pIVar11;
			func_0x026009b8(args.m_Items + 1,pIVar11);
			fStack_94 = this._v1_5__15;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_94);
			if ((pIVar11 != null) && (lVar14 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a6c5b4;
			if ((uint)args.Length < 3) goto code_r0x02a6c5b0;
			args[2] = pIVar11;
			func_0x026009b8(args.m_Items + 2,pIVar11);
			fStack_98 = fVar32;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_98);
			if ((pIVar11 != null) && (lVar14 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a6c5b4;
			if ((uint)args.Length < 4) goto code_r0x02a6c5b0;
			args[3] = pIVar11;
			func_0x026009b8(args.m_Items + 3,pIVar11);
			pSVar12 = " {0}:{1:F2}->{2:F2}->{3:F2}{4}";
			ppSVar1 = &"BAD";
			if (bVar2) {
				ppSVar1 = &"";
			}
			pSVar30 = *ppSVar1;
			if ((pSVar30 != null) && (lVar14 = func_0x02600b70(pSVar30,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a6c5b4;
			if ((uint)args.Length < 5) goto code_r0x02a6c5b0;
			args[4] = pSVar30;
			func_0x026009b8(args.m_Items + 4,pSVar30);
			pSVar12 = System_String.Format(pSVar12,args);
			if (pSVar29 == null) goto code_r0x02a6c5ac;
			System_Text_StringBuilder.Append(pSVar29,pSVar12);
			fVar33 = this._v0_5__14;
			if (0.001 < ABS(fVar32 - fVar33)) {
				iVar5 = this._c_5__13;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSettings.Set(iVar5,fVar33,true);
			}
			iVar5 = this._ch_5__12 + 1;
			this._ch_5__12 = iVar5;
			if (iVar5 < 4) goto code_r0x02a6bc24;
			pSVar26 = func_0x02600adc(string___TypeInfo,4);
			if (pSVar26 == null) goto code_r0x02a6c5ac;
			if ((int)pSVar26.Length == 0) goto code_r0x02a6c5b0;
			pSVar26[0] = "music";
			func_0x026009b8(pSVar26.m_Items);
			if ((uint)pSVar26.Length < 2) goto code_r0x02a6c5b0;
			pSVar26[1] = "mic";
			func_0x026009b8(pSVar26.m_Items + 1);
			if ((uint)pSVar26.Length < 3) goto code_r0x02a6c5b0;
			pSVar26[2] = "gore";
			func_0x026009b8(pSVar26.m_Items + 2);
			if ((uint)pSVar26.Length < 4) goto code_r0x02a6c5b0;
			pSVar26[3] = "soundboard";
			func_0x026009b8();
			this._tn_5__8 = pSVar26;
			func_0x026009b8(&this._tn_5__8,pSVar26);
			pSVar21 = func_0x02600adc(System_Func<bool>___TypeInfo,4);
			if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MenuProbe_<>c_TypeInfo);
			}
			pSVar22 = Wardraft_Dev_MenuProbe_<>c.__9__3_0;
			if (pSVar22 == null) {
				if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuProbe_<>c_TypeInfo);
				}
				pWVar31 = Wardraft_Dev_MenuProbe_<>c.__9;
				pSVar22 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(pSVar22,pWVar31, (longlong)Method_Wardraft_Dev_MenuProbe_<>c_<Run>b__3_0__,null);
				ppSVar15 = &Wardraft_Dev_MenuProbe_<>c.__9__3_0;
				*ppSVar15 = pSVar22;
				func_0x026009b8(ppSVar15,pSVar22);
			}
			if (pSVar21 == null) goto code_r0x02a6c5ac;
			if ((int)pSVar21.Length == 0) goto code_r0x02a6c5b0;
			pSVar21[0] = pSVar22;
			func_0x026009b8(pSVar21.m_Items,pSVar22);
			if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar22 = Wardraft_Dev_MenuProbe_<>c.__9__3_1;
			if (pSVar22 == null) {
				if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_MenuProbe_<>c.__9;
				pSVar22 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(pSVar22,pWVar31, (longlong)Method_Wardraft_Dev_MenuProbe_<>c_<Run>b__3_1__,null);
				ppSVar15 = &Wardraft_Dev_MenuProbe_<>c.__9__3_1;
				*ppSVar15 = pSVar22;
				func_0x026009b8(ppSVar15,pSVar22);
			}
			if ((uint)pSVar21.Length < 2) goto code_r0x02a6c5b0;
			pSVar21[1] = pSVar22;
			func_0x026009b8(pSVar21.m_Items + 1,pSVar22);
			if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar22 = Wardraft_Dev_MenuProbe_<>c.__9__3_2;
			if (pSVar22 == null) {
				if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_MenuProbe_<>c.__9;
				pSVar22 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(pSVar22,pWVar31, (longlong)Method_Wardraft_Dev_MenuProbe_<>c_<Run>b__3_2__,null);
				ppSVar15 = &Wardraft_Dev_MenuProbe_<>c.__9__3_2;
				*ppSVar15 = pSVar22;
				func_0x026009b8(ppSVar15,pSVar22);
			}
			if ((uint)pSVar21.Length < 3) goto code_r0x02a6c5b0;
			pSVar21[2] = pSVar22;
			func_0x026009b8(pSVar21.m_Items + 2,pSVar22);
			if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar22 = Wardraft_Dev_MenuProbe_<>c.__9__3_3;
			if (pSVar22 == null) {
				if ((Wardraft_Dev_MenuProbe_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_MenuProbe_<>c.__9;
				pSVar22 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(pSVar22,pWVar31, (longlong)Method_Wardraft_Dev_MenuProbe_<>c_<Run>b__3_3__,null);
				ppSVar15 = &Wardraft_Dev_MenuProbe_<>c.__9__3_3;
				*ppSVar15 = pSVar22;
				func_0x026009b8(ppSVar15,pSVar22);
			}
			if ((uint)pSVar21.Length < 4) goto code_r0x02a6c5b0;
			pSVar21[3] = pSVar22;
			func_0x026009b8(pSVar21.m_Items + 3,pSVar22);
			this._tg_5__9 = pSVar21;
			func_0x026009b8(&this._tg_5__9,pSVar21);
			uVar20 = 0;
			this._ch_5__12 = 0;
			goto code_r0x02a6c1a0;
		case 0xc:
			pSVar21 = this._tg_5__9;
			this.__1__state = -1;
			if (pSVar21 != null) {
				if ((uint)pSVar21.Length <= (uint)this._ch_5__12) goto code_r0x02a6c5b0;
				pSVar22 = pSVar21[this._ch_5__12];
				if (pSVar22 != null) {
					bVar3 = (*(code *)pSVar22.invoke_impl)(pSVar22.method_code,pSVar22.method);
					this._m0_5__10 = (bool)(bVar3 & 1);
					bVar2 = this._ok_5__2;
					pWVar28 = this._lb_5__4;
					iVar5 = this._ch_5__12;
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar5 = Wardraft_Match_Leaderboard.TestToggle(iVar5);
					pSVar26 = this._tn_5__8;
					if (pSVar26 != null) {
						if ((uint)this._ch_5__12 < (uint)pSVar26.Length) {
							pSVar29 = this.r;
							pSVar12 = System_String.Concat(pSVar26[this._ch_5__12],"2");
							bVar4 = Wardraft_Dev_MenuProbe.Click(pWVar28,iVar5,pSVar29,pSVar12,in_x4);
							this.__2__current = 0x0;
							this._ok_5__2 = (bool)(bVar4 & bVar2);
							func_0x026009b8(&this.__2__current,0);
							iVar5 = 0xd;
							break;
						}
						goto code_r0x02a6c5b0;
					}
				}
			}
			goto code_r0x02a6c5ac;
		case 0xd:
			pSVar21 = this._tg_5__9;
			this.__1__state = -1;
			if (pSVar21 == null) goto code_r0x02a6c5ac;
			if ((uint)pSVar21.Length <= (uint)this._ch_5__12) goto code_r0x02a6c5b0;
			pSVar22 = pSVar21[this._ch_5__12];
			if (pSVar22 == null) goto code_r0x02a6c5ac;
			bVar3 = (*(code *)pSVar22.invoke_impl)(pSVar22.method_code,pSVar22.method);
			if (this._ch_5__12 == 2) {
				bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Owned();
				bVar2 = this._m0_5__10;
				bVar19 = this._m1_5__11;
				if (!bVar4) {
					bVar4 = bVar2 == (bool)bVar19;
					bVar19 = bVar2;
					if (bVar4) goto code_r0x02a6c100;
					goto code_r0x02a6b9a4;
				}
				if (bVar2 == (bool)bVar19) goto code_r0x02a6b9a4;
		code_r0x02a6c100:
				bVar2 = bVar19 == (bVar3 & 1);
			}
			else {
				bVar19 = this._m1_5__11;
				if (this._m0_5__10 != (bool)bVar19) goto code_r0x02a6c100;
		code_r0x02a6b9a4:
				bVar2 = false;
			}
			pSVar26 = this._tn_5__8;
			this._ok_5__2 = (bool)(this._ok_5__2 & bVar2);
			if (pSVar26 == null) goto code_r0x02a6c5ac;
			if ((uint)pSVar26.Length <= (uint)this._ch_5__12) goto code_r0x02a6c5b0;
			pSVar29 = this.r;
			ppSVar1 = &"ok";
			if (bVar2 == false) {
				ppSVar1 = &"BAD";
			}
			in_x4 = 0x0;
			pSVar12 = System_String.Concat(" ",pSVar26[this._ch_5__12], "=",*ppSVar1);
			if (pSVar29 == null) goto code_r0x02a6c5ac;
			System_Text_StringBuilder.Append(pSVar29,pSVar12);
			uVar20 = this._ch_5__12 + 1;
			this._ch_5__12 = uVar20;
			if (3 < (int)uVar20) {
				bVar2 = this._ok_5__2;
				pWVar28 = this._lb_5__4;
				if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar5 = Wardraft_Match_Leaderboard.get_TestSettings();
				bVar4 = Wardraft_Dev_MenuProbe.Click(pWVar28,iVar5,this.r,"back",in_x4);
				this.__2__current = 0x0;
				this._ok_5__2 = (bool)(bVar4 & bVar2);
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 0xe;
				break;
			}
		code_r0x02a6c1a0:
			pSVar21 = this._tg_5__9;
			if (pSVar21 != null) {
				if ((uint)pSVar21.Length <= uVar20) {
		code_r0x02a6c5b0:
					ThrowIndexOutOfRangeException();
				}
				pSVar22 = pSVar21[(int)uVar20];
				if (pSVar22 != null) {
					bVar3 = (*(code *)pSVar22.invoke_impl)(pSVar22.method_code,pSVar22.method);
					this._m1_5__11 = (bool)(bVar3 & 1);
					bVar2 = this._ok_5__2;
					pWVar28 = this._lb_5__4;
					iVar5 = this._ch_5__12;
					if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar5 = Wardraft_Match_Leaderboard.TestToggle(iVar5);
					pSVar26 = this._tn_5__8;
					if (pSVar26 != null) {
						if ((uint)this._ch_5__12 < (uint)pSVar26.Length) {
							bVar4 = Wardraft_Dev_MenuProbe.Click(pWVar28,iVar5,this.r,pSVar26[this._ch_5__12],in_x4);
							this.__2__current = 0x0;
							this._ok_5__2 = (bool)(bVar4 & bVar2);
							func_0x026009b8(&this.__2__current,0);
							iVar5 = 0xc;
							break;
						}
						goto code_r0x02a6c5b0;
					}
				}
			}
			goto code_r0x02a6c5ac;
		case 0xe:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 0xf;
			break;
		case 0xf:
			this.__1__state = -1;
			handle = Wardraft_Match_Leaderboard_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Type_TypeInfo,method);
			}
			pSVar8 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (pSVar8 != null) {
				plVar9 = (long *)(*(pSVar8.klass.vtable)._87_unknown.methodPtr) (pSVar8,"rows",this._bf_5__5, (pSVar8.klass.vtable)._87_unknown.method);
				if ((plVar9 == (long *)0x0) || (plVar9 = (long *)(**(code **)(*plVar9 + 0x2c8)) (plVar9,this._lb_5__4,*(undefined8 *)(*plVar9 + 0x2d0)), plVar9 == (long *)0x0)) {
					uStack_44 = 0xffffffff;
					plVar9 = (long *)func_0x02600b74(int_TypeInfo,&uStack_44);
					if (plVar9 == (long *)0x0) goto code_r0x02a6c5ac;
				}
				if (*(long *)(*plVar9 + 0x40) != *(long *)(int_TypeInfo + 0x40)) {
					ThrowInvalidCastException();
				}
				puVar10 = (uint *)func_0x02600b78();
				if (this._lb_5__4 != null) {
					uStack_44 = *puVar10;
					pSVar29 = this.r;
					bVar2 = this._lb_5__4.settingsPage == false;
					ppSVar1 = &"ok";
					if (0 >= (int)uStack_44 || !bVar2) {
						ppSVar1 = &"BAD";
					}
					this._ok_5__2 = (bool)(this._ok_5__2 & (0 < (int)uStack_44 && bVar2));
					pSVar12 = " back={0} rows={1}";
					pSVar30 = *ppSVar1;
					pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_44);
					pSVar12 = System_String.Format(pSVar12,pSVar30,pIVar11);
					if (pSVar29 != null) {
						System_Text_StringBuilder.Append(pSVar29,pSVar12);
						pWVar28 = this._lb_5__4;
						if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = Wardraft_Match_Leaderboard.get_TestLeave();
						if (pWVar28 != null) {
							bVar2 = Wardraft_Match_Leaderboard.LaserButtonPoint(pWVar28,iVar5,&UStack_90);
							if (this._lb_5__4 != null) {
								pSVar29 = this.r;
								ppSVar1 = &"shown";
								if (!bVar2) {
									ppSVar1 = &"MISSING";
								}
								if (this._lb_5__4.planeMode != false) {
									ppSVar1 = &"n/a";
								}
								pSVar12 = System_String.Concat(" leave=",*ppSVar1);
								if (pSVar29 != null) {
									System_Text_StringBuilder.Append(pSVar29,pSVar12);
									if (this._lb_5__4 != null) {
										if (this._lb_5__4.planeMode == false) {
											this._ok_5__2 = (bool)(bVar2 & this._ok_5__2);
										}
										if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Match_Leaderboard.TestMenuPresses = Wardraft_Match_Leaderboard.TestMenuPresses + 1;
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar5 = 0x10;
										break;
									}
								}
							}
						}
					}
				}
			}
		code_r0x02a6c5ac:
			ThrowNullReferenceException();
		case 0x10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 0x11;
			break;
		case 0x11:
			this.__1__state = -1;
			if (this._lb_5__4 == null) goto code_r0x02a6c5ac;
			bVar2 = this._lb_5__4.open;
			pSVar29 = this.r;
			this._ok_5__2 = (bool)((bVar2 ^ 1U) & this._ok_5__2);
			uStack_44 = CONCAT31(uStack_44._1_3_,bVar2) ^ 1;
			pIVar11 = func_0x02600b74(bool_TypeInfo,&uStack_44);
			pSVar12 = System_String.Format(" closed={0}",pIVar11);
			if (pSVar29 == null) goto code_r0x02a6c5ac;
			System_Text_StringBuilder.Append(pSVar29,pSVar12);
			if (this.r == null) goto code_r0x02a6c5ac;
			ppSVar1 = &" menu: FAIL";
			if (this._ok_5__2 != false) {
				ppSVar1 = &" menu: PASS";
			}
			System_Text_StringBuilder.Append(this.r,*ppSVar1);
			pSVar23 = this.done;
			if (pSVar23 == null) goto code_r0x02a6c5ac;
			uVar17 = this._ok_5__2;
			pcVar25 = (code *)pSVar23.invoke_impl;
			lVar13 = pSVar23.method_code;
			lVar18 = pSVar23.method;
			goto code_r0x02a6c4f0;
		default:
			goto LAB_02a6c4f4;
		}
		this.__1__state = iVar5;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuProbe_<Run>d__3_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public static class MenuProbe // TypeDefIndex: 1276
{
	// Methods

	private static Leaderboard Board()
	{
		bool bVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Match_Leaderboard_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_Leaderboard_TypeInfo);
		}
		this =  Wardraft_Match_Leaderboard.All;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this,  Method_System_Collections_Generic_List<Leaderboard>_GetEnumerator__);
		do {
			do {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_MoveNext__);
				x = SStack_48._current;
				if (!bVar2) {
					x = 0x0;
					goto LAB_02a69a9c;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
			} while (!bVar2);
			bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
		} while ((!bVar2) || (*(bool *)((long)x + 0x150) != bVar1));
		LAB_02a69a9c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_Dispose__);
		return x;
	}

	private static string Where()
	{
		System_String_o *pSVar1;
		System_String_o *format;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Il2CppObject *arg0;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		Wardraft_Match_MatchDirector_o *pWVar7;
		Wardraft_Match_MatchPhase_c *pWStack_68;
		undefined8 uStack_60;
		byte bStack_58;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
		pWStack_68 = CONCAT44(pWStack_68._4_4_,iVar4);
		arg0 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&pWStack_68);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
		}
		bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
		format = "{0}{1}{2}";
		pSVar6 = " code";
		pSVar1 = "";
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
		pSVar5 = "";
		if (bVar3) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
			bStack_58 = pWVar7._Phase_k__BackingField;
			pWStack_68 = Wardraft_Match_MatchPhase_TypeInfo;
			uStack_60 = 0xffffffffffffffff;
			pSVar5 = System_Enum.ToString(&pWStack_68);
			pSVar5 = System_String.Concat(" phase=",pSVar5);
		}
		if (!bVar2) {
			pSVar6 = pSVar1;
		}
		pSVar6 = System_String.Format(format,arg0,pSVar6,pSVar5);
		return pSVar6;
	}

	private static bool Click(Leaderboard lb, int button, StringBuilder r, string what)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar2;
		Il2CppObject *arg1;
		System_String_o *value;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Ray_o UStack_b8;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;
		int iStack_78;
		int iStack_74;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		iStack_74 = 0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if (lb == null) goto LAB_02a6a160;
		bVar1 = Wardraft_Match_Leaderboard.LaserButtonPoint(lb,button,&UStack_90);
		if (bVar1) {
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			fVar7 = UStack_90.z;
			if (bVar1) {
				if ((x == null) || (pUVar2 = UnityEngine_Component.get_transform(x), pUVar2 == null)) goto LAB_02a6a160;
				UVar11 = UnityEngine_Transform.get_position(pUVar2);
				fVar7 = UVar11.z;
				fVar6 = UVar11.y;
				fVar5 = UVar11.x;
			}
			else {
				fVar5 = UStack_90.x;
				fVar6 = UStack_90.y;
				pUVar2 = UnityEngine_Component.get_transform(lb);
				if (pUVar2 == null) goto LAB_02a6a160;
				UVar11 = UnityEngine_Transform.get_forward(pUVar2);
				fVar5 = fVar5 - UVar11.x;
				fVar6 = fVar6 - UVar11.y;
				fVar7 = fVar7 - UVar11.z;
			}
			fVar10 = UStack_90.z;
			fVar8 = UStack_90.x;
			fVar9 = UStack_90.y;
			fVar8 = fVar8 - fVar5;
			fVar9 = fVar9 - fVar6;
			fVar10 = fVar10 - fVar7;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar4 = SQRT(fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9);
			if (fVar4 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar3.zeroVector).x;
				fVar9 = (pUVar3.zeroVector).y;
				fVar10 = (pUVar3.zeroVector).z;
			}
			else {
				fVar8 = fVar8 / fVar4;
				fVar9 = fVar9 / fVar4;
				fVar10 = fVar10 / fVar4;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_b8.m_Direction.z = SQRT(fVar10 * fVar10 + fVar8 * fVar8 + fVar9 * fVar9);
			if (UStack_b8.m_Direction.z <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				UStack_b8.m_Direction.x = (pUVar3.zeroVector).x;
				UStack_b8.m_Direction.y = (pUVar3.zeroVector).y;
				UStack_b8.m_Direction.z = (pUVar3.zeroVector).z;
			}
			else {
				UStack_b8.m_Direction.x = fVar8 / UStack_b8.m_Direction.z;
				UStack_b8.m_Direction.y = fVar9 / UStack_b8.m_Direction.z;
				UStack_b8.m_Direction.z = fVar10 / UStack_b8.m_Direction.z;
			}
			UStack_b8.m_Origin.x = fVar5;
			UStack_b8.m_Origin.y = fVar6;
			UStack_b8.m_Origin.z = fVar7;
			bVar1 = Wardraft_Match_Leaderboard.LaserRaycast(lb,&UStack_b8,&UStack_a0,&iStack_74);
			if ((bVar1) && (iStack_74 == button)) {
				Wardraft_Match_Leaderboard.LaserPress(lb,button);
				return true;
			}
			iStack_78 = iStack_74;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_78);
			value = System_String.Format(" {0}:LASER-MISS({1})",what,arg1);
		}
		else {
			value = System_String.Concat(" ",what,":NOT-SHOWN");
		}
		if (r != null) {
			System_Text_StringBuilder.Append(r,value);
			return false;
		}
		LAB_02a6a160:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MenuProbe.<Run>d__3))]
	public static IEnumerator Run(StringBuilder r, Action<bool> done)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_MenuProbe_<Run>d__3_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = r;
		func_0x026009b8(&this[1].monitor,r);
		*(System_Action_bool__o **)&this[1].field_0x10 = done;
		func_0x026009b8(&this[1].field_0x10,done);
		return this;
	}

	[IteratorStateMachine(typeof(MenuProbe.<Leave>d__4))]
	public static IEnumerator Leave(StringBuilder r, Action<bool> done)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_MenuProbe_<Leave>d__4_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = r;
		func_0x026009b8(&this[1].monitor,r);
		*(System_Action_bool__o **)&this[1].field_0x10 = done;
		func_0x026009b8(&this[1].field_0x10,done);
		return this;
	}
}

