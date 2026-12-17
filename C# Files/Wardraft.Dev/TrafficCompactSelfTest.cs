// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct TrafficCompactSelfTest.<>c__DisplayClass18_0 // TypeDefIndex: 1501
{
	// Fields
	public Random rnd; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class TrafficCompactSelfTest.<PartC>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1502
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TrafficCompactSelfTest <>4__this; // 0x20
	private NetworkedPlayer <me>5__2; // 0x28
	private int <key>5__3; // 0x30
	private int <i>5__4; // 0x34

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
		Il2CppType *handle;
		bool bVar2;
		float fVar3;
		int iVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *arg1;
		System_String_o *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		System_Type_o *__this_00;
		System_Reflection_MethodInfo_o *__this_01;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar8;
		VirtualInvokeData *pVVar9;
		undefined8 *puVar10;
		UnityEngine_Object_o *x;
		long *plVar11;
		long lVar12;
		System_Object_array *pSVar13;
		undefined8 uVar14;
		MethodInfo *in_x3;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar15;
		ulong uVar16;
		int *piVar17;
		Wardraft_Dev_TrafficCompactSelfTest_o *__this_02;
		Wardraft_Network_NetworkedPlayer_o **ppWVar18;
		System_Text_StringBuilder_o *__this_03;
		Wardraft_Network_NetworkedPlayer_o *pWVar19;
		UnityEngine_Object_o *x_00;
		ulong uVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UStack_a0;
		int iStack_58;
		float fStack_54;

		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if ((uint)this.__1__state < 5) {
			__this_02 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if ((__this_02 == null) || (__this_02.r == null)) goto code_r0x02b4a460;
				System_Text_StringBuilder.AppendLine(__this_02.r,"C. real rig (offline player)");
				this._me_5__2 = 0x0;
				func_0x026009b8(&this._me_5__2,0);
				iVar4 = 0;
				this._i_5__4 = 0;
				while (iVar4 < 300) {
					ppWVar18 = &this._me_5__2;
					pWVar19 = *ppWVar18;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
					if (!bVar2) break;
					if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_Network_NetworkedPlayer.get_All();
					if (pSVar8 == null) goto code_r0x02b4a460;
					pSVar15 = pSVar8.klass;
					uVar1._0_1_ = (pSVar15._2).rank;
					uVar1._1_1_ = (pSVar15._2).minimumAlignment;
					uVar20 = (ulong)uVar1;
					if (uVar20 != 0) {
						piVar17 = &((pSVar15._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
								pVVar9 = pSVar15.vtable + *piVar17;
								goto code_r0x02b49f24;
							}
							uVar20 = uVar20 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar20 != 0);
					}
					pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pSVar8, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		code_r0x02b49f24:
					plVar11 = (long *)(*pVVar9.methodPtr)(pSVar8,pVVar9.method);
		code_r0x02b49f50:
					lVar12 = *plVar11;
					uVar20 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar20 != 0) {
						piVar17 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar17 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar10 = (undefined8 *)(lVar12 + (long)*piVar17 * 0x10 + 0x138);
								goto code_r0x02b49f9c;
							}
							uVar20 = uVar20 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar20 != 0);
					}
					puVar10 = (undefined8 *)func_0x025e35b8(plVar11,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b49f9c:
					uVar20 = (*(code *)*puVar10)(plVar11,puVar10[1]);
					if ((uVar20 & 1) != 0) {
						lVar12 = *plVar11;
						uVar20 = (ulong)*(ushort *)(lVar12 + 0x12e);
						if (uVar20 != 0) {
							piVar17 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar17 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
									puVar10 = (undefined8 *)(lVar12 + (long)*piVar17 * 0x10 + 0x138);
									goto code_r0x02b49ff8;
								}
								uVar20 = uVar20 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar20 != 0);
						}
						puVar10 = (undefined8 *) func_0x025e35b8(plVar11, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		code_r0x02b49ff8:
						pWVar19 = (*(code *)*puVar10)(plVar11,puVar10[1]);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar19,null);
						if (bVar2) {
							bVar2 = Wardraft_Network_NetworkedPlayer.get_IsLocal(pWVar19);
							if (bVar2) {
								*ppWVar18 = pWVar19;
								func_0x026009b8(ppWVar18,pWVar19);
							}
						}
						goto code_r0x02b49f50;
					}
					if (plVar11 != (long *)0x0) {
						lVar12 = *plVar11;
						uVar20 = (ulong)*(ushort *)(lVar12 + 0x12e);
						if (uVar20 != 0) {
							piVar17 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
							do {
								if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
									puVar10 = (undefined8 *)(lVar12 + (long)*piVar17 * 0x10 + 0x138);
									goto code_r0x02b4a0f0;
								}
								uVar20 = uVar20 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar20 != 0);
						}
						puVar10 = (undefined8 *)func_0x025e35b8(plVar11,System_IDisposable_TypeInfo,0);
		code_r0x02b4a0f0:
						(*(code *)*puVar10)(plVar11,puVar10[1]);
					}
					pWVar19 = *ppWVar18;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
					if (bVar2) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 1;
						return true;
					}
		code_r0x02b4a134:
					iVar4 = this._i_5__4 + 1;
					this._i_5__4 = iVar4;
				}
				pWVar19 = this._me_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
				if (!bVar2) {
					if (this._me_5__2 != null) {
						x =  UnityEngine_Component.GetComponent<object>(this._me_5__2,  Method_UnityEngine_Component_GetComponent<PlayerPoseSync>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (__this_02 != null) {
							Wardraft_Dev_TrafficCompactSelfTest.Check(__this_02,bVar2,"C the player has a PlayerPoseSync",in_x3);
							plVar11 = (long *)func_0x02600adc(UnityEngine_Transform___TypeInfo,3);
							if ((this._me_5__2 != null) && (plVar11 != (long *)0x0)) {
								pUVar7 = this._me_5__2.Head;
								if ((pUVar7 != null) && (lVar12 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) {
		code_r0x02b4a47c:
									uVar14 = func_0x02600cac();
									FUN_02600b5c(uVar14,0);
								}
								if ((int)plVar11[3] != 0) {
									plVar11[4] = (long)pUVar7;
									func_0x026009b8(plVar11 + 4,pUVar7);
									if (this._me_5__2 == null) goto code_r0x02b4a460;
									pUVar7 = this._me_5__2.LeftHand;
									if ((pUVar7 != null) && (lVar12 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto code_r0x02b4a47c;
									if (1 < *(uint *)(plVar11 + 3)) {
										plVar11[5] = (long)pUVar7;
										func_0x026009b8(plVar11 + 5,pUVar7);
										if (this._me_5__2 == null) goto code_r0x02b4a460;
										pUVar7 = this._me_5__2.RightHand;
										if ((pUVar7 != null) && (lVar12 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar11 + 0x40)), lVar12 == 0)) goto code_r0x02b4a47c;
										if (2 < *(uint *)(plVar11 + 3)) {
											plVar11[6] = (long)pUVar7;
											func_0x026009b8(plVar11 + 6,pUVar7);
											if ((int)plVar11[3] < 1) {
												fVar21 = 0.0;
											}
											else {
												uVar20 = 0;
												fVar21 = 0.0;
												uVar16 = plVar11[3] & 0xffffffff;
												do {
													if (uVar16 <= uVar20) goto code_r0x02b4a478;
													x_00 = plVar11[uVar20 + 4];
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
													if (bVar2) {
														if ((x_00 == null) || (pSVar13 = UnityEngine_Component.GetComponents<object>(x_00, 

																										Method_UnityEngine_Component_GetComponents<NetworkTransform>__), pSVar13 == null)) goto code_r0x02b4a460;
														fVar21 = (float)((int)fVar21 + (int)pSVar13.Length);
													}
													uVar16 = (ulong)*(uint *)(plVar11 + 3);
													uVar20 = uVar20 + 1;
												} while ((long)uVar20 < (long)(int)*(uint *)(plVar11 + 3));
											}
											fStack_54 = fVar21;
											pIVar5 = func_0x02600b74(int_TypeInfo,&fStack_54);
											pSVar6 = System_String.Format("C no NetworkTransform left on Head / hands ({0})",pIVar5);
											Wardraft_Dev_TrafficCompactSelfTest.Check(__this_02,fVar21 == 0.0,pSVar6,in_x3);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Equality(x,null);
											if (bVar2) {
												return false;
											}
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar4 = 2;
											goto code_r0x02b4a428;
										}
									}
								}
		code_r0x02b4a478:
								ThrowIndexOutOfRangeException();
							}
						}
					}
					goto code_r0x02b4a460;
				}
				if (__this_02 == null) goto code_r0x02b4a460;
				bVar2 = false;
				pSVar6 = "no local networked player";
				break;
			case 1:
				this.__1__state = -1;
				goto code_r0x02b4a134;
			case 2:
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 3;
		code_r0x02b4a428:
				this.__1__state = iVar4;
				return true;
			case 3:
				this.__1__state = -1;
				if (this._me_5__2 != null) {
					bVar2 = Wardraft_Network_NetworkedPlayer.TryReceivedHead(this._me_5__2,&UStack_a0);
					fVar21 = UStack_a0.z;
					if (bVar2) {
						if ((this._me_5__2 == null) || (pUVar7 = this._me_5__2.Head, pUVar7 == null)) goto code_r0x02b4a460;
						fVar3 = UStack_a0.x;
						fVar22 = UStack_a0.y;
						UVar23 = UnityEngine_Transform.get_position(pUVar7);
						fVar3 = fVar3 - UVar23.x;
						fVar22 = fVar22 - UVar23.y;
						fVar21 = fVar21 - UVar23.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar21 = SQRT(fVar21 * fVar21 + fVar3 * fVar3 + fVar22 * fVar22);
					}
					else {
						fVar21 = 999.0;
					}
					if (__this_02 != null) {
						__this_03 = __this_02.r;
						fStack_54 = fVar21 * 1000.0;
						pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_54);
						pSVar6 = System_String.Format("  newest networked head vs drawn head: {0:F3} mm",pIVar5);
						if (__this_03 != null) {
							System_Text_StringBuilder.AppendLine(__this_03,pSVar6);
							Wardraft_Dev_TrafficCompactSelfTest.Check(__this_02,bVar2 && fVar21 <= 0.0005248047,"C the newest networked head = the networked Head transform (within one quantization step)",in_x3);
							if (this._me_5__2 != null) {
								iVar4 = Wardraft_Network_NetworkedPlayer.get_HeadTeleportKey(this._me_5__2);
								this._key_5__3 = iVar4;
								handle = Wardraft_Network_NetworkedPlayer_var;
								if ((System_Type_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_00 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
								if (__this_00 != null) {
									__this_01 = System_Type.GetMethod(__this_00,"OnLocalRespawned",0x24);
									if (__this_01 != null) {
										System_Reflection_MethodBase.Invoke(__this_01, this._me_5__2,null);
									}
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar4 = 4;
									goto code_r0x02b4a428;
								}
							}
						}
					}
				}
		code_r0x02b4a460:
				ThrowNullReferenceException();
			case 4:
				this.__1__state = -1;
				if (this._me_5__2 == null) goto code_r0x02b4a460;
				fVar3 = (float)Wardraft_Network_NetworkedPlayer.get_HeadTeleportKey(this._me_5__2);
				fVar21 = (float)this._key_5__3;
				fStack_54 = fVar21;
				pIVar5 = func_0x02600b74(int_TypeInfo,&fStack_54);
				if (this._me_5__2 == null) goto code_r0x02b4a460;
				iStack_58 = Wardraft_Network_NetworkedPlayer.get_HeadTeleportKey(this._me_5__2);
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_58);
				in_x3 = 0x0;
				pSVar6 = System_String.Format("C a respawn teleport changes the teleport key ({0} -> {1})",pIVar5,arg1);
				if (__this_02 == null) goto code_r0x02b4a460;
				bVar2 = fVar3 != fVar21;
			}
			Wardraft_Dev_TrafficCompactSelfTest.Check(__this_02,bVar2,pSVar6,in_x3);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_TrafficCompactSelfTest_<PartC>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class TrafficCompactSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1503
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TrafficCompactSelfTest <>4__this; // 0x20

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
		System_Text_StringBuilder_o *__this_00;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Dev_TrafficCompactSelfTest_o *__this_01;

		iVar1 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			if (__this_01 == null) goto LAB_02b4a828;
			Wardraft_Dev_TrafficCompactSelfTest.Finish(__this_01,method);
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
				if (__this_01 != null) {
					Wardraft_Dev_TrafficCompactSelfTest.PartA(__this_01,method);
					Wardraft_Dev_TrafficCompactSelfTest.PartB(__this_01,method_00);
					pSVar2 = Wardraft_Dev_TrafficCompactSelfTest.PartC(__this_01,method_01);
					this.__2__current = pSVar2;
					func_0x026009b8(&this.__2__current,pSVar2);
					this.__1__state = 2;
					return true;
				}
				ThrowNullReferenceException();
			}
			if (iVar1 == 0) {
				this.__1__state = -1;
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField = true;
				if (__this_01 != null) {
					__this_01.fails = 0;
					__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(__this_00,"=== traffic_1213 packed poses self-test ===\n");
					__this_01.r = __this_00;
					func_0x026009b8(&__this_01.r,__this_00);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
		LAB_02b4a828:
				ThrowNullReferenceException();
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_TrafficCompactSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class TrafficCompactSelfTest : MonoBehaviour // TypeDefIndex: 1504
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

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_TrafficCompactSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_TrafficCompactSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_TrafficCompactSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_TrafficCompactSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_TrafficCompactSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_TrafficCompactSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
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

		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_TrafficCompactSelfTest.Test(this,method);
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

	private void Start()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;

		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
			method = extraout_x1_04;
		}
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
			method = extraout_x1_06;
		}
		if (Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField == false) {
			if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(Wardraft_Dev_TrafficCompactSelfTest. _LastReport_k__BackingField,"");
			if (bVar1) {
				method_00 = extraout_x1_07;
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_02;
				}
				if (Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField != false) {
					return;
				}
				pSVar2 = Wardraft_Dev_TrafficCompactSelfTest.Test(this,method_00);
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
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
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
		return;
	}

	[IteratorStateMachine(typeof(TrafficCompactSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_TrafficCompactSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void PartA()
	{
		uint uVar1;
		UnityEngine_Vector3_o pos;
		UnityEngine_Quaternion_o rot;
		UnityEngine_Quaternion_o a;
		UnityEngine_Quaternion_o sentRot;
		Il2CppType *handle;
		byte sentAnchor;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		uint uVar9;
		uint uVar10;
		System_Random_o *__this_00;
		longlong value;
		System_Object_array *args;
		Il2CppObject *pIVar11;
		long lVar12;
		System_String_o *pSVar13;
		System_Type_o *pSVar14;
		Il2CppObject *arg1;
		undefined8 uVar15;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		UnityEngine_Quaternion_StaticFields *pUVar16;
		System_Text_StringBuilder_o *pSVar17;
		uint uVar18;
		int iVar19;
		int iVar20;
		int iVar21;
		int iVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		double dVar27;
		double dVar28;
		ulong in_d1;
		float fVar29;
		ulong in_d2;
		float fVar30;
		ulong in_d3;
		float fVar31;
		float fVar32;
		float v;
		double val1;
		double val1_00;
		UnityEngine_Vector3_o sentPos;
		UnityEngine_Quaternion_o UVar33;
		UnityEngine_Quaternion_o a_00;
		UnityEngine_Quaternion_o a_01;
		UnityEngine_Quaternion_o q;
		UnityEngine_Quaternion_o q_00;
		UnityEngine_Quaternion_o UVar34;
		Wardraft_Network_PlayerModelNetwork_HoldWire_o WVar35;
		UnityEngine_Quaternion_o b;
		double dStack_178;
		double dStack_170;
		double dStack_168;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_150;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_130;
		int iStack_10c;
		double dStack_108;
		double dStack_100;
		double dStack_f8;
		double dStack_f0;
		undefined1 auStack_e8 [32];
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_c8;
		System_Random_o *pSStack_a8;

		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"A. codec");
			__this_00 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(__this_00,0x4bd);
			pSStack_a8 = __this_00;
			func_0x026009b8(&pSStack_a8,__this_00);
			iVar20 = 0;
			iVar22 = 0;
			iVar21 = 0;
			dStack_168 = 0.0;
			uVar18 = 0;
			val1_00 = 0.0;
			iVar19 = 20000;
			iVar8 = 1;
			val1 = 0.0;
			dStack_170 = 0.0;
			dStack_178 = 0.0;
			do {
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar34.x = (float)Wardraft_Dev_TrafficCompactSelfTest.<PartA>g__RandomRot_18_1(&pSStack_a8);
				UVar34.y = (float)in_d1;
				UVar34.z = (float)in_d2;
				UVar34.w = (float)in_d3;
				iVar7 = Wardraft_Network_PoseCodec.PackRotation(UVar34);
				UVar33 = Wardraft_Network_PoseCodec.UnpackRotation(iVar7);
				a_00.y = UVar34.y;
				a_00.x = UVar34.x;
				a_00.w = UVar34.w;
				a_00.z = UVar34.z;
				fVar23 = Wardraft_Network_NetDeadband.AngleDeg(a_00,UVar33);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				val1_00 = System_Math.Max(val1_00,(double)fVar23);
				UVar33.y = UVar34.y;
				UVar33.x = UVar34.x;
				UVar33.w = UVar34.w;
				UVar33.z = UVar34.z;
				value = Wardraft_Network_PoseCodec.PackRotationFine(UVar33);
				UVar33 = Wardraft_Network_PoseCodec.UnpackRotationFine(value);
				a_01.y = UVar34.y;
				a_01.x = UVar34.x;
				a_01.w = UVar34.w;
				a_01.z = UVar34.z;
				fVar23 = Wardraft_Network_NetDeadband.AngleDeg(a_01,UVar33);
				val1 = System_Math.Max(val1,(double)fVar23);
				q.y = UVar34.y;
				q.x = UVar34.x;
				q.w = UVar34.w;
				q.z = UVar34.z;
				iVar7 = Wardraft_Network_PoseCodec.PackRotation(q);
				UVar33 = Wardraft_Network_PoseCodec.UnpackRotation(iVar7);
				fVar30 = UVar33.w;
				fVar29 = UVar33.z;
				q_00.y = -UVar34.y;
				q_00.x = -UVar34.x;
				q_00.w = -UVar34.w;
				q_00.z = -UVar34.z;
				iVar7 = Wardraft_Network_PoseCodec.PackRotation(q_00);
				UVar34 = Wardraft_Network_PoseCodec.UnpackRotation(iVar7);
				fVar23 = Wardraft_Network_NetDeadband.AngleDeg(UVar33,UVar34);
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (((pSStack_a8 == null) || (dVar27 = (double)(*(pSStack_a8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_a8,(pSStack_a8.klass.vtable)._8_NextDouble.method), pSStack_a8 == null)) || (dVar28 = (double)(*(pSStack_a8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_a8,(pSStack_a8.klass.vtable)._8_NextDouble.method), pSStack_a8 == null)) goto LAB_02b46b18;
				fVar31 = (float)dVar27 * 800.0 + -400.0;
				fVar32 = (float)dVar28 * 350.0 + -50.0;
				dVar27 = (double)(*(pSStack_a8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_a8,(pSStack_a8.klass.vtable)._8_NextDouble.method);
				v = (float)dVar27 * 800.0 + -400.0;
				iVar7 = Wardraft_Network_PoseCodec.Q(fVar31);
				fVar24 = Wardraft_Network_PoseCodec.D(iVar7);
				iVar7 = Wardraft_Network_PoseCodec.Q(fVar32);
				fVar25 = Wardraft_Network_PoseCodec.D(iVar7);
				iVar7 = Wardraft_Network_PoseCodec.Q(v);
				fVar26 = Wardraft_Network_PoseCodec.D(iVar7);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar25 = System_Math.Max(ABS(fVar25 - fVar32),ABS(fVar26 - v));
				fVar24 = System_Math.Max(ABS(fVar24 - fVar31),fVar25);
				dStack_168 = System_Math.Max(dStack_168,(double)fVar24);
				if (((pSStack_a8 == null) || (dVar27 = (double)(*(pSStack_a8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_a8,(pSStack_a8.klass.vtable)._8_NextDouble.method), pSStack_a8 == null)) || (dVar28 = (double)(*(pSStack_a8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_a8,(pSStack_a8.klass.vtable)._8_NextDouble.method), pSStack_a8 == null)) goto LAB_02b46b18;
				uVar9 = iVar8 + (uVar18 / 3) * -3;
				fVar25 = (float)dVar27 + (float)dVar27;
				fVar31 = fVar25 + -1.0;
				fVar32 = (float)dVar28 + (float)dVar28 + -1.0;
				dVar27 = (double)(*(pSStack_a8.klass.vtable)._8_NextDouble.methodPtr) (pSStack_a8,(pSStack_a8.klass.vtable)._8_NextDouble.method);
				fVar26 = (float)dVar27 + (float)dVar27 + -1.0;
				fVar24 = (float)Wardraft_Dev_TrafficCompactSelfTest.<PartA>g__RandomRot_18_1(&pSStack_a8);
				WStack_c8._0_4_ = uVar9;
				WStack_c8.localPosition.x = fVar31;
				WStack_c8.localPosition.y = fVar32;
				WStack_c8.localPosition.z = fVar26;
				WStack_c8.localRotation.x = fVar24;
				WStack_c8.localRotation.y = fVar25;
				WStack_c8.localRotation.z = fVar29;
				WStack_c8.localRotation.w = fVar30;
				WVar35 = Wardraft_Network_PlayerModelNetwork.Encode(&WStack_c8);
				Wardraft_Network_PlayerModelNetwork.Decode(auStack_e8,WVar35);
				uVar5 = auStack_e8._16_4_;
				uVar4 = auStack_e8._12_4_;
				uVar3 = auStack_e8._8_4_;
				uVar2 = auStack_e8._4_4_;
				sentAnchor = auStack_e8[0];
				sentRot.y = (float)auStack_e8._20_4_;
				sentRot.z = (float)auStack_e8._24_4_;
				sentRot.w = (float)auStack_e8._28_4_;
				sentRot.x = (float)auStack_e8._16_4_;
				a.y = (float)auStack_e8._20_4_;
				a.z = (float)auStack_e8._24_4_;
				a.w = (float)auStack_e8._28_4_;
				a.x = (float)auStack_e8._16_4_;
				if (uVar9 != (auStack_e8._0_4_ & 0xff)) {
					iVar22 = iVar22 + 1;
				}
				uVar1 = (System_Math_TypeInfo._2).cctor_finished;
				if (uVar1 == 0) {
					func_0x02600b6c();
					uVar1 = (System_Math_TypeInfo._2).cctor_finished;
				}
				if (uVar1 == 0) {
					func_0x02600b6c();
				}
				iVar21 = iVar21 + (uint)(0.001 < fVar23);
				fVar23 = (float)uVar2 - fVar31;
				dStack_170 = System_Math.Max(dStack_170, (double)SQRT(fVar23 * fVar23 + ((float)uVar3 - fVar32) * ((float)uVar3 - fVar32) + ((float)uVar4 - fVar26) * ((float)uVar4 - fVar26)));
				b.w = fVar30;
				b.z = fVar29;
				b.y = fVar25;
				b.x = fVar24;
				fVar23 = Wardraft_Network_NetDeadband.AngleDeg(a,b);
				dStack_178 = System_Math.Max(dStack_178,(double)fVar23);
				sentPos.y = (float)uVar3;
				sentPos.x = (float)uVar2;
				pos.y = fVar32;
				pos.x = fVar31;
				pos.z = fVar26;
				rot.y = fVar25;
				rot.x = fVar24;
				rot.z = fVar29;
				rot.w = fVar30;
				sentPos.z = (float)uVar4;
				in_d2 = (ulong)(uint)uVar4;
				in_d1 = (ulong)(uint)uVar3;
				in_d3 = (ulong)(uint)uVar5;
				bVar6 = Wardraft_Network_NetDeadband.HoldChanged(sentAnchor,sentPos,sentRot,(byte)uVar9,pos,rot);
				uVar18 = uVar18 + 1;
				iVar19 = iVar19 + -1;
				iVar20 = iVar20 + (uint)bVar6;
				iVar8 = iVar8 + 1;
			} while (iVar19 != 0);
			pSVar17 = this.r;
			args = func_0x02600adc(object___TypeInfo,4);
			dStack_f0 = val1_00;
			pIVar11 = func_0x02600b74(double_TypeInfo,&dStack_f0);
			if (args != null) {
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02b46b20:
					uVar15 = func_0x02600cac();
					FUN_02600b5c(uVar15,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar11;
					func_0x026009b8(args.m_Items,pIVar11);
					dStack_f8 = dStack_168 * 1000.0;
					pIVar11 = func_0x02600b74(double_TypeInfo,&dStack_f8);
					if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b46b20;
					if (1 < (uint)args.Length) {
						args[1] = pIVar11;
						func_0x026009b8(args.m_Items + 1,pIVar11);
						dStack_100 = dStack_170 * 1000.0;
						pIVar11 = func_0x02600b74(double_TypeInfo,&dStack_100);
						if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b46b20;
						if (2 < (uint)args.Length) {
							args[2] = pIVar11;
							func_0x026009b8(args.m_Items + 2,pIVar11);
							dStack_108 = dStack_178;
							pIVar11 = func_0x02600b74(double_TypeInfo,&dStack_108);
							if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b46b20;
							if (3 < (uint)args.Length) {
								args[3] = pIVar11;
								func_0x026009b8(args.m_Items + 3,pIVar11);
								pSVar13 = System_String.Format("  pose rotation max error {0:F4} deg, position max error {1:F3} mm; hold offset max error {2:F4} mm, hold rotation {3:F5} deg",args);
								if (pSVar17 != null) {
									System_Text_StringBuilder.AppendLine(pSVar17,pSVar13);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,val1_00 < 0.25,"A pose rotation (one int, smallest-three 10 bits = Backrooms) worst-case error under 0.25 deg",in_x3);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,dStack_168 <= 0.000344140625,"A pose position error at most half a 0.49 mm step (+ float round-off at 400 m)",in_x3);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,val1 < 0.002,"A hold rotation (one long) error under 0.002 deg",in_x3);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,dStack_170 <= 0.0001,"A hold offset error at most 0.1 mm (0.05 mm per axis)",in_x3);
									iStack_10c = iVar20;
									pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_10c);
									pSVar13 = System_String.Format("A a decoded hold is never 'changed' against its own source (deadband): {0} of 20000",pIVar11);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,iVar20 == 0,pSVar13,in_x3);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,iVar22 == 0,"A hold anchors kept",in_x3);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,iVar21 == 0,"A q and -q give the same rotation",in_x3);
									UVar34 = UnityEngine_Quaternion.identityQuaternion;
									iVar8 = Wardraft_Network_PoseCodec.PackRotation(UnityEngine_Quaternion. identityQuaternion);
									UVar33 = Wardraft_Network_PoseCodec.UnpackRotation(iVar8);
									fVar23 = Wardraft_Network_NetDeadband.AngleDeg(UVar34,UVar33);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,fVar23 < 0.0001,"A identity is exact",in_x3);
									iVar8 = Wardraft_Network_PoseCodec.PackRotation(UnityEngine_Quaternion. identityQuaternion);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,iVar8 != 0,"A a real rotation never packs to 0 (0 = 'not written yet')",in_x3);
									pUVar16 = UnityEngine_Quaternion_TypeInfo.static_fields;
									WStack_130.localRotation.z = (pUVar16.identityQuaternion).z;
									WStack_130.localRotation.w = (pUVar16.identityQuaternion).w;
									WStack_130.localRotation.x = (pUVar16.identityQuaternion).x;
									WStack_130.localRotation.y = (pUVar16.identityQuaternion).y;
									WStack_130.anchor = 0;
									WStack_130._1_3_ = 0;
									WStack_130.localPosition.x = 0.0;
									WStack_130.localPosition.y = 0.0;
									WStack_130.localPosition.z = 0.0;
									WVar35 = Wardraft_Network_PlayerModelNetwork.Encode(&WStack_130);
									Wardraft_Network_PlayerModelNetwork.Decode(auStack_e8,WVar35);
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,auStack_e8[0] == 0,"A 'no hold' stays no hold",in_x3);
									Wardraft_Network_PlayerModelNetwork.Decode(auStack_e8, (Wardraft_Network_PlayerModelNetwork_HoldWire_o)ZEXT816(0));
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,auStack_e8[0] == 0,"A the default (never written) hold = no hold",in_x3);
									pUVar16 = UnityEngine_Quaternion_TypeInfo.static_fields;
									WStack_150.localRotation.z = (pUVar16.identityQuaternion).z;
									WStack_150.localRotation.w = (pUVar16.identityQuaternion).w;
									WStack_150.localRotation.x = (pUVar16.identityQuaternion).x;
									WStack_150.localRotation.y = (pUVar16.identityQuaternion).y;
									WStack_150.anchor = 1;
									WStack_150._1_3_ = 0;
									WStack_150.localPosition.x = 5.0;
									WStack_150.localPosition.y = -5.0;
									WStack_150.localPosition.z = 9.0;
									WVar35 = Wardraft_Network_PlayerModelNetwork.Encode(&WStack_150);
									Wardraft_Network_PlayerModelNetwork.Decode(auStack_e8,WVar35);
									if (0.001 <= ABS((float)auStack_e8._4_4_ + -3.2767)) {
										bVar6 = false;
									}
									else {
										bVar6 = ABS((float)auStack_e8._8_4_ + 3.2767) < 0.001 && auStack_e8[0] == 1;
									}
									Wardraft_Dev_TrafficCompactSelfTest.Check(this,bVar6,"A an offset past +-3.28 m is clamped, the anchor survives",in_x3);
									handle = Wardraft_Network_PlayerPoseSync_CompactPose_var;
									if ((System_Type_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar14 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
									if ((System_Runtime_InteropServices_Marshal_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(System_Runtime_InteropServices_Marshal_TypeInfo);
									}
									uVar9 = System_Runtime_InteropServices_Marshal.SizeOf(pSVar14);
									uVar18 = uVar9 + 3;
									if (-1 < (int)uVar9) {
										uVar18 = uVar9;
									}
									pSVar14 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Network_PlayerModelNetwork_HoldWire_var);
									uVar10 = System_Runtime_InteropServices_Marshal.SizeOf(pSVar14);
									pSVar17 = this.r;
									uVar1 = uVar10 + 3;
									if (-1 < (int)uVar10) {
										uVar1 = uVar10;
									}
									auStack_e8._0_4_ = (int)uVar18 >> 2;
									pIVar11 = func_0x02600b74(int_TypeInfo,auStack_e8);
									dStack_f0 = (double)CONCAT44(dStack_f0._4_4_,(int)uVar1 >> 2);
									arg1 = func_0x02600b74(int_TypeInfo,&dStack_f0);
									method_00 = 0x0;
									pSVar13 = System_String.Format("  wire: pose {0} words (NetworkTransform position + rotation = 7), hold {1} words (was 8)",pIVar11,arg1);
									if (pSVar17 != null) {
										System_Text_StringBuilder.AppendLine(pSVar17,pSVar13);
										Wardraft_Dev_TrafficCompactSelfTest.Check(this,(uVar9 & 0xfffffffc) == 0x10 && (uVar10 & 0xfffffffc) == 0x10, "A pose and hold are 4 words each",method_00);
										return;
									}
								}
								goto LAB_02b46b18;
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02b46b18:
		ThrowNullReferenceException();
	}

	private void PartB()
	{
		uint uVar1;
		long lVar2;
		double dVar3;
		double dVar4;
		double dVar5;
		double dVar6;
		double dVar7;
		double dVar8;
		double dVar9;
		double dVar10;
		double dVar11;
		double dVar12;
		System_String_o *pSVar13;
		System_Object_array *pSVar14;
		Il2CppObject *pIVar15;
		long lVar16;
		Il2CppObject *pIVar17;
		Il2CppObject *pIVar18;
		undefined8 uVar19;
		MethodInfo *in_x4;
		ulong uVar20;
		Wardraft_Dev_V68TrafficSelfTest_Profile_array *pWVar21;
		System_String_o *pSVar22;
		System_Text_StringBuilder_o *pSVar23;
		float *pfVar24;
		ulong uVar25;
		double dVar26;
		double dVar27;
		double dVar28;
		double dVar29;
		double dStack_228;
		double dStack_220;
		double dStack_218;
		double dStack_210;
		double dStack_208;
		double dStack_200;
		double dStack_1f8;
		double dStack_1f0;
		double dStack_1e8;
		double dStack_1e0;
		double dStack_1d8;
		double dStack_1d0;
		double dStack_1c8;
		Wardraft_Dev_V68TrafficSelfTest_Profile_o WStack_1c0;
		undefined1 auStack_188 [56];
		Wardraft_Dev_V68TrafficSelfTest_SimResult_o WStack_150;
		double adStack_110 [13];
		long lStack_a8;

		lVar2 = tpidr_el0;
		lStack_a8 = *(long *)(lVar2 + 0x28);
		if (this.r != null) {
			System_Text_StringBuilder.AppendLine(this.r,"B. simulated play (60 s each, 90 fps, 32 ticks/s, the v68 deadband in both; words = changed 4-byte state words of ONE player per tick)");
			if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar21 = Wardraft_Dev_V68TrafficSelfTest.Profiles;
			if (pWVar21 != null) {
				dVar29 = 0.0;
				dVar28 = 0.0;
				if (0 < (int)pWVar21.Length) {
					uVar25 = 0;
					uVar20 = pWVar21.Length & 0xffffffff;
					pfVar24 = &pWVar21[0].headPos;
					dVar28 = 0.0;
					dVar29 = 0.0;
					do {
						if (uVar20 <= uVar25) {
		LAB_02b4758c:
							ThrowIndexOutOfRangeException();
						}
						adStack_110[9] = *(double *)(pfVar24 + 6);
						adStack_110[8] = *(double *)(pfVar24 + 4);
						adStack_110[0xb] = *(double *)(pfVar24 + 10);
						adStack_110[10] = *(double *)(pfVar24 + 8);
						adStack_110[7] = *(double *)(pfVar24 + 2);
						adStack_110[6] = *(double *)pfVar24;
						pSVar22 = ((pfVar24 + -2)).name;
						adStack_110[3] = *(double *)(pfVar24 + 6);
						adStack_110[2] = *(double *)(pfVar24 + 4);
						adStack_110[5] = *(double *)(pfVar24 + 10);
						adStack_110[4] = *(double *)(pfVar24 + 8);
						adStack_110[1] = *(double *)(pfVar24 + 2);
						adStack_110[0] = *(double *)pfVar24;
						if ((Wardraft_Dev_V68TrafficSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						auStack_188._32_8_ = adStack_110[3];
						auStack_188._24_8_ = adStack_110[2];
						auStack_188._48_8_ = adStack_110[5];
						auStack_188._40_8_ = adStack_110[4];
						auStack_188._16_8_ = adStack_110[1];
						auStack_188._8_8_ = adStack_110[0];
						auStack_188._0_8_ = pSVar22;
						Wardraft_Dev_V68TrafficSelfTest.Simulate(&WStack_150,auStack_188,false,7, 0.0009,0.09,false,in_x4);
						dVar11 = WStack_150.holdWordsPerTick;
						dVar9 = WStack_150.maxRotDeg;
						dVar7 = WStack_150.meanRotDeg;
						dVar5 = WStack_150.maxPosMm;
						dVar3 = WStack_150.meanPosMm;
						dVar26 = WStack_150.wordsPerTick;
						WStack_1c0._16_8_ = adStack_110[7];
						WStack_1c0._8_8_ = adStack_110[6];
						WStack_1c0._32_8_ = adStack_110[9];
						WStack_1c0._24_8_ = adStack_110[8];
						WStack_1c0._48_8_ = adStack_110[0xb];
						WStack_1c0._40_8_ = adStack_110[10];
						WStack_1c0.name = pSVar22;
						Wardraft_Dev_V68TrafficSelfTest.Simulate(&WStack_150,&WStack_1c0,false,7,0.0009,0.09,true,in_x4);
						dVar12 = WStack_150.holdWordsPerTick;
						dVar10 = WStack_150.maxRotDeg;
						dVar8 = WStack_150.meanRotDeg;
						dVar6 = WStack_150.maxPosMm;
						dVar4 = WStack_150.meanPosMm;
						dVar27 = WStack_150.wordsPerTick;
						pSVar23 = this.r;
						pSVar13 = System_String.Concat("  ",pSVar22);
						if (pSVar23 == null) goto LAB_02b4759c;
						System_Text_StringBuilder.AppendLine(pSVar23,pSVar13);
						pSVar23 = this.r;
						pSVar14 = func_0x02600adc(object___TypeInfo,6);
						WStack_150.wordsPerTick = dVar26;
						pIVar15 = func_0x02600b74(double_TypeInfo,&WStack_150);
						if (pSVar14 == null) goto LAB_02b4759c;
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) {
		LAB_02b47590:
							uVar19 = func_0x02600cac();
							FUN_02600b5c(uVar19,0);
						}
						if ((int)pSVar14.Length == 0) goto LAB_02b4758c;
						pSVar14[0] = pIVar15;
						func_0x026009b8(pSVar14.m_Items,pIVar15);
						dStack_1c8 = dVar11;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1c8);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 2) goto LAB_02b4758c;
						pSVar14[1] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 1,pIVar15);
						dStack_1d0 = dVar3;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1d0);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 3) goto LAB_02b4758c;
						pSVar14[2] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 2,pIVar15);
						dStack_1d8 = dVar7;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1d8);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 4) goto LAB_02b4758c;
						pSVar14[3] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 3,pIVar15);
						dStack_1e0 = dVar5;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1e0);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 5) goto LAB_02b4758c;
						pSVar14[4] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 4,pIVar15);
						dStack_1e8 = dVar9;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1e8);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 6) goto LAB_02b4758c;
						pSVar14[5] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 5,pIVar15);
						pSVar13 = System_String.Format("    v68:    pose {0:F2} + hold {1:F2} words/tick; remote error mean {2:F3} mm / {3:F4} deg, max {4:F3} mm / {5:F4} deg",pSVar14);
						if (pSVar23 == null) goto LAB_02b4759c;
						System_Text_StringBuilder.AppendLine(pSVar23,pSVar13);
						pSVar23 = this.r;
						pSVar14 = func_0x02600adc(object___TypeInfo,6);
						dStack_1f0 = dVar27;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1f0);
						if (pSVar14 == null) goto LAB_02b4759c;
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((int)pSVar14.Length == 0) goto LAB_02b4758c;
						pSVar14[0] = pIVar15;
						func_0x026009b8(pSVar14.m_Items,pIVar15);
						dStack_1f8 = dVar12;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_1f8);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 2) goto LAB_02b4758c;
						pSVar14[1] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 1,pIVar15);
						dStack_200 = dVar4;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_200);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 3) goto LAB_02b4758c;
						pSVar14[2] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 2,pIVar15);
						dStack_208 = dVar8;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_208);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 4) goto LAB_02b4758c;
						pSVar14[3] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 3,pIVar15);
						dStack_210 = dVar6;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_210);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 5) goto LAB_02b4758c;
						pSVar14[4] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 4,pIVar15);
						dStack_218 = dVar10;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_218);
						if ((pIVar15 != null) && (lVar16 = func_0x02600b70(pIVar15,(((pSVar14.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b47590;
						if ((uint)pSVar14.Length < 6) goto LAB_02b4758c;
						pSVar14[5] = pIVar15;
						func_0x026009b8(pSVar14.m_Items + 5,pIVar15);
						pSVar13 = System_String.Format("    packed: pose {0:F2} + hold {1:F2} words/tick; remote error mean {2:F3} mm / {3:F4} deg, max {4:F3} mm / {5:F4} deg",pSVar14);
						if (pSVar23 == null) goto LAB_02b4759c;
						dVar26 = dVar26 + dVar11;
						dVar27 = dVar27 + dVar12;
						System_Text_StringBuilder.AppendLine(pSVar23,pSVar13);
						pSVar23 = this.r;
						dStack_220 = dVar26;
						pIVar15 = func_0x02600b74(double_TypeInfo,&dStack_220);
						dStack_228 = dVar27;
						pIVar17 = func_0x02600b74(double_TypeInfo,&dStack_228);
						pSVar13 = "    words {0:F2} -> {1:F2} ({2:F0} % fewer)";
						WStack_150.wordsPerTick = 0.0;
						if (0.0 < dVar26) {
							WStack_150.wordsPerTick = (1.0 - dVar27 / dVar26) * 100.0;
						}
						pIVar18 = func_0x02600b74(double_TypeInfo,&WStack_150);
						in_x4 = 0x0;
						pSVar13 = System_String.Format(pSVar13,pIVar15,pIVar17,pIVar18);
						if (pSVar23 == null) goto LAB_02b4759c;
						dVar29 = dVar29 + dVar26;
						dVar28 = dVar28 + dVar27;
						System_Text_StringBuilder.AppendLine(pSVar23,pSVar13);
						pSVar13 = System_String.Concat(pSVar22,": never more words");
						Wardraft_Dev_TrafficCompactSelfTest.Check(this,dVar27 <= dVar26 + 1e-09,pSVar13,pIVar18);
						pSVar13 = System_String.Concat(pSVar22,": mean remote error at most +0.3 mm / +0.1 deg");
						Wardraft_Dev_TrafficCompactSelfTest.Check(this,dVar8 <= dVar7 + 0.1 && dVar4 <= dVar3 + 0.3,pSVar13, pIVar18);
						pSVar22 = System_String.Concat(pSVar22,": max remote error under 1.5 mm / 0.25 deg");
						Wardraft_Dev_TrafficCompactSelfTest.Check(this,dVar6 < 1.5 && dVar10 < 0.25,pSVar22,pIVar18);
						uVar25 = uVar25 + 1;
						pfVar24 = pfVar24 + 0xe;
						uVar1 = (uint)pWVar21.Length;
						uVar20 = (ulong)uVar1;
					} while ((long)uVar25 < (long)(int)uVar1);
				}
				pSVar23 = this.r;
				WStack_150.wordsPerTick = dVar29;
				pIVar15 = func_0x02600b74(double_TypeInfo,&WStack_150);
				adStack_110[0] = dVar28;
				pIVar17 = func_0x02600b74(double_TypeInfo,adStack_110);
				pSVar22 = "  all 4 profiles: {0:F2} -> {1:F2} words/tick ({2:F0} % fewer)";
				WStack_150.wordsPerTick = 0.0;
				if (0.0 < dVar29) {
					WStack_150.wordsPerTick = (1.0 - dVar28 / dVar29) * 100.0;
				}
				pIVar18 = func_0x02600b74(double_TypeInfo,&WStack_150);
				pSVar22 = System_String.Format(pSVar22,pIVar15,pIVar17,pIVar18);
				if (pSVar23 != null) {
					System_Text_StringBuilder.AppendLine(pSVar23,pSVar22);
					if (*(long *)(lVar2 + 0x28) == lStack_a8) {
						return;
					}
					FUN_05699c00();
				}
			}
		}
		LAB_02b4759c:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(TrafficCompactSelfTest.<PartC>d__20))]
	private IEnumerator PartC()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_TrafficCompactSelfTest_<PartC>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_24;

		iVar1 = this.fails;
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_TrafficCompactSelfTest._Failures_k__BackingField = iVar1;
		pSVar3 = this.r;
		pSVar2 = "RESULT: PASS";
		if (this.fails != 0) {
			iStack_24 = this.fails;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("RESULT: FAIL ({0})",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
			pSVar3 = this.r;
			if (pSVar3 != null) {
				pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_TrafficCompactSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_TrafficCompactSelfTest_TypeInfo.static_fields,pSVar2);
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Dev_TrafficCompactSelfTest. _LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = UnityEngine_Application.get_dataPath();
				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = System_IO_Path.GetDirectoryName(pSVar2);
				pSVar2 = System_IO_Path.Combine(pSVar2,"Logs/traffic_1213_selftest.txt");
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText(pSVar2,Wardraft_Dev_TrafficCompactSelfTest. _LastReport_k__BackingField);
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_TrafficCompactSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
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
		Wardraft_Dev_TrafficCompactSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_TrafficCompactSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_TrafficCompactSelfTest_TypeInfo.static_fields;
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
	internal static float <PartA>g__F|18_0(float a, float b, ref TrafficCompactSelfTest.<>c__DisplayClass18_0 )
	{
		double dVar1;

		param_3 = (long *)*param_3;
		if (param_3 != (long *)0x0) {
			dVar1 = (double)(**(code **)(*param_3 + 0x1b8))(param_3,*(undefined8 *)(*param_3 + 0x1c0));
			return (param_2 - param_1) * (float)dVar1 + param_1;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Quaternion <PartA>g__RandomRot|18_1(ref TrafficCompactSelfTest.<>c__DisplayClass18_0 )
	{
		long *plVar1;

		if ((Wardraft_Dev_TrafficCompactSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar1 = (long *)*param_1;
		if (plVar1 != (long *)0x0) {
			(**(code **)(*plVar1 + 0x1b8))(plVar1,*(undefined8 *)(*plVar1 + 0x1c0));
			plVar1 = (long *)*param_1;
			if (plVar1 != (long *)0x0) {
				(**(code **)(*plVar1 + 0x1b8))(plVar1,*(undefined8 *)(*plVar1 + 0x1c0));
				param_1 = (long *)*param_1;
				if (param_1 != (long *)0x0) {
					(**(code **)(*param_1 + 0x1b8))(param_1,*(undefined8 *)(*param_1 + 0x1c0));
					if (pcRam0000000005e1ab08 == (code *)0x0) {
						pcRam0000000005e1ab08 = (code *)func_0x026009d0(&UNK_0118a4f9 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
					}
					(*pcRam0000000005e1ab08)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0);
					return 0;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

