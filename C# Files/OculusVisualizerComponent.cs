// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class OculusVisualizerComponent.<KillSoon>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17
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
		MethodInfo *pMVar1;
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		UnityEngine_AndroidJavaObject_o *__this_01;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		undefined8 uVar3;
		MethodInfo *extraout_x1;
		long lVar4;
		int iStack_24;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			__this_01 =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo,method);
			UnityEngine_AndroidJavaClass.ctor(__this_01,"android.os.Process");
			args = func_0x02600adc(object___TypeInfo,1);
			pMVar1 = Method_System_Array_Empty<object>__;
			lVar4 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
			if (lVar4 == 0) {
				func_0x025e3510(Method_System_Array_Empty<object>__);
				lVar4 = *(long *)(pMVar1 + 0x38);
			}
			lVar4 = *(long *)(lVar4 + 0x10);
			if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
				lVar4 = func_0x025e34b4();
			}
			if (*(int *)(lVar4 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar4 = *(long *)(*(long *)(pMVar1 + 0x38) + 0x10);
			if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
				lVar4 = func_0x025e34b4();
			}
			if (__this_01 != null) {
				iStack_24 = UnityEngine_AndroidJavaObject.CallStatic<int>(__this_01,"myPid", **(undefined8 **)(lVar4 + 0xb8),  Method_UnityEngine_AndroidJavaObject_CallStatic<int>__);
				pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_24);
				if (args != null) {
					if ((int)args.Length != 0) {
						args[0] = pIVar2;
						func_0x026009b8(args.m_Items,pIVar2);
						UnityEngine_AndroidJavaObject.CallStatic(__this_01,"killProcess",args);
						return false;
					}
					ThrowIndexOutOfRangeException();
				}
			}
			ThrowNullReferenceException();
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
		UnityEngine_WaitForSecondsRealtime.ctor(__this_00,1.5);
		this.__2__current = __this_00;
		func_0x026009b8(&this.__2__current,__this_00);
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
		uVar1 = func_0x02600a20(& Method_OculusVisualizerComponent_<KillSoon>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
public class OculusVisualizerComponent : MonoBehaviour // TypeDefIndex: 18
{
	// Fields
	public static OculusVisualizerComponent Singleton; // 0x0
	public List<string> iArrayList; // 0x20
	private string joinedSession; // 0x28
	private Recorder recorder; // 0x30
	private float recorderLookAt; // 0x38
	private bool killing; // 0x3C

	// Methods

	private void Awake()
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Object_o *target;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_string__o *a;
		OculusVisualizerComponent_o *x;

		x = OculusVisualizerComponent.Singleton;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar6 = UnityEngine_Component.get_gameObject(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar6);
			return;
		}
		OculusVisualizerComponent.Singleton = this;
		func_0x026009b8(OculusVisualizerComponent_TypeInfo.static_fields,this);
		target =  UnityEngine_Component.get_gameObject(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		__this_00 = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(__this_00,this,(longlong)Method_OculusVisualizerComponent_OnHubKick__,null);
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = WardraftHub.Kicked;
		do {
			pSVar3 = System_Delegate.Combine(a,__this_00);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = func_0x025c3720(WardraftHub_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_string__o *value;
		OculusVisualizerComponent_StaticFields *pOVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		OculusVisualizerComponent_o *x;

		x = OculusVisualizerComponent.Singleton;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,this);
		if (bVar3) {
			return;
		}
		value = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(value,this, (longlong)Method_OculusVisualizerComponent_OnHubKick__,null);
		method_00 = extraout_x1_00;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		WardraftHub.remove_Kicked(value,method_00);
		OculusVisualizerComponent.Singleton = 0x0;
		pOVar4 = OculusVisualizerComponent_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pOVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pOVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		System_String_o *a;
		Photon_Voice_Unity_Recorder_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar4;
		Wardraft_Network_FusionSession_o *__this_00;
		Wardraft_Network_NetworkedPlayer_o *__this_01;
		Photon_Voice_Unity_Recorder_InputSourceType_c *pPStack_58;
		undefined8 uStack_50;
		int iStack_48;
		System_String_o *pSStack_38;

		pSStack_38 = 0x0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar1) {
		LAB_026afea4:
			this.joinedSession = "";
			func_0x026009b8(&this.joinedSession);
			return;
		}
		if (__this_00 != null) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00);
			if (!bVar1) goto LAB_026afea4;
			pSVar3 = Wardraft_Network_FusionSession.get_SessionName(__this_00);
			if (pSVar3 != null) {
				if (0 < pSVar3._stringLength) {
					bVar1 = System_String.op_Inequality(pSVar3,this.joinedSession);
					if (bVar1) {
						this.joinedSession = pSVar3;
						func_0x026009b8(&this.joinedSession,pSVar3);
						OculusVisualizerComponent.OnJoinedRoom(this,method_00);
					}
				}
				__this_01 = __this_00.LocalPlayer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
				pMVar4 = extraout_x1_03;
				if (bVar1) {
					if (__this_01 == null) goto LAB_026afed4;
					bVar1 = Wardraft_Network_NetworkedPlayer.get_IsLocal(__this_01);
					pMVar4 = extraout_x1_04;
					if (bVar1) {
						pSVar3 = Wardraft_Network_NetworkedPlayer.get_NickName(__this_01);
						if (pSVar3 == null) goto LAB_026afed4;
						pMVar4 = extraout_x1_05;
						if (((0 < pSVar3._stringLength) && (iVar2 = Wardraft_Player_NameRules.Check(pSVar3,&pSStack_38), pMVar4 = extraout_x1_06, iVar2 != 0)) && (iVar2 = Wardraft_Player_NameRules.Check(pSVar3,&pSStack_38), pMVar4 = method_01, iVar2 != 4)) {
							a = OculusVisualizerComponent.CleanName(pSVar3,method_01);
							bVar1 = System_String.op_Inequality(a,pSVar3);
							pMVar4 = extraout_x1_07;
							if (bVar1) {
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Network_FusionSession.SetUsername(a);
								pMVar4 = extraout_x1_08;
							}
						}
					}
				}
				x = OculusVisualizerComponent.FindRecorder(this,pMVar4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					return;
				}
				if (x != null) {
					iStack_48 = x.sourceType;
					if (iStack_48 == 0) {
						return;
					}
					pPStack_58 = Photon_Voice_Unity_Recorder_InputSourceType_TypeInfo;
					uStack_50 = 0xffffffffffffffff;
					pSVar3 = System_Enum.ToString(&pPStack_58);
					pMVar4 = 0x0;
					pSVar3 = System_String.Concat("voice source ",pSVar3);
					OculusVisualizerComponent.Kill(this,pSVar3,pMVar4);
					return;
				}
			}
		}
		LAB_026afed4:
		ThrowNullReferenceException();
	}

	public void OnJoinedRoom()
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		System_String_array *values;
		UnityEngine_Transform_o *t;
		System_String_o *str1;
		OculusVisualizerComponent_o *__this_00;
		System_Collections_IEnumerator_o *pSVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar9;
		UnityEngine_Object_o *x;
		Wardraft_Network_FusionSession_o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		ulong uVar10;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Canvas>__);
		if (pSVar3 == null) {
		LAB_026b0154:
			ThrowNullReferenceException();
		}
		if ((int)pSVar3.Length < 1) {
			return;
		}
		uVar10 = 0;
		uVar9 = pSVar3.Length & 0xffffffff;
		LAB_026affa8:
		if (uVar9 <= uVar10) {
		LAB_026b0158:
			ThrowIndexOutOfRangeException();
		}
		x = pSVar3[uVar10];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if (x == null) goto LAB_026b0154;
			__this_02 = this.iArrayList;
			pUVar4 =  UnityEngine_Component.get_gameObject(x);
			if ((pUVar4 == null) || (pSVar5 = UnityEngine_Object.get_name(pUVar4), __this_02 == null)) goto LAB_026b0154;
			bVar2 = System_Collections_Generic_List<object>.Contains(__this_02,pSVar5, Method_System_Collections_Generic_List<string>_Contains__);
			if (!bVar2) {
				values = func_0x02600adc(string___TypeInfo,5);
				if (values == null) goto LAB_026b0154;
				if ((int)values.Length == 0) goto LAB_026b0158;
				values[0] = "canvas '";
				func_0x026009b8();
				pUVar4 =  UnityEngine_Component.get_gameObject(x);
				if (pUVar4 == null) goto LAB_026b0154;
				pSVar5 = UnityEngine_Object.get_name(pUVar4);
				if (1 < (uint)values.Length) {
					values[1] = pSVar5;
					func_0x026009b8(values.m_Items + 1,pSVar5);
					if (2 < (uint)values.Length) {
						values[2] = "' (";
						func_0x026009b8(values.m_Items + 2);
						t = UnityEngine_Component.get_transform(x);
						pSVar5 = OculusVisualizerComponent.PathOf(t,method_00);
						if (3 < (uint)values.Length) {
							values[3] = pSVar5;
							func_0x026009b8(values.m_Items + 3,pSVar5);
							if (4 < (uint)values.Length) {
								values[4] = ")";
								func_0x026009b8();
								pSVar5 = System_String.Concat(values);
								if (this.killing != false) {
									return;
								}
								this.killing = true;
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_01 = Wardraft_Network_FusionSession. _Main_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
								str1 = "none";
								if (bVar2) {
									bVar2 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_01);
									str1 = "none";
									if (bVar2) {
										str1 = Wardraft_Network_FusionSession.get_ReportedSessionName(__this_01);
									}
								}
								pSVar5 = System_String.Concat("match=",str1," reason=",pSVar5);
								if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Hub_WardraftHubLink.Flag("kill",pSVar5,2);
								pSVar6 = OculusVisualizerComponent.KillSoon(__this_00,method_01);
								if (pSVar6 == null) {
									func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
									uVar7 = func_0x02600c80();
									uVar8 = func_0x02600a20(&"routine is null");
									FUN_04b526d4(uVar7,uVar8,0);
								}
								else {
									if (pcRam0000000005e1aed0 == (code *)0x0) {
										pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
									}
									uVar10 = (*pcRam0000000005e1aed0)(this);
									if ((uVar10 & 1) != 0) {
										if (pcRam0000000005e1aee0 == (code *)0x0) {
											pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
										}
										(*pcRam0000000005e1aee0)(this,pSVar6);
										return;
									}
									func_0x02600a20(&System_ArgumentException_TypeInfo);
									uVar7 = func_0x02600c80();
									uVar8 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
									FUN_04aa56bc(uVar7,uVar8,0);
								}
								uVar8 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
								FUN_02600b5c(uVar7,uVar8);
							}
						}
					}
				}
				goto LAB_026b0158;
			}
		}
		uVar1 = (uint)pSVar3.Length;
		uVar9 = (ulong)uVar1;
		uVar10 = uVar10 + 1;
		if ((long)(int)uVar1 <= (long)uVar10) {
			return;
		}
		goto LAB_026affa8;
	}

	private static string PathOf(Transform t)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		MethodInfo *method_00;
		undefined1 auVar9 [16];

		auVar9._8_8_ = method;
		auVar9._0_8_ = t;
		if (t != null) {
			pUVar3 = UnityEngine_Transform.get_parent(t);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar2) {
				pUVar3 = UnityEngine_Transform.get_parent(t);
				pSVar4 = OculusVisualizerComponent.PathOf(pUVar3,method_00);
				pSVar5 = UnityEngine_Object.get_name(t);
				pSVar8 = "/";
				pSVar7 = "/";
				pSVar6 = pSVar5;
				if (((((pSVar4 != null) && (pSVar4._stringLength != 0)) && (pSVar7 = pSVar4, "/" != null)) && (("/"._stringLength != 0 && (pSVar6 = "/", pSVar5 != null)))) && (pSVar5._stringLength != 0)) {
					pSVar6 =  func_0x026167fc("/"._stringLength + pSVar4._stringLength + pSVar5._stringLength);
					FUN_049b0c54(pSVar6,0,pSVar4);
					FUN_049b0c54(pSVar6,pSVar4._stringLength,pSVar8);
					FUN_049b0c54(pSVar6,pSVar8._stringLength + pSVar4._stringLength,pSVar5);
					return pSVar6;
				}
				if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
					bVar2 = true;
				}
				else {
					bVar2 = false;
				}
				if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
					pSVar6 = pSVar7;
					if (bVar2) {
						pSVar6 = string.Empty;
					}
				}
				else if (!bVar2) {
					iVar1 = pSVar7._stringLength;
					pSVar8 = func_0x026167fc(pSVar6._stringLength + iVar1);
					FUN_049b0c54(pSVar8,0,pSVar7);
					FUN_049b0c54(pSVar8,iVar1,pSVar6);
					pSVar6 = pSVar8;
				}
				return pSVar6;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar8 = (*pcRam0000000005e1afe8)(t);
			return pSVar8;
		}
		ThrowNullReferenceException(auVar9._0_8_,auVar9._8_8_);
	}

	private static string CleanName(string nick)
	{
		ushort uVar1;
		int iVar2;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		ulong uVar5;
		MethodInfo *extraout_x1;
		uint uVar6;
		long lVar7;
		int iVar8;

		if (nick != null) {
			iVar8 = nick._stringLength;
			this =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
			System_Text_StringBuilder.ctor(this,iVar8);
			pSVar3 = System_String.ToUpperInvariant(nick);
			if (pSVar3 != null) {
				if (0 < pSVar3._stringLength) {
					iVar8 = 0;
					do {
						uVar1 = System_String.get_Chars(pSVar3,iVar8);
						if (((ushort)(uVar1 - 0x41) < 0x1a) || ((ushort)(uVar1 - 0x30) < 10)) {
							if (this == null) goto LAB_026b02dc;
		LAB_026b0260:
							System_Text_StringBuilder.Append(this,uVar1);
						}
						else if (uVar1 == 0x20) {
							if (this == null) goto LAB_026b02dc;
							iVar2 = System_Text_StringBuilder.get_Length(this);
							if (0 < iVar2) {
								iVar2 = System_Text_StringBuilder.get_Length(this);
								uVar1 = System_Text_StringBuilder.get_Chars(this,iVar2 + -1);
								if (uVar1 != 0x20) {
									uVar1 = 0x20;
									goto LAB_026b0260;
								}
							}
						}
						iVar8 = iVar8 + 1;
					} while (iVar8 < pSVar3._stringLength);
				}
				if (((this != null) && (pSVar3 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method), pSVar3 != null)) && (pSVar3 = System_String.Trim(pSVar3), pSVar3 != null))
				{
					if (pSVar3._stringLength < 0xd) {
						return pSVar3;
					}
					pSVar3 = System_String.Substring(pSVar3,0,0xc);
					if (pSVar3 != null) {
						if (pSVar3._stringLength < 1) {
							iVar8 = 0;
						}
						else {
							lVar7 = 0;
							uVar5 = (ulong)(uint)pSVar3._stringLength;
							do {
								if ((int)uVar5 <= lVar7) {
									FUN_04b70cdc(0);
								}
								uVar1 = (&pSVar3._firstChar)[lVar7];
								if ((char_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar5 = FUN_04aa8d24(uVar1,0);
								if ((uVar5 & 1) == 0) break;
								uVar5 = (ulong)pSVar3._stringLength;
								lVar7 = lVar7 + 1;
							} while (lVar7 < (long)uVar5);
							iVar8 = (int)lVar7;
						}
						uVar6 = pSVar3._stringLength;
						do {
							uVar6 = uVar6 - 1;
							if ((int)uVar6 < iVar8) break;
							if ((long)pSVar3._stringLength <= (long)(ulong)uVar6) {
								FUN_04b70cdc(0);
							}
							uVar1 = (&pSVar3._firstChar)[(int)uVar6];
							if ((char_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar5 = FUN_04aa8d24(uVar1,0);
						} while ((uVar5 & 1) != 0);
						iVar2 = (uVar6 - iVar8) + 1;
						if (iVar2 != pSVar3._stringLength) {
							if (iVar2 != 0) {
								pSVar4 = func_0x026167fc(iVar2);
								if (pSVar4 != null) {
									FUN_04b7d82c(&pSVar4._firstChar,&pSVar3._firstChar + iVar8,iVar2 * 2,0);
									return pSVar4;
								}
								ThrowNullReferenceException();
							}
							pSVar3 = string.Empty;
						}
						return pSVar3;
					}
				}
			}
		}
		LAB_026b02dc:
		ThrowNullReferenceException();
	}

	private Recorder FindRecorder()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Photon_Voice_Unity_Recorder_o **ppPVar2;
		Photon_Voice_Unity_Recorder_o *pPVar3;
		float fVar4;

		ppPVar2 = &this.recorder;
		pPVar3 = *ppPVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pPVar3,null);
		if (!bVar1) {
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar4 - this.recorderLookAt < 2.0) {
				return 0x0;
			}
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			this.recorderLookAt = fVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pPVar3 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<Recorder>__);
			*ppPVar2 = pPVar3;
			func_0x026009b8(ppPVar2,pPVar3);
		}
		return *ppPVar2;
	}

	public static bool RegisterReplicatedRig(NetworkedPlayer rig)
	{
		int actor;
		bool bVar1;
		byte bVar2;
		Wardraft_Network_NetworkedPlayer_o *x;
		ulong uVar3;
		MethodInfo *extraout_x1;
		Fusion_NetworkRunner_o *pFVar4;
		Fusion_NetworkObject_o *pFVar5;
		Fusion_NetworkRunner_o *pFVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(rig,null);
		if (!bVar1) {
			if (rig == null) goto LAB_026b08b0;
			actor = *(int *)&rig.writtenPf;
			if (0 < actor) {
				if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_Network_NetworkedPlayer.Find(actor);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,rig);
					if (!bVar1) {
						if (x == null) {
		LAB_026b08b0:
							ThrowNullReferenceException();
						}
						pFVar5 = x._object;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pFVar5,null);
						if (!bVar1) {
							pFVar5 = x._object;
							if (pFVar5 == null) goto LAB_026b08b0;
							pFVar6 = pFVar5._runner;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Implicit(pFVar6);
							if (bVar1) {
								if (pFVar5._runner == null) goto LAB_026b08b0;
								uVar3 = func_0x026bdfb8(pFVar5._runner,pFVar5,0);
								if ((uVar3 & 1) != 0) {
									pFVar4 = x._runner;
									pFVar6 = rig._runner;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = FUN_0546718c(pFVar4,pFVar6);
									return (bool)(~bVar2 & 1);
								}
							}
						}
					}
				}
			}
		}
		return true;
	}

	private void OnHubKick(string reason)
	{
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o *extraout_x1_01;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,reason);
			reason = extraout_x1_00;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,reason);
		}
		if (pcRam0000000005e19ac8 == (code *)0x0) {
			pcRam0000000005e19ac8 = (code *)func_0x026009d0(&UNK_01161197 /* constant table: int[] {1953066581, 1735279993, 778399337, 1819308097} */);
		}
		(*pcRam0000000005e19ac8)(0);
		return;
	}

	private void Kill(string reason)
	{
		bool bVar1;
		System_String_o *pSVar2;
		OculusVisualizerComponent_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		ulong uVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		MethodInfo *method_00;
		Wardraft_Network_FusionSession_o *__this_01;

		if (this.killing != false) {
			return;
		}
		this.killing = true;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		pSVar2 = "none";
		if (bVar1) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_01);
			pSVar2 = "none";
			if (bVar1) {
				pSVar2 = Wardraft_Network_FusionSession.get_ReportedSessionName(__this_01);
			}
		}
		pSVar2 = System_String.Concat("match=",pSVar2," reason=",reason);
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Hub_WardraftHubLink.Flag("kill",pSVar2,2);
		pSVar3 = OculusVisualizerComponent.KillSoon(__this_00,method_00);
		if (pSVar3 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar5,uVar6,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar4 = (*pcRam0000000005e1aed0)(this);
			if ((uVar4 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar3);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar5 = func_0x02600c80();
			uVar6 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar5,uVar6,0);
		}
		uVar6 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar5,uVar6);
	}

	[IteratorStateMachine(typeof(OculusVisualizerComponent.<KillSoon>d__16))]
	private IEnumerator KillSoon()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(OculusVisualizerComponent_<KillSoon>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	public void .ctor()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_String_o *pSVar3;
		System_Collections_Generic_List_string__o *__this_00;
		MethodInfo *extraout_x1;
		System_String_array *pSVar4;
		int *piVar5;
		int *piVar6;
		System_String_array **ppSVar7;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<string>__ctor__);
		pSVar3 = "Display";
		pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
		if (__this_00 != null) {
			piVar6 = &__this_00._version;
			*piVar6 = *piVar6 + 1;
			ppSVar7 = &__this_00._items;
			pSVar4 = *ppSVar7;
			piVar5 = &__this_00._size;
			uVar1 = *piVar5;
			if (pSVar4 != null) {
				if (uVar1 < (uint)pSVar4.Length) {
					*piVar5 = uVar1 + 1;
					pSVar4[(int)uVar1] = pSVar3;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pSVar3 = "StatisticsRootCanvas";
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				*piVar6 = *piVar6 + 1;
				pSVar4 = *ppSVar7;
				if (pSVar4 != null) {
					uVar1 = *piVar5;
					if (uVar1 < (uint)pSVar4.Length) {
						*piVar5 = uVar1 + 1;
						pSVar4[(int)uVar1] = pSVar3;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					pSVar3 = "Canvas";
					pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
					*piVar6 = *piVar6 + 1;
					pSVar4 = *ppSVar7;
					if (pSVar4 != null) {
						uVar1 = *piVar5;
						if (uVar1 < (uint)pSVar4.Length) {
							*piVar5 = uVar1 + 1;
							pSVar4[(int)uVar1] = pSVar3;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar3,*(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pSVar3 = "Canvas TMP";
						pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
						*piVar6 = *piVar6 + 1;
						pSVar4 = *ppSVar7;
						if (pSVar4 != null) {
							uVar1 = *piVar5;
							if (uVar1 < (uint)pSVar4.Length) {
								*piVar5 = uVar1 + 1;
								pSVar4[(int)uVar1] = pSVar3;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							pSVar3 = "Canvas UI Text";
							pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
							*piVar6 = *piVar6 + 1;
							pSVar4 = *ppSVar7;
							if (pSVar4 != null) {
								uVar1 = *piVar5;
								if (uVar1 < (uint)pSVar4.Length) {
									*piVar5 = uVar1 + 1;
									pSVar4[(int)uVar1] = pSVar3;
									func_0x026009b8();
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								pSVar3 = "Climb Interactable Info";
								pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
								*piVar6 = *piVar6 + 1;
								pSVar4 = *ppSVar7;
								if (pSVar4 != null) {
									uVar1 = *piVar5;
									if (uVar1 < (uint)pSVar4.Length) {
										*piVar5 = uVar1 + 1;
										pSVar4[(int)uVar1] = pSVar3;
										func_0x026009b8();
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
									pSVar3 = "Destinations Display";
									pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
									*piVar6 = *piVar6 + 1;
									pSVar4 = *ppSVar7;
									if (pSVar4 != null) {
										uVar1 = *piVar5;
										if (uVar1 < (uint)pSVar4.Length) {
											*piVar5 = uVar1 + 1;
											pSVar4[(int)uVar1] = pSVar3;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										pSVar3 = "Gaze Interactable Info";
										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
										*piVar6 = *piVar6 + 1;
										pSVar4 = *ppSVar7;
										if (pSVar4 != null) {
											uVar1 = *piVar5;
											if (uVar1 < (uint)pSVar4.Length) {
												*piVar5 = uVar1 + 1;
												pSVar4[(int)uVar1] = pSVar3;
												func_0x026009b8();
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
											}
											pSVar3 = "Gaze Select/Deselect Interactable Info";
											pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
											*piVar6 = *piVar6 + 1;
											pSVar4 = *ppSVar7;
											if (pSVar4 != null) {
												uVar1 = *piVar5;
												if (uVar1 < (uint)pSVar4.Length) {
													*piVar5 = uVar1 + 1;
													pSVar4[(int)uVar1] = pSVar3;
													func_0x026009b8();
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
												pSVar3 = "Grab Interactable Info";
												pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
												*piVar6 = *piVar6 + 1;
												pSVar4 = *ppSVar7;
												if (pSVar4 != null) {
													uVar1 = *piVar5;
													if (uVar1 < (uint)pSVar4.Length) {
														*piVar5 = uVar1 + 1;
														pSVar4[(int)uVar1] = pSVar3;
														func_0x026009b8();
													}
													else {
														System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													}
													pSVar3 = "Group Presence Display";
													pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
													*piVar6 = *piVar6 + 1;
													pSVar4 = *ppSVar7;
													if (pSVar4 != null) {
														uVar1 = *piVar5;
														if (uVar1 < (uint)pSVar4.Length) {
															*piVar5 = uVar1 + 1;
															pSVar4[(int)uVar1] = pSVar3;
															func_0x026009b8();
														}
														else {
															System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
														}
														pSVar3 = "Hand Scroll View";
														pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
														*piVar6 = *piVar6 + 1;
														pSVar4 = *ppSVar7;
														if (pSVar4 != null) {
															uVar1 = *piVar5;
															if (uVar1 < (uint)pSVar4.Length) {
																*piVar5 = uVar1 + 1;
																pSVar4[(int)uVar1] = pSVar3;
																func_0x026009b8();
															}
															else {
																System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
															}
															pSVar3 = "Header";
															pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
															*piVar6 = *piVar6 + 1;
															pSVar4 = *ppSVar7;
															if (pSVar4 != null) {
																uVar1 = *piVar5;
																if (uVar1 < (uint)pSVar4.Length) {
																	*piVar5 = uVar1 + 1;
																	pSVar4[(int)uVar1] = pSVar3;
																	func_0x026009b8();
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																}
																pSVar3 = "InGameMenu";
																pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																*piVar6 = *piVar6 + 1;
																pSVar4 = *ppSVar7;
																if (pSVar4 != null) {
																	uVar1 = *piVar5;
																	if (uVar1 < (uint)pSVar4.Length) {
																		*piVar5 = uVar1 + 1;
																		pSVar4[(int)uVar1] = pSVar3;
																		func_0x026009b8();
																	}
																	else {
																		System_Collections_Generic_List<object>.AddWithResize(__this_00, pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																	}
																	pSVar3 = "Input Field Global Keyboard";
																	pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																	*piVar6 = *piVar6 + 1;
																	pSVar4 = *ppSVar7;
																	if (pSVar4 != null) {
																		uVar1 = *piVar5;
																		if (uVar1 < (uint)pSVar4.Length) {
																			*piVar5 = uVar1 + 1;
																			pSVar4[(int)uVar1] = pSVar3;
																			func_0x026009b8();
																		}
																		else {
																			System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																		}
																		pSVar3 = "Input Field Global Keyboard (Always Observe)";
																		pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																		*piVar6 = *piVar6 + 1;
																		pSVar4 = *ppSVar7;
																		if (pSVar4 != null) {
																			uVar1 = *piVar5;
																			if (uVar1 < (uint)pSVar4.Length) {
																				*piVar5 = uVar1 + 1;
																				pSVar4[(int)uVar1] = pSVar3;
																				func_0x026009b8();
																			}
																			else {
																				System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																			}
																			pSVar3 = "Input Field Global Keyboard (Character Limit)";
																			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																			*piVar6 = *piVar6 + 1;
																			pSVar4 = *ppSVar7;
																			if (pSVar4 != null) {
																				uVar1 = *piVar5;
																				if (uVar1 < (uint)pSVar4.Length) {
																					*piVar5 = uVar1 + 1;
																					pSVar4[(int)uVar1] = pSVar3;
																					func_0x026009b8();
																				}
																				else {
																					System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																				}
																				pSVar3 = "Input Field Global Keyboard (Clear text on open)";
																				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																				*piVar6 = *piVar6 + 1;
																				pSVar4 = *ppSVar7;
																				if (pSVar4 != null) {
																					uVar1 = *piVar5;
																					if (uVar1 < (uint)pSVar4.Length) {
																						*piVar5 = uVar1 + 1;
																						pSVar4[(int)uVar1] = pSVar3;
																						func_0x026009b8();
																					}
																					else {
																						System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																					}
																					pSVar3 = "Input Field Global Keyboard (Update on Submit)";
																					pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																					*piVar6 = *piVar6 + 1;
																					pSVar4 = *ppSVar7;
																					if (pSVar4 != null) {
																						uVar1 = *piVar5;
																						if (uVar1 < (uint)pSVar4.Length) {
																							*piVar5 = uVar1 + 1;
																							pSVar4[(int)uVar1] = pSVar3;
																							func_0x026009b8();
																						}
																						else {
																							System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																						}
																						pSVar3 = "Input Field World Keyboard";
																						pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																						*piVar6 = *piVar6 + 1;
																						pSVar4 = *ppSVar7;
																						if (pSVar4 != null) {
																							uVar1 = *piVar5;
																							if (uVar1 < (uint)pSVar4.Length) {
																								*piVar5 = uVar1 + 1;
																								pSVar4[(int)uVar1] = pSVar3;
																								func_0x026009b8();
																							}
																							else {
																								System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																							}
																							pSVar3 = "Input Field World Keyboard (Always observe)";
																							pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																							*piVar6 = *piVar6 + 1;
																							pSVar4 = *ppSVar7;
																							if (pSVar4 != null) {
																								uVar1 = *piVar5;
																								if (uVar1 < (uint)pSVar4.Length) {
																									*piVar5 = uVar1 + 1;
																									pSVar4[(int)uVar1] = pSVar3;
																									func_0x026009b8();
																								}
																								else {
																									System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																								}
																								pSVar3 = "Input Field World Keyboard (Character Limit)";
																								pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																								*piVar6 = *piVar6 + 1;
																								pSVar4 = *ppSVar7;
																								if (pSVar4 != null) {
																									uVar1 = *piVar5;
																									if (uVar1 < (uint)pSVar4.Length) {
																										*piVar5 = uVar1 + 1;
																										pSVar4[(int)uVar1] = pSVar3;
																										func_0x026009b8();
																									}
																									else {
																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																									}
																									pSVar3 = "Input Field World Keyboard (Clear on Submit)";
																									pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																									*piVar6 = *piVar6 + 1;
																									pSVar4 = *ppSVar7;
																									if (pSVar4 != null) {
																										uVar1 = *piVar5;
																										if (uVar1 < (uint)pSVar4.Length) {
																											*piVar5 = uVar1 + 1;
																											pSVar4[(int)uVar1] = pSVar3;
																											func_0x026009b8();
																										}
																										else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Interactive Controls";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Keyboard Canvas Root";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Label";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "LeaderboardCanvas";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Manipulation";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "ModalSingleButton";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Poke Interactions Info";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Rich Presence Display";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Scrollview Canvas";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "SimulatorUIPanel";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "SnapSocketTitle";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Touchpad Flat";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "UI";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "UI Poke Components";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "UI Sample";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "Wrist Button UI";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "XR Device Simulator UI";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										pSVar3 = "UI Canvas";
																										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
																										*piVar6 = *piVar6 + 1;
																										pSVar4 = *ppSVar7;
																										if (pSVar4 != null) {
																											uVar1 = *piVar5;
																											if (uVar1 < (uint)pSVar4.Length) {
																												*piVar5 = uVar1 + 1;
																												pSVar4[(int)uVar1] = pSVar3;
																												func_0x026009b8();
																											}
																											else {

																										System_Collections_Generic_List<object>.AddWithResize( __this_00,pSVar3, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																										}
																										this.iArrayList = __this_00;
																										func_0x026009b8(&this.iArrayList,__this_00);
																										this.joinedSession = "";
																										func_0x026009b8();
																										this.recorderLookAt = -10.0;
																										if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										return;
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
		ThrowNullReferenceException();
	}
}

