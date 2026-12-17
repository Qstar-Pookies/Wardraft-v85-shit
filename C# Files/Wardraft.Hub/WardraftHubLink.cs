// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct WardraftHubLink.PendingFlag // TypeDefIndex: 687
{
	// Fields
	public string type; // 0x0
	public string details; // 0x8
	public int severity; // 0x10
}

// Namespace: 
private sealed class WardraftHubLink.LinkRunner : MonoBehaviour // TypeDefIndex: 688
{
	// Fields
	private static WardraftHubLink.LinkRunner instance; // 0x0
	private float entitledSince; // 0x20

	// Methods

	public static void Ensure()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Hub_WardraftHubLink_LinkRunner_StaticFields *pWVar4;
		Wardraft_Hub_WardraftHubLink_LinkRunner_o *pWVar5;

		pWVar5 = Wardraft_Hub_WardraftHubLink_LinkRunner.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[HubLink]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<WardraftHubLink_LinkRunner>__);
			Wardraft_Hub_WardraftHubLink_LinkRunner.instance = pWVar5;
			pWVar4 = Wardraft_Hub_WardraftHubLink_LinkRunner_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	private void OnApplicationPause(bool p)
	{
		bool bVar1;
		Wardraft_Hub_WardraftHubLink_c *pWVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		float *pfVar5;
		byte bVar6;
		float fVar7;
		float __this_00;
		float fStack_34;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = Wardraft_Hub_WardraftHubLink.unfocused & 1;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pWVar4.paused = p;
		pWVar4.unfocused = (bool)bVar6;
		if (p) {
			bVar1 = false;
		}
		else {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar6 = Wardraft_Hub_WardraftHubLink.unfocused;
			}
			bVar1 = bVar6 == 0;
		}
		fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pfVar5 = &pWVar4.awaySince;
		fStack_34 = *pfVar5;
		if (bVar1) {
			if (0.0 <= fStack_34) {
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pfVar5 = &Wardraft_Hub_WardraftHubLink.awaySince;
					fStack_34 = *pfVar5;
				}
				pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
				fStack_34 = fVar7 - fStack_34;
				*pfVar5 = -1.0;
				if (60.0 <= fStack_34) {
					if ((pWVar2._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					bVar1 = Wardraft_Hub_WardraftHubLink.get_Device(pWVar2);
					if (bVar1) {
						pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
						if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Hub_WardraftHubLink.get_LoggedIn(pWVar2);
						pSVar3 = System_Single.ToString(__this_00,&fStack_34, "F0");
						if (bVar1) {
							pSVar3 = System_String.Concat("resumed after ",pSVar3," s away");
							method_00 = extraout_x1;
							if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
								method_00 = extraout_x1_00;
							}
							Wardraft_Hub_WardraftHubLink.BeginIntegrityCheck(pSVar3,method_00);
						}
						else {
							pSVar3 = System_String.Concat("[Hub] back after ",pSVar3," s: no PlayFab login, no integrity check possible.");
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar3);
						}
					}
				}
			}
		}
		else if (fStack_34 < 0.0) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			pWVar4.awaySince = fVar7;
		}
		return;
	}

	private void OnApplicationFocus(bool f)
	{
		bool bVar1;
		Wardraft_Hub_WardraftHubLink_c *pWVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		float *pfVar5;
		byte bVar6;
		float fVar7;
		float __this_00;
		float fStack_34;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Hub_WardraftHubLink.paused;
		bVar6 = ~f & 1;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pWVar4.paused = (bool)(bVar1 & 1);
		pWVar4.unfocused = (bool)bVar6;
		if ((bVar1 & 1U) == 0) {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar6 = Wardraft_Hub_WardraftHubLink.unfocused;
			}
			bVar1 = bVar6 == 0;
		}
		else {
			bVar1 = false;
		}
		fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pfVar5 = &pWVar4.awaySince;
		fStack_34 = *pfVar5;
		if (bVar1) {
			if (0.0 <= fStack_34) {
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pfVar5 = &Wardraft_Hub_WardraftHubLink.awaySince;
					fStack_34 = *pfVar5;
				}
				pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
				fStack_34 = fVar7 - fStack_34;
				*pfVar5 = -1.0;
				if (60.0 <= fStack_34) {
					if ((pWVar2._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					bVar1 = Wardraft_Hub_WardraftHubLink.get_Device(pWVar2);
					if (bVar1) {
						pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
						if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Hub_WardraftHubLink.get_LoggedIn(pWVar2);
						pSVar3 = System_Single.ToString(__this_00,&fStack_34, "F0");
						if (bVar1) {
							pSVar3 = System_String.Concat("resumed after ",pSVar3," s away");
							method_00 = extraout_x1;
							if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
								method_00 = extraout_x1_00;
							}
							Wardraft_Hub_WardraftHubLink.BeginIntegrityCheck(pSVar3,method_00);
						}
						else {
							pSVar3 = System_String.Concat("[Hub] back after ",pSVar3," s: no PlayFab login, no integrity check possible.");
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar3);
						}
					}
				}
			}
		}
		else if (fStack_34 < 0.0) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			pWVar4.awaySince = fVar7;
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		System_Collections_Generic_Queue_WardraftHubLink_PendingFlag__o *pSVar3;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		System_String_o **ppSVar5;
		System_String_o **ppSVar6;
		float fVar7;
		undefined4 uStack_24;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar3 = Wardraft_Hub_WardraftHubLink.pendingFlags;
		if (0 < *(int *)(pSVar3 + 0x20)) {
			method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
			}
			Wardraft_Hub_WardraftHubLink.PumpFlags(method_00);
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Hub_WardraftHubLink.launchHold == false) {
			return;
		}
		fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (pWVar4.integrityRunning != false) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			if (pWVar4.integrityGiveUpAt <= fVar7) {
				uStack_24 = 0x42200000;
				pSVar2 = System_Single.ToString(pWVar4.integrityGiveUpAt,&uStack_24);
				ppSVar5 = &"the check gave up after ";
				ppSVar6 = &" s";
				goto LAB_02879d5c;
			}
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Backend_OnlineGate.Has(0);
		if (bVar1) {
			this.entitledSince = -1.0;
			return;
		}
		if (this.entitledSince < 0.0) {
			this.entitledSince = fVar7;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Hub_WardraftHubLink.integrityRunning != false) {
			return;
		}
		fVar7 = fVar7 - this.entitledSince;
		if (fVar7 < 90.0) {
			return;
		}
		uStack_24 = 0x42b40000;
		pSVar2 = System_Single.ToString(fVar7,&uStack_24);
		ppSVar5 = &"no check started within ";
		ppSVar6 = &" s of the entitlement";
		LAB_02879d5c:
		pSVar2 = System_String.Concat(*ppSVar5,pSVar2,*ppSVar6);
		method_01 = extraout_x1_01;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
			method_01 = extraout_x1_02;
		}
		Wardraft_Hub_WardraftHubLink.ReleaseLaunchHold(pSVar2,method_01);
		return;
	}

	public void .ctor()
	{
		this.entitledSince = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class WardraftHubLink.<>c // TypeDefIndex: 689
{
	// Fields
	public static readonly WardraftHubLink.<>c <>9; // 0x0
	public static Action<string> <>9__38_0; // 0x8
	public static Action<Action<bool>> <>9__41_0; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Hub_WardraftHubLink___c_o *this;
		Wardraft_Hub_WardraftHubLink___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Hub_WardraftHubLink_<>c.__9 = this;
		pWVar4 = Wardraft_Hub_WardraftHubLink_<>c_TypeInfo.static_fields;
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

	internal void <Install>b__38_0(string _)
	{
		System_String_o *extraout_x1;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,__);
		}
		WardraftHub.ReportNow();
		return;
	}

	internal void <BeginIntegrityCheck>b__41_0(Action<bool> d)
	{
		WardraftHub_c *method_00;
		WardraftHub_o *pWVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		WardraftHub_o *__this_00;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = WardraftHub_TypeInfo;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pWVar1 = WardraftHub.Ensure(method_00);
		__this_00 = WardraftHub.instance;
		if ((__this_00 != null) && (pSVar2 = WardraftHub.Integrity(__this_00,d,method), pWVar1 != null)) {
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
				uVar3 = (*pcRam0000000005e1aed0)(pWVar1);
				if ((uVar3 & 1) != 0) {
					if (pcRam0000000005e1aee0 == (code *)0x0) {
						pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					(*pcRam0000000005e1aee0)(pWVar1,pSVar2);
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
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHubLink.<>c__DisplayClass41_0 // TypeDefIndex: 690
{
	// Fields
	public int gen; // 0x10
	public string why; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <BeginIntegrityCheck>b__1(bool passed)
	{
		System_String_o **ppSVar1;
		int iVar2;
		System_String_array *values;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		undefined1 auStack_38 [4];
		System_Nullable_bool__o aSStack_34 [2];

		aSStack_34[0].hasValue = false;
		aSStack_34[0].value = false;
		auStack_38[0] = 0;
		iVar2 = this.gen;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (iVar2 != pWVar4.integrityGen) {
			pSVar3 = System_String.Concat("[Hub] a late answer of an integrity check that was given up (",this.why,"): ignored.");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
			return;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		}
		pWVar4.integrityRunning = false;
		values = func_0x02600adc(string___TypeInfo,7);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "[Hub] integrity check done (";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = this.why;
					func_0x026009b8(values.m_Items + 1);
					if (2 < (uint)values.Length) {
						values[2] = "): ";
						func_0x026009b8(values.m_Items + 2);
						ppSVar1 = &"passed / not enforced";
						if (!passed) {
							ppSVar1 = &"NOT passed";
						}
						if (3 < (uint)values.Length) {
							values[3] = *ppSVar1;
							func_0x026009b8(values.m_Items + 3);
							if (4 < (uint)values.Length) {
								values[4] = " (result ";
								func_0x026009b8();
								if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								aSStack_34[0] = WardraftHub._IntegrityPassed_k__BackingField;
								pSVar3 = "none";
								if (((ushort)aSStack_34[0] & 0xff) != 0) {
									if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									aSStack_34[0] = WardraftHub._IntegrityPassed_k__BackingField;
									auStack_38[0] = System_Nullable<bool>.get_Value(aSStack_34, Method_System_Nullable<bool>_get_Value__);
									if ((bool_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(bool_TypeInfo);
									}
									pSVar3 = System_Boolean.ToString(SUB81(auStack_38,0));
								}
								if (5 < (uint)values.Length) {
									values[5] = pSVar3;
									func_0x026009b8(values.m_Items + 5);
									if (6 < (uint)values.Length) {
										values[6] = ")";
										func_0x026009b8();
										pSVar3 = System_String.Concat(values);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar3);
										method_00 = extraout_x1;
										if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											method_00 = extraout_x1_00;
										}
										Wardraft_Hub_WardraftHubLink.ReleaseLaunchHold("the check answered",method_00);
										return;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct WardraftHubLink.<LeaveSoon>d__68 : IAsyncStateMachine // TypeDefIndex: 691
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncVoidMethodBuilder <>t__builder; // 0x8
	private float <until>5__2; // 0x28
	private YieldAwaitable.YieldAwaiter <>u__1; // 0x2C

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_FusionSession_o *__this_00;
		Wardraft_CargoPlane_PlaneFlow_o *x;
		float fVar3;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_40 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_38 [8];

		aSStack_38[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_40[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		if (this.__1__state == 0) {
			aSStack_38[0] = this.__u__1;
			this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
			this.__1__state = -1;
			goto LAB_0287a5b4;
		}
		fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
		this._until_5__2 = fVar3 + 30.0;
		do {
			fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
			if (this._until_5__2 <= fVar3) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.LogWarning("[Hub] kick: no trip could start within 30 s.");
		LAB_0287a6f4:
				this.__1__state = -2;
				System_Runtime_CompilerServices_AsyncVoidMethodBuilder.SetResult(&this.__t__builder);
				return;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 == 0) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.LeaveParty();
				goto LAB_0287a6f4;
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if (__this_00 != null) {
					Wardraft_Network_FusionSession.Disconnect(__this_00);
				}
				goto LAB_0287a6f4;
			}
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
			if (!bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Destinations.get_Switching();
				if (!bVar1) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Destinations.LeaveParty();
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneFlow.Travel(0);
					goto LAB_0287a6f4;
				}
			}
			if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aSStack_40[0] = System_Threading_Tasks_Task.Yield();
			aSStack_38[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_40);
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_38);
			if (!bVar1) {
				this.__1__state = 0;
				this.__u__1 = aSStack_38[0];
				System_Runtime_CompilerServices_AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_WardraftHubLink_<LeaveSoon>d__68>(&this.__t__builder,aSStack_38,this,  Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_WardraftHubLink_<LeaveSoon>d__68>__);
				return;
			}
		LAB_0287a5b4:
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_38);
		} while( true );
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncMethodBuilderCore_o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		pSVar1 = &(this.__t__builder).m_coreState;
		if (stateMachine == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"stateMachine");
			FUN_04a9ebd0(uVar6,uVar5,0);
			uVar5 = func_0x02600a20(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02600b5c(uVar6,uVar5);
		}
		if (pSVar1.m_stateMachine == null) {
			pSVar1.m_stateMachine = stateMachine;
			if (iRam0000000006032b30 != 0) {
				puVar2 = (ulong *)(((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar3 = '\x01';
					bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
					if (bVar4) {
						*puVar2 = *puVar2 | 1L << ((ulong)pSVar1 >> 0xc & 0x3f);
						cVar3 = ExclusiveMonitorsStatus();
					}
				} while (cVar3 != '\0');
			}
			return;
		}
		uVar6 = func_0x02600a20(&"The builder was not properly initialized.",stateMachine,0);
		message = FUN_04b938c4(uVar6,0);
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_InvalidOperationException.ctor(__this_00,message);
		uVar6 = func_0x02600a20(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02600b5c(__this_00,uVar6);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHubLink.<WaitIntegrity>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 692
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
		bool bVar1;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		MethodInfo *extraout_x1;

		if ((uint)this.__1__state < 2) {
			this.__1__state = -1;
			method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
			}
			bVar1 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending(method_00);
			if (bVar1) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Hub_WardraftHubLink_<WaitIntegrity>d__44_System_Collections_IEnumerator_Reset__);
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
private struct WardraftHubLink.<WaitIntegrityAsync>d__45 : IAsyncStateMachine // TypeDefIndex: 693
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	private YieldAwaitable.YieldAwaiter <>u__1; // 0x20

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_30 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_28 [8];

		aSStack_28[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_30[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		if (this.__1__state != 0) goto LAB_0287aa0c;
		aSStack_28[0] = this.__u__1;
		this.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		this.__1__state = -1;
		do {
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_28);
		LAB_0287aa0c:
			method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Hub_WardraftHubLink.get_IntegrityPending(method_00);
			if (!bVar1) {
				this.__1__state = -2;
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
				return;
			}
			if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aSStack_30[0] = System_Threading_Tasks_Task.Yield();
			aSStack_28[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_30);
			if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_28);
		} while (bVar1);
		this.__1__state = 0;
		this.__u__1 = aSStack_28[0];
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_WardraftHubLink_<WaitIntegrityAsync>d__45>(&this.__t__builder,aSStack_28,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_WardraftHubLink_<WaitIntegrityAsync>d__45>__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo._2). cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam0000000006032b30 != 0) {
					puVar2 = (ulong *)(((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
						if (bVar4) {
							*puVar2 = *puVar2 | 1L << ((ulong)pSVar1 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
			uVar6 = func_0x02600a20(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_04b938c4(uVar6,0);
			func_0x02600a20(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02600c80();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar6 = func_0x02600a20(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02600b5c(__this_00,uVar6);
		}
		func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
		uVar6 = func_0x02600c80();
		uVar5 = func_0x02600a20(&"stateMachine");
		FUN_04a9ebd0(uVar6,uVar5,0);
		uVar5 = func_0x02600a20(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02600b5c(uVar6,uVar5);
	}
}

// Namespace: Wardraft.Hub
public static class WardraftHubLink // TypeDefIndex: 694
{
	// Fields
	private static bool installed; // 0x0
	private static bool integrityRunning; // 0x1
	private static float integrityGiveUpAt; // 0x4
	private static bool launchHold; // 0x8
	private static int integrityGen; // 0xC
	public const float IntegrityMaxWaitSeconds = 40;
	public const float ResumeRecheckSeconds = 60;
	public const float LaunchHoldMaxSeconds = 90;
	public const int MaxFlagsPerMinute = 8;
	private const float GiveUpSeconds = 40;
	private const float ResumeSeconds = 60;
	private const float HoldMaxSeconds = 90;
	[CompilerGenerated]
	private static int <Kicks>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <ChecksStarted>k__BackingField; // 0x14
	[CompilerGenerated]
	private static string <LastCheckReason>k__BackingField; // 0x18
	private static float awaySince; // 0x20
	private static bool paused; // 0x24
	private static bool unfocused; // 0x25
	private static readonly Queue<WardraftHubLink.PendingFlag> pendingFlags; // 0x28
	private static readonly Queue<float> sentAt; // 0x30
	[CompilerGenerated]
	private static int <FlagsSent>k__BackingField; // 0x38
	[CompilerGenerated]
	private static int <FlagsDropped>k__BackingField; // 0x3C

	// Properties
	private static bool RealDevice { get; }
	private static bool RealLoggedIn { get; }
	private static bool Device { get; }
	private static bool LoggedIn { get; }
	public static bool IntegrityPending { get; }
	public static int Kicks { get; set; }
	public static int ChecksStarted { get; set; }
	public static string LastCheckReason { get; set; }
	public static bool LaunchHold { get; }
	private static bool ResumeDue { get; }
	public static int FlagsSent { get; set; }
	public static int FlagsDropped { get; set; }

	// Methods

	private static bool get_RealDevice()
	{
		bool bVar1;
		int iVar2;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_platform();
		if (iVar2 == 0xb) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Application.get_isEditor();
			if (!bVar1) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Backend_BackendBoot.get_IsBot();
				return !bVar1;
			}
		}
		return false;
	}

	private static bool get_RealLoggedIn()
	{
		ushort uVar1;
		undefined1 uVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Backend_IAccountService_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Backend_IAccountService_o *pWVar7;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Backend_BackendBoot._Account_k__BackingField == null) {
			return false;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
					pVVar3 = pWVar4.vtable + (*piVar6 + 1);
					goto LAB_02877590;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02877590:
		uVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return (bool)uVar2;
	}

	private static bool get_Device()
	{
		bool bVar1;
		int iVar2;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_platform();
		if (iVar2 == 0xb) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Application.get_isEditor();
			if (!bVar1) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Backend_BackendBoot.get_IsBot();
				return !bVar1;
			}
		}
		return false;
	}

	private static bool get_LoggedIn()
	{
		ushort uVar1;
		undefined1 uVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Backend_IAccountService_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Backend_IAccountService_o *pWVar7;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Backend_BackendBoot._Account_k__BackingField == null) {
			return false;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
		pWVar4 = pWVar7.klass;
		uVar1._0_1_ = (pWVar4._2).rank;
		uVar1._1_1_ = (pWVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pWVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
					pVVar3 = pWVar4.vtable + (*piVar6 + 1);
					goto LAB_02877590;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(pWVar7,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02877590:
		uVar2 = (*pVVar3.methodPtr)(pWVar7,pVVar3.method);
		return (bool)uVar2;
	}

	public static bool get_IntegrityPending()
	{
		ushort uVar1;
		undefined1 uVar2;
		bool bVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		Wardraft_Backend_IAccountService_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Backend_IAccountService_o *pWVar8;
		float fVar9;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Hub_WardraftHubLink.integrityRunning != false) {
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar9 < Wardraft_Hub_WardraftHubLink.integrityGiveUpAt) {
				return true;
			}
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (0.0 <= Wardraft_Hub_WardraftHubLink.awaySince) {
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (60.0 <= fVar9 - Wardraft_Hub_WardraftHubLink.awaySince) {
				method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Hub_WardraftHubLink.get_Device(method_00);
				if (bVar3) {
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Backend_BackendBoot._Account_k__BackingField == null) {
						return false;
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar8 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
					pWVar5 = pWVar8.klass;
					uVar1._0_1_ = (pWVar5._2).rank;
					uVar1._1_1_ = (pWVar5._2).minimumAlignment;
					uVar6 = (ulong)uVar1;
					if (uVar6 != 0) {
						piVar7 = &((pWVar5._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar4 = pWVar5.vtable + (*piVar7 + 1);
								goto LAB_02877590;
							}
							uVar6 = uVar6 - 1;
							piVar7 = piVar7 + 4;
						} while (uVar6 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02877590:
					uVar2 = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
					return (bool)uVar2;
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	public static int get_Kicks()
	{
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Hub_WardraftHubLink._Kicks_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Kicks(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
		}
		Wardraft_Hub_WardraftHubLink._Kicks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ChecksStarted()
	{
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ChecksStarted(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
		}
		Wardraft_Hub_WardraftHubLink._ChecksStarted_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastCheckReason()
	{
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Hub_WardraftHubLink._LastCheckReason_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastCheckReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Hub_WardraftHubLink._LastCheckReason_k__BackingField;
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

	public static bool get_LaunchHold()
	{
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Hub_WardraftHubLink.launchHold;
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Boot()
	{
		System_String_o *pSVar1;
		bool bVar2;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;

		Wardraft_Hub_WardraftHubLink_LinkRunner.Ensure(method);
		method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Hub_WardraftHubLink.get_Device(method_00);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Hub_WardraftHubLink.launchHold = true;
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Backend_OnlineGate.Close(5);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = "[Hub] launch: online gate held until this launch's integrity check answers.";
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar3)(pUVar8,3,pSVar1,puVar3[1]);
		return;
	}

	public static void OnLoggedIn()
	{
		System_Func_string__o *this;
		System_Func_string__o **ppSVar1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		System_Action_string__o *pSVar4;
		System_Action_string__o **ppSVar5;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar6;
		Wardraft_Hub_WardraftHubLink___c_o *object;
		int iStack_24;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Hub_WardraftHubLink.installed != false) {
			return;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log("[Hub] PlayFab login done: hub check-ins enabled.");
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (pWVar6.installed == false) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			pWVar6.installed = true;
			this = func_0x02600c80(System_Func<string>_TypeInfo);
			System_Func<object>.ctor(this,0x0, (longlong)Method_Wardraft_Hub_WardraftHubLink_LocalName__,null);
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar1 = &WardraftHub.NicknameProvider;
			*ppSVar1 = this;
			func_0x026009b8(ppSVar1,this);
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Wardraft_Backend_MinVersion.get_VersionCode();
			if (iStack_24 < 1) {
				pSVar2 = 0x0;
			}
			else {
				pSVar2 = System_Int32.ToString((int)&iStack_24);
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &WardraftHub.BuildCode;
			*ppSVar3 = pSVar2;
			func_0x026009b8(ppSVar3,pSVar2);
			WardraftHub.NetworkVersion = "63";
			func_0x026009b8();
			pSVar4 = func_0x02600c80(System_Action<string>_TypeInfo);
			System_Action<object>.ctor(pSVar4,0x0, (longlong)Method_Wardraft_Hub_WardraftHubLink_OnKicked__,null);
			WardraftHub.add_Kicked(pSVar4);
			if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Hub_WardraftHubLink_<>c.__9__38_0;
			if (pSVar4 == null) {
				if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Hub_WardraftHubLink_<>c.__9;
				pSVar4 = func_0x02600c80(System_Action<string>_TypeInfo);
				System_Action<object>.ctor(pSVar4,object, (longlong)Method_Wardraft_Hub_WardraftHubLink_<>c_<Install>b__38_0__, 0x0);
				ppSVar5 = &Wardraft_Hub_WardraftHubLink_<>c.__9__38_0;
				*ppSVar5 = pSVar4;
				func_0x026009b8(ppSVar5,pSVar4);
			}
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_PlayerProfile.add_Changed(pSVar4);
		}
		return;
	}

	private static void Install()
	{
		System_Func_string__o *this;
		System_Func_string__o **ppSVar1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		System_Action_string__o *pSVar4;
		System_Action_string__o **ppSVar5;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar6;
		Wardraft_Hub_WardraftHubLink___c_o *object;
		int iStack_24;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (pWVar6.installed == false) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			pWVar6.installed = true;
			this = func_0x02600c80(System_Func<string>_TypeInfo);
			System_Func<object>.ctor(this,0x0, (longlong)Method_Wardraft_Hub_WardraftHubLink_LocalName__,null);
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar1 = &WardraftHub.NicknameProvider;
			*ppSVar1 = this;
			func_0x026009b8(ppSVar1,this);
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Wardraft_Backend_MinVersion.get_VersionCode();
			if (iStack_24 < 1) {
				pSVar2 = 0x0;
			}
			else {
				pSVar2 = System_Int32.ToString((int)&iStack_24);
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &WardraftHub.BuildCode;
			*ppSVar3 = pSVar2;
			func_0x026009b8(ppSVar3,pSVar2);
			WardraftHub.NetworkVersion = "63";
			func_0x026009b8();
			pSVar4 = func_0x02600c80(System_Action<string>_TypeInfo);
			System_Action<object>.ctor(pSVar4,0x0, (longlong)Method_Wardraft_Hub_WardraftHubLink_OnKicked__,null);
			WardraftHub.add_Kicked(pSVar4);
			if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Hub_WardraftHubLink_<>c.__9__38_0;
			if (pSVar4 == null) {
				if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Hub_WardraftHubLink_<>c.__9;
				pSVar4 = func_0x02600c80(System_Action<string>_TypeInfo);
				System_Action<object>.ctor(pSVar4,object, (longlong)Method_Wardraft_Hub_WardraftHubLink_<>c_<Install>b__38_0__, 0x0);
				ppSVar5 = &Wardraft_Hub_WardraftHubLink_<>c.__9__38_0;
				*ppSVar5 = pSVar4;
				func_0x026009b8(ppSVar5,pSVar4);
			}
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_PlayerProfile.add_Changed(pSVar4);
		}
		return;
	}

	private static string LocalName()
	{
		System_String_o *pSVar1;
		ushort uVar2;
		bool bVar3;
		System_String_o *value;
		VirtualInvokeData *pVVar4;
		Wardraft_Backend_IPlatformService_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Backend_IPlatformService_o *pWVar8;

		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		value = Wardraft_Player_PlayerProfile.get_Name();
		bVar3 = System_String.IsNullOrEmpty(value);
		if (bVar3) {
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
			value = 0x0;
			if (pWVar8 != null) {
				pWVar5 = pWVar8.klass;
				uVar2._0_1_ = (pWVar5._2).rank;
				uVar2._1_1_ = (pWVar5._2).minimumAlignment;
				uVar6 = (ulong)uVar2;
				if (uVar6 != 0) {
					piVar7 = &((pWVar5._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
							pVVar4 = pWVar5.vtable + (*piVar7 + 2);
							goto LAB_028780e8;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Backend_IPlatformService_TypeInfo,2);
		LAB_028780e8:
				value = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
			}
		}
		bVar3 = System_String.IsNullOrEmpty(value);
		pSVar1 = 0x0;
		if (!bVar3) {
			pSVar1 = value;
		}
		return pSVar1;
	}

	public static void BeginIntegrityCheck()
	{
		int iVar1;
		Il2CppObject *this;
		Wardraft_Hub_WardraftHubLink_c *pWVar2;
		System_String_o **ppSVar3;
		System_Action_Action_bool___o **ppSVar4;
		System_Action_bool__o *__this_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar5;
		void **ppvVar6;
		System_Action_object__o *__this_01;
		Wardraft_Hub_WardraftHubLink___c_o *object;
		System_String_o *pSVar7;
		float fVar8;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = "login";
		this =  func_0x02600c80(Wardraft_Hub_WardraftHubLink_<>c__DisplayClass41_0_TypeInfo);
		System_Object.ctor(this);
		ppvVar6 = &this[1].monitor;
		*ppvVar6 = pSVar7;
		func_0x026009b8(ppvVar6,pSVar7);
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Hub_WardraftHubLink.integrityRunning != false) {
			fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar8 < Wardraft_Hub_WardraftHubLink.integrityGiveUpAt) {
				return;
			}
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		iVar1 = pWVar5.integrityGen + 1;
		pWVar5.integrityGen = iVar1;
		*(int *)&this[1].klass = iVar1;
		pWVar5.integrityRunning = true;
		fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		Wardraft_Hub_WardraftHubLink.integrityGiveUpAt = fVar8 + 40.0;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		}
		iVar1 = pWVar2.static_fields._ChecksStarted_k__BackingField;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		}
		pWVar2.static_fields._ChecksStarted_k__BackingField = iVar1 + 1;
		pSVar7 = *ppvVar6;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		}
		ppSVar3 = &pWVar2.static_fields._LastCheckReason_k__BackingField;
		*ppSVar3 = pSVar7;
		func_0x026009b8(ppSVar3,pSVar7);
		pSVar7 = System_String.Concat("[Hub] integrity check started (",*ppvVar6,")");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar7);
		if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
		}
		__this_01 =  Wardraft_Hub_WardraftHubLink_<>c.__9__41_0;
		if (__this_01 == null) {
			if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
			}
			object = Wardraft_Hub_WardraftHubLink_<>c.__9;
			__this_01 = func_0x02600c80(System_Action<Action<bool>>_TypeInfo);
			System_Action<object>.ctor(__this_01,object, (longlong)Method_Wardraft_Hub_WardraftHubLink_<>c_<BeginIntegrityCheck>b__41_0__, 0x0);
			ppSVar4 = &Wardraft_Hub_WardraftHubLink_<>c.__9__41_0;
			*ppSVar4 = __this_01;
			func_0x026009b8(ppSVar4,__this_01);
		}
		__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
		System_Action<bool>.ctor(__this_00,this, (longlong) Method_Wardraft_Hub_WardraftHubLink_<>c__DisplayClass41_0_<BeginIntegrityCheck>b__1__, 0x0);
		if (__this_01 != null) {
			(*(code *)(__this_01).invoke_impl) ((__this_01).method_code,__this_00, (__this_01).method);
			return;
		}
		ThrowNullReferenceException();
	}

	public static void BeginIntegrityCheck(string why)
	{
		int iVar1;
		Il2CppObject *this;
		Wardraft_Hub_WardraftHubLink_c *pWVar2;
		System_String_o **ppSVar3;
		System_Action_Action_bool___o **ppSVar4;
		System_Action_bool__o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar5;
		void **ppvVar6;
		System_Action_object__o *__this_01;
		Wardraft_Hub_WardraftHubLink___c_o *object;
		System_String_o *pSVar7;
		float fVar8;

		this =  func_0x02600c80(Wardraft_Hub_WardraftHubLink_<>c__DisplayClass41_0_TypeInfo,method);
		System_Object.ctor(this);
		ppvVar6 = &this[1].monitor;
		*ppvVar6 = why;
		func_0x026009b8(ppvVar6,why);
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Hub_WardraftHubLink.integrityRunning != false) {
			fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar8 < Wardraft_Hub_WardraftHubLink.integrityGiveUpAt) {
				return;
			}
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		iVar1 = pWVar5.integrityGen + 1;
		pWVar5.integrityGen = iVar1;
		*(int *)&this[1].klass = iVar1;
		pWVar5.integrityRunning = true;
		fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		Wardraft_Hub_WardraftHubLink.integrityGiveUpAt = fVar8 + 40.0;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		}
		iVar1 = pWVar2.static_fields._ChecksStarted_k__BackingField;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		}
		pWVar2.static_fields._ChecksStarted_k__BackingField = iVar1 + 1;
		pSVar7 = *ppvVar6;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		}
		ppSVar3 = &pWVar2.static_fields._LastCheckReason_k__BackingField;
		*ppSVar3 = pSVar7;
		func_0x026009b8(ppSVar3,pSVar7);
		pSVar7 = System_String.Concat("[Hub] integrity check started (",*ppvVar6,")");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar7);
		if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
		}
		__this_01 =  Wardraft_Hub_WardraftHubLink_<>c.__9__41_0;
		if (__this_01 == null) {
			if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
			}
			object = Wardraft_Hub_WardraftHubLink_<>c.__9;
			__this_01 = func_0x02600c80(System_Action<Action<bool>>_TypeInfo);
			System_Action<object>.ctor(__this_01,object, (longlong)Method_Wardraft_Hub_WardraftHubLink_<>c_<BeginIntegrityCheck>b__41_0__, 0x0);
			ppSVar4 = &Wardraft_Hub_WardraftHubLink_<>c.__9__41_0;
			*ppSVar4 = __this_01;
			func_0x026009b8(ppSVar4,__this_01);
		}
		__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
		System_Action<bool>.ctor(__this_00,this, (longlong) Method_Wardraft_Hub_WardraftHubLink_<>c__DisplayClass41_0_<BeginIntegrityCheck>b__1__, 0x0);
		if (__this_01 != null) {
			(*(code *)(__this_01).invoke_impl) ((__this_01).method_code,__this_00, (__this_01).method);
			return;
		}
		ThrowNullReferenceException();
	}

	public static void LoginAttemptDone()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		System_String_o *pSVar3;
		System_Collections_Generic_HashSet_T__o *this;
		System_String_o *str1;
		Wardraft_Backend_OnlineGate_c *method_01;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		System_Action_o *pSVar5;
		Wardraft_Backend_OnlineGate_Reason_c *pWStack_38;
		undefined8 uStack_30;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (pWVar4.launchHold != false) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			if (pWVar4.integrityRunning == false) {
				method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_Hub_WardraftHubLink.get_LoggedIn(method_00);
				ppSVar1 = &"ok";
				if (!bVar2) {
					ppSVar1 = &"not done";
				}
				pSVar3 = System_String.Concat("no integrity check could run (PlayFab login ",*ppSVar1,")");
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
				}
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
				if (pWVar4.launchHold == false) {
					return;
				}
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
				}
				pWVar4.launchHold = false;
				pSVar3 = System_String.Concat("[Hub] launch integrity hold released: ",pSVar3,".");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this =  Wardraft_Backend_OnlineGate.closed;
				if (this != null) {
					bVar2 = System_Collections_Generic_HashSet<Int32Enum>.Remove(this,5, Method_System_Collections_Generic_HashSet<OnlineGate_Reason>_Remove__);
					if (bVar2) {
						pWStack_38 = Wardraft_Backend_OnlineGate_Reason_TypeInfo;
						uStack_30 = 0xffffffffffffffff;
						str1 = System_Enum.ToString(&pWStack_38);
						pSVar3 = str1;
						if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
							pSVar3 = func_0x02600b6c(Wardraft_Backend_OnlineGate_TypeInfo);
						}
						bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(pSVar3);
						ppSVar1 = &" -> online allowed";
						if (!bVar2) {
							ppSVar1 = &"";
						}
						pSVar3 = System_String.Concat("[Backend] SESSION_JOIN gate: ",str1," cleared",*ppSVar1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						method_01 = Wardraft_Backend_OnlineGate_TypeInfo;
						if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
							method_01 = func_0x02600b6c();
						}
						bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(method_01);
						if (bVar2) {
							if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar5 = Wardraft_Backend_OnlineGate.Opened;
							if (pSVar5 != null) {
								(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
							}
						}
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static void ReleaseLaunchHold(string why)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_Collections_Generic_HashSet_T__o *this;
		System_String_o *str1;
		Wardraft_Backend_OnlineGate_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		System_Action_o *pSVar5;
		Wardraft_Backend_OnlineGate_Reason_c *pWStack_38;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (pWVar4.launchHold == false) {
			return;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
			pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		}
		pWVar4.launchHold = false;
		pSVar3 = System_String.Concat("[Hub] launch integrity hold released: ",why,".");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar3);
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Backend_OnlineGate.closed;
		if (this != null) {
			bVar2 = System_Collections_Generic_HashSet<Int32Enum>.Remove(this,5, Method_System_Collections_Generic_HashSet<OnlineGate_Reason>_Remove__);
			if (bVar2) {
				pWStack_38 = Wardraft_Backend_OnlineGate_Reason_TypeInfo;
				str1 = System_Enum.ToString(&pWStack_38);
				pSVar3 = str1;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					pSVar3 = func_0x02600b6c(Wardraft_Backend_OnlineGate_TypeInfo);
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(pSVar3);
				ppSVar1 = &" -> online allowed";
				if (!bVar2) {
					ppSVar1 = &"";
				}
				pSVar3 = System_String.Concat("[Backend] SESSION_JOIN gate: ",str1," cleared",*ppSVar1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				method_00 = Wardraft_Backend_OnlineGate_TypeInfo;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(method_00);
				if (bVar2) {
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = Wardraft_Backend_OnlineGate.Opened;
					if (pSVar5 != null) {
						(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
					}
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WardraftHubLink.<WaitIntegrity>d__44))]
	public static IEnumerator WaitIntegrity()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Hub_WardraftHubLink_<WaitIntegrity>d__44_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	[AsyncStateMachine(typeof(WardraftHubLink.<WaitIntegrityAsync>d__45))]
	public static Task WaitIntegrityAsync()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *this;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
		Wardraft_Hub_WardraftHubLink__WaitIntegrityAsync_d__45_o WStack_50;

		WStack_50.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_50._33_7_ = 0;
		WStack_50.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		WStack_50.__1__state = 0;
		WStack_50._4_4_ = 0;
		WStack_50.__t__builder.m_builder.m_task = 0x0;
		WStack_50.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_68);
		this = ((ulong)&WStack_50 | 8);
		WStack_50.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_68.m_builder.m_coreState.m_defaultContextAction;
		WStack_50.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_68.m_builder.m_coreState.m_stateMachine;
		WStack_50.__t__builder.m_builder.m_task = SStack_68.m_builder.m_task;
		func_0x026009b8(this,0);
		WStack_50.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<WardraftHubLink_<WaitIntegrityAsync>d__45>(this,&WStack_50,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<WardraftHubLink_<WaitIntegrityAsync>d__45>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(this);
		return pSVar1;
	}

	private static bool get_ResumeDue()
	{
		ushort uVar1;
		undefined1 uVar2;
		bool bVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		Wardraft_Backend_IAccountService_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Backend_IAccountService_o *pWVar8;
		float fVar9;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (0.0 <= Wardraft_Hub_WardraftHubLink.awaySince) {
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (60.0 <= fVar9 - Wardraft_Hub_WardraftHubLink.awaySince) {
				method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar3 = Wardraft_Hub_WardraftHubLink.get_Device(method_00);
				if (bVar3) {
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Backend_BackendBoot._Account_k__BackingField == null) {
						return false;
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar8 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
					pWVar5 = pWVar8.klass;
					uVar1._0_1_ = (pWVar5._2).rank;
					uVar1._1_1_ = (pWVar5._2).minimumAlignment;
					uVar6 = (ulong)uVar1;
					if (uVar6 != 0) {
						piVar7 = &((pWVar5._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar4 = pWVar5.vtable + (*piVar7 + 1);
								goto LAB_02877590;
							}
							uVar6 = uVar6 - 1;
							piVar7 = piVar7 + 4;
						} while (uVar6 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02877590:
					uVar2 = (*pVVar4.methodPtr)(pWVar8,pVVar4.method);
					return (bool)uVar2;
				}
			}
		}
		return false;
	}

	private static void SetAway(bool isPaused, bool isUnfocused)
	{
		bool bVar1;
		Wardraft_Hub_WardraftHubLink_c *pWVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		float *pfVar5;
		float fVar6;
		float this;
		float fStack_34;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pWVar4.paused = isPaused;
		pWVar4.unfocused = isUnfocused;
		if (isPaused) {
			bVar1 = false;
		}
		else {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				isUnfocused = Wardraft_Hub_WardraftHubLink.unfocused;
			}
			bVar1 = isUnfocused == false;
		}
		fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pfVar5 = &pWVar4.awaySince;
		fStack_34 = *pfVar5;
		if (bVar1) {
			if (0.0 <= fStack_34) {
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pfVar5 = &Wardraft_Hub_WardraftHubLink.awaySince;
					fStack_34 = *pfVar5;
				}
				pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
				fStack_34 = fVar6 - fStack_34;
				*pfVar5 = -1.0;
				if (60.0 <= fStack_34) {
					if ((pWVar2._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					bVar1 = Wardraft_Hub_WardraftHubLink.get_Device(pWVar2);
					if (bVar1) {
						pWVar2 = Wardraft_Hub_WardraftHubLink_TypeInfo;
						if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Hub_WardraftHubLink.get_LoggedIn(pWVar2);
						pSVar3 = System_Single.ToString(this,&fStack_34, "F0");
						if (bVar1) {
							pSVar3 = System_String.Concat("resumed after ",pSVar3," s away");
							method_00 = extraout_x1;
							if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo);
								method_00 = extraout_x1_00;
							}
							Wardraft_Hub_WardraftHubLink.BeginIntegrityCheck(pSVar3,method_00);
						}
						else {
							pSVar3 = System_String.Concat("[Hub] back after ",pSVar3," s: no PlayFab login, no integrity check possible.");
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar3);
						}
					}
				}
			}
		}
		else if (fStack_34 < 0.0) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			}
			pWVar4.awaySince = fVar6;
		}
		return;
	}

	public static void ConnectionDropped()
	{
		int iVar1;
		bool bVar2;
		Il2CppObject *this;
		System_String_o **ppSVar3;
		System_Action_Action_bool___o **ppSVar4;
		System_Action_bool__o *__this_00;
		Wardraft_Hub_WardraftHubLink_c *pWVar5;
		undefined8 *puVar6;
		undefined8 uVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		void **ppvVar12;
		System_Action_object__o *__this_01;
		UnityEngine_ILogger_o *pUVar13;
		Wardraft_Hub_WardraftHubLink___c_o *object;
		System_String_o *pSVar14;
		float fVar15;

		pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Hub_WardraftHubLink.get_Device(pWVar5);
		if (!bVar2) {
			return;
		}
		pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Hub_WardraftHubLink.get_LoggedIn(pWVar5);
		if (bVar2) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = "reconnect after a drop";
			this =  func_0x02600c80(Wardraft_Hub_WardraftHubLink_<>c__DisplayClass41_0_TypeInfo);
			System_Object.ctor(this);
			ppvVar12 = &this[1].monitor;
			*ppvVar12 = pSVar14;
			func_0x026009b8(ppvVar12,pSVar14);
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Hub_WardraftHubLink.integrityRunning != false) {
				fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (fVar15 < Wardraft_Hub_WardraftHubLink.integrityGiveUpAt) {
					return;
				}
			}
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
			iVar1 = pWVar8.integrityGen + 1;
			pWVar8.integrityGen = iVar1;
			*(int *)&this[1].klass = iVar1;
			pWVar8.integrityRunning = true;
			fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			Wardraft_Hub_WardraftHubLink.integrityGiveUpAt = fVar15 + 40.0;
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			}
			iVar1 = pWVar5.static_fields._ChecksStarted_k__BackingField;
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			}
			pWVar5.static_fields._ChecksStarted_k__BackingField = iVar1 + 1;
			pSVar14 = *ppvVar12;
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_Hub_WardraftHubLink_TypeInfo;
			}
			ppSVar3 = &pWVar5.static_fields._LastCheckReason_k__BackingField;
			*ppSVar3 = pSVar14;
			func_0x026009b8(ppSVar3,pSVar14);
			pSVar14 = System_String.Concat("[Hub] integrity check started (",*ppvVar12,")");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar14);
			if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
			}
			__this_01 =  Wardraft_Hub_WardraftHubLink_<>c.__9__41_0;
			if (__this_01 == null) {
				if ((Wardraft_Hub_WardraftHubLink_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Hub_WardraftHubLink_<>c_TypeInfo);
				}
				object = Wardraft_Hub_WardraftHubLink_<>c.__9;
				__this_01 = func_0x02600c80(System_Action<Action<bool>>_TypeInfo);
				System_Action<object>.ctor(__this_01,object, (longlong)Method_Wardraft_Hub_WardraftHubLink_<>c_<BeginIntegrityCheck>b__41_0__, 0x0);
				ppSVar4 = &Wardraft_Hub_WardraftHubLink_<>c.__9__41_0;
				*ppSVar4 = __this_01;
				func_0x026009b8(ppSVar4,__this_01);
			}
			__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(__this_00,this, (longlong) Method_Wardraft_Hub_WardraftHubLink_<>c__DisplayClass41_0_<BeginIntegrityCheck>b__1__,null);
			if (__this_01 != null) {
				(*(code *)(__this_01).invoke_impl) ((__this_01).method_code,__this_00, (__this_01).method);
				return;
			}
			ThrowNullReferenceException();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar14 = "[Hub] connection dropped: no PlayFab login, no integrity check possible.";
		uVar7 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar7 = extraout_x1_00;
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
		(*(code *)*puVar6)(pUVar13,3,pSVar14,puVar6[1]);
		return;
	}

	[CompilerGenerated]
	public static int get_FlagsSent()
	{
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Hub_WardraftHubLink._FlagsSent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FlagsSent(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
		}
		Wardraft_Hub_WardraftHubLink._FlagsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_FlagsDropped()
	{
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Hub_WardraftHubLink._FlagsDropped_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FlagsDropped(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
		}
		Wardraft_Hub_WardraftHubLink._FlagsDropped_k__BackingField = value;
		return;
	}

	public static void Flag(string type, string details, int severity)
	{
		int iVar1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_String_o *message;
		System_Collections_Generic_Queue_WardraftHubLink_PendingFlag__o *pSVar2;
		System_String_o *pSStack_68;
		System_String_o *pSStack_60;
		undefined8 uStack_58;
		Wardraft_Hub_WardraftHubLink_PendingFlag_o WStack_50;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Hub_WardraftHubLink.pendingFlags;
		if (pSVar2 != null) {
			iVar1 = *(int *)(pSVar2 + 0x20);
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar1 < 0x1e) {
				pSVar2 = Wardraft_Hub_WardraftHubLink.pendingFlags;
				pSStack_60 = 0x0;
				uStack_58 = 0;
				pSStack_68 = type;
				func_0x026009b8(&pSStack_68,type);
				pSStack_60 = details;
				func_0x026009b8(&pSStack_60,details);
				uStack_58._0_4_ = severity;
				if (pSVar2 == null) goto LAB_0287909c;
				WStack_50.details = pSStack_60;
				WStack_50.type = pSStack_68;
				WStack_50.severity = severity;
				WStack_50._20_4_ = uStack_58._4_4_;
				System_Collections_Generic_Queue<WardraftHubLink_PendingFlag>.Enqueue(pSVar2,&WStack_50,  Method_System_Collections_Generic_Queue<WardraftHubLink_PendingFlag>_Enqueue__);
				Wardraft_Hub_WardraftHubLink_LinkRunner.Ensure(method_00);
				Wardraft_Hub_WardraftHubLink.PumpFlags(method_01);
			}
			else {
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Hub_WardraftHubLink._FlagsDropped_k__BackingField;
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Hub_WardraftHubLink._FlagsDropped_k__BackingField = iVar1 + 1;
				message = System_String.Concat("[Hub] flag dropped (queue full): ",type," ",details);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(message);
			}
			return;
		}
		LAB_0287909c:
		ThrowNullReferenceException();
	}

	private static void PumpFlags()
	{
		int iVar1;
		System_String_o *details;
		System_String_array *values;
		System_String_o *pSVar2;
		System_Collections_Generic_Queue_float__o *pSVar3;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		float item;
		float fVar5;
		Wardraft_Hub_WardraftHubLink_PendingFlag_o WStack_a8;
		System_String_o *pSStack_90;
		System_String_o *pSStack_88;
		undefined8 uStack_80;

		pSStack_90 = 0x0;
		pSStack_88 = 0x0;
		uStack_80._0_4_ = 0;
		uStack_80._4_4_ = 0;
		item = UnityEngine_Time.get_realtimeSinceStartup();
		while( true ) {
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Hub_WardraftHubLink.sentAt;
			if (pSVar3 == null) break;
			if (*(int *)(pSVar3 + 0x20) < 1) {
		LAB_02879250:
				goto LAB_02879260;
			}
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 = Wardraft_Hub_WardraftHubLink.sentAt;
				if (pSVar3 == null) break;
			}
			fVar5 = System_Collections_Generic_Queue<float>.Peek(pSVar3, Method_System_Collections_Generic_Queue<float>_Peek__);
			if (item - fVar5 < 60.0) goto LAB_02879250;
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Hub_WardraftHubLink.sentAt;
			if (pSVar3 == null) break;
			System_Collections_Generic_Queue<float>.Dequeue(pSVar3,Method_System_Collections_Generic_Queue<float>_Dequeue__);
		}
		LAB_02879550:
		ThrowNullReferenceException();
		LAB_02879260:
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		if (pWVar4.pendingFlags == null) goto LAB_02879550;
		if (*(int *)(pWVar4.pendingFlags + 0x20) < 1) {
			return;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		}
		if (pWVar4.sentAt == null) goto LAB_02879550;
		if (7 < *(int *)(pWVar4.sentAt + 0x20)) {
			return;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		}
		if (pWVar4.pendingFlags == null) goto LAB_02879550;
		System_Collections_Generic_Queue<WardraftHubLink_PendingFlag>.Dequeue(&WStack_a8,pWVar4.pendingFlags,  Method_System_Collections_Generic_Queue<WardraftHubLink_PendingFlag>_Dequeue__);
		pSStack_88 = WStack_a8.details;
		pSStack_90 = WStack_a8.type;
		uStack_80._0_4_ = WStack_a8.severity;
		uStack_80._4_4_ = WStack_a8._20_4_;
		pSVar3 = Wardraft_Hub_WardraftHubLink.sentAt;
		if (pSVar3 == null) goto LAB_02879550;
		System_Collections_Generic_Queue<float>.Enqueue(pSVar3,item, Method_System_Collections_Generic_Queue<float>_Enqueue__);
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Hub_WardraftHubLink._FlagsSent_k__BackingField;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Hub_WardraftHubLink._FlagsSent_k__BackingField = iVar1 + 1;
		values = func_0x02600adc(string___TypeInfo,6);
		if (values == null) goto LAB_02879550;
		if ((int)values.Length == 0) {
		LAB_02879554:
			ThrowIndexOutOfRangeException();
		}
		values[0] = "[Hub] flag ";
		func_0x026009b8(values.m_Items);
		if ((uint)values.Length < 2) goto LAB_02879554;
		values[1] = pSStack_90;
		func_0x026009b8(values.m_Items + 1);
		if ((uint)values.Length < 3) goto LAB_02879554;
		values[2] = " (";
		func_0x026009b8(values.m_Items + 2);
		pSVar2 = System_Int32.ToString((int)&pSStack_90 + 0x10);
		if ((uint)values.Length < 4) goto LAB_02879554;
		values[3] = pSVar2;
		func_0x026009b8(values.m_Items + 3,pSVar2);
		if ((uint)values.Length < 5) goto LAB_02879554;
		values[4] = "): ";
		func_0x026009b8(values.m_Items + 4);
		if ((uint)values.Length < 6) goto LAB_02879554;
		values[5] = pSStack_88;
		func_0x026009b8();
		pSVar2 = System_String.Concat(values);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar2);
		details = pSStack_88;
		pSVar2 = pSStack_90;
		iVar1 = (int)uStack_80;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WardraftHub.Flag(pSVar2,details,iVar1);
		goto LAB_02879260;
	}

	private static void OnKicked(string reason)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_array *values;
		System_String_o *pSVar4;
		Wardraft_Hub_WardraftHubLink_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		Wardraft_CargoPlane_Destination_c *pWStack_48;
		undefined8 uStack_40;
		int iStack_38;

		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Hub_WardraftHubLink_TypeInfo,method);
		}
		iVar1 = Wardraft_Hub_WardraftHubLink._Kicks_k__BackingField;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Hub_WardraftHubLink._Kicks_k__BackingField = iVar1 + 1;
		bVar2 = System_String.IsNullOrEmpty(reason);
		pSVar3 = "REMOVED BY A MODERATOR";
		if (!bVar2) {
			if (reason == null) goto LAB_028798f0;
			pSVar3 = System_String.Trim(reason);
		}
		if (pSVar3 != null) {
			if (0x30 < pSVar3._stringLength) {
				pSVar3 = System_String.Substring(pSVar3,0,0x30);
			}
			values = func_0x02600adc(string___TypeInfo,5);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Hub] kicked by the hub: ";
					func_0x026009b8(values.m_Items);
					if (1 < (uint)values.Length) {
						values[1] = pSVar3;
						func_0x026009b8(values.m_Items + 1,pSVar3);
						if (2 < (uint)values.Length) {
							values[2] = " (in ";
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
									values[4] = ")";
									func_0x026009b8();
									pSVar4 = System_String.Concat(values);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.LogWarning(pSVar4);
									if (pSVar3 != null) {
										pSVar3 = System_String.ToUpperInvariant(pSVar3);
										pSVar3 = System_String.Concat("REMOVED: ",pSVar3);
										method_01 = extraout_x1_02;
										if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
											method_01 = extraout_x1_03;
										}
										Wardraft_Loading_NetNotice.Show(pSVar3,10.0,method_01);
										method_00 = Wardraft_Hub_WardraftHubLink_TypeInfo;
										if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
											method_00 = func_0x02600b6c();
										}
										Wardraft_Hub_WardraftHubLink.LeaveSoon(method_00);
										return;
									}
									goto LAB_028798f0;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_028798f0:
		ThrowNullReferenceException();
	}

	[AsyncStateMachine(typeof(WardraftHubLink.<LeaveSoon>d__68))]
	private static void LeaveSoon()
	{
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_70;
		Wardraft_Hub_WardraftHubLink__LeaveSoon_d__68_o WStack_50;

		WStack_50.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		WStack_50.__t__builder.m_coreState.m_stateMachine = 0x0;
		WStack_50._until_5__2 = 0.0;
		WStack_50.__u__1 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		WStack_50._45_3_ = 0;
		WStack_50.__t__builder.m_task = 0x0;
		WStack_50.__t__builder.m_synchronizationContext = 0x0;
		WStack_50.__1__state = 0;
		WStack_50._4_4_ = 0;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.Create(&SStack_70);
		WStack_50.__t__builder.m_coreState.m_stateMachine = SStack_70.m_coreState.m_stateMachine;
		WStack_50.__t__builder.m_synchronizationContext = SStack_70.m_synchronizationContext;
		WStack_50.__t__builder.m_task = SStack_70.m_task;
		WStack_50.__t__builder.m_coreState.m_defaultContextAction = SStack_70.m_coreState.m_defaultContextAction;
		func_0x026009b8( ((ulong)&WStack_50 | 8),0);
		WStack_50.__1__state = -1;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.Start<WardraftHubLink_<LeaveSoon>d__68>(((ulong)&WStack_50 | 8), &WStack_50,  Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_Start<WardraftHubLink_<LeaveSoon>d__68>__);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Hub_WardraftHubLink_StaticFields *pWVar4;
		System_String_o **ppSVar5;

		pWVar4 = Wardraft_Hub_WardraftHubLink_TypeInfo.static_fields;
		pWVar4.integrityGiveUpAt = -1.0;
		ppSVar5 = &pWVar4._LastCheckReason_k__BackingField;
		*ppSVar5 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

