// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
[RequireComponent(typeof(Recorder))]
[DefaultExecutionOrder(1000)]
public class VoiceTransmitGate : MonoBehaviour // TypeDefIndex: 188
{
	// Fields
	[CompilerGenerated]
	private static VoiceTransmitGate <Main>k__BackingField; // 0x0
	public readonly VoiceTransmitState State; // 0x20
	public CombatNetwork OverrideNetwork; // 0x28
	private Recorder recorder; // 0x30
	private CombatNetwork subscribed; // 0x38

	// Properties
	public static VoiceTransmitGate Main { get; set; }
	public Recorder Recorder { get; }
	private CombatNetwork Network { get; }

	// Methods

	[CompilerGenerated]
	public static VoiceTransmitGate get_Main()
	{
		return Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Main(VoiceTransmitGate value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Voice_VoiceTransmitGate_StaticFields *pWVar4;

		Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField = value;
		pWVar4 = Wardraft_Voice_VoiceTransmitGate_TypeInfo.static_fields;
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

	public Recorder get_Recorder()
	{
		return this.recorder;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void AutoAdd()
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *this;
		UnityEngine_Component_o *__this_00;
		uint uVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<Recorder>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					__this_00 = pSVar3[(int)uVar4];
					if (__this_00 == null) goto LAB_029c3544;
					x =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<VoiceTransmitGate>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						this = UnityEngine_Component.get_gameObject(__this_00);
						if (this == null) goto LAB_029c3544;
						UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<VoiceTransmitGate>__);
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return;
		}
		LAB_029c3544:
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Photon_Voice_Unity_Recorder_o *pPVar4;
		Photon_Voice_Unity_Recorder_o **ppPVar5;

		pPVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Recorder>__);
		ppPVar5 = &this.recorder;
		*ppPVar5 = pPVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppPVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppPVar5 >> 0xc & 0x3f);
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
		Wardraft_Voice_VoiceTransmitGate_StaticFields *pWVar4;
		MethodInfo *in_x2;
		Wardraft_Voice_VoiceTransmitGate_o *x;

		Wardraft_Voice_VoiceTransmitGate.Subscribe(this,0x0,in_x2);
		x = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField = 0x0;
			pWVar4 = Wardraft_Voice_VoiceTransmitGate_TypeInfo.static_fields;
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

	private CombatNetwork get_Network()
	{
		Wardraft_Combat_CombatNetwork_o *pWVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		pWVar1 = this.OverrideNetwork;
		if (pWVar1 == null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			pWVar1 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		}
		return pWVar1;
	}

	private void Update()
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,in_x2);
		}
		pWVar10 = this.State;
		if ((net == null) || (net._LocalDead_k__BackingField == false))
		{
			method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
		}
		else {
			bVar3 = true;
		}
		if (pWVar10 != null) {
			pWVar10._Blocked_k__BackingField = bVar3;
			ppPVar9 = &this.recorder;
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				pPVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Recorder>__);
				this.recorder = pPVar11;
				func_0x026009b8(ppPVar9,pPVar11);
			}
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				return;
			}
			pPVar11 = this.recorder;
			if ((pPVar11 != null) && (pWVar10 = this.State, pWVar10 != null)) {
				bVar3 = pPVar11.transmitEnabled;
				cVar1 = bVar3;
				if (pWVar10.initialized == false) {
					pWVar10._Wanted_k__BackingField = bVar3;
					pWVar10.initialized = true;
				}
				else if (pWVar10.lastApplied == bVar3) {
					cVar1 = pWVar10._Wanted_k__BackingField;
				}
				else {
					pWVar10._Wanted_k__BackingField = bVar3;
				}
				if (cVar1 == '\0') {
					fVar12 = 0.0;
					pWVar10.lastApplied = false;
					if (bVar3 != false) {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,false);
					}
				}
				else {
					bVar2 = pWVar10._Blocked_k__BackingField;
					pWVar10.lastApplied = (bool)(bVar2 ^ 1);
					if ((bVar3 != false) == (bVar2 == false)) {
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
					}
					else {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,bVar2 == false);
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
						pPVar11 = *ppPVar9;
						if (pPVar11 == null) goto LAB_029c1c34;
					}
					fVar12 = 0.0;
					if ((pPVar11.recordingEnabled != false) && (pPVar4 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar11), pPVar4 != null)) {
						lVar6 = *(long *)pPVar4;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar8 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
									puVar5 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
									goto LAB_029c1cb0;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar5 = (undefined8 *) func_0x025e35b8(pPVar4,Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
						fVar12 = (float)(*(code *)*puVar5)(pPVar4,puVar5[1]);
					}
				}
		LAB_029c1cc0:
				if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Voice_VoiceActivity.LocalLevel = fVar12;
				return;
			}
		}
		LAB_029c1c34:
		ThrowNullReferenceException();
	}

	public void Refresh()
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,in_x2);
		}
		pWVar10 = this.State;
		if ((net == null) || (net._LocalDead_k__BackingField == false))
		{
			method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
		}
		else {
			bVar3 = true;
		}
		if (pWVar10 != null) {
			pWVar10._Blocked_k__BackingField = bVar3;
			ppPVar9 = &this.recorder;
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				pPVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Recorder>__);
				this.recorder = pPVar11;
				func_0x026009b8(ppPVar9,pPVar11);
			}
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				return;
			}
			pPVar11 = this.recorder;
			if ((pPVar11 != null) && (pWVar10 = this.State, pWVar10 != null)) {
				bVar3 = pPVar11.transmitEnabled;
				cVar1 = bVar3;
				if (pWVar10.initialized == false) {
					pWVar10._Wanted_k__BackingField = bVar3;
					pWVar10.initialized = true;
				}
				else if (pWVar10.lastApplied == bVar3) {
					cVar1 = pWVar10._Wanted_k__BackingField;
				}
				else {
					pWVar10._Wanted_k__BackingField = bVar3;
				}
				if (cVar1 == '\0') {
					fVar12 = 0.0;
					pWVar10.lastApplied = false;
					if (bVar3 != false) {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,false);
					}
				}
				else {
					bVar2 = pWVar10._Blocked_k__BackingField;
					pWVar10.lastApplied = (bool)(bVar2 ^ 1);
					if ((bVar3 != false) == (bVar2 == false)) {
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
					}
					else {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,bVar2 == false);
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
						pPVar11 = *ppPVar9;
						if (pPVar11 == null) goto LAB_029c1c34;
					}
					fVar12 = 0.0;
					if ((pPVar11.recordingEnabled != false) && (pPVar4 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar11), pPVar4 != null)) {
						lVar6 = *(long *)pPVar4;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar8 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
									puVar5 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
									goto LAB_029c1cb0;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar5 = (undefined8 *) func_0x025e35b8(pPVar4,Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
						fVar12 = (float)(*(code *)*puVar5)(pPVar4,puVar5[1]);
					}
				}
		LAB_029c1cc0:
				if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Voice_VoiceActivity.LocalLevel = fVar12;
				return;
			}
		}
		LAB_029c1c34:
		ThrowNullReferenceException();
	}

	private void Subscribe(CombatNetwork net)
	{
		bool bVar1;
		System_Action_int__o *pSVar2;
		System_Action_o *pSVar3;
		System_Delegate_o *pSVar4;
		System_Action_o *pSVar5;
		System_Action_o **ppSVar6;
		Wardraft_Combat_CombatNetwork_o **ppWVar7;
		System_Action_o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar8;

		ppWVar7 = &this.subscribed;
		pWVar8 = *ppWVar7;
		if (pWVar8 != null) {
			pSVar2 = func_0x02600c80(System_Action<int>_TypeInfo);
			System_Action<int>.ctor(pSVar2,this, (longlong)Method_Wardraft_Voice_VoiceTransmitGate_OnDied__,null);
			Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar8,pSVar2);
			pWVar8 = this.subscribed;
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Voice_VoiceTransmitGate_OnRespawned__);
			if (pWVar8 == null) goto LAB_029c38d0;
			Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar8,pSVar3);
		}
		*ppWVar7 = net;
		func_0x026009b8(ppWVar7,net);
		pWVar8 = *ppWVar7;
		if (pWVar8 == null) {
			return;
		}
		pSVar2 = func_0x02600c80(System_Action<int>_TypeInfo);
		System_Action<int>.ctor(pSVar2,this, (longlong)Method_Wardraft_Voice_VoiceTransmitGate_OnDied__,null);
		Wardraft_Combat_CombatNetwork.add_LocalDied(pWVar8,pSVar2);
		pWVar8 = this.subscribed;
		pSVar3 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Voice_VoiceTransmitGate_OnRespawned__);
		if (pWVar8 != null) {
			ppSVar6 = &pWVar8.LocalRespawned;
			a = *ppSVar6;
			while ((pSVar4 = System_Delegate.Combine(a,pSVar3), pSVar4 == 0x0 || (pSVar4.klass == System_Action_TypeInfo))) {
				pSVar5 = func_0x025c3720(ppSVar6,pSVar4,a);
				bVar1 = a == pSVar5;
				a = pSVar5;
				if (bVar1) {
					return;
				}
			}
			ThrowInvalidCastException(pSVar4);
		}
		LAB_029c38d0:
		ThrowNullReferenceException();
	}

	private void OnDied(int killer)
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,in_x2);
		}
		pWVar10 = this.State;
		if ((net == null) || (net._LocalDead_k__BackingField == false))
		{
			method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
		}
		else {
			bVar3 = true;
		}
		if (pWVar10 != null) {
			pWVar10._Blocked_k__BackingField = bVar3;
			ppPVar9 = &this.recorder;
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				pPVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Recorder>__);
				this.recorder = pPVar11;
				func_0x026009b8(ppPVar9,pPVar11);
			}
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				return;
			}
			pPVar11 = this.recorder;
			if ((pPVar11 != null) && (pWVar10 = this.State, pWVar10 != null)) {
				bVar3 = pPVar11.transmitEnabled;
				cVar1 = bVar3;
				if (pWVar10.initialized == false) {
					pWVar10._Wanted_k__BackingField = bVar3;
					pWVar10.initialized = true;
				}
				else if (pWVar10.lastApplied == bVar3) {
					cVar1 = pWVar10._Wanted_k__BackingField;
				}
				else {
					pWVar10._Wanted_k__BackingField = bVar3;
				}
				if (cVar1 == '\0') {
					fVar12 = 0.0;
					pWVar10.lastApplied = false;
					if (bVar3 != false) {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,false);
					}
				}
				else {
					bVar2 = pWVar10._Blocked_k__BackingField;
					pWVar10.lastApplied = (bool)(bVar2 ^ 1);
					if ((bVar3 != false) == (bVar2 == false)) {
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
					}
					else {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,bVar2 == false);
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
						pPVar11 = *ppPVar9;
						if (pPVar11 == null) goto LAB_029c1c34;
					}
					fVar12 = 0.0;
					if ((pPVar11.recordingEnabled != false) && (pPVar4 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar11), pPVar4 != null)) {
						lVar6 = *(long *)pPVar4;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar8 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
									puVar5 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
									goto LAB_029c1cb0;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar5 = (undefined8 *) func_0x025e35b8(pPVar4,Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
						fVar12 = (float)(*(code *)*puVar5)(pPVar4,puVar5[1]);
					}
				}
		LAB_029c1cc0:
				if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Voice_VoiceActivity.LocalLevel = fVar12;
				return;
			}
		}
		LAB_029c1c34:
		ThrowNullReferenceException();
	}

	private void OnRespawned()
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,in_x2);
		}
		pWVar10 = this.State;
		if ((net == null) || (net._LocalDead_k__BackingField == false))
		{
			method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
		}
		else {
			bVar3 = true;
		}
		if (pWVar10 != null) {
			pWVar10._Blocked_k__BackingField = bVar3;
			ppPVar9 = &this.recorder;
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				pPVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Recorder>__);
				this.recorder = pPVar11;
				func_0x026009b8(ppPVar9,pPVar11);
			}
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				return;
			}
			pPVar11 = this.recorder;
			if ((pPVar11 != null) && (pWVar10 = this.State, pWVar10 != null)) {
				bVar3 = pPVar11.transmitEnabled;
				cVar1 = bVar3;
				if (pWVar10.initialized == false) {
					pWVar10._Wanted_k__BackingField = bVar3;
					pWVar10.initialized = true;
				}
				else if (pWVar10.lastApplied == bVar3) {
					cVar1 = pWVar10._Wanted_k__BackingField;
				}
				else {
					pWVar10._Wanted_k__BackingField = bVar3;
				}
				if (cVar1 == '\0') {
					fVar12 = 0.0;
					pWVar10.lastApplied = false;
					if (bVar3 != false) {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,false);
					}
				}
				else {
					bVar2 = pWVar10._Blocked_k__BackingField;
					pWVar10.lastApplied = (bool)(bVar2 ^ 1);
					if ((bVar3 != false) == (bVar2 == false)) {
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
					}
					else {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,bVar2 == false);
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
						pPVar11 = *ppPVar9;
						if (pPVar11 == null) goto LAB_029c1c34;
					}
					fVar12 = 0.0;
					if ((pPVar11.recordingEnabled != false) && (pPVar4 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar11), pPVar4 != null)) {
						lVar6 = *(long *)pPVar4;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar8 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
									puVar5 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
									goto LAB_029c1cb0;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar5 = (undefined8 *) func_0x025e35b8(pPVar4,Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
						fVar12 = (float)(*(code *)*puVar5)(pPVar4,puVar5[1]);
					}
				}
		LAB_029c1cc0:
				if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Voice_VoiceActivity.LocalLevel = fVar12;
				return;
			}
		}
		LAB_029c1c34:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_Voice_VoiceTransmitState_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Voice_VoiceTransmitState_TypeInfo,method);
		__this_00._Wanted_k__BackingField = true;
		System_Object.ctor(__this_00);
		this.State = __this_00;
		func_0x026009b8(&this.State,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

