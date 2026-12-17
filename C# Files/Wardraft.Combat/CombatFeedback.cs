// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public class CombatFeedback : MonoBehaviour // TypeDefIndex: 1624
{
	// Fields
	private CombatNetwork hooked; // 0x20
	private float burnGlow; // 0x28
	[CompilerGenerated]
	private static float <BurnGlowNow>k__BackingField; // 0x0
	private float lastGlowSent; // 0x2C
	[CompilerGenerated]
	private static int <BurnTicks>k__BackingField; // 0x4
	private Vector3 lastConfirmedPoint; // 0x30
	private float lastConfirmedAt; // 0x3C
	private const float ConfirmedPointSeconds = 0.75;
	[CompilerGenerated]
	private static int <KillsFromPrediction>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <LastTickFrame>k__BackingField; // 0xC
	[CompilerGenerated]
	private static int <BodyHitSounds>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <HeadHitSounds>k__BackingField; // 0x14
	[CompilerGenerated]
	private static int <KillConfirmSounds>k__BackingField; // 0x18
	[CompilerGenerated]
	private static int <StreakSounds>k__BackingField; // 0x1C
	[CompilerGenerated]
	private static int <LastStreakSound>k__BackingField; // 0x20
	[CompilerGenerated]
	private static int <HitTakenSounds>k__BackingField; // 0x24
	[CompilerGenerated]
	private static int <Whizzes>k__BackingField; // 0x28
	[CompilerGenerated]
	private static float <LastWhizDistance>k__BackingField; // 0x2C
	[CompilerGenerated]
	private static float <LastWhizVolume>k__BackingField; // 0x30

	// Properties
	public static float BurnGlowNow { get; set; }
	public static int BurnTicks { get; set; }
	private static CombatSettings S { get; }
	public static int KillsFromPrediction { get; set; }
	public static int LastTickFrame { get; set; }
	public static int BodyHitSounds { get; set; }
	public static int HeadHitSounds { get; set; }
	public static int KillConfirmSounds { get; set; }
	public static int StreakSounds { get; set; }
	public static int LastStreakSound { get; set; }
	public static int HitTakenSounds { get; set; }
	public static int Whizzes { get; set; }
	public static float LastWhizDistance { get; set; }
	public static float LastWhizVolume { get; set; }

	// Methods

	private void OnEnable()
	{
		System_Action_Vector3__float__c *pSVar1;
		bool bVar2;
		System_Action_Vector3__float__o *pSVar3;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_T1__T2__T3__o *__this_00;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		System_Action_o *__this_01;
		System_Action_o *pSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		System_Action_Vector3__float__o *a;
		System_Action_o *a_00;
		Wardraft_Weapons_Bullet_StaticFields *pWVar8;

		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
		}
		a = Wardraft_Weapons_Bullet.PassedLocalHead;
		pSVar3 =  func_0x02600c80(System_Action<Vector3,_float>_TypeInfo);
		System_Action<Vector3,_float>.ctor(pSVar3,this,(longlong)Method_Wardraft_Combat_CombatFeedback_OnWhiz__, 0x0);
		pSVar4 = System_Delegate.Combine(a,pSVar3);
		pSVar1 = System_Action<Vector3,_float>_TypeInfo;
		pSVar3 = 0x0;
		if (pSVar4 != null) {
			pSVar3 =  func_0x02600b70(pSVar4,System_Action<Vector3,_float>_TypeInfo);
			if (pSVar3 == null) {
				ThrowInvalidCastException(pSVar4,pSVar1);
			}
		}
		Wardraft_Weapons_Bullet.PassedLocalHead = pSVar3;
		pSVar1 = System_Action<Vector3,_float>_TypeInfo;
		pWVar8 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
		if (pSVar4 == null) {
			lVar5 = 0;
		}
		else {
			lVar5 = func_0x02600b70(pSVar4,System_Action<Vector3,_float>_TypeInfo);
			if (lVar5 == 0) {
				ThrowInvalidCastException(pSVar4,pSVar1);
			}
		}
		func_0x026009b8(pWVar8,lVar5);
		__this_00 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
		System_Action<Vector3,_ByteEnum,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnAnyHitLanded__, 0x0);
		method_00 = extraout_x1_00;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		Wardraft_Combat_CombatNetwork.add_AnyHitLanded(__this_00,method_00);
		pWVar6 = Wardraft_Combat_CombatSettings.Get();
		if (pWVar6 != null) {
			Wardraft_Weapons_Bullet.WhizDistance = pWVar6.whizDistance;
			__this_01 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_Combat_CombatFeedback_ResetGlow__);
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			a_00 = Wardraft_Combat_ScreenFx.EffectsReset;
			do {
				pSVar4 = System_Delegate.Combine(a_00,__this_01);
				if (pSVar4 != null) {
					if (pSVar4.klass != System_Action_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
				}
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 =  func_0x025c3720(&Wardraft_Combat_ScreenFx.EffectsReset, pSVar4,a_00);
				bVar2 = a_00 != pSVar7;
				a_00 = pSVar7;
			} while (bVar2);
			return;
		}
		ThrowNullReferenceException();
	}

	private void ResetGlow()
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		this.burnGlow = 0.0;
		this.lastGlowSent = 0.0;
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._BurnGlowNow_k__BackingField = 0.0;
		return;
	}

	private void OnDisable()
	{
		System_Action_int__c *pSVar1;
		System_Action_Vector3__float__c *pSVar2;
		bool bVar3;
		System_Action_o *__this_00;
		System_Action_Vector3__float__o *pSVar4;
		System_Delegate_o *pSVar5;
		long lVar6;
		System_Action_T1__T2__T3__o *pSVar7;
		System_Action_int__bool__o *pSVar8;
		System_Action_int__o *pSVar9;
		System_Action_LocalDamage__o *pSVar10;
		System_Action_int__o *pSVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar12;
		System_Action_Vector3__float__o *source;
		System_Action_int__o **ppSVar13;
		Wardraft_Weapons_Bullet_StaticFields *pWVar14;
		Wardraft_Combat_CombatNetwork_o **ppWVar15;
		System_Action_int__o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar16;

		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Combat_CombatFeedback_ResetGlow__);
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_ScreenFx.remove_EffectsReset(__this_00);
		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		source = Wardraft_Weapons_Bullet.PassedLocalHead;
		pSVar4 =  func_0x02600c80(System_Action<Vector3,_float>_TypeInfo);
		System_Action<Vector3,_float>.ctor(pSVar4,this,(longlong)Method_Wardraft_Combat_CombatFeedback_OnWhiz__, 0x0);
		pSVar5 = System_Delegate.Remove(source,pSVar4);
		pSVar2 = System_Action<Vector3,_float>_TypeInfo;
		pSVar4 = 0x0;
		if (pSVar5 != null) {
			pSVar4 =  func_0x02600b70(pSVar5,System_Action<Vector3,_float>_TypeInfo);
			if (pSVar4 == null) {
				ThrowInvalidCastException(pSVar5,pSVar2);
			}
		}
		Wardraft_Weapons_Bullet.PassedLocalHead = pSVar4;
		pSVar2 = System_Action<Vector3,_float>_TypeInfo;
		pWVar14 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
		if (pSVar5 == null) {
			lVar6 = 0;
		}
		else {
			lVar6 = func_0x02600b70(pSVar5,System_Action<Vector3,_float>_TypeInfo);
			if (lVar6 == 0) {
				ThrowInvalidCastException(pSVar5,pSVar2);
			}
		}
		func_0x026009b8(pWVar14,lVar6);
		pSVar7 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
		System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar7,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnAnyHitLanded__, 0x0);
		pMVar12 = extraout_x1_00;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar12 = extraout_x1_01;
		}
		Wardraft_Combat_CombatNetwork.remove_AnyHitLanded(pSVar7,pMVar12);
		ppWVar15 = &this.hooked;
		pWVar16 = *ppWVar15;
		if (pWVar16 != null) {
			pSVar7 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__;
			System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar7,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__, 0x0);
			Wardraft_Combat_CombatNetwork.remove_HitConfirmed(pWVar16,pSVar7,pMVar12);
			pWVar16 = this.hooked;
			pSVar8 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnKill__;
			System_Action<int,_bool>.ctor(pSVar8,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKill__,null);
			if (pWVar16 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_KillConfirmed(pWVar16,pSVar8,pMVar12);
			pWVar16 = this.hooked;
			pSVar8 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__;
			System_Action<int,_bool>.ctor(pSVar8,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__, 0x0);
			if (pWVar16 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_KillPredictedLocal(pWVar16,pSVar8,pMVar12);
			pWVar16 = this.hooked;
			pSVar9 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__;
			System_Action<int>.ctor(pSVar9,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__, 0x0);
			if (pWVar16 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_KillPredictionRetracted(pWVar16,pSVar9,pMVar12);
			pWVar16 = this.hooked;
			pSVar10 = func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnHurt__;
			System_Action<LocalDamage>.ctor(pSVar10,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHurt__,null);
			if (pWVar16 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_LocalDamaged(pWVar16,pSVar10,pMVar12);
			pWVar16 = this.hooked;
			pSVar9 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnLocalDied__;
			System_Action<int>.ctor(pSVar9,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnLocalDied__, 0x0);
			if (pWVar16 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar16,pSVar9,pMVar12);
		}
		*ppWVar15 = 0x0;
		func_0x026009b8(ppWVar15,0);
		pWVar16 = *ppWVar15;
		if (pWVar16 == null) {
			return;
		}
		pSVar7 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
		pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__;
		System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar7,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__, 0x0);
		Wardraft_Combat_CombatNetwork.add_HitConfirmed(pWVar16,pSVar7,pMVar12);
		pWVar16 = this.hooked;
		pSVar8 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
		pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnKill__;
		System_Action<int,_bool>.ctor(pSVar8,this,(longlong)Method_Wardraft_Combat_CombatFeedback_OnKill__, 0x0);
		if (pWVar16 != null) {
			Wardraft_Combat_CombatNetwork.add_KillConfirmed(pWVar16,pSVar8,pMVar12);
			pWVar16 = this.hooked;
			pSVar8 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__;
			System_Action<int,_bool>.ctor(pSVar8,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__, 0x0);
			if (pWVar16 != null) {
				Wardraft_Combat_CombatNetwork.add_KillPredictedLocal(pWVar16,pSVar8,pMVar12);
				pWVar16 = this.hooked;
				pSVar9 = func_0x02600c80(System_Action<int>_TypeInfo);
				pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__;
				System_Action<int>.ctor(pSVar9,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__, 0x0);
				if (pWVar16 != null) {
					Wardraft_Combat_CombatNetwork.add_KillPredictionRetracted(pWVar16,pSVar9,pMVar12);
					pWVar16 = this.hooked;
					pSVar10 =  func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
					pMVar12 = Method_Wardraft_Combat_CombatFeedback_OnHurt__;
					System_Action<LocalDamage>.ctor(pSVar10,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHurt__, 0x0);
					if (pWVar16 != null) {
						Wardraft_Combat_CombatNetwork.add_LocalDamaged(pWVar16,pSVar10,pMVar12);
						pWVar16 = this.hooked;
						pSVar9 = func_0x02600c80(System_Action<int>_TypeInfo);
						System_Action<int>.ctor(pSVar9,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnLocalDied__, 0x0);
						if (pWVar16 != null) {
							ppSVar13 = &pWVar16.LocalDied;
							a = *ppSVar13;
							do {
								pSVar5 = System_Delegate.Combine(a,pSVar9);
								pSVar1 = System_Action<int>_TypeInfo;
								if (pSVar5 == null) {
									lVar6 = 0;
								}
								else {
									lVar6 = func_0x02600b70(pSVar5,System_Action<int>_TypeInfo);
									if (lVar6 == 0) {
										ThrowInvalidCastException(pSVar5,pSVar1);
									}
								}
								pSVar11 = func_0x025c3720(ppSVar13,lVar6,a);
								bVar3 = a != pSVar11;
								a = pSVar11;
							} while (bVar3);
							return;
						}
					}
				}
			}
		}
		LAB_02bbfee0:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int iVar1;
		ulong uVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		Wardraft_Combat_ScreenFx_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		UnityEngine_Object_o *x_00;
		UnityEngine_Material_o *pUVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		float fVar8;
		undefined8 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector4_o value;

		pWVar7 = this.hooked;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (pWVar7 != Wardraft_Combat_CombatNetwork._Main_k__BackingField) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CombatFeedback.Hook(this,Wardraft_Combat_CombatNetwork._Main_k__BackingField, in_x2);
		}
		pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo);
		}
		__this_00 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar3) {
			if (__this_00 == null) goto LAB_02bc0270;
			bVar3 = Wardraft_Combat_PlayerCombatState.get_IsBurning(__this_00);
			if (((!bVar3) || (this.hooked == null)) || (this.hooked._LocalDead_k__BackingField != false)) goto LAB_02bc00b8;
			fVar12 = 6.6666665;
			fVar11 = 1.0;
		}
		else {
		LAB_02bc00b8:
			if (pWVar5 == null) goto LAB_02bc0270;
			fVar11 = 0.0;
			fVar12 = pWVar5.burnFadeOut;
			if (pWVar5.burnFadeOut <= 0.05) {
				fVar12 = 0.05;
			}
			fVar12 = 1.0 / fVar12;
		}
		fVar13 = this.burnGlow;
		fVar8 = UnityEngine_Time.get_deltaTime();
		fVar10 = fVar12 * fVar8;
		if (fVar11 - fVar13 < 0.0) {
			fVar10 = -(fVar12 * fVar8);
		}
		fVar10 = fVar13 + fVar10;
		if (ABS(fVar11 - fVar13) <= fVar12 * fVar8) {
			fVar10 = fVar11;
		}
		this.burnGlow = fVar10;
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._BurnGlowNow_k__BackingField = fVar10;
		if ((0.0 < this.burnGlow) || (0.0 < this.lastGlowSent)) {
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Combat_ScreenFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar3) {
				if (pWVar5 != null) {
					fVar11 = pWVar5.burnGlowPulse;
					fVar12 = UnityEngine_Time.get_time();
					fVar12 = fVar12 * pWVar5.burnGlowPulseHz * 3.1415927;
					fVar12 = (float)func_0x05699af0(fVar12 + fVar12);
					fVar12 = this.burnGlow * pWVar5.burnGlow * (fVar11 * -0.5 * (fVar12 + 1.0) + 1.0);
					this.lastGlowSent = fVar12;
					if (x != null) {
						fVar10 = (pWVar5.burnGlowColor).b;
						fVar8 = (pWVar5.burnGlowColor).a;
						fVar11 = (pWVar5.burnGlowColor).g;
						bVar3 = fVar12 < 0.0;
						if (1.0 < fVar12) {
							fVar12 = 1.0;
						}
						if (bVar3) {
							fVar12 = 0.0;
						}
						(x.burnColor).r = (pWVar5.burnGlowColor).r;
						(x.burnColor).g = fVar11;
						x.burn = fVar12;
						(x.burnColor).b = fVar10;
						(x.burnColor).a = fVar8;
						x_00 = x.material;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x_00,null);
						if (bVar3) {
							return;
						}
						if (((0.001 < x.fade) || (0.001 < x.hurt)) || ((0.001 < x.burn || (((0.001 < x.burnTick || (0.001 < x.indicator)) || (0.001 < x.heal)))))) {
							bVar3 = true;
						}
						else {
							bVar3 = 0.001 < x.lowHp;
						}
						if (x.quad != null) {
							bVar4 = UnityEngine_Renderer.get_enabled(x.quad);
							if (bVar3 != bVar4) {
								if (x.quad == null) goto LAB_02c1bce0;
								UnityEngine_Renderer.set_enabled(x.quad,bVar3);
							}
							if (bVar3 == false) {
								return;
							}
							fVar12 = x.heal;
							pUVar6 = x.material;
							if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pUVar6 != null) {
								fVar12 = 1.0 - fVar12;
								fVar10 = fVar12 / 0.7;
								fVar11 = fVar10;
								if (1.0 < fVar10) {
									fVar11 = 1.0;
								}
								fVar8 = 0.0;
								if (fVar10 < 0.0) {
									fVar11 = 0.0;
								}
								UnityEngine_Material.SetFloat(pUVar6,Wardraft_Combat_ScreenFx.HealTId,fVar11);
								fVar11 = x.heal;
								if (0.0 < fVar11) {
									fVar10 = fVar11;
									if (1.0 < fVar11) {
										fVar10 = 1.0;
									}
									fVar12 = fVar12 / 0.12;
									if (1.0 < fVar12) {
										fVar12 = 1.0;
									}
									uVar2 = CONCAT44(fVar12,fVar10) & CONCAT44((int)((uint)(fVar12 < 0.0) << 0x1f) >> 0x1f, (int)((uint)(0.0 <= fVar11) << 0x1f) >> 0x1f);
									fVar12 = (float)((uint)fVar12 ^ (uint)(uVar2 >> 0x20));
									uVar9 = NEON_fmov(0x40400000,4);
									fVar11 = (float)uVar2;
									fVar11 = fVar11 * fVar11 * (float)uVar9 - fVar11 * fVar11 * (fVar11 + fVar11);
									fVar12 = fVar12 * fVar12 * (float)((ulong)uVar9 >> 0x20) - fVar12 * fVar12 * (fVar12 + fVar12);
									uVar9 = NEON_fmov(0x3f800000,4);
									fVar8 = x.healStrength * (fVar12 + ((float)((ulong)uVar9 >> 0x20) - fVar12) * 0.0) * (fVar11 + ((float)uVar9 - fVar11) * 0.0);
								}
								if (x.material != null) {
									UnityEngine_Material.SetFloat(x.material,Wardraft_Combat_ScreenFx.HealId, fVar8);
									pUVar6 = x.material;
									if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pUVar6 != null) {
										UnityEngine_Material.SetColor(pUVar6,Wardraft_Combat_ScreenFx.HealColorId, x.healColor);
										if (x.material != null) {
											UnityEngine_Material.SetFloat(x.material,Wardraft_Combat_ScreenFx.LowHpId,x.lowHp);
											if (x.material != null) {
												UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx.FadeId,x.fade);
												if (x.material != null) {
													UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx.HurtId,x.hurt);
													if (x.material != null) {
														fVar11 = 0.0;
														value.z = 0.0;
														value.w = 0.0;
														value.x = (x.hurtDir).x;
														value.y = (x.hurtDir).y;
														UnityEngine_Material.SetVector(x.material, Wardraft_Combat_ScreenFx.HurtDirId, value);
														fVar12 = x.indicatorStart;
														if (0.0 < fVar12) {
															fVar10 = (x.indicator / fVar12) / 0.75;
															fVar11 = fVar10;
															if (1.0 < fVar10) {
																fVar11 = 1.0;
															}
															if (fVar10 < 0.0) {
																fVar11 = 0.0;
															}
															if (fVar11 <= 0.0) {
																fVar11 = 0.0;
															}
															fVar11 = fVar11 * fVar11 * 3.0 - fVar11 * fVar11 * (fVar11 + fVar11);
															fVar11 = fVar12 * (fVar11 + (1.0 - fVar11) * 0.0);
														}
														pUVar6 = x.material;
														if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if (pUVar6 != null) {
															UnityEngine_Material.SetFloat(pUVar6,Wardraft_Combat_ScreenFx. HitIndId,fVar11);
															if (x.material != null) {
																UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx.BurnId, x.burn);
																if (x.material != null) {
																	UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx. BurnTickId,x.burnTick);
																	pUVar6 = x.material;
																	if (pUVar6 != null) {
																		iVar1 = Wardraft_Combat_ScreenFx. BurnColorId;
																		if (pcRam0000000005e1a4e8 == (code *)0x0) {
																			pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar1,0);
																		}
																		(*pcRam0000000005e1a4e8)(pUVar6,iVar1,&stack0xffffffffffffffd0);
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
		LAB_02c1bce0:
						ThrowNullReferenceException();
					}
				}
		LAB_02bc0270:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	[CompilerGenerated]
	public static float get_BurnGlowNow()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._BurnGlowNow_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BurnGlowNow(float value)
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._BurnGlowNow_k__BackingField = value;
		return;
	}

	private void UpdateBurnGlow()
	{
		int iVar1;
		ulong uVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		Wardraft_Combat_ScreenFx_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Material_o *pUVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector4_o value;

		pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo);
		}
		__this_00 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar3) {
			if (__this_00 == null) goto LAB_02bc0270;
			bVar3 = Wardraft_Combat_PlayerCombatState.get_IsBurning(__this_00);
			if (((!bVar3) || (this.hooked == null)) || (this.hooked._LocalDead_k__BackingField != false)) goto LAB_02bc00b8;
			fVar11 = 6.6666665;
			fVar10 = 1.0;
		}
		else {
		LAB_02bc00b8:
			if (pWVar5 == null) goto LAB_02bc0270;
			fVar10 = 0.0;
			fVar11 = pWVar5.burnFadeOut;
			if (pWVar5.burnFadeOut <= 0.05) {
				fVar11 = 0.05;
			}
			fVar11 = 1.0 / fVar11;
		}
		fVar12 = this.burnGlow;
		fVar7 = UnityEngine_Time.get_deltaTime();
		fVar9 = fVar11 * fVar7;
		if (fVar10 - fVar12 < 0.0) {
			fVar9 = -(fVar11 * fVar7);
		}
		fVar9 = fVar12 + fVar9;
		if (ABS(fVar10 - fVar12) <= fVar11 * fVar7) {
			fVar9 = fVar10;
		}
		this.burnGlow = fVar9;
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._BurnGlowNow_k__BackingField = fVar9;
		if ((0.0 < this.burnGlow) || (0.0 < this.lastGlowSent)) {
			if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Combat_ScreenFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar3) {
				if (pWVar5 != null) {
					fVar10 = pWVar5.burnGlowPulse;
					fVar11 = UnityEngine_Time.get_time();
					fVar11 = fVar11 * pWVar5.burnGlowPulseHz * 3.1415927;
					fVar11 = (float)func_0x05699af0(fVar11 + fVar11);
					fVar11 = this.burnGlow * pWVar5.burnGlow * (fVar10 * -0.5 * (fVar11 + 1.0) + 1.0);
					this.lastGlowSent = fVar11;
					if (x != null) {
						fVar9 = (pWVar5.burnGlowColor).b;
						fVar7 = (pWVar5.burnGlowColor).a;
						fVar10 = (pWVar5.burnGlowColor).g;
						bVar3 = fVar11 < 0.0;
						if (1.0 < fVar11) {
							fVar11 = 1.0;
						}
						if (bVar3) {
							fVar11 = 0.0;
						}
						(x.burnColor).r = (pWVar5.burnGlowColor).r;
						(x.burnColor).g = fVar10;
						x.burn = fVar11;
						(x.burnColor).b = fVar9;
						(x.burnColor).a = fVar7;
						x_00 = x.material;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x_00,null);
						if (bVar3) {
							return;
						}
						if (((0.001 < x.fade) || (0.001 < x.hurt)) || ((0.001 < x.burn || (((0.001 < x.burnTick || (0.001 < x.indicator)) || (0.001 < x.heal)))))) {
							bVar3 = true;
						}
						else {
							bVar3 = 0.001 < x.lowHp;
						}
						if (x.quad != null) {
							bVar4 = UnityEngine_Renderer.get_enabled(x.quad);
							if (bVar3 != bVar4) {
								if (x.quad == null) goto LAB_02c1bce0;
								UnityEngine_Renderer.set_enabled(x.quad,bVar3);
							}
							if (bVar3 == false) {
								return;
							}
							fVar11 = x.heal;
							pUVar6 = x.material;
							if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pUVar6 != null) {
								fVar11 = 1.0 - fVar11;
								fVar9 = fVar11 / 0.7;
								fVar10 = fVar9;
								if (1.0 < fVar9) {
									fVar10 = 1.0;
								}
								fVar7 = 0.0;
								if (fVar9 < 0.0) {
									fVar10 = 0.0;
								}
								UnityEngine_Material.SetFloat(pUVar6,Wardraft_Combat_ScreenFx.HealTId,fVar10);
								fVar10 = x.heal;
								if (0.0 < fVar10) {
									fVar9 = fVar10;
									if (1.0 < fVar10) {
										fVar9 = 1.0;
									}
									fVar11 = fVar11 / 0.12;
									if (1.0 < fVar11) {
										fVar11 = 1.0;
									}
									uVar2 = CONCAT44(fVar11,fVar9) & CONCAT44((int)((uint)(fVar11 < 0.0) << 0x1f) >> 0x1f, (int)((uint)(0.0 <= fVar10) << 0x1f) >> 0x1f);
									fVar11 = (float)((uint)fVar11 ^ (uint)(uVar2 >> 0x20));
									uVar8 = NEON_fmov(0x40400000,4);
									fVar10 = (float)uVar2;
									fVar10 = fVar10 * fVar10 * (float)uVar8 - fVar10 * fVar10 * (fVar10 + fVar10);
									fVar11 = fVar11 * fVar11 * (float)((ulong)uVar8 >> 0x20) - fVar11 * fVar11 * (fVar11 + fVar11);
									uVar8 = NEON_fmov(0x3f800000,4);
									fVar7 = x.healStrength * (fVar11 + ((float)((ulong)uVar8 >> 0x20) - fVar11) * 0.0) * (fVar10 + ((float)uVar8 - fVar10) * 0.0);
								}
								if (x.material != null) {
									UnityEngine_Material.SetFloat(x.material,Wardraft_Combat_ScreenFx.HealId, fVar7);
									pUVar6 = x.material;
									if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pUVar6 != null) {
										UnityEngine_Material.SetColor(pUVar6,Wardraft_Combat_ScreenFx.HealColorId, x.healColor);
										if (x.material != null) {
											UnityEngine_Material.SetFloat(x.material,Wardraft_Combat_ScreenFx.LowHpId,x.lowHp);
											if (x.material != null) {
												UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx.FadeId,x.fade);
												if (x.material != null) {
													UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx.HurtId,x.hurt);
													if (x.material != null) {
														fVar10 = 0.0;
														value.z = 0.0;
														value.w = 0.0;
														value.x = (x.hurtDir).x;
														value.y = (x.hurtDir).y;
														UnityEngine_Material.SetVector(x.material, Wardraft_Combat_ScreenFx.HurtDirId, value);
														fVar11 = x.indicatorStart;
														if (0.0 < fVar11) {
															fVar9 = (x.indicator / fVar11) / 0.75;
															fVar10 = fVar9;
															if (1.0 < fVar9) {
																fVar10 = 1.0;
															}
															if (fVar9 < 0.0) {
																fVar10 = 0.0;
															}
															if (fVar10 <= 0.0) {
																fVar10 = 0.0;
															}
															fVar10 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
															fVar10 = fVar11 * (fVar10 + (1.0 - fVar10) * 0.0);
														}
														pUVar6 = x.material;
														if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														if (pUVar6 != null) {
															UnityEngine_Material.SetFloat(pUVar6,Wardraft_Combat_ScreenFx. HitIndId,fVar10);
															if (x.material != null) {
																UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx.BurnId, x.burn);
																if (x.material != null) {
																	UnityEngine_Material.SetFloat(x.material, Wardraft_Combat_ScreenFx. BurnTickId,x.burnTick);
																	pUVar6 = x.material;
																	if (pUVar6 != null) {
																		iVar1 = Wardraft_Combat_ScreenFx. BurnColorId;
																		if (pcRam0000000005e1a4e8 == (code *)0x0) {
																			pcRam0000000005e1a4e8 = (code *)func_0x026009d0(&UNK_0117e585 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */,iVar1,0);
																		}
																		(*pcRam0000000005e1a4e8)(pUVar6,iVar1,&stack0xffffffffffffffd0);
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
		LAB_02c1bce0:
						ThrowNullReferenceException();
					}
				}
		LAB_02bc0270:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_BurnTicks()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BurnTicks(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField = value;
		return;
	}

	private void Hook(CombatNetwork net)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Action_T1__T2__T3__o *pSVar3;
		System_Action_int__bool__o *pSVar4;
		System_Action_int__o *pSVar5;
		System_Action_LocalDamage__o *pSVar6;
		System_Delegate_o *pSVar7;
		long lVar8;
		System_Action_int__o *pSVar9;
		MethodInfo *pMVar10;
		System_Action_int__o **ppSVar11;
		Wardraft_Combat_CombatNetwork_o **ppWVar12;
		System_Action_int__o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar13;

		ppWVar12 = &this.hooked;
		pWVar13 = *ppWVar12;
		if (pWVar13 != null) {
			pSVar3 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__;
			System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__, 0x0);
			Wardraft_Combat_CombatNetwork.remove_HitConfirmed(pWVar13,pSVar3,pMVar10);
			pWVar13 = this.hooked;
			pSVar4 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnKill__;
			System_Action<int,_bool>.ctor(pSVar4,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKill__,null);
			if (pWVar13 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_KillConfirmed(pWVar13,pSVar4,pMVar10);
			pWVar13 = this.hooked;
			pSVar4 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__;
			System_Action<int,_bool>.ctor(pSVar4,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__, 0x0);
			if (pWVar13 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_KillPredictedLocal(pWVar13,pSVar4,pMVar10);
			pWVar13 = this.hooked;
			pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__;
			System_Action<int>.ctor(pSVar5,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__, 0x0);
			if (pWVar13 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_KillPredictionRetracted(pWVar13,pSVar5,pMVar10);
			pWVar13 = this.hooked;
			pSVar6 = func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnHurt__;
			System_Action<LocalDamage>.ctor(pSVar6,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHurt__,null);
			if (pWVar13 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_LocalDamaged(pWVar13,pSVar6,pMVar10);
			pWVar13 = this.hooked;
			pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnLocalDied__;
			System_Action<int>.ctor(pSVar5,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnLocalDied__, 0x0);
			if (pWVar13 == null) goto LAB_02bbfee0;
			Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar13,pSVar5,pMVar10);
		}
		*ppWVar12 = net;
		func_0x026009b8(ppWVar12,net);
		pWVar13 = *ppWVar12;
		if (pWVar13 == null) {
			return;
		}
		pSVar3 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
		pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__;
		System_Action<Vector3,_ByteEnum,_object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHitConfirmed__, 0x0);
		Wardraft_Combat_CombatNetwork.add_HitConfirmed(pWVar13,pSVar3,pMVar10);
		pWVar13 = this.hooked;
		pSVar4 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
		pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnKill__;
		System_Action<int,_bool>.ctor(pSVar4,this,(longlong)Method_Wardraft_Combat_CombatFeedback_OnKill__, 0x0);
		if (pWVar13 != null) {
			Wardraft_Combat_CombatNetwork.add_KillConfirmed(pWVar13,pSVar4,pMVar10);
			pWVar13 = this.hooked;
			pSVar4 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
			pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__;
			System_Action<int,_bool>.ctor(pSVar4,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillPredicted__, 0x0);
			if (pWVar13 != null) {
				Wardraft_Combat_CombatNetwork.add_KillPredictedLocal(pWVar13,pSVar4,pMVar10);
				pWVar13 = this.hooked;
				pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
				pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__;
				System_Action<int>.ctor(pSVar5,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnKillRetracted__, 0x0);
				if (pWVar13 != null) {
					Wardraft_Combat_CombatNetwork.add_KillPredictionRetracted(pWVar13,pSVar5,pMVar10);
					pWVar13 = this.hooked;
					pSVar6 =  func_0x02600c80(System_Action<LocalDamage>_TypeInfo);
					pMVar10 = Method_Wardraft_Combat_CombatFeedback_OnHurt__;
					System_Action<LocalDamage>.ctor(pSVar6,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnHurt__, 0x0);
					if (pWVar13 != null) {
						Wardraft_Combat_CombatNetwork.add_LocalDamaged(pWVar13,pSVar6,pMVar10);
						pWVar13 = this.hooked;
						pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
						System_Action<int>.ctor(pSVar5,this, (longlong)Method_Wardraft_Combat_CombatFeedback_OnLocalDied__, 0x0);
						if (pWVar13 != null) {
							ppSVar11 = &pWVar13.LocalDied;
							a = *ppSVar11;
							do {
								pSVar7 = System_Delegate.Combine(a,pSVar5);
								pSVar1 = System_Action<int>_TypeInfo;
								if (pSVar7 == null) {
									lVar8 = 0;
								}
								else {
									lVar8 = func_0x02600b70(pSVar7,System_Action<int>_TypeInfo);
									if (lVar8 == 0) {
										ThrowInvalidCastException(pSVar7,pSVar1);
									}
								}
								pSVar9 = func_0x025c3720(ppSVar11,lVar8,a);
								bVar2 = a != pSVar9;
								a = pSVar9;
							} while (bVar2);
							return;
						}
					}
				}
			}
		}
		LAB_02bbfee0:
		ThrowNullReferenceException();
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

	private void OnHitConfirmed(Vector3 point, HitZone zone, Gun gun)
	{
		float fVar1;

		(this.lastConfirmedPoint).x = point.x;
		(this.lastConfirmedPoint).y = point.y;
		(this.lastConfirmedPoint).z = point.z;
		fVar1 = UnityEngine_Time.get_time();
		this.lastConfirmedAt = fVar1;
		return;
	}

	private void OnAnyHitLanded(Vector3 point, HitZone zone, Gun gun)
	{
		Wardraft_Combat_CombatFeedback_c *__this_00;
		int iVar1;
		Wardraft_Combat_CombatFeedback_o *__this_01;
		byte zone_00;

		iVar1 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo);
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_CombatFeedback_TypeInfo;
		Wardraft_Combat_CombatFeedback._LastTickFrame_k__BackingField = iVar1;
		Wardraft_Combat_CombatFeedback.OnHitLanded(__this_00,zone,gun,method);
		Wardraft_Combat_CombatFeedback.OnHitPoint(__this_01,point,zone_00,gun,method);
		return;
	}

	private void OnKillPredicted(int victim, bool headshot)
	{
		int iVar1;
		MethodInfo *in_x4;
		Wardraft_Combat_CombatNetwork_o *pWVar2;
		Wardraft_Combat_KillInfo_o WStack_70;
		Wardraft_Combat_KillInfo_o WStack_50;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_CombatFeedback. _KillsFromPrediction_k__BackingField;
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._KillsFromPrediction_k__BackingField = iVar1 + 1;
		pWVar2 = this.hooked;
		if (pWVar2 == null) {
			WStack_50.cause = 0;
			WStack_50.self = false;
			WStack_50.headshot = false;
			WStack_50._11_1_ = 0;
			WStack_50.time = 0.0;
			WStack_50.victim = 0;
			WStack_50.killer = 0;
			WStack_50.thrown = false;
			WStack_50._25_7_ = 0;
			WStack_50.weapon = 0x0;
		}
		else {
			WStack_50.cause = (pWVar2._LastPredictedKill_k__BackingField).cause;
			WStack_50.self = (pWVar2._LastPredictedKill_k__BackingField).self;
			WStack_50.headshot = (pWVar2._LastPredictedKill_k__BackingField).headshot;
			WStack_50._11_1_ = (pWVar2._LastPredictedKill_k__BackingField).field_0xb;
			WStack_50.time = (pWVar2._LastPredictedKill_k__BackingField).time;
			WStack_50.victim = (pWVar2._LastPredictedKill_k__BackingField).victim;
			WStack_50.killer = (pWVar2._LastPredictedKill_k__BackingField).killer;
			WStack_50.thrown = (pWVar2._LastPredictedKill_k__BackingField).thrown;
			WStack_50._25_7_ = *(undefined7 *)&(pWVar2._LastPredictedKill_k__BackingField).field_0x19;
			WStack_50.weapon = (pWVar2._LastPredictedKill_k__BackingField).weapon;
		}
		WStack_70.cause = WStack_50.cause;
		WStack_70.self = WStack_50.self;
		WStack_70.headshot = WStack_50.headshot;
		WStack_70._11_1_ = WStack_50._11_1_;
		WStack_70.time = WStack_50.time;
		WStack_70.victim = WStack_50.victim;
		WStack_70.killer = WStack_50.killer;
		WStack_70.thrown = WStack_50.thrown;
		WStack_70._25_7_ = WStack_50._25_7_;
		WStack_70.weapon = WStack_50.weapon;
		Wardraft_Combat_CombatFeedback.ShowKill(this,victim,&WStack_70,false,(UnityEngine_Vector3_o)ZEXT412(0),in_x4);
		return;
	}

	private void OnKillRetracted(int victim)
	{
		Wardraft_Combat_KillNotice_o *__this_00;

		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_KillNotice.Get();
		if (__this_00 != null) {
			Wardraft_Combat_KillNotice.HideNow(__this_00);
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_KillsFromPrediction()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback. _KillsFromPrediction_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_KillsFromPrediction(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._KillsFromPrediction_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastTickFrame()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._LastTickFrame_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastTickFrame(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._LastTickFrame_k__BackingField = value;
		return;
	}

	private static void BuzzGunHand(Gun gun, float amplitude, float seconds)
	{
		Il2CppObject *this;
		bool bVar1;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(gun,null);
		__this_01 = 0x0;
		if (bVar1) {
			if (gun == null) goto LAB_02bc1ecc;
			__this_01 = Wardraft_Weapons_Gun.get_Holder(gun);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar1) {
			if (__this_01 == null) {
		LAB_02bc1ecc:
				ThrowNullReferenceException();
			}
			Wardraft_Interaction_HandGrabber.Haptic(__this_01,amplitude,seconds);
		}
		else {
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Interaction_HandGrabber.All;
			if (__this_00 == null) goto LAB_02bc1ecc;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), this = SStack_48._current, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar1) {
					if (*(Wardraft_Interaction_IHandInteractable_o **)((long)this + 0x38) != null) {
						Wardraft_Interaction_HandGrabber.Haptic(this,amplitude,seconds);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
		}
		return;
	}

	private void OnHitLanded(HitZone zone, Gun gun)
	{
		Wardraft_Combat_CombatFeedback_c *pWVar1;
		bool bVar2;
		Wardraft_Combat_CombatSettings_o *pWVar3;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_AudioClip_array *pUVar4;
		Wardraft_Audio_SoundSet_o **ppWVar5;
		long lVar6;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		int iVar7;
		float duration;
		float amplitude;
		System_Collections_Generic_List_T__o *pSStack_48;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_CombatSettings.Get();
		if (pWVar3 == null) goto LAB_02bc11a8;
		if (zone == 1) {
			if (pWVar3.headshotHit == null) goto LAB_02bc11a8;
			if (pWVar3.headshotHit.clips == null) {
		LAB_02bc0fe4:
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar3 == null) goto LAB_02bc11a8;
				ppWVar5 = &pWVar3.hitmarker;
			}
			else {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_CombatSettings.Get();
				if (((pWVar3 == null) || (pWVar3.headshotHit == null)) || (pUVar4 = pWVar3.headshotHit.clips, pUVar4 == null)) goto LAB_02bc11a8;
				if (pUVar4.Length == 0) goto LAB_02bc0fe4;
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar3 == null) goto LAB_02bc11a8;
				ppWVar5 = &pWVar3.headshotHit;
			}
			Wardraft_Audio_SfxPool.Play2D(*ppWVar5,1.0,2);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_CombatSettings.Get();
			if ((pWVar3 == null) || (pWVar3.headshotHitLayer == null)) goto LAB_02bc11a8;
			if (pWVar3.headshotHitLayer.clips != null) {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Combat_CombatSettings.Get();
				if (((pWVar3 == null) || (pWVar3.headshotHitLayer == null)) || (pUVar4 = pWVar3.headshotHitLayer.clips, pUVar4 == null)) goto LAB_02bc11a8;
				if (pUVar4.Length != 0) {
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar3 == null) goto LAB_02bc11a8;
					Wardraft_Audio_SfxPool.Play2D(pWVar3.headshotHitLayer,1.0,2);
				}
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_Combat_CombatFeedback._HeadHitSounds_k__BackingField;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar6 = 0x14;
		}
		else {
			Wardraft_Audio_SfxPool.Play2D(pWVar3.hitmarker,1.0,2);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_Combat_CombatFeedback._BodyHitSounds_k__BackingField;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar6 = 0x10;
		}
		pWVar1 = Wardraft_Combat_CombatFeedback_TypeInfo;
		*(int *)((long)&Wardraft_Combat_CombatFeedback. _BurnGlowNow_k__BackingField + lVar6) = iVar7 + 1;
		if ((pWVar1._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_CombatSettings.Get();
		if (pWVar3 == null) {
		LAB_02bc11a8:
			ThrowNullReferenceException();
		}
		lVar6 = 400;
		if (zone != 1) {
			lVar6 = 0x178;
		}
		amplitude = *(float *)((long)&pWVar3.klass + lVar6);
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo);
		}
		duration = *(float *)(&UNK_011580e0 /* constant table: float[] {0.03, 0.045, 0.75, 0.15} or int[] {1022739087, 1027101164, 1061158912, 1041865114} */ + (ulong)(zone == 1) * 4);
		pSStack_48 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(gun,null);
		__this_01 = 0x0;
		if (bVar2) {
			if (gun == null) goto LAB_02bc1ecc;
			__this_01 = Wardraft_Weapons_Gun.get_Holder(gun);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) {
		LAB_02bc1ecc:
				ThrowNullReferenceException();
			}
			Wardraft_Interaction_HandGrabber.Haptic(__this_01,amplitude,duration);
		}
		else {
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Interaction_HandGrabber.All;
			if (__this_00 == null) goto LAB_02bc1ecc;
			System_Collections_Generic_List<object>.GetEnumerator(&pSStack_48, __this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&pSStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(0x0,null);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&pSStack_48,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
		}
		return;
	}

	[CompilerGenerated]
	public static int get_BodyHitSounds()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._BodyHitSounds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BodyHitSounds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._BodyHitSounds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_HeadHitSounds()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._HeadHitSounds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HeadHitSounds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._HeadHitSounds_k__BackingField = value;
		return;
	}

	private void OnHitPoint(Vector3 point, HitZone zone, Gun gun)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		bool bVar4;
		Wardraft_Combat_HitMarkerX_o *__this_00;
		Wardraft_Combat_HitMarkerX_Marker_o *pWVar5;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Camera_o *pUVar6;
		Wardraft_Combat_CombatSettings_o *pWVar7;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_MeshRenderer_o *pUVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Color_o *pUVar10;
		UnityEngine_MaterialPropertyBlock_o *pUVar11;
		UnityEngine_Transform_o *__this_03;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o upwards;

		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_HitMarkerX.Get();
		pWVar5 = Wardraft_Combat_HitMarkerX.Take(__this_00);
		if (pWVar5 == null) {
		LAB_02c00eec:
			ThrowNullReferenceException();
		}
		(pWVar5.point).x = point.x;
		(pWVar5.point).y = point.y;
		(pWVar5.point).z = point.z;
		fVar12 = UnityEngine_Time.get_time();
		pWVar5.born = fVar12;
		pWVar5.kill = false;
		pWVar5.active = true;
		if ((pWVar5.renderer == null) || (__this_01 = UnityEngine_Component.get_gameObject(pWVar5.renderer), __this_01 == null)) goto LAB_02c00eec;
		UnityEngine_GameObject.SetActive(__this_01,true);
		__this_00.newest = pWVar5;
		func_0x026009b8(&__this_00.newest,pWVar5);
		__this_00._Shown_k__BackingField = __this_00._Shown_k__BackingField + 1;
		pUVar6 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar6,null);
		__this_03 = 0x0;
		if (bVar4) {
			pUVar6 = UnityEngine_Camera.get_main();
			if (pUVar6 == null) goto LAB_02c018e0;
			__this_03 = UnityEngine_Component.get_transform(pUVar6);
		}
		if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_CombatSettings.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_03,null);
		if (bVar4) {
			if (__this_03 == null) goto LAB_02c018e0;
			UVar23 = UnityEngine_Transform.get_position(__this_03);
			fVar13 = UVar23.z;
			fVar15 = UVar23.y;
			fVar12 = UVar23.x;
			if (pWVar5 == null) goto LAB_02c018e0;
		}
		else {
			if (pWVar5 == null) goto LAB_02c018e0;
			fVar12 = (pWVar5.point).x;
			fVar15 = (pWVar5.point).y;
			fVar13 = (pWVar5.point).z;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = fVar12 - (pUVar9.forwardVector).x;
			fVar15 = fVar15 - (pUVar9.forwardVector).y;
			fVar13 = fVar13 - (pUVar9.forwardVector).z;
		}
		fVar20 = (pWVar5.point).x;
		fVar21 = (pWVar5.point).y;
		fVar22 = (pWVar5.point).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar7 != null) {
			fVar20 = fVar12 - fVar20;
			fVar21 = fVar15 - fVar21;
			fVar22 = fVar13 - fVar22;
			fVar14 = (pWVar7.hitMarkerSize).y;
			fVar16 = (pWVar7.hitMarkerSize).x;
			fVar20 = SQRT(fVar22 * fVar22 + fVar20 * fVar20 + fVar21 * fVar21) * pWVar7.hitMarkerAngularSize;
			if (fVar20 <= fVar14) {
				fVar14 = fVar20;
			}
			if (fVar20 < fVar16) {
				fVar14 = fVar16;
			}
			fVar20 = UnityEngine_Time.get_time();
			fVar20 = fVar20 - pWVar5.born;
			fVar21 = 1.0;
			if (pWVar5.kill != false) {
				fVar21 = 1.5;
			}
			fVar22 = fVar20 / 0.05;
			if (fVar22 < 0.0) {
				fVar22 = 0.0;
			}
			if (pWVar5.renderer != null) {
				fVar16 = pWVar7.hitMarkerTime;
				__this_02 = UnityEngine_Component.get_transform(pWVar5.renderer);
				UVar23 = pWVar5.point;
				fVar12 = fVar12 - (pWVar5.point).x;
				fVar15 = fVar15 - (pWVar5.point).y;
				fVar13 = fVar13 - (pWVar5.point).z;
				if (fVar12 * fVar12 + fVar15 * fVar15 + fVar13 * fVar13 <= 1e-06) {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar12 = (pUVar9.forwardVector).x;
					fVar15 = (pUVar9.forwardVector).y;
					fVar13 = (pUVar9.forwardVector).z;
				}
				else {
					fVar12 = -fVar12;
					fVar15 = -fVar15;
					fVar13 = -fVar13;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(__this_03,null);
				if (bVar4) {
					if (__this_03 == null) goto LAB_02c018e0;
					UVar24 = UnityEngine_Transform.get_up(__this_03);
					fVar19 = UVar24.z;
					fVar18 = UVar24.y;
					fVar17 = UVar24.x;
				}
				else {
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar17 = (pUVar9.upVector).x;
					fVar18 = (pUVar9.upVector).y;
					fVar19 = (pUVar9.upVector).z;
				}
				UVar24.y = fVar15;
				UVar24.x = fVar12;
				UVar24.z = fVar13;
				upwards.y = fVar18;
				upwards.x = fVar17;
				upwards.z = fVar19;
				rotation = UnityEngine_Quaternion.LookRotation(UVar24,upwards);
				if (__this_02 != null) {
					fVar12 = fVar22 * -0.25 + 1.25;
					UnityEngine_Transform.SetPositionAndRotation(__this_02,UVar23,rotation);
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = fVar16 * fVar21;
					UVar23.x = fVar12 * fVar14 * (pUVar9.oneVector).x;
					UVar23.y = fVar12 * fVar14 * (pUVar9.oneVector).y;
					UVar23.z = fVar12 * fVar14 * (pUVar9.oneVector).z;
					UnityEngine_Transform.set_localScale(__this_02,UVar23);
					if (pWVar5.kill == false) {
						pUVar10 = &pWVar7.hitMarkerColor;
						pUVar1 = &pWVar7.hitMarkerColor;
						pUVar2 = &pWVar7.hitMarkerColor;
						pUVar3 = &pWVar7.hitMarkerColor;
					}
					else {
						pUVar10 = &pWVar7.hitMarkerKillColor;
						pUVar1 = &pWVar7.hitMarkerKillColor;
						pUVar2 = &pWVar7.hitMarkerKillColor;
						pUVar3 = &pWVar7.hitMarkerKillColor;
					}
					fVar12 = fVar16 * 0.4;
					if (fVar12 <= 0.01) {
						fVar12 = 0.01;
					}
					fVar12 = (fVar20 + fVar16 * -0.6) / fVar12;
					fVar13 = fVar12;
					if (1.0 < fVar12) {
						fVar13 = 1.0;
					}
					fVar13 = 1.0 - fVar13;
					if (fVar12 < 0.0) {
						fVar13 = 1.0;
					}
					if (__this_00.mpb != null) {
						fVar21 = pUVar3.a;
						fVar12 = pUVar2.b;
						fVar15 = pUVar1.g;
						fVar20 = pUVar10.r;
						UnityEngine_MaterialPropertyBlock.Clear(__this_00.mpb);
						pUVar11 = __this_00.mpb;
						if ((Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar11 != null) {
							value.a = fVar13 * fVar21;
							value.g = fVar15;
							value.r = fVar20;
							value.b = fVar12;
							UnityEngine_MaterialPropertyBlock.SetColor(pUVar11,Wardraft_Combat_HitMarkerX.ColorId,value);
							pUVar8 = pWVar5.renderer;
							if (pUVar8 != null) {
								pUVar11 = __this_00.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar8,pUVar11);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02c018e0:
		ThrowNullReferenceException();
	}

	private void OnKill(int victim, bool headshot)
	{
		long lVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		bool bVar4;
		MethodInfo *in_x4;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		undefined8 uVar6;
		byte bVar7;
		float fVar8;
		undefined8 uVar9;
		UnityEngine_Vector3_o point;
		Wardraft_Combat_KillInfo_o WStack_70;
		undefined8 uStack_50;
		undefined7 uStack_48;
		undefined1 uStack_41;
		undefined7 uStack_40;
		long lStack_38;

		lVar1 = tpidr_el0;
		lStack_38 = *(long *)(lVar1 + 0x28);
		if (this.hooked == null) {
		LAB_02bc211c:
			uVar6._0_4_ = 0;
			uVar6._4_4_ = 0;
			bVar7 = 0;
			uStack_50 = 0;
			uStack_48 = 0;
			uStack_41 = 0;
			uStack_40 = 0;
		}
		else {
			bVar4 = Wardraft_Combat_CombatNetwork.ConsumePredictedFeedback(this.hooked,victim,(ulong)headshot);
			if (bVar4) goto LAB_02bc2184;
			pWVar5 = this.hooked;
			if (pWVar5 == null) goto LAB_02bc211c;
			uVar6._0_4_ = (pWVar5._LastConfirmedKill_k__BackingField).victim;
			uVar6._4_4_ = (pWVar5._LastConfirmedKill_k__BackingField).killer;
			uVar9 = *(undefined8 *)((long)&(pWVar5._LastConfirmedKill_k__BackingField).weapon + 1);
			uStack_50 = *(undefined8 *)&(pWVar5._LastConfirmedKill_k__BackingField).self;
			bVar7 = (pWVar5._LastConfirmedKill_k__BackingField).cause;
			uStack_40 = (undefined7) ((ulong)*(undefined8 *)&(pWVar5._LastConfirmedKill_k__BackingField).thrown >> 8);
			uStack_48 = (undefined7)uVar9;
			uStack_41 = (undefined1)((ulong)uVar9 >> 0x38);
		}
		fVar8 = UnityEngine_Time.get_time();
		point.z = (this.lastConfirmedPoint).z;
		uVar2 = (this.lastConfirmedPoint).x;
		uVar3 = (this.lastConfirmedPoint).y;
		point.y = (float)uVar3;
		point.x = (float)uVar2;
		WStack_70.weapon._1_7_ = uStack_48;
		WStack_70._9_8_ = uStack_50;
		WStack_70.thrown = (bool)uStack_41;
		WStack_70._25_7_ = uStack_40;
		WStack_70._0_8_ = uVar6;
		WStack_70.cause = bVar7;
		Wardraft_Combat_CombatFeedback.ShowKill(this,victim,&WStack_70,(bVar7 & 0xfe) != 2 && fVar8 - this.lastConfirmedAt <= 0.75,point,in_x4);
		LAB_02bc2184:
		if (*(long *)(lVar1 + 0x28) == lStack_38) {
			return;
		}
		FUN_05699c00();
	}

	private void ShowKill(int victim, KillInfo k, bool hasPoint = False, Vector3 point)
	{
		uint uVar1;
		int iVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		int iVar4;
		Wardraft_Combat_HitMarkerX_o *pWVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_String_o *pSVar7;
		Wardraft_Combat_KillNotice_o *__this_03;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Combat_CombatFeedback_c *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		System_Collections_Generic_List_T__o *apSStack_c0 [2];
		System_String_o *pSStack_b0;
		undefined8 uStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		undefined8 uStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_64;

		iStack_64 = victim;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		uVar1 = (Wardraft_Combat_HitMarkerX_TypeInfo._2).cctor_finished;
		if (hasPoint) {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Combat_HitMarkerX.Get();
			Wardraft_Combat_HitMarkerX.MarkKill(pWVar5,point);
		}
		else {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Combat_HitMarkerX.Get();
			Wardraft_Combat_HitMarkerX.MarkKill(pWVar5);
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_CombatSettings.Get();
		pMVar9 = 0x0;
		Wardraft_Audio_SfxPool.Play2D(pWVar6.killConfirm,1.0,2);
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Combat_CombatFeedback._KillConfirmSounds_k__BackingField;
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._KillConfirmSounds_k__BackingField = iVar4 + 1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Interaction_HandGrabber.All;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_a0,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
		SStack_80._index = SStack_a0._index;
		SStack_80._version = SStack_a0._version;
		SStack_80._list = SStack_a0._list;
		SStack_80._current = SStack_a0._current;
		while( true ) {
			do {
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					__this_00 = SStack_80._current;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						pSVar7 = "";
						if (this.hooked != null) {
							pSVar7 = Wardraft_Combat_CombatNetwork.PlayerName(__this_02,iStack_64,pMVar9);
						}
						bVar3 = System_String.IsNullOrEmpty(pSVar7);
						if (bVar3) {
							pSVar7 = System_Int32.ToString((int)&iStack_64);
							pSVar7 = System_String.Concat("Player ",pSVar7);
						}
						if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_03 = Wardraft_Combat_KillNotice.Get();
						apSStack_c0[1]._0_1_ = k.cause;
						apSStack_c0[1]._1_1_ = k.self;
						apSStack_c0[1]._2_1_ = k.headshot;
						apSStack_c0[1]._3_1_ = k.field_0xb;
						apSStack_c0[1]._4_4_ = k.time;
						apSStack_c0[0] = *(System_Collections_Generic_List_T__o **)k;
						uStack_a8._0_1_ = k.thrown;
						uStack_a8._1_7_ = *(undefined7 *)&k.field_0x19;
						pSStack_b0 = k.weapon;
						SStack_a0._list = apSStack_c0[0];
						SStack_a0._8_8_ = apSStack_c0[1];
						SStack_a0._current = pSStack_b0;
						uStack_88 = uStack_a8;
						iVar4 = Wardraft_Combat_KillNotice.ShowKill(__this_03,apSStack_c0,pSVar7);
						pMVar9 = extraout_x1;
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar9 = extraout_x1_00;
						}
						set = Wardraft_Combat_CombatFeedback.StreakLayer(iVar4,pMVar9);
						if (((set != null) && (set.clips != null)) && (set.clips.Length != 0))
						{
							Wardraft_Audio_SfxPool.Play2D(set,1.0,2);
							if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_Combat_CombatFeedback. _StreakSounds_k__BackingField;
							if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar8 = Wardraft_Combat_CombatFeedback_TypeInfo;
							Wardraft_Combat_CombatFeedback._StreakSounds_k__BackingField = iVar2 + 1;
							if ((pWVar8._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar8 = Wardraft_Combat_CombatFeedback_TypeInfo;
							}
							pWVar8.static_fields._LastStreakSound_k__BackingField = iVar4;
						}
						return;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar9 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
				} while (!bVar3);
			} while (*(Wardraft_Interaction_IHandInteractable_o **)((long)__this_00 + 0x38) == null);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar6 == null) break;
			Wardraft_Interaction_HandGrabber.Haptic(__this_00,pWVar6.killHaptic,0.06);
		}
		ThrowNullReferenceException();
	}

	public static SoundSet StreakLayer(int streak)
	{
		Wardraft_Combat_CombatSettings_o *pWVar1;
		MethodInfo *extraout_x1;
		Wardraft_Audio_SoundSet_o **ppWVar2;

		if (streak < 4) {
			if (streak == 3) {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
				}
				pWVar1 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar1 == null) goto LAB_02bc2398;
				ppWVar2 = &pWVar1.streakTriple;
			}
			else {
				if (streak != 2) {
					return 0x0;
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
				}
				pWVar1 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar1 == null) {
		LAB_02bc2398:
					ThrowNullReferenceException();
				}
				ppWVar2 = &pWVar1.streakDouble;
			}
		}
		else {
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
			}
			pWVar1 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar1 == null) goto LAB_02bc2398;
			ppWVar2 = &pWVar1.streakQuad;
		}
		return *ppWVar2;
	}

	private void OnLocalDied(int killer)
	{
		bool bVar1;
		Wardraft_Combat_KillNotice_o *__this_00;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *x;

		if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_KillNotice.Get();
		if (__this_00 != null) {
			Wardraft_Combat_KillNotice.ResetStreak(__this_00);
			__this_00.showing = false;
			__this_00.hasPending = false;
			x = __this_00.card;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((__this_00.card != null) && (pUVar2 = UnityEngine_Component.get_gameObject(__this_00.card), pUVar2 != null)) {
					if (pcRam0000000005e1ae08 == (code *)0x0) {
						pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					(*pcRam0000000005e1ae08)(pUVar2,0);
					return;
				}
				ThrowNullReferenceException();
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_KillConfirmSounds()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._KillConfirmSounds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_KillConfirmSounds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._KillConfirmSounds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_StreakSounds()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._StreakSounds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_StreakSounds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._StreakSounds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastStreakSound()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._LastStreakSound_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastStreakSound(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._LastStreakSound_k__BackingField = value;
		return;
	}

	private void OnHurt(LocalDamage d)
	{
		long lVar1;
		int iVar2;
		UnityEngine_Vector3_o worldFrom;
		Il2CppObject *__this_00;
		bool bVar3;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		Wardraft_Combat_CombatSettings_o *pWVar5;
		System_Collections_Generic_List_HandGrabber__o *pSVar6;
		Wardraft_Combat_ScreenFx_o *pWVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		byte bVar8;
		float fVar9;
		Wardraft_Combat_LocalDamage_o WStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		bVar8 = d.killed & 1;
		if (d.cause == 3) {
			if ((d.killed & 1U) == 0) {
				pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo);
				}
				pWVar5 = Wardraft_Combat_CombatSettings.Get();
				if ((pWVar5 != null) && (pWVar4 != null)) {
					Wardraft_Audio_SfxPool.Play2D(pWVar5.hurt,pWVar4.burnTickHurtVolume,2);
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Interaction_HandGrabber.All;
					if (pSVar6 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar6,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
						SStack_a0._index = SStack_b8._index;
						SStack_a0._version = SStack_b8._version;
						SStack_a0._list = SStack_b8._list;
						SStack_a0._current = SStack_b8._current;
						while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar3) {
							Wardraft_Interaction_HandGrabber.Haptic(SStack_a0._current, pWVar4.burnTickHaptic,pWVar4.burnTickHapticTime);
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar7 = Wardraft_Combat_ScreenFx.Get();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
						if (bVar3) {
							if (pWVar7 == null) goto LAB_02bc2b5c;
							Wardraft_Combat_ScreenFx.BurnTick(pWVar7,pWVar4.burnTickPulse,pWVar4.burnTickPulseTime);
						}
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField;
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatFeedback._BurnTicks_k__BackingField = iVar2 + 1;
						return;
					}
				}
				goto LAB_02bc2b5c;
			}
			bVar8 = 1;
		}
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_CombatSettings.Get();
		if (pWVar5 != null) {
			lVar1 = 0x1f8;
			if (bVar8 != 0) {
				lVar1 = 0x200;
			}
			Wardraft_Audio_SfxPool.Play2D(*(Wardraft_Audio_SoundSet_o **)((long)&pWVar5.klass + lVar1),1.0,2);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Combat_CombatFeedback._HitTakenSounds_k__BackingField;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CombatFeedback._HitTakenSounds_k__BackingField = iVar2 + 1;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Interaction_HandGrabber.All;
			if (pSVar6 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar6,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				SStack_a0._index = SStack_b8._index;
				SStack_a0._version = SStack_b8._version;
				SStack_a0._list = SStack_b8._list;
				SStack_a0._current = SStack_b8._current;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), __this_00 = SStack_a0._current, bVar3) {
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Combat_CombatSettings.Get();
					Wardraft_Interaction_HandGrabber.Haptic(__this_00,pWVar5.hurtHaptic,0.08);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_01 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(pWVar7,null);
				if (bVar3) {
					return;
				}
				iVar2 = d.damage;
				bVar3 = d.killed;
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = Wardraft_Combat_CombatFeedback.HurtFlashStrength(iVar2,(bool)(bVar3 & 1),method_01);
				pWVar5 = Wardraft_Combat_CombatSettings.Get();
				if ((pWVar5 != null) && (pWVar7 != null)) {
					Wardraft_Combat_ScreenFx.HurtFlash(pWVar7,fVar9,pWVar5.hurtFlashTime);
					WStack_e0.weapon = d.weapon;
					WStack_e0.healthAfter = d.healthAfter;
					WStack_e0.zone = d.zone;
					WStack_e0.killed = d.killed;
					WStack_e0.cause = d.cause;
					WStack_e0.self = d.self;
					WStack_e0.damage = d.damage;
					WStack_e0.attacker = d.attacker;
					WStack_e0._24_8_ = *(undefined8 *)&(d.origin).z;
					WStack_e0.origin.x = (d.origin).x;
					WStack_e0.origin.y = (d.origin).y;
					bVar3 = Wardraft_Combat_CombatFeedback.ShowsIndicator(&WStack_e0,method_00);
					if (!bVar3) {
						return;
					}
					worldFrom = d.origin;
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar5 != null) {
						fVar9 = pWVar5.hitIndicator;
						pWVar5 = Wardraft_Combat_CombatSettings.Get();
						if (pWVar5 != null) {
							Wardraft_Combat_ScreenFx.HitIndicator(pWVar7,worldFrom,fVar9,pWVar5.hitIndicatorTime);
							return;
						}
					}
				}
			}
		}
		LAB_02bc2b5c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_HitTakenSounds()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._HitTakenSounds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_HitTakenSounds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._HitTakenSounds_k__BackingField = value;
		return;
	}

	public static float HurtFlashStrength(int damage, bool killed)
	{
		Wardraft_Combat_CombatSettings_o *pWVar1;
		float fVar2;
		float fVar3;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_CombatSettings.Get();
		if (pWVar1 != null) {
			if (killed) {
				return pWVar1.hurtFlashMax;
			}
			fVar2 = pWVar1.hurtFlashDamageForMax;
			if (fVar2 <= 1.0) {
				fVar2 = 1.0;
			}
			fVar2 = (float)damage / fVar2;
			if (fVar2 < 0.0) {
				fVar2 = 0.0;
			}
			pWVar1 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar1 != null) {
				fVar3 = pWVar1.hurtFlashMin;
				pWVar1 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar1 != null) {
					return fVar3 + fVar2 * (pWVar1.hurtFlashMax - fVar3);
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static bool ShowsIndicator(LocalDamage d)
	{
		int iVar1;
		int iVar2;
		Wardraft_Combat_CombatNetwork_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		UnityEngine_Vector3_StaticFields *pUVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;

		if (((d.self & 1U) == 0) && (d.cause != 3)) {
			fVar6 = (d.origin).x;
			uVar7 = (d.origin).y;
			uVar8 = (d.origin).z;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar4 = (pUVar3.zeroVector).y;
			uVar5 = (pUVar3.zeroVector).z;
			fVar6 = fVar6 - (pUVar3.zeroVector).x;
			if (9.9999994e-11 <= ((float)uVar8 - (float)uVar5) * ((float)uVar8 - (float)uVar5) + fVar6 * fVar6 + ((float)uVar7 - (float)uVar4) * ((float)uVar7 - (float)uVar4)) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_03;
				}
				this = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if (this != null) {
					iVar1 = d.attacker;
					iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(this,method);
					return iVar1 != iVar2;
				}
				return true;
			}
		}
		return false;
	}

	private void OnWhiz(Vector3 point, float distance)
	{
		int iVar1;
		Wardraft_Combat_CombatSettings_o *method_00;
		Wardraft_Combat_CombatFeedback_c *method_01;
		MethodInfo *extraout_x1;
		Wardraft_Audio_SoundSet_o *set;
		float fVar2;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		method_00 = Wardraft_Combat_CombatSettings.Get();
		if (method_00 != null) {
			set = method_00.whiz;
			fVar2 = Wardraft_Combat_CombatFeedback.WhizVolume(distance,method_00);
			Wardraft_Audio_SfxPool.Play(set,point,fVar2,0);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_CombatFeedback._Whizzes_k__BackingField;
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = Wardraft_Combat_CombatFeedback_TypeInfo;
			Wardraft_Combat_CombatFeedback._Whizzes_k__BackingField = iVar1 + 1;
			if ((method_01._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = Wardraft_Combat_CombatFeedback_TypeInfo;
			}
			method_01.static_fields._LastWhizDistance_k__BackingField = distance;
			fVar2 = Wardraft_Combat_CombatFeedback.WhizVolume(distance,method_01);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CombatFeedback._LastWhizVolume_k__BackingField = fVar2;
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_Whizzes()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._Whizzes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Whizzes(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatFeedback_TypeInfo,method);
		}
		Wardraft_Combat_CombatFeedback._Whizzes_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_LastWhizDistance()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._LastWhizDistance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastWhizDistance(float value)
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._LastWhizDistance_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_LastWhizVolume()
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_CombatFeedback._LastWhizVolume_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastWhizVolume(float value)
	{
		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CombatFeedback._LastWhizVolume_k__BackingField = value;
		return;
	}

	public static float WhizVolume(float distance)
	{
		Wardraft_Combat_CombatSettings_o *pWVar1;
		float fVar2;
		float fVar3;

		if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_CombatSettings.Get();
		if (pWVar1 != null) {
			fVar2 = pWVar1.whizDistance;
			if (pWVar1.whizDistance <= 0.1) {
				fVar2 = 0.1;
			}
			fVar2 = distance / fVar2;
			fVar3 = fVar2;
			if (1.0 < fVar2) {
				fVar3 = 1.0;
			}
			fVar3 = 1.0 - fVar3;
			if (fVar2 < 0.0) {
				fVar3 = 1.0;
			}
			pWVar1 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar1 != null) {
				fVar2 = fVar3;
				if (1.0 < fVar3) {
					fVar2 = 1.0;
				}
				if (fVar3 < 0.0) {
					fVar2 = 0.0;
				}
				return pWVar1.whizFarVolume + fVar2 * (1.0 - pWVar1.whizFarVolume);
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.lastConfirmedAt = -100.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Combat_CombatFeedback_StaticFields *pWVar1;
		undefined8 uVar2;

		uVar2 = NEON_fmov(0xbf800000,4);
		pWVar1 = Wardraft_Combat_CombatFeedback_TypeInfo.static_fields;
		pWVar1._LastTickFrame_k__BackingField = -1;
		pWVar1._LastWhizDistance_k__BackingField = (float)(int)uVar2;
		pWVar1._LastWhizVolume_k__BackingField = (float)(int)((ulong)uVar2 >> 0x20);
		return;
	}
}

