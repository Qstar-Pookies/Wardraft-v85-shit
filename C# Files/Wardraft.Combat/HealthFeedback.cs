// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public sealed class HealthFeedback : MonoBehaviour // TypeDefIndex: 1678
{
	// Fields
	[CompilerGenerated]
	private static HealthFeedback <Instance>k__BackingField; // 0x0
	private CombatNetwork hooked; // 0x20
	private float lowShown; // 0x28
	private float nextBeat; // 0x2C
	[CompilerGenerated]
	private static int <SiphonFeedbacks>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Heartbeats>k__BackingField; // 0xC
	[CompilerGenerated]
	private static int <LastSiphonGain>k__BackingField; // 0x10

	// Properties
	public static HealthFeedback Instance { get; set; }
	public static int SiphonFeedbacks { get; set; }
	public static int Heartbeats { get; set; }
	private static CombatSettings S { get; }
	public static int LastSiphonGain { get; set; }

	// Methods

	[CompilerGenerated]
	public static HealthFeedback get_Instance()
	{
		return Wardraft_Combat_HealthFeedback._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(HealthFeedback value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_HealthFeedback_StaticFields *pWVar4;

		Wardraft_Combat_HealthFeedback._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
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
	public static int get_SiphonFeedbacks()
	{
		return Wardraft_Combat_HealthFeedback._SiphonFeedbacks_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SiphonFeedbacks(int value)
	{
		Wardraft_Combat_HealthFeedback._SiphonFeedbacks_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Heartbeats()
	{
		return Wardraft_Combat_HealthFeedback._Heartbeats_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Heartbeats(int value)
	{
		Wardraft_Combat_HealthFeedback._Heartbeats_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		Wardraft_Combat_HealthFeedback_o *x;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		x = Wardraft_Combat_HealthFeedback._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[HealthFeedback]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<HealthFeedback>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<HealthFeedback>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_HealthFeedback_StaticFields *pWVar4;

		Wardraft_Combat_HealthFeedback._Instance_k__BackingField = this;
		pWVar4 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_HealthFeedback_StaticFields *pWVar4;
		MethodInfo *in_x2;
		Wardraft_Combat_HealthFeedback_o *x;

		Wardraft_Combat_HealthFeedback.Hook(this,0x0,in_x2);
		x = Wardraft_Combat_HealthFeedback._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Combat_HealthFeedback._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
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
		return;
	}

	private void Hook(CombatNetwork net)
	{
		System_Action_int__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__int__o *pSVar5;
		System_Action_int__int__o *pSVar6;
		System_Action_int__int__o *a;
		Wardraft_Combat_CombatNetwork_o **ppWVar7;
		Wardraft_Combat_CombatNetwork_o *pWVar8;

		ppWVar7 = &this.hooked;
		pWVar8 = *ppWVar7;
		if (pWVar8 != net) {
			if (pWVar8 != null) {
				pSVar6 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
				System_Action<int,_int>.ctor(pSVar6,this, (longlong)Method_Wardraft_Combat_HealthFeedback_OnSiphon__, 0x0);
				Wardraft_Combat_CombatNetwork.remove_SiphonTriggered(pWVar8,pSVar6);
			}
			*ppWVar7 = net;
			func_0x026009b8(ppWVar7,net);
			pWVar8 = *ppWVar7;
			if (pWVar8 != null) {
				pSVar6 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
				System_Action<int,_int>.ctor(pSVar6,this, (longlong)Method_Wardraft_Combat_HealthFeedback_OnSiphon__, 0x0);
				a = pWVar8.SiphonTriggered;
				do {
					pSVar3 = System_Delegate.Combine(a,pSVar6);
					pSVar1 = System_Action<int,_int>_TypeInfo;
					if (pSVar3 == null) {
						lVar4 = 0;
					}
					else {
						lVar4 = func_0x02600b70(pSVar3,System_Action<int,_int>_TypeInfo);
						if (lVar4 == 0) {
							ThrowInvalidCastException(pSVar3,pSVar1);
						}
					}
					pSVar5 = func_0x025c3720(&pWVar8.SiphonTriggered,lVar4,a);
					bVar2 = a != pSVar5;
					a = pSVar5;
				} while (bVar2);
				return;
			}
		}
		return;
	}

	private static CombatSettings get_S()
	{
		bool bVar1;
		Wardraft_Combat_CombatSettings_o *pWVar2;

		pWVar2 = Wardraft_Combat_CombatSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("CombatSettings", Method_UnityEngine_Resources_Load<CombatSettings>__);
			Wardraft_Combat_CombatSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Combat_CombatSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Combat_CombatSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<CombatSettings>__);
				Wardraft_Combat_CombatSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Combat_CombatSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Combat_CombatSettings.cached;
	}

	private void OnSiphon(int gained, int hpNow)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_CombatSettings_o *pWVar3;
		Wardraft_Combat_ScreenFx_o *__this_00;
		Wardraft_Combat_KillNotice_c *method_00;
		Wardraft_Combat_KillNotice_o *__this_01;
		MethodInfo *method_01;
		Wardraft_Combat_HealthFeedback_StaticFields *pWVar4;
		Wardraft_Combat_HealthWatch_o *__this_02;

		pWVar4 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
		iVar1 = pWVar4._SiphonFeedbacks_k__BackingField;
		if (cRam0000000005e0b109 == '\0') {
			func_0x02600a0c(&Wardraft_Combat_HealthFeedback_TypeInfo);
			cRam0000000005e0b109 = '\x01';
			pWVar4 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
		}
		pWVar4._SiphonFeedbacks_k__BackingField = iVar1 + 1;
		if (cRam0000000005e0b10a == '\0') {
			func_0x02600a0c(&Wardraft_Combat_HealthFeedback_TypeInfo);
			cRam0000000005e0b10a = '\x01';
			pWVar4 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
		}
		pWVar4._LastSiphonGain_k__BackingField = gained;
		pWVar3 = Wardraft_Combat_CombatSettings.Get();
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ScreenFx_TypeInfo);
		}
		__this_00 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar2) {
			if ((pWVar3 == null) || (__this_00 == null)) goto LAB_02bfa7fc;
			Wardraft_Combat_ScreenFx.HealSweep(__this_00,pWVar3.siphonGlow,pWVar3.siphonGlowTime,pWVar3.siphonGlowColor);
		}
		else if (pWVar3 == null) {
			ThrowNullReferenceException();
		}
		Wardraft_Audio_SfxPool.Play2D(pWVar3.siphonSound,1.0,2);
		__this_02 = Wardraft_Combat_HealthWatch._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (bVar2) {
			if (__this_02 == null) {
		LAB_02bfa7fc:
				ThrowNullReferenceException();
			}
			Wardraft_Combat_HealthWatch.ShowGain(__this_02,gained,method_01);
		}
		method_00 = Wardraft_Combat_KillNotice_TypeInfo;
		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_KillNotice.Get(method_00);
		if (__this_01 != null) {
			Wardraft_Combat_KillNotice.ShowSiphon(__this_01,gained,method_01);
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_LastSiphonGain()
	{
		return Wardraft_Combat_HealthFeedback._LastSiphonGain_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastSiphonGain(int value)
	{
		Wardraft_Combat_HealthFeedback._LastSiphonGain_k__BackingField = value;
		return;
	}

	private void Update()
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		Wardraft_Combat_CombatSettings_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		Wardraft_Combat_HealthFeedback_StaticFields *pWVar5;
		Wardraft_Combat_ScreenFx_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		pWVar6 = this.hooked;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (pWVar6 != Wardraft_Combat_CombatNetwork._Main_k__BackingField) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_HealthFeedback.Hook(this,Wardraft_Combat_CombatNetwork._Main_k__BackingField, in_x2);
		}
		pWVar4 = Wardraft_Combat_CombatSettings.Get();
		pWVar6 = this.hooked;
		fVar9 = 0.0;
		fVar8 = 0.0;
		if ((pWVar6 != null) && (fVar8 = fVar9, pWVar6._LocalDead_k__BackingField == false)) {
			iVar1 = pWVar6._LocalHealth_k__BackingField;
			if (0 < iVar1) {
				if (pWVar4 == null) goto LAB_02bfb170;
				iVar2 = pWVar4.lowHealthAt;
				if ((iVar1 <= iVar2) && (0 < iVar2)) {
					fVar8 = (float)iVar2 + -1.0;
					if (fVar8 <= 1.0) {
						fVar8 = 1.0;
					}
					fVar9 = 1.0 - (float)(iVar1 + -1) / fVar8;
					fVar8 = fVar9 * 0.65 + 0.35;
					if (fVar9 < 0.0) {
						fVar8 = 0.35;
					}
				}
			}
		}
		fVar11 = this.lowShown;
		fVar9 = 3.0;
		if (fVar8 <= fVar11) {
			fVar9 = 0.8;
		}
		fVar7 = UnityEngine_Time.get_deltaTime();
		fVar10 = fVar7 * fVar9;
		if (fVar8 - fVar11 < 0.0) {
			fVar10 = -(fVar7 * fVar9);
		}
		fVar10 = fVar11 + fVar10;
		if (ABS(fVar8 - fVar11) <= fVar7 * fVar9) {
			fVar10 = fVar8;
		}
		this.lowShown = fVar10;
		if ((0.0 < fVar8) || (__this_00 = 0x0, 0.0005 < fVar10)) {
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_ScreenFx.Get();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar3) {
			if ((pWVar4 == null) || (__this_00 == null)) goto LAB_02bfb170;
			Wardraft_Combat_ScreenFx.SetLowHealth(__this_00,this.lowShown * pWVar4.lowHealthVignette);
		}
		if (this.lowShown <= 0.02) {
			this.nextBeat = 0.0;
		}
		else {
			fVar8 = UnityEngine_Time.get_time();
			if (this.nextBeat <= fVar8) {
				if (pWVar4 == null) {
		LAB_02bfb170:
					ThrowNullReferenceException();
				}
				fVar9 = this.lowShown;
				fVar10 = (pWVar4.heartbeatBpm).x;
				fVar7 = (pWVar4.heartbeatBpm).y;
				fVar11 = (fVar9 + -0.35) / 0.65;
				fVar8 = fVar11;
				if (1.0 < fVar11) {
					fVar8 = 1.0;
				}
				if (fVar11 < 0.0) {
					fVar8 = 0.0;
				}
				if (0.0 < this.nextBeat) {
					fVar11 = fVar9;
					if (1.0 < fVar9) {
						fVar11 = 1.0;
					}
					if (fVar9 < 0.0) {
						fVar11 = 0.0;
					}
					Wardraft_Audio_SfxPool.Play2D(pWVar4.heartbeat,fVar11,2);
					pWVar5 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
					iVar1 = pWVar5._Heartbeats_k__BackingField;
					if (cRam0000000005e0b10c == '\0') {
						func_0x02600a0c(&Wardraft_Combat_HealthFeedback_TypeInfo);
						cRam0000000005e0b10c = '\x01';
						pWVar5 = Wardraft_Combat_HealthFeedback_TypeInfo.static_fields;
					}
					pWVar5._Heartbeats_k__BackingField = iVar1 + 1;
				}
				if (fVar8 <= 0.0) {
					fVar8 = 0.0;
				}
				fVar9 = UnityEngine_Time.get_time();
				this.nextBeat = 60.0 / (fVar10 + (fVar7 - fVar10) * fVar8) + fVar9;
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
}

