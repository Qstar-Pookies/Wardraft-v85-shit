// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class VoiceMicGain.GainFloat : IProcessor<float>, IDisposable // TypeDefIndex: 181
{
	// Fields
	public bool Disabled; // 0x10

	// Methods

	public float[] Process(float[] buf)
	{
		uint uVar1;
		Wardraft_Voice_VoiceMicGain_c *method_00;
		ulong uVar2;
		ulong uVar3;
		float gain;
		float threshold;
		float fVar4;

		if (this.Disabled == false) {
			if ((Wardraft_Voice_VoiceMicGain_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			gain = Wardraft_Voice_VoiceMicGain.gain;
			func_0x02600a90();
			threshold = Wardraft_Voice_VoiceMicGain.threshold;
			func_0x02600a90();
			if (0 < (int)buf.Length) {
				uVar3 = 0;
				uVar2 = buf.Length & 0xffffffff;
				do {
					if (uVar2 <= uVar3) {
		LAB_029bf0d8:
						ThrowIndexOutOfRangeException();
					}
					fVar4 = buf[uVar3];
					method_00 = Wardraft_Voice_VoiceMicGain_TypeInfo;
					if ((Wardraft_Voice_VoiceMicGain_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar4 = Wardraft_Voice_VoiceMicGain.Process(fVar4,gain,threshold,method_00);
					uVar1 = (uint)buf.Length;
					uVar2 = (ulong)uVar1;
					if (uVar2 <= uVar3) goto LAB_029bf0d8;
					buf[uVar3] = fVar4;
					uVar3 = uVar3 + 1;
				} while ((long)uVar3 < (long)(int)uVar1);
			}
		}
		return buf;
	}

	public void Dispose()
	{
		return;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private class VoiceMicGain.GainShort : IProcessor<short>, IDisposable // TypeDefIndex: 182
{
	// Fields
	public bool Disabled; // 0x10

	// Methods

	public short[] Process(short[] buf)
	{
		uint uVar1;
		short sVar2;
		Wardraft_Voice_VoiceMicGain_c *method_00;
		ulong uVar3;
		ulong uVar4;
		float fVar5;
		float fVar6;
		float gain;
		float threshold;

		if (this.Disabled == false) {
			if ((Wardraft_Voice_VoiceMicGain_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			gain = Wardraft_Voice_VoiceMicGain.gain;
			func_0x02600a90();
			threshold = Wardraft_Voice_VoiceMicGain.threshold;
			func_0x02600a90();
			if (0 < (int)buf.Length) {
				uVar4 = 0;
				uVar3 = buf.Length & 0xffffffff;
				do {
					if (uVar3 <= uVar4) {
		LAB_029bf234:
						ThrowIndexOutOfRangeException();
					}
					sVar2 = buf[uVar4];
					method_00 = Wardraft_Voice_VoiceMicGain_TypeInfo;
					if ((Wardraft_Voice_VoiceMicGain_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar5 = Wardraft_Voice_VoiceMicGain.Process((float)(int)sVar2 * 3.0517578e-05,gain,threshold,method_00);
					uVar1 = (uint)buf.Length;
					uVar3 = (ulong)uVar1;
					fVar5 = fVar5 * 32767.0;
					fVar6 = fVar5;
					if (32767.0 < fVar5) {
						fVar6 = 32767.0;
					}
					if (fVar5 < -32768.0) {
						fVar6 = -32768.0;
					}
					if (uVar3 <= uVar4) goto LAB_029bf234;
					sVar2 = 0;
					if (fVar6 != INFINITY) {
						sVar2 = (short)(int)fVar6;
					}
					buf[uVar4] = sVar2;
					uVar4 = uVar4 + 1;
				} while ((long)uVar4 < (long)(int)uVar1);
			}
		}
		return buf;
	}

	public void Dispose()
	{
		return;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Voice
[RequireComponent(typeof(Recorder))]
public class VoiceMicGain : MonoBehaviour // TypeDefIndex: 183
{
	// Fields
	private VoiceMicGain.GainFloat floatProcessor; // 0x20
	private VoiceMicGain.GainShort shortProcessor; // 0x28
	private static float gain; // 0x0
	private static float threshold; // 0x4

	// Methods

	private void Awake()
	{
		Wardraft_Voice_VoiceChatSettings_o *pWVar1;
		float fVar2;

		pWVar1 = Wardraft_Voice_VoiceChatSettings.Get(this);
		if (pWVar1 != null) {
			fVar2 = pWVar1.micGain;
			if ((Wardraft_Voice_VoiceMicGain_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			func_0x02600a90();
			Wardraft_Voice_VoiceMicGain.gain = fVar2;
			fVar2 = pWVar1.limiterThreshold;
			func_0x02600a90();
			Wardraft_Voice_VoiceMicGain.threshold = fVar2;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		Wardraft_Voice_VoiceChatSettings_o *pWVar1;
		float fVar2;

		pWVar1 = Wardraft_Voice_VoiceChatSettings.Get(this);
		if (pWVar1 != null) {
			fVar2 = pWVar1.micGain;
			if ((Wardraft_Voice_VoiceMicGain_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			func_0x02600a90();
			Wardraft_Voice_VoiceMicGain.gain = fVar2;
			fVar2 = pWVar1.limiterThreshold;
			func_0x02600a90();
			Wardraft_Voice_VoiceMicGain.threshold = fVar2;
			return;
		}
		ThrowNullReferenceException();
	}

	private void PhotonVoiceCreated(PhotonVoiceCreatedParams p)
	{
		Photon_Voice_LocalVoiceAudioFloat_c PVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		Wardraft_Voice_VoiceMicGain_GainFloat_o *__this_00;
		long *plVar4;
		Wardraft_Voice_VoiceMicGain_GainShort_o *__this_01;
		long lVar5;
		undefined8 uVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		Il2CppObject *pIVar8;
		Photon_Voice_LocalVoice_c *pPVar9;
		ulong uVar10;
		System_Object_array *pSVar11;
		Photon_Voice_LocalVoice_o *pPVar12;
		Il2CppObject *pIVar13;
		ulong uVar14;
		bool abStack_34 [4];

		if (p != null) {
			pPVar12 = p._Voice_k__BackingField;
			if (pPVar12 == null) {
				return;
			}
			pPVar9 = pPVar12.klass;
			PVar1 = (Photon_Voice_LocalVoiceAudioFloat_c)(pPVar9._2).naturalAligment;
			if (((byte)PVar1 < (byte)Photon_Voice_LocalVoiceAudioFloat_TypeInfo[0x130]) || ((pPVar9._2).typeHierarchy [(ulong)(byte)Photon_Voice_LocalVoiceAudioFloat_TypeInfo[0x130] - 1] != Photon_Voice_LocalVoiceAudioFloat_TypeInfo)) {
				if ((byte)PVar1 < (byte)* (Photon_Voice_LocalVoiceAudioShort_TypeInfo + 0x130)) {
					return;
				}
				if ((pPVar9._2).typeHierarchy [(ulong)(byte)* (Photon_Voice_LocalVoiceAudioShort_TypeInfo + 0x130) - 1] != Photon_Voice_LocalVoiceAudioShort_TypeInfo) {
					return;
				}
				plVar4 = (long *)func_0x02600adc(Photon_Voice_IProcessor<short>___TypeInfo,1);
				__this_01 =  func_0x02600c80(Wardraft_Voice_VoiceMicGain_GainShort_TypeInfo);
				System_Object.ctor(__this_01);
				this.shortProcessor = __this_01;
				func_0x026009b8(&this.shortProcessor,__this_01);
				if (plVar4 == (long *)0x0) goto LAB_029bee60;
				if ((__this_01 != null) && (lVar5 = func_0x02600b70(__this_01,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) goto LAB_029bee68;
				if ((int)plVar4[3] != 0) {
					plVar4[4] = (long)__this_01;
					func_0x026009b8(plVar4 + 4,__this_01);
					pMVar3 = Method_Photon_Voice_LocalVoiceFramed<short>_AddPostProcessor__;
					pIVar13 = pPVar12.disposeLock;
					abStack_34[0] = false;
					System_Threading_Monitor.Enter(pIVar13,abStack_34);
					if (0 < (int)plVar4[3]) {
						uVar14 = 0;
						uVar10 = plVar4[3] & 0xffffffff;
						do {
							pSVar7 = *(System_Collections_Generic_List_object__o **)&pPVar12[1].transmitEnabled;
							pIVar8 = plVar4[uVar14 + 4];
							pSVar11 = pSVar7._items;
							lVar5 = *(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x38);
							pSVar7._version = pSVar7._version + 1;
							uVar2 = pSVar7._size;
							if (uVar2 < (uint)pSVar11.Length) {
								pSVar7._size = uVar2 + 1;
								pSVar11[(int)uVar2] = pIVar8;
								func_0x026009b8(pSVar11.m_Items + (int)uVar2);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar7,pIVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(lVar5 + 0x20) + 0xc0) + 0x70));
							}
							uVar10 = (ulong)*(uint *)(plVar4 + 3);
							uVar14 = uVar14 + 1;
						} while ((long)uVar14 < (long)(int)*(uint *)(plVar4 + 3));
					}
					if (abStack_34[0] != false) {
						System_Threading_Monitor.Exit(pIVar13);
					}
					return;
				}
			}
			else {
				plVar4 = (long *)func_0x02600adc(Photon_Voice_IProcessor<float>___TypeInfo,1);
				__this_00 =  func_0x02600c80(Wardraft_Voice_VoiceMicGain_GainFloat_TypeInfo);
				System_Object.ctor(__this_00);
				this.floatProcessor = __this_00;
				func_0x026009b8(&this.floatProcessor,__this_00);
				if (plVar4 == (long *)0x0) goto LAB_029bee60;
				if ((__this_00 != null) && (lVar5 = func_0x02600b70(__this_00,*(undefined8 *)(*plVar4 + 0x40)), lVar5 == 0)) {
		LAB_029bee68:
					uVar6 = func_0x02600cac();
					FUN_02600b5c(uVar6,0);
				}
				if ((int)plVar4[3] != 0) {
					plVar4[4] = (long)__this_00;
					func_0x026009b8(plVar4 + 4,__this_00);
					pMVar3 = Method_Photon_Voice_LocalVoiceFramed<float>_AddPostProcessor__;
					pIVar13 = pPVar12.disposeLock;
					abStack_34[0] = false;
					System_Threading_Monitor.Enter(pIVar13,abStack_34);
					if (0 < (int)plVar4[3]) {
						uVar14 = 0;
						uVar10 = plVar4[3] & 0xffffffff;
						do {
							pSVar7 = *(System_Collections_Generic_List_object__o **)&pPVar12[1].transmitEnabled;
							pIVar8 = plVar4[uVar14 + 4];
							pSVar11 = pSVar7._items;
							lVar5 = *(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x38);
							pSVar7._version = pSVar7._version + 1;
							uVar2 = pSVar7._size;
							if (uVar2 < (uint)pSVar11.Length) {
								pSVar7._size = uVar2 + 1;
								pSVar11[(int)uVar2] = pIVar8;
								func_0x026009b8(pSVar11.m_Items + (int)uVar2);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar7,pIVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(lVar5 + 0x20) + 0xc0) + 0x70));
							}
							uVar10 = (ulong)*(uint *)(plVar4 + 3);
							uVar14 = uVar14 + 1;
						} while ((long)uVar14 < (long)(int)*(uint *)(plVar4 + 3));
					}
					if (abStack_34[0] != false) {
						System_Threading_Monitor.Exit(pIVar13);
					}
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_029bee60:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		if (this.floatProcessor != null) {
			this.floatProcessor.Disabled = false;
		}
		if (this.shortProcessor != null) {
			this.shortProcessor.Disabled = false;
		}
		return;
	}

	private void OnDisable()
	{
		if (this.floatProcessor != null) {
			this.floatProcessor.Disabled = true;
		}
		if (this.shortProcessor != null) {
			this.shortProcessor.Disabled = true;
		}
		return;
	}

	public static float Process(float x, float gain, float threshold)
	{
		float fVar1;
		float fVar2;
		double dVar3;
		float fVar4;

		fVar4 = x * gain;
		fVar2 = fVar4;
		if (threshold < ABS(fVar4)) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar3 = (double)FUN_05699c30((double)((ABS(fVar4) - threshold) / (1.0 - threshold)));
			fVar1 = (1.0 - threshold) * (float)dVar3 + threshold;
			fVar2 = -fVar1;
			if (0.0 <= fVar4) {
				fVar2 = fVar1;
			}
		}
		return fVar2;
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
		func_0x02600a90(method);
		Wardraft_Voice_VoiceMicGain.gain = 2.5;
		func_0x02600a90();
		Wardraft_Voice_VoiceMicGain.threshold = 0.6;
		return;
	}
}

