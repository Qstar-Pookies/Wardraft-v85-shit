// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Rendering
public static class DisplayRate // TypeDefIndex: 194
{
	// Fields
	public const float ReferenceHz = 72;
	private static float cached; // 0x0
	private static int cachedFrame; // 0x4
	public static bool ScaleWindows; // 0x8

	// Properties
	public static float Hz { get; }

	// Methods

	public static float get_Hz()
	{
		int iVar1;
		int iVar2;
		float fVar3;
		float fVar4;

		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Rendering_DisplayRate.cachedFrame;
		iVar1 = UnityEngine_Time.get_frameCount();
		if (iVar2 == iVar1) {
			if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return Wardraft_Rendering_DisplayRate.cached;
		}
		iVar2 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_DisplayRate_TypeInfo);
		}
		Wardraft_Rendering_DisplayRate.cachedFrame = iVar2;
		fVar3 = UnityEngine_XR_XRDevice.get_refreshRate();
		fVar4 = 30.0;
		if (30.0 <= fVar3) {
		LAB_02a98ab4:
			if (fVar3 < 30.0) goto LAB_02a98ad4;
		}
		else {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_targetFrameRate();
			if (0 < iVar2) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = UnityEngine_Application.get_targetFrameRate();
				fVar3 = (float)iVar2;
				goto LAB_02a98ab4;
			}
			fVar3 = 72.0;
		}
		fVar4 = fVar3;
		if (144.0 < fVar4) {
			fVar4 = 144.0;
		}
		LAB_02a98ad4:
		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Rendering_DisplayRate.cached = fVar4;
		return fVar4;
	}

	public static int ScaledFrames(int framesAtReference)
	{
		Wardraft_Rendering_DisplayRate_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		float fVar1;
		double dVar2;
		double dVar3;
		double dStack_38;

		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_DisplayRate_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (Wardraft_Rendering_DisplayRate.ScaleWindows == false) goto LAB_02a98c40;
		method_00 = Wardraft_Rendering_DisplayRate_TypeInfo;
		if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Rendering_DisplayRate_TypeInfo,method);
		}
		fVar1 = Wardraft_Rendering_DisplayRate.get_Hz(method_00);
		fVar1 = (fVar1 * (float)framesAtReference) / 72.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)fVar1;
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_38);
		if (0.0 <= fVar1) {
			if (dVar2 == 0.5) {
				dVar2 = 1.0;
				goto LAB_02a98c00;
			}
			dStack_38 = (double)(long)(dVar3 + 0.5);
		}
		else if (dVar2 == -0.5) {
			dVar2 = -1.0;
		LAB_02a98c00:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar2;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar3 + -0.5);
		}
		framesAtReference = -0x80000000;
		if (dStack_38 != INFINITY) {
			framesAtReference = (int)dStack_38;
		}
		LAB_02a98c40:
		if (framesAtReference < 2) {
			framesAtReference = 1;
		}
		return framesAtReference;
	}

	private static void .cctor()
	{
		Wardraft_Rendering_DisplayRate_StaticFields *pWVar1;

		pWVar1 = Wardraft_Rendering_DisplayRate_TypeInfo.static_fields;
		pWVar1.cached = 72.0;
		pWVar1.cachedFrame = -1;
		pWVar1.ScaleWindows = true;
		return;
	}
}

