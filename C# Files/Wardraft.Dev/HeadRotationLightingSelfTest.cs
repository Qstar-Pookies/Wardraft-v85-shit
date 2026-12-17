// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HeadRotationLightingSelfTest.<>c // TypeDefIndex: 1075
{
	// Fields
	public static readonly HeadRotationLightingSelfTest.<>c <>9; // 0x0
	public static Func<float, bool> <>9__20_0; // 0x8
	public static Func<MapRoom, bool> <>9__25_0; // 0x10
	public static Func<MapRoom, bool> <>9__25_1; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HeadRotationLightingSelfTest___c_o *this;
		Wardraft_Dev_HeadRotationLightingSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HeadRotationLightingSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__20_0(float x)
	{
		return 3.0 < x;
	}

	internal bool <Spots>b__25_0(MapRoom r)
	{
		bool bVar1;

		if (r != null) {
			if (r.type == 0xf) {
				bVar1 = r.floor == 0;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <Spots>b__25_1(MapRoom r)
	{
		if (r != null) {
			return r.type == 2 || r.type == 8;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HeadRotationLightingSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1076
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HeadRotationLightingSelfTest <>4__this; // 0x20
	private List<Renderer> <hidden>5__2; // 0x28
	private Camera <main>5__3; // 0x30
	private GameObject <camGo>5__4; // 0x38
	private Camera <cam>5__5; // 0x40
	private RenderTexture <rt>5__6; // 0x48
	private Texture2D <tex>5__7; // 0x50
	private List.Enumerator<ValueTuple<string, Vector3, float, float>> <>7__wrap7; // 0x58
	private string <name>5__9; // 0x88
	private Vector3 <pos>5__10; // 0x90
	private float <yaw>5__11; // 0x9C
	private float <pitch>5__12; // 0xA0

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		int index;
		UnityEngine_Quaternion_o value;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Text_StringBuilder_o *pSVar5;
		Wardraft_Maps_MapDefinition_o *x;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		System_Object_array *pSVar7;
		Il2CppObject *pIVar8;
		long lVar9;
		System_String_o *pSVar10;
		System_Collections_Generic_List_Renderer__o *pSVar11;
		System_Object_array *pSVar12;
		UnityEngine_Camera_o *pUVar13;
		UnityEngine_GameObject_o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		UnityEngine_Color32_array *pUVar14;
		System_Collections_Generic_List_float__o *__this_03;
		Wardraft_Dev_HeadRotationLightingSelfTest_c *method_00;
		System_Collections_Generic_List_ValueTuple_int__Vector3___o *__this_04;
		UnityEngine_Vector3_array *img;
		UnityEngine_RenderTexture_o *pUVar15;
		UnityEngine_Texture2D_o *__this_05;
		System_Collections_Generic_List_ValueTuple_string__Vector3__float__float___o *__this_06;
		System_Func_float__bool__o **ppSVar16;
		undefined8 uVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar18;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x3;
		uint uVar19;
		UnityEngine_Renderer_array *pUVar20;
		long lVar21;
		System_Single_array *pSVar22;
		Wardraft_Dev_HeadRotationLightingSelfTest_o *__this_07;
		ulong uVar23;
		float *pfVar24;
		void **ppvVar25;
		byte *pbVar26;
		ulong uVar27;
		uint uVar28;
		Wardraft_Dev_HeadRotationLightingSelfTest___c_o *object;
		System_String_o *pSVar29;
		System_Func_float__bool__o *__this_08;
		System_Text_StringBuilder_o **ppSVar30;
		UnityEngine_Camera_o *pUVar31;
		UnityEngine_Renderer_o *__this_09;
		int iVar32;
		uint uVar33;
		float fVar34;
		undefined4 uVar35;
		float fVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Vector3_o euler_01;
		UnityEngine_Vector3_o euler_02;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Quaternion_o UVar44;
		UnityEngine_Color_o UVar45;
		System_ValueTuple_int__Vector3__o SVar46;
		System_ValueTuple_int__Vector3__o SVar47;
		undefined1 auStack_1e8 [8];
		Il2CppObject *pIStack_1e0;
		System_String_o *pSStack_1d8;
		undefined1 auStack_1d0 [8];
		Il2CppObject *pIStack_1c8;
		System_String_o *pSStack_1c0;
		undefined1 auStack_1b8 [8];
		Il2CppObject *pIStack_1b0;
		System_String_o *pSStack_1a8;
		undefined1 auStack_1a0 [8];
		Il2CppObject *pIStack_198;
		System_String_o *pSStack_190;
		undefined1 auStack_188 [8];
		Il2CppObject *pIStack_180;
		System_String_o *pSStack_178;
		undefined1 auStack_170 [16];
		System_String_o *pSStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined1 auStack_140 [4];
		float fStack_13c;
		Il2CppObject *pIStack_138;
		System_String_o *pSStack_130;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		Wardraft_Dev_HeadRotationLightingSelfTest__Test_d__20_o **ppWStack_108;
		undefined1 auStack_100 [8];
		undefined8 uStack_f8;
		System_String_o *pSStack_f0;
		undefined1 auStack_e0 [8];
		Il2CppObject *pIStack_d8;
		System_String_o *pSStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		float fStack_b0;
		Wardraft_Dev_HeadRotationLightingSelfTest__Test_d__20_o *pWStack_a8;
		UnityEngine_Vector3_o position;

		pWStack_a8 = this;
		ppWStack_108 = &pWStack_a8;
		fStack_b0 = 0.0;
		uStack_c0 = 0;
		uStack_b8 = 0;
		auStack_100 = (undefined1  [8])0x0;
		uStack_f8._0_4_ = 0;
		uStack_f8._4_4_ = 0;
		pSStack_f0 = 0x0;
		pIStack_d8 = 0x0;
		auStack_e0 = (undefined1  [8])0x0;
		uStack_c8 = 0;
		pSStack_d0 = 0x0;
		uStack_110 = 0;
		__this_07 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -3;
			UVar43.x = this._pitch_5__12 * 0.017453292;
			UVar43.y = this._yaw_5__11 * 0.017453292;
			UVar43.z = 0.0;
			UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar43);
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>__ctor__);
			auStack_188 = (undefined1  [8])0x0;
			pIStack_180 = 0x0;
			pSStack_178 = 0x0;
			System_ValueTuple<object,_Quaternion>.ctor(auStack_188, "base",UVar44, Method_System_ValueTuple<string,_Quaternion>__ctor__);
			pMVar18 = Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_Add__;
			auStack_170._8_8_ = pIStack_180;
			auStack_170._0_8_ = auStack_188;
			pSStack_160 = pSStack_178;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar19 = __this_00._size;
			if (uVar19 < (uint)pSVar7.Length) {
				__this_00._size = uVar19 + 1;
				pSVar7[(long)(int)uVar19 * 3 + 2] = pSStack_178;
				pSVar7[(long)(int)uVar19 * 3 + 1] = pIStack_180;
				pSVar7[(long)(int)uVar19 * 3] = auStack_188;
				func_0x026009b8(pSVar7.m_Items + (long)(int)uVar19 * 3,0);
			}
			else {
				pIStack_138 = pIStack_180;
				auStack_140 = auStack_188._0_4_;
				fStack_13c = auStack_188._4_4_;
				pSStack_130 = pSStack_178;
				System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.AddWithResize(__this_00,auStack_140, *(MethodInfo_345C99C **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
			}
			UVar42.x = pWStack_a8._pitch_5__12 * 0.017453292;
			UVar42.y = (pWStack_a8._yaw_5__11 + 30.0) * 0.017453292;
			UVar42.z = 0.0;
			UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar42);
			auStack_1a0 = (undefined1  [8])0x0;
			pIStack_198 = 0x0;
			pSStack_190 = 0x0;
			System_ValueTuple<object,_Quaternion>.ctor(auStack_1a0, "yaw +30",UVar44, Method_System_ValueTuple<string,_Quaternion>__ctor__);
			pMVar18 = Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_Add__;
			auStack_170._8_8_ = pIStack_198;
			auStack_170._0_8_ = auStack_1a0;
			pSStack_160 = pSStack_190;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar19 = __this_00._size;
			if (uVar19 < (uint)pSVar7.Length) {
				__this_00._size = uVar19 + 1;
				pSVar7[(long)(int)uVar19 * 3 + 2] = pSStack_190;
				pSVar7[(long)(int)uVar19 * 3 + 1] = pIStack_198;
				pSVar7[(long)(int)uVar19 * 3] = auStack_1a0;
				func_0x026009b8(pSVar7.m_Items + (long)(int)uVar19 * 3,0);
			}
			else {
				pIStack_138 = pIStack_198;
				auStack_140 = auStack_1a0._0_4_;
				fStack_13c = auStack_1a0._4_4_;
				pSStack_130 = pSStack_190;
				System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.AddWithResize(__this_00,auStack_140, *(MethodInfo_345C99C **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
			}
			euler.x = pWStack_a8._pitch_5__12 * 0.017453292;
			euler.y = (pWStack_a8._yaw_5__11 + -30.0) * 0.017453292;
			euler.z = 0.0;
			UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			auStack_1b8 = (undefined1  [8])0x0;
			pIStack_1b0 = 0x0;
			pSStack_1a8 = 0x0;
			System_ValueTuple<object,_Quaternion>.ctor(auStack_1b8, "yaw -30",UVar44, Method_System_ValueTuple<string,_Quaternion>__ctor__);
			pMVar18 = Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_Add__;
			auStack_170._8_8_ = pIStack_1b0;
			auStack_170._0_8_ = auStack_1b8;
			pSStack_160 = pSStack_1a8;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar19 = __this_00._size;
			if (uVar19 < (uint)pSVar7.Length) {
				__this_00._size = uVar19 + 1;
				pSVar7[(long)(int)uVar19 * 3 + 2] = pSStack_1a8;
				pSVar7[(long)(int)uVar19 * 3 + 1] = pIStack_1b0;
				pSVar7[(long)(int)uVar19 * 3] = auStack_1b8;
				func_0x026009b8(pSVar7.m_Items + (long)(int)uVar19 * 3,0);
			}
			else {
				pIStack_138 = pIStack_1b0;
				auStack_140 = auStack_1b8._0_4_;
				fStack_13c = auStack_1b8._4_4_;
				pSStack_130 = pSStack_1a8;
				System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.AddWithResize(__this_00,auStack_140, *(MethodInfo_345C99C **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
			}
			euler_00.x = (pWStack_a8._pitch_5__12 + 20.0) * 0.017453292;
			euler_00.y = pWStack_a8._yaw_5__11 * 0.017453292;
			euler_00.z = 0.0;
			UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
			auStack_1d0 = (undefined1  [8])0x0;
			pIStack_1c8 = 0x0;
			pSStack_1c0 = 0x0;
			System_ValueTuple<object,_Quaternion>.ctor(auStack_1d0, "pitch +20",UVar44, Method_System_ValueTuple<string,_Quaternion>__ctor__);
			pMVar18 = Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_Add__;
			auStack_170._8_8_ = pIStack_1c8;
			auStack_170._0_8_ = auStack_1d0;
			pSStack_160 = pSStack_1c0;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar19 = __this_00._size;
			if (uVar19 < (uint)pSVar7.Length) {
				__this_00._size = uVar19 + 1;
				pSVar7[(long)(int)uVar19 * 3 + 2] = pSStack_1c0;
				pSVar7[(long)(int)uVar19 * 3 + 1] = pIStack_1c8;
				pSVar7[(long)(int)uVar19 * 3] = auStack_1d0;
				func_0x026009b8(pSVar7.m_Items + (long)(int)uVar19 * 3,0);
			}
			else {
				pIStack_138 = pIStack_1c8;
				auStack_140 = auStack_1d0._0_4_;
				fStack_13c = auStack_1d0._4_4_;
				pSStack_130 = pSStack_1c0;
				System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.AddWithResize(__this_00,auStack_140, *(MethodInfo_345C99C **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
			}
			euler_01.x = (pWStack_a8._pitch_5__12 + -20.0) * 0.017453292;
			euler_01.y = pWStack_a8._yaw_5__11 * 0.017453292;
			euler_01.z = 0.0;
			UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_01);
			auStack_1e8 = (undefined1  [8])0x0;
			pIStack_1e0 = 0x0;
			pSStack_1d8 = 0x0;
			System_ValueTuple<object,_Quaternion>.ctor(auStack_1e8, "pitch -20",UVar44, Method_System_ValueTuple<string,_Quaternion>__ctor__);
			pMVar18 = Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_Add__;
			auStack_170._8_8_ = pIStack_1e0;
			auStack_170._0_8_ = auStack_1e8;
			pSStack_160 = pSStack_1d8;
			pSVar7 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			uVar19 = __this_00._size;
			if (uVar19 < (uint)pSVar7.Length) {
				__this_00._size = uVar19 + 1;
				pSVar7[(long)(int)uVar19 * 3 + 2] = pSStack_1d8;
				pSVar7[(long)(int)uVar19 * 3 + 1] = pIStack_1e0;
				pSVar7[(long)(int)uVar19 * 3] = auStack_1e8;
				func_0x026009b8(pSVar7.m_Items + (long)(int)uVar19 * 3,0);
			}
			else {
				pIStack_138 = pIStack_1e0;
				auStack_140 = auStack_1e8._0_4_;
				fStack_13c = auStack_1e8._4_4_;
				pSStack_130 = pSStack_1d8;
				System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.AddWithResize(__this_00,auStack_140, *(MethodInfo_345C99C **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
			}
			__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector3[]>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<Vector3[]>__ctor__);
			System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.GetEnumerator(auStack_140,__this_00,  Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_GetEnumerator__);
			auStack_e0 = (undefined1  [8])CONCAT44(fStack_13c,auStack_140);
			pIStack_d8 = pIStack_138;
			uStack_c8 = uStack_128;
			pSStack_d0 = pSStack_130;
			uStack_c0 = uStack_120;
			while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Quaternion>>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Quaternion>>_MoveNext__), bVar2) {
				UVar44.z = (float)(undefined4)uStack_c0;
				UVar44.w = (float)uStack_c0._4_4_;
				UVar44.x = (float)(undefined4)uStack_c8;
				UVar44.y = (float)uStack_c8._4_4_;
				pUVar6 = UnityEngine_Component.get_transform(pWStack_a8._cam_5__5);
				UnityEngine_Transform.set_rotation(pUVar6,UVar44);
				UnityEngine_Camera.Render(pWStack_a8._cam_5__5);
				pUVar15 = UnityEngine_RenderTexture.get_active();
				UnityEngine_RenderTexture.set_active(pWStack_a8._rt_5__6);
				in_x3 = 0x0;
				UnityEngine_Texture2D.ReadPixels(pWStack_a8._tex_5__7,(UnityEngine_Rect_o)(ZEXT816(0x43c0000043c00000) << 0x40),0,0);
				UnityEngine_Texture2D.Apply(pWStack_a8._tex_5__7,false);
				UnityEngine_RenderTexture.set_active(pUVar15);
				pUVar14 = UnityEngine_Texture2D.GetPixels32(pWStack_a8._tex_5__7);
				pIVar8 =  func_0x02600adc(UnityEngine_Vector3_.TypeInfo,(int)pUVar14.Length);
				if (0 < (int)pUVar14.Length) {
					uVar23 = 0;
					uVar27 = pUVar14.Length & 0xffffffff;
					pbVar26 = (byte *)((long)&pUVar14[0].rgba + 2);
					ppvVar25 = &pIVar8[2].monitor;
					do {
						uVar23 = uVar23 + 1;
						uVar35 = NEON_ucvtf((uint)(byte)((pbVar26 + -2)).rgba);
						uVar37 = NEON_ucvtf((uint)pbVar26[-1]);
						uVar38 = NEON_ucvtf((uint)*pbVar26);
						*(undefined4 *)&((ppvVar25 + -1)).klass = uVar35;
						*(undefined4 *)((long)ppvVar25 + -4) = uVar37;
						*(undefined4 *)ppvVar25 = uVar38;
						uVar19 = (uint)pUVar14.Length;
						uVar27 = (ulong)uVar19;
						pbVar26 = pbVar26 + 4;
						ppvVar25 = (void **)((long)ppvVar25 + 0xc);
					} while ((long)uVar23 < (long)(int)uVar19);
				}
				pMVar18 = Method_System_Collections_Generic_List<Vector3[]>_Add__;
				pSVar7 = __this_02._items;
				__this_02._version = __this_02._version + 1;
				uVar19 = __this_02._size;
				if (uVar19 < (uint)pSVar7.Length) {
					__this_02._size = uVar19 + 1;
					pSVar7[(int)uVar19] = pIVar8;
					func_0x026009b8(pSVar7.m_Items + (int)uVar19,pIVar8);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_02,pIVar8, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
				}
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_Quaternion>>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Quaternion>>_Dispose__);
			__this_03 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			System_Collections_Generic_List<float>.ctor(__this_03,Method_System_Collections_Generic_List<float>__ctor__);
			iVar3 = 0;
			fVar34 = 0.0;
			fVar41 = -40.0;
			pSVar10 = "";
			do {
				fVar40 = -32.0;
				do {
					euler_02.x = (fVar40 + pWStack_a8._pitch_5__12) * 0.017453292;
					euler_02.y = (fVar41 + pWStack_a8._yaw_5__11) * 0.017453292;
					euler_02.z = 0.0;
					UVar44 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_02);
					UVar42 = UnityEngine_Quaternion.op_Multiply(UVar44,UnityEngine_Vector3.forwardVector);
					UVar43 = pWStack_a8._pos_5__10;
					method_00 = Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo;
					if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar2 = Wardraft_Dev_HeadRotationLightingSelfTest.OnEdge(UVar43,UVar42,method_00);
					if (bVar2) {
						iVar3 = iVar3 + 1;
					}
					else {
						__this_04 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<int,_Vector3>>_TypeInfo);
						System_Collections_Generic_List<ValueTuple<int,_Vector3>>.ctor(__this_04,  Method_System_Collections_Generic_List<ValueTuple<int,_Vector3>>__ctor__);
						if (0 < __this_00._size) {
							iVar32 = 0;
							do {
								pUVar6 = UnityEngine_Component.get_transform(pWStack_a8._cam_5__5);
								System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.get_Item(auStack_140,__this_00,iVar32,  Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_get_Item__);
								value._8_8_ = pSStack_130;
								value._0_8_ = pIStack_138;
								UnityEngine_Transform.set_rotation(pUVar6,value);
								position.y = UVar42.y * 10.0 + (pWStack_a8._pos_5__10).y;
								position.z = UVar42.z * 10.0 + (pWStack_a8._pos_5__10).z;
								position.x = UVar42.x * 10.0 + (pWStack_a8._pos_5__10).x;
								UVar43 = UnityEngine_Camera.WorldToViewportPoint(pWStack_a8._cam_5__5,position);
								if ((((UVar43.y <= 0.94) && (0.06 <= UVar43.y)) && (UVar43.x <= 0.94)) && ((0.0 < UVar43.z && (0.06 <= UVar43.x)))) {
									pUVar13 = pWStack_a8._cam_5__5;
									pMVar18 = Method_System_Collections_Generic_List<Vector3[]>_get_Item__;
									img =  System_Collections_Generic_List<object>.get_Item(__this_02,iVar32,  Method_System_Collections_Generic_List<Vector3[]>_get_Item__);
									UVar43 = pWStack_a8._pos_5__10;
									if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UVar43 = Wardraft_Dev_HeadRotationLightingSelfTest.AngularPatch(pUVar13,img,UVar43,UVar42,pMVar18);
									auStack_140 = (undefined1  [4])0x0;
									fStack_13c = 0.0;
									pIStack_138 = 0x0;
									System_ValueTuple<int,_Vector3>.ctor(auStack_140,iVar32,UVar43, Method_System_ValueTuple<int,_Vector3>__ctor__);
									pMVar18 = Method_System_Collections_Generic_List<ValueTuple<int,_Vector3>>_Add__;
									if (__this_04 == null)
									{
										ThrowNullReferenceException();
									}
									SVar46.Item2.x = fStack_13c;
									SVar46.Item1 = (int)auStack_140;
									SVar46.Item2._4_8_ = pIStack_138;
									lVar9 = *(long *)(__this_04 + 0x10);
									*(int *)(__this_04 + 0x1c) = *(int *)(__this_04 + 0x1c) + 1;
									uVar19 = *(uint *)(__this_04 + 0x18);
									if (uVar19 < *(uint *)(lVar9 + 0x18)) {
										lVar9 = lVar9 + (long)(int)uVar19 * 0x10;
										*(uint *)(__this_04 + 0x18) = uVar19 + 1;
										*(ulong *)(lVar9 + 0x20) = CONCAT44(fStack_13c,auStack_140);
										*(Il2CppObject **)(lVar9 + 0x28) = pIStack_138;
									}
									else {
										in_x3 = *(MethodInfo **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<ValueTuple<int,_Vector3>>.AddWithResize(__this_04,SVar46,in_x3);
									}
								}
								iVar32 = iVar32 + 1;
							} while (iVar32 < __this_00._size);
						}
						iVar32 = *(int *)(__this_04 + 0x18);
						if (0 < iVar32) {
							iVar4 = 0;
							do {
								iVar1 = iVar4 + 1;
								index = iVar1;
								if (iVar1 < iVar32) {
									do {
										SVar46 = System_Collections_Generic_List<ValueTuple<int,_Vector3>>.get_Item(__this_04,iVar4,  Method_System_Collections_Generic_List<ValueTuple<int,_Vector3>>_get_Item__);
										SVar47 = System_Collections_Generic_List<ValueTuple<int,_Vector3>>.get_Item(__this_04,index,  Method_System_Collections_Generic_List<ValueTuple<int,_Vector3>>_get_Item__);
										lVar9 = func_0x02600adc(float___TypeInfo,3);
										uVar19 = (uint)*(ulong *)(lVar9 + 0x18);
										fVar39 = ABS(SVar46.Item2.x - SVar47.Item2.x);
										*(float *)(lVar9 + 0x20) = fVar39;
										fVar36 = ABS(SVar46.Item2.y - SVar47.Item2.y);
										*(float *)(lVar9 + 0x24) = fVar36;
										*(float *)(lVar9 + 0x28) = ABS(SVar46.Item2.z - SVar47.Item2.z);
										pMVar18 = Method_System_Collections_Generic_List<float>_Add__;
										if (1 < (int)uVar19) {
											if (fVar36 <= fVar39) {
												fVar36 = fVar39;
											}
											fVar39 = fVar36;
											lVar21 = (*(ulong *)(lVar9 + 0x18) & 0xffffffff) - 2;
											if (lVar21 != 0) {
												pfVar24 = (float *)(lVar9 + 0x28);
												do {
													fVar36 = *pfVar24;
													if (*pfVar24 <= fVar39) {
														fVar36 = fVar39;
													}
													fVar39 = fVar36;
													lVar21 = lVar21 + -1;
													pfVar24 = pfVar24 + 1;
												} while (lVar21 != 0);
											}
										}
										pSVar22 = __this_03._items;
										__this_03._version = __this_03._version + 1;
										uVar19 = __this_03._size;
										if (uVar19 < (uint)pSVar22.Length) {
											__this_03._size = uVar19 + 1;
											pSVar22[(int)uVar19] = fVar39;
										}
										else {
											System_Collections_Generic_List<float>.AddWithResize(__this_03,fVar39, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										}
										if (fVar34 < fVar39) {
											pSVar7 = func_0x02600adc(object___TypeInfo,4);
											auStack_170._0_4_ = fVar41 + pWStack_a8._yaw_5__11;
											pIVar8 = func_0x02600b74(float_TypeInfo,auStack_170);
											pSVar7[0] = pIVar8;
											func_0x026009b8(pSVar7.m_Items,pIVar8);
											auStack_188._0_4_ = fVar40 + pWStack_a8._pitch_5__12;
											pIVar8 = func_0x02600b74(float_TypeInfo,auStack_188);
											pSVar7[1] = pIVar8;
											func_0x026009b8(pSVar7.m_Items + 1,pIVar8);
											SVar46 = System_Collections_Generic_List<ValueTuple<int,_Vector3>>.get_Item(__this_04,iVar4,  Method_System_Collections_Generic_List<ValueTuple<int,_Vector3>>_get_Item__);
											System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.get_Item(auStack_140,__this_00, SVar46.Item1,  Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_get_Item__);
											pIVar8 = CONCAT44(fStack_13c,auStack_140);
											pSVar7[2] = pIVar8;
											func_0x026009b8(pSVar7.m_Items + 2,pIVar8);
											SVar46 = System_Collections_Generic_List<ValueTuple<int,_Vector3>>.get_Item(__this_04,index,  Method_System_Collections_Generic_List<ValueTuple<int,_Vector3>>_get_Item__);
											System_Collections_Generic_List<ValueTuple<object,_Quaternion>>.get_Item(auStack_140,__this_00, SVar46.Item1,  Method_System_Collections_Generic_List<ValueTuple<string,_Quaternion>>_get_Item__);
											pIVar8 = CONCAT44(fStack_13c,auStack_140);
											pSVar7[3] = pIVar8;
											func_0x026009b8(pSVar7.m_Items + 3,pIVar8);
											pSVar10 = System_String.Format("dir yaw {0:F0} pitch {1:F0}, {2} vs {3}",pSVar7);
											fVar34 = fVar39;
										}
										iVar32 = *(int *)(__this_04 + 0x18);
										index = index + 1;
									} while (index < iVar32);
								}
								iVar4 = iVar1;
							} while (iVar1 < iVar32);
						}
					}
					fVar40 = fVar40 + 4.0;
				} while (fVar40 <= 32.01);
				fVar41 = fVar41 + 4.0;
			} while (fVar41 <= 40.01);
			System_Collections_Generic_List<float>.Sort(__this_03,Method_System_Collections_Generic_List<float>_Sort__);
			iVar32 = __this_03._size;
			fVar41 = 0.0;
			if (iVar32 < 1) {
				fVar40 = 0.0;
			}
			else {
				iVar4 = -0x80000000;
				if ((float)iVar32 * 0.98 != INFINITY) {
					iVar4 = (int)((float)iVar32 * 0.98);
				}
				if (iVar32 <= iVar4) {
					iVar4 = iVar32 + -1;
				}
				fVar40 = System_Collections_Generic_List<float>.get_Item(__this_03,iVar4,  Method_System_Collections_Generic_List<float>_get_Item__);
				fVar41 = 0.0;
				if (0 < __this_03._size) {
					fVar41 = System_Linq_Enumerable.Average(__this_03);
				}
			}
			if ((Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo);
			}
			__this_08 = Wardraft_Dev_HeadRotationLightingSelfTest_<>c.__9__20_0;
			if (__this_08 == null) {
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo);
				}
				object = Wardraft_Dev_HeadRotationLightingSelfTest_<>c.__9;
				__this_08 = func_0x02600c80(System_Func<float,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_bool>.ctor(__this_08,object, (longlong)Method_Wardraft_Dev_HeadRotationLightingSelfTest_<>c_<Test>b__20_0__, 0x0);
				ppSVar16 = &Wardraft_Dev_HeadRotationLightingSelfTest_<>c.__9__20_0;
				*ppSVar16 = __this_08;
				func_0x026009b8(ppSVar16,__this_08);
			}
			iVar4 = System_Linq_Enumerable.Count<float>(__this_03, __this_08, Method_System_Linq_Enumerable_Count<float>__);
			iVar32 = __this_03._size;
			pSVar7 = func_0x02600adc(object___TypeInfo,9);
			pSVar29 = pWStack_a8._name_5__9;
			pSVar7[0] = pSVar29;
			func_0x026009b8(pSVar7.m_Items,pSVar29);
			auStack_140 = (undefined1  [4])__this_03._size;
			pIVar8 = func_0x02600b74(int_TypeInfo,auStack_140);
			pSVar7[1] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 1,pIVar8);
			auStack_170._0_4_ = iVar3;
			pIVar8 = func_0x02600b74(int_TypeInfo,auStack_170);
			pSVar7[2] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 2,pIVar8);
			auStack_188._0_4_ = fVar41;
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_188);
			pSVar7[3] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 3,pIVar8);
			auStack_1a0._0_4_ = fVar40;
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_1a0);
			pSVar7[4] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 4,pIVar8);
			auStack_1b8._0_4_ = fVar34;
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_1b8);
			pSVar7[5] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 5,pIVar8);
			pSVar7[6] = pSVar10;
			func_0x026009b8(pSVar7.m_Items + 6,pSVar10);
			auStack_1d0._0_4_ = iVar4;
			pIVar8 = func_0x02600b74(int_TypeInfo,auStack_1d0);
			pSVar7[7] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 7,pIVar8);
			auStack_1e8._0_4_ = 0x40400000;
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_1e8);
			pSVar7[8] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 8,pIVar8);
			pSVar10 = System_String.Format("{0}: {1} point pairs (5 head rotations, {2} edge directions skipped): mean {3:F2}, 98% <= {4:F1}, worst {5:F1} / 255 ({6}); {7} above {8}",pSVar7);
			Wardraft_Dev_HeadRotationLightingSelfTest.Check(__this_07,(0x32 < iVar32 && fVar40 <= 3.0) && fVar34 <= 10.0,pSVar10,in_x3);
			pWStack_a8._name_5__9 = 0x0;
			func_0x026009b8(&pWStack_a8._name_5__9,0);
			(pWStack_a8._pos_5__10).z = 0.0;
			(pWStack_a8._pos_5__10).x = 0.0;
			(pWStack_a8._pos_5__10).y = 0.0;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_HeadRotationLightingSelfTest._Running_k__BackingField = true;
			__this_07.failures = 0;
			pSVar5 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar5,"=== Head-rotation lighting self-test (same world point = same colour) ===\n");
			ppSVar30 = &__this_07.report;
			*ppSVar30 = pSVar5;
			func_0x026009b8(ppSVar30,pSVar5);
			x = Wardraft_Maps_MapDefinition.get_Current();
			if (x == null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<MapDefinition>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				Wardraft_Dev_HeadRotationLightingSelfTest.Check(__this_07,false,"Map_Winter is not loaded",in_x3);
				Wardraft_Dev_HeadRotationLightingSelfTest.Finish(__this_07,method_01);
				return false;
			}
			pUVar6 = UnityEngine_Component.get_transform(x);
			pSVar5 = *ppSVar30;
			pSVar7 = func_0x02600adc(object___TypeInfo,4);
			auStack_140 = (undefined1  [4])UnityEngine_RenderSettings.get_fogMode();
			pIVar8 = func_0x02600b74(UnityEngine_FogMode_TypeInfo,auStack_140);
			pSVar7[0] = pIVar8;
			func_0x026009b8(pSVar7.m_Items,pIVar8);
			auStack_170._0_4_ = UnityEngine_RenderSettings.get_fogDensity();
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_170);
			pSVar7[1] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 1,pIVar8);
			auStack_188._0_4_ = UnityEngine_RenderSettings.get_fogStartDistance();
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_188);
			pSVar7[2] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 2,pIVar8);
			auStack_1a0._0_4_ = UnityEngine_RenderSettings.get_fogEndDistance();
			pIVar8 = func_0x02600b74(float_TypeInfo,auStack_1a0);
			pSVar7[3] = pIVar8;
			func_0x026009b8(pSVar7.m_Items + 3,pIVar8);
			pSVar10 = System_String.Format("fog {0} density {1:F4} start {2:F0} end {3:F0}",pSVar7);
			System_Text_StringBuilder.AppendLine(pSVar5,pSVar10);
			pSVar11 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar11, Method_System_Collections_Generic_List<Renderer>__ctor__);
			pWStack_a8._hidden_5__2 = pSVar11;
			func_0x026009b8(&pWStack_a8._hidden_5__2,pSVar11);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<WinterSnowfall>__);
			uVar19 = (uint)pSVar7.Length;
			if (0 < (int)uVar19) {
				uVar28 = 0;
				do {
					pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(pSVar7[(int)uVar28],  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
					uVar19 = (uint)pSVar12.Length;
					if (0 < (int)uVar19) {
						uVar33 = 0;
						do {
							__this_09 = pSVar12[(int)uVar33];
							bVar2 = UnityEngine_Renderer.get_enabled(__this_09);
							if (bVar2) {
								UnityEngine_Renderer.set_enabled(__this_09,false);
								pMVar18 = Method_System_Collections_Generic_List<Renderer>_Add__;
								pSVar11 = pWStack_a8._hidden_5__2;
								pUVar20 = pSVar11._items;
								pSVar11._version = pSVar11._version + 1;
								uVar19 = pSVar11._size;
								if (uVar19 < (uint)pUVar20.Length) {
									pSVar11._size = uVar19 + 1;
									pUVar20[(int)uVar19] = __this_09;
									func_0x026009b8(pUVar20.m_Items + (int)uVar19,__this_09);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar11, __this_09, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
								}
							}
							uVar19 = (uint)pSVar12.Length;
							uVar33 = uVar33 + 1;
						} while ((int)uVar33 < (int)uVar19);
					}
					uVar19 = (uint)pSVar7.Length;
					uVar28 = uVar28 + 1;
				} while ((int)uVar28 < (int)uVar19);
			}
			pUVar13 = UnityEngine_Camera.get_main();
			pWStack_a8._main_5__3 = pUVar13;
			func_0x026009b8();
			__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_01,"__HeadRotCam");
			pWStack_a8._camGo_5__4 = __this_01;
			func_0x026009b8(&pWStack_a8._camGo_5__4,__this_01);
			pUVar13 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._camGo_5__4, Method_UnityEngine_GameObject_AddComponent<Camera>__);
			pWStack_a8._cam_5__5 = pUVar13;
			func_0x026009b8();
			UnityEngine_Behaviour.set_enabled(pWStack_a8._cam_5__5,false);
			UnityEngine_Camera.set_stereoTargetEye(pWStack_a8._cam_5__5,0);
			UnityEngine_Camera.set_fieldOfView(pWStack_a8._cam_5__5,90.0);
			UnityEngine_Camera.set_aspect(pWStack_a8._cam_5__5,1.0);
			UnityEngine_Camera.set_nearClipPlane(pWStack_a8._cam_5__5,0.05);
			pUVar31 = pWStack_a8._cam_5__5;
			pUVar13 = pWStack_a8._main_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				fVar34 = UnityEngine_Camera.get_farClipPlane(pWStack_a8._main_5__3);
			}
			else {
				fVar34 = 140.0;
			}
			UnityEngine_Camera.set_farClipPlane(pUVar31,fVar34);
			pUVar31 = pWStack_a8._cam_5__5;
			pUVar13 = pWStack_a8._main_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				iVar3 = UnityEngine_Camera.get_clearFlags(pWStack_a8._main_5__3);
			}
			else {
				iVar3 = 1;
			}
			UnityEngine_Camera.set_clearFlags(pUVar31,iVar3);
			pUVar31 = pWStack_a8._cam_5__5;
			pUVar13 = pWStack_a8._main_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				UVar45 = UnityEngine_Camera.get_backgroundColor(pWStack_a8._main_5__3);
				fVar39 = UVar45.a;
				fVar40 = UVar45.b;
				fVar41 = UVar45.g;
				fVar34 = UVar45.r;
			}
			else {
				fVar39 = 1.0;
				fVar34 = 0.5;
				fVar41 = 0.5;
				fVar40 = 0.5;
			}
			UVar45.g = fVar41;
			UVar45.r = fVar34;
			UVar45.a = fVar39;
			UVar45.b = fVar40;
			UnityEngine_Camera.set_backgroundColor(pUVar31,UVar45);
			pUVar31 = pWStack_a8._cam_5__5;
			pUVar13 = pWStack_a8._main_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				iVar3 = UnityEngine_Camera.get_cullingMask(pWStack_a8._main_5__3);
			}
			else {
				iVar3 = -1;
			}
			UnityEngine_Camera.set_cullingMask(pUVar31,iVar3);
			UnityEngine_Camera.set_allowMSAA(pWStack_a8._cam_5__5,false);
			UnityEngine_Camera.set_allowHDR(pWStack_a8._cam_5__5,false);
			pUVar15 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
			UnityEngine_RenderTexture.ctor(pUVar15,0x180,0x180,0x18,0,2);
			UnityEngine_RenderTexture.set_antiAliasing(pUVar15,1);
			pWStack_a8._rt_5__6 = pUVar15;
			func_0x026009b8(&pWStack_a8._rt_5__6,pUVar15);
			UnityEngine_Camera.set_targetTexture(pWStack_a8._cam_5__5,pWStack_a8._rt_5__6);
			__this_05 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(__this_05,0x180,0x180,4,false);
			pWStack_a8._tex_5__7 = __this_05;
			func_0x026009b8(&pWStack_a8._tex_5__7,__this_05);
			pMVar18 = extraout_x1_02;
			if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_03;
			}
			__this_06 = Wardraft_Dev_HeadRotationLightingSelfTest.Spots(pUVar6,pMVar18);
			System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.GetEnumerator(auStack_170, __this_06,  Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_GetEnumerator__);
			pIStack_138 = auStack_170._8_8_;
			auStack_140 = SUB84(auStack_170._0_8_,0);
			fStack_13c = SUB84(auStack_170._0_8_,4);
			uStack_128 = uStack_158;
			pSStack_130 = pSStack_160;
			uStack_118 = uStack_148;
			uStack_120 = uStack_150;
			*(undefined8 *)&(pWStack_a8.__7__wrap7)._current.Item4 = uStack_148;
			*(undefined8 *)&(pWStack_a8.__7__wrap7)._current.Item2.z = uStack_150;
			(pWStack_a8.__7__wrap7)._current.Item2.x = (float)(undefined4)uStack_158;
			(pWStack_a8.__7__wrap7)._current.Item2.y = (float)uStack_158._4_4_;
			(pWStack_a8.__7__wrap7)._current.Item1 = pSStack_160;
			(pWStack_a8.__7__wrap7)._index = auStack_170._8_4_;
			(pWStack_a8.__7__wrap7)._version = auStack_170._12_4_;
			(pWStack_a8.__7__wrap7)._list = auStack_170._0_8_;
			func_0x026009b8(&pWStack_a8.__7__wrap7,0);
			pWStack_a8.__1__state = -3;
		}
		bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_Vector3,_float,_float>>.MoveNext(&pWStack_a8.__7__wrap7,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Vector3,_float,_float>>_MoveNext__);
		if (bVar2) {
			fStack_b0 = (pWStack_a8.__7__wrap7)._current.Item2.z;
			uStack_b8._0_4_ = (pWStack_a8.__7__wrap7)._current.Item2.x;
			uStack_b8._4_4_ = (pWStack_a8.__7__wrap7)._current.Item2.y;
			pWStack_a8._name_5__9 = (pWStack_a8.__7__wrap7)._current.Item1;
			fVar34 = (pWStack_a8.__7__wrap7)._current.Item3;
			fVar41 = (pWStack_a8.__7__wrap7)._current.Item4;
			func_0x026009b8();
			pUVar13 = pWStack_a8._cam_5__5;
			(pWStack_a8._pos_5__10).z = fStack_b0;
			(pWStack_a8._pos_5__10).x = (float)(undefined4)uStack_b8;
			(pWStack_a8._pos_5__10).y = (float)uStack_b8._4_4_;
			pWStack_a8._yaw_5__11 = fVar34;
			pWStack_a8._pitch_5__12 = fVar41;
			pUVar6 = UnityEngine_Component.get_transform(pUVar13);
			UnityEngine_Transform.set_position(pUVar6,pWStack_a8._pos_5__10);
			pUVar13 = pWStack_a8._main_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			if (bVar2) {
				pUVar6 = UnityEngine_Component.get_transform(pWStack_a8._main_5__3);
				UnityEngine_Transform.get_position(pUVar6);
			}
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			pWStack_a8.__1__state = 1;
			return true;
		}
		Wardraft_Dev_HeadRotationLightingSelfTest_<Test>d__20.<>m__Finally1(pWStack_a8,method_02);
		pSVar11 = pWStack_a8._hidden_5__2;
		*(undefined8 *)&(pWStack_a8.__7__wrap7)._current.Item4 = 0;
		*(undefined8 *)&(pWStack_a8.__7__wrap7)._current.Item2.z = 0;
		(pWStack_a8.__7__wrap7)._current.Item2.x = 0.0;
		(pWStack_a8.__7__wrap7)._current.Item2.y = 0.0;
		(pWStack_a8.__7__wrap7)._current.Item1 = 0x0;
		(pWStack_a8.__7__wrap7)._index = 0;
		(pWStack_a8.__7__wrap7)._version = 0;
		(pWStack_a8.__7__wrap7)._list = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_140, pSVar11, Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
		auStack_100 = (undefined1  [8])CONCAT44(fStack_13c,auStack_140);
		uStack_f8 = pIStack_138;
		pSStack_f0 = pSStack_130;
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_100,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pSVar10 = pSStack_f0, bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pSVar10,null);
			if (bVar2) {
				UnityEngine_Renderer.set_enabled(pSVar10,true);
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_100,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
		if (pWStack_a8._cam_5__5 != null) {
			UnityEngine_Camera.set_targetTexture(pWStack_a8._cam_5__5,null);
			pUVar15 = pWStack_a8._rt_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar15);
			UnityEngine_Object.Destroy(pWStack_a8._tex_5__7);
			UnityEngine_Object.Destroy(pWStack_a8._camGo_5__4);
			if (__this_07 != null) {
				Wardraft_Dev_HeadRotationLightingSelfTest.Finish(__this_07,method_03);
				return false;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HeadRotationLightingSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HeadRotationLightingSelfTest : MonoBehaviour // TypeDefIndex: 1077
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public const float Tolerance = 3;
	public const float MaxTolerance = 10;
	private const int Size = 384;
	private const float Fov = 90;
	private StringBuilder report; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HeadRotationLightingSelfTest. _LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HeadRotationLightingSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeadRotationLightingSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HeadRotationLightingSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeadRotationLightingSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HeadRotationLightingSelfTest. _Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeadRotationLightingSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HeadRotationLightingSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HeadRotationLightingSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_HeadRotationLightingSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HeadRotationLightingSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HeadRotationLightingSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HeadRotationLightingSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_24;

		iVar1 = this.failures;
		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HeadRotationLightingSelfTest._Failures_k__BackingField = iVar1;
		pSVar3 = this.report;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
			pSVar3 = this.report;
			if (pSVar3 != null) {
				pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HeadRotationLightingSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo.static_fields,pSVar2);
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Dev_HeadRotationLightingSelfTest. _LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HeadRotationLightingSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static bool OnEdge(Vector3 pos, Vector3 dir)
	{
		bool bVar1;
		bool bVar2;
		long lVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *y;
		uint uVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		ulong uVar6;
		ulong uVar7;
		float *pfVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_RaycastHit_o UStack_d0;

		fVar15 = dir.z;
		fVar14 = dir.y;
		fVar13 = dir.x;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Physics.Raycast(pos,dir,&UStack_d0,400.0,-1,1);
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar12 = (pUVar5.rightVector).y;
		fVar9 = (pUVar5.rightVector).z;
		fVar11 = (pUVar5.rightVector).x;
		fVar16 = fVar14 * fVar9 - fVar15 * fVar12;
		fVar17 = fVar15 * fVar11 - fVar13 * fVar9;
		fVar11 = fVar13 * fVar12 - fVar14 * fVar11;
		fVar9 = fVar11 * fVar11 + fVar16 * fVar16 + fVar17 * fVar17;
		if (fVar9 <= 0.01) {
			if (cRam0000000005e09137 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09137 = '\x01';
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar16 = (pUVar5.upVector).x;
			fVar17 = (pUVar5.upVector).y;
			fVar11 = (pUVar5.upVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar9);
			if (fVar9 <= 1e-05) {
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar16 = (pUVar5.zeroVector).x;
				fVar17 = (pUVar5.zeroVector).y;
				fVar11 = (pUVar5.zeroVector).z;
			}
			else {
				fVar16 = fVar16 / fVar9;
				fVar17 = fVar17 / fVar9;
				fVar11 = fVar11 / fVar9;
			}
		}
		fVar18 = fVar14 * fVar11 - fVar15 * fVar17;
		fVar12 = fVar15 * fVar16 - fVar13 * fVar11;
		fVar9 = fVar13 * fVar17 - fVar14 * fVar16;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar9 * fVar9 + fVar18 * fVar18 + fVar12 * fVar12);
		if (fVar10 <= 1e-05) {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar5.zeroVector).x;
			fVar12 = (pUVar5.zeroVector).y;
			fVar9 = (pUVar5.zeroVector).z;
		}
		else {
			fVar18 = fVar18 / fVar10;
			fVar12 = fVar12 / fVar10;
			fVar9 = fVar9 / fVar10;
		}
		lVar3 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		uVar4 = (uint)*(ulong *)(lVar3 + 0x18);
		if (uVar4 != 0) {
			*(float *)(lVar3 + 0x20) = fVar16;
			*(float *)(lVar3 + 0x24) = fVar17;
			*(float *)(lVar3 + 0x28) = fVar11;
			if (uVar4 != 1) {
				*(float *)(lVar3 + 0x2c) = -fVar16;
				*(float *)(lVar3 + 0x30) = -fVar17;
				*(float *)(lVar3 + 0x34) = -fVar11;
				if (2 < uVar4) {
					*(float *)(lVar3 + 0x38) = fVar18;
					*(float *)(lVar3 + 0x3c) = fVar12;
					*(float *)(lVar3 + 0x40) = fVar9;
					if (uVar4 != 3) {
						*(float *)(lVar3 + 0x44) = -fVar18;
						*(float *)(lVar3 + 0x48) = -fVar12;
						*(float *)(lVar3 + 0x4c) = -fVar9;
						if (0 < (int)uVar4) {
							uVar7 = 0;
							uVar6 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
							pfVar8 = (float *)(lVar3 + 0x28);
							do {
								if (uVar6 <= uVar7) goto LAB_029ca360;
								UVar19.x = fVar14 * *pfVar8 - fVar15 * pfVar8[-1];
								UVar19.y = fVar15 * pfVar8[-2] - fVar13 * *pfVar8;
								UVar19.z = fVar13 * pfVar8[-1] - fVar14 * pfVar8[-2];
								rotation = UnityEngine_Quaternion.AngleAxis(4.0,UVar19);
								UVar19 = UnityEngine_Quaternion.op_Multiply(rotation,dir);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Physics.Raycast(pos,UVar19,&UStack_100,400.0,-1,1);
								if (bVar1 != bVar2) {
									return true;
								}
								if (bVar2) {
									x =  UnityEngine_RaycastHit.get_collider(&UStack_100);
									y =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar2 = UnityEngine_Object.op_Inequality(x,y);
									if (bVar2) {
										return true;
									}
									fVar9 = UnityEngine_RaycastHit.get_distance(&UStack_100);
									fVar11 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
									fVar16 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
									if (fVar16 * 0.05 + 0.05 < ABS(fVar9 - fVar11)) {
										return true;
									}
								}
								uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
								uVar7 = uVar7 + 1;
								pfVar8 = pfVar8 + 3;
							} while ((long)uVar7 < (long)(int)*(uint *)(lVar3 + 0x18));
						}
						return false;
					}
				}
			}
		}
		LAB_029ca360:
		ThrowIndexOutOfRangeException();
	}

	private static Vector3 AngularPatch(Camera cam, Vector3[] img, Vector3 pos, Vector3 dir)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Vector3_o axis;
		float fStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_90;

		fVar9 = dir.z;
		fVar11 = dir.y;
		fVar6 = dir.x;
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar5 = (pUVar1.upVector).x;
		fVar7 = (pUVar1.upVector).y;
		fVar8 = (pUVar1.upVector).z;
		fVar10 = fVar9 * fVar7 - fVar11 * fVar8;
		fVar8 = fVar6 * fVar8 - fVar9 * fVar5;
		fVar7 = fVar11 * fVar5 - fVar6 * fVar7;
		fVar5 = fVar7 * fVar7 + fVar10 * fVar10 + fVar8 * fVar8;
		if (fVar5 <= 0.0001) {
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar10 = (pUVar1.rightVector).x;
			fVar8 = (pUVar1.rightVector).y;
			fVar7 = (pUVar1.rightVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = SQRT(fVar5);
			if (fVar5 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar10 = (pUVar1.zeroVector).x;
				fVar8 = (pUVar1.zeroVector).y;
				fVar7 = (pUVar1.zeroVector).z;
			}
			else {
				fVar10 = fVar10 / fVar5;
				fVar8 = fVar8 / fVar5;
				fVar7 = fVar7 / fVar5;
			}
		}
		fStack_a0 = fVar11 * fVar7 - fVar9 * fVar8;
		fStack_a4 = fVar9 * fVar10 - fVar6 * fVar7;
		fStack_a8 = fVar6 * fVar8 - fVar11 * fVar10;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar6 = SQRT(fStack_a8 * fStack_a8 + fStack_a0 * fStack_a0 + fStack_a4 * fStack_a4);
		if (fVar6 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_a0 = (pUVar1.zeroVector).x;
			fStack_a4 = (pUVar1.zeroVector).y;
			fStack_a8 = (pUVar1.zeroVector).z;
		}
		else {
			fStack_a0 = fStack_a0 / fVar6;
			fStack_a4 = fStack_a4 / fVar6;
			fStack_a8 = fStack_a8 / fVar6;
		}
		iVar2 = 0;
		iVar3 = -8;
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fStack_90 = (pUVar1.zeroVector).z;
		fVar6 = (pUVar1.zeroVector).x;
		fVar11 = (pUVar1.zeroVector).y;
		do {
			iVar4 = -8;
			do {
				UVar12.y = fStack_a4;
				UVar12.x = fStack_a0;
				UVar12.z = fStack_a8;
				rotation = UnityEngine_Quaternion.AngleAxis((float)iVar3 * 0.25,UVar12);
				axis.y = fVar8;
				axis.x = fVar10;
				axis.z = fVar7;
				rotation_00 = UnityEngine_Quaternion.AngleAxis((float)iVar4 * 0.25,axis);
				UVar12 = UnityEngine_Quaternion.op_Multiply(rotation_00,dir);
				UVar12 = UnityEngine_Quaternion.op_Multiply(rotation,UVar12);
				position.z = pos.z + UVar12.z * 10.0;
				position.y = pos.y + UVar12.y * 10.0;
				position.x = pos.x + UVar12.x * 10.0;
				UVar12 = UnityEngine_Camera.WorldToViewportPoint(cam,position);
				if ((((UVar12.y <= 1.0) && (0.0 <= UVar12.y)) && (UVar12.x <= 1.0)) && ((0.0 < UVar12.z && (0.0 <= UVar12.x)))) {
					method_00 = extraout_x1;
					if ((Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					UVar12 = Wardraft_Dev_HeadRotationLightingSelfTest.Block(img,UVar12,method_00);
					fVar6 = fVar6 + UVar12.x;
					fVar11 = fVar11 + UVar12.y;
					iVar2 = iVar2 + 1;
					fStack_90 = fStack_90 + UVar12.z;
				}
				iVar4 = iVar4 + 1;
			} while (iVar4 != 9);
			iVar3 = iVar3 + 1;
		} while (iVar3 != 9);
		if (iVar2 < 1) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar6 = (pUVar1.zeroVector).x;
			fVar11 = (pUVar1.zeroVector).y;
			fStack_90 = (pUVar1.zeroVector).z;
		}
		else {
			fVar9 = (float)iVar2;
			fVar6 = fVar6 / fVar9;
			fVar11 = fVar11 / fVar9;
			fStack_90 = fStack_90 / fVar9;
		}
		UVar13.y = fVar11;
		UVar13.x = fVar6;
		UVar13.z = fStack_90;
		return UVar13;
	}

	private static Vector3 Block(Vector3[] img, Vector3 vp)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		uint uVar8;
		bool bVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		UnityEngine_Vector3_o UVar24;

		fVar10 = vp.x * 384.0 + -0.5;
		fVar12 = vp.y * 384.0 + -0.5;
		fVar11 = fVar10;
		if (382.999 < fVar10) {
			fVar11 = 382.999;
		}
		fVar13 = fVar12;
		if (382.999 < fVar12) {
			fVar13 = 382.999;
		}
		if (fVar10 < 0.0) {
			fVar11 = 0.0;
		}
		if (fVar12 < 0.0) {
			fVar13 = 0.0;
		}
		iVar6 = -0x80000000;
		if (fVar11 != INFINITY) {
			iVar6 = (int)fVar11;
		}
		iVar7 = -0x80000000;
		if (fVar13 != INFINITY) {
			iVar7 = (int)fVar13;
		}
		uVar8 = (uint)img.Length;
		uVar4 = iVar6 + iVar7 * 0x180;
		if ((uVar4 < uVar8) && (uVar1 = uVar4 + 1, uVar1 < uVar8)) {
			iVar5 = iVar6 + iVar7 * 0x180;
			uVar2 = iVar5 + 0x180;
			if ((uVar2 < uVar8) && (uVar3 = iVar5 + 0x181, uVar3 < uVar8)) {
				fVar11 = fVar11 - (float)iVar6;
				uVar14 = img[(int)uVar4].x;
				uVar16 = img[(int)uVar4].y;
				uVar18 = img[(int)uVar1].x;
				uVar19 = img[(int)uVar1].y;
				uVar20 = img[(int)uVar2].x;
				uVar21 = img[(int)uVar2].y;
				uVar22 = img[(int)uVar3].x;
				uVar23 = img[(int)uVar3].y;
				fVar13 = fVar13 - (float)iVar7;
				fVar10 = img[(int)uVar4].z;
				fVar12 = img[(int)uVar2].z;
				bVar9 = fVar11 < 0.0;
				if (1.0 < fVar11) {
					fVar11 = 1.0;
				}
				if (bVar9) {
					fVar11 = 0.0;
				}
				if (fVar13 < 0.0) {
					fVar13 = 0.0;
				}
				fVar15 = (float)uVar14 + ((float)uVar18 - (float)uVar14) * fVar11;
				fVar17 = (float)uVar16 + ((float)uVar19 - (float)uVar16) * fVar11;
				fVar10 = fVar10 + fVar11 * (img[(int)uVar1].z - fVar10);
				UVar24.x = fVar15 + (((float)uVar20 + ((float)uVar22 - (float)uVar20) * fVar11) - fVar15) * fVar13;
				UVar24.z = fVar10 + fVar13 * ((fVar12 + fVar11 * (img[(int)uVar3].z - fVar12)) - fVar10);
				UVar24.y = fVar17 + (((float)uVar21 + ((float)uVar23 - (float)uVar21) * fVar11) - fVar17) * fVar13;
				return UVar24;
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static List<ValueTuple<string, Vector3, float, float>> Spots(Transform root)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_ValueTuple_string__Vector3__float__float___o *this;
		System_Object_array *source;
		System_Func_MapRoom__bool__o **ppSVar4;
		UnityEngine_Object_o *pUVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		MethodInfo *extraout_x1;
		System_ValueTuple_string__Vector3__float__float__array *pSVar8;
		System_Func_MapRoom__bool__o *pSVar9;
		Wardraft_Dev_HeadRotationLightingSelfTest___c_o *pWVar10;
		Il2CppObject *pIVar11;
		UnityEngine_Vector3_o UVar12;
		System_ValueTuple_object__Vector3__float__float__o SStack_110;
		System_ValueTuple_object__Vector3__float__float__o SStack_f0;
		System_ValueTuple_object__Vector3__float__float__o SStack_d0;
		System_String_o *pSStack_b0;
		UnityEngine_Vector3_o aUStack_a8 [2];
		System_ValueTuple_object__Vector3__float__float__o SStack_90;

		this =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.ctor(this,  Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>__ctor__);
		if (root != null) {
			UVar12 = UnityEngine_Transform.TransformPoint(root,0.0,1.7,0.0);
			SStack_d0.Item2.x = 0.0;
			SStack_d0.Item2.y = 0.0;
			SStack_d0.Item1 = 0x0;
			SStack_d0.Item4 = 0.0;
			SStack_d0._28_4_ = 0;
			SStack_d0.Item2.z = 0.0;
			SStack_d0.Item3 = 0.0;
			System_ValueTuple<object,_Vector3,_float,_float>.ctor(&SStack_d0,"Yard centre, looking north",UVar12,0.0,0.0, Method_System_ValueTuple<string,_Vector3,_float,_float>__ctor__);
			pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_Add__;
			if (this !=  0x0) {
				aUStack_a8[0].x = SStack_d0.Item2.x;
				aUStack_a8[0].y = SStack_d0.Item2.y;
				pSStack_b0 = SStack_d0.Item1;
				aUStack_a8[1].y = SStack_d0.Item4;
				aUStack_a8[1].z = (float)SStack_d0._28_4_;
				aUStack_a8[0].z = SStack_d0.Item2.z;
				aUStack_a8[1].x = SStack_d0.Item3;
				pSVar8 = this._items;
				this._version = this._version + 1;
				if (pSVar8 != null) {
					uVar1 = this._size;
					if (uVar1 < (uint)pSVar8.Length) {
						this._size = uVar1 + 1;
						pSVar8[(int)uVar1].Item2.x = SStack_d0.Item2.x;
						pSVar8[(int)uVar1].Item2.y = SStack_d0.Item2.y;
						pSVar8[(int)uVar1].Item1 = SStack_d0.Item1;
						pSVar8[(int)uVar1].Item4 = SStack_d0.Item4;
						*(undefined4 *)&pSVar8[(int)uVar1].field_0x1c = SStack_d0._28_4_;
						*(undefined8 *)&pSVar8[(int)uVar1].Item2.z = SStack_d0._16_8_;
						func_0x026009b8(pSVar8.m_Items + (int)uVar1,0);
					}
					else {
						SStack_90.Item2.x = SStack_d0.Item2.x;
						SStack_90.Item2.y = SStack_d0.Item2.y;
						SStack_90.Item1 = SStack_d0.Item1;
						SStack_90.Item4 = SStack_d0.Item4;
						SStack_90._28_4_ = SStack_d0._28_4_;
						SStack_90.Item2.z = SStack_d0.Item2.z;
						SStack_90.Item3 = SStack_d0.Item3;
						System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.AddWithResize(this,&SStack_90, *(MethodInfo_34ACAB4 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					UVar12 = UnityEngine_Transform.TransformPoint(root,-40.0,23.8,-40.0);
					SStack_f0.Item2.x = 0.0;
					SStack_f0.Item2.y = 0.0;
					SStack_f0.Item1 = 0x0;
					SStack_f0.Item4 = 0.0;
					SStack_f0._28_4_ = 0;
					SStack_f0.Item2.z = 0.0;
					SStack_f0.Item3 = 0.0;
					System_ValueTuple<object,_Vector3,_float,_float>.ctor(&SStack_f0,"Watchtower_Tall cabin over the map (fog)",UVar12,45.0,12.0,  Method_System_ValueTuple<string,_Vector3,_float,_float>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_Add__;
					aUStack_a8[0].x = SStack_f0.Item2.x;
					aUStack_a8[0].y = SStack_f0.Item2.y;
					pSStack_b0 = SStack_f0.Item1;
					aUStack_a8[1].y = SStack_f0.Item4;
					aUStack_a8[1].z = (float)SStack_f0._28_4_;
					aUStack_a8[0].z = SStack_f0.Item2.z;
					aUStack_a8[1].x = SStack_f0.Item3;
					pSVar8 = this._items;
					this._version = this._version + 1;
					if (pSVar8 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pSVar8.Length) {
							this._size = uVar1 + 1;
							pSVar8[(int)uVar1].Item2.x = SStack_f0.Item2.x;
							pSVar8[(int)uVar1].Item2.y = SStack_f0.Item2.y;
							pSVar8[(int)uVar1].Item1 = SStack_f0.Item1;
							pSVar8[(int)uVar1].Item4 = SStack_f0.Item4;
							*(undefined4 *)&pSVar8[(int)uVar1].field_0x1c = SStack_f0._28_4_;
							*(undefined8 *)&pSVar8[(int)uVar1].Item2.z = SStack_f0._16_8_;
							func_0x026009b8(pSVar8.m_Items + (int)uVar1,0);
						}
						else {
							SStack_90.Item2.x = SStack_f0.Item2.x;
							SStack_90.Item2.y = SStack_f0.Item2.y;
							SStack_90.Item1 = SStack_f0.Item1;
							SStack_90.Item4 = SStack_f0.Item4;
							SStack_90._28_4_ = SStack_f0._28_4_;
							SStack_90.Item2.z = SStack_f0.Item2.z;
							SStack_90.Item3 = SStack_f0.Item3;
							System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.AddWithResize(this,&SStack_90, *(MethodInfo_34ACAB4 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						UVar12 = UnityEngine_Transform.TransformPoint(root,20.0,1.7,10.0);
						SStack_110.Item2.x = 0.0;
						SStack_110.Item2.y = 0.0;
						SStack_110.Item1 = 0x0;
						SStack_110.Item4 = 0.0;
						SStack_110._28_4_ = 0;
						SStack_110.Item2.z = 0.0;
						SStack_110.Item3 = 0.0;
						System_ValueTuple<object,_Vector3,_float,_float>.ctor(&SStack_110,"Yard, looking at the outer wall + forest",UVar12,90.0,-2.0,  Method_System_ValueTuple<string,_Vector3,_float,_float>__ctor__);
						pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_Add__;
						aUStack_a8[0].x = SStack_110.Item2.x;
						aUStack_a8[0].y = SStack_110.Item2.y;
						pSStack_b0 = SStack_110.Item1;
						aUStack_a8[1].y = SStack_110.Item4;
						aUStack_a8[1].z = (float)SStack_110._28_4_;
						aUStack_a8[0].z = SStack_110.Item2.z;
						aUStack_a8[1].x = SStack_110.Item3;
						pSVar8 = this._items;
						this._version = this._version + 1;
						if (pSVar8 != null) {
							uVar1 = this._size;
							if (uVar1 < (uint)pSVar8.Length) {
								this._size = uVar1 + 1;
								pSVar8[(int)uVar1].Item2.x = SStack_110.Item2.x;
								pSVar8[(int)uVar1].Item2.y = SStack_110.Item2.y;
								pSVar8[(int)uVar1].Item1 = SStack_110.Item1;
								pSVar8[(int)uVar1].Item4 = SStack_110.Item4;
								*(undefined4 *)&pSVar8[(int)uVar1].field_0x1c = SStack_110._28_4_;
								*(undefined8 *)&pSVar8[(int)uVar1].Item2.z = SStack_110._16_8_;
								func_0x026009b8(pSVar8.m_Items + (int)uVar1,0);
							}
							else {
								SStack_90.Item2.x = SStack_110.Item2.x;
								SStack_90.Item2.y = SStack_110.Item2.y;
								SStack_90.Item1 = SStack_110.Item1;
								SStack_90.Item4 = SStack_110.Item4;
								SStack_90._28_4_ = SStack_110._28_4_;
								SStack_90.Item2.z = SStack_110.Item2.z;
								SStack_90.Item3 = SStack_110.Item3;
								System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.AddWithResize(this,&SStack_90, *(MethodInfo_34ACAB4 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							source = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapRoom>__);
							if ((Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo);
							}
							pSVar9 = Wardraft_Dev_HeadRotationLightingSelfTest_<>c. __9__25_0;
							if (pSVar9 == null) {
								if ((Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo._2).cctor_finished == 0)
								{
									func_0x02600b6c(Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo);
								}
								pWVar10 = Wardraft_Dev_HeadRotationLightingSelfTest_<>c.__9;
								pSVar9 =  func_0x02600c80(System_Func<MapRoom,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar9,pWVar10, (longlong) Method_Wardraft_Dev_HeadRotationLightingSelfTest_<>c_<Spots>b__25_0__, 0x0);
								ppSVar4 = &Wardraft_Dev_HeadRotationLightingSelfTest_<>c. __9__25_0;
								*ppSVar4 = pSVar9;
								func_0x026009b8(ppSVar4,pSVar9);
							}
							pUVar5 =  System_Linq_Enumerable.FirstOrDefault<object>(source, pSVar9,  Method_System_Linq_Enumerable_FirstOrDefault<MapRoom>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (bVar3) {
								if (pUVar5 == null) goto LAB_029cb0c8;
								pIVar11 = pUVar5[1].m_CachedPtr;
								SStack_f0.Item1 = CONCAT44(SStack_f0.Item1._4_4_,*(undefined4 *)&pUVar5[1].monitor);
								pIVar6 = func_0x02600b74(Wardraft_Maps_RoomType_TypeInfo,&SStack_f0);
								pSVar7 = System_String.Format("Inside {0} ({1})",pIVar11,pIVar6);
								UVar12 = UnityEngine_Transform.TransformPoint(root,(*(float *)((long)&pUVar5[2].klass + 4) + *(float *)((long)&pUVar5[2].monitor + 4)) * 0.5, *(float *)((long)&pUVar5[2].m_CachedPtr + 4) + 1.7, (*(float *)&pUVar5[2].monitor + *(float *)&pUVar5[2].m_CachedPtr) * 0.5);
								SStack_d0.Item2.x = 0.0;
								SStack_d0.Item2.y = 0.0;
								SStack_d0.Item1 = 0x0;
								SStack_d0.Item4 = 0.0;
								SStack_d0._28_4_ = 0;
								SStack_d0.Item2.z = 0.0;
								SStack_d0.Item3 = 0.0;
								System_ValueTuple<object,_Vector3,_float,_float>.ctor(&SStack_d0,pSVar7,UVar12,0.0,5.0,  Method_System_ValueTuple<string,_Vector3,_float,_float>__ctor__);
								pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_Add__;
								aUStack_a8[0].x = SStack_d0.Item2.x;
								aUStack_a8[0].y = SStack_d0.Item2.y;
								pSStack_b0 = SStack_d0.Item1;
								aUStack_a8[1].y = SStack_d0.Item4;
								aUStack_a8[1].z = (float)SStack_d0._28_4_;
								aUStack_a8[0].z = SStack_d0.Item2.z;
								aUStack_a8[1].x = SStack_d0.Item3;
								pSVar8 = this._items;
								this._version = this._version + 1;
								if (pSVar8 == null) goto LAB_029cb0c8;
								uVar1 = this._size;
								if (uVar1 < (uint)pSVar8.Length) {
									this._size = uVar1 + 1;
									pSVar8[(int)uVar1].Item2.x = SStack_d0.Item2.x;
									pSVar8[(int)uVar1].Item2.y = SStack_d0.Item2.y;
									pSVar8[(int)uVar1].Item1 = SStack_d0.Item1;
									pSVar8[(int)uVar1].Item4 = SStack_d0.Item4;
									*(undefined4 *)&pSVar8[(int)uVar1].field_0x1c = SStack_d0._28_4_;
									*(undefined8 *)&pSVar8[(int)uVar1].Item2.z = SStack_d0._16_8_;
									func_0x026009b8(pSVar8.m_Items + (int)uVar1,0);
								}
								else {
									SStack_90.Item2.x = SStack_d0.Item2.x;
									SStack_90.Item2.y = SStack_d0.Item2.y;
									SStack_90.Item1 = SStack_d0.Item1;
									SStack_90.Item4 = SStack_d0.Item4;
									SStack_90._28_4_ = SStack_d0._28_4_;
									SStack_90.Item2.z = SStack_d0.Item2.z;
									SStack_90.Item3 = SStack_d0.Item3;
									System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.AddWithResize(this,&SStack_90, *(MethodInfo_34ACAB4 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
							if ((Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar9 = Wardraft_Dev_HeadRotationLightingSelfTest_<>c. __9__25_1;
							if (pSVar9 == null) {
								if ((Wardraft_Dev_HeadRotationLightingSelfTest_<>c_TypeInfo._2).cctor_finished == 0)
								{
									func_0x02600b6c();
								}
								pWVar10 = Wardraft_Dev_HeadRotationLightingSelfTest_<>c.__9;
								pSVar9 =  func_0x02600c80(System_Func<MapRoom,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(pSVar9,pWVar10, (longlong) Method_Wardraft_Dev_HeadRotationLightingSelfTest_<>c_<Spots>b__25_1__, 0x0);
								ppSVar4 = &Wardraft_Dev_HeadRotationLightingSelfTest_<>c. __9__25_1;
								*ppSVar4 = pSVar9;
								func_0x026009b8(ppSVar4,pSVar9);
							}
							pUVar5 =  System_Linq_Enumerable.FirstOrDefault<object>(source, pSVar9,  Method_System_Linq_Enumerable_FirstOrDefault<MapRoom>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (!bVar3) {
								return this;
							}
							if (pUVar5 != null) {
								pIVar11 = pUVar5[1].m_CachedPtr;
								SStack_f0.Item1 = CONCAT44(SStack_f0.Item1._4_4_,*(undefined4 *)&pUVar5[1].monitor);
								pIVar6 = func_0x02600b74(Wardraft_Maps_RoomType_TypeInfo,&SStack_f0);
								pSVar7 = System_String.Format("Inside {0} ({1})",pIVar11,pIVar6);
								UVar12 = UnityEngine_Transform.TransformPoint(root,(*(float *)((long)&pUVar5[2].klass + 4) + *(float *)((long)&pUVar5[2].monitor + 4)) * 0.5, *(float *)((long)&pUVar5[2].m_CachedPtr + 4) + 1.6, (*(float *)&pUVar5[2].monitor + *(float *)&pUVar5[2].m_CachedPtr) * 0.5);
								SStack_d0.Item2.x = 0.0;
								SStack_d0.Item2.y = 0.0;
								SStack_d0.Item1 = 0x0;
								SStack_d0.Item4 = 0.0;
								SStack_d0._28_4_ = 0;
								SStack_d0.Item2.z = 0.0;
								SStack_d0.Item3 = 0.0;
								System_ValueTuple<object,_Vector3,_float,_float>.ctor(&SStack_d0,pSVar7,UVar12,90.0,10.0,  Method_System_ValueTuple<string,_Vector3,_float,_float>__ctor__);
								pMVar2 = Method_System_Collections_Generic_List<ValueTuple<string,_Vector3,_float,_float>>_Add__;
								aUStack_a8[0].x = SStack_d0.Item2.x;
								aUStack_a8[0].y = SStack_d0.Item2.y;
								pSStack_b0 = SStack_d0.Item1;
								aUStack_a8[1].y = SStack_d0.Item4;
								aUStack_a8[1].z = (float)SStack_d0._28_4_;
								aUStack_a8[0].z = SStack_d0.Item2.z;
								aUStack_a8[1].x = SStack_d0.Item3;
								pSVar8 = this._items;
								this._version = this._version + 1;
								if (pSVar8 != null) {
									uVar1 = this._size;
									if (uVar1 < (uint)pSVar8.Length) {
										this._size = uVar1 + 1;
										pSVar8[(int)uVar1].Item2.x = SStack_d0.Item2.x;
										pSVar8[(int)uVar1].Item2.y = SStack_d0.Item2.y;
										pSVar8[(int)uVar1].Item1 = SStack_d0.Item1;
										pSVar8[(int)uVar1].Item4 = SStack_d0.Item4;
										*(undefined4 *)&pSVar8[(int)uVar1].field_0x1c = SStack_d0._28_4_;
										*(undefined8 *)&pSVar8[(int)uVar1].Item2.z = SStack_d0._16_8_;
										func_0x026009b8(pSVar8.m_Items + (int)uVar1,0);
										return this;
									}
									SStack_90.Item2.x = SStack_d0.Item2.x;
									SStack_90.Item2.y = SStack_d0.Item2.y;
									SStack_90.Item1 = SStack_d0.Item1;
									SStack_90.Item4 = SStack_d0.Item4;
									SStack_90._28_4_ = SStack_d0._28_4_;
									SStack_90.Item2.z = SStack_d0.Item2.z;
									SStack_90.Item3 = SStack_d0.Item3;
									System_Collections_Generic_List<ValueTuple<object,_Vector3,_float,_float>>.AddWithResize(this,&SStack_90, *(MethodInfo_34ACAB4 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									return this;
								}
							}
						}
					}
				}
			}
		}
		LAB_029cb0c8:
		ThrowNullReferenceException();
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HeadRotationLightingSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HeadRotationLightingSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HeadRotationLightingSelfTest_TypeInfo.static_fields;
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
}

