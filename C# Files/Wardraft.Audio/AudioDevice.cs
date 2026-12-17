// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class AudioDevice.Sim // TypeDefIndex: 1907
{
	// Fields
	public int rate; // 0x10
	public int burst; // 0x14
	public int mode; // 0x18
	public int otherRecorders; // 0x1C
	public bool silenced; // 0x20

	// Methods

	public void .ctor()
	{
		this.rate = 48000;
		this.burst = 0xc0;
		return;
	}
}

// Namespace: 
public struct AudioDevice.Snapshot // TypeDefIndex: 1908
{
	// Fields
	public int nativeRate; // 0x0
	public int burst; // 0x4
	public int mode; // 0x8
	public int recorders; // 0xC
	public bool ourCaptureSilenced; // 0x10
	public bool valid; // 0x11

	// Methods

	public override string ToString()
	{
		System_String_o **ppSVar1;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		long lVar3;
		System_String_o *pSVar4;
		undefined8 uVar5;
		MethodInfo *method_00;
		System_String_o *pSVar6;
		int iStack_44;
		int iStack_38;
		int iStack_34;

		if (this.valid == false) {
			return "device unknown (not Android)";
		}
		args = func_0x02600adc(object___TypeInfo,5);
		iStack_34 = this.nativeRate;
		pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_34);
		if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_02c78e24:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar2;
			func_0x026009b8(args.m_Items,pIVar2);
			iStack_38 = this.burst;
			pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_38);
			if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c78e24;
			if (1 < (uint)args.Length) {
				args[1] = pIVar2;
				func_0x026009b8(args.m_Items + 1,pIVar2);
				pSVar4 = Wardraft_Audio_AudioDevice.ModeName(this.mode,method_00);
				if ((pSVar4 != null) && (lVar3 = func_0x02600b70(pSVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c78e24;
				if (2 < (uint)args.Length) {
					args[2] = pSVar4;
					func_0x026009b8(args.m_Items + 2,pSVar4);
					iStack_44 = this.recorders;
					pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_44);
					if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c78e24;
					if (3 < (uint)args.Length) {
						args[3] = pIVar2;
						func_0x026009b8(args.m_Items + 3,pIVar2);
						pSVar4 = "native {0} Hz, burst {1}, mode {2}, recordings {3}{4}";
						ppSVar1 = &"";
						if (this.ourCaptureSilenced != false) {
							ppSVar1 = &", our mic SILENCED";
						}
						pSVar6 = *ppSVar1;
						if ((pSVar6 != null) && (lVar3 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02c78e24;
						if (4 < (uint)args.Length) {
							args[4] = pSVar6;
							func_0x026009b8(args.m_Items + 4,pSVar6);
							pSVar4 = System_String.Format(pSVar4,args);
							return pSVar4;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

// Namespace: Wardraft.Audio
public static class AudioDevice // TypeDefIndex: 1909
{
	// Fields
	public const int ModeUnknown = -1;
	public const int ModeNormal = 0;
	public const int ModeRingtone = 1;
	public const int ModeInCall = 2;
	public const int ModeInCommunication = 3;
	public const int ModeCallScreening = 4;
	public static AudioDevice.Sim Simulated; // 0x0
	public const int CallBuffer = 512;
	private static AndroidJavaObject audioManager; // 0x8
	private static bool failed; // 0x10

	// Methods

	public static string ModeName(int m)
	{
		System_String_o **ppSVar1;

		if ((uint)m < 5) {
			ppSVar1 = *(System_String_o ***)(&UNK_056a0038 + (long)m * 8);
		}
		else {
			ppSVar1 = &"UNKNOWN";
		}
		return *ppSVar1;
	}

	public static bool IsCallMode(int mode)
	{
		return mode - 2U < 3;
	}

	public static int ChooseRate(int nativeRate, int currentRate)
	{
		if (nativeRate - 16000U < 0x13881) {
			currentRate = nativeRate;
		}
		return currentRate;
	}

	public static int ChooseBuffer(int projectBuffer, int burst, int mode, int escalation)
	{
		int iVar1;
		int iVar2;

		iVar2 = projectBuffer;
		if (projectBuffer < 0x41) {
			iVar2 = 0x40;
		}
		iVar1 = escalation;
		if (0 < escalation) {
			do {
				iVar1 = iVar1 + -1;
				iVar2 = iVar2 << 1;
			} while (iVar1 != 0);
		}
		if (mode - 2U < 3) {
			if (1 < escalation) {
				escalation = 2;
			}
			iVar1 = 0x200 << (ulong)(escalation & (escalation >> 0x1f ^ 0xffffffffU) & 0x1f);
			if (iVar2 <= iVar1) {
				iVar2 = iVar1;
			}
		}
		if ((burst - 0x20U < 0xfe1) && (iVar2 != projectBuffer)) {
			iVar1 = 0;
			if (burst != 0) {
				iVar1 = iVar2 / burst;
			}
			if (iVar2 != iVar1 * burst) {
				iVar2 = (iVar1 + 1) * burst;
			}
		}
		if (0x7ff < iVar2) {
			iVar2 = 0x800;
		}
		if (iVar2 < 0x81) {
			iVar2 = 0x80;
		}
		return iVar2;
	}

	private static AndroidJavaObject Am()
	{
		ushort uVar1;
		ushort uVar2;
		UnityEngine_AndroidJavaObject_o *pUVar3;
		UnityEngine_AndroidJavaObject_o *this;
		System_Object_array *args;
		long lVar4;
		UnityEngine_AndroidJavaObject_o *pUVar5;
		VirtualInvokeData *pVVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;
		UnityEngine_AndroidJavaObject_c *pUVar9;
		ulong uVar10;
		int *piVar11;

		pUVar3 = Wardraft_Audio_AudioDevice.audioManager;
		if (pUVar3 == null) {
			if (Wardraft_Audio_AudioDevice.failed == false) {
				pUVar3 =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo);
				UnityEngine_AndroidJavaClass.ctor(pUVar3,"com.unity3d.player.UnityPlayer");
				this =  UnityEngine_AndroidJavaObject.GetStatic<object>(pUVar3,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
				args = func_0x02600adc(object___TypeInfo,1);
				if ("audio" == null) {
					pSVar8 = 0x0;
				}
				else {
					lVar4 = func_0x02600b70("audio",(((args.obj).klass)._1).element_class);
					pSVar8 = "audio";
					if (lVar4 == 0) {
						uVar7 = func_0x02600cac();
						FUN_02600b5c(uVar7,0);
					}
				}
				args[0] = pSVar8;
				func_0x026009b8();
				pUVar5 =  UnityEngine_AndroidJavaObject.Call<object>(this,"getSystemService",args,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				Wardraft_Audio_AudioDevice.audioManager = pUVar5;
				func_0x026009b8();
				pUVar9 = this.klass;
				uVar1._0_1_ = (pUVar9._2).rank;
				uVar1._1_1_ = (pUVar9._2).minimumAlignment;
				uVar10 = (ulong)uVar1;
				if (uVar10 != 0) {
					piVar11 = &((pUVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar6 = &(pUVar9.vtable)._0_Equals + *piVar11;
							goto LAB_02c77d80;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				pVVar6 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02c77d80:
				(*pVVar6.methodPtr)(this,pVVar6.method);
				if (pUVar3 != null) {
					pUVar9 = pUVar3.klass;
					uVar2._0_1_ = (pUVar9._2).rank;
					uVar2._1_1_ = (pUVar9._2).minimumAlignment;
					uVar10 = (ulong)uVar2;
					if (uVar10 != 0) {
						piVar11 = &((pUVar9._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar6 = &(pUVar9.vtable)._0_Equals + *piVar11;
								goto LAB_02c77df0;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pUVar3,System_IDisposable_TypeInfo,0);
		LAB_02c77df0:
					(*pVVar6.methodPtr)(pUVar3,pVVar6.method);
				}
				pUVar3 = Wardraft_Audio_AudioDevice.audioManager;
			}
			else {
				pUVar3 = 0x0;
			}
		}
		return pUVar3;
	}

	private static int Prop(AndroidJavaObject am, string key)
	{
		bool bVar1;
		System_Object_array *args;
		long lVar2;
		System_String_o *s;
		undefined8 uVar3;
		int iStack_24;

		iStack_24 = 0;
		args = func_0x02600adc(object___TypeInfo,1);
		args[0] = key;
		func_0x026009b8(args.m_Items,key);
		if (am != null) {
			s =  UnityEngine_AndroidJavaObject.Call<object>(am,"getProperty",args, Method_UnityEngine_AndroidJavaObject_Call<string>__);
			bVar1 = System_Int32.TryParse(s,&iStack_24);
			if (!bVar1) {
				iStack_24 = 0;
			}
			return iStack_24;
		}
		ThrowNullReferenceException();
	}

	public static AudioDevice.Snapshot Read()
	{
		ushort uVar1;
		ushort uVar2;
		MethodInfo *pMVar3;
		undefined4 uVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		UnityEngine_AndroidJavaObject_o *pUVar10;
		System_Object_array *args;
		Il2CppObject *pIVar11;
		UnityEngine_AndroidJavaObject_o *this;
		VirtualInvokeData *pVVar12;
		undefined8 uVar13;
		MethodInfo *in_x2;
		Wardraft_Audio_AudioDevice_Sim_o *pWVar14;
		long lVar15;
		UnityEngine_AndroidJavaObject_c *pUVar16;
		ulong uVar17;
		int *piVar18;
		int iVar19;
		undefined1 uVar20;
		int aiStack_7c [5];
		undefined4 uStack_68;

		uStack_68 = 0;
		pWVar14 = Wardraft_Audio_AudioDevice.Simulated;
		if (pWVar14 == null) {
			pUVar10 = Wardraft_Audio_AudioDevice.Am(method);
			if (pUVar10 == null) {
				iVar6 = 0;
				iVar7 = 0;
				uVar20 = false;
				bVar5 = false;
				iVar8 = -1;
				iVar9 = 0;
				goto LAB_02c78354;
			}
			iVar6 = Wardraft_Audio_AudioDevice.Prop(pUVar10,"android.media.property.OUTPUT_SAMPLE_RATE",in_x2);
			iVar7 = Wardraft_Audio_AudioDevice.Prop(pUVar10,"android.media.property.OUTPUT_FRAMES_PER_BUFFER",in_x2);
			pMVar3 = Method_System_Array_Empty<object>__;
			lVar15 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
			if (lVar15 == 0) {
				func_0x025e3510(Method_System_Array_Empty<object>__);
				lVar15 = *(long *)(pMVar3 + 0x38);
			}
			lVar15 = *(long *)(lVar15 + 0x10);
			if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
				lVar15 = func_0x025e34b4();
			}
			if (*(int *)(lVar15 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar15 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
			if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
				lVar15 = func_0x025e34b4();
			}
			iVar8 = UnityEngine_AndroidJavaObject.Call<int>(pUVar10,"getMode", **(undefined8 **)(lVar15 + 0xb8), Method_UnityEngine_AndroidJavaObject_Call<int>__);
			pMVar3 = Method_System_Array_Empty<object>__;
			lVar15 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
			if (lVar15 == 0) {
				func_0x025e3510(Method_System_Array_Empty<object>__);
				lVar15 = *(long *)(pMVar3 + 0x38);
			}
			lVar15 = *(long *)(lVar15 + 0x10);
			if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
				lVar15 = func_0x025e34b4();
			}
			if (*(int *)(lVar15 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar15 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
			if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
				lVar15 = func_0x025e34b4();
			}
			pUVar10 =  UnityEngine_AndroidJavaObject.Call<object>(pUVar10,"getActiveRecordingConfigurations", **(undefined8 **)(lVar15 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
			pMVar3 = Method_System_Array_Empty<object>__;
			if (pUVar10 != null) {
				lVar15 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
				if (lVar15 == 0) {
					func_0x025e3510(Method_System_Array_Empty<object>__);
					lVar15 = *(long *)(pMVar3 + 0x38);
				}
				lVar15 = *(long *)(lVar15 + 0x10);
				if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
					lVar15 = func_0x025e34b4();
				}
				if (*(int *)(lVar15 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar15 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
				if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
					lVar15 = func_0x025e34b4();
				}
				iVar9 = UnityEngine_AndroidJavaObject.Call<int>(pUVar10,"size", **(undefined8 **)(lVar15 + 0xb8), Method_UnityEngine_AndroidJavaObject_Call<int>__);
				uVar4 = uStack_68;
				if (iVar9 < 1) {
					uVar20 = false;
				}
				else {
					uVar20 = false;
					iVar19 = 0;
					do {
						args = func_0x02600adc(object___TypeInfo,1);
						aiStack_7c[0] = iVar19;
						pIVar11 = func_0x02600b74(int_TypeInfo,aiStack_7c);
						if (args == null) {
							uStack_68 = uVar4;
							ThrowNullReferenceException();
						}
						if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar15 == 0)) {
							uStack_68 = uVar4;
							uVar13 = func_0x02600cac();
							FUN_02600b5c(uVar13,0);
						}
						if ((int)args.Length == 0) {
							uStack_68 = uVar4;
							ThrowIndexOutOfRangeException();
						}
						args[0] = pIVar11;
						func_0x026009b8(args.m_Items,pIVar11);
						this =  UnityEngine_AndroidJavaObject.Call<object>(pUVar10,"get",args,  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
						pMVar3 = Method_System_Array_Empty<object>__;
						lVar15 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
						if (lVar15 == 0) {
							func_0x025e3510(Method_System_Array_Empty<object>__);
							lVar15 = *(long *)(pMVar3 + 0x38);
						}
						lVar15 = *(long *)(lVar15 + 0x10);
						if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
							lVar15 = func_0x025e34b4();
						}
						if (*(int *)(lVar15 + 0xe0) == 0) {
							func_0x02600b6c();
						}
						lVar15 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
						if ((*(byte *)(lVar15 + 0x135) & 1) == 0) {
							lVar15 = func_0x025e34b4();
						}
						bVar5 = UnityEngine_AndroidJavaObject.Call<bool>(this,"isClientSilenced", **(undefined8 **)(lVar15 + 0xb8), Method_UnityEngine_AndroidJavaObject_Call<bool>__);
						if (bVar5) {
							uVar20 = true;
						}
						pUVar16 = this.klass;
						uVar1._0_1_ = (pUVar16._2).rank;
						uVar1._1_1_ = (pUVar16._2).minimumAlignment;
						uVar17 = (ulong)uVar1;
						if (uVar17 != 0) {
							piVar18 = &((pUVar16._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == System_IDisposable_TypeInfo) {
									pVVar12 = &(pUVar16.vtable)._0_Equals + *piVar18;
									goto LAB_02c786cc;
								}
								uVar17 = uVar17 - 1;
								piVar18 = piVar18 + 4;
							} while (uVar17 != 0);
						}
						pVVar12 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02c786cc:
						(*pVVar12.methodPtr)(this,pVVar12.method);
						iVar19 = iVar19 + 1;
					} while (iVar19 != iVar9);
				}
				pUVar16 = pUVar10.klass;
				uVar2._0_1_ = (pUVar16._2).rank;
				uVar2._1_1_ = (pUVar16._2).minimumAlignment;
				uVar17 = (ulong)uVar2;
				if (uVar17 != 0) {
					piVar18 = &((pUVar16._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar12 = &(pUVar16.vtable)._0_Equals + *piVar18;
							uStack_68 = uVar4;
							goto LAB_02c7888c;
						}
						uVar17 = uVar17 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar17 != 0);
				}
				uStack_68 = uVar4;
				pVVar12 = (VirtualInvokeData *)func_0x025e35b8(pUVar10,System_IDisposable_TypeInfo,0);
		LAB_02c7888c:
				(*pVVar12.methodPtr)(pUVar10,pVVar12.method);
				bVar5 = true;
				goto LAB_02c78354;
			}
			iVar9 = 0;
			uVar20 = 0;
		}
		else {
			iVar6 = pWVar14.rate;
			iVar7 = pWVar14.burst;
			iVar8 = pWVar14.mode;
			iVar9 = pWVar14.otherRecorders;
			uVar20 = pWVar14.silenced;
		}
		bVar5 = true;
		LAB_02c78354:
		__return_storage_ptr__.nativeRate = iVar6;
		__return_storage_ptr__.burst = iVar7;
		__return_storage_ptr__.mode = iVar8;
		__return_storage_ptr__.recorders = iVar9;
		__return_storage_ptr__.ourCaptureSilenced = (bool)uVar20;
		__return_storage_ptr__.valid = bVar5;
		*(undefined2 *)&__return_storage_ptr__.field_0x12 = 0;
		return;
	}
}

