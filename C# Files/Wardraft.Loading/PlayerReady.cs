// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Loading
[DefaultExecutionOrder(-6000)]
public sealed class PlayerReady : MonoBehaviour // TypeDefIndex: 664
{
	// Fields
	public static bool TestFreeze; // 0x0
	public static bool BypassForTests; // 0x1
	public static int Freezes; // 0x4
	public static int Unlocks; // 0x8
	public static int RefusedGrabs; // 0xC
	public static int RefusedHaptics; // 0x10
	public static int RefusedDamage; // 0x14
	public static int RefusedPresses; // 0x18
	public static int DeferredUnfreezes; // 0x1C
	public static float UnlockedAt; // 0x20
	private static PlayerReady instance; // 0x28
	private bool wasFrozen; // 0x20
	private float unlockRamp; // 0x24
	private const float RampSeconds = 0.25;

	// Properties
	public static bool Frozen { get; }
	public static bool Ready { get; }

	// Methods

	public static bool get_Frozen()
	{
		bool bVar1;

		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_LoadingScreen.get_Active();
		if (bVar1) {
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo);
			}
			if (Wardraft_Loading_PlayerReady.BypassForTests == false) {
				return true;
			}
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo);
		}
		return Wardraft_Loading_PlayerReady.TestFreeze != false;
	}

	public static bool get_Ready()
	{
		bool bVar1;
		Wardraft_Loading_PlayerReady_c *method_00;

		method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
		return (bool)(~bVar1 & 1);
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Loading_PlayerReady_o **ppWVar4;
		Wardraft_Loading_PlayerReady_o *pWVar5;

		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Loading_PlayerReady.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[PlayerReady]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<PlayerReady>__);
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo);
			}
			ppWVar4 = &Wardraft_Loading_PlayerReady.instance;
			*ppWVar4 = pWVar5;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static void SyncNow()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		Wardraft_Loading_PlayerReady_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		Wardraft_Loading_PlayerReady_o *pWVar4;
		GorillaLocomotion_Player_o *player;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar5;
		float extraout_s0;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Loading_PlayerReady.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Loading_PlayerReady.instance;
		method_01 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Loading_PlayerReady.get_Frozen(method_01);
		if (!bVar2) {
			if (pWVar4.wasFrozen != false) {
				Wardraft_Loading_PlayerReady.OnUnlock(pWVar4,method_02);
			}
			pWVar4.wasFrozen = false;
			if (0.0 <= pWVar4.unlockRamp) {
				fVar9 = UnityEngine_Time.get_unscaledTime();
				fVar8 = (fVar9 - pWVar4.unlockRamp) * 4.0;
				fVar9 = fVar8;
				if (1.0 < fVar8) {
					fVar9 = 1.0;
				}
				if (fVar8 < 0.0) {
					fVar9 = 0.0;
				}
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSettings.SetLoadGate(fVar9);
				if (1.0 <= fVar9) {
					pWVar4.unlockRamp = -1.0;
				}
			}
			return;
		}
		if (pWVar4.wasFrozen == false) {
			Wardraft_Loading_PlayerReady.OnFreeze(pWVar4,method_02);
		}
		pWVar4.wasFrozen = true;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		pMVar3 = extraout_x1_07;
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			pMVar3 = extraout_x1_08;
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.FreezeForLoad(player);
				pMVar3 = extraout_x1_09;
			}
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_10;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_04;
		}
		fVar9 = Wardraft_CargoPlane_TabletSettings.loadGate;
		fVar7 = ABS(fVar9);
		fVar8 = 0.0;
		if (0.0 <= fVar7) {
			fVar8 = fVar7;
		}
		fVar6 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar7 = fVar8 * 1e-06;
		if (fVar8 * 1e-06 <= fVar6) {
			fVar7 = fVar6;
		}
		if (fVar7 <= ABS(fVar9 - 0.0)) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletSettings.loadGate = 0.0;
			Wardraft_CargoPlane_TabletSettings.Apply(1,pMVar3);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Audio_AudioMix.get_Mixer();
			pMVar3 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
				pMVar3 = extraout_x1_00;
			}
			fVar9 = Wardraft_CargoPlane_TabletSettings.Get(2,pMVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pMVar3 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				if ((uint)ABS(pWVar5.voiceBase) < 0x7f800001) {
					method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
						pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar8 = pWVar5.voiceBase;
					if (fVar9 <= 0.0001) {
						fVar9 = -80.0;
					}
					else {
						method_00 = func_0x05699bb0(fVar9);
						fVar9 = extraout_s0 * 20.0;
					}
					fVar9 = Wardraft_CargoPlane_TabletSettings.Gated(fVar8 + fVar9,pWVar5.loadGate,method_00);
					pSVar1 = "WD_Voice";
					if (pcRam0000000005e198f8 == (code *)0x0) {
						pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e198f8)(fVar9,x,pSVar1);
					return;
				}
			}
			return;
		}
		return;
	}

	private void Update()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		Wardraft_Loading_PlayerReady_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		GorillaLocomotion_Player_o *player;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar4;
		float extraout_s0;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		method_01 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
		}
		bVar2 = Wardraft_Loading_PlayerReady.get_Frozen(method_01);
		if (!bVar2) {
			if (this.wasFrozen != false) {
				Wardraft_Loading_PlayerReady.OnUnlock(this,method_02);
			}
			this.wasFrozen = bVar2;
			if (0.0 <= this.unlockRamp) {
				fVar8 = UnityEngine_Time.get_unscaledTime();
				fVar7 = (fVar8 - this.unlockRamp) * 4.0;
				fVar8 = fVar7;
				if (1.0 < fVar7) {
					fVar8 = 1.0;
				}
				if (fVar7 < 0.0) {
					fVar8 = 0.0;
				}
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSettings.SetLoadGate(fVar8);
				if (1.0 <= fVar8) {
					this.unlockRamp = -1.0;
				}
			}
			return;
		}
		if (this.wasFrozen == false) {
			Wardraft_Loading_PlayerReady.OnFreeze(this,method_02);
		}
		this.wasFrozen = bVar2;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		pMVar3 = extraout_x1_08;
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			pMVar3 = extraout_x1_09;
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.FreezeForLoad(player);
				pMVar3 = extraout_x1_10;
			}
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_11;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_04;
		}
		fVar8 = Wardraft_CargoPlane_TabletSettings.loadGate;
		fVar6 = ABS(fVar8);
		fVar7 = 0.0;
		if (0.0 <= fVar6) {
			fVar7 = fVar6;
		}
		fVar5 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar6 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar5) {
			fVar6 = fVar5;
		}
		if (fVar6 <= ABS(fVar8 - 0.0)) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletSettings.loadGate = 0.0;
			Wardraft_CargoPlane_TabletSettings.Apply(1,pMVar3);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Audio_AudioMix.get_Mixer();
			pMVar3 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
				pMVar3 = extraout_x1_00;
			}
			fVar8 = Wardraft_CargoPlane_TabletSettings.Get(2,pMVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pMVar3 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				if ((uint)ABS(pWVar4.voiceBase) < 0x7f800001) {
					method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
						pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar7 = pWVar4.voiceBase;
					if (fVar8 <= 0.0001) {
						fVar8 = -80.0;
					}
					else {
						method_00 = func_0x05699bb0(fVar8);
						fVar8 = extraout_s0 * 20.0;
					}
					fVar8 = Wardraft_CargoPlane_TabletSettings.Gated(fVar7 + fVar8,pWVar4.loadGate,method_00);
					pSVar1 = "WD_Voice";
					if (pcRam0000000005e198f8 == (code *)0x0) {
						pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e198f8)(fVar8,x,pSVar1);
					return;
				}
			}
			return;
		}
		return;
	}

	private void LateUpdate()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		Wardraft_Loading_PlayerReady_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		GorillaLocomotion_Player_o *player;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar4;
		float extraout_s0;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		method_01 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
		}
		bVar2 = Wardraft_Loading_PlayerReady.get_Frozen(method_01);
		if (!bVar2) {
			if (this.wasFrozen != false) {
				Wardraft_Loading_PlayerReady.OnUnlock(this,method_02);
			}
			this.wasFrozen = bVar2;
			if (0.0 <= this.unlockRamp) {
				fVar8 = UnityEngine_Time.get_unscaledTime();
				fVar7 = (fVar8 - this.unlockRamp) * 4.0;
				fVar8 = fVar7;
				if (1.0 < fVar7) {
					fVar8 = 1.0;
				}
				if (fVar7 < 0.0) {
					fVar8 = 0.0;
				}
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSettings.SetLoadGate(fVar8);
				if (1.0 <= fVar8) {
					this.unlockRamp = -1.0;
				}
			}
			return;
		}
		if (this.wasFrozen == false) {
			Wardraft_Loading_PlayerReady.OnFreeze(this,method_02);
		}
		this.wasFrozen = bVar2;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		pMVar3 = extraout_x1_08;
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			pMVar3 = extraout_x1_09;
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.FreezeForLoad(player);
				pMVar3 = extraout_x1_10;
			}
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_11;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_04;
		}
		fVar8 = Wardraft_CargoPlane_TabletSettings.loadGate;
		fVar6 = ABS(fVar8);
		fVar7 = 0.0;
		if (0.0 <= fVar6) {
			fVar7 = fVar6;
		}
		fVar5 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar6 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar5) {
			fVar6 = fVar5;
		}
		if (fVar6 <= ABS(fVar8 - 0.0)) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletSettings.loadGate = 0.0;
			Wardraft_CargoPlane_TabletSettings.Apply(1,pMVar3);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Audio_AudioMix.get_Mixer();
			pMVar3 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
				pMVar3 = extraout_x1_00;
			}
			fVar8 = Wardraft_CargoPlane_TabletSettings.Get(2,pMVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pMVar3 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				if ((uint)ABS(pWVar4.voiceBase) < 0x7f800001) {
					method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
						pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar7 = pWVar4.voiceBase;
					if (fVar8 <= 0.0001) {
						fVar8 = -80.0;
					}
					else {
						method_00 = func_0x05699bb0(fVar8);
						fVar8 = extraout_s0 * 20.0;
					}
					fVar8 = Wardraft_CargoPlane_TabletSettings.Gated(fVar7 + fVar8,pWVar4.loadGate,method_00);
					pSVar1 = "WD_Voice";
					if (pcRam0000000005e198f8 == (code *)0x0) {
						pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e198f8)(fVar8,x,pSVar1);
					return;
				}
			}
			return;
		}
		return;
	}

	private void Tick()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		Wardraft_Loading_PlayerReady_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		GorillaLocomotion_Player_o *player;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar4;
		float extraout_s0;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		method_01 = Wardraft_Loading_PlayerReady_TypeInfo;
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
		}
		bVar2 = Wardraft_Loading_PlayerReady.get_Frozen(method_01);
		if (!bVar2) {
			if (this.wasFrozen != false) {
				Wardraft_Loading_PlayerReady.OnUnlock(this,method_02);
			}
			this.wasFrozen = bVar2;
			if (0.0 <= this.unlockRamp) {
				fVar8 = UnityEngine_Time.get_unscaledTime();
				fVar7 = (fVar8 - this.unlockRamp) * 4.0;
				fVar8 = fVar7;
				if (1.0 < fVar7) {
					fVar8 = 1.0;
				}
				if (fVar7 < 0.0) {
					fVar8 = 0.0;
				}
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSettings.SetLoadGate(fVar8);
				if (1.0 <= fVar8) {
					this.unlockRamp = -1.0;
				}
			}
			return;
		}
		if (this.wasFrozen == false) {
			Wardraft_Loading_PlayerReady.OnFreeze(this,method_02);
		}
		this.wasFrozen = bVar2;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		pMVar3 = extraout_x1_08;
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			pMVar3 = extraout_x1_09;
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.FreezeForLoad(player);
				pMVar3 = extraout_x1_10;
			}
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_11;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_04;
		}
		fVar8 = Wardraft_CargoPlane_TabletSettings.loadGate;
		fVar6 = ABS(fVar8);
		fVar7 = 0.0;
		if (0.0 <= fVar6) {
			fVar7 = fVar6;
		}
		fVar5 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar6 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar5) {
			fVar6 = fVar5;
		}
		if (fVar6 <= ABS(fVar8 - 0.0)) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletSettings.loadGate = 0.0;
			Wardraft_CargoPlane_TabletSettings.Apply(1,pMVar3);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Audio_AudioMix.get_Mixer();
			pMVar3 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
				pMVar3 = extraout_x1_00;
			}
			fVar8 = Wardraft_CargoPlane_TabletSettings.Get(2,pMVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pMVar3 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				if ((uint)ABS(pWVar4.voiceBase) < 0x7f800001) {
					method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
						pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar7 = pWVar4.voiceBase;
					if (fVar8 <= 0.0001) {
						fVar8 = -80.0;
					}
					else {
						method_00 = func_0x05699bb0(fVar8);
						fVar8 = extraout_s0 * 20.0;
					}
					fVar8 = Wardraft_CargoPlane_TabletSettings.Gated(fVar7 + fVar8,pWVar4.loadGate,method_00);
					pSVar1 = "WD_Voice";
					if (pcRam0000000005e198f8 == (code *)0x0) {
						pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e198f8)(fVar8,x,pSVar1);
					return;
				}
			}
			return;
		}
		return;
	}

	private void OnFreeze()
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined8 *puVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar4;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		GorillaLocomotion_Player_o *player;
		UnityEngine_ILogger_o *pUVar8;

		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
			method = extraout_x1_00;
		}
		Wardraft_Loading_PlayerReady.Freezes = Wardraft_Loading_PlayerReady.Freezes + 1;
		this.unlockRamp = -1.0;
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
		}
		Wardraft_CargoPlane_TabletSettings.SetLoadGate(0.0);
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.FreezeForLoad(player);
			}
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = "[PlayerReady] loading screen up: player frozen (no movement / contact / haptics / grabs / shots / buttons / damage), game audio + voice silent.";
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_02;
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

	private void OnUnlock()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		float fVar10;

		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
		}
		Wardraft_Loading_PlayerReady.Unlocks = Wardraft_Loading_PlayerReady.Unlocks + 1;
		fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
		Wardraft_Loading_PlayerReady.UnlockedAt = fVar10;
		fVar10 = UnityEngine_Time.get_unscaledTime();
		this.unlockRamp = fVar10;
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Player_LocomotionTeleport.ApplyDeferredUnfreeze();
		ppSVar1 = &" (body free)";
		if (!bVar2) {
			ppSVar1 = &"";
		}
		pSVar3 = System_String.Concat("[PlayerReady] loading screen gone: everything unlocked at once",*ppSVar1,".");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar5 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = UnityEngine_Debug.s_Logger;
		lVar6 = *(long *)pUVar9;
		uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
		if (uVar7 != 0) {
			piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar9,3,pSVar3,puVar4[1]);
		return;
	}

	private void OnDestroy()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		Wardraft_Loading_PlayerReady_o **ppWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar5;
		Wardraft_Loading_PlayerReady_o *x_00;
		float extraout_s0;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo,method);
			method = extraout_x1_08;
		}
		x_00 = Wardraft_Loading_PlayerReady.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,this);
		pMVar4 = extraout_x1_09;
		if (bVar2) {
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar3 = &Wardraft_Loading_PlayerReady.instance;
			*ppWVar3 = 0x0;
			func_0x026009b8(ppWVar3,0);
			pMVar4 = extraout_x1_10;
		}
		if (this.wasFrozen == false) {
			return;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_11;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar4 = extraout_x1_04;
		}
		fVar9 = Wardraft_CargoPlane_TabletSettings.loadGate;
		fVar7 = ABS(fVar9);
		fVar8 = 1.0;
		if (1.0 <= fVar7) {
			fVar8 = fVar7;
		}
		fVar6 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar7 = fVar8 * 1e-06;
		if (fVar8 * 1e-06 <= fVar6) {
			fVar7 = fVar6;
		}
		if (fVar7 <= ABS(fVar9 - 1.0)) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletSettings.loadGate = 1.0;
			Wardraft_CargoPlane_TabletSettings.Apply(1,pMVar4);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Audio_AudioMix.get_Mixer();
			pMVar4 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
				pMVar4 = extraout_x1_00;
			}
			fVar9 = Wardraft_CargoPlane_TabletSettings.Get(2,pMVar4);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pMVar4 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar4);
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				if ((uint)ABS(pWVar5.voiceBase) < 0x7f800001) {
					method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
						pWVar5 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar8 = pWVar5.voiceBase;
					if (fVar9 <= 0.0001) {
						fVar9 = -80.0;
					}
					else {
						method_00 = func_0x05699bb0(fVar9);
						fVar9 = extraout_s0 * 20.0;
					}
					fVar9 = Wardraft_CargoPlane_TabletSettings.Gated(fVar8 + fVar9,pWVar5.loadGate,method_00);
					pSVar1 = "WD_Voice";
					if (pcRam0000000005e198f8 == (code *)0x0) {
						pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e198f8)(fVar9,x,pSVar1);
					return;
				}
			}
			return;
		}
		return;
	}

	public void .ctor()
	{
		this.unlockRamp = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Loading_PlayerReady.UnlockedAt = -1.0;
		return;
	}
}

