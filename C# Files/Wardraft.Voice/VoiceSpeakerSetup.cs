// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
[RequireComponent(typeof(AudioSource))]
public class VoiceSpeakerSetup : MonoBehaviour // TypeDefIndex: 187
{
	// Fields
	private AudioSource source; // 0x20
	private int appliedRevision; // 0x28
	private bool audible; // 0x2C
	private bool deadMuted; // 0x2D
	private PlayerCombatState life; // 0x30
	private bool lifeSearched; // 0x38
	private Func<AnimationCurve> appliedRolloffHook; // 0x40
	private string linkedUid; // 0x48
	private int linkedActor; // 0x50
	private float nextUidCheck; // 0x54
	public static Func<string, int> UidToActor; // 0x0
	private bool excludedMuted; // 0x58
	public static Func<string, bool> UidExcluded; // 0x8
	public static Func<bool> GlobalVoice; // 0x10
	public static Func<int, bool> GlobalVoiceFor; // 0x18
	private bool appliedGlobal; // 0x59
	public static Func<AnimationCurve> ProximityRolloff; // 0x20
	public static Func<int, bool> LocallyMuted; // 0x28
	private bool appliedMuted; // 0x5A
	public static Func<bool> PrivateLobby; // 0x30

	// Properties
	public bool Audible { get; set; }
	public bool DeadMuted { get; }
	public bool IsMuted { get; }
	public int Actor { get; }
	public AudioSource Source { get; }
	public bool ExcludedMuted { get; }

	// Methods

	public bool get_Audible()
	{
		return this.audible;
	}

	public void set_Audible(bool value)
	{
		this.audible = value;
		this.appliedRevision = -1;
		return;
	}

	public bool get_DeadMuted()
	{
		return this.deadMuted;
	}

	public bool get_IsMuted()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.source;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar3 = this.source;
			if (pUVar3 != null) {
				if (pcRam0000000005e19830 == (code *)0x0) {
					pcRam0000000005e19830 = (code *)func_0x026009d0(&UNK_0117e31f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				uVar2 = (*pcRam0000000005e19830)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	private void Awake()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *pMVar5;
		Wardraft_Voice_VoiceChatSettings_o *pWVar6;
		UnityEngine_AnimationCurve_o *metersCurve;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_Func_AnimationCurve__o *pSVar7;
		UnityEngine_AudioSource_o **ppUVar8;
		float fVar9;

		pUVar3 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<AudioSource>__);
		this.source = pUVar3;
		func_0x026009b8();
		pUVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<VoiceSpeakerCeiling>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		pMVar5 = extraout_x1;
		if (bVar1) {
			__this_00 = UnityEngine_Component.get_gameObject(this);
			UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<VoiceSpeakerCeiling>__);
			pMVar5 = extraout_x1_00;
		}
		Wardraft_Voice_VoiceSpeakerSetup.FindLife(this,pMVar5);
		ppUVar8 = &this.source;
		pUVar4 = *ppUVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		pMVar5 = (ulong)bVar1;
		if (bVar1) {
			pUVar3 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AudioSource>__);
			this.source = pUVar3;
			pMVar5 = func_0x026009b8(ppUVar8,pUVar3);
		}
		pWVar6 = Wardraft_Voice_VoiceChatSettings.Get(pMVar5);
		if (pWVar6 == null) goto LAB_029c2658;
		this.appliedRevision = pWVar6._Revision_k__BackingField;
		pUVar3 = this.source;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.Route(pUVar3,3);
		pSVar7 = Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
		if (pSVar7 == null) {
			pUVar3 = *ppUVar8;
		LAB_029c2508:
			metersCurve = pWVar6.distanceRolloff;
			bVar1 = false;
		}
		else {
			metersCurve =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
			pUVar3 = *ppUVar8;
			if (metersCurve == null) goto LAB_029c2508;
			bVar1 = true;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.ApplyRolloff(pUVar3,metersCurve);
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsGlobal(this,method_00);
		fVar9 = 0.0;
		if (!bVar2) {
			fVar9 = 1.0;
		}
		this.appliedGlobal = bVar2;
		if (!bVar1 && !bVar2) {
			fVar9 = 1.0 - pWVar6.flatten;
		}
		if (this.source == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spatialBlend(this.source,fVar9);
		if (*ppUVar8 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_dopplerLevel(*ppUVar8,0.0);
		if (*ppUVar8 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spread(*ppUVar8,0.0);
		if (*ppUVar8 == null) goto LAB_029c2658;
		fVar9 = pWVar6.speakerVolume;
		if (fVar9 < 0.0) {
			fVar9 = 0.0;
		}
		UnityEngine_AudioSource.set_volume(*ppUVar8,fVar9);
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsLocallyMuted(this,method_01);
		this.appliedMuted = bVar1;
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsExcluded(this,method_02);
		this.excludedMuted = bVar1;
		if (this.audible == false) {
		LAB_029c2610:
			bVar1 = true;
			pUVar3 = this.source;
		}
		else {
			bVar2 = this.appliedMuted != false;
			pUVar3 = this.source;
			if (bVar2) {
				pUVar3 = 0x0;
			}
			if (bVar1 || bVar2) goto LAB_029c2610;
			bVar1 = false;
			if (this.deadMuted != false) {
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.ModeGlobal(this,method_03);
				bVar1 = !bVar1;
			}
		}
		if (pUVar3 != null) {
			if (pcRam0000000005e19838 == (code *)0x0) {
				pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19838)(pUVar3,bVar1);
			return;
		}
		LAB_029c2658:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_VoiceSpeakerSetup__o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar7;
		undefined8 *puVar8;

		this.appliedRevision = -1;
		if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceActivity_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceActivity_TypeInfo,method);
		}
		__this_00 =  Wardraft_Voice_VoiceActivity.speakers;
		if (__this_00 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_00,this,  Method_System_Collections_Generic_List<VoiceSpeakerSetup>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<VoiceSpeakerSetup>_Add__;
			pSVar6 = Wardraft_Voice_VoiceActivity.speakers;
			if (pSVar6 != null) {
				lVar7 = *(long *)(pSVar6 + 0x10);
				*(int *)(pSVar6 + 0x1c) = *(int *)(pSVar6 + 0x1c) + 1;
				if (lVar7 != 0) {
					uVar2 = *(uint *)(pSVar6 + 0x18);
					if (uVar2 < *(uint *)(lVar7 + 0x18)) {
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = this;
					}
					else {
						uVar2 = *(uint *)(pSVar6 + 0x18);
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						lVar7 = *(long *)(pSVar6 + 0x10);
						*(uint *)(pSVar6 + 0x18) = uVar2 + 1;
						puVar8 = (undefined8 *)(lVar7 + (long)(int)uVar2 * 8 + 0x20);
						*puVar8 = this;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)puVar8 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)puVar8 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int index;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceActivity_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceActivity_TypeInfo,method);
		}
		__this_00 =  Wardraft_Voice_VoiceActivity.speakers;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<VoiceSpeakerSetup>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public int get_Actor()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		Wardraft_Combat_PlayerCombatState_o *x;

		x = this.life;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			iVar2 = this.life._Actor_k__BackingField;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	public AudioSource get_Source()
	{
		return this.source;
	}

	private void OnDestroy()
	{
		System_Action_PlayerCombatState__bool__c *pSVar1;
		bool bVar2;
		System_Action_T1__T2__o *__this_00;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_PlayerCombatState__bool__o *pSVar5;
		MethodInfo *extraout_x1;
		Wardraft_Combat_PlayerCombatState_o *pWVar6;
		System_Action_PlayerCombatState__bool__o **ppSVar7;
		System_Action_PlayerCombatState__bool__o *source;

		pWVar6 = this.life;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar2) {
			pWVar6 = this.life;
			__this_00 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
			System_Action<object,_bool>.ctor(__this_00,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
			ppSVar7 = &pWVar6.AliveChanged;
			source = *ppSVar7;
			do {
				pSVar3 = System_Delegate.Remove(source,__this_00);
				pSVar1 = System_Action<PlayerCombatState,_bool>_TypeInfo;
				if (pSVar3 == null) {
					lVar4 = 0;
				}
				else {
					lVar4 = func_0x02600b70(pSVar3,System_Action<PlayerCombatState,_bool>_TypeInfo);
					if (lVar4 == 0) {
						ThrowInvalidCastException(pSVar3,pSVar1);
					}
				}
				pSVar5 = func_0x025c3720(ppSVar7,lVar4,source);
				bVar2 = source != pSVar5;
				source = pSVar5;
			} while (bVar2);
			return;
		}
		return;
	}

	public void LinkUid(string uid)
	{
		this.linkedUid = uid;
		func_0x026009b8(&this.linkedUid);
		this.linkedActor = -1;
		this.nextUidCheck = 0.0;
		this.lifeSearched = true;
		return;
	}

	private void ResolveUid()
	{
		bool bVar1;
		int actor;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_Action_T1__T2__o *pSVar2;
		System_Func_string__int__o *pSVar3;
		Wardraft_Combat_PlayerCombatState_o **ppWVar4;
		Wardraft_Combat_PlayerCombatState_o *pWVar5;
		Wardraft_Combat_PlayerCombatState_o *pWVar6;
		float fVar7;

		fVar7 = UnityEngine_Time.get_unscaledTime();
		if (this.nextUidCheck <= fVar7) {
			fVar7 = UnityEngine_Time.get_unscaledTime();
			this.nextUidCheck = fVar7 + 0.5;
			pSVar3 = Wardraft_Voice_VoiceSpeakerSetup.UidToActor;
			if (pSVar3 == null) {
				if (this.linkedActor == 0) {
					return;
				}
				actor = 0;
			}
			else {
				actor = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,this.linkedUid,pSVar3.method);
				if (actor == this.linkedActor) {
					if (actor < 1) {
						return;
					}
					pWVar5 = this.life;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
					if (bVar1) {
						if (this.life == null) goto LAB_029c2b34;
						if (this.life._Actor_k__BackingField == actor) {
							return;
						}
					}
				}
			}
			this.linkedActor = actor;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = 0x0;
			if ((0 < actor) && (__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField, __this_00 != null)) {
				pWVar5 = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,actor);
			}
			ppWVar4 = &this.life;
			pWVar6 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar5,pWVar6);
			if (bVar1) {
				pWVar6 = *ppWVar4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if (bVar1) {
					pWVar6 = this.life;
					pSVar2 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
					System_Action<object,_bool>.ctor(pSVar2,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
					if (pWVar6 == null) goto LAB_029c2b34;
					Wardraft_Combat_PlayerCombatState.remove_AliveChanged(pWVar6,pSVar2);
				}
				*ppWVar4 = pWVar5;
				func_0x026009b8(ppWVar4,pWVar5);
				pWVar5 = *ppWVar4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (bVar1) {
					pWVar5 = this.life;
					pSVar2 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
					System_Action<object,_bool>.ctor(pSVar2,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
					if (pWVar5 == null) goto LAB_029c2b34;
					Wardraft_Combat_PlayerCombatState.add_AliveChanged(pWVar5,pSVar2);
				}
			}
			pWVar5 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar1) {
				if (*ppWVar4 == null) {
		LAB_029c2b34:
					ThrowNullReferenceException();
				}
				bVar1 = (*ppWVar4)._IsDead_k__BackingField != false;
			}
			else {
				bVar1 = false;
			}
			this.deadMuted = bVar1;
			this.appliedRevision = -1;
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		UnityEngine_AnimationCurve_o *metersCurve;
		MethodInfo *pMVar4;
		Wardraft_Voice_VoiceChatSettings_o *pWVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		System_Func_AnimationCurve__o *pSVar6;
		int iVar7;
		UnityEngine_AudioSource_o **ppUVar8;
		Wardraft_Combat_PlayerCombatState_o *pWVar9;
		UnityEngine_Object_o *x;
		float fVar10;

		if (this.linkedUid == null) {
			pWVar9 = this.life;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar9,null);
			if ((bVar2) && (this.lifeSearched == false)) {
				Wardraft_Voice_VoiceSpeakerSetup.FindLife(this,method_04);
			}
		}
		else {
			Wardraft_Voice_VoiceSpeakerSetup.ResolveUid(this,method);
		}
		pWVar9 = this.life;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar2) {
			if (this.life == null) goto LAB_029c2ce8;
			bVar2 = this.life._IsDead_k__BackingField;
		}
		else {
			bVar2 = false;
		}
		if (bVar2 != this.deadMuted) {
			this.deadMuted = bVar2;
			this.appliedRevision = -1;
		}
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsExcluded(this,method_05);
		if (this.excludedMuted != bVar2) {
			this.excludedMuted = bVar2;
			this.appliedRevision = -1;
		}
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsGlobal(this,method_06);
		if (this.appliedGlobal != bVar2) {
			this.appliedRevision = -1;
		}
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsLocallyMuted(this,method_07);
		if (this.appliedMuted != bVar2) {
			this.appliedRevision = -1;
		}
		pSVar6 = Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
		pMVar4 = &this.appliedRolloffHook;
		if (pSVar6 == *(System_Func_AnimationCurve__o **)pMVar4) {
			iVar7 = this.appliedRevision;
		}
		else {
			this.appliedRolloffHook = pSVar6;
			pMVar4 = func_0x026009b8();
			iVar7 = -1;
			this.appliedRevision = -1;
		}
		pWVar5 = Wardraft_Voice_VoiceChatSettings.Get(pMVar4);
		if (pWVar5 == null) {
		LAB_029c2ce8:
			ThrowNullReferenceException();
		}
		if (iVar7 == pWVar5._Revision_k__BackingField) {
			return;
		}
		ppUVar8 = &this.source;
		x = *ppUVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		pMVar4 = (ulong)bVar2;
		if (bVar2) {
			pUVar3 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AudioSource>__);
			this.source = pUVar3;
			pMVar4 = func_0x026009b8(ppUVar8,pUVar3);
		}
		pWVar5 = Wardraft_Voice_VoiceChatSettings.Get(pMVar4);
		if (pWVar5 == null) goto LAB_029c2658;
		this.appliedRevision = pWVar5._Revision_k__BackingField;
		pUVar3 = this.source;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.Route(pUVar3,3);
		pSVar6 = Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
		if (pSVar6 == null) {
			pUVar3 = *ppUVar8;
		LAB_029c2508:
			metersCurve = pWVar5.distanceRolloff;
			bVar2 = false;
		}
		else {
			metersCurve =  (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
			pUVar3 = *ppUVar8;
			if (metersCurve == null) goto LAB_029c2508;
			bVar2 = true;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.ApplyRolloff(pUVar3,metersCurve);
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsGlobal(this,method_00);
		fVar10 = 0.0;
		if (!bVar1) {
			fVar10 = 1.0;
		}
		this.appliedGlobal = bVar1;
		if (!bVar2 && !bVar1) {
			fVar10 = 1.0 - pWVar5.flatten;
		}
		if (this.source == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spatialBlend(this.source,fVar10);
		if (*ppUVar8 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_dopplerLevel(*ppUVar8,0.0);
		if (*ppUVar8 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spread(*ppUVar8,0.0);
		if (*ppUVar8 == null) goto LAB_029c2658;
		fVar10 = pWVar5.speakerVolume;
		if (fVar10 < 0.0) {
			fVar10 = 0.0;
		}
		UnityEngine_AudioSource.set_volume(*ppUVar8,fVar10);
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsLocallyMuted(this,method_01);
		this.appliedMuted = bVar2;
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsExcluded(this,method_02);
		this.excludedMuted = bVar2;
		if (this.audible == false) {
		LAB_029c2610:
			bVar2 = true;
			pUVar3 = this.source;
		}
		else {
			bVar1 = this.appliedMuted != false;
			pUVar3 = this.source;
			if (bVar1) {
				pUVar3 = 0x0;
			}
			if (bVar2 || bVar1) goto LAB_029c2610;
			bVar2 = false;
			if (this.deadMuted != false) {
				bVar2 = Wardraft_Voice_VoiceSpeakerSetup.ModeGlobal(this,method_03);
				bVar2 = !bVar2;
			}
		}
		if (pUVar3 != null) {
			if (pcRam0000000005e19838 == (code *)0x0) {
				pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19838)(pUVar3,bVar2);
			return;
		}
		LAB_029c2658:
		ThrowNullReferenceException();
	}

	private void FindLife()
	{
		System_Action_PlayerCombatState__bool__c *pSVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Combat_PlayerCombatState_o *pWVar4;
		System_Action_T1__T2__o *pSVar5;
		System_Delegate_o *pSVar6;
		long lVar7;
		System_Action_PlayerCombatState__bool__o *pSVar8;
		Wardraft_Combat_PlayerCombatState_o **ppWVar9;
		System_Action_PlayerCombatState__bool__o **ppSVar10;
		System_Action_PlayerCombatState__bool__o *a;
		Wardraft_Combat_PlayerCombatState_o *pWVar11;

		this.lifeSearched = true;
		pUVar3 = UnityEngine_Component.get_transform(this);
		if (pUVar3 != null) {
			pUVar3 = UnityEngine_Transform.get_parent(pUVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (bVar2) {
				if (pUVar3 == null) goto LAB_029c23d0;
				pUVar3 = UnityEngine_Transform.get_root(pUVar3);
			}
			if (pUVar3 != null) {
				pWVar4 =  UnityEngine_Component.GetComponentInChildren<object>(pUVar3,true,  Method_UnityEngine_Component_GetComponentInChildren<PlayerCombatState>__);
				ppWVar9 = &this.life;
				pWVar11 = *ppWVar9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar4,pWVar11);
				if (!bVar2) {
					pWVar11 = *ppWVar9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar11,null);
					if (bVar2) {
						pWVar11 = this.life;
						pSVar5 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
						System_Action<object,_bool>.ctor(pSVar5,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
						if (pWVar11 == null) goto LAB_029c23d0;
						Wardraft_Combat_PlayerCombatState.remove_AliveChanged(pWVar11,pSVar5);
					}
					*ppWVar9 = pWVar4;
					func_0x026009b8(ppWVar9,pWVar4);
					pWVar4 = *ppWVar9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
					if (bVar2) {
						pWVar4 = this.life;
						pSVar5 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
						System_Action<object,_bool>.ctor(pSVar5,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
						if (pWVar4 != null) {
							ppSVar10 = &pWVar4.AliveChanged;
							a = *ppSVar10;
							do {
								pSVar6 = System_Delegate.Combine(a,pSVar5);
								pSVar1 = System_Action<PlayerCombatState,_bool>_TypeInfo;
								if (pSVar6 == null) {
									lVar7 = 0;
								}
								else {
									lVar7 = func_0x02600b70(pSVar6,System_Action<PlayerCombatState,_bool>_TypeInfo);
									if (lVar7 == 0) {
										ThrowInvalidCastException(pSVar6,pSVar1);
									}
								}
								pSVar8 = func_0x025c3720(ppSVar10,lVar7,a);
								bVar2 = a != pSVar8;
								a = pSVar8;
							} while (bVar2);
							return;
						}
						goto LAB_029c23d0;
					}
				}
				return;
			}
		}
		LAB_029c23d0:
		ThrowNullReferenceException();
	}

	public void LinkLife(PlayerCombatState state)
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *method_00;
		Wardraft_Voice_VoiceChatSettings_o *pWVar4;
		UnityEngine_AnimationCurve_o *metersCurve;
		System_Action_T1__T2__o *pSVar5;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		System_Func_AnimationCurve__o *pSVar6;
		UnityEngine_AudioSource_o **ppUVar7;
		Wardraft_Combat_PlayerCombatState_o **ppWVar8;
		UnityEngine_Object_o *x;
		Wardraft_Combat_PlayerCombatState_o *pWVar9;
		float fVar10;

		ppWVar8 = &this.life;
		pWVar9 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar2) {
			pWVar9 = this.life;
			pSVar5 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
			System_Action<object,_bool>.ctor(pSVar5,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
			if (pWVar9 == null) goto LAB_029c3180;
			Wardraft_Combat_PlayerCombatState.remove_AliveChanged(pWVar9,pSVar5);
		}
		this.life = state;
		func_0x026009b8(ppWVar8,state);
		this.lifeSearched = true;
		pWVar9 = this.life;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar2) {
			pWVar9 = this.life;
			pSVar5 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
			System_Action<object,_bool>.ctor(pSVar5,this, (longlong)Method_Wardraft_Voice_VoiceSpeakerSetup_OnAliveChanged__, 0x0);
			if (pWVar9 == null) goto LAB_029c3180;
			Wardraft_Combat_PlayerCombatState.add_AliveChanged(pWVar9,pSVar5);
		}
		pWVar9 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar2) {
			if (*ppWVar8 == null) {
		LAB_029c3180:
				ThrowNullReferenceException();
			}
			bVar2 = (*ppWVar8)._IsDead_k__BackingField != false;
		}
		else {
			bVar2 = false;
		}
		this.deadMuted = bVar2;
		ppUVar7 = &this.source;
		x = *ppUVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		method_00 = (ulong)bVar2;
		if (bVar2) {
			pUVar3 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AudioSource>__);
			this.source = pUVar3;
			method_00 = func_0x026009b8(ppUVar7,pUVar3);
		}
		pWVar4 = Wardraft_Voice_VoiceChatSettings.Get(method_00);
		if (pWVar4 == null) goto LAB_029c2658;
		this.appliedRevision = pWVar4._Revision_k__BackingField;
		pUVar3 = this.source;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.Route(pUVar3,3);
		pSVar6 = Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
		if (pSVar6 == null) {
			pUVar3 = *ppUVar7;
		LAB_029c2508:
			metersCurve = pWVar4.distanceRolloff;
			bVar2 = false;
		}
		else {
			metersCurve =  (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
			pUVar3 = *ppUVar7;
			if (metersCurve == null) goto LAB_029c2508;
			bVar2 = true;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.ApplyRolloff(pUVar3,metersCurve);
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsGlobal(this,method_01);
		fVar10 = 0.0;
		if (!bVar1) {
			fVar10 = 1.0;
		}
		this.appliedGlobal = bVar1;
		if (!bVar2 && !bVar1) {
			fVar10 = 1.0 - pWVar4.flatten;
		}
		if (this.source == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spatialBlend(this.source,fVar10);
		if (*ppUVar7 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_dopplerLevel(*ppUVar7,0.0);
		if (*ppUVar7 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spread(*ppUVar7,0.0);
		if (*ppUVar7 == null) goto LAB_029c2658;
		fVar10 = pWVar4.speakerVolume;
		if (fVar10 < 0.0) {
			fVar10 = 0.0;
		}
		UnityEngine_AudioSource.set_volume(*ppUVar7,fVar10);
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsLocallyMuted(this,method_02);
		this.appliedMuted = bVar2;
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsExcluded(this,method_03);
		this.excludedMuted = bVar2;
		if (this.audible == false) {
		LAB_029c2610:
			bVar2 = true;
			pUVar3 = this.source;
		}
		else {
			bVar1 = this.appliedMuted != false;
			pUVar3 = this.source;
			if (bVar1) {
				pUVar3 = 0x0;
			}
			if (bVar2 || bVar1) goto LAB_029c2610;
			bVar2 = false;
			if (this.deadMuted != false) {
				bVar2 = Wardraft_Voice_VoiceSpeakerSetup.ModeGlobal(this,method_04);
				bVar2 = !bVar2;
			}
		}
		if (pUVar3 != null) {
			if (pcRam0000000005e19838 == (code *)0x0) {
				pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19838)(pUVar3,bVar2);
			return;
		}
		LAB_029c2658:
		ThrowNullReferenceException();
	}

	private void OnAliveChanged(PlayerCombatState state, bool alive)
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *method_00;
		Wardraft_Voice_VoiceChatSettings_o *pWVar4;
		UnityEngine_AnimationCurve_o *metersCurve;
		Wardraft_Combat_PlayerCombatState_o *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		System_Func_AnimationCurve__o *pSVar5;
		UnityEngine_AudioSource_o **ppUVar6;
		UnityEngine_Object_o *x;
		float fVar7;

		this.deadMuted = (bool)(~alive & 1);
		ppUVar6 = &this.source;
		x = *ppUVar6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,state);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		method_00 = (ulong)bVar1;
		if (bVar1) {
			pUVar3 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AudioSource>__);
			this.source = pUVar3;
			method_00 = func_0x026009b8(ppUVar6,pUVar3);
		}
		pWVar4 = Wardraft_Voice_VoiceChatSettings.Get(method_00);
		if (pWVar4 == null) goto LAB_029c2658;
		this.appliedRevision = pWVar4._Revision_k__BackingField;
		pUVar3 = this.source;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.Route(pUVar3,3);
		pSVar5 = Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
		if (pSVar5 == null) {
			pUVar3 = *ppUVar6;
		LAB_029c2508:
			metersCurve = pWVar4.distanceRolloff;
			bVar1 = false;
		}
		else {
			metersCurve =  (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
			pUVar3 = *ppUVar6;
			if (metersCurve == null) goto LAB_029c2508;
			bVar1 = true;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.ApplyRolloff(pUVar3,metersCurve);
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsGlobal(this,method_01);
		fVar7 = 0.0;
		if (!bVar2) {
			fVar7 = 1.0;
		}
		this.appliedGlobal = bVar2;
		if (!bVar1 && !bVar2) {
			fVar7 = 1.0 - pWVar4.flatten;
		}
		if (this.source == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spatialBlend(this.source,fVar7);
		if (*ppUVar6 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_dopplerLevel(*ppUVar6,0.0);
		if (*ppUVar6 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spread(*ppUVar6,0.0);
		if (*ppUVar6 == null) goto LAB_029c2658;
		fVar7 = pWVar4.speakerVolume;
		if (fVar7 < 0.0) {
			fVar7 = 0.0;
		}
		UnityEngine_AudioSource.set_volume(*ppUVar6,fVar7);
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsLocallyMuted(this,method_02);
		this.appliedMuted = bVar1;
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsExcluded(this,method_03);
		this.excludedMuted = bVar1;
		if (this.audible == false) {
		LAB_029c2610:
			bVar1 = true;
			pUVar3 = this.source;
		}
		else {
			bVar2 = this.appliedMuted != false;
			pUVar3 = this.source;
			if (bVar2) {
				pUVar3 = 0x0;
			}
			if (bVar1 || bVar2) goto LAB_029c2610;
			bVar1 = false;
			if (this.deadMuted != false) {
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.ModeGlobal(this,method_04);
				bVar1 = !bVar1;
			}
		}
		if (pUVar3 != null) {
			if (pcRam0000000005e19838 == (code *)0x0) {
				pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19838)(pUVar3,bVar1);
			return;
		}
		LAB_029c2658:
		ThrowNullReferenceException();
	}

	public void Apply()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *method_00;
		Wardraft_Voice_VoiceChatSettings_o *pWVar4;
		UnityEngine_AnimationCurve_o *metersCurve;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		System_Func_AnimationCurve__o *pSVar5;
		UnityEngine_AudioSource_o **ppUVar6;
		UnityEngine_Object_o *x;
		float fVar7;

		ppUVar6 = &this.source;
		x = *ppUVar6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		method_00 = (ulong)bVar1;
		if (bVar1) {
			pUVar3 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AudioSource>__);
			this.source = pUVar3;
			method_00 = func_0x026009b8(ppUVar6,pUVar3);
		}
		pWVar4 = Wardraft_Voice_VoiceChatSettings.Get(method_00);
		if (pWVar4 == null) goto LAB_029c2658;
		this.appliedRevision = pWVar4._Revision_k__BackingField;
		pUVar3 = this.source;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.Route(pUVar3,3);
		pSVar5 = Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
		if (pSVar5 == null) {
			pUVar3 = *ppUVar6;
		LAB_029c2508:
			metersCurve = pWVar4.distanceRolloff;
			bVar1 = false;
		}
		else {
			metersCurve =  (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
			pUVar3 = *ppUVar6;
			if (metersCurve == null) goto LAB_029c2508;
			bVar1 = true;
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioMix.ApplyRolloff(pUVar3,metersCurve);
		bVar2 = Wardraft_Voice_VoiceSpeakerSetup.IsGlobal(this,method_01);
		fVar7 = 0.0;
		if (!bVar2) {
			fVar7 = 1.0;
		}
		this.appliedGlobal = bVar2;
		if (!bVar1 && !bVar2) {
			fVar7 = 1.0 - pWVar4.flatten;
		}
		if (this.source == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spatialBlend(this.source,fVar7);
		if (*ppUVar6 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_dopplerLevel(*ppUVar6,0.0);
		if (*ppUVar6 == null) goto LAB_029c2658;
		UnityEngine_AudioSource.set_spread(*ppUVar6,0.0);
		if (*ppUVar6 == null) goto LAB_029c2658;
		fVar7 = pWVar4.speakerVolume;
		if (fVar7 < 0.0) {
			fVar7 = 0.0;
		}
		UnityEngine_AudioSource.set_volume(*ppUVar6,fVar7);
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsLocallyMuted(this,method_02);
		this.appliedMuted = bVar1;
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.IsExcluded(this,method_03);
		this.excludedMuted = bVar1;
		if (this.audible == false) {
		LAB_029c2610:
			bVar1 = true;
			pUVar3 = this.source;
		}
		else {
			bVar2 = this.appliedMuted != false;
			pUVar3 = this.source;
			if (bVar2) {
				pUVar3 = 0x0;
			}
			if (bVar1 || bVar2) goto LAB_029c2610;
			bVar1 = false;
			if (this.deadMuted != false) {
				bVar1 = Wardraft_Voice_VoiceSpeakerSetup.ModeGlobal(this,method_04);
				bVar1 = !bVar1;
			}
		}
		if (pUVar3 != null) {
			if (pcRam0000000005e19838 == (code *)0x0) {
				pcRam0000000005e19838 = (code *)func_0x026009d0(&UNK_01162c0f /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19838)(pUVar3,bVar1);
			return;
		}
		LAB_029c2658:
		ThrowNullReferenceException();
	}

	public bool get_ExcludedMuted()
	{
		return this.excludedMuted;
	}

	private bool IsExcluded()
	{
		byte bVar1;
		bool bVar2;
		System_Func_string__bool__o *pSVar3;
		Wardraft_Combat_PlayerCombatState_o *x;

		if (this.linkedUid == null) {
			x = this.life;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				bVar1 = this.life.excluded != false;
				goto LAB_029c2de0;
			}
		}
		else {
			pSVar3 = Wardraft_Voice_VoiceSpeakerSetup.UidExcluded;
			if (pSVar3 != null) {
				bVar1 = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,this.linkedUid,pSVar3.method);
				goto LAB_029c2de0;
			}
		}
		bVar1 = 0;
		LAB_029c2de0:
		return (bool)(bVar1 & 1);
	}

	private bool IsLocallyMuted()
	{
		bool bVar1;
		undefined1 uVar2;
		MethodInfo *extraout_x1;
		System_Func_int__bool__o *pSVar3;
		Wardraft_Combat_PlayerCombatState_o *x;

		if (Wardraft_Voice_VoiceSpeakerSetup.LocallyMuted != null) {
			x = this.life;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((this.life != null) && (pSVar3 = Wardraft_Voice_VoiceSpeakerSetup.LocallyMuted, pSVar3 != null)) {
					uVar2 = (*(code *)pSVar3.invoke_impl) (pSVar3.method_code,this.life._Actor_k__BackingField,pSVar3.method);
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private static bool InPrivateLobby()
	{
		byte bVar1;
		System_Func_bool__o *pSVar2;

		pSVar2 = Wardraft_Voice_VoiceSpeakerSetup.PrivateLobby;
		if (pSVar2 == null) {
			bVar1 = 0;
		}
		else {
			bVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
		}
		return (bool)(bVar1 & 1);
	}

	private bool IsGlobal()
	{
		bool bVar1;
		undefined1 uVar2;
		Wardraft_Voice_VoiceSpeakerSetup_o *method_00;
		int iVar3;
		System_Func_bool__o *pSVar4;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Func_int__bool__o *pSVar5;

		method_00 = this;
		bVar1 = Wardraft_Voice_VoiceSpeakerSetup.InPrivateLobby(method_00);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			pSVar5 = Wardraft_Voice_VoiceSpeakerSetup.GlobalVoiceFor;
			if (pSVar5 != null) {
				x = this.life;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					iVar3 = this.life._Actor_k__BackingField;
				}
				else {
					iVar3 = 0;
				}
				uVar2 = (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,iVar3,pSVar5.method);
				return (bool)uVar2;
			}
			pSVar4 = Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice;
			if (pSVar4 != null) {
				uVar2 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
				return (bool)uVar2;
			}
			bVar1 = false;
		}
		return bVar1;
	}

	private bool ModeGlobal()
	{
		bool bVar1;
		undefined1 uVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		System_Func_bool__o *pSVar4;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Func_int__bool__o *pSVar5;

		pSVar5 = Wardraft_Voice_VoiceSpeakerSetup.GlobalVoiceFor;
		if (pSVar5 != null) {
			x = this.life;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				iVar3 = this.life._Actor_k__BackingField;
			}
			else {
				iVar3 = 0;
			}
			uVar2 = (*(code *)pSVar5.invoke_impl)(pSVar5.method_code,iVar3,pSVar5.method);
			return (bool)uVar2;
		}
		pSVar4 = Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice;
		if (pSVar4 != null) {
			uVar2 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			return (bool)uVar2;
		}
		return false;
	}

	public void .ctor()
	{
		this.appliedRevision = -1;
		this.audible = true;
		this.linkedActor = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

