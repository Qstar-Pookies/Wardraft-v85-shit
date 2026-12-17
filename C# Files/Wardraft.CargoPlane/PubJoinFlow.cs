// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum PubJoinFlow.State // TypeDefIndex: 314
{
	// Fields
	public int value__; // 0x0
	public const PubJoinFlow.State Idle = 0;
	public const PubJoinFlow.State Checking = 1;
	public const PubJoinFlow.State RejoinQuestion = 2;
	public const PubJoinFlow.State Refused = 3;
	public const PubJoinFlow.State Going = 4;
}

// Namespace: 
[CompilerGenerated]
private sealed class PubJoinFlow.<>c__DisplayClass35_0 // TypeDefIndex: 315
{
	// Fields
	public PartyMode m; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <AcceptMatchmake>b__0()
	{
		System_String_o **ppSVar1;
		byte mode;
		bool bVar2;
		int iVar3;
		uint ms;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *pMVar4;
		System_String_array *values;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		undefined8 uVar7;
		undefined8 extraout_x1_04;
		undefined8 extraout_x1_05;
		MethodInfo *pMVar8;
		MethodInfo *in_x3;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_CargoPlane_RampDoor_o *pWVar12;
		Wardraft_CargoPlane_PlaneParty_o *__this_00;
		UnityEngine_ILogger_o *pUVar13;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar14;
		float fVar15;

		mode = this.m;
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar2) {
			if (__this_00 == null) {
		LAB_02cd3e44:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_PlaneParty.Pick(__this_00,mode,pMVar8);
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar2) {
				if (pWVar12 == null) goto LAB_02cd3e44;
				if ((pWVar12.open == false) && (bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_01), !bVar2)) {
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar12,null);
					if (!bVar2) {
						method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader(method_00);
						if (bVar2) {
							if (pWVar12 != null) {
								bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_02);
								pSVar5 = "request";
								if (bVar2) {
									pWVar12._IgnoredWhileMoving_k__BackingField = pWVar12._IgnoredWhileMoving_k__BackingField + 1;
									fVar15 = UnityEngine_Time.get_unscaledTime();
									pWVar12._LastIgnoredAt_k__BackingField = fVar15;
									values = func_0x02600adc(string___TypeInfo,5);
									if ((int)values.Length != 0) {
										values[0] = "[Plane] Ramp ";
										func_0x026009b8(values.m_Items);
										if (1 < (uint)values.Length) {
											values[1] = pSVar5;
											func_0x026009b8(values.m_Items + 1,pSVar5);
											if (2 < (uint)values.Length) {
												values[2] = " ignored: the ramp is ";
												func_0x026009b8(values.m_Items + 2);
												ppSVar1 = &"closing";
												if (pWVar12.open != false) {
													ppSVar1 = &"opening";
												}
												if (3 < (uint)values.Length) {
													values[3] = *ppSVar1;
													func_0x026009b8(values.m_Items + 3);
													if (4 < (uint)values.Length) {
														values[4] = " (wait until it stops).";
														func_0x026009b8();
														pSVar5 = System_String.Concat(values);
														if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Debug_TypeInfo);
														}
														goto UnityEngine_Debug__Log;
													}
												}
											}
										}
									}
									ThrowIndexOutOfRangeException();
								}
								if (pWVar12.open == true) {
									return;
								}
								bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
								if (bVar2) {
									pMVar8 = extraout_x1_00;
									bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,pMVar8);
									if (bVar2) {
										return;
									}
									bVar2 = pWVar12.open;
									ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
									pMVar8 = (ulong)ms;
									Wardraft_CargoPlane_RampDoor.SetState(pWVar12,bVar2 == false,ms,in_x3);
									Wardraft_CargoPlane_RampDoor.Broadcast(pWVar12,0,pMVar8);
									ppSVar1 = &"CLOSING";
									if (pWVar12.open != false) {
										ppSVar1 = &"OPENING";
									}
									pSVar5 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
		UnityEngine_Debug__Log:
									uVar7 = 0;
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										uVar7 = extraout_x1_05;
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar13 = UnityEngine_Debug.s_Logger;
									lVar9 = *(long *)pUVar13;
									uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
									if (uVar10 != 0) {
										piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar6 = (undefined8 *)(lVar9 + (long)(*piVar11 + 3) * 0x10 + 0x138);
												goto LAB_05438b74;
											}
											uVar10 = uVar10 - 1;
											piVar11 = piVar11 + 4;
										} while (uVar10 != 0);
									}
									puVar6 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
									(*(code *)*puVar6)(pUVar13,3,pSVar5,puVar6[1]);
									return;
								}
								pMVar8 = func_0x02600adc(byte___TypeInfo,1);
								if (pMVar8 != null) {
									pMVar8[0x20] = (MethodInfo)0x1;
									iVar3 = Wardraft_CargoPlane_RampDoor_Transport.MasterActorOrZero(pMVar8);
									pMVar4 = 0xbe;
									bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar4);
									pMVar4 = Method_System_Array_Empty<byte>__;
									if (!bVar2) {
										return;
									}
									pWVar14 = Wardraft_CargoPlane_PlaneEvents.Transport;
									if (pMVar8 == null) {
										lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
										if (lVar9 == 0) {
											func_0x025e3510(Method_System_Array_Empty<byte>__);
											lVar9 = *(long *)(pMVar4 + 0x38);
										}
										lVar9 = *(long *)(lVar9 + 0x10);
										if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
											lVar9 = func_0x025e34b4();
										}
										if (*(int *)(lVar9 + 0xe0) == 0) {
											func_0x02600b6c();
										}
										lVar9 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
										if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
											lVar9 = func_0x025e34b4();
										}
										pMVar8 = **(undefined8 **)(lVar9 + 0xb8);
									}
									lVar9 = *(long *)pWVar14;
									uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
									if (uVar10 != 0) {
										piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
										do {
											if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
												puVar6 = (undefined8 *)(lVar9 + (long)(*piVar11 + 4) * 0x10 + 0x138);
												goto LAB_02cbd2d8;
											}
											uVar10 = uVar10 - 1;
											piVar11 = piVar11 + 4;
										} while (uVar10 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(pWVar14,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
									(*(code *)*puVar6)(pWVar14,0xbe,pMVar8,iVar3,puVar6[1]);
									return;
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
			}
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PubJoinFlow.<Go>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 316
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string code; // 0x20
	public PubJoinFlow <>4__this; // 0x28
	public string session; // 0x30
	public PartyMode mode; // 0x38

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
		Wardraft_CargoPlane_PubJoinFlow_o *pWVar1;
		Wardraft_CargoPlane_Destinations_c *pWVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		Wardraft_CargoPlane_PubJoinFlow_o *__this_00;
		System_Collections_IEnumerator_o *pSVar6;
		System_String_o **ppSVar7;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *method_01;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			bVar3 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (bVar3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
				if (iVar4 == 0) {
					pSVar5 = this.session;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar7 = &Wardraft_CargoPlane_Destinations.PubTarget;
					*ppSVar7 = pSVar5;
					func_0x026009b8(ppSVar7,pSVar5);
					pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo;
					pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					pWVar8.PubTargetMode = this.mode;
					pSVar5 = "";
					if (this.code != null) {
						pSVar5 = this.code;
					}
					if ((pWVar2._2).cctor_finished == 0) {
						func_0x02600b6c(pWVar2);
						pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
					}
					pWVar8.PubTargetCode = pSVar5;
					func_0x026009b8(&pWVar8.PubTargetCode,pSVar5);
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PubJoinFlow.Set(0,"",in_x2);
					Wardraft_CargoPlane_PubJoinFlow.PickAndOpen(this.mode,method_00);
					return false;
				}
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PubJoinFlow.Set(3,"COULD NOT CHECK - TRY AGAIN",in_x2);
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			pWVar1 = this.__4__this;
			method_01 = 0x0;
			pSVar5 = System_String.Concat("PUB ",this.code);
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo);
			}
			Wardraft_CargoPlane_PubJoinFlow.Set(4,pSVar5,method_01);
			pSVar6 = Wardraft_CargoPlane_PubJoinFlow.Home(__this_00,0x0,method_01);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			this.__1__state = 1;
			return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PubJoinFlow_<Go>d__37_System_Collections_IEnumerator_Reset__);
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
private sealed class PubJoinFlow.<Home>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 317
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action then; // 0x20
	private float <until>5__2; // 0x28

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
		MethodInfo *extraout_x1;
		System_Action_o *pSVar3;
		float fVar4;

		if (1 < this.__1__state - 1U) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 == 0) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				if (Wardraft_CargoPlane_Destinations.ForceOffline == false) goto LAB_02cd4894;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			Wardraft_CargoPlane_Destinations.LeaveParty();
			bVar1 = Wardraft_CargoPlane_Destinations.ForceOffline;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (bVar1 == false) {
				Wardraft_CargoPlane_PlaneFlow.Travel(0);
			}
			else {
				Wardraft_CargoPlane_PlaneFlow.GoOnlineHome();
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar4 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
			this.__2__current = 0x0;
			this._until_5__2 = fVar4 + 30.0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		this.__1__state = -1;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.Connecting == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
				if (iVar2 != 0) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar4 = Wardraft_CargoPlane_PlaneFlow.get_ActiveTime();
					if (fVar4 < this._until_5__2) goto LAB_02cd47a4;
				}
		LAB_02cd4894:
				pSVar3 = this.then;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				}
				return false;
			}
		}
		LAB_02cd47a4:
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PubJoinFlow_<Home>d__38_System_Collections_IEnumerator_Reset__);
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
private sealed class PubJoinFlow.<Lookup>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 318
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string session; // 0x20
	public string code; // 0x28
	public bool rejoin; // 0x30
	public bool direct; // 0x31
	public PubJoinFlow <>4__this; // 0x38
	private Task<PubInfo> <t>5__2; // 0x40
	private float <until>5__3; // 0x48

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
		byte bVar1;
		byte mode;
		long lVar2;
		System_String_o *format;
		bool bVar3;
		System_Threading_Tasks_Task_PubInfo__o *pSVar4;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		System_Collections_IEnumerator_o *pSVar8;
		Wardraft_CargoPlane_PubJoinFlow_c *pWVar9;
		System_String_o *pSVar10;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		System_Func_string__string__Task_PubInfo___o *pSVar12;
		Wardraft_CargoPlane_PubJoinFlow_StaticFields *pWVar13;
		System_String_o **ppSVar14;
		int iVar15;
		System_Threading_Tasks_Task_PubInfo__o **ppSVar16;
		ulong uVar17;
		Wardraft_CargoPlane_PubJoinFlow_o *__this_00;
		System_String_o *code;
		int iVar18;
		float fVar19;
		Wardraft_CargoPlane_PubInfo_o WStack_150;
		undefined1 uStack_11c;
		undefined1 uStack_11b;
		undefined1 uStack_11a;
		byte abStack_118 [8];
		ulong uStack_110;
		System_String_o *pSStack_108;
		System_String_o *pSStack_100;
		undefined8 uStack_f8;
		int iStack_f0;
		undefined4 uStack_ec;
		undefined4 uStack_e8;
		undefined4 uStack_e4;
		undefined2 uStack_e0;
		undefined1 uStack_de;
		byte abStack_dc [4];
		ulong uStack_d8;
		undefined4 uStack_d0;
		ulong auStack_c8 [2];
		Wardraft_CargoPlane_PubInfo_o WStack_b8;
		ulong uStack_88;
		undefined4 uStack_80;
		ulong uStack_78;
		undefined4 uStack_70;
		long lStack_68;

		lVar2 = tpidr_el0;
		lStack_68 = *(long *)(lVar2 + 0x28);
		uStack_f8 = 0;
		pSStack_100 = 0x0;
		uStack_e8 = 0;
		uStack_e4 = 0;
		iStack_f0 = 0;
		uStack_ec = 0;
		pSStack_108 = 0x0;
		uStack_110 = 0;
		if ((uint)this.__1__state < 4) {
			__this_00 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				ppSVar16 = &this._t_5__2;
				*ppSVar16 = 0x0;
				this.__1__state = -1;
				func_0x026009b8(ppSVar16,0);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_CargoPlane_Destinations.PubProbe;
				if (pSVar12 == null) {
					pSVar4 = 0x0;
				}
				else {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar12 = Wardraft_CargoPlane_Destinations.PubProbe;
					}
					pSVar4 =  (**(code **)(pSVar12 + 0x18)) (*(undefined8 *)(pSVar12 + 0x40),this.session,this.code, *(undefined8 *)(pSVar12 + 0x28));
				}
				*ppSVar16 = pSVar4;
				func_0x026009b8(ppSVar16);
				fVar19 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__3 = fVar19 + 12.0;
				break;
			case 1:
				this.__1__state = -1;
				break;
			default:
				bVar3 = false;
				this.__1__state = -1;
				goto LAB_02cd51c0;
			}
			if (this._t_5__2 == null) {
		LAB_02cd4bac:
				uStack_f8 = 0;
				uStack_e8 = 0;
				uStack_e4 = 0;
				iStack_f0 = 0;
				uStack_ec = 0;
				pSStack_108 = 0x0;
				uStack_110 = 0;
				pSStack_100 = "";
				if (this.code != null) {
					pSStack_100 = this.code;
				}
				func_0x026009b8(&pSStack_100);
				WStack_b8._36_8_ = CONCAT44(uStack_e8,uStack_ec);
				uVar17 = uStack_110;
				pSVar10 = pSStack_108;
				code = pSStack_100;
				iVar15 = uStack_f8._4_4_;
				iVar18 = iStack_f0;
				auStack_c8[1]._0_4_ = uStack_e4;
				abStack_118._0_2_ = uStack_f8._1_2_;
				abStack_118[2] = uStack_f8._3_1_;
				mode = (byte)uStack_f8;
			}
			else {
				bVar3 = System_Threading_Tasks_Task.get_IsCompleted(this._t_5__2);
				if ((!bVar3) && (fVar19 = UnityEngine_Time.get_realtimeSinceStartup(), fVar19 < this._until_5__3)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					bVar3 = true;
					this.__1__state = 1;
					goto LAB_02cd51c0;
				}
				if ((this._t_5__2 == null) || (bVar3 = System_Threading_Tasks_Task.get_IsCompleted(this._t_5__2), !bVar3)) goto LAB_02cd4bac;
				if (this._t_5__2 == null) goto LAB_02cd5268;
				bVar3 = System_Threading_Tasks_Task.get_IsFaulted(this._t_5__2);
				if (bVar3) goto LAB_02cd4bac;
				if (this._t_5__2 == null) goto LAB_02cd5268;
				System_Threading_Tasks_Task<PubInfo>.get_Result(&WStack_b8,this._t_5__2, Method_System_Threading_Tasks_Task<PubInfo>_get_Result__);
				pSVar10 = CONCAT44(WStack_b8.session._4_4_,WStack_b8.session._0_4_);
				uVar17 = WStack_b8._0_8_;
				code = WStack_b8.code;
				iVar15 = WStack_b8.players;
				iVar18 = WStack_b8.maxPlayers;
				auStack_c8[1]._0_4_ = WStack_b8._44_4_;
				abStack_118._0_2_ = WStack_b8._25_2_;
				abStack_118[2] = WStack_b8._27_1_;
				mode = WStack_b8.mode;
			}
			abStack_118._4_2_ = abStack_118._0_2_;
			abStack_118[6] = abStack_118[2];
			uStack_e0 = abStack_118._0_2_;
			uStack_de = abStack_118[2];
			auStack_c8[0] = WStack_b8._36_8_;
			uStack_88 = WStack_b8._36_8_;
			uStack_80 = (undefined4)auStack_c8[1];
			uStack_78 = WStack_b8._36_8_;
			uStack_70 = (undefined4)auStack_c8[1];
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uStack_11c = abStack_118[0];
			uStack_11b = abStack_118[1];
			uStack_11a = abStack_118[2];
			uStack_d8 = auStack_c8[0];
			uStack_d0 = (undefined4)auStack_c8[1];
			abStack_dc[2] = uStack_11a;
			abStack_dc[0] = uStack_11c;
			abStack_dc[1] = uStack_11b;
			WStack_b8._0_8_ = uStack_d8;
			WStack_b8.session._0_4_ = uStack_d0;
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
			pWVar13 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo.static_fields;
			*(ulong *)&pWVar13._Last_k__BackingField = uVar17;
			(pWVar13._Last_k__BackingField).session = pSVar10;
			(pWVar13._Last_k__BackingField).code = code;
			(pWVar13._Last_k__BackingField).mode = mode;
			(pWVar13._Last_k__BackingField).players = iVar15;
			(pWVar13._Last_k__BackingField).maxPlayers = iVar18;
			(pWVar13._Last_k__BackingField).field_0x1b = abStack_dc[2];
			(pWVar13._Last_k__BackingField).field_0x19 = abStack_dc[0];
			(pWVar13._Last_k__BackingField).field_0x1a = abStack_dc[1];
			*(undefined4 *)&(pWVar13._Last_k__BackingField).field_0x2c = WStack_b8.session._0_4_;
			(pWVar13._Last_k__BackingField).open = (bool)WStack_b8.status;
			*(undefined3 *)&(pWVar13._Last_k__BackingField).field_0x25 = WStack_b8._1_3_;
			(pWVar13._Last_k__BackingField).phase = WStack_b8._4_4_;
			func_0x026009b8(&(pWVar9.static_fields._Last_k__BackingField).session,0);
			args = func_0x02600adc(object___TypeInfo,6);
			format = "[Pub] {0}: {1} ('{2}', {3}, {4}/{5}).";
			pSVar7 = "rejoin check";
			if (this.rejoin == false) {
				pSVar7 = System_String.Concat("code ",this.code);
			}
			if (args == null) goto LAB_02cd5268;
			if ((pSVar7 != null) && (lVar5 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02cd525c:
				uVar11 = func_0x02600cac();
				FUN_02600b5c(uVar11,0);
			}
			if ((int)args.Length == 0) {
		LAB_02cd5258:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pSVar7;
			func_0x026009b8(args.m_Items,pSVar7);
			abStack_dc[0] = (byte)uVar17;
			pIVar6 = func_0x02600b74(Wardraft_CargoPlane_PubStatus_TypeInfo,abStack_dc);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02cd525c;
			if ((uint)args.Length < 2) goto LAB_02cd5258;
			args[1] = pIVar6;
			func_0x026009b8(args.m_Items + 1,pIVar6);
			if ((pSVar10 != null) && (lVar5 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02cd525c;
			if ((uint)args.Length < 3) goto LAB_02cd5258;
			args[2] = pSVar10;
			func_0x026009b8(args.m_Items + 2,pSVar10);
			abStack_118[0] = mode;
			pIVar6 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_118);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02cd525c;
			if ((uint)args.Length < 4) goto LAB_02cd5258;
			args[3] = pIVar6;
			func_0x026009b8(args.m_Items + 3,pIVar6);
			WStack_b8._0_4_ = iVar15;
			pIVar6 = func_0x02600b74(int_TypeInfo,&WStack_b8);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02cd525c;
			if ((uint)args.Length < 5) goto LAB_02cd5258;
			args[4] = pIVar6;
			func_0x026009b8(args.m_Items + 4,pIVar6);
			auStack_c8[0] = CONCAT44(auStack_c8[0]._4_4_,iVar18);
			pIVar6 = func_0x02600b74(int_TypeInfo,auStack_c8);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02cd525c;
			if ((uint)args.Length < 6) goto LAB_02cd5258;
			args[5] = pIVar6;
			func_0x026009b8(args.m_Items + 5,pIVar6);
			method_02 = 0x0;
			pSVar7 = System_String.Format(format,args);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar7);
			if (this.rejoin == false) {
				if ((uVar17 & 0xff) == 1) {
					if (__this_00 == null) {
		LAB_02cd5268:
						ThrowNullReferenceException();
					}
					pSVar8 = Wardraft_CargoPlane_PubJoinFlow.Go(__this_00,pSVar10,mode,code,in_x4);
					this.__2__current = pSVar8;
					func_0x026009b8(&this.__2__current,pSVar8);
					this.__1__state = 3;
		LAB_02cd5064:
					bVar3 = true;
					goto LAB_02cd51c0;
				}
				bVar1 = mode;
				if (mode == 0) {
					bVar1 = 1;
				}
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PubJoinFlow._OfferMode_k__BackingField = bVar1;
				if ((Wardraft_CargoPlane_PubCodes_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_CargoPlane_PubCodes.Refusal((byte)uVar17,mode,method_02);
		LAB_02cd5174:
				iVar15 = 3;
			}
			else {
				auStack_c8[0] = CONCAT62(CONCAT51(auStack_c8[0]._3_5_,uStack_de),uStack_e0);
				WStack_b8._0_8_ = uStack_78;
				WStack_b8.session._0_4_ = uStack_70;
				method_00 = extraout_x1;
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				WStack_150._25_2_ = (undefined2)auStack_c8[0];
				WStack_150._27_1_ = auStack_c8[0]._2_1_;
				WStack_150.open = (bool)WStack_b8.status;
				WStack_150._37_3_ = WStack_b8._1_3_;
				WStack_150.phase = WStack_b8._4_4_;
				WStack_150._44_4_ = WStack_b8.session._0_4_;
				WStack_150._0_8_ = uVar17;
				WStack_150.session = pSVar10;
				WStack_150.code = code;
				WStack_150.mode = mode;
				WStack_150.players = iVar15;
				WStack_150.maxPlayers = iVar18;
				bVar3 = Wardraft_CargoPlane_PubJoinFlow.RejoinPossible(&WStack_150,method_00);
				if (!bVar3) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.LastPubOffer = false;
					bVar3 = this.direct;
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (bVar3 == false) {
						Wardraft_CargoPlane_PubJoinFlow.Set(0,"",method_02);
						Wardraft_CargoPlane_PubJoinFlow.PickAndOpen(2,method_01);
						goto LAB_02cd51bc;
					}
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PubJoinFlow._OfferMode_k__BackingField = 2;
					pSVar10 = "LAST GAME IS OVER";
					goto LAB_02cd5174;
				}
				if (this.direct != false) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_00 == null) goto LAB_02cd5268;
					pSVar8 = Wardraft_CargoPlane_PubJoinFlow.Go(__this_00, Wardraft_CargoPlane_Destinations.LastPubSession,2,Wardraft_CargoPlane_Destinations.LastPubCode,in_x4);
					this.__2__current = pSVar8;
					func_0x026009b8(&this.__2__current,pSVar8);
					this.__1__state = 2;
					goto LAB_02cd5064;
				}
				pWVar9 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				pSVar10 = Wardraft_CargoPlane_PubJoinFlow.OfferKey(pWVar9);
				ppSVar14 = &Wardraft_CargoPlane_PubJoinFlow.askedFor;
				*ppSVar14 = pSVar10;
				func_0x026009b8(ppSVar14,pSVar10);
				iVar15 = 2;
				pSVar10 = "REJOIN LAST GAME?";
			}
			Wardraft_CargoPlane_PubJoinFlow.Set(iVar15,pSVar10,method_02);
		}
		LAB_02cd51bc:
		bVar3 = false;
		LAB_02cd51c0:
		if (*(long *)(lVar2 + 0x28) != lStack_68) {
			FUN_05699c00();
		}
		return bVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_CargoPlane_PubJoinFlow_<Lookup>d__32_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class PubJoinFlow : MonoBehaviour // TypeDefIndex: 319
{
	// Fields
	[CompilerGenerated]
	private static PubJoinFlow.State <Phase>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <Message>k__BackingField; // 0x8
	[CompilerGenerated]
	private static PartyMode <OfferMode>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x14
	[CompilerGenerated]
	private static PubInfo <Last>k__BackingField; // 0x18
	private static PubJoinFlow instance; // 0x48
	private static string askedFor; // 0x50

	// Properties
	public static PubJoinFlow.State Phase { get; set; }
	public static string Message { get; set; }
	public static PartyMode OfferMode { get; set; }
	public static int Version { get; set; }
	public static PubInfo Last { get; set; }

	// Methods

	[CompilerGenerated]
	public static PubJoinFlow.State get_Phase()
	{
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Phase(PubJoinFlow.State value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
		}
		Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_Message()
	{
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Message(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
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
	public static PartyMode get_OfferMode()
	{
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PubJoinFlow._OfferMode_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_OfferMode(PartyMode value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
		}
		Wardraft_CargoPlane_PubJoinFlow._OfferMode_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
		}
		Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static PubInfo get_Last()
	{
		int iVar1;
		undefined4 uVar2;
		int iVar3;
		bool bVar4;
		undefined3 uVar5;
		undefined3 uVar6;
		int iVar7;
		byte bVar8;
		undefined7 uVar9;
		Wardraft_CargoPlane_PubJoinFlow_StaticFields *pWVar10;
		System_String_o *pSVar11;
		System_String_o *pSVar12;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo.static_fields;
		iVar1 = (pWVar10._Last_k__BackingField).phase;
		uVar2 = *(undefined4 *)&(pWVar10._Last_k__BackingField).field_0x2c;
		iVar3 = (pWVar10._Last_k__BackingField).maxPlayers;
		bVar4 = (pWVar10._Last_k__BackingField).open;
		uVar5 = *(undefined3 *)&(pWVar10._Last_k__BackingField).field_0x25;
		uVar6 = *(undefined3 *)&(pWVar10._Last_k__BackingField).field_0x19;
		iVar7 = (pWVar10._Last_k__BackingField).players;
		pSVar11 = (pWVar10._Last_k__BackingField).code;
		pSVar12 = (pWVar10._Last_k__BackingField).session;
		bVar8 = (pWVar10._Last_k__BackingField).status;
		uVar9 = *(undefined7 *)&(pWVar10._Last_k__BackingField).field_0x1;
		__return_storage_ptr__.mode = (pWVar10._Last_k__BackingField).mode;
		*(undefined3 *)&__return_storage_ptr__.field_0x19 = uVar6;
		__return_storage_ptr__.players = iVar7;
		__return_storage_ptr__.code = pSVar11;
		__return_storage_ptr__.phase = iVar1;
		*(undefined4 *)&__return_storage_ptr__.field_0x2c = uVar2;
		__return_storage_ptr__.maxPlayers = iVar3;
		__return_storage_ptr__.open = bVar4;
		*(undefined3 *)&__return_storage_ptr__.field_0x25 = uVar5;
		__return_storage_ptr__.session = pSVar12;
		__return_storage_ptr__.status = bVar8;
		*(undefined7 *)&__return_storage_ptr__.field_0x1 = uVar9;
		return;
	}

	[CompilerGenerated]
	private static void set_Last(PubInfo value)
	{
		System_String_o **ppSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		int iVar5;
		undefined4 uVar6;
		int iVar7;
		undefined3 uVar8;
		byte bVar9;
		undefined3 uVar10;
		int iVar11;
		byte bVar12;
		undefined7 uVar13;
		Wardraft_CargoPlane_PubJoinFlow_c *pWVar14;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PubJoinFlow_StaticFields *pWVar15;
		System_String_o *pSVar16;
		System_String_o *pSVar17;

		bVar9 = value.mode;
		uVar10 = *(undefined3 *)&value.field_0x19;
		iVar11 = value.players;
		pSVar16 = value.code;
		iVar5 = value.phase;
		uVar6 = *(undefined4 *)&value.field_0x2c;
		iVar7 = value.maxPlayers;
		bVar4 = value.open;
		uVar8 = *(undefined3 *)&value.field_0x25;
		pSVar17 = value.session;
		bVar12 = value.status;
		uVar13 = *(undefined7 *)&value.field_0x1;
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
		}
		pWVar14 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
		pWVar15 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo.static_fields;
		(pWVar15._Last_k__BackingField).phase = iVar5;
		*(undefined4 *)&(pWVar15._Last_k__BackingField).field_0x2c = uVar6;
		(pWVar15._Last_k__BackingField).maxPlayers = iVar7;
		(pWVar15._Last_k__BackingField).open = bVar4;
		*(undefined3 *)&(pWVar15._Last_k__BackingField).field_0x25 = uVar8;
		(pWVar15._Last_k__BackingField).mode = bVar9;
		*(undefined3 *)&(pWVar15._Last_k__BackingField).field_0x19 = uVar10;
		(pWVar15._Last_k__BackingField).players = iVar11;
		(pWVar15._Last_k__BackingField).code = pSVar16;
		(pWVar15._Last_k__BackingField).session = pSVar17;
		(pWVar15._Last_k__BackingField).status = bVar12;
		*(undefined7 *)&(pWVar15._Last_k__BackingField).field_0x1 = uVar13;
		ppSVar1 = &(pWVar14.static_fields._Last_k__BackingField).session;
		if (iRam0000000006032b30 != 0) {
			puVar2 = (ulong *)(((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
				if (bVar4) {
					*puVar2 = *puVar2 | 1L << ((ulong)ppSVar1 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	private static PubJoinFlow Get()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Wardraft_CargoPlane_PubJoinFlow_o **ppWVar2;
		Wardraft_CargoPlane_PubJoinFlow_o *pWVar3;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_CargoPlane_PubJoinFlow.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[PubJoinFlow]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pWVar3 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<PubJoinFlow>__);
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo);
			}
			ppWVar2 = &Wardraft_CargoPlane_PubJoinFlow.instance;
			*ppWVar2 = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		return Wardraft_CargoPlane_PubJoinFlow.instance;
	}

	private static void Set(PubJoinFlow.State s, string msg)
	{
		System_String_o *pSVar1;
		int iVar2;
		System_String_o **ppSVar3;
		uint uVar4;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = (Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished;
		if (uVar4 == 0) {
			func_0x02600b6c();
			uVar4 = (Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField = s;
		pSVar1 = "";
		if (msg != null) {
			pSVar1 = msg;
		}
		if (uVar4 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
		*ppSVar3 = pSVar1;
		func_0x026009b8(ppSVar3,pSVar1);
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField;
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField = iVar2 + 1;
		return;
	}

	private static string OfferKey()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		bool bVar6;
		System_String_o *pSVar7;
		float in_s0;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			in_s0 = (float)func_0x02600b6c();
		}
		pSVar7 = Wardraft_CargoPlane_Destinations.LastPubSession;
		pSVar2 = System_Single.ToString(in_s0, &Wardraft_CargoPlane_Destinations. RejoinDeadline,"F0");
		pSVar3 = "@";
		pSVar5 = "@";
		pSVar4 = pSVar2;
		if (((((pSVar7 != null) && (pSVar7._stringLength != 0)) && (pSVar5 = pSVar7, "@" != null)) && (("@"._stringLength != 0 && (pSVar4 = "@", pSVar2 != null)))) && (pSVar2._stringLength != 0)) {
			pSVar4 =  func_0x026167fc("@"._stringLength + pSVar7._stringLength + pSVar2._stringLength);
			FUN_049b0c54(pSVar4,0,pSVar7);
			FUN_049b0c54(pSVar4,pSVar7._stringLength,pSVar3);
			FUN_049b0c54(pSVar4,pSVar3._stringLength + pSVar7._stringLength,pSVar2);
			return pSVar4;
		}
		if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
			bVar6 = true;
		}
		else {
			bVar6 = false;
		}
		if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
			pSVar4 = pSVar5;
			if (bVar6) {
				pSVar4 = string.Empty;
			}
		}
		else if (!bVar6) {
			iVar1 = pSVar5._stringLength;
			pSVar3 = func_0x026167fc(pSVar4._stringLength + iVar1);
			FUN_049b0c54(pSVar3,0,pSVar5);
			FUN_049b0c54(pSVar3,iVar1,pSVar4);
			pSVar4 = pSVar3;
		}
		return pSVar4;
	}

	private void Update()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		System_String_array *values;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_Destination_c *pWStack_48;
		undefined8 uStack_40;
		int iStack_38;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 2) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		bVar2 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
		if (bVar2) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar3 == 0) {
				return;
			}
		}
		values = func_0x02600adc(string___TypeInfo,5);
		if ((int)values.Length != 0) {
			values[0] = "[Pub] the REJOIN question no longer applies (offer ";
			func_0x026009b8();
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
			ppSVar1 = &"valid";
			if (!bVar2) {
				ppSVar1 = &"ended";
			}
			if (1 < (uint)values.Length) {
				values[1] = *ppSVar1;
				func_0x026009b8(values.m_Items + 1);
				if (2 < (uint)values.Length) {
					values[2] = ", ";
					func_0x026009b8();
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iStack_38 = Wardraft_CargoPlane_Destinations.get_Current();
					pWStack_48 = Wardraft_CargoPlane_Destination_TypeInfo;
					uStack_40 = 0xffffffffffffffff;
					pSVar4 = System_Enum.ToString(&pWStack_48);
					if (3 < (uint)values.Length) {
						values[3] = pSVar4;
						func_0x026009b8(values.m_Items + 3,pSVar4);
						if (4 < (uint)values.Length) {
							values[4] = "): cleared.";
							func_0x026009b8();
							pSVar4 = System_String.Concat(values);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar4);
							if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_CargoPlane_PubJoinFlow.Set(0,"",in_x2);
							return;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static void StartCode(string code)
	{
		Wardraft_CargoPlane_PubJoinFlow_c *method_00;
		Wardraft_CargoPlane_PubJoinFlow_o *this;
		System_String_o *msg;
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *method_01;
		MethodInfo *in_x5;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 1) {
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PubJoinFlow_TypeInfo,method);
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 4) {
				method_00 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				this = Wardraft_CargoPlane_PubJoinFlow.Get(method_00);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				Wardraft_CargoPlane_Destinations.ClearPubTarget();
				method_01 = "...";
				msg = System_String.Concat("CHECKING PUB ",code,"...");
				Wardraft_CargoPlane_PubJoinFlow.Set(1,msg,method_01);
				if (this != null) {
					pSVar1 = Wardraft_CargoPlane_PubJoinFlow.Lookup(this,0x0,code,false,false,in_x5);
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
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static bool TapMode(PartyMode mode)
	{
		bool bVar1;
		Wardraft_CargoPlane_PubJoinFlow_c *pWVar2;
		System_String_o *b;
		Wardraft_CargoPlane_PubJoinFlow_o *this;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_CargoPlane_PubJoinFlow_StaticFields *pWVar3;
		System_String_o *a;

		if (mode == 2) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.PubProbe != null) {
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 1) {
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo.static_fields;
						if (pWVar3._Phase_k__BackingField != 4) {
							pWVar2 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
							if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
								pWVar2 = func_0x02600b6c();
								pWVar3 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo.static_fields;
							}
							a = pWVar3.askedFor;
							b = Wardraft_CargoPlane_PubJoinFlow.OfferKey(pWVar2);
							method_00 = 0x0;
							bVar1 = System_String.op_Equality(a,b);
							if (bVar1) {
								return false;
							}
							pWVar2 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
							if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
								pWVar2 = func_0x02600b6c();
							}
							this = Wardraft_CargoPlane_PubJoinFlow.Get(pWVar2);
							Wardraft_CargoPlane_PubJoinFlow.Set(1,"CHECKING LAST GAME...",method_00);
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							routine = Wardraft_CargoPlane_PubJoinFlow.Lookup(this,Wardraft_CargoPlane_Destinations. LastPubSession,0x0,true,false,in_x5);
							UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
							return true;
						}
					}
					return true;
				}
			}
		}
		return false;
	}

	public static bool StartRejoin()
	{
		bool bVar1;
		Wardraft_CargoPlane_PubJoinFlow_c *method_00;
		Wardraft_CargoPlane_PubJoinFlow_o *this;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *in_x2;
		MethodInfo *in_x5;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
		if (bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.PubProbe != null) {
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 1) {
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 4) {
						method_00 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
						if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						this = Wardraft_CargoPlane_PubJoinFlow.Get(method_00);
						Wardraft_CargoPlane_PubJoinFlow.Set(1,"CHECKING LAST GAME...",in_x2);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (this != null) {
							routine = Wardraft_CargoPlane_PubJoinFlow.Lookup(this,Wardraft_CargoPlane_Destinations. LastPubSession,0x0,true,true,in_x5);
							UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
							return true;
						}
						ThrowNullReferenceException();
					}
				}
				return true;
			}
		}
		return false;
	}

	private static bool RejoinPossible(PubInfo info)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar2;
		float fVar3;

		if (((info.mode != 2) || (((info.status < 4 && (info.status != 1)) || ((info.open & 1U) == 0)))) || (info.phase != 2)) {
			return false;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_02;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		if (pWVar2.LastPubOffer != false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
				pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			if (pWVar2.LastPubMode == 2) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				bVar1 = System_String.IsNullOrEmpty(pWVar2.LastPubSession);
				if (!bVar1) {
					fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					return fVar3 < Wardraft_CargoPlane_Destinations.RejoinDeadline;
				}
			}
		}
		return false;
	}

	private IEnumerator Lookup(string session, string code, bool rejoin)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PubJoinFlow_<Lookup>d__32_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		__this_00[1].monitor = session;
		func_0x026009b8(&__this_00[1].monitor,session);
		*(System_String_o **)&__this_00[1].field_0x10 = code;
		func_0x026009b8(&__this_00[1].field_0x10,code);
		*(bool *)&__this_00[2].klass = rejoin;
		*(undefined1 *)((long)&__this_00[2].klass + 1) = 0;
		return __this_00;
	}

	[IteratorStateMachine(typeof(PubJoinFlow.<Lookup>d__32))]
	private IEnumerator Lookup(string session, string code, bool rejoin, bool direct)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PubJoinFlow_<Lookup>d__32_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		__this_00[1].monitor = session;
		func_0x026009b8(&__this_00[1].monitor,session);
		*(System_String_o **)&__this_00[1].field_0x10 = code;
		func_0x026009b8(&__this_00[1].field_0x10,code);
		*(bool *)&__this_00[2].klass = rejoin;
		*(bool *)((long)&__this_00[2].klass + 1) = direct;
		return __this_00;
	}

	public static void AcceptRejoin()
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		bool bVar3;
		int iVar4;
		System_String_o **ppSVar5;
		Wardraft_CargoPlane_PubJoinFlow_c *method_00;
		Wardraft_CargoPlane_PubJoinFlow_o *method_01;
		Wardraft_CargoPlane_PubJoinFlow_o *this;
		System_Collections_IEnumerator_o *pSVar6;
		ulong uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		MethodInfo *in_x4;
		uint uVar10;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar11;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField == 2) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_CargoPlane_Destinations.get_RejoinOfferValid();
			if (bVar3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
				if (iVar4 == 0) {
					method_00 = Wardraft_CargoPlane_PubJoinFlow_TypeInfo;
					if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					method_01 = Wardraft_CargoPlane_PubJoinFlow.Get(method_00);
					this = Wardraft_CargoPlane_PubJoinFlow.Get(method_01);
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
					}
					if (this != null) {
						pWVar11 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
						pSVar6 = Wardraft_CargoPlane_PubJoinFlow.Go(this,pWVar11.LastPubSession,pWVar11.LastPubMode, pWVar11.LastPubCode,in_x4);
						if (method_01 != null) {
							if (pSVar6 == null) {
								func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
								uVar8 = func_0x02600c80();
								uVar9 = func_0x02600a20(&"routine is null");
								FUN_04b526d4(uVar8,uVar9,0);
							}
							else {
								if (pcRam0000000005e1aed0 == (code *)0x0) {
									pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
								}
								uVar7 = (*pcRam0000000005e1aed0)(method_01);
								if ((uVar7 & 1) != 0) {
									if (pcRam0000000005e1aee0 == (code *)0x0) {
										pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
									}
									(*pcRam0000000005e1aee0)(method_01,pSVar6);
									return;
								}
								func_0x02600a20(&System_ArgumentException_TypeInfo);
								uVar8 = func_0x02600c80();
								uVar9 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
								FUN_04aa56bc(uVar8,uVar9,0);
							}
							uVar9 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
							FUN_02600b5c(uVar8,uVar9);
						}
					}
					ThrowNullReferenceException();
				}
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = "";
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar10 = (Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished;
			if (uVar10 == 0) {
				func_0x02600b6c();
				uVar10 = (Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished;
			}
			Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField = 0;
			pSVar1 = "";
			if (pSVar2 != null) {
				pSVar1 = pSVar2;
			}
			if (uVar10 == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar5 = &Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
			*ppSVar5 = pSVar1;
			func_0x026009b8(ppSVar5,pSVar1);
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField;
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField = iVar4 + 1;
			return;
		}
		return;
	}

	public static void DeclineRejoin()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		uint ms;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *pMVar4;
		System_String_array *values;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar7;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		MethodInfo *in_x2;
		MethodInfo *pMVar8;
		MethodInfo *in_x3;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_CargoPlane_RampDoor_o *pWVar12;
		Wardraft_CargoPlane_PlaneParty_o *this;
		UnityEngine_ILogger_o *pUVar13;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar14;
		float fVar15;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 2) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.LastPubOffer = false;
		Wardraft_CargoPlane_Destinations.ClearPubTarget();
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PubJoinFlow.Set(0,"",in_x2);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar2) {
			if (this == null) {
		LAB_02cd3e44:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_PlaneParty.Pick(this,2,pMVar8);
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar2) {
				if (pWVar12 == null) goto LAB_02cd3e44;
				if ((pWVar12.open == false) && (bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_01), !bVar2)) {
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar12,null);
					if (!bVar2) {
						method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader(method_00);
						if (bVar2) {
							if (pWVar12 != null) {
								bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_02);
								pSVar5 = "request";
								if (bVar2) {
									pWVar12._IgnoredWhileMoving_k__BackingField = pWVar12._IgnoredWhileMoving_k__BackingField + 1;
									fVar15 = UnityEngine_Time.get_unscaledTime();
									pWVar12._LastIgnoredAt_k__BackingField = fVar15;
									values = func_0x02600adc(string___TypeInfo,5);
									if ((int)values.Length != 0) {
										values[0] = "[Plane] Ramp ";
										func_0x026009b8(values.m_Items);
										if (1 < (uint)values.Length) {
											values[1] = pSVar5;
											func_0x026009b8(values.m_Items + 1,pSVar5);
											if (2 < (uint)values.Length) {
												values[2] = " ignored: the ramp is ";
												func_0x026009b8(values.m_Items + 2);
												ppSVar1 = &"closing";
												if (pWVar12.open != false) {
													ppSVar1 = &"opening";
												}
												if (3 < (uint)values.Length) {
													values[3] = *ppSVar1;
													func_0x026009b8(values.m_Items + 3);
													if (4 < (uint)values.Length) {
														values[4] = " (wait until it stops).";
														func_0x026009b8();
														pSVar5 = System_String.Concat(values);
														if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Debug_TypeInfo);
														}
														goto UnityEngine_Debug__Log;
													}
												}
											}
										}
									}
									ThrowIndexOutOfRangeException();
								}
								if (pWVar12.open == true) {
									return;
								}
								bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
								if (bVar2) {
									pMVar8 = extraout_x1;
									bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,pMVar8);
									if (bVar2) {
										return;
									}
									bVar2 = pWVar12.open;
									ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
									pMVar8 = (ulong)ms;
									Wardraft_CargoPlane_RampDoor.SetState(pWVar12,bVar2 == false,ms,in_x3);
									Wardraft_CargoPlane_RampDoor.Broadcast(pWVar12,0,pMVar8);
									ppSVar1 = &"CLOSING";
									if (pWVar12.open != false) {
										ppSVar1 = &"OPENING";
									}
									pSVar5 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
		UnityEngine_Debug__Log:
									uVar7 = 0;
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										uVar7 = extraout_x1_02;
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar13 = UnityEngine_Debug.s_Logger;
									lVar9 = *(long *)pUVar13;
									uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
									if (uVar10 != 0) {
										piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar6 = (undefined8 *)(lVar9 + (long)(*piVar11 + 3) * 0x10 + 0x138);
												goto LAB_05438b74;
											}
											uVar10 = uVar10 - 1;
											piVar11 = piVar11 + 4;
										} while (uVar10 != 0);
									}
									puVar6 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
									(*(code *)*puVar6)(pUVar13,3,pSVar5,puVar6[1]);
									return;
								}
								pMVar8 = func_0x02600adc(byte___TypeInfo,1);
								if (pMVar8 != null) {
									pMVar8[0x20] = (MethodInfo)0x1;
									iVar3 = Wardraft_CargoPlane_RampDoor_Transport.MasterActorOrZero(pMVar8);
									pMVar4 = 0xbe;
									bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar4);
									pMVar4 = Method_System_Array_Empty<byte>__;
									if (!bVar2) {
										return;
									}
									pWVar14 = Wardraft_CargoPlane_PlaneEvents.Transport;
									if (pMVar8 == null) {
										lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
										if (lVar9 == 0) {
											func_0x025e3510(Method_System_Array_Empty<byte>__);
											lVar9 = *(long *)(pMVar4 + 0x38);
										}
										lVar9 = *(long *)(lVar9 + 0x10);
										if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
											lVar9 = func_0x025e34b4();
										}
										if (*(int *)(lVar9 + 0xe0) == 0) {
											func_0x02600b6c();
										}
										lVar9 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
										if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
											lVar9 = func_0x025e34b4();
										}
										pMVar8 = **(undefined8 **)(lVar9 + 0xb8);
									}
									lVar9 = *(long *)pWVar14;
									uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
									if (uVar10 != 0) {
										piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
										do {
											if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
												puVar6 = (undefined8 *)(lVar9 + (long)(*piVar11 + 4) * 0x10 + 0x138);
												goto LAB_02cbd2d8;
											}
											uVar10 = uVar10 - 1;
											piVar11 = piVar11 + 4;
										} while (uVar10 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(pWVar14,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
									(*(code *)*puVar6)(pWVar14,0xbe,pMVar8,iVar3,puVar6[1]);
									return;
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
			}
		}
		return;
	}

	public static void AcceptMatchmake()
	{
		Il2CppObject *this;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PubJoinFlow_o *method_01;
		Wardraft_CargoPlane_PubJoinFlow_o *pWVar1;
		System_Action_o *__this_00;
		Wardraft_CargoPlane_PubJoinFlow_o *__this_01;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *in_x2;
		MethodInfo *method_02;

		this =  func_0x02600c80(Wardraft_CargoPlane_PubJoinFlow_<>c__DisplayClass35_0_TypeInfo);
		System_Object.ctor(this);
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 3) {
			return;
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this != null) {
			*(byte *)&this[1].klass = Wardraft_CargoPlane_PubJoinFlow._OfferMode_k__BackingField;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.ClearPubTarget();
			Wardraft_CargoPlane_PubJoinFlow.Set(0,"",in_x2);
			method_01 = Wardraft_CargoPlane_PubJoinFlow.Get(method_00);
			pWVar1 = Wardraft_CargoPlane_PubJoinFlow.Get(method_01);
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			method_02 = Method_Wardraft_CargoPlane_PubJoinFlow_<>c__DisplayClass35_0_<AcceptMatchmake>b__0__;
			System_Action.ctor(__this_00,this, (longlong) Method_Wardraft_CargoPlane_PubJoinFlow_<>c__DisplayClass35_0_<AcceptMatchmake>b__0__);
			if ((pWVar1 != null) && (pSVar2 = Wardraft_CargoPlane_PubJoinFlow.Home(__this_01,__this_00,method_02), method_01 != null)) {
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(method_01);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(method_01,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		ThrowNullReferenceException();
	}

	public static void Dismiss()
	{
		System_String_o *pSVar1;
		int iVar2;
		System_String_o *pSVar3;
		System_String_o **ppSVar4;
		uint uVar5;

		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 3) {
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField != 2) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = "";
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = (Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished;
		if (uVar5 == 0) {
			func_0x02600b6c();
			uVar5 = (Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_PubJoinFlow._Phase_k__BackingField = 0;
		pSVar1 = "";
		if (pSVar3 != null) {
			pSVar1 = pSVar3;
		}
		if (uVar5 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
		*ppSVar4 = pSVar1;
		func_0x026009b8(ppSVar4,pSVar1);
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField;
		if ((Wardraft_CargoPlane_PubJoinFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PubJoinFlow._Version_k__BackingField = iVar2 + 1;
		return;
	}

	[IteratorStateMachine(typeof(PubJoinFlow.<Go>d__37))]
	private IEnumerator Go(string session, PartyMode mode, string code)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PubJoinFlow_<Go>d__37_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_CargoPlane_PubJoinFlow_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[2].klass = session;
		func_0x026009b8(__this_00 + 2,session);
		*(byte *)&__this_00[2].monitor = mode;
		__this_00[1].monitor = code;
		func_0x026009b8(&__this_00[1].monitor,code);
		return __this_00;
	}

	[IteratorStateMachine(typeof(PubJoinFlow.<Home>d__38))]
	private IEnumerator Home(Action then)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PubJoinFlow_<Home>d__38_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = then;
		func_0x026009b8(&__this_00[1].monitor,then);
		return __this_00;
	}

	private static void PickAndOpen(PartyMode mode)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		uint ms;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *pMVar4;
		System_String_array *values;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		undefined8 uVar7;
		undefined8 extraout_x1_05;
		undefined8 extraout_x1_06;
		MethodInfo *pMVar8;
		MethodInfo *in_x3;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_CargoPlane_RampDoor_o *pWVar12;
		Wardraft_CargoPlane_PlaneParty_o *this;
		UnityEngine_ILogger_o *pUVar13;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar14;
		float fVar15;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar2) {
			if (this == null) {
		LAB_02cd3e44:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_PlaneParty.Pick(this,mode,pMVar8);
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar2) {
				if (pWVar12 == null) goto LAB_02cd3e44;
				if ((pWVar12.open == false) && (bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_01), !bVar2)) {
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar12,null);
					if (!bVar2) {
						method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader(method_00);
						if (bVar2) {
							if (pWVar12 != null) {
								bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_02);
								pSVar5 = "request";
								if (bVar2) {
									pWVar12._IgnoredWhileMoving_k__BackingField = pWVar12._IgnoredWhileMoving_k__BackingField + 1;
									fVar15 = UnityEngine_Time.get_unscaledTime();
									pWVar12._LastIgnoredAt_k__BackingField = fVar15;
									values = func_0x02600adc(string___TypeInfo,5);
									if ((int)values.Length != 0) {
										values[0] = "[Plane] Ramp ";
										func_0x026009b8(values.m_Items);
										if (1 < (uint)values.Length) {
											values[1] = pSVar5;
											func_0x026009b8(values.m_Items + 1,pSVar5);
											if (2 < (uint)values.Length) {
												values[2] = " ignored: the ramp is ";
												func_0x026009b8(values.m_Items + 2);
												ppSVar1 = &"closing";
												if (pWVar12.open != false) {
													ppSVar1 = &"opening";
												}
												if (3 < (uint)values.Length) {
													values[3] = *ppSVar1;
													func_0x026009b8(values.m_Items + 3);
													if (4 < (uint)values.Length) {
														values[4] = " (wait until it stops).";
														func_0x026009b8();
														pSVar5 = System_String.Concat(values);
														if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Debug_TypeInfo);
														}
														goto UnityEngine_Debug__Log;
													}
												}
											}
										}
									}
									ThrowIndexOutOfRangeException();
								}
								if (pWVar12.open == true) {
									return;
								}
								bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
								if (bVar2) {
									pMVar8 = extraout_x1_03;
									bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,pMVar8);
									if (bVar2) {
										return;
									}
									bVar2 = pWVar12.open;
									ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
									pMVar8 = (ulong)ms;
									Wardraft_CargoPlane_RampDoor.SetState(pWVar12,bVar2 == false,ms,in_x3);
									Wardraft_CargoPlane_RampDoor.Broadcast(pWVar12,0,pMVar8);
									ppSVar1 = &"CLOSING";
									if (pWVar12.open != false) {
										ppSVar1 = &"OPENING";
									}
									pSVar5 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
		UnityEngine_Debug__Log:
									uVar7 = 0;
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										uVar7 = extraout_x1_06;
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar13 = UnityEngine_Debug.s_Logger;
									lVar9 = *(long *)pUVar13;
									uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
									if (uVar10 != 0) {
										piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar6 = (undefined8 *)(lVar9 + (long)(*piVar11 + 3) * 0x10 + 0x138);
												goto LAB_05438b74;
											}
											uVar10 = uVar10 - 1;
											piVar11 = piVar11 + 4;
										} while (uVar10 != 0);
									}
									puVar6 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
									(*(code *)*puVar6)(pUVar13,3,pSVar5,puVar6[1]);
									return;
								}
								pMVar8 = func_0x02600adc(byte___TypeInfo,1);
								if (pMVar8 != null) {
									pMVar8[0x20] = (MethodInfo)0x1;
									iVar3 = Wardraft_CargoPlane_RampDoor_Transport.MasterActorOrZero(pMVar8);
									pMVar4 = 0xbe;
									bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar4);
									pMVar4 = Method_System_Array_Empty<byte>__;
									if (!bVar2) {
										return;
									}
									pWVar14 = Wardraft_CargoPlane_PlaneEvents.Transport;
									if (pMVar8 == null) {
										lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
										if (lVar9 == 0) {
											func_0x025e3510(Method_System_Array_Empty<byte>__);
											lVar9 = *(long *)(pMVar4 + 0x38);
										}
										lVar9 = *(long *)(lVar9 + 0x10);
										if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
											lVar9 = func_0x025e34b4();
										}
										if (*(int *)(lVar9 + 0xe0) == 0) {
											func_0x02600b6c();
										}
										lVar9 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
										if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
											lVar9 = func_0x025e34b4();
										}
										pMVar8 = **(undefined8 **)(lVar9 + 0xb8);
									}
									lVar9 = *(long *)pWVar14;
									uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
									if (uVar10 != 0) {
										piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
										do {
											if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
												puVar6 = (undefined8 *)(lVar9 + (long)(*piVar11 + 4) * 0x10 + 0x138);
												goto LAB_02cbd2d8;
											}
											uVar10 = uVar10 - 1;
											piVar11 = piVar11 + 4;
										} while (uVar10 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(pWVar14,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
									(*(code *)*puVar6)(pWVar14,0xbe,pMVar8,iVar3,puVar6[1]);
									return;
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
			}
		}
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_CargoPlane_PubJoinFlow._Message_k__BackingField;
		*ppSVar4 = "";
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

