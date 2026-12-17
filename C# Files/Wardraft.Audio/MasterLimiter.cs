// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
[DisallowMultipleComponent]
public sealed class MasterLimiter : MonoBehaviour // TypeDefIndex: 1924
{
	// Fields
	public const float Ceiling = 0.9440609;
	private const float ReleaseSeconds = 0.06;
	public static bool Enabled; // 0x0
	public static float PeakIn; // 0x4
	public static float PeakOut; // 0x8
	public static float MinGain; // 0xC
	public static int Callbacks; // 0x10
	public static int LateCallbacks; // 0x14
	public static int NonFinite; // 0x18
	public static int LimitedBlocks; // 0x1C
	public static int Channels; // 0x20
	public static int BlockFrames; // 0x24
	public static double SumSqIn; // 0x28
	public static double SumSqOut; // 0x30
	public static long Frames; // 0x38
	public static float MaxGapMs; // 0x40
	private static readonly Stopwatch clock; // 0x48
	private float gain; // 0x20
	private float release; // 0x24
	private long lastTicks; // 0x28
	private int rate; // 0x30
	private static AudioListener attachedTo; // 0x50

	// Properties
	public static float RmsInDb { get; }
	public static float RmsOutDb { get; }

	// Methods

	public static void ResetStats()
	{
		Wardraft_Audio_MasterLimiter_StaticFields *pWVar1;

		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.PeakOut = 0.0;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.PeakIn = 0.0;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.MinGain = 1.0;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.LimitedBlocks = 0;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.NonFinite = 0;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.LateCallbacks = 0;
		func_0x02600a90();
		pWVar1 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
		pWVar1.Callbacks = 0;
		pWVar1.SumSqOut = 0.0;
		pWVar1.Frames = 0;
		pWVar1.SumSqIn = 0.0;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.MaxGapMs = 0.0;
		return;
	}

	private void Awake()
	{
		int iVar1;
		float fVar2;

		iVar1 = UnityEngine_AudioSettings.get_outputSampleRate();
		if (iVar1 < 0x1f41) {
			iVar1 = 8000;
		}
		this.rate = iVar1;
		fVar2 = (float)func_0x05699b80(-1.0 / ((float)iVar1 * 0.06));
		this.release = 1.0 - fVar2;
		this.gain = 1.0;
		return;
	}

	private void OnEnable()
	{
		int iVar1;
		float fVar2;

		iVar1 = UnityEngine_AudioSettings.get_outputSampleRate();
		if (iVar1 < 0x1f41) {
			iVar1 = 8000;
		}
		this.rate = iVar1;
		fVar2 = (float)func_0x05699b80(-1.0 / ((float)iVar1 * 0.06));
		this.gain = 1.0;
		this.release = 1.0 - fVar2;
		this.lastTicks = 0;
		return;
	}

	public void Configure()
	{
		int iVar1;
		float fVar2;

		iVar1 = UnityEngine_AudioSettings.get_outputSampleRate();
		if (iVar1 < 0x1f41) {
			iVar1 = 8000;
		}
		this.rate = iVar1;
		fVar2 = (float)func_0x05699b80(-1.0 / ((float)iVar1 * 0.06));
		this.release = 1.0 - fVar2;
		this.gain = 1.0;
		return;
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		int iVar5;
		bool bVar6;
		ulonglong uVar7;
		Wardraft_Audio_MasterLimiter_c *pWVar8;
		float fVar9;
		System_Diagnostics_Stopwatch_o *__this_00;
		longlong lVar10;
		Wardraft_Audio_MasterLimiter_StaticFields *pWVar11;
		float *pfVar12;
		ulong uVar13;
		int iVar14;
		int iVar15;
		long lVar16;
		ulong uVar17;
		ulong uVar18;
		ulong uVar19;
		long lVar20;
		uint uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		double dVar26;
		double dVar27;
		float fVar28;
		float fVar29;

		if (channels < 1) {
			return;
		}
		if (data != null) {
			uVar7 = data.Length;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Audio_MasterLimiter.clock;
			if (__this_00 != null) {
				iVar5 = 0;
				if (channels != 0) {
					iVar5 = (int)uVar7 / channels;
				}
				lVar10 = System_Diagnostics_Stopwatch.get_ElapsedTicks(__this_00);
				lVar16 = this.lastTicks;
				if ((lVar16 != 0) && (iVar15 = this.rate, 0 < iVar15)) {
					if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						iVar15 = this.rate;
					}
					fVar23 = ((float)(lVar10 - lVar16) * 1000.0) / (float)System_Diagnostics_Stopwatch.Frequency;
					if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar25 = Wardraft_Audio_MasterLimiter.MaxGapMs;
					func_0x02600a90();
					if (fVar25 < fVar23) {
						if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						func_0x02600a90();
						Wardraft_Audio_MasterLimiter.MaxGapMs = fVar23;
					}
					if ((((float)iVar5 * 1000.0) / (float)iVar15) * 3.0 + 5.0 < fVar23) {
						if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar15 = Wardraft_Audio_MasterLimiter.LateCallbacks;
						func_0x02600a90();
						func_0x02600a90();
						Wardraft_Audio_MasterLimiter.LateCallbacks = iVar15 + 1;
					}
				}
				this.lastTicks = lVar10;
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar15 = Wardraft_Audio_MasterLimiter.Callbacks;
				func_0x02600a90();
				func_0x02600a90();
				Wardraft_Audio_MasterLimiter.Callbacks = iVar15 + 1;
				func_0x02600a90();
				Wardraft_Audio_MasterLimiter.Channels = channels;
				func_0x02600a90();
				pWVar11 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
				pWVar11.BlockFrames = iVar5;
				fVar28 = this.gain;
				fVar23 = pWVar11.PeakIn;
				func_0x02600a90();
				fVar24 = Wardraft_Audio_MasterLimiter.PeakOut;
				func_0x02600a90();
				fVar25 = Wardraft_Audio_MasterLimiter.MinGain;
				func_0x02600a90();
				bVar4 = Wardraft_Audio_MasterLimiter.Enabled;
				func_0x02600a90();
				if (iVar5 < 1) {
					dVar27 = 0.0;
					dVar26 = 0.0;
					bVar6 = false;
				}
				else {
					uVar18 = (ulong)(uint)channels;
					iVar14 = 0;
					bVar6 = false;
					iVar15 = 0;
					uVar21 = 0;
					dVar26 = 0.0;
					dVar27 = 0.0;
					do {
						uVar17 = (ulong)uVar21;
						lVar20 = uVar17 << 0x20;
						fVar29 = 0.0;
						uVar19 = uVar18;
						lVar16 = lVar20;
						uVar13 = uVar17;
						do {
							if ((uint)data.Length <= uVar13) goto LAB_02c8232c;
							pfVar12 = (float *)((long)data.m_Items + (lVar16 >> 0x1e));
							fVar22 = *pfVar12;
							if ((~(uint)fVar22 & 0x7f800000) == 0) {
								*pfVar12 = 0.0;
								if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar3 = Wardraft_Audio_MasterLimiter.NonFinite;
								func_0x02600a90();
								func_0x02600a90();
								fVar28 = (float)NEON_fminnm(fVar28,0x3f000000);
								fVar22 = 0.0;
								Wardraft_Audio_MasterLimiter.NonFinite = iVar3 + 1;
							}
							fVar9 = -fVar22;
							if (0.0 <= fVar22) {
								fVar9 = fVar22;
							}
							lVar16 = lVar16 + 0x100000000;
							dVar26 = dVar26 + (double)(fVar22 * fVar22);
							if (fVar9 <= fVar29) {
								fVar9 = fVar29;
							}
							fVar29 = fVar9;
							uVar19 = uVar19 - 1;
							uVar13 = uVar13 + 1;
						} while (uVar19 != 0);
						fVar22 = fVar29;
						if (fVar29 <= fVar23) {
							fVar22 = fVar23;
						}
						fVar23 = fVar22;
						if (bVar4 != false) {
							if ((fVar28 < 1.0) && (fVar28 = fVar28 + (1.0 - fVar28) * this.release, 0.99999 < fVar28)) {
								fVar28 = 1.0;
							}
							fVar22 = 0.9440609 / fVar29;
							if (fVar29 * fVar28 <= 0.9440609) {
								fVar22 = fVar28;
							}
							fVar9 = fVar22;
							if (fVar25 <= fVar22) {
								fVar9 = fVar25;
							}
							fVar25 = fVar9;
							bVar6 = (bool)(bVar6 | 0.9440609 < fVar29 * fVar28);
							fVar28 = 1.0;
							if (fVar22 != 1.0) {
								uVar7 = data.Length;
								uVar13 = uVar18;
								do {
									if ((uint)uVar7 <= uVar17) goto LAB_02c8232c;
									lVar16 = lVar20 >> 0x1e;
									lVar20 = lVar20 + 0x100000000;
									uVar13 = uVar13 - 1;
									uVar17 = uVar17 + 1;
									*(float *)((long)data.m_Items + lVar16) = fVar22 * *(float *)((long)data.m_Items + lVar16);
									fVar28 = fVar22;
								} while (uVar13 != 0);
							}
						}
						uVar1 = (uint)data.Length;
						uVar2 = uVar21;
						if (uVar21 <= uVar1) {
							uVar2 = uVar1;
						}
						uVar13 = uVar18;
						uVar1 = uVar21;
						do {
							if (uVar2 + iVar14 <= channels - 1U) {
		LAB_02c8232c:
								ThrowIndexOutOfRangeException();
							}
							fVar22 = data[(int)uVar1];
							uVar1 = uVar1 + 1;
							fVar29 = -fVar22;
							if (0.0 <= fVar22) {
								fVar29 = fVar22;
							}
							dVar27 = dVar27 + (double)(fVar22 * fVar22);
							if (fVar29 <= fVar24) {
								fVar29 = fVar24;
							}
							fVar24 = fVar29;
							uVar13 = uVar13 - 1;
						} while (uVar13 != 0);
						iVar15 = iVar15 + 1;
						uVar21 = uVar21 + channels;
						iVar14 = iVar14 - channels;
					} while (iVar15 != iVar5);
				}
				this.gain = fVar28;
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				func_0x02600a90();
				Wardraft_Audio_MasterLimiter.PeakIn = fVar23;
				func_0x02600a90();
				Wardraft_Audio_MasterLimiter.PeakOut = fVar24;
				func_0x02600a90();
				pWVar8 = Wardraft_Audio_MasterLimiter_TypeInfo;
				pWVar11 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
				pWVar11.MinGain = fVar25;
				pWVar11.Frames = pWVar11.Frames + (long)(iVar5 * channels);
				pWVar11.SumSqIn = dVar26 + pWVar11.SumSqIn;
				pWVar11.SumSqOut = dVar27 + pWVar11.SumSqOut;
				if (!bVar6) {
					return;
				}
				if ((pWVar8._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
				}
				iVar5 = pWVar11.LimitedBlocks;
				func_0x02600a90();
				func_0x02600a90();
				Wardraft_Audio_MasterLimiter.LimitedBlocks = iVar5 + 1;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static float get_RmsInDb()
	{
		long lVar1;
		Wardraft_Audio_MasterLimiter_StaticFields *pWVar2;
		float fVar3;

		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
		lVar1 = pWVar2.Frames;
		if (lVar1 < 1) {
			fVar3 = -120.0;
		}
		else {
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
				lVar1 = pWVar2.Frames;
			}
			fVar3 = (float)func_0x05699bb0((float)(pWVar2.SumSqIn / (double)lVar1) + 1e-12);
			fVar3 = fVar3 * 10.0;
		}
		return fVar3;
	}

	public static float get_RmsOutDb()
	{
		long lVar1;
		Wardraft_Audio_MasterLimiter_StaticFields *pWVar2;
		float fVar3;

		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
		lVar1 = pWVar2.Frames;
		if (lVar1 < 1) {
			fVar3 = -120.0;
		}
		else {
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Audio_MasterLimiter_TypeInfo.static_fields;
				lVar1 = pWVar2.Frames;
			}
			fVar3 = (float)func_0x05699bb0((float)(pWVar2.SumSqOut / (double)lVar1) + 1e-12);
			fVar3 = fVar3 * 10.0;
		}
		return fVar3;
	}

	public static MasterLimiter Ensure()
	{
		bool bVar1;
		UnityEngine_Behaviour_o *this;
		UnityEngine_Component_o *__this_00;
		Wardraft_Audio_MasterLimiter_o *pWVar2;
		UnityEngine_AudioListener_o **ppUVar3;
		UnityEngine_GameObject_o *__this_01;
		System_String_o *pSVar4;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		UnityEngine_Object_o *pUVar5;
		int aiStack_28 [2];

		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_Audio_MasterLimiter.attachedTo;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar1) {
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Audio_MasterLimiter.attachedTo;
			if (this == null) goto LAB_02c82774;
			bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
			if (bVar1) {
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 =  Wardraft_Audio_MasterLimiter.attachedTo;
				if (__this_00 == null) goto LAB_02c82774;
				pWVar2 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<MasterLimiter>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
				if (bVar1) {
					return pWVar2;
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<AudioListener>__);
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		pWVar2 = 0x0;
		if (!bVar1) {
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar3 = &Wardraft_Audio_MasterLimiter.attachedTo;
			*ppUVar3 = pUVar5;
			func_0x026009b8(ppUVar3,pUVar5);
			if (pUVar5 == null) {
		LAB_02c82774:
				ThrowNullReferenceException();
			}
			pWVar2 =  UnityEngine_Component.GetComponent<object>(pUVar5,  Method_UnityEngine_Component_GetComponent<MasterLimiter>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				__this_01 = UnityEngine_Component.get_gameObject(pUVar5);
				if (__this_01 == null) goto LAB_02c82774;
				pWVar2 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<MasterLimiter>__);
				pSVar4 = UnityEngine_Object.get_name(pUVar5);
				aiStack_28[1] = 0xbefffff2;
				arg1 = func_0x02600b74(float_TypeInfo,aiStack_28 + 1);
				aiStack_28[0] = UnityEngine_AudioSettings.get_outputSampleRate();
				arg2 = func_0x02600b74(int_TypeInfo,aiStack_28);
				pSVar4 = System_String.Format("[Audio] master limiter on '{0}' (ceiling {1:F1} dBFS, rate {2})",pSVar4,arg1,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar4);
			}
		}
		return pWVar2;
	}

	public void .ctor()
	{
		this.gain = 1.0;
		this.release = 0.001;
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
		System_Diagnostics_Stopwatch_o *pSVar4;
		System_Diagnostics_Stopwatch_o **ppSVar5;

		func_0x02600a90(method);
		Wardraft_Audio_MasterLimiter.Enabled = true;
		func_0x02600a90();
		Wardraft_Audio_MasterLimiter.MinGain = 1.0;
		if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = System_Diagnostics_Stopwatch.StartNew();
		ppSVar5 = &Wardraft_Audio_MasterLimiter.clock;
		*ppSVar5 = pSVar4;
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

