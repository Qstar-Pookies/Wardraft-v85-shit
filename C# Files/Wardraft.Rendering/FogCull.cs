// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Rendering
public static class FogCull // TypeDefIndex: 196
{
	// Fields
	public const float Visibility = 0.02;
	public const float Margin = 4;
	private static int legacy; // 0x0

	// Properties
	public static bool Legacy { get; }

	// Methods

	public static float Distance()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Rendering_FogCull_c *method_00;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		method_00 = Wardraft_Rendering_FogCull_TypeInfo;
		if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Rendering_FogCull.get_Legacy(method_00);
		fVar6 = 0.0;
		if (!bVar1) {
			bVar1 = UnityEngine_RenderSettings.get_fog();
			iVar2 = UnityEngine_RenderSettings.get_fogMode();
			fVar3 = UnityEngine_RenderSettings.get_fogDensity();
			fVar4 = UnityEngine_RenderSettings.get_fogStartDistance();
			fVar5 = UnityEngine_RenderSettings.get_fogEndDistance();
			if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = 0.0;
			if (bVar1) {
				if (iVar2 == 2) {
					fVar6 = 3.912023;
				}
				else {
					if (iVar2 == 1) {
						return fVar4 + (fVar5 - fVar4) * 0.98;
					}
					fVar6 = 1.9778835;
				}
				fVar6 = fVar6 / fVar3;
			}
		}
		return fVar6;
	}

	public static bool get_Legacy()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_AndroidJavaObject_o *this;
		UnityEngine_AndroidJavaObject_o *__this_00;
		UnityEngine_AndroidJavaObject_o *__this_01;
		System_Object_array *args;
		System_String_o *pSVar6;
		VirtualInvokeData *pVVar7;
		undefined8 uVar8;
		System_String_o *pSVar9;
		Wardraft_Rendering_FogCull_StaticFields *pWVar10;
		long lVar11;
		UnityEngine_AndroidJavaObject_c *pUVar12;
		ulong uVar13;
		int *piVar14;

		if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Rendering_FogCull_TypeInfo.static_fields;
		if (pWVar10.legacy < 0) {
			if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar10 = Wardraft_Rendering_FogCull_TypeInfo.static_fields;
			}
			pWVar10.legacy = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Debug.get_isDebugBuild();
			if (bVar5) {
				this =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo);
				UnityEngine_AndroidJavaClass.ctor(this,"com.unity3d.player.UnityPlayer");
				__this_00 =  UnityEngine_AndroidJavaObject.GetStatic<object>(this,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
				pMVar4 = Method_System_Array_Empty<object>__;
				lVar11 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
				if (lVar11 == 0) {
					func_0x025e3510(Method_System_Array_Empty<object>__);
					lVar11 = *(long *)(pMVar4 + 0x38);
				}
				lVar11 = *(long *)(lVar11 + 0x10);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				if (*(int *)(lVar11 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar11 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				__this_01 =  UnityEngine_AndroidJavaObject.Call<object>(__this_00,"getIntent", **(undefined8 **)(lVar11 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				args = func_0x02600adc(object___TypeInfo,1);
				if ("wd_popin" == null) {
					pSVar9 = 0x0;
				}
				else {
					lVar11 = func_0x02600b70("wd_popin",(((args.obj).klass)._1).element_class);
					pSVar9 = "wd_popin";
					if (lVar11 == 0) {
						uVar8 = func_0x02600cac();
						FUN_02600b5c(uVar8,0);
					}
				}
				args[0] = pSVar9;
				func_0x026009b8();
				pSVar6 =  UnityEngine_AndroidJavaObject.Call<object>(__this_01,"getStringExtra",args, Method_UnityEngine_AndroidJavaObject_Call<string>__);
				pSVar9 = "";
				if (pSVar6 != null) {
					pSVar9 = pSVar6;
				}
				bVar5 = System_String.op_Equality(pSVar9,"old");
				if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Rendering_FogCull.legacy = (uint)bVar5;
				pUVar12 = __this_01.klass;
				uVar1._0_1_ = (pUVar12._2).rank;
				uVar1._1_1_ = (pUVar12._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar14 = &((pUVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar7 = &(pUVar12.vtable)._0_Equals + *piVar14;
							goto LAB_02a9c100;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar7 = (VirtualInvokeData *)func_0x025e35b8(__this_01,System_IDisposable_TypeInfo,0);
		LAB_02a9c100:
				(*pVVar7.methodPtr)(__this_01,pVVar7.method);
				if (__this_00 != null) {
					pUVar12 = __this_00.klass;
					uVar2._0_1_ = (pUVar12._2).rank;
					uVar2._1_1_ = (pUVar12._2).minimumAlignment;
					uVar13 = (ulong)uVar2;
					if (uVar13 != 0) {
						piVar14 = &((pUVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar7 = &(pUVar12.vtable)._0_Equals + *piVar14;
								goto LAB_02a9c188;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					pVVar7 = (VirtualInvokeData *)func_0x025e35b8(__this_00,System_IDisposable_TypeInfo,0);
		LAB_02a9c188:
					(*pVVar7.methodPtr)(__this_00,pVVar7.method);
				}
				if (this != null) {
					pUVar12 = this.klass;
					uVar3._0_1_ = (pUVar12._2).rank;
					uVar3._1_1_ = (pUVar12._2).minimumAlignment;
					uVar13 = (ulong)uVar3;
					if (uVar13 != 0) {
						piVar14 = &((pUVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar7 = &(pUVar12.vtable)._0_Equals + *piVar14;
								goto LAB_02a9c210;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					pVVar7 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02a9c210:
					(*pVVar7.methodPtr)(this,pVVar7.method);
				}
			}
			if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Rendering_FogCull.legacy == 1) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[FogCull] LEGACY cull distances (wd_popin old)");
			}
		}
		if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Rendering_FogCull.legacy == 1;
	}

	public static float Distance(bool fog, FogMode mode, float density, float start, float end, float visibility)
	{
		float fVar1;

		fVar1 = 0.0;
		if (fog) {
			fVar1 = (float)func_0x05699c40(1.0 / visibility);
			if (mode != 2) {
				if (mode == 1) {
					return (end - start) * (1.0 - visibility) + start;
				}
				fVar1 = SQRT(fVar1);
			}
			fVar1 = fVar1 / density;
		}
		return fVar1;
	}

	public static float VisibilityAt(float d)
	{
		bool bVar1;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		bVar1 = UnityEngine_RenderSettings.get_fog();
		if (!bVar1) {
			return 1.0;
		}
		fVar3 = UnityEngine_RenderSettings.get_fogDensity();
		iVar2 = UnityEngine_RenderSettings.get_fogMode();
		if (iVar2 == 2) {
			fVar3 = fVar3 * -d;
		}
		else {
			if (iVar2 == 1) {
				fVar4 = UnityEngine_RenderSettings.get_fogEndDistance();
				fVar5 = UnityEngine_RenderSettings.get_fogEndDistance();
				fVar6 = UnityEngine_RenderSettings.get_fogStartDistance();
				fVar3 = fVar5 - fVar6;
				if (fVar5 - fVar6 <= 0.0001) {
					fVar3 = 0.0001;
				}
				fVar3 = (fVar4 - d) / fVar3;
				if (fVar3 < 0.0) {
					return 0.0;
				}
				return fVar3;
			}
			fVar3 = fVar3 * d * -(fVar3 * d);
		}
		fVar3 = (float)expf(fVar3);
		return fVar3;
	}

	private static void .cctor()
	{
		Wardraft_Rendering_FogCull.legacy = -1;
		return;
	}
}

