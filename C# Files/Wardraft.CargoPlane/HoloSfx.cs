// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HoloSfx.<>c // TypeDefIndex: 270
{
	// Fields
	public static readonly HoloSfx.<>c <>9; // 0x0
	public static Func<float, Random, float> <>9__7_0; // 0x8
	public static Func<float, Random, float> <>9__11_0; // 0x10
	public static Func<float, Random, float> <>9__13_0; // 0x18
	public static Func<float, Random, float> <>9__15_0; // 0x20
	public static Func<float, Random, float> <>9__17_0; // 0x28
	public static Func<float, Random, float> <>9__19_0; // 0x30

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_HoloSfx___c_o *this;
		Wardraft_CargoPlane_HoloSfx___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_CargoPlane_HoloSfx_<>c.__9 = this;
		pWVar4 = Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal float <get_Reward>b__7_0(float t, Random n)
	{
		System_Array_o *array;
		ulong uVar1;
		float fVar2;
		float fVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar7 = 0.0;
		fVar5 = t / 0.05;
		if (fVar5 < 0.0) {
			fVar5 = 0.0;
		}
		array = func_0x02600adc(float___TypeInfo,3);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_6579AD397B9E9D978B679FD01A465F887BE4B855E370D3A4673577A3908939D2);
		uVar1 = 0;
		do {
			fVar2 = (float)(int)uVar1 * 0.085 + 0.05;
			if (fVar2 <= t) {
				if (array == null) goto LAB_02cb0d5c;
				fVar6 = *(float *)(array + uVar1 * 4 + 0x20);
				fVar2 = t - fVar2;
				fVar3 = (float)func_0x05699af0(fVar2 * fVar6 * 6.2831855);
				fVar6 = (float)func_0x05699af0(fVar2 * fVar6 * 12.566371);
				fVar2 = (float)func_0x05699b80(-fVar2 / *(float *)(&UNK_011579c0 /* constant table: float[] {0.09, 0.22, 80, 3.6} or int[] {1035489772, 1046562734, 1117782016, 1080452710} */ + (ulong)(uVar1 == 2) * 4));
				fVar7 = fVar7 + fVar2 * (fVar3 + fVar6 * 0.3) * 0.22;
			}
			uVar1 = uVar1 + 1;
		} while (uVar1 != 3);
		fVar2 = 0.0;
		if (0.22 < t) {
			if (n == null) {
		LAB_02cb0d5c:
				ThrowNullReferenceException();
			}
			dVar4 = (double)(*(n.klass.vtable)._8_NextDouble.methodPtr) (n,(n.klass.vtable)._8_NextDouble.method);
			fVar2 = 0.0;
			if (dVar4 < 0.012) {
				dVar4 = (double)(*(n.klass.vtable)._8_NextDouble.methodPtr) (n,(n.klass.vtable)._8_NextDouble.method);
				fVar2 = (float)func_0x05699b80((t + -0.22) / -0.2);
				fVar2 = fVar2 * (float)(dVar4 + dVar4 + -1.0) * 0.12;
			}
		}
		if (fVar5 <= 0.0) {
			fVar5 = 0.0;
		}
		fVar5 = (float)func_0x05699af0((fVar5 * -130.0 + 220.0) * 6.2831855 * t);
		fVar3 = (float)func_0x05699b80(t / -0.025);
		return fVar3 * fVar5 * 0.55 + fVar7 + fVar2;
	}

	internal float <get_Tick>b__11_0(float t, Random n)
	{
		float fVar1;
		float fVar2;

		fVar1 = (float)func_0x05699af0(t * 15079.6455);
		fVar2 = (float)func_0x05699b80(t / -0.012);
		return fVar1 * fVar2 * 0.5;
	}

	internal float <get_Confirm>b__13_0(float t, Random n)
	{
		float fVar1;
		float fVar2;

		fVar2 = t;
		if (t >= 0.07) {
			fVar2 = t + -0.07;
		}
		fVar1 = (float)func_0x05699af0(*(float *)(&UNK_01157ea8 /* constant table: float[] {11058.41, 8293.805, 0} or int[] {1177340320, 1174509368, 2048, 0} */ + (ulong)(t < 0.07) * 4) * t);
		fVar2 = (float)func_0x05699b80(fVar2 / -0.035);
		return fVar1 * fVar2 * 0.42;
	}

	internal float <get_Deny>b__15_0(float t, Random n)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar2 = (float)func_0x05699af0(t * 1130.9734);
		fVar3 = (0.18 - t) / 0.05;
		fVar4 = t / 0.005;
		bVar1 = fVar3 < 0.0;
		if (1.0 < fVar3) {
			fVar3 = 1.0;
		}
		if (bVar1) {
			fVar3 = 0.0;
		}
		if (fVar4 < 0.0) {
			fVar4 = 0.0;
		}
		return fVar4 * *(float *)(&UNK_01156ed0 /* constant table: float[] {-0.18, 0.18, -62, 6} or int[] {-1103605268, 1043878380, -1032323072, 1086324736} */ + (ulong)(0.0 <= fVar2) * 4) * fVar3;
	}

	internal float <get_PowerUp>b__17_0(float t, Random n)
	{
		double dVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		if (n != null) {
			fVar6 = t / 0.32;
			dVar1 = (double)(*(n.klass.vtable)._8_NextDouble.methodPtr) (n,(n.klass.vtable)._8_NextDouble.method);
			fVar7 = 0.0;
			if (dVar1 < 0.02) {
				dVar1 = (double)(*(n.klass.vtable)._8_NextDouble.methodPtr) (n,(n.klass.vtable)._8_NextDouble.method);
				fVar7 = (float)(dVar1 + dVar1 + -1.0) * 0.4;
			}
			fVar5 = fVar6;
			if (1.0 < fVar6) {
				fVar5 = 1.0;
			}
			fVar5 = (fVar5 * 1120.0 + 380.0) * 6.2831855;
			if (fVar6 < 0.0) {
				fVar5 = 2387.6106;
			}
			fVar5 = (float)func_0x05699af0(fVar5 * t);
			fVar2 = t / 0.03;
			fVar4 = (0.32 - t) / 0.1;
			fVar6 = fVar2;
			if (1.0 < fVar2) {
				fVar6 = 1.0;
			}
			fVar3 = fVar4;
			if (1.0 < fVar4) {
				fVar3 = 1.0;
			}
			if (fVar2 < 0.0) {
				fVar6 = 0.0;
			}
			if (fVar4 < 0.0) {
				fVar3 = 0.0;
			}
			return fVar3 * fVar6 * (fVar5 * 0.28 + fVar7);
		}
		ThrowNullReferenceException();
	}

	internal float <get_PowerDown>b__19_0(float t, Random n)
	{
		double dVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		if (n != null) {
			fVar6 = t / 0.3;
			dVar1 = (double)(*(n.klass.vtable)._8_NextDouble.methodPtr) (n,(n.klass.vtable)._8_NextDouble.method);
			fVar7 = 0.0;
			if (dVar1 < 0.025) {
				dVar1 = (double)(*(n.klass.vtable)._8_NextDouble.methodPtr) (n,(n.klass.vtable)._8_NextDouble.method);
				fVar7 = (float)(dVar1 + dVar1 + -1.0) * 0.4;
			}
			fVar5 = fVar6;
			if (1.0 < fVar6) {
				fVar5 = 1.0;
			}
			fVar5 = (fVar5 * -1140.0 + 1400.0) * 6.2831855;
			if (fVar6 < 0.0) {
				fVar5 = 8796.46;
			}
			fVar5 = (float)func_0x05699af0(fVar5 * t);
			fVar2 = t / 0.01;
			fVar4 = (0.3 - t) / 0.12;
			fVar6 = fVar2;
			if (1.0 < fVar2) {
				fVar6 = 1.0;
			}
			fVar3 = fVar4;
			if (1.0 < fVar4) {
				fVar3 = 1.0;
			}
			if (fVar2 < 0.0) {
				fVar6 = 0.0;
			}
			if (fVar4 < 0.0) {
				fVar3 = 0.0;
			}
			return fVar3 * fVar6 * (fVar5 * 0.26 + fVar7);
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.CargoPlane
public static class HoloSfx // TypeDefIndex: 271
{
	// Fields
	private static AudioClip tick; // 0x0
	private static AudioClip confirm; // 0x8
	private static AudioClip deny; // 0x10
	private static AudioClip up; // 0x18
	private static AudioClip down; // 0x20
	private static AudioClip reward; // 0x28
	private const int Rate = 44100;

	// Properties
	public static AudioClip Reward { get; }
	public static AudioClip Tick { get; }
	public static AudioClip Confirm { get; }
	public static AudioClip Deny { get; }
	public static AudioClip PowerUp { get; }
	public static AudioClip PowerDown { get; }

	// Methods

	public static AudioClip get_Reward()
	{
		System_String_o *name;
		bool bVar1;
		System_Func_float__Random__float__o **ppSVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_AudioClip_o **ppUVar3;
		UnityEngine_AudioClip_o *pUVar4;
		System_Func_float__Random__float__o *f;
		Wardraft_CargoPlane_HoloSfx___c_o *object;

		bVar1 = Wardraft_CargoPlane_HoloSfx.Ok(Wardraft_CargoPlane_HoloSfx.reward,in_x1);
		if (bVar1) {
			pUVar4 = Wardraft_CargoPlane_HoloSfx.reward;
		}
		else {
			if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			name = "HoloReward";
			f = Wardraft_CargoPlane_HoloSfx_<>c.__9__7_0;
			if (f == null) {
				if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_HoloSfx_<>c.__9;
				f =  func_0x02600c80(System_Func<float,_Random,_float>_TypeInfo);
				in_x2 = Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Reward>b__7_0__;
				System_Func<float,_object,_float>.ctor(f,object, (longlong)Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Reward>b__7_0__, 0x0);
				ppSVar2 = &Wardraft_CargoPlane_HoloSfx_<>c.__9__7_0;
				*ppSVar2 = f;
				func_0x026009b8(ppSVar2,f);
			}
			pUVar4 = Wardraft_CargoPlane_HoloSfx.Make(name,0.62,f,in_x2);
			ppUVar3 = &Wardraft_CargoPlane_HoloSfx.reward;
			*ppUVar3 = pUVar4;
			func_0x026009b8(ppUVar3,pUVar4);
		}
		return pUVar4;
	}

	private static bool Ok(AudioClip c)
	{
		bool bVar1;
		System_String_o *name;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar1) {
			bVar1 = Wardraft_Audio_RuntimeClip.Alive(c);
			if (bVar1) {
				return true;
			}
			name = UnityEngine_Object.get_name(c);
			Wardraft_Audio_RuntimeClip.NoteRebuild(name);
		}
		return false;
	}

	public static AudioClip get_Tick()
	{
		System_String_o *name;
		bool bVar1;
		System_Func_float__Random__float__o **ppSVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_AudioClip_o *pUVar3;
		System_Func_float__Random__float__o *f;
		Wardraft_CargoPlane_HoloSfx___c_o *object;

		bVar1 = Wardraft_CargoPlane_HoloSfx.Ok(Wardraft_CargoPlane_HoloSfx.tick,in_x1);
		if (bVar1) {
			pUVar3 = Wardraft_CargoPlane_HoloSfx.tick;
		}
		else {
			if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			name = "HoloTick";
			f = Wardraft_CargoPlane_HoloSfx_<>c.__9__11_0;
			if (f == null) {
				if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_HoloSfx_<>c.__9;
				f =  func_0x02600c80(System_Func<float,_Random,_float>_TypeInfo);
				in_x2 = Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Tick>b__11_0__;
				System_Func<float,_object,_float>.ctor(f,object, (longlong)Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Tick>b__11_0__, 0x0);
				ppSVar2 = &Wardraft_CargoPlane_HoloSfx_<>c.__9__11_0;
				*ppSVar2 = f;
				func_0x026009b8(ppSVar2,f);
			}
			pUVar3 = Wardraft_CargoPlane_HoloSfx.Make(name,0.05,f,in_x2);
			Wardraft_CargoPlane_HoloSfx.tick = pUVar3;
			func_0x026009b8(Wardraft_CargoPlane_HoloSfx_TypeInfo.static_fields,pUVar3);
		}
		return pUVar3;
	}

	public static AudioClip get_Confirm()
	{
		System_String_o *name;
		bool bVar1;
		System_Func_float__Random__float__o **ppSVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_AudioClip_o **ppUVar3;
		UnityEngine_AudioClip_o *pUVar4;
		System_Func_float__Random__float__o *f;
		Wardraft_CargoPlane_HoloSfx___c_o *object;

		bVar1 = Wardraft_CargoPlane_HoloSfx.Ok(Wardraft_CargoPlane_HoloSfx.confirm,in_x1);
		if (bVar1) {
			pUVar4 = Wardraft_CargoPlane_HoloSfx.confirm;
		}
		else {
			if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			name = "HoloConfirm";
			f = Wardraft_CargoPlane_HoloSfx_<>c.__9__13_0;
			if (f == null) {
				if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_HoloSfx_<>c.__9;
				f =  func_0x02600c80(System_Func<float,_Random,_float>_TypeInfo);
				in_x2 = Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Confirm>b__13_0__;
				System_Func<float,_object,_float>.ctor(f,object, (longlong)Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Confirm>b__13_0__, 0x0);
				ppSVar2 = &Wardraft_CargoPlane_HoloSfx_<>c.__9__13_0;
				*ppSVar2 = f;
				func_0x026009b8(ppSVar2,f);
			}
			pUVar4 = Wardraft_CargoPlane_HoloSfx.Make(name,0.16,f,in_x2);
			ppUVar3 = &Wardraft_CargoPlane_HoloSfx.confirm;
			*ppUVar3 = pUVar4;
			func_0x026009b8(ppUVar3,pUVar4);
		}
		return pUVar4;
	}

	public static AudioClip get_Deny()
	{
		System_String_o *name;
		bool bVar1;
		System_Func_float__Random__float__o **ppSVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_AudioClip_o **ppUVar3;
		UnityEngine_AudioClip_o *pUVar4;
		System_Func_float__Random__float__o *f;
		Wardraft_CargoPlane_HoloSfx___c_o *object;

		bVar1 = Wardraft_CargoPlane_HoloSfx.Ok(Wardraft_CargoPlane_HoloSfx.deny,in_x1);
		if (bVar1) {
			pUVar4 = Wardraft_CargoPlane_HoloSfx.deny;
		}
		else {
			if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			name = "HoloDeny";
			f = Wardraft_CargoPlane_HoloSfx_<>c.__9__15_0;
			if (f == null) {
				if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_HoloSfx_<>c.__9;
				f =  func_0x02600c80(System_Func<float,_Random,_float>_TypeInfo);
				in_x2 = Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Deny>b__15_0__;
				System_Func<float,_object,_float>.ctor(f,object, (longlong)Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_Deny>b__15_0__, 0x0);
				ppSVar2 = &Wardraft_CargoPlane_HoloSfx_<>c.__9__15_0;
				*ppSVar2 = f;
				func_0x026009b8(ppSVar2,f);
			}
			pUVar4 = Wardraft_CargoPlane_HoloSfx.Make(name,0.18,f,in_x2);
			ppUVar3 = &Wardraft_CargoPlane_HoloSfx.deny;
			*ppUVar3 = pUVar4;
			func_0x026009b8(ppUVar3,pUVar4);
		}
		return pUVar4;
	}

	public static AudioClip get_PowerUp()
	{
		System_String_o *name;
		bool bVar1;
		System_Func_float__Random__float__o **ppSVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_AudioClip_o **ppUVar3;
		UnityEngine_AudioClip_o *pUVar4;
		System_Func_float__Random__float__o *f;
		Wardraft_CargoPlane_HoloSfx___c_o *object;

		bVar1 = Wardraft_CargoPlane_HoloSfx.Ok(Wardraft_CargoPlane_HoloSfx.up,in_x1);
		if (bVar1) {
			pUVar4 = Wardraft_CargoPlane_HoloSfx.up;
		}
		else {
			if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			name = "HoloUp";
			f = Wardraft_CargoPlane_HoloSfx_<>c.__9__17_0;
			if (f == null) {
				if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_HoloSfx_<>c.__9;
				f =  func_0x02600c80(System_Func<float,_Random,_float>_TypeInfo);
				in_x2 = Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_PowerUp>b__17_0__;
				System_Func<float,_object,_float>.ctor(f,object, (longlong)Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_PowerUp>b__17_0__, 0x0);
				ppSVar2 = &Wardraft_CargoPlane_HoloSfx_<>c.__9__17_0;
				*ppSVar2 = f;
				func_0x026009b8(ppSVar2,f);
			}
			pUVar4 = Wardraft_CargoPlane_HoloSfx.Make(name,0.32,f,in_x2);
			ppUVar3 = &Wardraft_CargoPlane_HoloSfx.up;
			*ppUVar3 = pUVar4;
			func_0x026009b8(ppUVar3,pUVar4);
		}
		return pUVar4;
	}

	public static AudioClip get_PowerDown()
	{
		System_String_o *name;
		bool bVar1;
		System_Func_float__Random__float__o **ppSVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_AudioClip_o **ppUVar3;
		UnityEngine_AudioClip_o *pUVar4;
		System_Func_float__Random__float__o *f;
		Wardraft_CargoPlane_HoloSfx___c_o *object;

		bVar1 = Wardraft_CargoPlane_HoloSfx.Ok(Wardraft_CargoPlane_HoloSfx.down,in_x1);
		if (bVar1) {
			pUVar4 = Wardraft_CargoPlane_HoloSfx.down;
		}
		else {
			if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			name = "HoloDown";
			f = Wardraft_CargoPlane_HoloSfx_<>c.__9__19_0;
			if (f == null) {
				if ((Wardraft_CargoPlane_HoloSfx_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_CargoPlane_HoloSfx_<>c.__9;
				f =  func_0x02600c80(System_Func<float,_Random,_float>_TypeInfo);
				in_x2 = Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_PowerDown>b__19_0__;
				System_Func<float,_object,_float>.ctor(f,object, (longlong)Method_Wardraft_CargoPlane_HoloSfx_<>c_<get_PowerDown>b__19_0__, 0x0);
				ppSVar2 = &Wardraft_CargoPlane_HoloSfx_<>c.__9__19_0;
				*ppSVar2 = f;
				func_0x026009b8(ppSVar2,f);
			}
			pUVar4 = Wardraft_CargoPlane_HoloSfx.Make(name,0.3,f,in_x2);
			ppUVar3 = &Wardraft_CargoPlane_HoloSfx.down;
			*ppUVar3 = pUVar4;
			func_0x026009b8(ppUVar3,pUVar4);
		}
		return pUVar4;
	}

	private static AudioClip Make(string name, float seconds, Func<float, Random, float> f)
	{
		uint lengthSamples;
		int Seed;
		System_Single_array *data;
		System_Random_o *this;
		UnityEngine_AudioClip_o *__this_00;
		ulong uVar1;
		float fVar2;
		float fVar3;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lengthSamples = 0x80000000;
		if ((float)(int)(seconds * 44100.0) != INFINITY) {
			lengthSamples = (int)(seconds * 44100.0);
		}
		data = func_0x02600adc(float___TypeInfo,lengthSamples);
		if (name != null) {
			Seed = (*(name.klass.vtable)._2_GetHashCode.methodPtr) (name,(name.klass.vtable)._2_GetHashCode.method);
			this = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(this,Seed);
			if (0 < (int)lengthSamples) {
				if (f == null) goto LAB_02cb0648;
				uVar1 = 0;
				do {
					fVar2 = (float)(*(code *)f.invoke_impl) ((float)(int)uVar1 / 44100.0,f.method_code,this,f.method);
					fVar3 = fVar2;
					if (1.0 < fVar2) {
						fVar3 = 1.0;
					}
					if (fVar2 < -1.0) {
						fVar3 = -1.0;
					}
					if (data == null) goto LAB_02cb0648;
					data[uVar1] = fVar3;
					uVar1 = uVar1 + 1;
				} while (lengthSamples != uVar1);
			}
			__this_00 = UnityEngine_AudioClip.Create(name,lengthSamples,1,0xac44,false);
			if (__this_00 != null) {
				UnityEngine_AudioClip.SetData(__this_00,data,0);
				return __this_00;
			}
		}
		LAB_02cb0648:
		ThrowNullReferenceException();
	}
}

