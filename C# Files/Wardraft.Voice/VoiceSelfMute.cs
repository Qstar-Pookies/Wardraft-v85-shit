// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
public static class VoiceSelfMute // TypeDefIndex: 185
{
	// Fields
	private const string Key = "wd_self_mute";
	private static int cached; // 0x0

	// Properties
	public static bool Muted { get; set; }

	// Methods

	public static void Reload()
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Voice_VoiceTransmitGate_o *this;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Voice_VoiceSelfMute.cached = -1;
		this = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_02 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(this,null);
		if (!bVar3) {
			return;
		}
		method_01 = extraout_x1;
		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method_01);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,method_02);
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

	public static bool get_Muted()
	{
		int iVar1;
		Wardraft_Voice_VoiceSelfMute_c *pWVar2;

		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo);
		}
		pWVar2 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
		if (Wardraft_Voice_VoiceSelfMute.cached < 0) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_self_mute",0);
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo);
			}
			pWVar2 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
			Wardraft_Voice_VoiceSelfMute.cached = (uint)(iVar1 != 0);
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
		}
		return pWVar2.static_fields.cached == 1;
	}

	public static void set_Muted(bool value)
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Voice_VoiceTransmitGate_o *this;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo,method);
		}
		Wardraft_Voice_VoiceSelfMute.cached = (uint)value;
		UnityEngine_PlayerPrefs.SetInt("wd_self_mute",(uint)value);
		UnityEngine_PlayerPrefs.Save();
		this = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_02 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(this,null);
		if (!bVar3) {
			return;
		}
		method_01 = extraout_x1_01;
		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method_01);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,method_02);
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

	private static void .cctor()
	{
		Wardraft_Voice_VoiceSelfMute.cached = -1;
		return;
	}
}

