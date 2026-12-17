// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1471
{
	// Fields
	public GameObject[] walls; // 0x0
	public Vector3 aimPoint; // 0x8
	public Vector3 axis; // 0x14
}

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass28_0 // TypeDefIndex: 1472
{
	// Fields
	public ReticleEyeGate gate; // 0x0
	public Camera cam; // 0x8
	public RenderTexture rt; // 0x10
	public Texture2D tex; // 0x18
	public Vector3 centre; // 0x20
	public int probe; // 0x2C
	public Vector3 up; // 0x30
	public bool cross; // 0x3C
}

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass30_0 // TypeDefIndex: 1473
{
	// Fields
	public Camera cam; // 0x0
	public Vector3 eyeA; // 0x8
	public Vector3 centre; // 0x14
	public Vector3 up; // 0x20
	public Vector3 eyeB; // 0x2C
	public ReticleEyeGate gate; // 0x38
	public Material m; // 0x40
	public float redness; // 0x48
	public string tag; // 0x50
	public SightFixSelfTest <>4__this; // 0x58
}

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 1474
{
	// Fields
	public Camera cam; // 0x0
	public RenderTexture rt; // 0x8
	public Texture2D tex; // 0x10
}

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass35_0 // TypeDefIndex: 1475
{
	// Fields
	public Camera cam; // 0x0
	public Texture2D tex; // 0x8
}

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass36_0 // TypeDefIndex: 1476
{
	// Fields
	public Camera cam; // 0x0
	public Vector3 lensPos; // 0x8
	public Vector3 up; // 0x14
	public RenderTexture rt; // 0x20
	public Texture2D tex; // 0x28
}

// Namespace: 
[CompilerGenerated]
private struct SightFixSelfTest.<>c__DisplayClass37_0 // TypeDefIndex: 1477
{
	// Fields
	public int cy; // 0x0
	public int rpx; // 0x4
	public int cx; // 0x8
	public int W; // 0xC
	public int H; // 0x10
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<BrightnessCheck>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1478
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 axis; // 0x20
	public Vector3 up; // 0x2C
	public Vector3 lensPos; // 0x38
	public ScopeView scope; // 0x48
	public Transform eyeT; // 0x50
	private SightFixSelfTest.<>c__DisplayClass35_0 <>8__1; // 0x58
	public Vector3 right; // 0x68
	public SightFixSelfTest <>4__this; // 0x78
	public string tag; // 0x80
	private GameObject <wall>5__2; // 0x88
	private Material <mat>5__3; // 0x90
	private GameObject <camGo>5__4; // 0x98
	private RenderTexture <rt>5__5; // 0xA0
	private float <centred>5__6; // 0xA8
	private float <worstRatio>5__7; // 0xAC
	private float <centredEdge>5__8; // 0xB0
	private float <worstEdge>5__9; // 0xB4
	private string <detail>5__10; // 0xB8
	private float <R>5__11; // 0xC0
	private float[] <>7__wrap11; // 0xC8
	private int <>7__wrap12; // 0xD0
	private float <off>5__14; // 0xD4
	private Vector3 <eye>5__15; // 0xD8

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
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o *pUVar1;
		uint uVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Camera_o *pUVar6;
		UnityEngine_RenderTexture_o *__this_02;
		UnityEngine_Texture2D_o *pUVar7;
		UnityEngine_Texture2D_o **ppUVar8;
		System_Single_array *pSVar9;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_Single_array **ppSVar10;
		UnityEngine_Transform_o **ppUVar11;
		System_String_o *pSVar12;
		System_Object_array *args;
		long lVar13;
		Il2CppObject *pIVar14;
		MethodInfo *method_00;
		uint uVar15;
		UnityEngine_Vector3_StaticFields *pUVar16;
		Wardraft_Dev_SightFixSelfTest_o *__this_03;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o **ppUVar17;
		Wardraft_Dev_SightFixSelfTest___c__DisplayClass35_0_o *pWVar18;
		System_String_o **ppSVar19;
		System_Text_StringBuilder_o *__this_04;
		System_String_o *str0;
		int iVar20;
		UnityEngine_Material_o **ppUVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		undefined4 uVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		float fVar35;
		undefined8 uVar36;
		float fVar37;
		float fVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		float fVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		float fVar52;
		float fVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o position;
		UnityEngine_Color_o value_00;
		UnityEngine_Quaternion_o UVar56;
		float fStack_9c;
		float fStack_98;
		float fStack_94;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		iVar20 = this.__1__state;
		__this_03 = this.__4__this;
		if (iVar20 == 2) {
			pWVar18 = &this.__8__1;
			pUVar6 = pWVar18.cam;
			this.__1__state = -1;
			if (pUVar6 == null) goto LAB_02b1df84;
			pUVar5 = UnityEngine_Component.get_transform(pUVar6);
			fVar38 = (this._eye_5__15).x;
			fVar52 = (this._eye_5__15).y;
			fVar53 = (this._eye_5__15).z;
			UVar54 = this._eye_5__15;
			fVar26 = (this.lensPos).x;
			fVar35 = (this.lensPos).y;
			fVar37 = (this.lensPos).z;
			fVar26 = fVar26 - fVar38;
			fVar35 = fVar35 - fVar52;
			fVar37 = fVar37 - fVar53;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar38 = SQRT(fVar37 * fVar37 + fVar26 * fVar26 + fVar35 * fVar35);
			if (fVar38 <= 1e-05) {
				pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar26 = (pUVar16.zeroVector).x;
				fVar35 = (pUVar16.zeroVector).y;
				fVar37 = (pUVar16.zeroVector).z;
			}
			else {
				fVar26 = fVar26 / fVar38;
				fVar35 = fVar35 / fVar38;
				fVar37 = fVar37 / fVar38;
			}
			UVar55.y = fVar35;
			UVar55.x = fVar26;
			UVar55.z = fVar37;
			UVar56 = UnityEngine_Quaternion.LookRotation(UVar55,this.up);
			if (pUVar5 == null) goto LAB_02b1df84;
			UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar54,UVar56);
			pUVar6 = (this.__8__1).cam;
			if (pUVar6 == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_targetTexture(pUVar6,this._rt_5__5);
			pUVar6 = (this.__8__1).cam;
			if (pUVar6 == null) goto LAB_02b1df84;
			UnityEngine_Camera.Render(pUVar6);
			UnityEngine_RenderTexture.set_active(this._rt_5__5);
			pUVar7 = (this.__8__1).tex;
			if (pUVar7 == null) goto LAB_02b1df84;
			fVar26 = 0.0;
			UnityEngine_Texture2D.ReadPixels(pUVar7,(UnityEngine_Rect_o)(ZEXT816(0x4320000043200000) << 0x40),0,0);
			pUVar7 = (this.__8__1).tex;
			if (pUVar7 == null) goto LAB_02b1df84;
			UnityEngine_Texture2D.Apply(pUVar7);
			UnityEngine_RenderTexture.set_active(null);
			iVar20 = 0;
			do {
				uVar47 = (this.lensPos).x;
				uVar48 = (this.lensPos).y;
				fVar49 = (this.lensPos).z;
				uVar43 = (this.right).x;
				uVar44 = (this.right).y;
				fVar52 = (this.right).z;
				func_0x05699b70((float)iVar20 * 3.1415927 * 0.25 + 0.2,&fStack_90,&fStack_94);
				fVar37 = fStack_90;
				fVar35 = fStack_94;
				uVar39 = (this.up).x;
				uVar40 = (this.up).y;
				fVar53 = (this.up).z;
				fVar38 = this._R_5__11;
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar23 = (float)uVar48 + ((float)uVar44 * fVar35 + (float)uVar40 * fVar37) * fVar38 * 0.3;
				fVar35 = (float)Wardraft_Dev_SightFixSelfTest.<BrightnessCheck>g__Lum_35_0(CONCAT44(fVar23,(float)uVar47 + ((float)uVar43 * fVar35 + (float)uVar39 * fVar37) * fVar38 * 0.3),fVar23, fVar49 + fVar38 * (fVar35 * fVar52 + fVar37 * fVar53) * 0.3,pWVar18);
				iVar20 = iVar20 + 1;
				fVar26 = fVar26 + fVar35;
			} while (iVar20 != 8);
			iVar20 = 0;
			fVar35 = 9.0;
			do {
				uVar50 = (this.lensPos).x;
				uVar51 = (this.lensPos).y;
				fVar49 = (this.lensPos).z;
				uVar45 = (this.right).x;
				uVar46 = (this.right).y;
				fVar23 = (this.right).z;
				func_0x05699b70((float)iVar20 * 3.1415927 * 0.25 + 0.2,&fStack_98,&fStack_9c);
				fVar38 = fStack_98;
				fVar37 = fStack_9c;
				uVar41 = (this.up).x;
				uVar42 = (this.up).y;
				fVar53 = (this.up).z;
				fVar52 = this._R_5__11;
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar24 = (float)uVar51 + ((float)uVar46 * fVar37 + (float)uVar42 * fVar38) * fVar52 * 0.8;
				fVar37 = (float)Wardraft_Dev_SightFixSelfTest.<BrightnessCheck>g__Lum_35_0(CONCAT44(fVar24,(float)uVar50 + ((float)uVar45 * fVar37 + (float)uVar41 * fVar38) * fVar52 * 0.8),fVar24, fVar49 + fVar52 * (fVar37 * fVar23 + fVar38 * fVar53) * 0.8,pWVar18);
				iVar20 = iVar20 + 1;
				if (fVar37 <= fVar35) {
					fVar35 = fVar37;
				}
			} while (iVar20 != 8);
			fVar26 = fVar26 * 0.125;
			if (this._off_5__14 == 0.0) {
				this._centred_5__6 = fVar26;
				this._centredEdge_5__8 = fVar35;
			}
			else {
				fVar37 = fVar26 / this._centred_5__6;
				if (this._centred_5__6 <= 0.0001) {
					fVar37 = 0.0;
				}
				fVar38 = this._worstRatio_5__7;
				if (fVar37 <= this._worstRatio_5__7) {
					fVar38 = fVar37;
				}
				fVar37 = fVar35 / this._centredEdge_5__8;
				this._worstRatio_5__7 = fVar38;
				if (this._centredEdge_5__8 <= 0.0001) {
					fVar37 = 0.0;
				}
				fVar38 = this._worstEdge_5__9;
				if (fVar37 <= this._worstEdge_5__9) {
					fVar38 = fVar37;
				}
				this._worstEdge_5__9 = fVar38;
			}
			ppSVar19 = &this._detail_5__10;
			str0 = *ppSVar19;
			fStack_84 = this._off_5__14 * 1000.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_84);
			fStack_88 = fVar26;
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_88);
			fStack_8c = fVar35;
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_8c);
			pSVar12 = System_String.Format(" {0:F0}mm: middle {1:F2} edge {2:F2};",pIVar14,arg1,arg2);
			pSVar12 = System_String.Concat(str0,pSVar12);
			*ppSVar19 = pSVar12;
			func_0x026009b8(ppSVar19,pSVar12);
			iVar20 = this.__7__wrap12;
			(this._eye_5__15).z = 0.0;
			(this._eye_5__15).x = 0.0;
			(this._eye_5__15).y = 0.0;
			uVar15 = iVar20 + 1;
			this.__7__wrap12 = uVar15;
		}
		else {
			if (iVar20 == 1) {
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
			if (iVar20 != 0) {
				return false;
			}
			this.__1__state = -1;
			pUVar4 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar17 = &this._wall_5__2;
			*ppUVar17 = pUVar4;
			func_0x026009b8(ppUVar17,pUVar4);
			if (*ppUVar17 == null) goto LAB_02b1df84;
			UnityEngine_Object.set_name(*ppUVar17,"__BrightWall");
			shader = UnityEngine_Shader.Find("Unlit/Color");
			__this_00 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(__this_00,shader);
			if (__this_00 == null) goto LAB_02b1df84;
			value_00.b = 1.0;
			value_00.a = 1.0;
			value_00.r = 1.0;
			value_00.g = 1.0;
			UnityEngine_Material.set_color(__this_00,value_00);
			ppUVar21 = &this._mat_5__3;
			*ppUVar21 = __this_00;
			func_0x026009b8(ppUVar21,__this_00);
			if ((this._wall_5__2 == null) || (__this_01 =  UnityEngine_GameObject.GetComponent<object>(this._wall_5__2,  Method_UnityEngine_GameObject_GetComponent<Renderer>__), __this_01 == null)) goto LAB_02b1df84;
			UnityEngine_Renderer.set_sharedMaterial(__this_01,*ppUVar21);
			if (*ppUVar17 == null) goto LAB_02b1df84;
			pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar17);
			UVar56 = UnityEngine_Quaternion.LookRotation(this.axis,this.up);
			if (pUVar5 == null) goto LAB_02b1df84;
			UnityEngine_Transform.set_rotation(pUVar5,UVar56);
			if ((*ppUVar17 == null) || (pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar17), pUVar5 == null)) goto LAB_02b1df84;
			UVar54.z = 0.2;
			UVar54.x = 30.0;
			UVar54.y = 30.0;
			UnityEngine_Transform.set_localScale(pUVar5,UVar54);
			if ((*ppUVar17 == null) || (pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar17), pUVar5 == null)) goto LAB_02b1df84;
			uVar27 = (this.axis).x;
			uVar29 = (this.axis).y;
			uVar31 = (this.lensPos).x;
			uVar33 = (this.lensPos).y;
			uVar36 = NEON_fmov(0x41a00000,4);
			value.z = (this.lensPos).z + (this.axis).z * 20.0;
			value.x = (float)uVar31 + (float)uVar27 * (float)uVar36;
			value.y = (float)uVar33 + (float)uVar29 * (float)((ulong)uVar36 >> 0x20);
			UnityEngine_Transform.set_position(pUVar5,value);
			pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,"__EyeCam");
			ppUVar17 = &this._camGo_5__4;
			*ppUVar17 = pUVar4;
			func_0x026009b8(ppUVar17,pUVar4);
			if (*ppUVar17 == null) goto LAB_02b1df84;
			pUVar6 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar17, Method_UnityEngine_GameObject_AddComponent<Camera>__);
			pWVar18 = &this.__8__1;
			pWVar18.cam = pUVar6;
			func_0x026009b8(pWVar18,pUVar6);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Behaviour.set_enabled(pWVar18.cam,false);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_clearFlags(pWVar18.cam,2);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_backgroundColor(pWVar18.cam,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_nearClipPlane(pWVar18.cam,0.005);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_fieldOfView(pWVar18.cam,12.0);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_farClipPlane(pWVar18.cam,50.0);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_cullingMask(pWVar18.cam,-1);
			if (pWVar18.cam == null) goto LAB_02b1df84;
			UnityEngine_Camera.set_fieldOfView(pWVar18.cam,30.0);
			__this_02 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
			UnityEngine_RenderTexture.ctor(__this_02,0xa0,0xa0,0x10);
			this._rt_5__5 = __this_02;
			func_0x026009b8(&this._rt_5__5,__this_02);
			pUVar7 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			UnityEngine_Texture2D.ctor(pUVar7,0xa0,0xa0,3,false);
			ppUVar8 = &(this.__8__1).tex;
			*ppUVar8 = pUVar7;
			func_0x026009b8(ppUVar8,pUVar7);
			this._centredEdge_5__8 = -1.0;
			this._worstEdge_5__9 = 9.0;
			this._centred_5__6 = -1.0;
			this._worstRatio_5__7 = 9.0;
			this._detail_5__10 = "";
			func_0x026009b8(&this._detail_5__10);
			if (this.scope == null) goto LAB_02b1df84;
			this._R_5__11 = this.scope.lensRadius;
			pSVar9 = func_0x02600adc(float___TypeInfo,4);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar9, _Field_<PrivateImplementationDetails>_E15F11335E9B8A1021057088FA248D52B91C620643A7A670998D5D090B0E46BE);
			this.__7__wrap11 = pSVar9;
			func_0x026009b8(&this.__7__wrap11,pSVar9);
			uVar15 = 0;
			this.__7__wrap12 = 0;
		}
		ppSVar10 = &this.__7__wrap11;
		pSVar9 = *ppSVar10;
		if (pSVar9 != null) {
			uVar2 = (uint)pSVar9.Length;
			if ((int)uVar15 < (int)uVar2) {
				if (uVar2 <= uVar15) goto LAB_02b1df88;
				fVar38 = pSVar9[(int)uVar15];
				pUVar1 = &this.axis;
				uVar22 = pUVar1.x;
				uVar25 = pUVar1.y;
				fVar26 = (this.axis).z;
				UVar54 = *pUVar1;
				uVar32 = (this.lensPos).x;
				uVar34 = (this.lensPos).y;
				fVar37 = (this.lensPos).z;
				pUVar1 = &this.up;
				uVar28 = pUVar1.x;
				uVar30 = pUVar1.y;
				fVar35 = (this.up).z;
				UVar55 = *pUVar1;
				pUVar5 = this.eyeT;
				this._off_5__14 = fVar38;
				fVar52 = (float)uVar32 + (float)uVar22 * -0.07 + (float)uVar28 * fVar38;
				fVar53 = (float)uVar34 + (float)uVar25 * -0.07 + (float)uVar30 * fVar38;
				fVar26 = fVar37 + fVar26 * -0.07 + fVar38 * fVar35;
				position.y = fVar53;
				position.x = fVar52;
				(this._eye_5__15).x = fVar52;
				(this._eye_5__15).y = fVar53;
				(this._eye_5__15).z = fVar26;
				UVar56 = UnityEngine_Quaternion.LookRotation(UVar54,UVar55);
				if (pUVar5 != null) {
					position.z = fVar26;
					UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar56);
					pUVar5 = this.eyeT;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar11 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar11 = pUVar5;
					func_0x026009b8(ppUVar11,pUVar5);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			else {
				*ppSVar10 = 0x0;
				func_0x026009b8(ppSVar10,0);
				if (__this_03 != null) {
					__this_04 = __this_03.report;
					pSVar12 = System_String.Concat("        ",this.tag," lens brightness from the eye (off-axis mm : middle / darkest edge point at 0.8 R)", this._detail_5__10);
					if (__this_04 != null) {
						System_Text_StringBuilder.AppendLine(__this_04,pSVar12);
						if ((this._centred_5__6 <= 0.5) || (this._worstRatio_5__7 < 0.97)) {
							bVar3 = false;
						}
						else {
							bVar3 = 0.73 <= this._worstEdge_5__9;
						}
						args = func_0x02600adc(object___TypeInfo,4);
						if (args != null) {
							pSVar12 = this.tag;
							if ((pSVar12 != null) && (lVar13 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_02b1df8c:
								uVar36 = func_0x02600cac();
								FUN_02600b5c(uVar36,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pSVar12;
								func_0x026009b8(args.m_Items,pSVar12);
								fStack_84 = this._worstRatio_5__7;
								pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_84);
								if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b1df8c;
								if (1 < (uint)args.Length) {
									args[1] = pIVar14;
									func_0x026009b8(args.m_Items + 1,pIVar14);
									fStack_88 = this._worstEdge_5__9;
									pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_88);
									if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b1df8c;
									if (2 < (uint)args.Length) {
										args[2] = pIVar14;
										func_0x026009b8(args.m_Items + 2,pIVar14);
										fStack_8c = this._centred_5__6;
										pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_8c);
										if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b1df8c;
										if (3 < (uint)args.Length) {
											args[3] = pIVar14;
											func_0x026009b8(args.m_Items + 3,pIVar14);
											method_00 = 0x0;
											pSVar12 = System_String.Format("{0}: scope darkens off-axis (middle ratio {1:F2} (want ~1), edge ratio {2:F2} (want >= 0.75), centred {3:F2})",args);
											__this_03.checks = __this_03.checks + 1;
											if (!bVar3) {
												Wardraft_Dev_SightFixSelfTest.Fail(__this_03,pSVar12,method_00);
											}
											obj = this._wall_5__2;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(obj);
											UnityEngine_Object.Destroy(this._mat_5__3);
											UnityEngine_Object.Destroy(this._camGo_5__4);
											if (this._rt_5__5 != null) {
												UnityEngine_RenderTexture.Release(this._rt_5__5);
												UnityEngine_Object.Destroy((this.__8__1).tex);
												return false;
											}
											goto LAB_02b1df84;
										}
									}
								}
							}
		LAB_02b1df88:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02b1df84:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<BrightnessCheck>d__35_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<MagnificationCheck>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1479
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 lensPos; // 0x20
	public Vector3 axis; // 0x2C
	public Vector3 up; // 0x38
	public Transform eyeT; // 0x48
	public ScopeView scope; // 0x50
	public SightFixSelfTest <>4__this; // 0x58
	public string tag; // 0x60
	private GameObject <target>5__2; // 0x68
	private Material <mat>5__3; // 0x70
	private string <detail>5__4; // 0x78
	private float <worst>5__5; // 0x80
	private Texture2D <tex>5__6; // 0x88
	private float[] <>7__wrap6; // 0x90
	private int <>7__wrap7; // 0x98
	private float <relief>5__9; // 0x9C
	private Camera <cam>5__10; // 0xA0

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
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		uint uVar2;
		undefined1 auVar3 [16];
		bool bVar4;
		int iVar5;
		int iVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		int iVar9;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Camera_o *pUVar11;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Transform_o *pUVar12;
		Il2CppObject *pIVar13;
		Il2CppObject *arg1;
		System_String_o *pSVar14;
		System_Single_array **ppSVar15;
		UnityEngine_Transform_o **ppUVar16;
		System_Object_array *args;
		long lVar17;
		undefined8 uVar18;
		MethodInfo *method_00;
		uint uVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		UnityEngine_Texture2D_o *pUVar21;
		System_String_o **ppSVar22;
		System_Single_array *pSVar23;
		Wardraft_Dev_SightFixSelfTest_o *__this_02;
		UnityEngine_Object_o *pUVar24;
		UnityEngine_GameObject_o **ppUVar25;
		UnityEngine_Camera_o **ppUVar26;
		System_Text_StringBuilder_o *__this_03;
		UnityEngine_Material_o **ppUVar27;
		System_String_o *pSVar28;
		int iVar29;
		int iVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Color_o UVar39;
		UnityEngine_Quaternion_o UVar40;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pUVar10 = UnityEngine_GameObject.CreatePrimitive(5);
			ppUVar25 = &this._target_5__2;
			*ppUVar25 = pUVar10;
			func_0x026009b8(ppUVar25,pUVar10);
			if (*ppUVar25 == null) goto code_r0x02b1ec64;
			UnityEngine_Object.set_name(*ppUVar25,"__MagTarget");
			if (*ppUVar25 == null) goto code_r0x02b1ec64;
			pUVar24 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar25,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar24);
			shader = UnityEngine_Shader.Find("Unlit/Color");
			__this_00 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(__this_00,shader);
			if (__this_00 == null) goto code_r0x02b1ec64;
			UVar39.b = 0.0;
			UVar39.a = 1.0;
			UVar39.r = 1.0;
			UVar39.g = 0.0;
			UnityEngine_Material.set_color(__this_00,UVar39);
			ppUVar27 = &this._mat_5__3;
			*ppUVar27 = __this_00;
			func_0x026009b8(ppUVar27,__this_00);
			if ((this._target_5__2 == null) || (__this_01 =  UnityEngine_GameObject.GetComponent<object>(this._target_5__2,  Method_UnityEngine_GameObject_GetComponent<Renderer>__), __this_01 == null)) goto code_r0x02b1ec64;
			UnityEngine_Renderer.set_sharedMaterial(__this_01,*ppUVar27);
			if (*ppUVar25 == null) goto code_r0x02b1ec64;
			pUVar12 = UnityEngine_GameObject.get_transform(*ppUVar25);
			fVar36 = (this.lensPos).z;
			fVar31 = (this.axis).x;
			fVar32 = (this.axis).y;
			fVar33 = (this.axis).z;
			fVar34 = (this.lensPos).x;
			fVar35 = (this.lensPos).y;
			UVar40 = UnityEngine_Quaternion.LookRotation(this.axis,this.up);
			if (pUVar12 == null) goto code_r0x02b1ec64;
			position.z = fVar36 + fVar33 * 30.0;
			position.y = fVar35 + fVar32 * 30.0;
			position.x = fVar34 + fVar31 * 30.0;
			UnityEngine_Transform.SetPositionAndRotation(pUVar12,position,UVar40);
			if (*ppUVar25 == null) goto code_r0x02b1ec64;
			pUVar12 = UnityEngine_GameObject.get_transform(*ppUVar25);
			if (pUVar12 == null) goto code_r0x02b1ec64;
			pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
			value_00.z = (pUVar20.oneVector).z * 0.5;
			value_00.y = (pUVar20.oneVector).y * 0.5;
			value_00.x = (pUVar20.oneVector).x * 0.5;
			UnityEngine_Transform.set_localScale(pUVar12,value_00);
			this._detail_5__4 = "";
			func_0x026009b8();
			this._worst_5__5 = 0.0;
			pUVar21 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			FUN_0544d344(pUVar21,1,1,0);
			this._tex_5__6 = pUVar21;
			func_0x026009b8(&this._tex_5__6,pUVar21);
			pSVar23 = func_0x02600adc(float___TypeInfo,4);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar23, _Field_<PrivateImplementationDetails>_DBD8D3F2C67AC88A3B52D8B3F0D680ABE636AA765BA26403E5F35440EA1B8F97);
			this.__7__wrap6 = pSVar23;
			func_0x026009b8(&this.__7__wrap6,pSVar23);
			uVar19 = 0;
			this.__7__wrap7 = 0;
			goto code_r0x02b1e91c;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 2;
		code_r0x02b1e518:
			this.__1__state = iVar5;
			return true;
		case 2:
			this.__1__state = -1;
			if (this.scope == null) goto code_r0x02b1ec64;
			ppUVar26 = &this._cam_5__10;
			*ppUVar26 = this.scope.cam;
			func_0x026009b8(ppUVar26);
			pUVar11 = *ppUVar26;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
			if (!bVar4) {
				if (this.scope == null) goto code_r0x02b1ec64;
				if (this.scope._Active_k__BackingField != false) {
					if (*ppUVar26 != null) {
						fVar31 = UnityEngine_Camera.get_fieldOfView(*ppUVar26);
						fVar31 = (float)func_0x05699b60(fVar31 * 0.4 * 0.5 * 0.017453292);
						if (this._target_5__2 != null) {
							pUVar12 = UnityEngine_GameObject.get_transform(this._target_5__2);
							if (pUVar12 != null) {
								fVar31 = fVar31 * 60.0;
								pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
								UVar38.z = fVar31 * (pUVar20.oneVector).z;
								UVar38.y = fVar31 * (pUVar20.oneVector).y;
								UVar38.x = fVar31 * (pUVar20.oneVector).x;
								UnityEngine_Transform.set_localScale(pUVar12,UVar38);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar5 = 3;
								goto code_r0x02b1e518;
							}
						}
					}
					goto code_r0x02b1ec64;
				}
			}
			pSVar28 = this.tag;
			fStack_84 = this._relief_5__9 * 100.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_84);
			ppSVar22 = &"{0}: scope off for an eye {1:F0} cm back";
		code_r0x02b1e8e8:
			pSVar28 = System_String.Format(*ppSVar22,pSVar28,pIVar13);
			if (__this_02 == null) goto code_r0x02b1ec64;
			Wardraft_Dev_SightFixSelfTest.Fail(__this_02,pSVar28,pIVar13);
			break;
		case 3:
			pUVar11 = this._cam_5__10;
			this.__1__state = -1;
			if (pUVar11 == null) goto code_r0x02b1ec64;
			value = UnityEngine_Camera.get_targetTexture(pUVar11);
			pUVar21 = this._tex_5__6;
			if ((pUVar21 == null) || (iVar5 = (*(pUVar21.klass.vtable)._4_get_width.methodPtr) (pUVar21,(pUVar21.klass.vtable)._4_get_width.method), value == null)) goto code_r0x02b1ec64;
			iVar6 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
			if (iVar5 != iVar6) {
				pUVar21 = this._tex_5__6;
				uVar7 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
				uVar8 = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
				if (pUVar21 == null) goto code_r0x02b1ec64;
				FUN_0544d824(pUVar21,uVar7,uVar8,0);
			}
			UnityEngine_RenderTexture.set_active(value);
			pUVar21 = this._tex_5__6;
			iVar5 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
			iVar6 = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
			if (pUVar21 == null) goto code_r0x02b1ec64;
			auVar3._4_4_ = (float)iVar6;
			auVar3._0_4_ = (float)iVar5;
			auVar3._8_8_ = 0;
			UnityEngine_Texture2D.ReadPixels(pUVar21,(UnityEngine_Rect_o)(auVar3 << 0x40),0,0);
			if (this._tex_5__6 == null) goto code_r0x02b1ec64;
			UnityEngine_Texture2D.Apply(this._tex_5__6);
			UnityEngine_RenderTexture.set_active(null);
			iVar5 = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
			if (iVar5 < 0) {
				iVar5 = iVar5 + 1;
			}
			iVar6 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
			if (iVar6 < 1) {
		code_r0x02b1e8b4:
				pSVar28 = this.tag;
				fStack_84 = this._relief_5__9 * 100.0;
				pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_84);
				ppSVar22 = &"{0}: the target is not in the scope picture (eye {1:F0} cm)";
				goto code_r0x02b1e8e8;
			}
			iVar6 = 0;
			iVar30 = -1;
			iVar29 = -1;
			do {
				if (this._tex_5__6 == null) goto code_r0x02b1ec64;
				UVar39 = UnityEngine_Texture2D.GetPixel(this._tex_5__6,iVar6,iVar5 >> 1);
				iVar1 = iVar29;
				if (iVar29 < 0) {
					iVar1 = iVar6;
				}
				iVar9 = iVar6;
				if (0.35 <= UVar39.b || (UVar39.r <= 0.5 || 0.35 <= UVar39.g)) {
					iVar1 = iVar29;
					iVar9 = iVar30;
				}
				iVar30 = iVar9;
				iVar6 = iVar6 + 1;
				iVar9 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
				iVar29 = iVar1;
			} while (iVar6 < iVar9);
			if (iVar1 < 0) goto code_r0x02b1e8b4;
			iVar5 = (*(value.klass.vtable)._4_get_width.methodPtr) (value,(value.klass.vtable)._4_get_width.method);
			if ((this.scope == null) || (this.eyeT == null)) goto code_r0x02b1ec64;
			fVar31 = this.scope.lensRadius;
			fVar34 = (this.lensPos).y;
			fVar33 = (this.lensPos).z;
			fVar35 = (this.lensPos).x;
			fVar32 = (float)((iVar30 - iVar1) + 1) / (float)iVar5;
			UVar38 = UnityEngine_Transform.get_position(this.eyeT);
			fVar33 = (fVar33 - UVar38.z) * (this.axis).z + (this.axis).x * (fVar35 - UVar38.x) + (fVar34 - UVar38.y) * (this.axis).y;
			fVar31 = (float)func_0x05699be0(((fVar32 + fVar32) * fVar31 * 0.5) / fVar33);
			if ((this._target_5__2 == null) || (pUVar12 = UnityEngine_GameObject.get_transform(this._target_5__2), pUVar12 == null)) goto code_r0x02b1ec64;
			UVar38 = UnityEngine_Transform.get_localScale(pUVar12);
			fVar32 = (float)func_0x05699be0((UVar38.x * 0.5) / (fVar33 + 30.0));
			if (this.scope == null) goto code_r0x02b1ec64;
			ppSVar22 = &this._detail_5__4;
			pSVar28 = *ppSVar22;
			fVar33 = (fVar31 + fVar31) / (fVar32 + fVar32);
			fVar32 = ABS(fVar33 / this.scope.magnification + -1.0);
			fVar31 = this._worst_5__5;
			if (this._worst_5__5 <= fVar32) {
				fVar31 = fVar32;
			}
			this._worst_5__5 = fVar31;
			fStack_84 = this._relief_5__9 * 100.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_84);
			fStack_88 = fVar33;
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_88);
			pSVar14 = System_String.Format(" {0:F0}cm:{1:F2}x",pIVar13,arg1);
			pSVar28 = System_String.Concat(pSVar28,pSVar14);
			*ppSVar22 = pSVar28;
			func_0x026009b8(ppSVar22,pSVar28);
			this._cam_5__10 = 0x0;
			func_0x026009b8(&this._cam_5__10,0);
		}
		uVar19 = this.__7__wrap7 + 1;
		this.__7__wrap7 = uVar19;
		code_r0x02b1e91c:
		ppSVar15 = &this.__7__wrap6;
		pSVar23 = *ppSVar15;
		if (pSVar23 != null) {
			uVar2 = (uint)pSVar23.Length;
			if ((int)uVar19 < (int)uVar2) {
				if (uVar2 <= uVar19) goto code_r0x02b1ec68;
				fVar36 = (this.lensPos).z;
				fVar31 = (this.axis).x;
				fVar32 = (this.axis).y;
				fVar33 = (this.axis).z;
				fVar37 = pSVar23[(int)uVar19];
				pUVar12 = this.eyeT;
				fVar34 = (this.lensPos).x;
				fVar35 = (this.lensPos).y;
				this._relief_5__9 = fVar37;
				UVar40 = UnityEngine_Quaternion.LookRotation(this.axis,this.up);
				if (pUVar12 != null) {
					position_00.z = fVar36 - fVar37 * fVar33;
					position_00.y = fVar35 - fVar37 * fVar32;
					position_00.x = fVar34 - fVar37 * fVar31;
					UnityEngine_Transform.SetPositionAndRotation(pUVar12,position_00,UVar40);
					pUVar12 = this.eyeT;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar16 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar16 = pUVar12;
					func_0x026009b8(ppUVar16,pUVar12);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			else {
				*ppSVar15 = 0x0;
				func_0x026009b8(ppSVar15,0);
				if ((__this_02 != null) && (this.scope != null)) {
					__this_03 = __this_02.report;
					pSVar28 = this._detail_5__4;
					pSVar14 = this.tag;
					fStack_84 = this.scope.magnification;
					pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_84);
					pSVar28 = System_String.Format("        {0} measured magnification (eye relief : zoom){1} (nominal {2:F1}x)",pSVar14,pSVar28, pIVar13);
					if (__this_03 != null) {
						System_Text_StringBuilder.AppendLine(__this_03,pSVar28);
						fVar31 = this._worst_5__5;
						args = func_0x02600adc(object___TypeInfo,4);
						if (args != null) {
							pSVar28 = this.tag;
							if ((pSVar28 != null) && (lVar17 = func_0x02600b70(pSVar28,(((args.obj).klass)._1).element_class), lVar17 == 0)) {
		code_r0x02b1ec6c:
								uVar18 = func_0x02600cac();
								FUN_02600b5c(uVar18,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pSVar28;
								func_0x026009b8(args.m_Items,pSVar28);
								fStack_88 = this._worst_5__5 * 100.0;
								pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
								if ((pIVar13 != null) && (lVar17 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b1ec6c;
								if (1 < (uint)args.Length) {
									args[1] = pIVar13;
									func_0x026009b8(args.m_Items + 1,pIVar13);
									pSVar28 = this._detail_5__4;
									if ((pSVar28 != null) && (lVar17 = func_0x02600b70(pSVar28,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b1ec6c;
									if (2 < (uint)args.Length) {
										args[2] = pSVar28;
										func_0x026009b8(args.m_Items + 2,pSVar28);
										if (this.scope == null) goto code_r0x02b1ec64;
										fStack_8c = this.scope.magnification;
										pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_8c);
										if ((pIVar13 != null) && (lVar17 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02b1ec6c;
										if (3 < (uint)args.Length) {
											args[3] = pIVar13;
											func_0x026009b8(args.m_Items + 3,pIVar13);
											method_00 = 0x0;
											pSVar28 = System_String.Format("{0}: magnification off by {1:F1}% (measured{2}, nominal {3:F1}x)",args);
											__this_02.checks = __this_02.checks + 1;
											if (0.04 < fVar31) {
												Wardraft_Dev_SightFixSelfTest.Fail(__this_02,pSVar28,method_00);
											}
											pUVar24 = this._target_5__2;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(pUVar24);
											UnityEngine_Object.Destroy(this._mat_5__3);
											UnityEngine_Object.Destroy(this._tex_5__6);
											return false;
										}
									}
								}
							}
		code_r0x02b1ec68:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		code_r0x02b1ec64:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<MagnificationCheck>d__31_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<NakedMatch>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1480
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SightFixSelfTest <>4__this; // 0x20
	public string key; // 0x28
	public AttachmentId optic; // 0x30
	private MapDefinition <map>5__2; // 0x38
	private PlayableArea <area>5__3; // 0x40
	private GameObject <holder>5__4; // 0x60
	private GameObject <go>5__5; // 0x68
	private Gun <gun>5__6; // 0x70
	private GunAttachments <att>5__7; // 0x78
	private ScopeView <scope>5__8; // 0x80
	private Transform <eyeT>5__9; // 0x88
	private float <tDist>5__10; // 0x90
	private GameObject <target>5__11; // 0x98
	private Material <tMat>5__12; // 0xA0
	private int <f>5__13; // 0xA8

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
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		byte bVar2;
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		Wardraft_Weapons_SightEye_c *pWVar5;
		bool bVar6;
		Wardraft_Weapons_Attachments_Loadout_o l;
		int iVar7;
		int height;
		UnityEngine_RenderTexture_o *pUVar8;
		System_String_o *pSVar9;
		UnityEngine_Transform_o **ppUVar10;
		UnityEngine_Object_o *pUVar11;
		Wardraft_Weapons_Gun_o *pWVar12;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar13;
		UnityEngine_Transform_o **ppUVar14;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *__this_00;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_01;
		System_Type_o *pSVar15;
		UnityEngine_Texture2D_o *__this_02;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_GameObject_o *pUVar16;
		UnityEngine_Camera_o *__this_03;
		UnityEngine_Camera_o *other;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_Transform_o *pUVar18;
		System_Collections_Generic_List_object__o *__this_04;
		System_Object_array *pSVar19;
		UnityEngine_Texture2D_o *__this_05;
		long lVar20;
		Il2CppObject *pIVar21;
		UnityEngine_Plane_array *planes;
		UnityEngine_LOD_array *pUVar22;
		UnityEngine_Texture2D_o *__this_06;
		UnityEngine_Color_array *pUVar23;
		System_Byte_array *bytes;
		undefined8 uVar24;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar25;
		System_String_o **ppSVar26;
		System_Object_array *pSVar27;
		UnityEngine_Vector3_StaticFields *pUVar28;
		ulong uVar29;
		Wardraft_Weapons_SightEye_StaticFields *pWVar30;
		Wardraft_Weapons_Gun_o **ppWVar31;
		UnityEngine_GameObject_o **ppUVar32;
		Wardraft_Maps_MapDefinition_o **ppWVar33;
		Wardraft_Weapons_ScopeView_o **ppWVar34;
		Wardraft_Weapons_ScopeView_o *pWVar35;
		Wardraft_Weapons_GunRecoil_o *pWVar36;
		UnityEngine_Material_o **ppUVar37;
		UnityEngine_GameObject_o **ppUVar38;
		int iVar39;
		uint uVar40;
		Wardraft_Maps_MapDefinition_o *pWVar41;
		Wardraft_Weapons_Attachments_GunAttachments_o **ppWVar42;
		System_String_o *pSVar43;
		int x;
		UnityEngine_Rigidbody_o *__this_07;
		uint uVar44;
		UnityEngine_Camera_o *pUVar45;
		UnityEngine_Renderer_o *pUVar46;
		ulong uVar47;
		int iVar48;
		Wardraft_Dev_SightFixSelfTest_o *__this_08;
		UnityEngine_Component_o *__this_09;
		System_Text_StringBuilder_o *pSVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		double dVar54;
		undefined1 auVar55 [8];
		float fVar56;
		float fVar57;
		float fVar58;
		undefined4 uVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		undefined4 uVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		float fVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		double dVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		float fVar75;
		float fVar76;
		float fVar77;
		float fVar78;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o UVar79;
		UnityEngine_Vector3_o UVar80;
		UnityEngine_Vector3_o UVar81;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o UVar82;
		UnityEngine_Color_o UVar83;
		UnityEngine_Color_o UVar84;
		UnityEngine_Vector3_o direction;
		UnityEngine_Bounds_o UStack_1b0;
		float fStack_198;
		float fStack_194;
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		float fStack_180;
		float fStack_17c;
		float fStack_178;
		float fStack_174;
		float fStack_170;
		float fStack_16c;
		undefined1 auStack_168 [8];
		undefined8 uStack_160;
		float fStack_158;
		float fStack_154;
		System_Nullable_Vector3__o SStack_150;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		UnityEngine_Transform_o *pUStack_128;
		byte abStack_11c [4];
		UnityEngine_Vector3_o UStack_118;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_108 [4];
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_Vector3_o UStack_c8;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		int iStack_a8;

		uStack_b8 = 0;
		uStack_b0 = 0;
		iStack_a8 = 0;
		UStack_c8.z = 0.0;
		UStack_c8.x = 0.0;
		UStack_c8.y = 0.0;
		aWStack_108[0].code = 0;
		UStack_118.z = 0.0;
		UStack_118.x = 0.0;
		UStack_118.y = 0.0;
		abStack_11c[0] = 0;
		SStack_140._current = 0x0;
		pUStack_128 = 0x0;
		SStack_140._list = 0x0;
		SStack_140._index = 0;
		SStack_140._version = 0;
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
		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_08 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			ppWVar33 = &this._map_5__2;
			*ppWVar33 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar33);
			pWVar41 = *ppWVar33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar41,null);
			if (!bVar6) {
				pUVar45 = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar45,null);
				if (!bVar6) {
					pWVar41 = *ppWVar33;
					if (pWVar41 != null) {
						fVar61 = (pWVar41.area).ceiling;
						fVar64 = (pWVar41.area).tolerance;
						uVar24 = *(undefined8 *)&(pWVar41.area).size.y;
						fVar50 = (pWVar41.area).center.x;
						fVar74 = (pWVar41.area).center.y;
						*(undefined8 *)&(this._area_5__3).center.z = *(undefined8 *)&(pWVar41.area).center.z;
						(this._area_5__3).center.x = fVar50;
						(this._area_5__3).center.y = fVar74;
						(this._area_5__3).ceiling = fVar61;
						(this._area_5__3).tolerance = fVar64;
						*(undefined8 *)&(this._area_5__3).size.y = uVar24;
						__this_01 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Inequality(__this_01,null);
						pUVar11 = 0x0;
						if (bVar6) {
							if (__this_01 == null) goto code_r0x02b220c0;
							iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_01,this.key);
							pUVar11 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_01,iVar7);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar11,null);
						if (bVar6) {
							pSVar43 = ": prefab missing";
							pSVar9 = System_String.Concat("N ",this.key,": prefab missing");
							if (__this_08 != null) {
								Wardraft_Dev_SightFixSelfTest.Fail(__this_08,pSVar9,pSVar43);
								return false;
							}
						}
						else {
							pSVar43 = System_String.Concat("__Naked_",this.key);
							pUVar16 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar16,pSVar43);
							ppUVar32 = &this._holder_5__4;
							*ppUVar32 = pUVar16;
							func_0x026009b8(ppUVar32,pUVar16);
							if (*ppUVar32 != null) {
								UnityEngine_GameObject.SetActive(*ppUVar32,false);
								if (*ppUVar32 != null) {
									pUVar17 = UnityEngine_GameObject.get_transform(*ppUVar32);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									pUVar16 =  UnityEngine_Object.Instantiate<object>(pUVar11,pUVar17,  Method_UnityEngine_Object_Instantiate<GameObject>__);
									ppUVar38 = &this._go_5__5;
									*ppUVar38 = pUVar16;
									func_0x026009b8(ppUVar38,pUVar16);
									if ((*ppUVar38 != null) && (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar38,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar19 != null)) {
										uVar1 = (uint)pSVar19.Length;
										if (0 < (int)uVar1) {
											uVar44 = 0;
											do {
												if (uVar1 <= uVar44) goto code_r0x02b21fc4;
												pUVar11 = pSVar19[(int)uVar44];
												if ((pUVar11 == null) || (pSVar15 = System_Object.GetType(pUVar11), pSVar15 == null)) goto code_r0x02b220c0;
												lVar20 = (*(pSVar15.klass.vtable)._24_unknown.methodPtr) (pSVar15,(pSVar15.klass.vtable)._24_unknown.method);
												if (lVar20 != 0) {
													pSVar15 = System_Object.GetType(pUVar11);
													if ((pSVar15 == null) || (pSVar43 =  (*(pSVar15.klass.vtable)._24_unknown.methodPtr) (pSVar15,(pSVar15.klass.vtable)._24_unknown.method), pSVar43 == null)) goto code_r0x02b220c0;
													bVar6 = System_String.StartsWith(pSVar43,"Wardraft.Network");
													if (bVar6) {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														UnityEngine_Object.DestroyImmediate(pUVar11);
													}
												}
												uVar1 = (uint)pSVar19.Length;
												uVar44 = uVar44 + 1;
											} while ((int)uVar44 < (int)uVar1);
										}
										if ((*ppUVar38 != null) && (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar38,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pSVar19 != null)) {
											uVar1 = (uint)pSVar19.Length;
											if (0 < (int)uVar1) {
												uVar44 = 0;
												do {
													if (uVar1 <= uVar44) goto code_r0x02b21fc4;
													__this_07 = pSVar19[(int)uVar44];
													if (__this_07 == null) goto code_r0x02b220c0;
													UnityEngine_Rigidbody.set_isKinematic(__this_07,true);
													UnityEngine_Rigidbody.set_useGravity(__this_07,false);
													UnityEngine_Rigidbody.set_interpolation(__this_07,0);
													uVar1 = (uint)pSVar19.Length;
													uVar44 = uVar44 + 1;
												} while ((int)uVar44 < (int)uVar1);
											}
											if ((*ppUVar38 != null) && (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar38,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar19 != null)) {
												uVar1 = (uint)pSVar19.Length;
												if (0 < (int)uVar1) {
													uVar44 = 0;
													do {
														if (uVar1 <= uVar44) goto code_r0x02b21fc4;
														if (pSVar19[(int)uVar44] == null) goto code_r0x02b220c0;
														UnityEngine_Collider.set_enabled(pSVar19[(int)uVar44],false);
														uVar1 = (uint)pSVar19.Length;
														uVar44 = uVar44 + 1;
													} while ((int)uVar44 < (int)uVar1);
												}
												if (*ppUVar32 != null) {
													UnityEngine_GameObject.SetActive(*ppUVar32,true);
													this.__2__current = 0x0;
													func_0x026009b8(&this.__2__current,0);
													this.__1__state = 1;
													return true;
												}
											}
										}
									}
								}
							}
						}
					}
					goto code_r0x02b220c0;
				}
			}
			if (__this_08 != null) {
				pSVar49 = __this_08.report;
				pSVar43 = System_String.Concat("        N ",this.key,": skipped (no map / no head camera)");
				if (pSVar49 != null) {
					System_Text_StringBuilder.AppendLine(pSVar49,pSVar43);
					return false;
				}
			}
			goto code_r0x02b220c0;
		case 1:
			this.__1__state = -1;
			if (this._go_5__5 == null) goto code_r0x02b220c0;
			pWVar12 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__5, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			ppWVar31 = &this._gun_5__6;
			*ppWVar31 = pWVar12;
			func_0x026009b8(ppWVar31,pWVar12);
			if (this._go_5__5 == null) goto code_r0x02b220c0;
			pWVar13 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__5,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			ppWVar42 = &this._att_5__7;
			*ppWVar42 = pWVar13;
			func_0x026009b8(ppWVar42,pWVar13);
			pWVar13 = *ppWVar42;
			bVar2 = this.optic;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			l.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if (bVar2 != 0) {
				aWStack_108[0].code = l.code;
				l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_108,0,this.optic);
			}
			if (pWVar13 == null) goto code_r0x02b220c0;
			Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar13,l);
			pWVar12 = *ppWVar31;
			if (pWVar12 == null) goto code_r0x02b220c0;
			pWVar12.TestEyeAim = true;
			pWVar36 = pWVar12.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar6) {
				if ((*ppWVar31 == null) || (pWVar36 = (*ppWVar31).recoil, pWVar36 == null)) goto code_r0x02b220c0;
				UnityEngine_Behaviour.set_enabled(pWVar36,false);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 2;
			goto code_r0x02b1fd7c;
		case 2:
			this.__1__state = -1;
			if (this._go_5__5 == null) goto code_r0x02b220c0;
			pWVar35 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
			ppWVar34 = &this._scope_5__8;
			*ppWVar34 = pWVar35;
			func_0x026009b8(ppWVar34,pWVar35);
			if (this._att_5__7 == null) goto code_r0x02b220c0;
			pUVar11 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(this._att_5__7,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (bVar6) {
				if ((pUVar11 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(pUVar11), pUVar17 == null)) goto code_r0x02b220c0;
				ppSVar26 = &"Lens";
			}
			else {
				if ((this._go_5__5 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar17 == null)) goto code_r0x02b220c0;
				ppSVar26 = &"ScopeLens";
			}
			pUVar17 = UnityEngine_Transform.Find(pUVar17,*ppSVar26);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Equality(pUVar17,null);
			if (bVar6) {
				pWVar35 = *ppWVar34;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar35,null);
				pUVar17 = 0x0;
				if (bVar6) {
					if (*ppWVar34 == null) goto code_r0x02b220c0;
					pUVar17 = UnityEngine_Component.get_transform(*ppWVar34);
				}
			}
			if (this._gun_5__6 == null) goto code_r0x02b220c0;
			Wardraft_Weapons_Gun.SightLine(this._gun_5__6,&UStack_118,&UStack_c8,abStack_11c,&pUStack_128);
			fVar61 = Wardraft_Maps_PlayableArea.get_MinX(&this._area_5__3);
			fVar64 = (this._area_5__3).groundY;
			fVar50 = (this._area_5__3).center.z;
			fVar68 = fVar50 + 3.0;
			fVar76 = fVar64 + 1.7;
			fVar74 = ((this._area_5__3).center.x + 10.0) - (fVar61 + 6.0);
			fVar50 = fVar50 - fVar68;
			fVar64 = (fVar64 + 1.2) - fVar76;
			UStack_118.y = fVar64;
			UStack_118.x = fVar74;
			UStack_118.z = fVar50;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar72 = SQRT(fVar50 * fVar50 + fVar64 * fVar64 + fVar74 * fVar74);
			if (fVar72 <= 1e-05) {
				pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar74 = (pUVar28.zeroVector).x;
				fVar64 = (pUVar28.zeroVector).y;
				fVar50 = (pUVar28.zeroVector).z;
			}
			else {
				fVar74 = fVar74 / fVar72;
				fVar64 = fVar64 / fVar72;
				fVar50 = fVar50 / fVar72;
			}
			if (this._go_5__5 == null) goto code_r0x02b220c0;
			pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__5);
			UVar80.y = fVar64;
			UVar80.x = fVar74;
			UVar80.z = fVar50;
			UVar82 = UnityEngine_Quaternion.LookRotation(UVar80,UnityEngine_Vector3.upVector);
			fVar72 = UVar82.w;
			fVar74 = UVar82.z;
			fVar50 = UVar82.y;
			fVar64 = UVar82.x;
			UVar79.y = UStack_c8.y;
			UVar79.x = UStack_c8.x;
			UVar79.z = UStack_c8.z;
			UVar82 = UnityEngine_Quaternion.LookRotation(UVar79,UnityEngine_Vector3.upVector);
			UVar82 = UnityEngine_Quaternion.Inverse(UVar82);
			fVar51 = UVar82.w;
			fVar60 = UVar82.z;
			fVar56 = UVar82.y;
			fVar70 = UVar82.x;
			if (pUVar18 == null) goto code_r0x02b220c0;
			UVar82.w = ((fVar72 * fVar51 - fVar64 * fVar70) - fVar50 * fVar56) - fVar74 * fVar60;
			UVar82.z = (fVar64 * fVar56 + fVar72 * fVar60 + fVar74 * fVar51) - fVar50 * fVar70;
			UVar82.y = (fVar74 * fVar70 + fVar72 * fVar56 + fVar50 * fVar51) - fVar64 * fVar60;
			UVar82.x = (fVar50 * fVar60 + fVar72 * fVar70 + fVar64 * fVar51) - fVar74 * fVar56;
			UnityEngine_Transform.set_rotation(pUVar18,UVar82);
			if ((this._go_5__5 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar18 == null)) goto code_r0x02b220c0;
			UVar79 = UnityEngine_Transform.TransformDirection(pUVar18,UStack_c8.x,UStack_c8.y,UStack_c8.z);
			fVar74 = UVar79.z;
			fVar50 = UVar79.y;
			fVar64 = UVar79.x;
			UStack_118._0_8_ = UVar79._0_8_;
			UStack_118.z = fVar74;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar72 = SQRT(fVar74 * fVar74 + fVar64 * fVar64 + fVar50 * fVar50);
			if (fVar72 <= 1e-05) {
				pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar64 = (pUVar28.zeroVector).x;
				fVar50 = (pUVar28.zeroVector).y;
				fVar74 = (pUVar28.zeroVector).z;
			}
			else {
				fVar64 = fVar64 / fVar72;
				fVar50 = fVar50 / fVar72;
				fVar74 = fVar74 / fVar72;
			}
			if ((this._go_5__5 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar18 == null)) goto code_r0x02b220c0;
			UVar79 = UnityEngine_Transform.get_position(pUVar18);
			if (pUVar17 == null) goto code_r0x02b220c0;
			UVar80 = UnityEngine_Transform.get_position(pUVar17);
			UVar81.x = UVar79.x + ((fVar61 + 6.0 + fVar64 * 0.07) - UVar80.x);
			UVar81.y = UVar79.y + ((fVar76 + fVar50 * 0.07) - UVar80.y);
			UVar81.z = UVar79.z + ((fVar68 + fVar74 * 0.07) - UVar80.z);
			UnityEngine_Transform.set_position(pUVar18,UVar81);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pUVar16 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar16,"__NakedEye");
			if (pUVar16 == null) goto code_r0x02b220c0;
			pUVar18 = UnityEngine_GameObject.get_transform(pUVar16);
			ppUVar10 = &this._eyeT_5__9;
			*ppUVar10 = pUVar18;
			func_0x026009b8(ppUVar10,pUVar18);
			pUVar18 = *ppUVar10;
			UVar79 = UnityEngine_Transform.get_position(pUVar17);
			if ((this._go_5__5 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar17 == null)) goto code_r0x02b220c0;
			UVar80 = UnityEngine_Transform.get_up(pUVar17);
			forward.y = fVar50;
			forward.x = fVar64;
			forward.z = fVar74;
			UVar82 = UnityEngine_Quaternion.LookRotation(forward,UVar80);
			if (pUVar18 == null) goto code_r0x02b220c0;
			position.x = UVar79.x - fVar64 * 0.07;
			position.y = UVar79.y - fVar50 * 0.07;
			position.z = UVar79.z - fVar74 * 0.07;
			UnityEngine_Transform.SetPositionAndRotation(pUVar18,position,UVar82);
			pUVar17 = *ppUVar10;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar14 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar14 = pUVar17;
			func_0x026009b8(ppUVar14,pUVar17);
			if (*ppUVar10 == null) goto code_r0x02b220c0;
			UVar79 = UnityEngine_Transform.get_position(*ppUVar10);
			auStack_168 = (undefined1  [8])0x0;
			uStack_160._0_4_ = 0.0;
			uStack_160._4_4_ = 0.0;
			System_Nullable<Vector3>.ctor(auStack_168,UVar79, Method_System_Nullable<Vector3>__ctor__);
			pWVar30 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar30.TestLeft).value.y = (float)uStack_160;
			(pWVar30.TestLeft).value.z = uStack_160._4_4_;
			(pWVar30.TestLeft).hasValue = (bool)auStack_168[0];
			*(undefined3 *)&(pWVar30.TestLeft).field_0x1 = auStack_168._1_3_;
			(pWVar30.TestLeft).value.x = (float)auStack_168._4_4_;
			if (*ppUVar10 == null) goto code_r0x02b220c0;
			UVar79 = UnityEngine_Transform.get_position(*ppUVar10);
			if ((this._go_5__5 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar17 == null)) goto code_r0x02b220c0;
			UVar80 = UnityEngine_Transform.get_right(pUVar17);
			SStack_150.hasValue = false;
			SStack_150._1_3_ = 0;
			SStack_150.value.x = 0.0;
			SStack_150.value.y = 0.0;
			SStack_150.value.z = 0.0;
			value_00.x = UVar79.x + UVar80.x * 0.064;
			value_00.y = UVar79.y + UVar80.y * 0.064;
			value_00.z = UVar79.z + UVar80.z * 0.064;
			System_Nullable<Vector3>.ctor(&SStack_150,value_00,Method_System_Nullable<Vector3>__ctor__);
			pWVar30 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar30.TestRight).value.y = SStack_150.value.y;
			(pWVar30.TestRight).value.z = SStack_150.value.z;
			(pWVar30.TestRight).hasValue = SStack_150.hasValue;
			*(undefined3 *)&(pWVar30.TestRight).field_0x1 = SStack_150._1_3_;
			(pWVar30.TestRight).value.x = SStack_150.value.x;
			this._tDist_5__10 = 70.0;
			if (this._eyeT_5__9 == null) goto code_r0x02b220c0;
			UVar79 = UnityEngine_Transform.get_position(this._eyeT_5__9);
			origin.x = fVar64 + UVar79.x;
			origin.y = fVar50 + UVar79.y;
			origin.z = fVar74 + UVar79.z;
			direction.y = fVar50;
			direction.x = fVar64;
			direction.z = fVar74;
			bVar6 = UnityEngine_Physics.Raycast(origin,direction,&UStack_100,70.0,-1,1);
			if (bVar6) {
				fVar61 = UnityEngine_RaycastHit.get_distance(&UStack_100);
				fVar61 = fVar61 + -1.0;
				if (fVar61 <= 25.0) {
					fVar61 = 25.0;
				}
				this._tDist_5__10 = fVar61;
			}
			pUVar16 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar32 = &this._target_5__11;
			*ppUVar32 = pUVar16;
			func_0x026009b8(ppUVar32,pUVar16);
			if (*ppUVar32 == null) goto code_r0x02b220c0;
			pUVar11 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar32,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar11);
			if (*ppUVar32 == null) goto code_r0x02b220c0;
			UnityEngine_Object.set_name(*ppUVar32,"__FarTarget");
			if (*ppUVar32 == null) goto code_r0x02b220c0;
			pUVar17 = UnityEngine_GameObject.get_transform(*ppUVar32);
			if (*ppUVar10 == null) goto code_r0x02b220c0;
			UVar79 = UnityEngine_Transform.get_position(*ppUVar10);
			if (pUVar17 == null) goto code_r0x02b220c0;
			fVar61 = this._tDist_5__10;
			value_01.z = UVar79.z + fVar74 * fVar61;
			value_01.y = UVar79.y + fVar50 * fVar61;
			value_01.x = UVar79.x + fVar64 * fVar61;
			UnityEngine_Transform.set_position(pUVar17,value_01);
			if (*ppUVar32 == null) goto code_r0x02b220c0;
			pUVar17 = UnityEngine_GameObject.get_transform(*ppUVar32);
			forward_00.y = fVar50;
			forward_00.x = fVar64;
			forward_00.z = fVar74;
			UVar82 = UnityEngine_Quaternion.LookRotation(forward_00,UnityEngine_Vector3.upVector);
			if (pUVar17 == null) goto code_r0x02b220c0;
			UnityEngine_Transform.set_rotation(pUVar17,UVar82);
			if ((*ppUVar32 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(*ppUVar32), pUVar17 == null)) goto code_r0x02b220c0;
			value_02.z = 0.6;
			value_02.x = 1.0;
			value_02.y = 3.6;
			UnityEngine_Transform.set_localScale(pUVar17,value_02);
			shader = UnityEngine_Shader.Find("Standard");
			__this_00 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(__this_00,shader);
			ppUVar37 = &this._tMat_5__12;
			*ppUVar37 = __this_00;
			func_0x026009b8(ppUVar37,__this_00);
			if (*ppUVar37 == null) goto code_r0x02b220c0;
			UVar83.b = 0.045;
			UVar83.a = 1.0;
			UVar83.r = 0.04;
			UVar83.g = 0.04;
			UnityEngine_Material.set_color(*ppUVar37,UVar83);
			if ((*ppUVar32 == null) || (pUVar46 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar32,  Method_UnityEngine_GameObject_GetComponent<Renderer>__), pUVar46 == null)) goto code_r0x02b220c0;
			UnityEngine_Renderer.set_sharedMaterial(pUVar46,this._tMat_5__12);
			this._f_5__13 = 0;
			break;
		case 3:
			this.__1__state = -1;
			iVar7 = this._f_5__13 + 1;
			this._f_5__13 = iVar7;
			if (5 < iVar7) {
				pWVar35 = this._scope_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar35,null);
				pUVar45 = 0x0;
				if (bVar6) {
					if (this._scope_5__8 == null) goto code_r0x02b220c0;
					pUVar45 = this._scope_5__8.cam;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar45,null);
				if (!bVar6) {
					if (this._scope_5__8 == null) goto code_r0x02b220c0;
					if (this._scope_5__8._Active_k__BackingField != false) {
						if (pUVar45 == null) goto code_r0x02b220c0;
						pUVar8 = UnityEngine_Camera.get_targetTexture(pUVar45);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar8,null);
						if (!bVar6) {
							pUVar8 = UnityEngine_Camera.get_targetTexture(pUVar45);
							if (pUVar8 == null) goto code_r0x02b220c0;
							iVar7 = (*(pUVar8.klass.vtable)._4_get_width.methodPtr) (pUVar8,(pUVar8.klass.vtable)._4_get_width.method);
							uStack_b0 = CONCAT44(iVar7,(undefined4)uStack_b0);
							height = (*(pUVar8.klass.vtable)._6_get_height.methodPtr) (pUVar8,(pUVar8.klass.vtable)._6_get_height.method);
							iStack_a8 = height;
							__this_02 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
							UnityEngine_Texture2D.ctor(__this_02,iVar7,height,3,false);
							value = UnityEngine_RenderTexture.get_active();
							UnityEngine_RenderTexture.set_active(pUVar8);
							if (__this_02 == null) goto code_r0x02b220c0;
							fVar61 = (float)iVar7;
							fVar64 = (float)height;
							auVar3._4_4_ = fVar64;
							auVar3._0_4_ = fVar61;
							auVar3._8_8_ = 0;
							UnityEngine_Texture2D.ReadPixels(__this_02,(UnityEngine_Rect_o)(auVar3 << 0x40),0,0);
							UnityEngine_Texture2D.Apply(__this_02);
							UnityEngine_RenderTexture.set_active(value);
							pUVar16 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar16,"__NakedCam");
							if ((pUVar16 == null) || (__this_03 =  UnityEngine_GameObject.AddComponent<object>(pUVar16, Method_UnityEngine_GameObject_AddComponent<Camera>__), __this_03 == null)) goto code_r0x02b220c0;
							UnityEngine_Behaviour.set_enabled(__this_03,false);
							other = UnityEngine_Camera.get_main();
							UnityEngine_Camera.CopyFrom(__this_03,other);
							UnityEngine_Camera.set_stereoTargetEye(__this_03,0);
							pUVar17 = UnityEngine_Component.get_transform(__this_03);
							pUVar18 = UnityEngine_Component.get_transform(pUVar45);
							if (pUVar18 == null) goto code_r0x02b220c0;
							UVar79 = UnityEngine_Transform.get_position(pUVar18);
							pUVar18 = UnityEngine_Component.get_transform(pUVar45);
							if ((pUVar18 == null) || (UVar82 = UnityEngine_Transform.get_rotation(pUVar18), pUVar17 == null)) goto code_r0x02b220c0;
							UnityEngine_Transform.SetPositionAndRotation(pUVar17,UVar79,UVar82);
							fVar50 = UnityEngine_Camera.get_fieldOfView(pUVar45);
							UnityEngine_Camera.set_fieldOfView(__this_03,fVar50);
							fVar50 = UnityEngine_Camera.get_nearClipPlane(pUVar45);
							UnityEngine_Camera.set_nearClipPlane(__this_03,fVar50);
							fVar50 = UnityEngine_Camera.get_farClipPlane(pUVar45);
							UnityEngine_Camera.set_farClipPlane(__this_03,fVar50);
							UnityEngine_Camera.set_aspect(__this_03,1.0);
							UnityEngine_Camera.set_allowMSAA(__this_03,false);
							UnityEngine_Camera.set_allowHDR(__this_03,false);
							pUVar8 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
							UnityEngine_RenderTexture.ctor(pUVar8,iVar7,height,0x18);
							UnityEngine_Camera.set_targetTexture(__this_03,pUVar8);
							__this_04 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
							System_Collections_Generic_List<object>.ctor(__this_04,  Method_System_Collections_Generic_List<Renderer>__ctor__);
							if ((this._go_5__5 == null) || (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__), pSVar19 == null)) goto code_r0x02b220c0;
							uVar1 = (uint)pSVar19.Length;
							if (0 < (int)uVar1) {
								uVar44 = 0;
								do {
									if (uVar1 <= uVar44) goto code_r0x02b21fc4;
									pUVar46 = pSVar19[(int)uVar44];
									if (pUVar46 == null) goto code_r0x02b220c0;
									bVar6 = UnityEngine_Renderer.get_enabled(pUVar46);
									if (bVar6) {
										UnityEngine_Renderer.set_enabled(pUVar46,false);
										pMVar25 = Method_System_Collections_Generic_List<Renderer>_Add__;
										if (__this_04 == null) goto code_r0x02b220c0;
										pSVar27 = __this_04._items;
										__this_04._version = __this_04._version + 1;
										if (pSVar27 == null) goto code_r0x02b220c0;
										uVar1 = __this_04._size;
										if (uVar1 < (uint)pSVar27.Length) {
											__this_04._size = uVar1 + 1;
											pSVar27[(int)uVar1] = pUVar46;
											func_0x026009b8(pSVar27.m_Items + (int)uVar1,pUVar46);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_04,pUVar46, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar25 + 0x20) + 0xc0) + 0x70));
										}
									}
									uVar1 = (uint)pSVar19.Length;
									uVar44 = uVar44 + 1;
								} while ((int)uVar44 < (int)uVar1);
							}
							UnityEngine_Camera.Render(__this_03);
							if (__this_04 == null) goto code_r0x02b220c0;
							System_Collections_Generic_List<object>.GetEnumerator(auStack_168,__this_04,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
							SStack_140._current = CONCAT44(fStack_154,fStack_158);
							SStack_140._index = (int)(float)uStack_160;
							SStack_140._version = (int)uStack_160._4_4_;
							SStack_140._list = auStack_168;
							while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), bVar6) {
								UnityEngine_Renderer.set_enabled(SStack_140._current,true);
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
							__this_05 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
							UnityEngine_Texture2D.ctor(__this_05,iVar7,height,3,false);
							UnityEngine_RenderTexture.set_active(pUVar8);
							if (__this_05 == null) goto code_r0x02b220c0;
							auVar4._4_4_ = fVar64;
							auVar4._0_4_ = fVar61;
							auVar4._8_8_ = 0;
							UnityEngine_Texture2D.ReadPixels(__this_05,(UnityEngine_Rect_o)(auVar4 << 0x40),0,0);
							UnityEngine_Texture2D.Apply(__this_05);
							UnityEngine_RenderTexture.set_active(value);
							pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar68 = (pUVar28.zeroVector).x;
							fVar70 = (pUVar28.zeroVector).y;
							fVar72 = (pUVar28.zeroVector).z;
							fVar50 = fVar68;
							fVar74 = fVar70;
							fVar76 = fVar72;
							if (height < 1) {
								fVar56 = 0.0;
								iVar48 = 1;
								fVar60 = 0.0;
							}
							else {
								fVar56 = 0.0;
								iVar48 = 0;
								iVar39 = 0;
								fVar60 = 0.0;
								do {
									if (0 < iVar7) {
										x = 0;
										fVar51 = ((float)iVar39 + 0.5) / fVar64;
										fVar51 = fVar51 + fVar51 + -1.0;
										do {
											fVar52 = ((float)x + 0.5) / fVar61;
											fVar52 = fVar52 + fVar52 + -1.0;
											if (fVar51 * fVar51 + fVar52 * fVar52 <= 0.64) {
												UVar83 = UnityEngine_Texture2D.GetPixel(__this_02,x,iVar39);
												UVar84 = UnityEngine_Texture2D.GetPixel(__this_05,x,iVar39);
												fVar50 = fVar50 + UVar84.r;
												fVar74 = fVar74 + UVar84.g;
												fVar76 = fVar76 + UVar84.b;
												fVar72 = fVar72 + UVar83.b;
												fVar52 = UVar84.b * 0.11 + UVar84.r * 0.3 + UVar84.g * 0.59;
												fVar57 = UVar83.b * 0.11 + UVar83.r * 0.3 + UVar83.g * 0.59;
												fVar56 = fVar56 + fVar57 * fVar57;
												fVar68 = fVar68 + UVar83.r;
												fVar70 = fVar70 + UVar83.g;
												iVar48 = iVar48 + 1;
												fVar60 = fVar60 + fVar52 * fVar52;
											}
											x = x + 1;
										} while (iVar7 != x);
									}
									iVar39 = iVar39 + 1;
								} while (iVar39 != height);
								if (iVar48 < 2) {
									iVar48 = 1;
								}
							}
							fVar51 = (float)iVar48;
							fVar68 = fVar68 / fVar51;
							fVar70 = fVar70 / fVar51;
							fVar72 = fVar72 / fVar51;
							fVar50 = fVar50 / fVar51;
							fVar74 = fVar74 / fVar51;
							fVar76 = fVar76 / fVar51;
							fVar57 = fVar72 * 0.11 + fVar70 * 0.59 + fVar68 * 0.3;
							fVar52 = fVar76 * 0.11 + fVar50 * 0.3 + fVar74 * 0.59;
							fVar51 = fVar57 / fVar52;
							if (fVar52 <= 0.0001) {
								fVar51 = 0.0;
							}
							fVar73 = ABS(fVar70 - fVar74);
							if (ABS(fVar70 - fVar74) <= ABS(fVar72 - fVar76)) {
								fVar73 = ABS(fVar72 - fVar76);
							}
							fVar69 = ABS(fVar68 - fVar50);
							if (ABS(fVar68 - fVar50) <= fVar73) {
								fVar69 = fVar73;
							}
							if (__this_08 == null) goto code_r0x02b220c0;
							pSVar49 = __this_08.report;
							pSVar19 = func_0x02600adc(object___TypeInfo,0xd);
							if (pSVar19 == null) goto code_r0x02b220c0;
							pSVar43 = this.key;
							if ((pSVar43 != null) && (lVar20 = func_0x02600b70(pSVar43,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((int)pSVar19.Length == 0) goto code_r0x02b21fc4;
							pSVar19[0] = pSVar43;
							func_0x026009b8(pSVar19.m_Items,pSVar43);
							pSVar43 = "        N {0} {1}: scope picture mean rgb ({2:F3}, {3:F3}, {4:F3}) lum {5:F3} vs naked eye ({6:F3}, {7:F3}, {8:F3}) lum {9:F3}: ratio {10:F3}, worst channel {11:F3} (fog x{12:F2})";
							ppSVar26 = &"5x";
							if (this.optic != 0) {
								ppSVar26 = &"2.5x";
							}
							pSVar9 = *ppSVar26;
							if ((pSVar9 != null) && (lVar20 = func_0x02600b70(pSVar9,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 2) goto code_r0x02b21fc4;
							pSVar19[1] = pSVar9;
							func_0x026009b8(pSVar19.m_Items + 1,pSVar9);
							SStack_150._0_4_ = fVar68;
							pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_150);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 3) goto code_r0x02b21fc4;
							pSVar19[2] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 2,pIVar21);
							fStack_16c = fVar70;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_16c);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 4) goto code_r0x02b21fc4;
							pSVar19[3] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 3,pIVar21);
							fStack_170 = fVar72;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_170);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 5) goto code_r0x02b21fc4;
							pSVar19[4] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 4,pIVar21);
							fStack_174 = fVar57;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_174);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 6) goto code_r0x02b21fc4;
							pSVar19[5] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 5,pIVar21);
							fStack_178 = fVar50;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_178);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 7) goto code_r0x02b21fc4;
							pSVar19[6] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 6,pIVar21);
							fStack_17c = fVar74;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_17c);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 8) goto code_r0x02b21fc4;
							pSVar19[7] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 7,pIVar21);
							fStack_180 = fVar76;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_180);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 9) goto code_r0x02b21fc4;
							pSVar19[8] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 8,pIVar21);
							fStack_184 = fVar52;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_184);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 10) goto code_r0x02b21fc4;
							pSVar19[9] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 9,pIVar21);
							fStack_188 = fVar51;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_188);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 0xb) goto code_r0x02b21fc4;
							pSVar19[10] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 10,pIVar21);
							fStack_18c = fVar69;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_18c);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 0xc) goto code_r0x02b21fc4;
							pSVar19[0xb] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 0xb,pIVar21);
							if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_190 = Wardraft_Weapons_ScopeView.ScopeFogDistance;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_190);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 0xd) goto code_r0x02b21fc4;
							pSVar19[0xc] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 0xc,pIVar21);
							pSVar43 = System_String.Format(pSVar43,pSVar19);
							if (pSVar49 == null) goto code_r0x02b220c0;
							System_Text_StringBuilder.AppendLine(pSVar49,pSVar43);
							if (this._target_5__11 == null) goto code_r0x02b220c0;
							fVar50 = Wardraft_Weapons_ScopeView.ScopeGain;
							pUVar17 = UnityEngine_GameObject.get_transform(this._target_5__11);
							if (pUVar17 == null) goto code_r0x02b220c0;
							UVar79 = UnityEngine_Transform.get_position(pUVar17);
							UVar79 = UnityEngine_Camera.WorldToViewportPoint(pUVar45,UVar79);
							if ((this._target_5__11 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(this._target_5__11), pUVar17 == null)) goto code_r0x02b220c0;
							UVar80 = UnityEngine_Transform.get_position(pUVar17);
							pUVar17 = UnityEngine_Component.get_transform(pUVar45);
							if (pUVar17 == null) goto code_r0x02b220c0;
							UVar81 = UnityEngine_Transform.get_right(pUVar17);
							position_00.x = UVar80.x + UVar81.x * 0.5;
							position_00.y = UVar80.y + UVar81.y * 0.5;
							position_00.z = UVar80.z + UVar81.z * 0.5;
							uVar63 = 0;
							uVar59 = 0;
							UVar80 = UnityEngine_Camera.WorldToViewportPoint(pUVar45,position_00);
							fVar74 = UVar79.x * fVar61;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar71 = (double)fVar74;
							dVar54 = (double)func_0x05699b50(dVar71,auStack_168);
							if (0.0 <= fVar74) {
								if (dVar54 == 0.5) {
									dVar54 = 1.0;
									goto code_r0x02b20dc8;
								}
								auVar55 = (undefined1  [8])(long)(dVar71 + 0.5);
							}
							else if (dVar54 == -0.5) {
								dVar54 = -1.0;
		code_r0x02b20dc8:
								auVar55 = auStack_168;
								if (((long)(double)auStack_168 & 1U) != 0) {
									auVar55 = (undefined1  [8])((double)auStack_168 + dVar54);
								}
							}
							else {
								auVar55 = (undefined1  [8])(long)(dVar71 + -0.5);
							}
							iVar39 = -0x80000000;
							if ((double)auVar55 != INFINITY) {
								iVar39 = (int)(double)auVar55;
							}
							uStack_b0 = CONCAT44(uStack_b0._4_4_,iVar39);
							fVar64 = UVar79.y * fVar64;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar71 = (double)fVar64;
							dVar54 = (double)func_0x05699b50(dVar71,auStack_168);
							if (0.0 <= fVar64) {
								if (dVar54 == 0.5) {
									dVar54 = 1.0;
									goto code_r0x02b20e84;
								}
								auVar55 = (undefined1  [8])(long)(dVar71 + 0.5);
							}
							else if (dVar54 == -0.5) {
								dVar54 = -1.0;
		code_r0x02b20e84:
								auVar55 = auStack_168;
								if (((long)(double)auStack_168 & 1U) != 0) {
									auVar55 = (undefined1  [8])((double)auStack_168 + dVar54);
								}
							}
							else {
								auVar55 = (undefined1  [8])(long)(dVar71 + -0.5);
							}
							iVar39 = -0x80000000;
							if ((double)auVar55 != INFINITY) {
								iVar39 = (int)(double)auVar55;
							}
							uStack_b8 = CONCAT44(uStack_b8._4_4_,iVar39);
							fVar61 = ABS(UVar80.x - UVar79.x) * fVar61;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar71 = (double)fVar61;
							dVar54 = (double)func_0x05699b50(dVar71,auStack_168);
							if (0.0 <= fVar61) {
								if (dVar54 == 0.5) {
									dVar54 = 1.0;
									goto code_r0x02b20f48;
								}
								auVar55 = (undefined1  [8])(long)(dVar71 + 0.5);
							}
							else if (dVar54 == -0.5) {
								dVar54 = -1.0;
		code_r0x02b20f48:
								auVar55 = auStack_168;
								if (((long)(double)auStack_168 & 1U) != 0) {
									auVar55 = (undefined1  [8])((double)auStack_168 + dVar54);
								}
							}
							else {
								auVar55 = (undefined1  [8])(long)(dVar71 + -0.5);
							}
							iVar39 = -0x80000000;
							if ((double)auVar55 != INFINITY) {
								iVar39 = (int)(double)auVar55;
							}
							if (iVar39 < 3) {
								iVar39 = 2;
							}
							uStack_b8 = CONCAT44(iVar39,(undefined4)uStack_b8);
							if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar61 = (float)Wardraft_Dev_SightFixSelfTest.<NakedMatch>g__TargetContrast_37_0(__this_02,&uStack_b8);
							fVar64 = (float)Wardraft_Dev_SightFixSelfTest.<NakedMatch>g__TargetContrast_37_0(__this_05,&uStack_b8);
							pSVar49 = __this_08.report;
							pSVar19 = func_0x02600adc(object___TypeInfo,6);
							if (pSVar19 == null) goto code_r0x02b220c0;
							pSVar43 = this.key;
							if ((pSVar43 != null) && (lVar20 = func_0x02600b70(pSVar43,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((int)pSVar19.Length == 0) goto code_r0x02b21fc4;
							pSVar19[0] = pSVar43;
							func_0x026009b8(pSVar19.m_Items,pSVar43);
							auStack_168._0_4_ = this._tDist_5__10;
							pIVar21 = func_0x02600b74(float_TypeInfo,auStack_168);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 2) goto code_r0x02b21fc4;
							pSVar19[1] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 1,pIVar21);
							fStack_194 = fVar61;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_194);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 3) goto code_r0x02b21fc4;
							pSVar19[2] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 2,pIVar21);
							fStack_198 = fVar64;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_198);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 4) goto code_r0x02b21fc4;
							pSVar19[3] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 3,pIVar21);
							pSVar43 = "        N {0}: far target at {1:F0} m: contrast through the scope {2:F3} vs the naked eye {3:F3} (x{4:F2}); target {5} px half-width";
							fVar74 = fVar61 / fVar64;
							if (fVar64 <= 0.0001) {
								fVar74 = 0.0;
							}
							auStack_168._0_4_ = fVar74;
							pIVar21 = func_0x02600b74(float_TypeInfo,auStack_168);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 5) goto code_r0x02b21fc4;
							pSVar19[4] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 4,pIVar21);
							SStack_150._0_4_ = iVar39;
							pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_150);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 6) goto code_r0x02b21fc4;
							pSVar19[5] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 5,pIVar21);
							pSVar43 = System_String.Format(pSVar43,pSVar19);
							if (pSVar49 == null) goto code_r0x02b220c0;
							System_Text_StringBuilder.AppendLine(pSVar49,pSVar43);
							pUVar11 = this._target_5__11;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar11);
							UnityEngine_Object.Destroy(this._tMat_5__12);
							planes = FUN_0543d630(pUVar45,0);
							if ((this._map_5__2 == null) || (pSVar19 = UnityEngine_Component.GetComponentsInChildren<object>(this._map_5__2,  Method_UnityEngine_Component_GetComponentsInChildren<LODGroup>__), pSVar19 == null)) goto code_r0x02b220c0;
							uVar1 = (uint)pSVar19.Length;
							if ((int)uVar1 < 1) {
								iVar39 = 0;
							}
							else {
								iVar39 = 0;
								uVar44 = 0;
								do {
									if (uVar1 <= uVar44) goto code_r0x02b21fc4;
									__this_09 = pSVar19[(int)uVar44];
									if (__this_09 == null) goto code_r0x02b220c0;
									pUVar17 = UnityEngine_Component.get_transform(__this_09);
									UVar79 = UnityEngine_LODGroup.get_localReferencePoint(__this_09);
									if (pUVar17 == null) goto code_r0x02b220c0;
									UVar79 = UnityEngine_Transform.TransformPoint(pUVar17,UVar79.x,UVar79.y,UVar79.z);
									fVar68 = UVar79.z;
									fVar76 = UVar79.y;
									fVar74 = UVar79.x;
									pUVar28 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar72 = (pUVar28.zeroVector).x;
									fVar73 = (pUVar28.zeroVector).y;
									fVar70 = (pUVar28.zeroVector).z;
									pUVar22 = UnityEngine_LODGroup.GetLODs(__this_09);
									if (pUVar22 == null) goto code_r0x02b220c0;
									uVar1 = *(uint *)(pUVar22 + 0x18);
									fVar70 = fVar70 * 0.5;
									fVar73 = fVar73 * 0.5;
									fVar72 = fVar72 * 0.5;
									if (0 < (int)uVar1) {
										uVar40 = 0;
										do {
											if (uVar1 <= uVar40) goto code_r0x02b21fc4;
											lVar20 = *(long *)(pUVar22 + (long)(int)uVar40 * 0x10 + 0x28);
											if (lVar20 == 0) goto code_r0x02b220c0;
											if (0 < (int)*(ulong *)(lVar20 + 0x18)) {
												uVar47 = 0;
												uVar29 = *(ulong *)(lVar20 + 0x18) & 0xffffffff;
												do {
													if (uVar29 <= uVar47) goto code_r0x02b21fc4;
													pUVar11 = *(UnityEngine_Object_o **)(lVar20 + 0x20 + uVar47 * 8);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
													if (bVar6) {
														if (pUVar11 == null) goto code_r0x02b220c0;
														UnityEngine_Renderer.get_bounds(auStack_168, pUVar11);
														fVar75 = (float)auStack_168._0_4_ - uStack_160._4_4_;
														fVar77 = (float)auStack_168._4_4_ - fStack_158;
														fVar78 = (float)uStack_160 - fStack_154;
														fVar53 = (float)auStack_168._0_4_ + uStack_160._4_4_;
														fVar69 = fVar74 - fVar72;
														if (fVar75 <= fVar74 - fVar72) {
															fVar69 = fVar75;
														}
														fVar58 = (float)auStack_168._4_4_ + fStack_158;
														fVar65 = fVar76 - fVar73;
														if (fVar77 <= fVar76 - fVar73) {
															fVar65 = fVar77;
														}
														fVar62 = (float)uStack_160 + fStack_154;
														fVar66 = fVar68 - fVar70;
														if (fVar78 <= fVar68 - fVar70) {
															fVar66 = fVar78;
														}
														fVar67 = fVar72 + fVar74;
														if (fVar72 + fVar74 <= fVar75) {
															fVar67 = fVar75;
														}
														fVar74 = fVar73 + fVar76;
														if (fVar73 + fVar76 <= fVar77) {
															fVar74 = fVar77;
														}
														fVar76 = fVar70 + fVar68;
														if (fVar70 + fVar68 <= fVar78) {
															fVar76 = fVar78;
														}
														fVar72 = (fVar67 - fVar69) * 0.5;
														fVar73 = (fVar74 - fVar65) * 0.5;
														fVar70 = (fVar76 - fVar66) * 0.5;
														fVar74 = (fVar69 + fVar72) - fVar72;
														fVar72 = fVar72 + fVar69 + fVar72;
														fVar76 = (fVar65 + fVar73) - fVar73;
														fVar73 = fVar73 + fVar65 + fVar73;
														fVar68 = (fVar66 + fVar70) - fVar70;
														if (fVar53 <= fVar74) {
															fVar74 = fVar53;
														}
														if (fVar58 <= fVar76) {
															fVar76 = fVar58;
														}
														if (fVar62 <= fVar68) {
															fVar68 = fVar62;
														}
														fVar70 = fVar70 + fVar66 + fVar70;
														if (fVar72 <= fVar53) {
															fVar72 = fVar53;
														}
														if (fVar73 <= fVar58) {
															fVar73 = fVar58;
														}
														if (fVar70 <= fVar62) {
															fVar70 = fVar62;
														}
														fVar72 = (fVar72 - fVar74) * 0.5;
														fVar73 = (fVar73 - fVar76) * 0.5;
														fVar70 = (fVar70 - fVar68) * 0.5;
														fVar74 = fVar74 + fVar72;
														fVar76 = fVar76 + fVar73;
														fVar68 = fVar68 + fVar70;
													}
													uVar29 = (ulong)*(uint *)(lVar20 + 0x18);
													uVar47 = uVar47 + 1;
												} while ((long)uVar47 < (long)(int)*(uint *)(lVar20 + 0x18));
											}
											uVar1 = *(uint *)(pUVar22 + 0x18);
											uVar40 = uVar40 + 1;
										} while ((int)uVar40 < (int)uVar1);
									}
									UStack_1b0.m_Center.z = fVar68;
									UStack_1b0.m_Center.y = fVar76;
									UStack_1b0.m_Center.x = fVar74;
									UStack_1b0.m_Extents.x = fVar72;
									UStack_1b0.m_Extents.y = fVar73;
									UStack_1b0.m_Extents.z = fVar70;
									bVar6 = UnityEngine_GeometryUtility.TestPlanesAABB(planes,&UStack_1b0);
									uVar1 = (uint)pSVar19.Length;
									uVar44 = uVar44 + 1;
									iVar39 = iVar39 + (uint)bVar6;
								} while ((int)uVar44 < (int)uVar1);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar11 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<TreeLodSwitcher>__);
							fVar74 = (float)FUN_054455d8("_WD_FogClear",0);
							pSVar49 = __this_08.report;
							pSVar19 = func_0x02600adc(object___TypeInfo,5);
							if (pSVar19 == null) goto code_r0x02b220c0;
							pSVar43 = this.key;
							if ((pSVar43 != null) && (lVar20 = func_0x02600b70(pSVar43,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((int)pSVar19.Length == 0) goto code_r0x02b21fc4;
							pSVar19[0] = pSVar43;
							func_0x026009b8(pSVar19.m_Items,pSVar43);
							auStack_168._0_4_ = iVar39;
							pIVar21 = func_0x02600b74(int_TypeInfo,auStack_168);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 2) goto code_r0x02b21fc4;
							pSVar19[1] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 1,pIVar21);
							SStack_150._0_4_ = Wardraft_Rendering_ScopeFullDetail. _LastForced_k__BackingField;
							pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_150);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 3) goto code_r0x02b21fc4;
							pSVar19[2] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 2,pIVar21);
							bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
							pSVar43 = "        N {0}: scope view: {1} LOD groups in view, {2} held at full detail; trees full {3}; eye fog clear {4:F2}";
							if (bVar6) {
								if (pUVar11 == null) goto code_r0x02b220c0;
								uVar59 = (undefined4)pUVar11[6].m_CachedPtr;
							}
							else {
								uVar59 = 0xffffffff;
							}
							auStack_168._0_4_ = uVar59;
							pIVar21 = func_0x02600b74(int_TypeInfo,auStack_168);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 4) goto code_r0x02b21fc4;
							pSVar19[3] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 3,pIVar21);
							SStack_150._0_4_ = fVar74;
							pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_150);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 5) goto code_r0x02b21fc4;
							pSVar19[4] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 4,pIVar21);
							pSVar43 = System_String.Format(pSVar43,pSVar19);
							if (pSVar49 == null) goto code_r0x02b220c0;
							System_Text_StringBuilder.AppendLine(pSVar49,pSVar43);
							if (Wardraft_Rendering_ScopeFullDetail. _LastForced_k__BackingField < iVar39) {
								bVar6 = false;
							}
							else if (fVar74 <= 0.0) {
								bVar6 = true;
							}
							else {
								bVar6 = 0.999 <= fVar74;
							}
							pSVar19 = func_0x02600adc(object___TypeInfo,4);
							if (pSVar19 == null) goto code_r0x02b220c0;
							pSVar43 = this.key;
							if ((pSVar43 != null) && (lVar20 = func_0x02600b70(pSVar43,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((int)pSVar19.Length == 0) goto code_r0x02b21fc4;
							pSVar19[0] = pSVar43;
							func_0x026009b8(pSVar19.m_Items,pSVar43);
							auStack_168._0_4_ = Wardraft_Rendering_ScopeFullDetail. _LastForced_k__BackingField;
							pIVar21 = func_0x02600b74(int_TypeInfo,auStack_168);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 2) goto code_r0x02b21fc4;
							pSVar19[1] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 1,pIVar21);
							SStack_150._0_4_ = iVar39;
							pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_150);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 3) goto code_r0x02b21fc4;
							pSVar19[2] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 2,pIVar21);
							fStack_16c = fVar74;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_16c);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 4) goto code_r0x02b21fc4;
							pSVar19[3] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 3,pIVar21);
							pMVar25 = 0x0;
							pSVar43 = System_String.Format("N {0}: scope pop-in rule broken ({1} of {2} LOD groups in view at full detail; eye fog clear {3:F2})",pSVar19);
							__this_08.checks = __this_08.checks + 1;
							if (!bVar6) {
								Wardraft_Dev_SightFixSelfTest.Fail(__this_08,pSVar43,pMVar25);
							}
							pSVar49 = __this_08.report;
							pSVar19 = func_0x02600adc(object___TypeInfo,5);
							if (pSVar19 == null) goto code_r0x02b220c0;
							pSVar43 = this.key;
							if ((pSVar43 != null) && (lVar20 = func_0x02600b70(pSVar43,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((int)pSVar19.Length == 0) goto code_r0x02b21fc4;
							fVar74 = fVar56 / (float)iVar48 - fVar57 * fVar57;
							if (fVar74 <= 0.0) {
								fVar74 = 0.0;
							}
							pSVar19[0] = pSVar43;
							func_0x026009b8(pSVar19.m_Items,pSVar43);
							fStack_170 = SQRT(fVar74);
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_170);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 2) goto code_r0x02b21fc4;
							pSVar19[1] = pIVar21;
							fVar74 = fVar60 / (float)iVar48 - fVar52 * fVar52;
							if (fVar74 <= 0.0) {
								fVar74 = 0.0;
							}
							func_0x026009b8(pSVar19.m_Items + 1,pIVar21);
							fStack_174 = SQRT(fVar74);
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_174);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 3) goto code_r0x02b21fc4;
							pSVar19[2] = pIVar21;
							fVar51 = fVar51 * fVar50;
							func_0x026009b8(pSVar19.m_Items + 2,pIVar21);
							fStack_178 = fVar51;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_178);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 4) goto code_r0x02b21fc4;
							pSVar19[3] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 3,pIVar21);
							if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_17c = Wardraft_Weapons_ScopeView.ScopeGain;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_17c);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 5) goto code_r0x02b21fc4;
							pSVar19[4] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 4,pIVar21);
							pSVar43 = System_String.Format("        N {0}: contrast (luminance std) scope {1:F3} vs naked {2:F3}; shown brightness x{3:F2} of the naked eye (gain {4:F2})",pSVar19);
							if (pSVar49 == null) goto code_r0x02b220c0;
							System_Text_StringBuilder.AppendLine(pSVar49,pSVar43);
							if ((fVar52 <= 0.05) || (fVar61 < fVar64 * 1.3)) {
		code_r0x02b21bb4:
								bVar6 = false;
							}
							else if (0.3 <= fVar61) {
								if (fVar51 < 0.75) goto code_r0x02b21bb4;
								bVar6 = fVar51 <= 1.3;
							}
							else {
								bVar6 = false;
							}
							pSVar19 = func_0x02600adc(object___TypeInfo,4);
							if (pSVar19 == null) goto code_r0x02b220c0;
							pSVar43 = this.key;
							if ((pSVar43 != null) && (lVar20 = func_0x02600b70(pSVar43,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) {
		code_r0x02b21fcc:
								uVar24 = func_0x02600cac();
								FUN_02600b5c(uVar24,0);
							}
							if ((int)pSVar19.Length == 0) {
		code_r0x02b21fc4:
								ThrowIndexOutOfRangeException();
							}
							pSVar19[0] = pSVar43;
							func_0x026009b8(pSVar19.m_Items,pSVar43);
							auStack_168._0_4_ = fVar61;
							pIVar21 = func_0x02600b74(float_TypeInfo,auStack_168);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 2) goto code_r0x02b21fc4;
							pSVar19[1] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 1,pIVar21);
							SStack_150._0_4_ = fVar64;
							pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_150);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 3) goto code_r0x02b21fc4;
							pSVar19[2] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 2,pIVar21);
							fStack_16c = fVar51;
							pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_16c);
							if ((pIVar21 != null) && (lVar20 = func_0x02600b70(pIVar21,(((pSVar19.obj).klass)._1).element_class), lVar20 == 0)) goto code_r0x02b21fcc;
							if ((uint)pSVar19.Length < 4) goto code_r0x02b21fc4;
							pSVar19[3] = pIVar21;
							func_0x026009b8(pSVar19.m_Items + 3,pIVar21);
							pMVar25 = 0x0;
							pSVar43 = System_String.Format("N {0}: scope does not see through the fog / wrong brightness (far target contrast {1:F3} vs naked {2:F3}, shown x{3:F2})",pSVar19);
							if (__this_08 != null) {
								__this_08.checks = __this_08.checks + 1;
								if (!bVar6) {
									Wardraft_Dev_SightFixSelfTest.Fail(__this_08,pSVar43,pMVar25);
								}
								__this_06 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
								UnityEngine_Texture2D.ctor(__this_06,iVar7 << 1,height,3,false);
								pUVar23 = UnityEngine_Texture2D.GetPixels(__this_02);
								UnityEngine_Texture2D.SetPixels(__this_06,0,0,iVar7,height,pUVar23);
								pUVar23 = UnityEngine_Texture2D.GetPixels(__this_05);
								UnityEngine_Texture2D.SetPixels(__this_06,iVar7,0,iVar7,height,pUVar23);
								UnityEngine_Texture2D.Apply(__this_06);
								if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar43 = UnityEngine_Application.get_dataPath();
								if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar43 = System_IO_Path.GetDirectoryName(pSVar43);
								pSVar43 = System_IO_Path.Combine(pSVar43,"References","visuals_1118");
								System_IO_Directory.CreateDirectory(pSVar43);
								pSVar9 = System_String.Concat("scope_vs_naked_",this.key,".png");
								pSVar43 = System_IO_Path.Combine(pSVar43,pSVar9);
								bytes = UnityEngine_ImageConversion.EncodeToPNG(__this_06);
								System_IO_File.WriteAllBytes(pSVar43,bytes);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(__this_06);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(__this_02);
								UnityEngine_Object.Destroy(__this_05);
								if (pUVar8 == null) goto code_r0x02b220c0;
								UnityEngine_RenderTexture.Release(pUVar8);
								UnityEngine_Object.Destroy(pUVar8);
								pUVar11 =  UnityEngine_Component.get_gameObject(__this_03);
								UnityEngine_Object.Destroy(pUVar11);
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppUVar10 = &Wardraft_Weapons_ScopeView.TestEye;
								*ppUVar10 = 0x0;
								func_0x026009b8(ppUVar10,0);
								pWVar5 = Wardraft_Weapons_SightEye_TypeInfo;
								pWVar30 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
								(pWVar30.TestRight).hasValue = false;
								*(undefined3 *)&(pWVar30.TestRight).field_0x1 = 0;
								(pWVar30.TestRight).value.x = 0.0;
								(pWVar30.TestRight).value.y = 0.0;
								(pWVar30.TestRight).value.z = 0.0;
								pWVar30 = pWVar5.static_fields;
								(pWVar30.TestLeft).hasValue = false;
								*(undefined3 *)&(pWVar30.TestLeft).field_0x1 = 0;
								(pWVar30.TestLeft).value.x = 0.0;
								(pWVar30.TestLeft).value.y = 0.0;
								(pWVar30.TestLeft).value.z = 0.0;
								if (this._eyeT_5__9 == null) goto code_r0x02b220c0;
								pUVar11 =  UnityEngine_Component.get_gameObject(this._eyeT_5__9);
								UnityEngine_Object.Destroy(pUVar11);
								UnityEngine_Object.Destroy(this._holder_5__4);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar7 = 4;
								goto code_r0x02b1fd7c;
							}
							goto code_r0x02b220c0;
						}
					}
				}
				pSVar43 = ": scope not on";
				pSVar9 = System_String.Concat("N ",this.key,": scope not on");
				if (__this_08 != null) {
					Wardraft_Dev_SightFixSelfTest.Fail(__this_08,pSVar9,pSVar43);
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar10 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar10 = 0x0;
					func_0x026009b8(ppUVar10,0);
					if (this._eyeT_5__9 != null) {
						pUVar11 =  UnityEngine_Component.get_gameObject(this._eyeT_5__9);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar11);
						UnityEngine_Object.Destroy(this._holder_5__4);
						return false;
					}
				}
		code_r0x02b220c0:
				ThrowNullReferenceException();
			}
			break;
		case 4:
			this.__1__state = -1;
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar7 = 3;
		code_r0x02b1fd7c:
		this.__1__state = iVar7;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<NakedMatch>d__37_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<ReflexCross>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1481
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 eyeA; // 0x20
	public Vector3 centre; // 0x2C
	public Vector3 up; // 0x38
	public Vector3 eyeB; // 0x44
	public ReticleEyeGate gate; // 0x50
	public Material m; // 0x58
	public string tag; // 0x60
	public SightFixSelfTest <>4__this; // 0x68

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
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		Wardraft_Dev_SightFixSelfTest_o *pWVar2;
		int iVar3;
		int iVar4;
		uint uVar5;
		uint uVar6;
		Wardraft_Weapons_SightEye_c *pWVar7;
		bool bVar8;
		int iVar9;
		int iVar10;
		UnityEngine_Object_o *obj;
		long lVar11;
		long lVar12;
		System_Object_array *pSVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		undefined8 uVar16;
		uint uVar17;
		int iVar18;
		int iVar19;
		ulong uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		uint uVar23;
		undefined4 uVar26;
		undefined4 uVar27;
		uint *puVar24;
		Wardraft_Weapons_SightEye_StaticFields *pWVar25;
		ulong uVar28;
		int iVar29;
		ulong uVar30;
		long lVar31;
		long lVar32;
		int iVar33;
		Wardraft_Dev_SightFixSelfTest_o *__this_00;
		System_Text_StringBuilder_o *pSVar34;
		Wardraft_Dev_SightFixSelfTest_o *pWVar35;
		int iVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		double dVar41;
		System_ValueTuple_int__int__o SVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		double dVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		UnityEngine_Color_o UVar52;
		System_ValueTuple_int__int__o SStack_138;
		System_ValueTuple_int__int__o SStack_130;
		System_ValueTuple_int__int__o SStack_128;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		UnityEngine_Camera_o *pUStack_110;
		undefined8 uStack_108;
		float fStack_100;
		undefined4 uStack_fc;
		undefined4 uStack_f8;
		float fStack_f4;
		undefined8 uStack_f0;
		float fStack_e8;
		undefined4 uStack_e4;
		undefined4 uStack_e0;
		float fStack_dc;
		Wardraft_Weapons_Attachments_ReticleEyeGate_o *pWStack_d8;
		UnityEngine_Material_o *pUStack_d0;
		undefined8 uStack_c8;
		System_String_o *pSStack_c0;
		Wardraft_Dev_SightFixSelfTest_o *apWStack_b8 [2];
		System_ValueTuple_int__int__o SStack_a8;

		uStack_c8 = 0;
		pUStack_d0 = 0x0;
		apWStack_b8[0] = 0x0;
		pSStack_c0 = 0x0;
		pUStack_110 = 0x0;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			return false;
		}
		if (this.__1__state != 0) {
			return false;
		}
		fStack_100 = (this.eyeA).z;
		uStack_108._0_4_ = (this.eyeA).x;
		uStack_108._4_4_ = (this.eyeA).y;
		__this_00 = this.__4__this;
		this.__1__state = -1;
		fStack_f4 = (this.centre).z;
		uVar21 = (this.centre).x;
		uVar26 = (this.centre).y;
		fStack_e8 = (this.up).z;
		uStack_f0._0_4_ = (this.up).x;
		uStack_f0._4_4_ = (this.up).y;
		fStack_dc = (this.eyeB).z;
		uVar22 = (this.eyeB).x;
		uVar27 = (this.eyeB).y;
		pWStack_d8 = this.gate;
		uStack_fc = uVar21;
		uStack_f8 = uVar26;
		uStack_e4 = uVar22;
		uStack_e0 = uVar27;
		func_0x026009b8(&pWStack_d8);
		pUStack_d0 = this.m;
		func_0x026009b8(&pUStack_d0);
		pSStack_c0 = this.tag;
		func_0x026009b8(&pSStack_c0);
		apWStack_b8[0] = this.__4__this;
		func_0x026009b8(apWStack_b8);
		obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(obj,"__ReflexCam");
		if (obj == null) goto LAB_02b23624;
		pUStack_110 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
		func_0x026009b8(&pUStack_110,pUStack_110);
		if (((((pUStack_110 == null) || (UnityEngine_Behaviour.set_enabled(pUStack_110,false), pUStack_110 == null)) || (UnityEngine_Camera.set_clearFlags(pUStack_110,2), pUStack_110 == null)) || ((UnityEngine_Camera.set_backgroundColor(pUStack_110,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40)), pUStack_110 == 0x0 || (UnityEngine_Camera.set_nearClipPlane(pUStack_110,0.005), pUStack_110 == null)))) || ((UnityEngine_Camera.set_farClipPlane(pUStack_110,30.0), pUStack_110 == 0x0 || ((UnityEngine_Camera.set_allowMSAA(pUStack_110,false), pUStack_110 == 0x0 || (UnityEngine_Camera.set_allowHDR(pUStack_110,true), pUStack_d0 == null)))))) goto LAB_02b23624;
		UVar52 = UnityEngine_Material.GetColor(pUStack_d0,"_Reticle");
		fVar39 = UVar52.b;
		fVar38 = UVar52.g;
		fVar37 = UVar52.r;
		iVar9 = UnityEngine_QualitySettings.get_activeColorSpace();
		if (iVar9 == 1) {
			fVar37 = UnityEngine_Mathf.GammaToLinearSpace(fVar37);
			fVar38 = UnityEngine_Mathf.GammaToLinearSpace(fVar38);
			fVar39 = UnityEngine_Mathf.GammaToLinearSpace(fVar39);
		}
		if (fVar38 <= fVar39) {
			fVar38 = fVar39;
		}
		uStack_c8 = CONCAT44(uStack_c8._4_4_,fVar37 - fVar38);
		if (((pUStack_d0 == null) || (fVar38 = UnityEngine_Material.GetFloat(pUStack_d0,"_CrossInner"), pUStack_d0 == null)) || (fVar37 = UnityEngine_Material.GetFloat(pUStack_d0,"_CrossOuter"), __this_00 == null)) goto LAB_02b23624;
		lVar11 = Wardraft_Dev_SightFixSelfTest.<ReflexCross>g__Grab_30_0(0x3e800000,__this_00,0xbf,&pUStack_110,0);
		lVar12 = func_0x02600adc(float___TypeInfo,4);
		if (lVar11 == 0) goto LAB_02b23624;
		puVar24 = *(uint **)(lVar11 + 0x10);
		uVar5 = *puVar24;
		fVar38 = fVar38 / 0.000290888;
		uVar20 = 0;
		fVar39 = 0.0;
		fVar40 = 0.0;
		fVar49 = 0.0;
		fVar46 = 0.0;
		fVar48 = 0.0;
		do {
			fVar43 = ((float)(int)uVar20 + -95.0) * 0.25;
			uVar28 = 0;
			do {
				if ((uVar5 <= uVar28) || (uVar30 = *(ulong *)(puVar24 + 4), (uVar30 & 0xffffffff) <= uVar20)) goto LAB_02b23618;
				fVar44 = *(float *)(lVar11 + (uVar20 + uVar30 * uVar28) * 4 + 0x20);
				if (0.02 <= fVar44) {
					fVar45 = ((float)(int)uVar28 + -95.0) * 0.25;
					fVar50 = SQRT(fVar43 * fVar43 + fVar45 * fVar45);
					fVar51 = fVar39 + fVar44;
					if (fVar38 * 0.7 <= fVar50) {
						fVar51 = fVar39;
					}
					fVar39 = fVar51;
					fVar51 = ABS(ABS(fVar45) - ABS(fVar43));
					bVar8 = false;
					if ((fVar38 < fVar50) && (bVar8 = false, !NAN(fVar51))) {
						bVar8 = fVar51 < 2.0;
					}
					fVar51 = fVar40 + fVar44;
					if (!bVar8) {
						fVar51 = fVar40;
					}
					fVar40 = fVar51;
					if (ABS(fVar43) <= ABS(fVar45)) {
						if (fVar45 <= 0.0) {
							lVar31 = 1;
						}
						else {
							lVar31 = 0;
						}
					}
					else if (fVar43 <= 0.0) {
						lVar31 = 3;
					}
					else {
						lVar31 = 2;
					}
					if (lVar12 == 0) goto LAB_02b23624;
					if (*(uint *)(lVar12 + 0x18) <= (uint)lVar31) goto LAB_02b23618;
					lVar31 = lVar12 + lVar31 * 4;
					fVar49 = fVar49 + fVar44;
					fVar46 = fVar46 + fVar45 * fVar44;
					fVar48 = fVar48 + fVar43 * fVar44;
					*(float *)(lVar31 + 0x20) = fVar44 + *(float *)(lVar31 + 0x20);
				}
				uVar28 = uVar28 + 1;
			} while (uVar28 != 0xbf);
			uVar20 = uVar20 + 1;
		} while (uVar20 != 0xbf);
		if (fVar49 <= 0.0) {
			fVar46 = 99.0;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar46 = SQRT((fVar46 / fVar49) * (fVar46 / fVar49) + (fVar48 / fVar49) * (fVar48 / fVar49));
		}
		if (lVar12 == 0) goto LAB_02b23624;
		uVar5 = *(uint *)(lVar12 + 0x18);
		if ((uVar5 == 0) || (uVar5 == 1)) goto LAB_02b23618;
		fVar48 = *(float *)(lVar12 + 0x20);
		fVar44 = *(float *)(lVar12 + 0x24);
		fVar43 = fVar48;
		if (fVar44 <= fVar48) {
			fVar43 = fVar44;
		}
		if ((uVar5 < 3) || (uVar5 == 3)) goto LAB_02b23618;
		fVar51 = *(float *)(lVar12 + 0x28);
		fVar50 = *(float *)(lVar12 + 0x2c);
		pSVar34 = __this_00.report;
		fVar45 = fVar51;
		if (fVar50 <= fVar51) {
			fVar45 = fVar50;
		}
		if (fVar51 <= fVar50) {
			fVar51 = fVar50;
		}
		if (fVar45 <= fVar43) {
			fVar43 = fVar45;
		}
		if (fVar48 <= fVar44) {
			fVar48 = fVar44;
		}
		if (fVar48 <= fVar51) {
			fVar48 = fVar51;
		}
		pSVar13 = func_0x02600adc(object___TypeInfo,9);
		pSVar15 = pSStack_c0;
		if (pSVar13 == null) goto LAB_02b23624;
		if ((pSStack_c0 != null) && (lVar31 = func_0x02600b70(pSStack_c0,(((pSVar13.obj).klass)._1).element_class), lVar31 == 0)) goto LAB_02b23628;
		if ((int)pSVar13.Length == 0) goto LAB_02b23618;
		pSVar13[0] = pSVar15;
		func_0x026009b8(pSVar13.m_Items,pSVar15);
		SStack_a8.Item1 = 0x3e800000;
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_a8);
		if ((pIVar14 != null) && (lVar31 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar31 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 2) goto LAB_02b23618;
		pSVar13[1] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 1,pIVar14);
		SStack_128.Item1 = (int)fVar39;
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_128);
		if ((pIVar14 != null) && (lVar31 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar31 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 3) goto LAB_02b23618;
		pSVar13[2] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 2,pIVar14);
		if (*(int *)(lVar12 + 0x18) == 0) goto LAB_02b23618;
		SStack_130.Item1 = *(int *)(lVar12 + 0x20);
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_130);
		if ((pIVar14 != null) && (lVar31 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar31 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 4) goto LAB_02b23618;
		pSVar13[3] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 3,pIVar14);
		if (*(uint *)(lVar12 + 0x18) < 2) goto LAB_02b23618;
		SStack_138.Item1 = *(int *)(lVar12 + 0x24);
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_138);
		if ((pIVar14 != null) && (lVar31 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar31 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 5) goto LAB_02b23618;
		pSVar13[4] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 4,pIVar14);
		if (*(uint *)(lVar12 + 0x18) < 3) goto LAB_02b23618;
		fStack_114 = *(float *)(lVar12 + 0x28);
		pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_114);
		if ((pIVar14 != null) && (lVar31 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar31 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 6) goto LAB_02b23618;
		pSVar13[5] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 5,pIVar14);
		if (*(uint *)(lVar12 + 0x18) < 4) goto LAB_02b23618;
		fStack_118 = *(float *)(lVar12 + 0x2c);
		pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_118);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 7) goto LAB_02b23618;
		pSVar13[6] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 6,pIVar14);
		fStack_11c = fVar40;
		pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_11c);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 8) goto LAB_02b23618;
		pSVar13[7] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 7,pIVar14);
		fStack_120 = fVar46;
		pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_120);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 9) goto LAB_02b23618;
		pSVar13[8] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 8,pIVar14);
		pSVar15 = System_String.Format("        {0} REFLEX CROSSHAIR (RX) at {1} MOA/px: centre {2:F2}, arms R/L/U/D {3:F0}/{4:F0}/{5:F0}/{6:F0}, diagonals {7:F1}, centroid {8:F2} MOA from the aim point",pSVar13);
		if (pSVar34 == null) goto LAB_02b23624;
		System_Text_StringBuilder.AppendLine(pSVar34,pSVar15);
		if ((fVar49 <= 50.0) || (fVar49 * 0.01 <= fVar39)) {
			bVar8 = false;
		}
		else if (0.15 <= fVar43 / fVar49) {
			if (fVar48 / fVar49 <= 0.35) {
				if (fVar49 * 0.03 <= fVar40) {
					bVar8 = false;
				}
				else {
					bVar8 = fVar46 < 1.5;
				}
			}
			else {
				bVar8 = false;
			}
		}
		else {
			bVar8 = false;
		}
		pSVar13 = func_0x02600adc(object___TypeInfo,7);
		pSVar15 = pSStack_c0;
		if (pSVar13 == null) goto LAB_02b23624;
		if ((pSStack_c0 != null) && (lVar12 = func_0x02600b70(pSStack_c0,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((int)pSVar13.Length == 0) goto LAB_02b23618;
		pSVar13[0] = pSVar15;
		func_0x026009b8(pSVar13.m_Items,pSVar15);
		SStack_a8.Item1 = (int)fVar39;
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_a8);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 2) goto LAB_02b23618;
		pSVar13[1] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 1,pIVar14);
		SStack_128.Item1 = (int)fVar49;
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_128);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 3) goto LAB_02b23618;
		pSVar13[2] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 2,pIVar14);
		SStack_130.Item1 = (int)(fVar43 / fVar49);
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_130);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 4) goto LAB_02b23618;
		pSVar13[3] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 3,pIVar14);
		SStack_138.Item1 = (int)(fVar48 / fVar49);
		pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_138);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 5) goto LAB_02b23618;
		pSVar13[4] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 4,pIVar14);
		fStack_114 = fVar40;
		pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_114);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 6) goto LAB_02b23618;
		pSVar13[5] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 5,pIVar14);
		fStack_118 = fVar46;
		pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_118);
		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
		if ((uint)pSVar13.Length < 7) goto LAB_02b23618;
		pSVar13[6] = pIVar14;
		func_0x026009b8(pSVar13.m_Items + 6,pIVar14);
		pSVar15 = System_String.Format("{0}: reflex crosshair (resolved): centre {1:F1} of {2:F0}, arms {3:P0}-{4:P0}, diagonals {5:F1}, centroid {6:F2} MOA",pSVar13);
		if (__this_00 == null) goto LAB_02b23624;
		Wardraft_Dev_SightFixSelfTest.Check(__this_00,bVar8,pSVar15);
		Wardraft_Dev_SightFixSelfTest.<ReflexCross>g__Save_30_1(__this_00,lVar11,2,"fine",&pUStack_110,0);
		lVar11 = Wardraft_Dev_SightFixSelfTest.<ReflexCross>g__Grab_30_0(0x40966666,__this_00,0x21,&pUStack_110,0);
		if (lVar11 == 0) goto LAB_02b23624;
		fVar39 = 0.0;
		uVar20 = 0xf;
		do {
			uVar28 = 0xf;
			do {
				if ((**(uint **)(lVar11 + 0x10) <= uVar28) || (uVar30 = *(ulong *)(*(uint **)(lVar11 + 0x10) + 4), (uVar30 & 0xffffffff) <= uVar20)) goto LAB_02b23618;
				fVar40 = *(float *)(lVar11 + (uVar20 + uVar30 * uVar28) * 4 + 0x20);
				uVar28 = uVar28 + 1;
				if (fVar39 <= fVar40) {
					fVar39 = fVar40;
				}
			} while (uVar28 != 0x12);
			uVar20 = uVar20 + 1;
		} while (uVar20 != 0x12);
		fVar38 = ((fVar38 + fVar37 / 0.000290888) * 0.5) / 4.7;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar47 = (double)fVar38;
		dVar41 = (double)func_0x05699b50(dVar47,&SStack_a8);
		if (0.0 <= fVar38) {
			if (dVar41 == 0.5) {
				dVar41 = 1.0;
				goto LAB_02b22e9c;
			}
			SVar42 = (System_ValueTuple_int__int__o)(long)(dVar47 + 0.5);
		}
		else if (dVar41 == -0.5) {
			dVar41 = -1.0;
		LAB_02b22e9c:
			SVar42 = SStack_a8;
			if (((long)(double)SStack_a8 & 1U) != 0) {
				SVar42 = (System_ValueTuple_int__int__o)((double)SStack_a8 + dVar41);
			}
		}
		else {
			SVar42 = (System_ValueTuple_int__int__o)(long)(dVar47 + -0.5);
		}
		iVar9 = -0x80000000;
		if ((double)SVar42 != INFINITY) {
			iVar9 = (int)(double)SVar42;
		}
		lVar12 = func_0x02600adc(System_ValueTuple<int,_int>___TypeInfo,4);
		SStack_a8.Item1 = 0;
		SStack_a8.Item2 = 0;
		System_ValueTuple<int,_int>.ctor(&SStack_a8,1,0,Method_System_ValueTuple<int,_int>__ctor__);
		if (lVar12 == 0) goto LAB_02b23624;
		if (*(int *)(lVar12 + 0x18) != 0) {
			*(lVar12 + 0x20) = SStack_a8;
			SStack_128.Item1 = 0;
			SStack_128.Item2 = 0;
			System_ValueTuple<int,_int>.ctor(&SStack_128,-1,0,Method_System_ValueTuple<int,_int>__ctor__);
			if (1 < *(uint *)(lVar12 + 0x18)) {
				*(lVar12 + 0x28) = SStack_128;
				SStack_130.Item1 = 0;
				SStack_130.Item2 = 0;
				System_ValueTuple<int,_int>.ctor(&SStack_130,0,1,Method_System_ValueTuple<int,_int>__ctor__);
				if (2 < *(uint *)(lVar12 + 0x18)) {
					*(lVar12 + 0x30) = SStack_130;
					SStack_138.Item1 = 0;
					SStack_138.Item2 = 0;
					System_ValueTuple<int,_int>.ctor(&SStack_138,0,-1,Method_System_ValueTuple<int,_int>__ctor__);
					uVar5 = *(uint *)(lVar12 + 0x18);
					if (3 < uVar5) {
						*(lVar12 + 0x38) = SStack_138;
						if ((int)uVar5 < 1) {
							fVar38 = 99.0;
							iVar36 = 99;
							fVar37 = fVar38;
						}
						else {
							fVar38 = 99.0;
							uVar23 = 0;
							uVar6 = **(uint **)(lVar11 + 0x10);
							iVar36 = 99;
							fVar37 = fVar38;
							do {
								if (uVar23 == uVar5) goto LAB_02b23618;
								lVar31 = lVar12 + (long)(int)uVar23 * 8;
								iVar3 = *(int *)(lVar31 + 0x20);
								iVar4 = *(int *)(lVar31 + 0x24);
								iVar29 = 0;
								iVar18 = 1;
								iVar33 = iVar4 + 0x10 + iVar3 * -2;
								iVar10 = (iVar4 + 0x10) - iVar3;
								uVar17 = (iVar3 - iVar4) + 0x10;
								do {
									fVar40 = 0.0;
									lVar31 = 3;
									iVar19 = 0;
									uVar1 = uVar17;
									do {
										if (uVar6 <= uVar1) goto LAB_02b23618;
										lVar32 = *(long *)(*(uint **)(lVar11 + 0x10) + 4);
										if ((uint)lVar32 <= (uint)(iVar33 + iVar19 + iVar3)) goto LAB_02b23618;
										fVar46 = *(float *)(lVar11 + ((long)(iVar10 + iVar19) + lVar32 * (int)uVar1) * 4 + 0x20);
										uVar1 = uVar1 + iVar4;
										lVar31 = lVar31 + -1;
										if (fVar40 <= fVar46) {
											fVar40 = fVar46;
										}
										iVar19 = iVar19 + iVar3;
									} while (lVar31 != 0);
									iVar18 = iVar18 + 1;
									iVar33 = iVar33 + iVar4;
									iVar10 = iVar10 + iVar4;
									iVar29 = iVar29 + (uint)(0.5 <= fVar40);
									uVar17 = uVar17 + iVar3;
								} while (iVar18 != 0x10);
								fVar46 = 0.0;
								lVar31 = 9;
								uVar17 = iVar9 * iVar3 + iVar4 * -4 + 0x10;
								fVar40 = 0.0;
								iVar18 = iVar9 * iVar4 + 0x10;
								do {
									if ((uVar6 <= uVar17) || ((uint)lVar32 <= (uint)(iVar3 * -5 + iVar18 + iVar3))) goto LAB_02b23618;
									fVar49 = *(float *)(lVar11 + ((long)(iVar3 * -4 + iVar18) + lVar32 * (int)uVar17) * 4 + 0x20);
									lVar31 = lVar31 + -1;
									uVar17 = uVar17 + iVar4;
									fVar48 = fVar49;
									if (1.0 < fVar49) {
										fVar48 = 1.0;
									}
									if (fVar49 < 0.0) {
										fVar48 = 0.0;
									}
									fVar46 = fVar46 + fVar48;
									if (fVar40 <= fVar49) {
										fVar40 = fVar49;
									}
									iVar18 = iVar18 + iVar3;
								} while (lVar31 != 0);
								if (iVar29 <= iVar36) {
									iVar36 = iVar29;
								}
								uVar23 = uVar23 + 1;
								if (fVar46 <= fVar38) {
									fVar38 = fVar46;
								}
								if (fVar40 <= fVar37) {
									fVar37 = fVar40;
								}
							} while ((int)uVar23 < (int)uVar5);
						}
						pSVar34 = __this_00.report;
						pSVar13 = func_0x02600adc(object___TypeInfo,6);
						pSVar15 = pSStack_c0;
						if (pSVar13 == null) goto LAB_02b23624;
						if ((pSStack_c0 != null) && (lVar12 = func_0x02600b70(pSStack_c0,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02b23628:
							uVar16 = func_0x02600cac();
							FUN_02600b5c(uVar16,0);
						}
						if ((int)pSVar13.Length != 0) {
							pSVar13[0] = pSVar15;
							func_0x026009b8(pSVar13.m_Items,pSVar15);
							SStack_a8.Item1 = 0x40966666;
							pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_a8);
							if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
							if (1 < (uint)pSVar13.Length) {
								pSVar13[1] = pIVar14;
								func_0x026009b8(pSVar13.m_Items + 1,pIVar14);
								SStack_128.Item1 = (int)fVar39;
								pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_128);
								if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
								if (2 < (uint)pSVar13.Length) {
									pSVar13[2] = pIVar14;
									func_0x026009b8(pSVar13.m_Items + 2,pIVar14);
									SStack_130.Item1 = iVar36;
									pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_130);
									if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
									if (3 < (uint)pSVar13.Length) {
										pSVar13[3] = pIVar14;
										func_0x026009b8(pSVar13.m_Items + 3,pIVar14);
										SStack_138.Item1 = (int)fVar38;
										pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_138);
										if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
										if (4 < (uint)pSVar13.Length) {
											pSVar13[4] = pIVar14;
											func_0x026009b8(pSVar13.m_Items + 4,pIVar14);
											fStack_114 = fVar37;
											pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_114);
											if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
											if (5 < (uint)pSVar13.Length) {
												pSVar13[5] = pIVar14;
												func_0x026009b8(pSVar13.m_Items + 5,pIVar14);
												pSVar15 = System_String.Format("        {0} REFLEX CROSSHAIR at the Quest's {1} MOA/px: 3x3 round the aim point max {2:F2}, arms >= {3} px long, >= {4:F2} px wide, peak >= {5:F2}",pSVar13);
												if (pSVar34 != null) {
													System_Text_StringBuilder.AppendLine(pSVar34,pSVar15);
													bVar8 = false;
													pWVar2 = __this_00;
													if (0.1 <= fVar39) {
														pWVar2 = 0x0;
													}
													pWVar35 = __this_00;
													if ((1 < iVar36) && (fVar39 < 0.1)) {
														pWVar35 = pWVar2;
														if (1.9 <= fVar38) {
															bVar8 = 0.9 <= fVar37;
														}
														else {
															bVar8 = false;
														}
													}
													pSVar13 = func_0x02600adc(object___TypeInfo,5);
													pSVar15 = pSStack_c0;
													if (pSVar13 != null) {
														if ((pSStack_c0 != null) && (lVar12 = func_0x02600b70(pSStack_c0, (((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b23628;
														if ((int)pSVar13.Length != 0) {
															pSVar13[0] = pSVar15;
															func_0x026009b8(pSVar13.m_Items,pSVar15);
															SStack_a8.Item1 = (int)fVar39;
															pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_a8);
															if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1). element_class), lVar12 == 0)) goto LAB_02b23628;
															if (1 < (uint)pSVar13.Length) {
																pSVar13[1] = pIVar14;
																func_0x026009b8(pSVar13.m_Items + 1,pIVar14);
																SStack_128.Item1 = iVar36;
																pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_128);
																if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1). element_class), lVar12 == 0)) goto LAB_02b23628;
																if (2 < (uint)pSVar13.Length) {
																	pSVar13[2] = pIVar14;
																	func_0x026009b8(pSVar13.m_Items + 2,pIVar14);
																	SStack_130.Item1 = (int)fVar38;
																	pIVar14 =  func_0x02600b74(float_TypeInfo,&SStack_130);
																	if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1). element_class), lVar12 == 0)) goto LAB_02b23628;
																	if (3 < (uint)pSVar13.Length) {
																		pSVar13[3] = pIVar14;
																		func_0x026009b8(pSVar13.m_Items + 3,pIVar14);
																		SStack_138.Item1 = (int)fVar37;
																		pIVar14 =  func_0x02600b74(float_TypeInfo,&SStack_138);
																		if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar13.obj).klass)._1). element_class), lVar12 == 0)) goto LAB_02b23628;
																		if (4 < (uint)pSVar13.Length) {
																			pSVar13[4] = pIVar14;
																			func_0x026009b8(pSVar13.m_Items + 4,pIVar14);
																			pSVar15 = System_String.Format("{0}: reflex crosshair at Quest resolution: empty centre {1:F2} (< 0.1), arms {2} px long (>= 2), {3:F2} px wide (>= 2), peak {4:F2} (crisp >= 0.9)",pSVar13);
																			if (pWVar35 != null) {
																				Wardraft_Dev_SightFixSelfTest.Check(pWVar35,bVar8,pSVar15);
																				Wardraft_Dev_SightFixSelfTest.<ReflexCross>g__Save_30_1(__this_00,lVar11,8,"quest", &pUStack_110,0);
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				UnityEngine_Object.Destroy(obj);
																				pWVar7 = Wardraft_Weapons_SightEye_TypeInfo;
																				pWVar25 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
																				(pWVar25.TestRight).hasValue = false;
																				*(undefined3 *)&(pWVar25.TestRight).field_0x1 = 0;
																				(pWVar25.TestRight).value.x = 0.0;
																				(pWVar25.TestRight).value.y = 0.0;
																				(pWVar25.TestRight).value.z = 0.0;
																				pWVar25 = pWVar7.static_fields;
																				(pWVar25.TestLeft).hasValue = false;
																				*(undefined3 *)&(pWVar25.TestLeft).field_0x1 = 0;
																				(pWVar25.TestLeft).value.x = 0.0;
																				(pWVar25.TestLeft).value.y = 0.0;
																				(pWVar25.TestLeft).value.z = 0.0;
																				this.__2__current = 0x0;
																				func_0x026009b8(&this.__2__current,0);
																				this.__1__state = 1;
																				return true;
																			}
																			goto LAB_02b23624;
																		}
																	}
																}
															}
														}
														goto LAB_02b23618;
													}
												}
		LAB_02b23624:
												ThrowNullReferenceException();
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02b23618:
		ThrowIndexOutOfRangeException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<ReflexCross>d__30_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<ReticleVisibility>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1482
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 up; // 0x20
	public GameObject go; // 0x30
	public Transform lens; // 0x38
	public float[] dists; // 0x40
	public float[] rings; // 0x48
	public Vector3 rear; // 0x50
	public Vector3 axis; // 0x5C
	public Vector3 right; // 0x68
	public SightFixSelfTest <>4__this; // 0x78
	public string tag; // 0x80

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
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		UnityEngine_Vector3_o up;
		MethodInfo *pMVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_Object_o *obj;
		UnityEngine_RenderTexture_o *__this_00;
		UnityEngine_Texture2D_o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		System_Object_array *pSVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Renderer_o *pUVar7;
		System_String_o *pSVar8;
		UnityEngine_GameObject_o *__this_03;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshCollider_o *__this_04;
		UnityEngine_Mesh_o *value;
		Wardraft_Weapons_Gun_o *gun;
		UnityEngine_Material_o *__this_05;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		System_Random_o *__this_06;
		long lVar12;
		System_Collections_IEnumerator_o *pSVar13;
		undefined8 uVar14;
		MethodInfo *extraout_x1;
		uint uVar15;
		System_Object_array *pSVar16;
		ulong uVar17;
		ulong uVar18;
		UnityEngine_Vector3_StaticFields *pUVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		System_Single_array *pSVar22;
		System_Single_array *pSVar23;
		ulong uVar24;
		System_Text_StringBuilder_o *__this_07;
		Wardraft_Dev_SightFixSelfTest_o *__this_08;
		uint uVar25;
		UnityEngine_Object_o *__this_09;
		int iVar26;
		System_String_o *pSVar27;
		float fVar28;
		float fVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar34;
		undefined4 uVar35;
		double dVar32;
		double dVar33;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		float fVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		float fVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		float fVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		float fVar56;
		float fVar57;
		UnityEngine_Vector3_o UVar58;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		int iStack_1a0;
		float fStack_19c;
		int iStack_198;
		float fStack_134;
		float fStack_130;
		int iStack_12c;
		int iStack_128;
		int iStack_124;
		System_Collections_Generic_List_Enumerator_T__o SStack_120;
		float fStack_104;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		float fStack_e4;
		Wardraft_Weapons_Attachments_ReticleEyeGate_o *pWStack_e0;
		UnityEngine_Camera_o *pUStack_d8;
		UnityEngine_RenderTexture_o *pUStack_d0;
		UnityEngine_Texture2D_o *pUStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		undefined4 uStack_a4;

		fStack_e4 = 0.0;
		SStack_100._list = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		uStack_a4 = 0;
		pUStack_c8 = 0x0;
		pUStack_d0 = 0x0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		pUStack_d8 = 0x0;
		pWStack_e0 = 0x0;
		SStack_100._current = 0x0;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			__this_08 = this.__4__this;
			uVar20 = (this.up).x;
			uVar21 = (this.up).y;
			fStack_a8 = (this.up).z;
			fStack_b0 = (float)uVar20;
			fStack_ac = (float)uVar21;
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
			UnityEngine_GameObject.ctor(obj,"__RetCam");
			if (obj != null) {
				pUStack_d8 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
				func_0x026009b8((ulong)&pWStack_e0 | 8);
				if (((((pUStack_d8 != null) && (UnityEngine_Behaviour.set_enabled(pUStack_d8,false), pUStack_d8 != null)) && (UnityEngine_Camera.set_clearFlags(pUStack_d8,2), pUStack_d8 != null)) && ((UnityEngine_Camera.set_backgroundColor(pUStack_d8,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40)), pUStack_d8 != 0x0 && (UnityEngine_Camera.set_nearClipPlane(pUStack_d8,0.005), pUStack_d8 != null)))) && ((UnityEngine_Camera.set_farClipPlane(pUStack_d8,30.0), pUStack_d8 != 0x0 && ((UnityEngine_Camera.set_fieldOfView(pUStack_d8,5.0), pUStack_d8 != 0x0 && (UnityEngine_Camera.set_cullingMask(pUStack_d8,-1), pUStack_d8 != null)))))) {
					UnityEngine_Camera.set_allowMSAA(pUStack_d8,false);
					__this_00 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
					UnityEngine_RenderTexture.ctor(__this_00,0x60,0x60,0x10);
					pUStack_d0 = __this_00;
					func_0x026009b8(&pUStack_d0,__this_00);
					__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(__this_01,0x60,0x60,3,false);
					pUStack_c8 = __this_01;
					func_0x026009b8(&pUStack_c8,__this_01);
					if (pUStack_d8 != null) {
						UnityEngine_Camera.set_targetTexture(pUStack_d8,pUStack_d0);
						uStack_b8 = CONCAT44(0x1e,(float)uStack_b8);
						__this_02 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<GameObject>__ctor__);
						if ((this.go != null) && (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(this.go,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar5 != null)) {
							uVar15 = (uint)pSVar5.Length;
							if (0 < (int)uVar15) {
								uVar25 = 0;
								do {
									if (uVar15 <= uVar25) goto LAB_02b24b10;
									__this_09 = pSVar5[(int)uVar25];
									if (__this_09 == null) goto LAB_02b24b0c;
									pUVar6 =  UnityEngine_MeshFilter.get_sharedMesh(__this_09);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar4 = UnityEngine_Object.op_Equality(pUVar6,null);
									if (!bVar4) {
										pUVar6 =  UnityEngine_Component.GetComponent<object>(__this_09,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar4 = UnityEngine_Object.op_Equality(pUVar6,null);
										if (!bVar4) {
											pUVar7 =  UnityEngine_Component.GetComponent<object>(__this_09,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
											if (pUVar7 == null) goto LAB_02b24b0c;
											bVar4 = UnityEngine_Renderer.get_enabled(pUVar7);
											if (bVar4) {
												pSVar8 = UnityEngine_Object.get_name(__this_09);
												bVar4 = System_String.op_Equality(pSVar8,"Lens");
												if (!bVar4) {
													pSVar8 = UnityEngine_Object.get_name(__this_09);
													bVar4 = System_String.op_Equality(pSVar8,"FrontGlass");
													if (!bVar4) {
														pSVar8 = UnityEngine_Object.get_name(__this_09);
														bVar4 = System_String.op_Equality(pSVar8,"Flash");
														if (!bVar4) {
															pSVar8 = UnityEngine_Object.get_name(__this_09);
															bVar4 = System_String.op_Equality(pSVar8,"Beam");
															if (!bVar4) {
																pSVar8 = UnityEngine_Object.get_name(__this_09);
																bVar4 = System_String.op_Equality(pSVar8,"Dot");
																if (!bVar4) {
																	__this_03 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
																	UnityEngine_GameObject.ctor(__this_03,"__occ");
																	if (__this_03 == null) goto LAB_02b24b0c;
																	UnityEngine_GameObject.set_layer(__this_03,uStack_b8._4_4_);
																	pUVar9 = UnityEngine_GameObject.get_transform(__this_03);
																	parent = UnityEngine_Component.get_transform(__this_09);
																	if (pUVar9 == null) goto LAB_02b24b0c;
																	UnityEngine_Transform.SetParent(pUVar9,parent,false);
																	__this_04 =  UnityEngine_GameObject.AddComponent<object>(__this_03, 

																										Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
																	value = UnityEngine_MeshFilter.get_sharedMesh(__this_09);
																	if ((__this_04 == null) || (UnityEngine_MeshCollider.set_sharedMesh(__this_04,value), pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__, __this_02 == null)) goto LAB_02b24b0c;
																	pSVar16 = __this_02._items;
																	__this_02._version = __this_02._version + 1;
																	if (pSVar16 == null) goto LAB_02b24b0c;
																	uVar15 = __this_02._size;
																	if (uVar15 < (uint)pSVar16.Length) {
																		__this_02._size = uVar15 + 1;
																		pSVar16[(int)uVar15] = __this_03;
																		func_0x026009b8(pSVar16.m_Items + (int)uVar15,__this_03);
																	}
																	else {
																		System_Collections_Generic_List<object>.AddWithResize(__this_02,__this_03, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																	}
																}
															}
														}
													}
												}
											}
										}
									}
									uVar15 = (uint)pSVar5.Length;
									uVar25 = uVar25 + 1;
								} while ((int)uVar25 < (int)uVar15);
							}
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.SyncTransforms();
							bVar4 = UnityEngine_Physics.get_queriesHitBackfaces();
							UnityEngine_Physics.set_queriesHitBackfaces(true);
							if (this.lens != null) {
								UVar58 = UnityEngine_Transform.get_position(this.lens);
								uStack_c0 = UVar58._0_8_;
								uStack_b8 = CONCAT44(uStack_b8._4_4_,UVar58.z);
								if (this.go != null) {
									gun =  UnityEngine_GameObject.GetComponent<object>(this.go,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
									if (this.lens != null) {
										pWStack_e0 =  UnityEngine_Component.GetComponent<object>(this.lens,  Method_UnityEngine_Component_GetComponent<ReticleEyeGate>__);
										func_0x026009b8(&pWStack_e0,pWStack_e0);
										if (((this.lens != null) && (pUVar7 =  UnityEngine_Component.GetComponent<object>(this.lens,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar7 != null)) && (__this_05 = UnityEngine_Renderer.get_sharedMaterial(pUVar7), __this_05 != null)) {
											fVar28 = UnityEngine_Material.GetFloat(__this_05,"_CrossOuter");
											uStack_a4 = CONCAT31(uStack_a4._1_3_,0.0 < fVar28);
											pSVar23 = this.dists;
											if (pSVar23 != null) {
												if ((int)pSVar23.Length < 1) {
													fVar28 = 0.0;
													iStack_1a0 = 0;
													fStack_19c = 0.0;
													pSVar8 = 0x0;
													iStack_198 = 0;
												}
												else {
													iStack_198 = 0;
													iStack_1a0 = 0;
													fStack_19c = 0.0;
													pSVar27 = 0x0;
													pSVar8 = 0x0;
													fVar28 = 0.0;
													uVar24 = 0;
													uVar17 = pSVar23.Length & 0xffffffff;
													do {
														if (uVar17 <= uVar24) goto LAB_02b24b10;
														pSVar22 = this.rings;
														if (pSVar22 == null) goto LAB_02b24b0c;
														if (0 < (int)pSVar22.Length) {
															uVar17 = 0;
															uVar18 = pSVar22.Length & 0xffffffff;
															fVar36 = pSVar23[uVar24];
															do {
																if (uVar18 <= uVar17) goto LAB_02b24b10;
																fVar37 = pSVar22[uVar17];
																uVar15 = 4;
																if (fVar37 == 0.0) {
																	uVar15 = 1;
																}
																uVar25 = 0;
																if (uVar15 < 2) {
																	uVar15 = 1;
																}
																do {
																	uVar51 = (this.rear).x;
																	uVar52 = (this.rear).y;
																	fVar53 = (this.rear).z;
																	uVar54 = (this.axis).x;
																	uVar55 = (this.axis).y;
																	fVar56 = (this.axis).z;
																	uVar49 = (this.right).x;
																	uVar50 = (this.right).y;
																	fVar46 = (this.right).z;
																	func_0x05699b70((float)(int)uVar25 * 3.1415927 * 0.5,&fStack_130, &fStack_134);
																	fVar43 = fStack_134;
																	if (this.lens == null) goto LAB_02b24b0c;
																	fVar29 = ((float)uVar51 - fVar36 * (float)uVar54) + fVar37 * ((float)uVar49 * fStack_134 + fStack_b0 * fStack_130);
																	fVar34 = ((float)uVar52 - fVar36 * (float)uVar55) + fVar37 * ((float)uVar50 * fStack_134 + fStack_ac * fStack_130);
																	uVar14 = CONCAT44(fVar34,fVar29);
																	fVar56 = (fVar53 - fVar36 * fVar56) + fVar37 * (fStack_134 * fVar46 + fStack_130 * fStack_a8);
																	fVar53 = (float)uStack_b8 - fVar56;
																	fVar46 = (float)uStack_c0;
																	uVar18 = (ulong)uStack_c0 >> 0x20;
																	UVar58 = UnityEngine_Transform.get_forward(this.lens);
																	if (0.0 < fVar53 * UVar58.z + (fVar46 - fVar29) * UVar58.x + ((float)uVar18 - fVar34) * UVar58.y) {
																		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		uVar18 = Wardraft_Dev_SightFixSelfTest.<ReticleVisibility>g__Blocked_28_2(uVar14,fVar34,fVar56,&pWStack_e0,0);
																		if ((uVar18 & 1) == 0) {
																			uVar18._0_4_ = (this.right).x;
																			uVar18._4_4_ = (this.right).y;
																			bVar3 = fVar43 < 0.0;
																			fVar46 = (this.right).z;
																			fVar43 = -fVar46;
																			if (!bVar3) {
																				fVar43 = fVar46;
																			}
																			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			uVar18 = CONCAT44(-(float)uVar18._4_4_, -(float)(undefined4)uVar18) ^ (CONCAT44(-(float)uVar18._4_4_, -(float)(undefined4)uVar18) ^ uVar18) & ~CONCAT44((int)((uint)bVar3 << 0x1f) >> 0x1f, (int)((uint)bVar3 << 0x1f) >> 0x1f);
																			fVar46 = fVar56 + fVar43 * 0.064;
																			fVar29 = fVar29 + (float)uVar18 * 0.064;
																			fVar43 = fVar34 + (float)(uVar18 >> 0x20) * 0.064;
																			Wardraft_Dev_SightFixSelfTest.<ReticleVisibility>g__Eyes_28_0(uVar14,fVar34,fVar56,CONCAT44(fVar43,fVar29),fVar43, fVar46,&pWStack_e0,0);
																			if ((gun == null) || (gun.EyePick == null)) goto LAB_02b24b0c;
																			if (gun.EyePick._Eye_k__BackingField == 0) {
																				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				uVar18 = Wardraft_Dev_SightFixSelfTest.<ReticleVisibility>g__Render_28_3(uVar14,fVar34,fVar56,&fStack_e4, &pWStack_e0,0);
																				if ((1.5 < fStack_e4) || ((uVar18 & 1) == 0)) {
																					if (pSVar8 == null) {
																						SStack_120._list._0_4_ = fVar36 * 100.0;
																						pIVar10 =  func_0x02600b74(float_TypeInfo,&SStack_120);
																						fStack_104 = fVar37 * 1000.0;
																						pIVar11 =  func_0x02600b74(float_TypeInfo,&fStack_104);
																						pSVar8 = System_String.Format("eye {0:F0} cm back, {1:F0} mm off",pIVar10,pIVar11);
																					}
																				}
																				else {
																					fStack_19c = (float)((int)fStack_19c + 1);
																				}
																				if (pUStack_d8 == null) goto LAB_02b24b0c;
																				pUVar9 = UnityEngine_Component.get_transform(pUStack_d8);
																				uVar14 = uStack_c0;
																				fVar53 = (float)uStack_b8;
																				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				fVar53 = fVar53 - fVar46;
																				fVar56 = (float)uVar14 - fVar29;
																				fVar34 = (float)((ulong)uVar14 >> 0x20) - fVar43;
																				fVar40 = SQRT(fVar53 * fVar53 + fVar56 * fVar56 + fVar34 * fVar34);
																				if (fVar40 <= 1e-05) {
																					pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
																					uVar14._0_4_ = (pUVar19.zeroVector).x;
																					uVar14._4_4_ = (pUVar19.zeroVector).y;
																					fVar53 = (pUVar19.zeroVector).z;
																				}
																				else {
																					uVar14 = CONCAT44(fVar34 / fVar40,fVar56 / fVar40);
																					fVar53 = fVar53 / fVar40;
																				}
																				UVar58.y = fStack_ac;
																				UVar58.x = fStack_b0;
																				UVar58.z = fStack_a8;
																				forward.z = fVar53;
																				forward.x = (float)(int)uVar14;
																				forward.y = (float)(int)((ulong)uVar14 >> 0x20);
																				rotation = UnityEngine_Quaternion.LookRotation(forward,UVar58);
																				if (pUVar9 == null) goto LAB_02b24b0c;
																				position.y = fVar43;
																				position.x = fVar29;
																				position.z = fVar46;
																				UnityEngine_Transform.SetPositionAndRotation(pUVar9,position,rotation);
																				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				fVar28 = (float)((int)fVar28 + 1);
																				iStack_198 = iStack_198 + 1;
																				uVar18 = Wardraft_Dev_SightFixSelfTest.<ReticleVisibility>g__AnyRed_28_1(&pWStack_e0,0);
																				if ((uVar18 & 1) == 0) {
																					iStack_1a0 = iStack_1a0 + 1;
																				}
																				else if (pSVar27 == null) {
																					SStack_120._list._0_4_ = fVar36 * 100.0;
																					pIVar10 =  func_0x02600b74(float_TypeInfo,&SStack_120);
																					fStack_104 = fVar37 * 1000.0;
																					pIVar11 =  func_0x02600b74(float_TypeInfo,&fStack_104);
																					pSVar27 = System_String.Format("aim eye {0:F0} cm back, {1:F0} mm off",pIVar10,pIVar11);
																				}
																			}
																		}
																	}
																	uVar25 = uVar25 + 1;
																} while (uVar15 != uVar25);
																uVar17 = uVar17 + 1;
																uVar15 = (uint)pSVar22.Length;
																uVar18 = (ulong)uVar15;
															} while ((long)uVar17 < (long)(int)uVar15);
														}
														uVar15 = (uint)pSVar23.Length;
														uVar17 = (ulong)uVar15;
														uVar24 = uVar24 + 1;
													} while ((long)uVar24 < (long)(int)uVar15);
												}
												pSVar23 = this.dists;
												if (pSVar23 != null) {
													if ((int)pSVar23.Length == 0) goto LAB_02b24b10;
													uVar41 = (this.axis).x;
													uVar42 = (this.axis).y;
													fVar36 = pSVar23[0];
													uVar44 = (this.right).x;
													uVar45 = (this.right).y;
													uVar30 = (this.rear).x;
													uVar35 = (this.rear).y;
													fVar56 = (this.right).z;
													fVar46 = (float)uVar30 - (float)uVar41 * fVar36;
													fVar53 = (float)uVar35 - (float)uVar42 * fVar36;
													fVar43 = (this.rear).z - (this.axis).z * fVar36;
													fVar29 = fVar43 - fVar56 * 0.0318;
													fVar36 = fVar46 + (float)uVar44 * -0.0318;
													fVar37 = fVar53 + (float)uVar45 * -0.0318;
													fVar46 = fVar46 + (float)uVar44 * 0.0322;
													fVar53 = fVar53 + (float)uVar45 * 0.0322;
													fVar43 = fVar43 + fVar56 * 0.0322;
													if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Dev_SightFixSelfTest.<ReticleVisibility>g__Eyes_28_0(CONCAT44(fVar37,fVar36),fVar37,fVar29,CONCAT44(fVar53,fVar46), fVar53,fVar43,&pWStack_e0,0);
													if ((gun != null) && (gun.EyePick != null)) {
														iVar1 = gun.EyePick._Switches_k__BackingField;
														__this_06 = func_0x02600c80(System_Random_TypeInfo);
														System_Random.ctor(__this_06,5);
														if (__this_06 != null) {
															iVar26 = 200;
															do {
																fVar57 = (this.right).z;
																uVar47 = (this.right).x;
																uVar48 = (this.right).y;
																dVar32 = (double)(*(__this_06.klass.vtable)._8_NextDouble.methodPtr) (__this_06, (__this_06.klass.vtable)._8_NextDouble. method);
																fVar40 = fStack_a8;
																fVar34 = fStack_ac;
																fVar56 = fStack_b0;
																dVar33 = (double)(*(__this_06.klass.vtable)._8_NextDouble.methodPtr) (__this_06, (__this_06.klass.vtable)._8_NextDouble. method);
																if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																fVar31 = (float)dVar32 + -0.5;
																fVar38 = (float)dVar33 + -0.5;
																fVar39 = ((float)uVar47 * fVar31 + fVar56 * fVar38) * 0.002;
																fVar34 = ((float)uVar48 * fVar31 + fVar34 * fVar38) * 0.002;
																fVar40 = (fVar57 * fVar31 + fVar40 * fVar38) * 0.002;
																fVar56 = fVar37 + fVar34;
																fVar34 = fVar53 + fVar34;
																Wardraft_Dev_SightFixSelfTest.<ReticleVisibility>g__Eyes_28_0(CONCAT44(fVar56,fVar36 + fVar39),fVar56,fVar29 + fVar40, CONCAT44(fVar34,fVar46 + fVar39),fVar34,fVar43 + fVar40, &pWStack_e0,0);
																iVar26 = iVar26 + -1;
															} while (iVar26 != 0);
															if (gun.EyePick != null) {
																iVar26 = gun.EyePick._Switches_k__BackingField;
																if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																UnityEngine_Physics.set_queriesHitBackfaces(bVar4);
																if (__this_02 != null) {
																	iVar26 = iVar26 - iVar1;
																	System_Collections_Generic_List<object>.GetEnumerator(&SStack_120,__this_02,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
																	SStack_100._list =  CONCAT44(SStack_120._list._4_4_,SStack_120._list._0_4_);
																	SStack_100._index = SStack_120._index;
																	SStack_100._version = SStack_120._version;
																	SStack_100._current = SStack_120._current;
																	while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100, 

																										Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar10 = SStack_100._current, bVar4) {
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.Destroy(pIVar10);
																	}
																	System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	UnityEngine_Object.Destroy(obj);
																	if (pUStack_d0 != null) {
																		UnityEngine_RenderTexture.Release(pUStack_d0);
																		UnityEngine_Object.Destroy(pUStack_c8);
																		pSVar5 =  func_0x02600adc(object___TypeInfo,5);
																		SStack_120._list._0_4_ = fStack_19c;
																		pIVar10 =  func_0x02600b74(int_TypeInfo,&SStack_120);
																		if (pSVar5 != null) {
																			if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5.obj).klass)._1) .element_class), lVar12 == 0)) {
		LAB_02b24b14:
																				uVar14 = func_0x02600cac();
																				FUN_02600b5c(uVar14,0);
																			}
																			if ((int)pSVar5.Length != 0) {
																				pSVar5[0] = pIVar10;
																				func_0x026009b8(pSVar5.m_Items,pIVar10);
																				fStack_104 = fVar28;
																				pIVar10 =  func_0x02600b74(int_TypeInfo,&fStack_104);
																				if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5.obj).klass). _1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																				if (1 < (uint)pSVar5.Length) {
																					pSVar5[1] = pIVar10;
																					func_0x026009b8(pSVar5.m_Items + 1,pIVar10);
																					iStack_124 = iStack_1a0;
																					pIVar10 =  func_0x02600b74(int_TypeInfo,&iStack_124);
																					if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5.obj).klass) ._1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																					if (2 < (uint)pSVar5.Length) {
																						pSVar5[2] = pIVar10;
																						func_0x026009b8(pSVar5.m_Items + 2,pIVar10);
																						iStack_128 = iStack_198;
																						pIVar10 =  func_0x02600b74(int_TypeInfo,&iStack_128);
																						if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																						if (3 < (uint)pSVar5.Length) {
																							pSVar5[3] = pIVar10;
																							func_0x026009b8(pSVar5.m_Items + 3,pIVar10);
																							iStack_12c = iVar26;
																							pIVar10 =  func_0x02600b74(int_TypeInfo,&iStack_12c);
																							if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5.obj). klass)._1). element_class), lVar12 == 0)) goto LAB_02b24b14;
																							if (4 < (uint)pSVar5.Length) {
																								pSVar5[4] = pIVar10;
																								func_0x026009b8(pSVar5.m_Items + 4,pIVar10);
																								pSVar27 = System_String.Format("dot drawn for the aiming eye {0}/{1}, other eye clear {2}/{3}, flips under jitter {4}",pSVar5);
																								if (__this_08 != null) {
																									__this_08.lastVis = pSVar27;
																									func_0x026009b8();
																									pSVar5 =  func_0x02600adc(object___TypeInfo,4);
																									if (pSVar5 != null) {
																										pSVar27 = this.tag;
																										if ((pSVar27 != null) && (lVar12 = func_0x02600b70(pSVar27,(((pSVar5. obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																										if ((int)pSVar5.Length != 0) {
																											pSVar5[0] = pSVar27;
																											func_0x026009b8(pSVar5.m_Items,pSVar27);
																											SStack_120._list._0_4_ = (float)((int)fVar28 - (int)fStack_19c);
																											pIVar10 =  func_0x02600b74(int_TypeInfo, &SStack_120);
																											if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5. obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																										if (1 < (uint)pSVar5.Length) {
																											pSVar5[1] = pIVar10;
																											func_0x026009b8(pSVar5.m_Items + 1,pIVar10);
																											fStack_104 = fVar28;
																											pIVar10 =  func_0x02600b74(int_TypeInfo, &fStack_104);
																											if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar5. obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																										if (2 < (uint)pSVar5.Length) {
																											pSVar5[2] = pIVar10;
																											func_0x026009b8(pSVar5.m_Items + 2,pIVar10);
																											if ((pSVar8 != null) && (lVar12 = func_0x02600b70(pSVar8,(((pSVar5. obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02b24b14;
																										if (3 < (uint)pSVar5.Length) {
																											pSVar5[3] = pSVar8;
																											func_0x026009b8(pSVar5.m_Items + 3,pSVar8);
																											pSVar8 = System_String.Format("{0}: the dot is not drawn for the aiming eye from {1}/{2} eyes that see the glass centre (first: {3})",pSVar5);
																											Wardraft_Dev_SightFixSelfTest.Check(__this_08, 0 < (int)fVar28 && (float)((int)fVar28 - (int)fStack_19c) == 0.0,pSVar8);
																											__this_07 = __this_08.report;
																											pSVar8 = this.tag;
																											iStack_124 = iStack_198 - iStack_1a0;
																											pIVar10 =  func_0x02600b74(int_TypeInfo, &iStack_124);
																											iStack_128 = iStack_198;
																											pIVar11 =  func_0x02600b74(int_TypeInfo, &iStack_128);
																											pSVar8 = System_String.Format("        {0}: the other eye sees the dot {1}/{2} (both eyes = intended since 2026-11-19)", pSVar8, pIVar10,pIVar11);
																											if (__this_07 != null) {
																												System_Text_StringBuilder.AppendLine(__this_07,pSVar8);
																												pSVar8 = this.tag;
																												iStack_12c = iVar26;
																												pIVar10 =  func_0x02600b74(int_TypeInfo, &iStack_12c);
																												pSVar8 = System_String.Format("{0}: the aiming eye flipped {1} times under 1 mm tracking jitter (hysteresis)", pSVar8, pIVar10);
																												Wardraft_Dev_SightFixSelfTest.Check(__this_08,iVar26 == 0,pSVar8);
																												pSVar23 = this.dists;
																												if (pSVar23 != null) {
																													if ((int)pSVar23.Length != 0) {
																														up.y = fStack_ac;
																														up.x = fStack_b0;
																														up.z = fStack_a8;
																														pSVar13 = Wardraft_Dev_SightFixSelfTest.StereoAndSize(__this_08,this.tag,gun,pWStack_e0, this.lens,this.rear,this.axis, this.right,up,pSVar23[0]);
																										this.__2__current = pSVar13;
																										func_0x026009b8(&this.__2__current,pSVar13);
																										this.__1__state = 1;
																										return true;
																										}
																										goto LAB_02b24b10;
																										}
																										}
																										goto LAB_02b24b0c;
																										}
																										}
																										}
																										}
																										goto LAB_02b24b10;
																									}
																								}
																								goto LAB_02b24b0c;
																							}
																						}
																					}
																				}
																			}
		LAB_02b24b10:
																			ThrowIndexOutOfRangeException();
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		LAB_02b24b0c:
			ThrowNullReferenceException();
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<ReticleVisibility>d__28_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<ScopeEyeCheck>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1483
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 lensPos; // 0x20
	public Vector3 up; // 0x2C
	public Vector3 axis; // 0x38
	public Vector3 right; // 0x44
	public Transform eyeT; // 0x50
	private SightFixSelfTest.<>c__DisplayClass36_0 <>8__1; // 0x58
	public ScopeView scope; // 0x88
	public SightFixSelfTest <>4__this; // 0x90
	public string tag; // 0x98
	private GameObject <wall>5__2; // 0xA0
	private Material <mat>5__3; // 0xA8
	private GameObject <camGo>5__4; // 0xB0
	private Vector3 <aim>5__5; // 0xB8
	private Vector3 <other>5__6; // 0xC4
	private float <mAim>5__7; // 0xD0
	private int <retAim>5__8; // 0xD4
	private float <mOther>5__9; // 0xD8
	private int <retOther>5__10; // 0xDC
	private int <sw0>5__11; // 0xE0
	private Random <jr>5__12; // 0xE8
	private int <f>5__13; // 0xF0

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
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o *pUVar1;
		int iVar2;
		Wardraft_Weapons_SightEye_c *pWVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Camera_o *pUVar6;
		UnityEngine_RenderTexture_o **ppUVar7;
		UnityEngine_Texture2D_o *__this_02;
		UnityEngine_Transform_o **ppUVar8;
		System_Random_o *pSVar9;
		System_Object_array *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		UnityEngine_RenderTexture_o *pUVar13;
		undefined8 uVar14;
		MethodInfo *extraout_x1;
		int iVar15;
		Wardraft_Weapons_SightEye_StaticFields *pWVar16;
		Wardraft_Weapons_SightEye_EyePick_o *pWVar17;
		UnityEngine_GameObject_o **ppUVar18;
		Wardraft_Dev_SightFixSelfTest___c__DisplayClass36_0_o *pWVar19;
		Wardraft_Dev_SightFixSelfTest_o *__this_03;
		UnityEngine_Object_o *obj;
		bool ok;
		UnityEngine_Texture2D_o **ppUVar20;
		System_Text_StringBuilder_o *__this_04;
		UnityEngine_Material_o **ppUVar21;
		System_String_o *pSVar22;
		undefined4 uVar23;
		float fVar24;
		float fVar25;
		undefined4 uVar26;
		undefined4 uVar28;
		double dVar27;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		float fVar37;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Color_o value_00;
		UnityEngine_Quaternion_o UVar46;
		int iStack_b8;
		int iStack_b4;
		System_Nullable_Vector3__o SStack_b0;
		System_Nullable_Vector3__o SStack_a0;
		float fStack_58;
		int iStack_54;

		switch(this.__1__state) {
		case 0:
			fVar25 = (this.lensPos).x;
			fVar37 = (this.lensPos).y;
			fVar40 = (this.lensPos).z;
			fVar39 = (this.up).x;
			fVar41 = (this.up).y;
			fVar24 = (this.up).z;
			this.__1__state = -1;
			(this.__8__1).lensPos.x = fVar25;
			(this.__8__1).lensPos.y = fVar37;
			(this.__8__1).lensPos.z = fVar40;
			(this.__8__1).up.x = fVar39;
			(this.__8__1).up.y = fVar41;
			(this.__8__1).up.z = fVar24;
			pUVar4 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar18 = &this._wall_5__2;
			*ppUVar18 = pUVar4;
			func_0x026009b8(ppUVar18,pUVar4);
			if (*ppUVar18 != null) {
				UnityEngine_Object.set_name(*ppUVar18,"__ScopeEyeWall");
				shader = UnityEngine_Shader.Find("Unlit/Color");
				__this_00 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(__this_00,shader);
				if (__this_00 != null) {
					value_00.b = 1.0;
					value_00.a = 1.0;
					value_00.r = 1.0;
					value_00.g = 1.0;
					UnityEngine_Material.set_color(__this_00,value_00);
					ppUVar21 = &this._mat_5__3;
					*ppUVar21 = __this_00;
					func_0x026009b8(ppUVar21,__this_00);
					if ((this._wall_5__2 != null) && (__this_01 =  UnityEngine_GameObject.GetComponent<object>(this._wall_5__2,  Method_UnityEngine_GameObject_GetComponent<Renderer>__), __this_01 != null)) {
						UnityEngine_Renderer.set_sharedMaterial(__this_01,*ppUVar21);
						if (*ppUVar18 != null) {
							pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar18);
							fVar40 = (this.axis).x;
							fVar24 = (this.axis).y;
							fVar25 = (this.axis).z;
							fVar41 = (this.__8__1).lensPos.z;
							fVar37 = (this.__8__1).lensPos.x;
							fVar39 = (this.__8__1).lensPos.y;
							UVar46 = UnityEngine_Quaternion.LookRotation(this.axis,(this.__8__1).up);
							if (pUVar5 != null) {
								position.z = fVar41 + fVar25 * 20.0;
								position.y = fVar39 + fVar24 * 20.0;
								position.x = fVar37 + fVar40 * 20.0;
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar46);
								if ((*ppUVar18 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar18), pUVar5 != null)) {
									value.z = 0.2;
									value.x = 30.0;
									value.y = 30.0;
									UnityEngine_Transform.set_localScale(pUVar5,value);
									pUVar4 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(pUVar4,"__ScopeEyeCam");
									ppUVar18 = &this._camGo_5__4;
									*ppUVar18 = pUVar4;
									func_0x026009b8(ppUVar18,pUVar4);
									if (*ppUVar18 != null) {
										pUVar6 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar18,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
										pWVar19 = &this.__8__1;
										pWVar19.cam = pUVar6;
										func_0x026009b8(pWVar19,pUVar6);
										if (pWVar19.cam != null) {
											UnityEngine_Behaviour.set_enabled(pWVar19.cam,false);
											if (pWVar19.cam != null) {
												UnityEngine_Camera.set_clearFlags(pWVar19.cam,2);
												if (pWVar19.cam != null) {
													UnityEngine_Camera.set_backgroundColor(pWVar19.cam, (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
													if (pWVar19.cam != null) {
														UnityEngine_Camera.set_nearClipPlane(pWVar19.cam,0.005);
														if (pWVar19.cam != null) {
															UnityEngine_Camera.set_fieldOfView(pWVar19.cam,12.0);
															if (pWVar19.cam != null) {
																UnityEngine_Camera.set_farClipPlane(pWVar19.cam,50.0);
																pUVar13 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
																UnityEngine_RenderTexture.ctor(pUVar13,0x60,0x60,0x10);
																ppUVar7 = &(this.__8__1).rt;
																*ppUVar7 = pUVar13;
																func_0x026009b8(ppUVar7,pUVar13);
																__this_02 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
																UnityEngine_Texture2D.ctor(__this_02,0x60,0x60,3,false);
																ppUVar20 = &(this.__8__1).tex;
																*ppUVar20 = __this_02;
																func_0x026009b8(ppUVar20,__this_02);
																pUVar6 = (this.__8__1).cam;
																if (pUVar6 != null) {
																	UnityEngine_Camera.set_targetTexture(pUVar6,(this.__8__1).rt);
																	pUVar1 = &this.axis;
																	uVar23 = pUVar1.x;
																	uVar28 = pUVar1.y;
																	uVar34 = (this.right).x;
																	uVar35 = (this.right).y;
																	uVar30 = (this.__8__1).lensPos.x;
																	uVar32 = (this.__8__1).lensPos.y;
																	UVar44 = *pUVar1;
																	fVar40 = (this.right).z;
																	fVar25 = (float)uVar30 + (float)uVar23 * -0.07;
																	fVar37 = (float)uVar32 + (float)uVar28 * -0.07;
																	pUVar5 = this.eyeT;
																	fVar24 = (this.__8__1).lensPos.z - (this.axis).z * 0.07;
																	UVar45 = (this.__8__1).up;
																	(this._other_5__6).x = fVar25 + (float)uVar34 * 0.064;
																	(this._other_5__6).y = fVar37 + (float)uVar35 * 0.064;
																	(this._other_5__6).z = fVar24 + fVar40 * 0.064;
																	position_00.y = fVar37;
																	position_00.x = fVar25;
																	(this._aim_5__5).x = fVar25;
																	(this._aim_5__5).y = fVar37;
																	(this._aim_5__5).z = fVar24;
																	UVar46 = UnityEngine_Quaternion.LookRotation(UVar44,UVar45);
																	if (pUVar5 != null) {
																		position_00.z = fVar24;
																		UnityEngine_Transform.SetPositionAndRotation(pUVar5,position_00,UVar46);
																		pUVar5 = this.eyeT;
																		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0)
																		{
																			func_0x02600b6c();
																		}
																		ppUVar8 = &Wardraft_Weapons_ScopeView. TestEye;
																		*ppUVar8 = pUVar5;
																		func_0x026009b8(ppUVar8,pUVar5);
																		SStack_a0.hasValue = false;
																		SStack_a0._1_3_ = 0;
																		SStack_a0.value.x = 0.0;
																		SStack_a0.value.y = 0.0;
																		SStack_a0.value.z = 0.0;
																		System_Nullable<Vector3>.ctor(&SStack_a0,this._aim_5__5,  Method_System_Nullable<Vector3>__ctor__);
																		pWVar16 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
																		(pWVar16.TestLeft).value.y = SStack_a0.value.y;
																		(pWVar16.TestLeft).value.z = SStack_a0.value.z;
																		(pWVar16.TestLeft).hasValue = SStack_a0.hasValue;
																		*(undefined3 *)&(pWVar16.TestLeft).field_0x1 = SStack_a0._1_3_;
																		(pWVar16.TestLeft).value.x = SStack_a0.value.x;
																		SStack_b0.hasValue = false;
																		SStack_b0._1_3_ = 0;
																		SStack_b0.value.x = 0.0;
																		SStack_b0.value.y = 0.0;
																		SStack_b0.value.z = 0.0;
																		System_Nullable<Vector3>.ctor(&SStack_b0,this._other_5__6,  Method_System_Nullable<Vector3>__ctor__);
																		pWVar16 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
																		(pWVar16.TestRight).value.y = SStack_b0.value.y;
																		(pWVar16.TestRight).value.z = SStack_b0.value.z;
																		(pWVar16.TestRight).hasValue = SStack_b0.hasValue;
																		*(undefined3 *)&(pWVar16.TestRight).field_0x1 = SStack_b0._1_3_;
																		(pWVar16.TestRight).value.x = SStack_b0.value.x;
																		this.__2__current = 0x0;
																		func_0x026009b8(&this.__2__current,0);
																		this.__1__state = 1;
																		return true;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02b259fc;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar15 = 2;
			goto code_r0x02b25414;
		case 2:
			this.__1__state = -1;
			fVar25 = (this._aim_5__5).x;
			fVar40 = (this._aim_5__5).y;
			fVar24 = (this._aim_5__5).z;
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo,method);
			}
			fVar40 = (float)Wardraft_Dev_SightFixSelfTest.<ScopeEyeCheck>g__Mean_36_0(fVar25,fVar40,fVar24,&this._retAim_5__8,&this.__8__1,0);
			fVar37 = (this._other_5__6).x;
			fVar24 = (this._other_5__6).y;
			fVar25 = (this._other_5__6).z;
			this._mAim_5__7 = fVar40;
			fVar40 = (float)Wardraft_Dev_SightFixSelfTest.<ScopeEyeCheck>g__Mean_36_0(fVar37,fVar24,fVar25,&this._retOther_5__10,&this.__8__1,0);
			this._mOther_5__9 = fVar40;
			if ((this.scope == null) || (pWVar17 = this.scope.EyePick, pWVar17 == null)) goto code_r0x02b259fc;
			this._sw0_5__11 = pWVar17._Switches_k__BackingField;
			pSVar9 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(pSVar9,9);
			this._jr_5__12 = pSVar9;
			func_0x026009b8(&this._jr_5__12,pSVar9);
			this._f_5__13 = 0;
			break;
		case 3:
			__this_03 = this.__4__this;
			this.__1__state = -1;
			iVar15 = this._f_5__13 + 1;
			this._f_5__13 = iVar15;
			if (0x3b < iVar15) {
				if (((this.scope != null) && (pWVar17 = this.scope.EyePick, pWVar17 != null)) && (__this_03 != null)) {
					iVar15 = pWVar17._Switches_k__BackingField;
					iVar2 = this._sw0_5__11;
					__this_04 = __this_03.report;
					pSVar10 = func_0x02600adc(object___TypeInfo,7);
					if (pSVar10 != null) {
						pSVar22 = this.tag;
						if ((pSVar22 != null) && (lVar11 = func_0x02600b70(pSVar22,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
						if ((int)pSVar10.Length == 0) goto code_r0x02b25a00;
						pSVar10[0] = pSVar22;
						func_0x026009b8(pSVar10.m_Items,pSVar22);
						if (this.scope == null) goto code_r0x02b259fc;
						SStack_a0._0_4_ = this.scope._AimEyeIndex_k__BackingField;
						pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_a0);
						if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) {
		code_r0x02b25a04:
							uVar14 = func_0x02600cac();
							FUN_02600b5c(uVar14,0);
						}
						if (1 < (uint)pSVar10.Length) {
							pSVar10[1] = pIVar12;
							func_0x026009b8(pSVar10.m_Items + 1,pIVar12);
							SStack_b0._0_4_ = this._mAim_5__7;
							pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_b0);
							if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
							if (2 < (uint)pSVar10.Length) {
								pSVar10[2] = pIVar12;
								func_0x026009b8(pSVar10.m_Items + 2,pIVar12);
								iStack_54 = this._retAim_5__8;
								pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_54);
								if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
								if (3 < (uint)pSVar10.Length) {
									pSVar10[3] = pIVar12;
									func_0x026009b8(pSVar10.m_Items + 3,pIVar12);
									fStack_58 = this._mOther_5__9;
									pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_58);
									if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
									if (4 < (uint)pSVar10.Length) {
										pSVar10[4] = pIVar12;
										func_0x026009b8(pSVar10.m_Items + 4,pIVar12);
										iStack_b4 = this._retOther_5__10;
										pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_b4);
										if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
										if (5 < (uint)pSVar10.Length) {
											pSVar10[5] = pIVar12;
											iVar15 = iVar15 - iVar2;
											func_0x026009b8(pSVar10.m_Items + 5,pIVar12);
											iStack_b8 = iVar15;
											pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_b8);
											if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
											if (6 < (uint)pSVar10.Length) {
												pSVar10[6] = pIVar12;
												func_0x026009b8(pSVar10.m_Items + 6,pIVar12);
												pSVar22 = System_String.Format("        {0} scope per eye: aiming eye {1} sees {2:F2} ({3} reticle px), the other eye {4:F2} ({5} reticle px), flips {6}",pSVar10);
												if (__this_04 != null) {
													System_Text_StringBuilder.AppendLine(__this_04,pSVar22);
													fVar40 = this._mAim_5__7;
													if ((fVar40 <= 0.5) || (this._mOther_5__9 <= 0.5)) {
														ok = false;
													}
													else if (ABS(this._mOther_5__9 - fVar40) <= fVar40 * 0.1) {
														if (this._retAim_5__8 < 6) {
															ok = false;
														}
														else {
															ok = 5 < this._retOther_5__10;
														}
													}
													else {
														ok = false;
													}
													pSVar10 = func_0x02600adc(object___TypeInfo,7);
													if (pSVar10 != null) {
														pSVar22 = this.tag;
														if ((pSVar22 != null) && (lVar11 = func_0x02600b70(pSVar22,(((pSVar10.obj).klass)._1). element_class), lVar11 == 0)) goto code_r0x02b25a04;
														if ((int)pSVar10.Length != 0) {
															pSVar10[0] = pSVar22;
															func_0x026009b8(pSVar10.m_Items,pSVar22);
															SStack_a0._0_4_ = this._mAim_5__7;
															pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_a0);
															if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1). element_class), lVar11 == 0)) goto code_r0x02b25a04;
															if (1 < (uint)pSVar10.Length) {
																pSVar10[1] = pIVar12;
																func_0x026009b8(pSVar10.m_Items + 1,pIVar12);
																SStack_b0._0_4_ = this._mOther_5__9;
																pIVar12 = func_0x02600b74(float_TypeInfo,&SStack_b0);
																if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1). element_class), lVar11 == 0)) goto code_r0x02b25a04;
																if (2 < (uint)pSVar10.Length) {
																	pSVar10[2] = pIVar12;
																	func_0x026009b8(pSVar10.m_Items + 2,pIVar12);
																	iStack_54 = this._retAim_5__8;
																	pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_54);
																	if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1). element_class), lVar11 == 0)) goto code_r0x02b25a04;
																	if (3 < (uint)pSVar10.Length) {
																		pSVar10[3] = pIVar12;
																		func_0x026009b8(pSVar10.m_Items + 3,pIVar12);
																		fStack_58 = (float)this._retOther_5__10;
																		pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_58);
																		if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1). element_class), lVar11 == 0)) goto code_r0x02b25a04;
																		if (4 < (uint)pSVar10.Length) {
																			pSVar10[4] = pIVar12;
																			func_0x026009b8(pSVar10.m_Items + 4,pIVar12);
																			if (this.scope == null) goto code_r0x02b259fc;
																			iStack_b4 = this.scope._AimEyeIndex_k__BackingField;
																			pIVar12 =  func_0x02600b74(int_TypeInfo,&iStack_b4);
																			if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
																			if (5 < (uint)pSVar10.Length) {
																				pSVar10[5] = pIVar12;
																				func_0x026009b8(pSVar10.m_Items + 5,pIVar12);
																				iStack_b8 = iVar15;
																				pIVar12 =  func_0x02600b74(int_TypeInfo,&iStack_b8);
																				if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass). _1).element_class), lVar11 == 0)) goto code_r0x02b25a04;
																				if (6 < (uint)pSVar10.Length) {
																					pSVar10[6] = pIVar12;
																					func_0x026009b8(pSVar10.m_Items + 6,pIVar12);
																					pSVar22 = System_String.Format("{0}: scope per eye wrong: both eyes must see the picture (aim {1:F2}, other {2:F2}) AND the reticle (aim {3} px, other {4} px), aim eye {5}, flips {6}",pSVar10);
																					if (__this_03 != null) {
																						Wardraft_Dev_SightFixSelfTest.Check(__this_03,ok,pSVar22);
																						obj = this._wall_5__2;
																						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0)
																						{
																							func_0x02600b6c();
																						}
																						UnityEngine_Object.Destroy(obj);
																						UnityEngine_Object.Destroy(this._mat_5__3);
																						UnityEngine_Object.Destroy(this._camGo_5__4);
																						pUVar13 = (this.__8__1).rt;
																						if (pUVar13 != null) {
																							UnityEngine_RenderTexture.Release(pUVar13);
																							UnityEngine_Object.Destroy((this.__8__1).tex);
																							pWVar3 = Wardraft_Weapons_SightEye_TypeInfo;
																							pWVar16 = Wardraft_Weapons_SightEye_TypeInfo. static_fields;
																							(pWVar16.TestRight).hasValue = false;
																							*(undefined3 *)&(pWVar16.TestRight).field_0x1 = 0;
																							(pWVar16.TestRight).value.x = 0.0;
																							(pWVar16.TestRight).value.y = 0.0;
																							(pWVar16.TestRight).value.z = 0.0;
																							pWVar16 = pWVar3.static_fields;
																							(pWVar16.TestLeft).hasValue = false;
																							*(undefined3 *)&(pWVar16.TestLeft).field_0x1 = 0;
																							(pWVar16.TestLeft).value.x = 0.0;
																							(pWVar16.TestLeft).value.y = 0.0;
																							(pWVar16.TestLeft).value.z = 0.0;
																							return false;
																						}
																					}
																					goto code_r0x02b259fc;
																				}
																			}
																		}
																	}
																}
															}
														}
														goto code_r0x02b25a00;
													}
												}
												goto code_r0x02b259fc;
											}
										}
									}
								}
							}
						}
		code_r0x02b25a00:
						ThrowIndexOutOfRangeException();
					}
				}
				goto code_r0x02b259fc;
			}
			break;
		default:
			return false;
		}
		pSVar9 = this._jr_5__12;
		if (pSVar9 != null) {
			fVar40 = (this.right).z;
			uVar36 = (this.right).x;
			uVar38 = (this.right).y;
			dVar27 = (double)(*(pSVar9.klass.vtable)._8_NextDouble.methodPtr) (pSVar9,(pSVar9.klass.vtable)._8_NextDouble.method);
			pSVar9 = this._jr_5__12;
			if (pSVar9 != null) {
				fVar41 = (this.__8__1).up.z;
				uVar42 = (this.__8__1).up.x;
				uVar43 = (this.__8__1).up.y;
				fVar24 = (float)dVar27 + -0.5;
				dVar27 = (double)(*(pSVar9.klass.vtable)._8_NextDouble.methodPtr) (pSVar9,(pSVar9.klass.vtable)._8_NextDouble.method);
				uVar31 = (this._aim_5__5).x;
				uVar33 = (this._aim_5__5).y;
				SStack_a0.hasValue = false;
				SStack_a0._1_3_ = 0;
				SStack_a0.value.x = 0.0;
				SStack_a0.value.y = 0.0;
				SStack_a0.value.z = 0.0;
				fVar25 = (float)dVar27 + -0.5;
				fVar37 = ((float)uVar36 * fVar24 + (float)uVar42 * fVar25) * 0.002;
				fVar39 = ((float)uVar38 * fVar24 + (float)uVar43 * fVar25) * 0.002;
				fVar40 = (fVar40 * fVar24 + fVar41 * fVar25) * 0.002;
				UVar44.x = (float)uVar31 + fVar37;
				UVar44.z = (this._aim_5__5).z + fVar40;
				UVar44.y = (float)uVar33 + fVar39;
				System_Nullable<Vector3>.ctor(&SStack_a0,UVar44,Method_System_Nullable<Vector3>__ctor__);
				pWVar16 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
				(pWVar16.TestLeft).value.y = SStack_a0.value.y;
				(pWVar16.TestLeft).value.z = SStack_a0.value.z;
				(pWVar16.TestLeft).hasValue = SStack_a0.hasValue;
				*(undefined3 *)&(pWVar16.TestLeft).field_0x1 = SStack_a0._1_3_;
				(pWVar16.TestLeft).value.x = SStack_a0.value.x;
				uVar26 = (this._other_5__6).x;
				uVar29 = (this._other_5__6).y;
				SStack_b0.hasValue = false;
				SStack_b0._1_3_ = 0;
				SStack_b0.value.x = 0.0;
				SStack_b0.value.y = 0.0;
				SStack_b0.value.z = 0.0;
				UVar45.x = fVar37 + (float)uVar26;
				UVar45.z = fVar40 + (this._other_5__6).z;
				UVar45.y = fVar39 + (float)uVar29;
				System_Nullable<Vector3>.ctor(&SStack_b0,UVar45,Method_System_Nullable<Vector3>__ctor__);
				pWVar16 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
				(pWVar16.TestRight).value.y = SStack_b0.value.y;
				(pWVar16.TestRight).value.z = SStack_b0.value.z;
				(pWVar16.TestRight).hasValue = SStack_b0.hasValue;
				*(undefined3 *)&(pWVar16.TestRight).field_0x1 = SStack_b0._1_3_;
				(pWVar16.TestRight).value.x = SStack_b0.value.x;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar15 = 3;
		code_r0x02b25414:
				this.__1__state = iVar15;
				return true;
			}
		}
		code_r0x02b259fc:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<ScopeEyeCheck>d__36_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<StereoAndSize>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1484
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Transform lens; // 0x20
	public Vector3 rear; // 0x28
	public Vector3 axis; // 0x34
	public float dist; // 0x40
	public Vector3 right; // 0x44
	public SightFixSelfTest <>4__this; // 0x50
	public string tag; // 0x58
	public ReticleEyeGate gate; // 0x60
	public Vector3 up; // 0x68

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
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Color_o *pUVar1;
		float *pfVar2;
		uint uVar3;
		Wardraft_Weapons_SightEye_c *pWVar4;
		bool bVar5;
		int iVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Material_o *__this_01;
		System_Collections_IEnumerator_o *pSVar9;
		UnityEngine_Object_o *obj;
		UnityEngine_Camera_o *__this_02;
		long lVar10;
		UnityEngine_RenderTexture_o *__this_03;
		UnityEngine_Transform_o *__this_04;
		UnityEngine_Texture2D_o *__this_05;
		UnityEngine_Color_array *pUVar11;
		System_Object_array *args;
		System_String_o *pSVar12;
		Wardraft_Weapons_SightEye_StaticFields *pWVar13;
		ulong uVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		long lVar16;
		float *pfVar17;
		ulong uVar18;
		System_String_o *pSVar19;
		Wardraft_Weapons_Attachments_ReticleEyeGate_o *x;
		System_Text_StringBuilder_o *pSVar20;
		Wardraft_Dev_SightFixSelfTest_o *__this_06;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		undefined4 uVar32;
		float fVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		undefined4 uVar38;
		float fVar39;
		undefined4 uVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		undefined8 uVar44;
		float fVar45;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o eyeA;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		UnityEngine_Vector3_o eyeB;
		float fStack_130;
		float fStack_c8;
		float fStack_c4;
		System_Nullable_Vector3__o SStack_c0;
		System_Nullable_Vector3__o SStack_b0;
		UnityEngine_Vector3_o o;
		UnityEngine_Vector3_o o_00;

		iVar6 = this.__1__state;
		if ((iVar6 == 2) || (iVar6 == 1)) {
			this.__1__state = -1;
		}
		else if (iVar6 == 0) {
			__this_06 = this.__4__this;
			this.__1__state = -1;
			if (this.lens != null) {
				UVar47 = UnityEngine_Transform.get_position(this.lens);
				fVar33 = UVar47.z;
				fVar39 = UVar47.y;
				fVar42 = UVar47.x;
				uVar32 = (this.axis).x;
				uVar34 = (this.axis).y;
				fVar35 = (this.axis).z;
				fVar24 = this.dist;
				uVar21 = (this.rear).x;
				uVar22 = (this.rear).y;
				uVar38 = (this.right).x;
				uVar40 = (this.right).y;
				fVar37 = (this.right).z;
				o.x = (float)uVar21 - (float)uVar32 * fVar24;
				fVar23 = (float)uVar22 - (float)uVar34 * fVar24;
				fVar24 = (this.rear).z - fVar35 * fVar24;
				uVar44 = NEON_fmov(0x41700000,4);
				fVar45 = fVar42 - o.x;
				fVar31 = fVar39 - fVar23;
				fVar30 = fVar33 - fVar24;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar25 = SQRT(fVar30 * fVar30 + fVar45 * fVar45 + fVar31 * fVar31);
				if (fVar25 <= 1e-05) {
					pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar36 = (pUVar15.zeroVector).x;
					fVar41 = (pUVar15.zeroVector).y;
					fVar43 = (pUVar15.zeroVector).z;
				}
				else {
					fVar36 = fVar45 / fVar25;
					fVar41 = fVar31 / fVar25;
					fVar43 = fVar30 / fVar25;
				}
				UVar49 = this.axis;
				fVar26 = o.x + (float)uVar38 * 0.064;
				fVar27 = fVar23 + (float)uVar40 * 0.064;
				fVar28 = fVar42 + (float)uVar32 * (float)uVar44;
				fVar29 = fVar39 + (float)uVar34 * (float)((ulong)uVar44 >> 0x20);
				UVar48.y = fVar29;
				UVar48.x = fVar28;
				fVar35 = fVar33 + fVar35 * 15.0;
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar37 = fVar24 + fVar37 * 0.064;
				UVar48.z = fVar35;
				o.y = fVar23;
				o.z = fVar24;
				d.y = fVar41;
				d.x = fVar36;
				d.z = fVar43;
				UVar48 = Wardraft_Dev_SightFixSelfTest.Plane(o,d,UVar48,UVar49);
				fVar42 = fVar42 - fVar26;
				fVar39 = fVar39 - fVar27;
				fVar33 = fVar33 - fVar37;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar36 = SQRT(fVar33 * fVar33 + fVar42 * fVar42 + fVar39 * fVar39);
				if (fVar36 <= 1e-05) {
					pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar42 = (pUVar15.zeroVector).x;
					fVar39 = (pUVar15.zeroVector).y;
					fVar33 = (pUVar15.zeroVector).z;
				}
				else {
					fVar42 = fVar42 / fVar36;
					fVar39 = fVar39 / fVar36;
					fVar33 = fVar33 / fVar36;
				}
				UVar49.y = fVar29;
				UVar49.x = fVar28;
				UVar49.z = fVar35;
				o_00.y = fVar27;
				o_00.x = fVar26;
				o_00.z = fVar37;
				d_00.y = fVar39;
				d_00.x = fVar42;
				d_00.z = fVar33;
				UVar49 = Wardraft_Dev_SightFixSelfTest.Plane(o_00,d_00,UVar49,this.axis);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (__this_06 != null) {
					pSVar20 = __this_06.report;
					pSVar19 = this.tag;
					fVar42 = UVar48.x - UVar49.x;
					fVar39 = UVar48.y - UVar49.y;
					fVar33 = UVar48.z - UVar49.z;
					SStack_b0._0_4_ = SQRT(fVar33 * fVar33 + fVar42 * fVar42 + fVar39 * fVar39);
					pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_b0);
					SStack_c0._0_4_ = this.dist * 100.0;
					pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_c0);
					pSVar19 = System_String.Format("        {0} STEREO (S): both eyes' dot lines at 15 m are {1:F2} m apart (eye {2:F0} cm behind, IPD 64 mm) -> drawn for the aiming eye only",pSVar19,pIVar7,pIVar8);
					if (pSVar20 != null) {
						System_Text_StringBuilder.AppendLine(pSVar20,pSVar19);
						if (((this.lens != null) && (__this_00 =  UnityEngine_Component.GetComponent<object>(this.lens,  Method_UnityEngine_Component_GetComponent<Renderer>__), __this_00 != null)) && (__this_01 = UnityEngine_Renderer.get_sharedMaterial(__this_00), __this_01 != null)) {
							fVar42 = UnityEngine_Material.GetFloat(__this_01,"_CrossOuter");
							if (0.0 < fVar42) {
								eyeA.y = fVar23;
								eyeA.x = o.x;
								eyeA.z = fVar24;
								eyeB.y = fVar27;
								eyeB.x = fVar26;
								eyeB.z = fVar37;
								pSVar9 = Wardraft_Dev_SightFixSelfTest.ReflexCross(__this_06,this.tag,this.gate,this.lens,eyeA,eyeB,UVar47, this.up,__this_01);
								this.__2__current = pSVar9;
								func_0x026009b8(&this.__2__current,pSVar9);
								this.__1__state = 1;
								return true;
							}
							fVar42 = UnityEngine_Material.GetFloat(__this_01,"_DotRadius");
							obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(obj,"__SizeCam");
							if ((obj != null) && (__this_02 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<Camera>__), __this_02 != null)) {
								UnityEngine_Behaviour.set_enabled(__this_02,false);
								UnityEngine_Camera.set_clearFlags(__this_02,2);
								UnityEngine_Camera.set_backgroundColor(__this_02,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
								UnityEngine_Camera.set_nearClipPlane(__this_02,0.005);
								UnityEngine_Camera.set_farClipPlane(__this_02,30.0);
								UnityEngine_Camera.set_allowMSAA(__this_02,false);
								UnityEngine_Camera.set_allowHDR(__this_02,true);
								SStack_b0.hasValue = false;
								SStack_b0._1_3_ = 0;
								SStack_b0.value.x = 0.0;
								SStack_b0.value.y = 0.0;
								SStack_b0.value.z = 0.0;
								UVar47.y = fVar23;
								UVar47.x = o.x;
								UVar47.z = fVar24;
								System_Nullable<Vector3>.ctor(&SStack_b0,UVar47, Method_System_Nullable<Vector3>__ctor__);
								pWVar13 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
								(pWVar13.TestLeft).value.y = SStack_b0.value.y;
								(pWVar13.TestLeft).value.z = SStack_b0.value.z;
								(pWVar13.TestLeft).hasValue = SStack_b0.hasValue;
								*(undefined3 *)&(pWVar13.TestLeft).field_0x1 = SStack_b0._1_3_;
								(pWVar13.TestLeft).value.x = SStack_b0.value.x;
								SStack_c0.hasValue = false;
								SStack_c0._1_3_ = 0;
								SStack_c0.value.x = 0.0;
								SStack_c0.value.y = 0.0;
								SStack_c0.value.z = 0.0;
								value.y = fVar27;
								value.x = fVar26;
								value.z = fVar37;
								System_Nullable<Vector3>.ctor(&SStack_c0,value, Method_System_Nullable<Vector3>__ctor__);
								pWVar13 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
								(pWVar13.TestRight).value.y = SStack_c0.value.y;
								(pWVar13.TestRight).value.z = SStack_c0.value.z;
								(pWVar13.TestRight).hasValue = SStack_c0.hasValue;
								*(undefined3 *)&(pWVar13.TestRight).field_0x1 = SStack_c0._1_3_;
								(pWVar13.TestRight).value.x = SStack_c0.value.x;
								x = this.gate;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar5) {
									if (this.gate == null) goto LAB_02b269e0;
									Wardraft_Weapons_Attachments_ReticleEyeGate.Refresh(this.gate,true);
								}
								pSVar19 = "";
								lVar10 = func_0x02600adc(float___TypeInfo,2);
								if (lVar10 != 0) {
									iVar6 = (int)*(ulong *)(lVar10 + 0x18);
									if ((iVar6 == 0) || (*(undefined4 *)(lVar10 + 0x20) = 0x40400000, iVar6 == 1)) {
		LAB_02b269dc:
										ThrowIndexOutOfRangeException();
									}
									fVar42 = (fVar42 + fVar42) / 0.000290888;
									*(undefined4 *)(lVar10 + 0x24) = 0x3f000000;
									if (iVar6 < 1) {
										fVar39 = 0.0;
									}
									else {
										uVar18 = 0;
										uVar14 = *(ulong *)(lVar10 + 0x18) & 0xffffffff;
										fVar39 = 0.0;
										do {
											if (uVar14 <= uVar18) goto LAB_02b269dc;
											fVar33 = *(float *)(lVar10 + uVar18 * 4 + 0x20);
											UnityEngine_Camera.set_fieldOfView(__this_02,(fVar33 * 64.0) / 60.0);
											__this_03 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
											UnityEngine_RenderTexture.ctor(__this_03,0x40,0x40,0x10,2);
											if (__this_03 == null) goto LAB_02b269e0;
											UnityEngine_RenderTexture.set_antiAliasing(__this_03,1);
											UnityEngine_RenderTexture.set_useMipMap(__this_03,false);
											UnityEngine_Camera.set_targetTexture(__this_02,__this_03);
											__this_04 = UnityEngine_Component.get_transform(__this_02);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar35 = fVar31 / fVar25;
											fVar37 = fVar30 / fVar25;
											fVar36 = fVar45 / fVar25;
											if (fVar25 <= 1e-05) {
												pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar36 = (pUVar15.zeroVector).x;
												fVar35 = (pUVar15.zeroVector).y;
												fVar37 = (pUVar15.zeroVector).z;
											}
											forward.y = fVar35;
											forward.x = fVar36;
											forward.z = fVar37;
											rotation = UnityEngine_Quaternion.LookRotation(forward,this.up);
											if (__this_04 == null) goto LAB_02b269e0;
											position.y = fVar23;
											position.x = o.x;
											position.z = fVar24;
											UnityEngine_Transform.SetPositionAndRotation(__this_04,position,rotation);
											UnityEngine_Camera.Render(__this_02);
											__this_05 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
											UnityEngine_Texture2D.ctor(__this_05,0x40,0x40,0x11,false);
											UnityEngine_RenderTexture.set_active(__this_03);
											if (__this_05 == null) goto LAB_02b269e0;
											UnityEngine_Texture2D.ReadPixels(__this_05,(UnityEngine_Rect_o)(ZEXT816(0x4280000042800000) << 0x40),0,0);
											UnityEngine_Texture2D.Apply(__this_05);
											UnityEngine_RenderTexture.set_active(null);
											UVar46 = UnityEngine_Material.GetColor(__this_01,"_Reticle");
											fVar36 = UVar46.b;
											fVar35 = UVar46.g;
											fVar37 = UVar46.r;
											iVar6 = UnityEngine_QualitySettings.get_activeColorSpace();
											if (iVar6 == 1) {
												fVar37 = UnityEngine_Mathf.GammaToLinearSpace(fVar37);
												fVar35 = UnityEngine_Mathf.GammaToLinearSpace(fVar35);
												fVar36 = UnityEngine_Mathf.GammaToLinearSpace(fVar36);
											}
											if (fVar35 <= fVar36) {
												fVar35 = fVar36;
											}
											pUVar11 = UnityEngine_Texture2D.GetPixels(__this_05);
											if (pUVar11 == null) goto LAB_02b269e0;
											uVar3 = (uint)pUVar11.Length;
											uVar14 = (ulong)uVar3;
											if ((long)(uVar14 << 0x20) < 1) {
												fVar41 = 0.0;
												fVar36 = 0.0;
											}
											else {
												lVar16 = (long)(int)uVar3;
												pfVar17 = &pUVar11[0].b;
												fVar36 = 0.0;
												fVar41 = 0.0;
												do {
													if (uVar14 == 0) goto LAB_02b269dc;
													pfVar2 = pfVar17 + -1;
													fVar26 = *pfVar17;
													pUVar1 = (pfVar17 + -2);
													lVar16 = lVar16 + -1;
													pfVar17 = pfVar17 + 4;
													fVar43 = *pfVar2;
													if (*pfVar2 <= fVar26) {
														fVar43 = fVar26;
													}
													fVar43 = pUVar1.r - fVar43;
													if (fVar43 <= 0.0) {
														fVar43 = 0.0;
													}
													bVar5 = true;
													if ((fVar36 <= fVar43) && (bVar5 = false, !NAN(fVar43))) {
														bVar5 = fVar43 < 0.02;
													}
													if (!bVar5) {
														fVar36 = fVar43;
													}
													if (0.02 <= fVar43) {
														fVar41 = fVar41 + fVar43;
													}
													uVar14 = uVar14 - 1;
												} while (lVar16 != 0);
											}
											fStack_130 = 0.0001;
											fVar43 = fVar37 - fVar35;
											if (fVar37 - fVar35 <= 0.0001) {
												fVar43 = fStack_130;
											}
											fVar35 = SQRT((fVar41 / fVar43) / 3.1415927);
											fVar26 = fVar33 * (fVar35 + fVar35);
											fVar37 = ABS(fVar26 - fVar42) / fVar42;
											fVar35 = fVar39;
											if (fVar39 <= fVar37) {
												fVar35 = fVar37;
											}
											if (1.0 <= fVar33) {
												fVar35 = fVar39;
											}
											fVar39 = fVar35;
											args = func_0x02600adc(object___TypeInfo,4);
											SStack_b0._0_4_ = fVar33;
											pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_b0);
											if (args == null) goto LAB_02b269e0;
											if ((pIVar7 != null) && (lVar16 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar16 == 0)) {
		LAB_02b269e4:
												uVar44 = func_0x02600cac();
												FUN_02600b5c(uVar44,0);
											}
											if ((int)args.Length == 0) goto LAB_02b269dc;
											args[0] = pIVar7;
											func_0x026009b8(args.m_Items,pIVar7);
											SStack_c0._0_4_ = fVar26;
											pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_c0);
											if ((pIVar7 != null) && (lVar16 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b269e4;
											if ((uint)args.Length < 2) goto LAB_02b269dc;
											args[1] = pIVar7;
											func_0x026009b8(args.m_Items + 1,pIVar7);
											fStack_c4 = fVar41 / fVar43;
											pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_c4);
											if ((pIVar7 != null) && (lVar16 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b269e4;
											if ((uint)args.Length < 3) goto LAB_02b269dc;
											args[2] = pIVar7;
											func_0x026009b8(args.m_Items + 2,pIVar7);
											fStack_c8 = fVar36;
											pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_c8);
											if ((pIVar7 != null) && (lVar16 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto LAB_02b269e4;
											if ((uint)args.Length < 4) goto LAB_02b269dc;
											args[3] = pIVar7;
											func_0x026009b8(args.m_Items + 3,pIVar7);
											pSVar12 = System_String.Format(" {0:F1} MOA/px: {1:F2} MOA ({2:F2} px, peak {3:F2});",args);
											pSVar19 = System_String.Concat(pSVar19,pSVar12);
											if (3.0 <= fVar33) {
												pSVar12 = this.tag;
												SStack_b0._0_4_ = fVar26;
												pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_b0);
												SStack_c0._0_4_ = fVar42;
												pIVar8 = func_0x02600b74(float_TypeInfo,&SStack_c0);
												pSVar12 = System_String.Format("{0}: at Quest resolution the dot looks {1:F1} MOA (want ~{2:F1}: no extra pixels)",pSVar12,pIVar7, pIVar8);
												Wardraft_Dev_SightFixSelfTest.Check(__this_06,fVar26 <= fVar42 * 1.6,pSVar12);
											}
											UnityEngine_RenderTexture.Release(__this_03);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.Destroy(__this_05);
											uVar14 = (ulong)*(uint *)(lVar10 + 0x18);
											uVar18 = uVar18 + 1;
										} while ((long)uVar18 < (long)(int)*(uint *)(lVar10 + 0x18));
									}
									pSVar12 = this.tag;
									pSVar20 = __this_06.report;
									SStack_b0._0_4_ = fVar42;
									pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_b0);
									pSVar12 = System_String.Format("        {0} SIZE (M), aiming eye, energy-equivalent diameter (want {1:F1} MOA):{2}",pSVar12,pIVar7, pSVar19);
									if (pSVar20 != null) {
										System_Text_StringBuilder.AppendLine(pSVar20,pSVar12);
										pSVar12 = this.tag;
										SStack_c0._0_4_ = fVar39 * 100.0;
										pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_c0);
										pSVar19 = System_String.Format("{0}: resolved dot size off by {1:F0}% ({2})",pSVar12,pIVar7, pSVar19);
										Wardraft_Dev_SightFixSelfTest.Check(__this_06,fVar39 <= 0.2,pSVar19);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.Destroy(obj);
										pWVar4 = Wardraft_Weapons_SightEye_TypeInfo;
										pWVar13 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
										(pWVar13.TestRight).hasValue = false;
										*(undefined3 *)&(pWVar13.TestRight).field_0x1 = 0;
										(pWVar13.TestRight).value.x = 0.0;
										(pWVar13.TestRight).value.y = 0.0;
										(pWVar13.TestRight).value.z = 0.0;
										pWVar13 = pWVar4.static_fields;
										(pWVar13.TestLeft).hasValue = false;
										*(undefined3 *)&(pWVar13.TestLeft).field_0x1 = 0;
										(pWVar13.TestLeft).value.x = 0.0;
										(pWVar13.TestLeft).value.y = 0.0;
										(pWVar13.TestLeft).value.z = 0.0;
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										this.__1__state = 2;
										return true;
									}
								}
							}
						}
					}
				}
			}
		LAB_02b269e0:
			ThrowNullReferenceException();
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<StereoAndSize>d__29_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<Test>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1485
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SightFixSelfTest <>4__this; // 0x20
	private bool <keepInstant>5__2; // 0x28
	private ItemPrefabLibrary <lib>5__3; // 0x30
	private int <k>5__4; // 0x38
	private string[] <>7__wrap4; // 0x40
	private int <>7__wrap5; // 0x48
	private GameObject <prefab>5__7; // 0x50
	private GunSpec <spec>5__8; // 0x58
	private List.Enumerator<AttachmentId> <>7__wrap8; // 0x60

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
		uint uVar1;
		byte sight;
		System_Action_Bullet__Vector3__c *pSVar2;
		Wardraft_Weapons_SightEye_c *pWVar3;
		MethodInfo *pMVar4;
		Wardraft_Dev_SightFixSelfTest__Test_d__24_o *pWVar5;
		bool bVar6;
		bool bVar7;
		undefined4 uVar8;
		int iVar9;
		UnityEngine_GameObject_o *pUVar10;
		System_Collections_Generic_List_T__o *__this_00;
		UnityEngine_Object_o *pUVar11;
		System_String_o *dataName;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar12;
		System_Collections_IEnumerator_o *pSVar13;
		System_Action_T1__T2__o *pSVar14;
		System_Delegate_o *pSVar15;
		long lVar16;
		UnityEngine_Transform_o **ppUVar17;
		Il2CppObject *pIVar18;
		Il2CppObject *arg1;
		System_String_o *pSVar19;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_String_array **ppSVar20;
		System_Object_array *pSVar21;
		uint uVar22;
		Wardraft_Weapons_SightEye_StaticFields *pWVar23;
		System_String_array *pSVar24;
		Wardraft_Dev_SightFixSelfTest_o *__this_01;
		System_Action_Bullet__Vector3__o *pSVar25;
		System_Text_StringBuilder_o *pSVar26;
		System_Action_Bullet__Vector3__o **ppSVar27;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar28;
		undefined1 auVar29 [16];
		int iStack_98;
		undefined4 uStack_94;
		undefined8 uStack_90;
		undefined8 uStack_88;
		System_Collections_Generic_List_T__o *pSStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		Wardraft_Dev_SightFixSelfTest__Test_d__24_o **ppWStack_60;
		Wardraft_Dev_SightFixSelfTest__Test_d__24_o *pWStack_58;

		pWStack_58 = this;
		ppWStack_60 = &pWStack_58;
		uStack_68 = 0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_SightFixSelfTest._Running_k__BackingField = true;
			__this_01.failures = 0;
			__this_01.checks = 0;
			pSVar26 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar26,"=== Sight test (2026-11-17 attachments_1117): fixed always-visible reticles, eye -> reticle aim, true magnification, no double sights ===\n");
			__this_01.report = pSVar26;
			func_0x026009b8(&__this_01.report,pSVar26);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar25 = Wardraft_Weapons_Bullet.DevHit;
			pSVar14 = func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
			System_Action<object,_Vector3>.ctor(pSVar14,__this_01, (longlong)Method_Wardraft_Dev_SightFixSelfTest_OnHit__,null);
			pSVar15 = System_Delegate.Combine(pSVar25,pSVar14);
			pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar15 == null) {
				lVar16 = 0;
				ppSVar27 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar27 = 0x0;
			}
			else {
				pSVar25 =  func_0x02600b70(pSVar15,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar25 == null) {
					ThrowInvalidCastException(pSVar15,pSVar2);
				}
				ppSVar27 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar27 = pSVar25;
				pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar16 = func_0x02600b70(pSVar15,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar16 == 0) {
					ThrowInvalidCastException(pSVar15,pSVar2);
				}
			}
			func_0x026009b8(ppSVar27,lVar16);
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_58._keepInstant_5__2 = Wardraft_Weapons_ScopeView.InstantWeightForTests;
			pUVar11 =  UnityEngine_Shader.Find("WARDRAFT/AttachmentReticle");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar11,null);
			if (bVar7) {
				iVar9 = FUN_05445180(pUVar11,0);
				bVar7 = iVar9 == 1;
			}
			else {
				bVar7 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
			pSVar19 = "AttachmentReticle has {0} passes (must be 1: nothing drawn outside the glass)";
			if (bVar6) {
				uVar8 = FUN_05445180(pUVar11,0);
			}
			else {
				uVar8 = 0xffffffff;
			}
			pSStack_80 = CONCAT44(pSStack_80._4_4_,uVar8);
			pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_80);
			pSVar19 = System_String.Format(pSVar19,pIVar18);
			Wardraft_Dev_SightFixSelfTest.Check(__this_01,bVar7,pSVar19);
			pWVar28 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pWStack_58._lib_5__3 = pWVar28;
			func_0x026009b8();
			pWStack_58._k_5__4 = 0;
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo);
			}
			pWStack_58.__7__wrap4 = Wardraft_Dev_SightFixSelfTest.Keys;
			func_0x026009b8();
			uVar22 = 0;
			pWStack_58.__7__wrap5 = 0;
			while( true ) {
				ppSVar20 = &pWStack_58.__7__wrap4;
				pSVar24 = *ppSVar20;
				uVar1 = (uint)pSVar24.Length;
				if ((int)uVar1 <= (int)uVar22) break;
				pSVar19 = pSVar24[(int)uVar22];
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = System_String.IsNullOrEmpty(Wardraft_Dev_SightFixSelfTest.Only);
				if (bVar7) {
		code_r0x02b27018:
					pWVar28 = pWStack_58._lib_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pWVar28,null);
					pWVar5 = pWStack_58;
					if (bVar7) {
						pWVar28 = pWStack_58._lib_5__3;
						iVar9 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar28,pSVar19);
						pUVar10 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar28,iVar9);
					}
					else {
						pUVar10 = 0x0;
					}
					pWVar5._prefab_5__7 = pUVar10;
					func_0x026009b8(&pWVar5._prefab_5__7);
					pUVar11 = pWStack_58._prefab_5__7;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(pUVar11,null);
					if (bVar7) {
						pSVar19 = System_String.Concat(pSVar19,": prefab missing");
						Wardraft_Dev_SightFixSelfTest.Fail(__this_01,pSVar19);
					}
					else {
						pIVar18 = UnityEngine_GameObject.GetComponent<object>(pWStack_58._prefab_5__7,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
						pSVar19 = UnityEngine_Object.get_name(pIVar18[2].klass);
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar12 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar19);
						pWStack_58._spec_5__8 = pWVar12;
						func_0x026009b8();
						__this_00 =  func_0x02600c80(System_Collections_Generic_List<AttachmentId>_TypeInfo);
						System_Collections_Generic_List<ByteEnum>.ctor(__this_00,  Method_System_Collections_Generic_List<AttachmentId>__ctor__);
						pMVar4 = Method_System_Collections_Generic_List<AttachmentId>_Add__;
						pSVar21 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						uVar22 = __this_00._size;
						if (uVar22 < (uint)pSVar21.Length) {
							__this_00._size = uVar22 + 1;
							*(undefined1 *)((long)pSVar21.m_Items + (long)(int)uVar22) = 0;
						}
						else {
							System_Collections_Generic_List<ByteEnum>.AddWithResize(__this_00,0, *(MethodInfo_34BFE28 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
						if (pWStack_58._spec_5__8 != null) {
							FUN_035c0034(__this_00,pWStack_58._spec_5__8.optics, Method_System_Collections_Generic_List<AttachmentId>_AddRange__);
						}
						FUN_035c0900(&iStack_98,__this_00, Method_System_Collections_Generic_List<AttachmentId>_GetEnumerator__);
						pSStack_80 = CONCAT44(uStack_94,iStack_98);
						uStack_78 = uStack_90;
						uStack_70 = uStack_88;
						*(undefined8 *)&(pWStack_58.__7__wrap8)._current = uStack_88;
						(pWStack_58.__7__wrap8)._index = (undefined4)uStack_90;
						(pWStack_58.__7__wrap8)._version = uStack_90._4_4_;
						(pWStack_58.__7__wrap8)._list = pSStack_80;
						func_0x026009b8(&pWStack_58.__7__wrap8,0);
						this = pWStack_58;
		code_r0x02b2722c:
						this.__1__state = -3;
						auVar29 = FUN_04451504(&this.__7__wrap8, Method_System_Collections_Generic_List_Enumerator<AttachmentId>_MoveNext__);
						if ((auVar29._0_8_ & 1) != 0) {
							iVar9 = pWStack_58._k_5__4;
							sight = (pWStack_58.__7__wrap8)._current;
							pWStack_58._k_5__4 = iVar9 + 1;
							if (__this_01 != null) {
								pSVar13 = Wardraft_Dev_SightFixSelfTest.TestOne(__this_01,pWStack_58._prefab_5__7,pWStack_58._spec_5__8,sight, iVar9);
								pWStack_58.__2__current = pSVar13;
								func_0x026009b8();
								pWStack_58.__1__state = 1;
								return true;
							}
							ThrowNullReferenceException();
						}
						Wardraft_Dev_SightFixSelfTest_<Test>d__24.<>m__Finally1(pWStack_58,auVar29._8_8_);
						pWStack_58._prefab_5__7 = 0x0;
						(pWStack_58.__7__wrap8)._list = 0x0;
						(pWStack_58.__7__wrap8)._index = 0;
						(pWStack_58.__7__wrap8)._version = 0;
						*(undefined8 *)&(pWStack_58.__7__wrap8)._current = 0;
						func_0x026009b8(&pWStack_58._prefab_5__7,0);
						pWStack_58._spec_5__8 = 0x0;
						func_0x026009b8(&pWStack_58._spec_5__8,0);
					}
				}
				else {
					if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = System_String.op_Inequality(Wardraft_Dev_SightFixSelfTest.Only,pSVar19);
					if (!bVar7) goto code_r0x02b27018;
				}
				uVar22 = pWStack_58.__7__wrap5 + 1;
				pWStack_58.__7__wrap5 = uVar22;
			}
			*ppSVar20 = 0x0;
			func_0x026009b8(ppSVar20,0);
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_58.__7__wrap4 = Wardraft_Dev_SightFixSelfTest.Keys;
			func_0x026009b8();
			uVar22 = 0;
			pWStack_58.__7__wrap5 = 0;
			while( true ) {
				ppSVar20 = &pWStack_58.__7__wrap4;
				pSVar24 = *ppSVar20;
				uVar1 = (uint)pSVar24.Length;
				if ((int)uVar1 <= (int)uVar22) break;
				pSVar19 = pSVar24[(int)uVar22];
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = System_String.IsNullOrEmpty(Wardraft_Dev_SightFixSelfTest.Only);
				if (bVar7) {
		code_r0x02b27418:
					pWVar28 = pWStack_58._lib_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pWVar28,null);
					if (bVar7) {
						pWVar28 = pWStack_58._lib_5__3;
						iVar9 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar28,pSVar19);
						pUVar11 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar28,iVar9);
					}
					else {
						pUVar11 = 0x0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pUVar11,null);
					if (bVar7) {
						pIVar18 = UnityEngine_GameObject.GetComponent<object>(pUVar11,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
						dataName = UnityEngine_Object.get_name(pIVar18[2].klass);
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar12 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(dataName);
						if ((pWVar12 != null) && (iVar9 = System_Array.IndexOf<ByteEnum>(pWVar12.optics,0xc, Method_System_Array_IndexOf<AttachmentId>__), -1 < iVar9)) {
							pSVar13 = Wardraft_Dev_SightFixSelfTest.NakedMatch(__this_01,pSVar19,0xc);
							pWStack_58.__2__current = pSVar13;
							func_0x026009b8();
							iVar9 = 2;
							goto code_r0x02b279c0;
						}
					}
				}
				else {
					if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = System_String.op_Inequality(Wardraft_Dev_SightFixSelfTest.Only,pSVar19);
					if (!bVar7) goto code_r0x02b27418;
				}
		code_r0x02b27504:
				uVar22 = pWStack_58.__7__wrap5 + 1;
				pWStack_58.__7__wrap5 = uVar22;
			}
			*ppSVar20 = 0x0;
			func_0x026009b8(ppSVar20,0);
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = System_String.IsNullOrEmpty(Wardraft_Dev_SightFixSelfTest.Only);
			if (!bVar7) {
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = System_String.op_Equality(Wardraft_Dev_SightFixSelfTest.Only, "Osprey50");
				if (!bVar7) goto code_r0x02b275d0;
			}
			pSVar13 = Wardraft_Dev_SightFixSelfTest.NakedMatch(__this_01,"Osprey50",0);
			pWStack_58.__2__current = pSVar13;
			func_0x026009b8();
			iVar9 = 3;
		code_r0x02b279c0:
			pWStack_58.__1__state = iVar9;
			bVar7 = true;
			break;
		case 1:
			goto code_r0x02b2722c;
		case 2:
			this.__1__state = -1;
			goto code_r0x02b27504;
		case 3:
			this.__1__state = -1;
		code_r0x02b275d0:
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar25 = Wardraft_Weapons_Bullet.DevHit;
			pSVar14 = func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
			System_Action<object,_Vector3>.ctor(pSVar14,__this_01, (longlong)Method_Wardraft_Dev_SightFixSelfTest_OnHit__,null);
			pSVar15 = System_Delegate.Remove(pSVar25,pSVar14);
			pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
			if (pSVar15 == null) {
				lVar16 = 0;
				ppSVar27 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar27 = 0x0;
			}
			else {
				pSVar25 =  func_0x02600b70(pSVar15,System_Action<Bullet,_Vector3>_TypeInfo);
				if (pSVar25 == null) {
					ThrowInvalidCastException(pSVar15,pSVar2);
				}
				ppSVar27 = &Wardraft_Weapons_Bullet.DevHit;
				*ppSVar27 = pSVar25;
				pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
				lVar16 = func_0x02600b70(pSVar15,System_Action<Bullet,_Vector3>_TypeInfo);
				if (lVar16 == 0) {
					ThrowInvalidCastException(pSVar15,pSVar2);
				}
			}
			func_0x026009b8(ppSVar27,lVar16);
			pWVar3 = Wardraft_Weapons_SightEye_TypeInfo;
			pWVar23 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar23.TestRight).hasValue = false;
			*(undefined3 *)&(pWVar23.TestRight).field_0x1 = 0;
			(pWVar23.TestRight).value.x = 0.0;
			(pWVar23.TestRight).value.y = 0.0;
			(pWVar23.TestRight).value.z = 0.0;
			pWVar23 = pWVar3.static_fields;
			(pWVar23.TestLeft).hasValue = false;
			*(undefined3 *)&(pWVar23.TestLeft).field_0x1 = 0;
			(pWVar23.TestLeft).value.x = 0.0;
			(pWVar23.TestLeft).value.y = 0.0;
			(pWVar23.TestLeft).value.z = 0.0;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar17 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar17 = 0x0;
			func_0x026009b8(ppUVar17,0);
			Wardraft_Weapons_ScopeView.InstantWeightForTests = pWStack_58._keepInstant_5__2;
			iVar9 = __this_01.failures;
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SightFixSelfTest._Failures_k__BackingField = iVar9;
			pSVar26 = __this_01.report;
			if (__this_01.failures == 0) {
				pSStack_80 =  CONCAT44(pSStack_80._4_4_,__this_01.checks);
				pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_80);
				pSVar19 = System_String.Format("ALL PASSED ({0} checks)",pIVar18);
			}
			else {
				pSStack_80 =  CONCAT44(pSStack_80._4_4_,__this_01.failures);
				pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_80);
				iStack_98 = __this_01.checks;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_98);
				pSVar19 = System_String.Format("{0} FAILED of {1} checks",pIVar18,arg1);
			}
			System_Text_StringBuilder.AppendLine(pSVar26,pSVar19);
			pSVar26 = __this_01.report;
			pSVar19 =  (*(pSVar26.klass.vtable)._3_ToString.methodPtr) (pSVar26,(pSVar26.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SightFixSelfTest._LastReport_k__BackingField = pSVar19;
			func_0x026009b8(Wardraft_Dev_SightFixSelfTest_TypeInfo.static_fields,pSVar19);
			System_IO_Directory.CreateDirectory("Logs");
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_IO_File.WriteAllText("Logs/sight_fix.txt", Wardraft_Dev_SightFixSelfTest._LastReport_k__BackingField);
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_Dev_SightFixSelfTest._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar19);
			if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo);
			}
			bVar7 = false;
			Wardraft_Dev_SightFixSelfTest._Running_k__BackingField = false;
		}
		return bVar7;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<Test>d__24_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<TestOne>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1486
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject prefab; // 0x20
	public AttachmentId sight; // 0x28
	public SightFixSelfTest <>4__this; // 0x30
	public GunSpec spec; // 0x38
	public int seed; // 0x40
	private SightFixSelfTest.<>c__DisplayClass26_0 <>8__1; // 0x48
	private string <tag>5__2; // 0x68
	private int <failsBefore>5__3; // 0x70
	private GameObject <holder>5__4; // 0x78
	private GameObject <go>5__5; // 0x80
	private Gun <gun>5__6; // 0x88
	private GunAttachments <att>5__7; // 0x90
	private Dictionary<MeshFilter, Mesh> <origMeshes>5__8; // 0x98
	private GameObject <optic>5__9; // 0xA0
	private ScopeView <scope>5__10; // 0xA8
	private OpticZero <zero>5__11; // 0xB0
	private Transform <lens>5__12; // 0xB8
	private SightKind <want>5__13; // 0xC0
	private Vector3 <rl>5__14; // 0xC4
	private Vector3 <dl>5__15; // 0xD0
	private Transform <aimPt>5__16; // 0xE0
	private int <folded>5__17; // 0xE8
	private Vector3 <setPos>5__18; // 0xEC
	private Quaternion <setRot>5__19; // 0xF8
	private Transform <g>5__20; // 0x108
	private Vector3 <rear>5__21; // 0x110
	private float[] <dists>5__22; // 0x120
	private Vector3 <right>5__23; // 0x128
	private Vector3 <up>5__24; // 0x134
	private float <worstImpact>5__25; // 0x140
	private float <worstFix>5__26; // 0x144
	private int <fullEyes>5__27; // 0x148
	private int <eyes>5__28; // 0x14C
	private Nullable<Vector3> <camLocalPos>5__29; // 0x150
	private Quaternion <camLocalRot>5__30; // 0x160
	private float <camDrift>5__31; // 0x170
	private Transform <eyeT>5__32; // 0x178
	private int <f>5__33; // 0x180
	private Vector3 <lensPos>5__34; // 0x184
	private Vector3 <o0>5__35; // 0x190
	private Vector3 <prev>5__36; // 0x19C
	private float <maxStep>5__37; // 0x1A8
	private float[] <>7__wrap37; // 0x1B0
	private int <>7__wrap38; // 0x1B8
	private float <dist>5__40; // 0x1BC
	private float[] <>7__wrap40; // 0x1C0
	private int <>7__wrap41; // 0x1C8
	private float <r>5__43; // 0x1CC
	private int <a>5__44; // 0x1D0
	private List<Bullet> <mine>5__45; // 0x1D8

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
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Transform_o **aimPoint;
		Wardraft_Dev_SightFixSelfTest___c__DisplayClass26_0_o *pWVar3;
		System_Nullable_Vector3__o *__this_00;
		undefined8 *puVar4;
		System_String_o **ppSVar5;
		ushort sequence;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o p_02;
		UnityEngine_Vector3_o p_03;
		UnityEngine_Vector3_o p_04;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o o;
		UnityEngine_Vector3_o d_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o o_00;
		UnityEngine_Vector3_o d_01;
		UnityEngine_Vector3_o o_01;
		UnityEngine_Vector3_o d_02;
		UnityEngine_Vector3_o o_02;
		Wardraft_Weapons_SightEye_c *pWVar6;
		MethodInfo *pMVar7;
		bool bVar8;
		byte bVar9;
		bool bVar10;
		uint uVar11;
		System_Type_o *pSVar12;
		UnityEngine_Object_o *pUVar13;
		System_Collections_IEnumerator_o *pSVar14;
		System_Collections_Generic_Dictionary_MeshFilter__Mesh__o *pSVar15;
		Il2CppObject *pIVar16;
		Il2CppObject *pIVar17;
		UnityEngine_Renderer_o *pUVar18;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *pWVar19;
		UnityEngine_Mesh_o *pUVar20;
		UnityEngine_Material_o *pUVar21;
		Wardraft_Weapons_ScopeView_StaticFields *pWVar22;
		Wardraft_Weapons_Gun_o *pWVar23;
		UnityEngine_Transform_o *pUVar24;
		System_Collections_Generic_HashSet_object__o *__this_01;
		System_Collections_Generic_List_Bullet__o *pSVar25;
		System_Object_array *pSVar26;
		long lVar27;
		System_String_o *pSVar28;
		System_String_o *str3;
		System_Random_o *__this_02;
		UnityEngine_GameObject_o *pUVar29;
		Wardraft_Weapons_SightEye_EyePick_o *pWVar30;
		long lVar31;
		undefined8 uVar32;
		MethodInfo *extraout_x1;
		byte bVar33;
		int iVar34;
		UnityEngine_Vector3_StaticFields *pUVar35;
		System_Single_array *pSVar36;
		Wardraft_Weapons_Bullet_array *pWVar37;
		Wardraft_Weapons_GunData_o *pWVar38;
		ulong uVar39;
		UnityEngine_Quaternion_StaticFields *pUVar40;
		ulong uVar41;
		System_Single_array *pSVar42;
		Wardraft_Weapons_OpticZero_o *pWVar43;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar44;
		Wardraft_Weapons_SightEye_StaticFields *pWVar45;
		System_Single_array *pSVar46;
		uint uVar47;
		UnityEngine_GameObject_o **ppUVar48;
		Wardraft_Weapons_Gun_o **ppWVar49;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar50;
		UnityEngine_GameObject_o **ppUVar51;
		Wardraft_Weapons_Attachments_GunAttachments_o **ppWVar52;
		Wardraft_Weapons_ScopeView_o *pWVar53;
		UnityEngine_Camera_o *pUVar54;
		UnityEngine_Object_o *pUVar55;
		System_String_o *pSVar56;
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *pSVar57;
		System_Text_StringBuilder_o *pSVar58;
		UnityEngine_GameObject_array *pUVar59;
		Wardraft_Weapons_GunRecoil_o *pWVar60;
		UnityEngine_Rigidbody_o *pUVar61;
		UnityEngine_Transform_o **ppUVar62;
		System_Collections_Generic_Dictionary_MeshFilter__Mesh__o **ppSVar63;
		UnityEngine_Transform_o *pUVar64;
		ulong uVar65;
		Wardraft_Weapons_ScopeView_o **ppWVar66;
		int iVar67;
		UnityEngine_MeshFilter_o *pUVar68;
		Wardraft_Weapons_Bullet_o *item;
		System_String_o *pSVar69;
		int iVar70;
		Wardraft_Dev_SightFixSelfTest_o *__this_03;
		undefined4 uVar71;
		undefined4 uVar72;
		float fVar73;
		undefined4 uVar74;
		float fVar75;
		undefined4 uVar76;
		undefined4 uVar77;
		undefined4 uVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		undefined4 uVar81;
		float fVar82;
		undefined4 uVar86;
		undefined4 uVar87;
		double dVar83;
		double dVar84;
		double dVar85;
		undefined4 uVar88;
		undefined4 uVar89;
		undefined4 uVar90;
		undefined4 uVar91;
		undefined4 uVar92;
		float in_s1;
		undefined4 uVar93;
		float fVar94;
		float fVar95;
		undefined4 uVar96;
		float fVar97;
		float fVar98;
		undefined4 uVar99;
		undefined4 uVar100;
		undefined4 uVar101;
		undefined4 uVar102;
		float fVar103;
		ulong in_d2;
		undefined4 uVar105;
		undefined4 uVar106;
		undefined4 uVar107;
		undefined4 uVar108;
		undefined4 uVar109;
		undefined4 uVar110;
		undefined4 uVar111;
		undefined4 uVar112;
		undefined4 uVar113;
		undefined4 uVar114;
		undefined4 uVar115;
		undefined4 uVar116;
		undefined4 uVar117;
		undefined4 uVar118;
		undefined4 uVar119;
		undefined4 uVar120;
		undefined4 uVar121;
		undefined4 uVar122;
		undefined4 uVar123;
		undefined4 uVar124;
		undefined4 uVar125;
		undefined4 uVar126;
		float fVar127;
		undefined4 uVar128;
		float fVar129;
		undefined4 uVar130;
		float fVar131;
		undefined4 uVar132;
		float fVar133;
		undefined4 uVar134;
		undefined4 uVar135;
		undefined4 uVar136;
		undefined4 uVar137;
		float fVar138;
		undefined4 uVar139;
		float fVar140;
		undefined4 uVar141;
		undefined4 uVar142;
		undefined8 uVar143;
		undefined8 uVar144;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o UVar145;
		UnityEngine_Vector3_o UVar146;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o UVar147;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o value_05;
		UnityEngine_Vector3_o value_06;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o o_03;
		UnityEngine_Vector3_o value_07;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o value_08;
		UnityEngine_Quaternion_o UVar148;
		UnityEngine_Vector3_o d_03;
		float fStack_394;
		int iStack_380;
		undefined8 uStack_2d0;
		float fStack_2a8;
		float fStack_2a4;
		float fStack_2a0;
		float fStack_29c;
		undefined1 auStack_298 [20];
		float fStack_284;
		UnityEngine_Object_o *pUStack_280;
		int iStack_278;
		undefined4 uStack_274;
		System_Nullable_Vector3__o SStack_270;
		undefined1 auStack_258 [4];
		float fStack_254;
		float fStack_250;
		float fStack_24c;
		float fStack_248;
		float fStack_244;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_240;
		byte abStack_218 [4];
		float fStack_214;
		UnityEngine_Vector3_o UStack_210;
		System_Collections_Generic_List_Enumerator_T__o SStack_200;
		UnityEngine_Vector3_o UStack_1e0;
		UnityEngine_Vector3_o UStack_1d0;
		UnityEngine_Transform_o *pUStack_1c0;
		byte abStack_1b4 [4];
		UnityEngine_Vector3_o UStack_1b0;
		UnityEngine_Vector3_o UStack_1a0;
		UnityEngine_Vector3_o UStack_190;
		UnityEngine_Vector3_o UStack_180;
		UnityEngine_Vector3_o UStack_170;
		UnityEngine_Vector3_o UStack_160;
		UnityEngine_Vector3_o UStack_150;
		System_Nullable_Vector3__o SStack_140;
		UnityEngine_Vector3_o UStack_130;
		UnityEngine_Vector3_o UStack_120;
		UnityEngine_Vector3_o UStack_110;
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Vector3_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		byte abStack_ac [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_a8 [4];
		ulong uVar104;

		fVar75 = (float)in_d2;
		aWStack_a8[0].code = 0;
		abStack_ac[0] = 0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._list = 0x0;
		SStack_d0._current = 0x0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		UStack_110.z = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		UStack_130.z = 0.0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		SStack_140.value.y = 0.0;
		SStack_140.value.z = 0.0;
		SStack_140.hasValue = false;
		SStack_140._1_3_ = 0;
		SStack_140.value.x = 0.0;
		UStack_150.z = 0.0;
		UStack_150.x = 0.0;
		UStack_150.y = 0.0;
		UStack_160.z = 0.0;
		UStack_160.x = 0.0;
		UStack_160.y = 0.0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		UStack_180.z = 0.0;
		UStack_180.x = 0.0;
		UStack_180.y = 0.0;
		UStack_190.z = 0.0;
		UStack_190.x = 0.0;
		UStack_190.y = 0.0;
		UStack_1a0.z = 0.0;
		UStack_1a0.x = 0.0;
		UStack_1a0.y = 0.0;
		UStack_1b0.z = 0.0;
		UStack_1b0.x = 0.0;
		UStack_1b0.y = 0.0;
		abStack_1b4[0] = 0;
		pUStack_1c0 = 0x0;
		UStack_1d0.z = 0.0;
		UStack_1d0.x = 0.0;
		UStack_1d0.y = 0.0;
		UStack_1e0.z = 0.0;
		UStack_1e0.x = 0.0;
		UStack_1e0.y = 0.0;
		SStack_200._list = 0x0;
		SStack_200._index = 0;
		SStack_200._version = 0;
		SStack_200._current = 0x0;
		UStack_210.z = 0.0;
		UStack_210.x = 0.0;
		UStack_210.y = 0.0;
		fStack_214 = 0.0;
		abStack_218[0] = 0;
		SStack_240._getEnumeratorRetType = 0;
		SStack_240._36_4_ = 0;
		SStack_240._version = 0;
		SStack_240._index = 0;
		SStack_240._dictionary = 0x0;
		SStack_240._current.value = 0x0;
		SStack_240._current.key = 0x0;
		if (0x11 < (uint)this.__1__state) {
			pUVar55 = 0x0;
			goto LAB_02b2dcc8;
		}
		__this_03 = this.__4__this;
		pUVar1 = &this._up_5__24;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.prefab != null) {
				pSVar56 = UnityEngine_Object.get_name(this.prefab);
				pUVar29 = this.prefab;
				bVar9 = this.sight;
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo);
				}
				pSVar69 = Wardraft_Dev_SightFixSelfTest.Name(pUVar29,bVar9);
				pSVar56 = System_String.Concat(pSVar56," ",pSVar69);
				this._tag_5__2 = pSVar56;
				func_0x026009b8();
				if (__this_03 != null) {
					this._failsBefore_5__3 = __this_03.failures;
					if (this.prefab != null) {
						pSVar56 = UnityEngine_Object.get_name(this.prefab);
						pSVar56 = System_String.Concat("__SightFix_",pSVar56);
						pUVar29 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar29,pSVar56);
						ppUVar48 = &this._holder_5__4;
						*ppUVar48 = pUVar29;
						func_0x026009b8(ppUVar48,pUVar29);
						if (*ppUVar48 != null) {
							UnityEngine_GameObject.SetActive(*ppUVar48,false);
							if (this._holder_5__4 != null) {
								pUVar29 = this.prefab;
								pUVar24 = UnityEngine_GameObject.get_transform(this._holder_5__4);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pUVar29 =  UnityEngine_Object.Instantiate<object>(pUVar29,pUVar24,  Method_UnityEngine_Object_Instantiate<GameObject>__);
								ppUVar51 = &this._go_5__5;
								*ppUVar51 = pUVar29;
								func_0x026009b8(ppUVar51,pUVar29);
								if ((*ppUVar51 != null) && (pSVar26 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar51,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar26 != null)) {
									uVar47 = (uint)pSVar26.Length;
									if (0 < (int)uVar47) {
										uVar11 = 0;
										do {
											if (uVar47 <= uVar11) goto code_r0x02b2e01c;
											pUVar55 = pSVar26[(int)uVar11];
											if ((pUVar55 == null) || (pSVar12 = System_Object.GetType(pUVar55), pSVar12 == null)) goto code_r0x02b2dcbc;
											lVar27 = (*(pSVar12.klass.vtable)._24_unknown.methodPtr) (pSVar12,(pSVar12.klass.vtable)._24_unknown.method);
											if (lVar27 != 0) {
												pSVar12 = System_Object.GetType(pUVar55);
												if ((pSVar12 == null) || (pSVar56 =  (*(pSVar12.klass.vtable)._24_unknown.methodPtr) (pSVar12,(pSVar12.klass.vtable)._24_unknown.method), pSVar56 == null)) goto code_r0x02b2dcbc;
												bVar8 = System_String.StartsWith(pSVar56,"Wardraft.Network");
												if (bVar8) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.DestroyImmediate(pUVar55);
												}
											}
											uVar47 = (uint)pSVar26.Length;
											uVar11 = uVar11 + 1;
										} while ((int)uVar11 < (int)uVar47);
									}
									if ((*ppUVar51 != null) && (pSVar26 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar51,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pSVar26 != null)) {
										uVar47 = (uint)pSVar26.Length;
										if (0 < (int)uVar47) {
											uVar11 = 0;
											do {
												if (uVar47 <= uVar11) goto code_r0x02b2e01c;
												pUVar61 = pSVar26[(int)uVar11];
												if (pUVar61 == null) goto code_r0x02b2dcbc;
												UnityEngine_Rigidbody.set_isKinematic(pUVar61,true);
												UnityEngine_Rigidbody.set_useGravity(pUVar61,false);
												uVar47 = (uint)pSVar26.Length;
												uVar11 = uVar11 + 1;
											} while ((int)uVar11 < (int)uVar47);
										}
										if ((*ppUVar51 != null) && (pSVar26 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar51,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar26 != null)) {
											uVar47 = (uint)pSVar26.Length;
											if (0 < (int)uVar47) {
												uVar11 = 0;
												do {
													if (uVar47 <= uVar11) goto code_r0x02b2e01c;
													if (pSVar26[(int)uVar11] == null) goto code_r0x02b2dcbc;
													UnityEngine_Collider.set_enabled(pSVar26[(int)uVar11],false);
													uVar47 = (uint)pSVar26.Length;
													uVar11 = uVar11 + 1;
												} while ((int)uVar11 < (int)uVar47);
											}
											if (*ppUVar48 != null) {
												pUVar55 = 0x1;
												UnityEngine_GameObject.SetActive(*ppUVar48,true);
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												this.__1__state = 1;
												goto LAB_02b2dcc8;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02b2dcbc;
		case 1:
			this.__1__state = -1;
			if (this._go_5__5 != null) {
				pWVar23 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__5, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				ppWVar49 = &this._gun_5__6;
				*ppWVar49 = pWVar23;
				func_0x026009b8(ppWVar49,pWVar23);
				if (this._go_5__5 != null) {
					pWVar50 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__5,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
					ppWVar52 = &this._att_5__7;
					*ppWVar52 = pWVar50;
					func_0x026009b8(ppWVar52,pWVar50);
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					aWStack_a8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
					bVar9 = this.sight;
					if (bVar9 != 0) {
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aWStack_a8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_a8,0,bVar9);
					}
					pSVar15 =  func_0x02600c80(System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_TypeInfo);
					System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar15,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>__ctor__);
					ppSVar63 = &this._origMeshes_5__8;
					*ppSVar63 = pSVar15;
					func_0x026009b8(ppSVar63,pSVar15);
					if ((this._go_5__5 != null) && (pSVar26 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar26 != null)) {
						uVar47 = (uint)pSVar26.Length;
						if (0 < (int)uVar47) {
							uVar11 = 0;
							do {
								if (uVar47 <= uVar11) goto code_r0x02b2e01c;
								pUVar68 = pSVar26[(int)uVar11];
								if (pUVar68 == null) goto code_r0x02b2dcbc;
								pSVar15 = *ppSVar63;
								pUVar20 = UnityEngine_MeshFilter.get_sharedMesh(pUVar68);
								if (pSVar15 == null) goto code_r0x02b2dcbc;
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar15, pUVar68,pUVar20,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_set_Item__);
								uVar47 = (uint)pSVar26.Length;
								uVar11 = uVar11 + 1;
							} while ((int)uVar11 < (int)uVar47);
						}
						if (*ppWVar52 != null) {
							Wardraft_Weapons_Attachments_GunAttachments.Apply(*ppWVar52,aWStack_a8[0]);
							if (*ppWVar49 != null) {
								pUVar55 = 0x1;
								(*ppWVar49).TestEyeAim = true;
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Weapons_ScopeView.InstantWeightForTests = true;
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								this.__1__state = 2;
								goto LAB_02b2dcc8;
							}
						}
					}
				}
			}
			goto code_r0x02b2dcbc;
		case 2:
			this.__1__state = -1;
			if (this._att_5__7 == null) goto code_r0x02b2dcbc;
			pUVar29 = Wardraft_Weapons_Attachments_GunAttachments.Instance(this._att_5__7,0);
			ppUVar48 = &this._optic_5__9;
			*ppUVar48 = pUVar29;
			func_0x026009b8(ppUVar48,pUVar29);
			if (this._go_5__5 == null) goto code_r0x02b2dcbc;
			pWVar53 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
			ppWVar66 = &this._scope_5__10;
			*ppWVar66 = pWVar53;
			func_0x026009b8(ppWVar66,pWVar53);
			pUVar55 = this._optic_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
			pWVar43 = 0x0;
			if (bVar8) {
				if (*ppUVar48 == null) goto code_r0x02b2dcbc;
				pWVar43 =  UnityEngine_GameObject.GetComponentInChildren<object>(*ppUVar48,true,  Method_UnityEngine_GameObject_GetComponentInChildren<OpticZero>__);
			}
			this._zero_5__11 = pWVar43;
			func_0x026009b8(&this._zero_5__11);
			pUVar55 = this._optic_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
			pUVar24 = 0x0;
			if (bVar8) {
				if ((*ppUVar48 == null) || (pUVar24 = UnityEngine_GameObject.get_transform(*ppUVar48), pUVar24 == null)) goto code_r0x02b2dcbc;
				pUVar24 = UnityEngine_Transform.Find(pUVar24,"Lens");
			}
			ppUVar62 = &this._lens_5__12;
			*ppUVar62 = pUVar24;
			func_0x026009b8(ppUVar62);
			if (this.sight == 0) {
				pWVar53 = *ppWVar66;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar53,null);
				bVar9 = 3;
				if (!bVar8) {
					bVar9 = 0;
				}
				if (this == null) goto code_r0x02b2dcbc;
			}
			else {
				bVar9 = Wardraft_Weapons_Attachments_GunAttachments.OpticKindOf(this.sight);
			}
			this._want_5__13 = bVar9;
			if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
			aimPoint = &this._aimPt_5__16;
			bVar8 = Wardraft_Weapons_Gun.SightLine(this._gun_5__6,&this._rl_5__14,&this._dl_5__15,abStack_ac,aimPoint);
			if (bVar8) {
				bVar8 = abStack_ac[0] == this._want_5__13;
			}
			else {
				bVar8 = false;
			}
			pSVar56 = this._tag_5__2;
			auStack_298[0] = abStack_ac[0];
			pIVar17 = func_0x02600b74(Wardraft_Weapons_SightKind_TypeInfo,auStack_298);
			SStack_270.hasValue = (bool)this._want_5__13;
			pIVar16 = func_0x02600b74(Wardraft_Weapons_SightKind_TypeInfo,&SStack_270);
			pSVar56 = System_String.Format("{0}: active sight {1} (want {2})",pSVar56,pIVar17,pIVar16);
			if (__this_03 == null) goto code_r0x02b2dcbc;
			Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
			pUVar55 = *ppUVar48;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
			if (bVar8) {
				pUVar24 = *aimPoint;
				pUVar64 = *ppUVar62;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(pUVar24,pUVar64);
				if (bVar8) {
					if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
					pUVar24 = this._gun_5__6._OpticRear_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar24,null);
				}
				else {
					bVar8 = false;
				}
				pSVar56 = this._tag_5__2;
				pUVar24 = this._aimPt_5__16;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar24,null);
				pSVar69 = ": the optic is not THE aim reference (aim point ";
				pSVar28 = "none";
				if (bVar10) {
					if (*aimPoint == null) goto code_r0x02b2dcbc;
					pSVar28 = UnityEngine_Object.get_name(*aimPoint);
				}
				pSVar56 = System_String.Concat(pSVar56,pSVar69,pSVar28,")");
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
			}
			pWVar19 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
			if ((pWVar19 == null) || (pWVar19.ironsFolded == null)) goto code_r0x02b2dcbc;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_298, pWVar19.ironsFolded,  Method_System_Collections_Generic_List<AttachmentLibrary_IronsEntry>_GetEnumerator__);
			SStack_d0._current = CONCAT44(fStack_284,auStack_298._16_4_);
			bVar9 = 0;
			SStack_d0._index = auStack_298._8_4_;
			SStack_d0._version = auStack_298._12_4_;
			SStack_d0._list = auStack_298._0_8_;
			while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_IronsEntry>_MoveNext__), bVar8) {
				if (SStack_d0._current != null) {
					pWVar44 = this.spec;
					if (pWVar44 == null) {
						pSVar56 = 0x0;
					}
					else {
						pSVar56 = pWVar44.dataName;
					}
					bVar8 = System_String.op_Equality(SStack_d0._current[1].klass,pSVar56);
					bVar9 = bVar9 | bVar8;
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_IronsEntry>_Dispose__);
			this._folded_5__17 = 0;
			if ((this._go_5__5 == null) || (pSVar26 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar26 == null)) goto code_r0x02b2dcbc;
			uVar47 = (uint)pSVar26.Length;
			if (0 < (int)uVar47) {
				uVar11 = 0;
				do {
					if (uVar47 <= uVar11) goto code_r0x02b2e01c;
					pUVar68 = pSVar26[(int)uVar11];
					if (pUVar68 == null) goto code_r0x02b2dcbc;
					pUVar55 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar68);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
					if (bVar8) {
						pUVar55 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar68);
						if ((pUVar55 == null) || (pSVar56 = UnityEngine_Object.get_name(pUVar55), pSVar56 == null)) goto code_r0x02b2dcbc;
						bVar8 = System_String.Contains(pSVar56,"IronsFolded");
						if (bVar8) {
							this._folded_5__17 = this._folded_5__17 + 1;
						}
					}
					uVar47 = (uint)pSVar26.Length;
					uVar11 = uVar11 + 1;
				} while ((int)uVar11 < (int)uVar47);
			}
			pUVar55 = *ppUVar48;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
			if ((bVar9 & bVar8) != 0) {
				iVar67 = this._folded_5__17;
				pSVar56 = System_String.Concat(this._tag_5__2,": iron sights NOT folded under the optic");
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,0 < iVar67,pSVar56);
			}
			pUVar55 = *ppUVar48;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pUVar55,null);
			if (bVar8) {
				iVar67 = this._folded_5__17;
				pSVar56 = System_String.Concat(this._tag_5__2,": irons folded without an optic");
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,iVar67 == 0,pSVar56);
			}
			bVar9 = this.sight;
			if (bVar9 == 2) {
				pUVar24 = *ppUVar62;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar24,null);
				if (bVar8) {
					if (((*ppUVar62 == null) || (pUVar68 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<MeshFilter>__), pUVar68 == null)) || (pUVar20 = UnityEngine_MeshFilter.get_sharedMesh(pUVar68), pUVar20 == null)) goto code_r0x02b2dcbc;
					UnityEngine_Mesh.get_bounds(auStack_298,pUVar20);
					uVar74 = auStack_298._12_4_;
					pSVar56 = this._tag_5__2;
					auStack_298._0_4_ = (float)auStack_298._12_4_ * 2000.0;
					pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
					SStack_270._0_4_ = (float)auStack_298._16_4_ * 2000.0;
					pIVar16 = func_0x02600b74(float_TypeInfo,&SStack_270);
					pSVar56 = System_String.Format("{0}: holo window {1:F1} x {2:F1} mm (want >= 33 x 25)",pSVar56,pIVar17,pIVar16);
					Wardraft_Dev_SightFixSelfTest.Check(__this_03,0.0164 <= (float)uVar74 && 0.0124 <= (float)auStack_298._16_4_,pSVar56);
					if (((this._lens_5__12 == null) || (pUVar18 =  UnityEngine_Component.GetComponent<object>(this._lens_5__12,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar18 == null)) || (pUVar21 = UnityEngine_Renderer.get_sharedMaterial(pUVar18), pUVar21 == null)) goto code_r0x02b2dcbc;
					pUVar55 =  UnityEngine_Material.get_shader(pUVar21);
					if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo);
					}
					pUVar13 = Wardraft_Dev_SightFixSelfTest.get_sh_();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar8 = UnityEngine_Object.op_Equality(pUVar55,pUVar13);
					if (bVar8) {
						pUVar21 = UnityEngine_Renderer.get_sharedMaterial(pUVar18);
						if (pUVar21 == null) goto code_r0x02b2dcbc;
						fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_Fixed");
						bVar8 = fVar75 < 0.5;
					}
					else {
						bVar8 = false;
					}
					pSVar56 = System_String.Concat(this._tag_5__2,": holo lens is not the projected-ring reticle");
					Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
				}
				bVar9 = this.sight;
			}
			if (bVar9 == 10) {
				pUVar24 = *ppUVar62;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar24,null);
				if (bVar8) {
					if (((*ppUVar62 == null) || (pUVar18 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar18 == null)) || (pUVar21 = UnityEngine_Renderer.get_sharedMaterial(pUVar18), pUVar21 == null)) goto code_r0x02b2dcbc;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_CrossInner");
					fVar138 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_CrossOuter");
					fVar133 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_CrossHalf");
					fVar127 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_DotRadius");
					fVar95 = UnityEngine_Material.GetFloat(pUVar21,"_Fixed");
					if ((fVar95 <= 0.5) || (fVar138 < 14.0)) {
						bVar8 = false;
						goto code_r0x02b2b8cc;
					}
					if (fVar138 <= 18.0) {
						if (38.0 <= fVar133) {
							if (fVar133 <= 46.0) {
								if (fVar127 < 9.0) goto code_r0x02b2d6d8;
								if (10.0 < fVar127) goto code_r0x02b2d9a8;
								if (0.0 < fVar75) goto code_r0x02b2d9f4;
								fVar95 = UnityEngine_Material.GetFloat(pUVar21,"_RingRadius");
								if (fVar95 <= 0.0) {
									fVar95 = UnityEngine_Material.GetFloat(pUVar21,"_Ring2Radius");
									if (0.0 < fVar95) goto code_r0x02b2d6d8;
									if (*ppUVar62 == null) goto code_r0x02b2dcbc;
									pUVar55 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<ReticleEyeGate>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
								}
								else {
									bVar8 = false;
								}
							}
							else {
		code_r0x02b2d9f4:
								bVar8 = false;
							}
						}
						else {
		code_r0x02b2d9a8:
							bVar8 = false;
						}
					}
					else {
		code_r0x02b2d6d8:
						bVar8 = false;
					}
		code_r0x02b2b8cc:
					pSVar26 = func_0x02600adc(object___TypeInfo,9);
					if (pSVar26 == null) goto code_r0x02b2dcbc;
					pSVar56 = this._tag_5__2;
					if ((pSVar56 != null) && (lVar27 = func_0x02600b70(pSVar56,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
					pSVar26[0] = pSVar56;
					func_0x026009b8(pSVar26.m_Items,pSVar56);
					fVar95 = UnityEngine_Material.GetFloat(pUVar21,"_Fixed");
					auStack_298._0_4_ = fVar95;
					pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
					pSVar26[1] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
					SStack_270._0_4_ = fVar138;
					pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_270);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
					pSVar26[2] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
					fStack_244 = fVar133;
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_244);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
					pSVar26[3] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
					fStack_248 = fVar127;
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_248);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 5) goto code_r0x02b2e01c;
					pSVar26[4] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 4,pIVar17);
					fStack_24c = fVar75;
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_24c);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 6) goto code_r0x02b2e01c;
					pSVar26[5] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 5,pIVar17);
					fStack_250 = UnityEngine_Material.GetFloat(pUVar21,"_RingRadius");
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_250);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 7) goto code_r0x02b2e01c;
					pSVar26[6] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 6,pIVar17);
					fStack_254 = UnityEngine_Material.GetFloat(pUVar21,"_Ring2Radius");
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_254);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 8) goto code_r0x02b2e01c;
					pSVar26[7] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 7,pIVar17);
					if (*ppUVar62 == null) goto code_r0x02b2dcbc;
					pUVar55 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<ReticleEyeGate>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					auStack_258[0] = UnityEngine_Object.op_Inequality(pUVar55,null);
					pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_258);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 9) goto code_r0x02b2e01c;
					pSVar26[8] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 8,pIVar17);
					pSVar56 = System_String.Format("{0}: reflex material: fixed {1}, empty centre {2:F1} MOA, {3:F1} MOA across, line {4:F1} MOA, dot {5}, rings {6}/{7}, eye gate {8}",pSVar26);
					if (__this_03 == null) goto code_r0x02b2dcbc;
					Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
				}
			}
			bVar9 = this.sight;
			if (bVar9 == 1) {
				pUVar24 = *ppUVar62;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar24,null);
				if (bVar8) {
					if (((*ppUVar62 == null) || (pUVar18 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar18 == null)) || (pUVar21 = UnityEngine_Renderer.get_sharedMaterial(pUVar18), pUVar21 == null)) goto code_r0x02b2dcbc;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_DotRadius");
					fVar95 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_Fixed");
					if ((fVar75 <= 0.5) || (bVar8 = UnityEngine_Material.HasProperty(pUVar21,"_ConeFull"), bVar8)) {
						bVar8 = false;
					}
					else if (2.5 <= fVar95) {
						if (fVar95 <= 3.5) {
							if (*ppUVar62 == null) goto code_r0x02b2dcbc;
							pUVar55 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<ReticleEyeGate>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
						}
						else {
							bVar8 = false;
						}
					}
					else {
						bVar8 = false;
					}
					pSVar26 = func_0x02600adc(object___TypeInfo,4);
					if (pSVar26 == null) goto code_r0x02b2dcbc;
					pSVar56 = this._tag_5__2;
					if ((pSVar56 != null) && (lVar27 = func_0x02600b70(pSVar56,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
					pSVar26[0] = pSVar56;
					func_0x026009b8(pSVar26.m_Items,pSVar56);
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_Fixed");
					auStack_298._0_4_ = fVar75;
					pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
					pSVar26[1] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
					SStack_270._0_4_ = fVar95;
					pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_270);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
					pSVar26[2] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
					if (*ppUVar62 == null) goto code_r0x02b2dcbc;
					pUVar55 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<ReticleEyeGate>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar55,null);
					fStack_244 = (float)CONCAT31(fStack_244._1_3_,bVar10);
					pIVar17 = func_0x02600b74(bool_TypeInfo,&fStack_244);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
					pSVar26[3] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
					pSVar56 = System_String.Format("{0}: dot material: fixed {1}, {2:F1} MOA across (want ~3), no fade cone, eye gate {3}",pSVar26);
					if (__this_03 == null) goto code_r0x02b2dcbc;
					Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
				}
				bVar9 = this.sight;
			}
			if (bVar9 == 2) {
				pUVar24 = *ppUVar62;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar24,null);
				if (bVar8) {
					if (((*ppUVar62 == null) || (pUVar18 =  UnityEngine_Component.GetComponent<object>(*ppUVar62,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar18 == null)) || (pUVar21 = UnityEngine_Renderer.get_sharedMaterial(pUVar18), pUVar21 == null)) goto code_r0x02b2dcbc;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_RingRadius");
					fVar127 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_RingWidth");
					fVar95 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					fVar75 = UnityEngine_Material.GetFloat(pUVar21,"_DotRadius");
					fVar75 = fVar75 / 0.000290888 + fVar75 / 0.000290888;
					if ((fVar127 < 60.0) || (70.0 < fVar127)) {
						bVar8 = false;
					}
					else if (2.5 <= fVar95) {
						if (fVar95 <= 3.5) {
							if (1.5 <= fVar75) {
								bVar8 = fVar75 <= 2.5;
							}
							else {
								bVar8 = false;
							}
						}
						else {
							bVar8 = false;
						}
					}
					else {
						bVar8 = false;
					}
					pSVar26 = func_0x02600adc(object___TypeInfo,4);
					if (pSVar26 == null) goto code_r0x02b2dcbc;
					pSVar56 = this._tag_5__2;
					if ((pSVar56 != null) && (lVar27 = func_0x02600b70(pSVar56,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
					pSVar26[0] = pSVar56;
					func_0x026009b8(pSVar26.m_Items,pSVar56);
					auStack_298._0_4_ = fVar127;
					pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
					pSVar26[1] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
					SStack_270._0_4_ = fVar95;
					pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_270);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
					pSVar26[2] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
					fStack_244 = fVar75;
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_244);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
					pSVar26[3] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
					pSVar56 = System_String.Format("{0}: holo reticle {1:F0} MOA ring (want ~65), {2:F1} MOA line (~3), {3:F1} MOA dot (~2)",pSVar26);
					if (__this_03 == null) goto code_r0x02b2dcbc;
					Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
				}
			}
			if (this.sight != 0) {
				pUVar55 = *ppUVar48;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
				if (bVar8) {
					pSVar14 = Wardraft_Dev_SightFixSelfTest.TintCheck(__this_03,this._tag_5__2,this._optic_5__9,this._lens_5__12);
					this.__2__current = pSVar14;
					func_0x026009b8(&this.__2__current,pSVar14);
					iVar67 = 3;
					break;
				}
			}
			goto code_r0x02b2c170;
		case 3:
			this.__1__state = -1;
		code_r0x02b2c170:
			iVar67 = this.seed;
			__this_02 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(__this_02,iVar67 * 0xd + 0x309);
			if (this._gun_5__6 == null) {
		code_r0x02b2dcbc:
				ThrowNullReferenceException();
			}
			pWVar60 = this._gun_5__6.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar60,null);
			if (bVar8) {
				if ((this._gun_5__6 == null) || (pWVar60 = this._gun_5__6.recoil, pWVar60 == null)) goto code_r0x02b2dcbc;
				UnityEngine_Behaviour.set_enabled(pWVar60,false);
			}
			if ((this._go_5__5 == null) || (pUVar24 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar24 == null)) goto code_r0x02b2dcbc;
			iVar34 = this.seed;
			iVar67 = iVar34 + 7;
			if (-1 < iVar34) {
				iVar67 = iVar34;
			}
			value_04.y = (float)(iVar67 >> 3) * 40.0 + 300.0;
			value_04.x = (float)(iVar34 % 8) * 40.0 + -150.0;
			value_04.z = 150.0;
			UnityEngine_Transform.set_position(pUVar24,value_04);
			if ((this._go_5__5 == null) || (pUVar24 = UnityEngine_GameObject.get_transform(this._go_5__5), __this_02 == null)) goto code_r0x02b2dcbc;
			dVar83 = (double)(*(__this_02.klass.vtable)._8_NextDouble.methodPtr) (__this_02,(__this_02.klass.vtable)._8_NextDouble.method);
			dVar84 = (double)(*(__this_02.klass.vtable)._8_NextDouble.methodPtr) (__this_02,(__this_02.klass.vtable)._8_NextDouble.method);
			dVar85 = (double)(*(__this_02.klass.vtable)._8_NextDouble.methodPtr) (__this_02,(__this_02.klass.vtable)._8_NextDouble.method);
			euler.x = (float)(dVar83 * 30.0 + -15.0) * 0.017453292;
			euler.y = (float)(dVar84 * 360.0) * 0.017453292;
			euler.z = (float)(dVar85 * 20.0 + -10.0) * 0.017453292;
			UVar148 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar24 == null) goto code_r0x02b2dcbc;
			UnityEngine_Transform.set_rotation(pUVar24,UVar148);
			if ((this._go_5__5 == null) || (pSVar26 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pSVar26 == null)) goto code_r0x02b2dcbc;
			uVar47 = (uint)pSVar26.Length;
			if (0 < (int)uVar47) {
				uVar11 = 0;
				do {
					if (uVar47 <= uVar11) goto code_r0x02b2e01c;
					pUVar61 = pSVar26[(int)uVar11];
					if (pUVar61 == null) goto code_r0x02b2dcbc;
					UnityEngine_Rigidbody.set_interpolation(pUVar61,0);
					pUVar24 = UnityEngine_Component.get_transform(pUVar61);
					if (pUVar24 == null) goto code_r0x02b2dcbc;
					UVar147 = UnityEngine_Transform.get_position(pUVar24);
					UnityEngine_Rigidbody.set_position(pUVar61,UVar147);
					pUVar24 = UnityEngine_Component.get_transform(pUVar61);
					if (pUVar24 == null) goto code_r0x02b2dcbc;
					UVar148 = UnityEngine_Transform.get_rotation(pUVar24);
					UnityEngine_Rigidbody.set_rotation(pUVar61,UVar148);
					uVar47 = (uint)pSVar26.Length;
					uVar11 = uVar11 + 1;
				} while ((int)uVar11 < (int)uVar47);
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if ((this._go_5__5 == null) || (pUVar24 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar24 == null)) goto code_r0x02b2dcbc;
			UVar147 = UnityEngine_Transform.get_position(pUVar24);
			pUVar29 = this._go_5__5;
			(this._setPos_5__18).x = UVar147.x;
			(this._setPos_5__18).y = UVar147.y;
			(this._setPos_5__18).z = UVar147.z;
			if ((pUVar29 == null) || (pUVar24 = UnityEngine_GameObject.get_transform(pUVar29), pUVar24 == null)) goto code_r0x02b2dcbc;
			UVar148 = UnityEngine_Transform.get_rotation(pUVar24);
			(this._setRot_5__19).x = UVar148.x;
			(this._setRot_5__19).y = UVar148.y;
			(this._setRot_5__19).z = UVar148.z;
			(this._setRot_5__19).w = UVar148.w;
			this._f_5__33 = 0;
		code_r0x02b2c434:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar67 = 4;
			break;
		case 4:
			this.__1__state = -1;
			if ((this._go_5__5 == null) || (pUVar24 = UnityEngine_GameObject.get_transform(this._go_5__5), pUVar24 == null)) goto code_r0x02b2dcbc;
			UnityEngine_Transform.SetPositionAndRotation(pUVar24,this._setPos_5__18,this._setRot_5__19);
			iVar67 = this._f_5__33 + 1;
			this._f_5__33 = iVar67;
			if (3 < iVar67) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				if (this._go_5__5 != null) {
					pUVar24 = UnityEngine_GameObject.get_transform(this._go_5__5);
					ppUVar62 = &this._g_5__20;
					this._g_5__20 = pUVar24;
					func_0x026009b8(ppUVar62,pUVar24);
					if (this._g_5__20 != null) {
						UVar147 = UnityEngine_Transform.TransformDirection(this._g_5__20,(this._dl_5__15).x,(this._dl_5__15).y, (this._dl_5__15).z);
						fVar127 = UVar147.z;
						fVar95 = UVar147.y;
						fVar75 = UVar147.x;
						UStack_e0._0_8_ = UVar147._0_8_;
						UStack_e0.z = fVar127;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar133 = SQRT(fVar127 * fVar127 + fVar75 * fVar75 + fVar95 * fVar95);
						if (fVar133 <= 1e-05) {
							pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar75 = (pUVar35.zeroVector).x;
							fVar95 = (pUVar35.zeroVector).y;
							fVar127 = (pUVar35.zeroVector).z;
						}
						else {
							fVar75 = fVar75 / fVar133;
							fVar95 = fVar95 / fVar133;
							fVar127 = fVar127 / fVar133;
						}
						pUVar24 = this._g_5__20;
						(this.__8__1).axis.x = fVar75;
						(this.__8__1).axis.y = fVar95;
						(this.__8__1).axis.z = fVar127;
						if (pUVar24 != null) {
							UVar147 = UnityEngine_Transform.TransformPoint(pUVar24,(this._rl_5__14).x,(this._rl_5__14).y, (this._rl_5__14).z);
							(this._rear_5__21).x = UVar147.x;
							(this._rear_5__21).y = UVar147.y;
							(this._rear_5__21).z = UVar147.z;
							pUVar24 = this._aimPt_5__16;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = UnityEngine_Object.op_Inequality(pUVar24,null);
							if (bVar8) {
								if (this._aimPt_5__16 == null) goto code_r0x02b2dcbc;
								UVar147 = UnityEngine_Transform.get_position(this._aimPt_5__16);
								fVar127 = UVar147.z;
								fVar95 = UVar147.y;
								fVar75 = UVar147.x;
							}
							else {
								uVar101 = (this.__8__1).axis.x;
								uVar105 = (this.__8__1).axis.y;
								uVar71 = (this._rear_5__21).x;
								uVar86 = (this._rear_5__21).y;
								fVar75 = (float)uVar71 + (float)uVar101 * 0.1;
								fVar95 = (float)uVar86 + (float)uVar105 * 0.1;
								fVar127 = (this._rear_5__21).z + (this.__8__1).axis.z * 0.1;
							}
							(this.__8__1).aimPoint.x = fVar75;
							(this.__8__1).aimPoint.y = fVar95;
							(this.__8__1).aimPoint.z = fVar127;
							if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar36 = Wardraft_Dev_SightFixSelfTest.Ranges;
							if (pSVar36 != null) {
								pWVar3 = &this.__8__1;
								pUVar59 =  func_0x02600adc(UnityEngine_GameObject_.TypeInfo,(int)pSVar36.Length);
								pWVar3.walls = pUVar59;
								func_0x026009b8(pWVar3,pUVar59);
								uVar65 = 0;
								lVar27 = 0x20;
								while( true ) {
									if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar36 = Wardraft_Dev_SightFixSelfTest.Ranges;
									if (pSVar36 == null) goto code_r0x02b2dcbc;
									if ((long)(int)pSVar36.Length <= (long)uVar65) break;
									pUVar55 =  UnityEngine_GameObject.CreatePrimitive(3);
									if (pUVar55 == null) goto code_r0x02b2dcbc;
									UnityEngine_Object.set_name(pUVar55,"__SightWall");
									pUVar18 =  UnityEngine_GameObject.GetComponent<object>(pUVar55,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
									if (pUVar18 == null) goto code_r0x02b2dcbc;
									UnityEngine_Renderer.set_enabled(pUVar18,false);
									pUVar24 = UnityEngine_GameObject.get_transform(pUVar55);
									if (*ppUVar62 == null) goto code_r0x02b2dcbc;
									UVar147 = (this.__8__1).axis;
									UVar145 = UnityEngine_Transform.get_up(*ppUVar62);
									UVar148 = UnityEngine_Quaternion.LookRotation(UVar147,UVar145);
									if (pUVar24 == null) goto code_r0x02b2dcbc;
									UnityEngine_Transform.set_rotation(pUVar24,UVar148);
									pUVar24 = UnityEngine_GameObject.get_transform(pUVar55);
									if (pUVar24 == null) goto code_r0x02b2dcbc;
									value_00.z = 0.2;
									value_00.x = 12.0;
									value_00.y = 12.0;
									UnityEngine_Transform.set_localScale(pUVar24,value_00);
									pUVar24 = UnityEngine_GameObject.get_transform(pUVar55);
									uVar128 = (this.__8__1).aimPoint.x;
									uVar130 = (this.__8__1).aimPoint.y;
									fVar75 = (this.__8__1).aimPoint.z;
									uVar132 = (this.__8__1).axis.x;
									uVar135 = (this.__8__1).axis.y;
									fVar95 = (this.__8__1).axis.z;
									if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo);
									}
									pSVar36 = Wardraft_Dev_SightFixSelfTest.Ranges;
									if (pSVar36 == null) goto code_r0x02b2dcbc;
									if ((uint)pSVar36.Length <= uVar65) goto code_r0x02b2e01c;
									if (pUVar24 == null) goto code_r0x02b2dcbc;
									fVar127 = pSVar36[uVar65] + 0.1;
									value_01.x = (float)uVar128 + (float)uVar132 * fVar127;
									value_01.z = fVar75 + fVar95 * fVar127;
									value_01.y = (float)uVar130 + (float)uVar135 * fVar127;
									UnityEngine_Transform.set_position(pUVar24,value_01);
									UnityEngine_GameObject.SetActive(pUVar55,false);
									pUVar59 = pWVar3.walls;
									if (pUVar59 == null) goto code_r0x02b2dcbc;
									if ((uint)pUVar59.Length <= uVar65) goto code_r0x02b2e01c;
									puVar4 = (undefined8 *)((long)pUVar59.m_Items + lVar27 + -0x20);
									*puVar4 = pUVar55;
									func_0x026009b8(puVar4,pUVar55);
									uVar65 = uVar65 + 1;
									lVar27 = lVar27 + 8;
								}
								if (this.spec == null) {
									bVar8 = false;
								}
								else {
									iVar67 = this.spec.kind;
									bVar8 = true;
									if ((iVar67 != 0) && (iVar67 != 6)) {
										bVar8 = iVar67 == 1;
									}
								}
								bVar9 = this._want_5__13;
								if (bVar9 == 3) {
									pSVar36 = func_0x02600adc(float___TypeInfo,2);
									if (pSVar36 == null) goto code_r0x02b2dcbc;
									iVar67 = (int)pSVar36.Length;
									if ((iVar67 == 0) || (pSVar36[0] = 0.05, iVar67 == 1)) goto code_r0x02b2e01c;
									pSVar36[1] = 0.09;
								}
								else {
									pSVar36 = func_0x02600adc(float___TypeInfo,2);
									if (bVar9 == 0) {
										if (pSVar36 == null) goto code_r0x02b2dcbc;
										iVar67 = (int)pSVar36.Length;
										if ((iVar67 == 0) || (pSVar36[0] = 0.15, iVar67 == 1)) goto code_r0x02b2e01c;
										fVar75 = *(float *)(&UNK_01157a90 /* constant table: float[] {0.55, 0.32, 1.6, 6.5} or int[] {1057803469, 1050924810, 1070386381, 1087373312} */ + (ulong)!bVar8 * 4);
									}
									else {
										if (pSVar36 == null) goto code_r0x02b2dcbc;
										iVar67 = (int)pSVar36.Length;
										if ((iVar67 == 0) || (pSVar36[0] = *(float *)(&UNK_01156f78 /* constant table: float[] {0.35, 0.1, 28, 0} or int[] {1051931443, 1036831949, 1105199104, 0} */ + (ulong)!bVar8 * 4), iVar67 == 1)) goto code_r0x02b2e01c;
										fVar75 = 0.25;
										if (bVar8) {
											fVar75 = 0.6;
										}
									}
									pSVar36[1] = fVar75;
									if (this == null) goto code_r0x02b2dcbc;
								}
								this._dists_5__22 = pSVar36;
								func_0x026009b8(&this._dists_5__22);
								pSVar36 = func_0x02600adc(float___TypeInfo,7);
								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar36, _Field_<PrivateImplementationDetails>_542EBCACE4CAE684B021E7A042C15C7DE4D30A7B5DA07718DB31872655A649D8);
								if (this._g_5__20 == null) goto code_r0x02b2dcbc;
								UVar147 = UnityEngine_Transform.get_right(this._g_5__20);
								pUVar24 = this._g_5__20;
								(this._right_5__23).x = UVar147.x;
								(this._right_5__23).y = UVar147.y;
								(this._right_5__23).z = UVar147.z;
								if (pUVar24 == null) goto code_r0x02b2dcbc;
								UVar147 = UnityEngine_Transform.get_up(pUVar24);
								(this._up_5__24).x = UVar147.x;
								(this._up_5__24).y = UVar147.y;
								(this._up_5__24).z = UVar147.z;
								this._worstImpact_5__25 = 0.0;
								this._worstFix_5__26 = 0.0;
								this._fullEyes_5__27 = 0;
								this._eyes_5__28 = 0;
								if (__this_03 == null) goto code_r0x02b2dcbc;
								__this_03.lastVis = "";
								func_0x026009b8();
								(this._camLocalPos_5__29).hasValue = false;
								*(undefined3 *)&(this._camLocalPos_5__29).field_0x1 = 0;
								(this._camLocalPos_5__29).value.x = 0.0;
								(this._camLocalPos_5__29).value.y = 0.0;
								(this._camLocalPos_5__29).value.z = 0.0;
								pUVar40 = UnityEngine_Quaternion_TypeInfo.static_fields;
								fVar75 = (pUVar40.identityQuaternion).z;
								fVar95 = (pUVar40.identityQuaternion).w;
								fVar127 = (pUVar40.identityQuaternion).x;
								fVar133 = (pUVar40.identityQuaternion).y;
								this._camDrift_5__31 = 0.0;
								(this._camLocalRot_5__30).z = fVar75;
								(this._camLocalRot_5__30).w = fVar95;
								(this._camLocalRot_5__30).x = fVar127;
								(this._camLocalRot_5__30).y = fVar133;
								pUVar29 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar29,"__SightEye");
								if (pUVar29 == null) goto code_r0x02b2dcbc;
								pUVar24 = UnityEngine_GameObject.get_transform(pUVar29);
								this._eyeT_5__32 = pUVar24;
								func_0x026009b8(&this._eyeT_5__32);
								if (this._want_5__13 != 3) {
									pSVar46 = this._dists_5__22;
									if (pSVar46 == null) goto code_r0x02b2dcbc;
									if ((int)pSVar46.Length < 1) goto code_r0x02b2cdac;
									uVar65 = 0;
									uVar39 = pSVar46.Length & 0xffffffff;
									goto code_r0x02b2c674;
								}
								pWVar53 = this._scope_5__10;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar8 = UnityEngine_Object.op_Inequality(pWVar53,null);
								if (bVar8) {
									pUVar55 = this._optic_5__9;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
									if (bVar8) {
										pUVar24 = this._lens_5__12;
									}
									else {
										if (*ppUVar62 == null) goto code_r0x02b2dcbc;
										pUVar24 = UnityEngine_Transform.Find(*ppUVar62,"ScopeLens");
									}
									if (pUVar24 == null) goto code_r0x02b2dcbc;
									UVar147 = UnityEngine_Transform.get_position(pUVar24);
									fVar127 = UVar147.z;
									fVar95 = UVar147.y;
									fVar75 = UVar147.x;
								}
								else {
									fVar75 = (this._rear_5__21).x;
									fVar95 = (this._rear_5__21).y;
									fVar127 = (this._rear_5__21).z;
								}
								pSVar36 = this._dists_5__22;
								(this._lensPos_5__34).x = fVar75;
								(this._lensPos_5__34).y = fVar95;
								(this._lensPos_5__34).z = fVar127;
								this.__7__wrap37 = pSVar36;
								func_0x026009b8(&this.__7__wrap37);
								uVar47 = 0;
								this.__7__wrap38 = 0;
								goto code_r0x02b2dd78;
							}
						}
					}
				}
				goto code_r0x02b2dcbc;
			}
			goto code_r0x02b2c434;
		case 5:
			this.__1__state = -1;
			this._eyes_5__28 = this._eyes_5__28 + 1;
			pWVar53 = this._scope_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar8 = UnityEngine_Object.op_Equality(pWVar53,null);
			if (!bVar8) {
				pWVar53 = this._scope_5__10;
				if (pWVar53 == null) goto code_r0x02b2dcbc;
				if (pWVar53._Active_k__BackingField != false) {
					pUVar54 = pWVar53.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Equality(pUVar54,null);
					if (!bVar8) {
						if ((this._scope_5__10 != null) && (pUVar54 = this._scope_5__10.cam, pUVar54 != null)) {
							pUVar64 = this._g_5__20;
							pUVar24 = UnityEngine_Component.get_transform(pUVar54);
							if ((pUVar24 != null) && (UVar147 = UnityEngine_Transform.get_position(pUVar24), pUVar64 != null)) {
								UVar147 = UnityEngine_Transform.InverseTransformPoint(pUVar64,UVar147);
								if (this._g_5__20 != null) {
									UVar148 = UnityEngine_Transform.get_rotation(this._g_5__20);
									UVar148 = UnityEngine_Quaternion.Inverse(UVar148);
									fVar133 = UVar148.w;
									fVar127 = UVar148.z;
									fVar95 = UVar148.y;
									fVar75 = UVar148.x;
									pUVar24 = UnityEngine_Component.get_transform(pUVar54);
									if (pUVar24 != null) {
										UVar148 = UnityEngine_Transform.get_rotation(pUVar24);
										fVar94 = UVar148.w;
										fVar73 = UVar148.z;
										fVar140 = UVar148.y;
										fVar138 = UVar148.x;
										fVar131 = (fVar95 * fVar73 + fVar133 * fVar138 + fVar75 * fVar94) - fVar127 * fVar140;
										fVar129 = (fVar127 * fVar138 + fVar133 * fVar140 + fVar95 * fVar94) - fVar75 * fVar73;
										UVar146.z = (fVar75 * fVar140 + fVar133 * fVar73 + fVar127 * fVar94) - fVar95 * fVar138;
										fVar75 = ((fVar133 * fVar94 - fVar75 * fVar138) - fVar95 * fVar140) - fVar127 * fVar73;
										__this_00 = &this._camLocalPos_5__29;
										if ((this._camLocalPos_5__29).hasValue == false) {
											auStack_298._0_8_ = 0x0;
											auStack_298._8_4_ = 0.0;
											auStack_298._12_4_ = 0.0;
											System_Nullable<Vector3>.ctor(auStack_298,UVar147, Method_System_Nullable<Vector3>__ctor__);
											(this._camLocalPos_5__29).value.y = (float)auStack_298._8_4_;
											(this._camLocalPos_5__29).value.z = (float)auStack_298._12_4_;
											__this_00.hasValue = (bool)auStack_298[0];
											*(undefined3 *)&__this_00.field_0x1 = auStack_298._1_3_;
											(__this_00.value).x = (float)auStack_298._4_4_;
											(this._camLocalRot_5__30).x = fVar131;
											(this._camLocalRot_5__30).y = fVar129;
											(this._camLocalRot_5__30).z = UVar146.z;
											(this._camLocalRot_5__30).w = fVar75;
										}
										else {
											fVar95 = this._camDrift_5__31;
											UVar145 = System_Nullable<Vector3>.get_Value(__this_00,  Method_System_Nullable<Vector3>_get_Value__);
											fVar138 = UVar147.x - UVar145.x;
											fVar133 = UVar147.y - UVar145.y;
											fVar127 = UVar147.z - UVar145.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar75 = (float)NEON_fminnm(ABS(fVar75 * (this._camLocalRot_5__30).w + UVar146.z * (this._camLocalRot_5__30).z + fVar131 * (this._camLocalRot_5__30).x + fVar129 * (this._camLocalRot_5__30).y), 0x3f800000);
											fVar140 = 0.0;
											if (fVar75 <= 0.999999) {
												fVar75 = (float)func_0x05699b20();
												fVar140 = (fVar75 + fVar75) * 57.29578;
											}
											fVar75 = SQRT(fVar127 * fVar127 + fVar138 * fVar138 + fVar133 * fVar133) * 1000.0;
											if (fVar75 <= fVar140 * 60.0) {
												fVar75 = fVar140 * 60.0;
											}
											if (fVar95 <= fVar75) {
												fVar95 = fVar75;
											}
											this._camDrift_5__31 = fVar95;
										}
										if (this._gun_5__6 != null) {
											Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_f0,&UStack_100);
											iVar67 = 0;
											this._fullEyes_5__27 = this._fullEyes_5__27 + 1;
											while( true ) {
												if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar36 = Wardraft_Dev_SightFixSelfTest.Ranges;
												if (pSVar36 == null) break;
												if ((int)pSVar36.Length <= iVar67) goto code_r0x02b28eac;
												pUVar24 = UnityEngine_Component.get_transform(pUVar54);
												if (pUVar24 == null) break;
												UVar147 = UnityEngine_Transform.get_position(pUVar24);
												pUVar24 = UnityEngine_Component.get_transform(pUVar54);
												if (pUVar24 == null) break;
												UVar145 = UnityEngine_Transform.get_forward(pUVar24);
												fVar95 = UVar145.z;
												fVar75 = UVar145.y;
												if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												uVar74 = Wardraft_Dev_SightFixSelfTest.<TestOne>g__WallP_26_1(iVar67,&this.__8__1,0);
												p_03.y = fVar75;
												p_03.x = (float)uVar74;
												p_03.z = fVar95;
												UVar147 = Wardraft_Dev_SightFixSelfTest.Plane(UVar147,UVar145,p_03,(this.__8__1).axis);
												fVar75 = this._worstImpact_5__25;
												o_02.z = UStack_f0.z;
												o_02.x = UStack_f0.x;
												o_02.y = UStack_f0.y;
												d_02.z = UStack_100.z;
												d_02.x = UStack_100.x;
												d_02.y = UStack_100.y;
												fVar95 = UVar147.y;
												fVar127 = UVar147.z;
												uVar74 = Wardraft_Dev_SightFixSelfTest.<TestOne>g__WallP_26_1(iVar67,&this.__8__1,0);
												p_04.y = fVar95;
												p_04.x = (float)uVar74;
												p_04.z = fVar127;
												UVar145 = Wardraft_Dev_SightFixSelfTest.Plane(o_02,d_02,p_04,(this.__8__1).axis);
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar133 = UVar145.z - UVar147.z;
												fVar95 = UVar145.x - UVar147.x;
												fVar127 = UVar145.y - UVar147.y;
												fVar95 = SQRT(fVar133 * fVar133 + fVar95 * fVar95 + fVar127 * fVar127);
												if (fVar75 <= fVar95) {
													fVar75 = fVar95;
												}
												iVar67 = iVar67 + 1;
												this._worstImpact_5__25 = fVar75;
											}
										}
									}
								}
							}
						}
						goto code_r0x02b2dcbc;
					}
				}
			}
			pSVar56 = this._tag_5__2;
			auStack_298._0_4_ = this._dist_5__40 * 100.0;
			pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
			SStack_270._0_4_ = this._r_5__43 * 1000.0;
			pIVar16 = func_0x02600b74(float_TypeInfo,&SStack_270);
			pSVar56 = System_String.Format("{0}: scope not on for an eye {1:F0} cm behind, {2:F0} mm off",pSVar56,pIVar17,pIVar16);
			if (__this_03 == null) goto code_r0x02b2dcbc;
			Wardraft_Dev_SightFixSelfTest.Fail(__this_03,pSVar56);
		code_r0x02b28eac:
			fVar75 = this._r_5__43;
			iVar67 = this._a_5__44 + 1;
			iVar34 = 6;
			if (fVar75 == 0.0) {
				iVar34 = 1;
			}
			this._a_5__44 = iVar67;
			if (iVar34 <= iVar67) {
				uVar47 = this.__7__wrap41 + 1;
				this.__7__wrap41 = uVar47;
				goto code_r0x02b2dd48;
			}
		code_r0x02b2de70:
			pUVar2 = &(this.__8__1).axis;
			uVar119 = pUVar2.x;
			uVar124 = pUVar2.y;
			fVar95 = this._dist_5__40;
			uVar134 = (this._lensPos_5__34).x;
			uVar136 = (this._lensPos_5__34).y;
			fVar138 = (this._lensPos_5__34).z;
			fVar127 = (this.__8__1).axis.z;
			UVar147 = *pUVar2;
			uVar141 = (this._right_5__23).x;
			uVar142 = (this._right_5__23).y;
			fVar140 = (this._right_5__23).z;
			func_0x05699b70(((float)iVar67 * 3.1415927) / 3.0,&fStack_2a4,&fStack_2a8);
			uVar110 = pUVar1.x;
			uVar114 = pUVar1.y;
			fVar133 = (this._up_5__24).z;
			pUVar24 = this._eyeT_5__32;
			UVar148 = UnityEngine_Quaternion.LookRotation(UVar147,*pUVar1);
			if (pUVar24 == null) goto code_r0x02b2dcbc;
			fVar127 = (fVar138 - fVar127 * fVar95) + fVar75 * (fStack_2a8 * fVar140 + fStack_2a4 * fVar133);
			position_01.x = ((float)uVar134 - (float)uVar119 * fVar95) + ((float)uVar141 * fStack_2a8 + (float)uVar110 * fStack_2a4) * fVar75;
			fVar75 = ((float)uVar136 - (float)uVar124 * fVar95) + ((float)uVar142 * fStack_2a8 + (float)uVar114 * fStack_2a4) * fVar75;
			position_01.y = fVar75;
			position_01.z = fVar127;
			UnityEngine_Transform.SetPositionAndRotation(pUVar24,position_01,UVar148);
			pUVar24 = this._eyeT_5__32;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar62 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar62 = pUVar24;
			func_0x026009b8(ppUVar62,pUVar24);
			auStack_298._0_8_ = 0x0;
			auStack_298._8_4_ = 0.0;
			auStack_298._12_4_ = 0.0;
			value_08.y = fVar75;
			value_08.x = position_01.x;
			value_08.z = fVar127;
			System_Nullable<Vector3>.ctor(auStack_298,value_08, Method_System_Nullable<Vector3>__ctor__);
			pWVar6 = Wardraft_Weapons_SightEye_TypeInfo;
			SStack_270.value.y = (float)auStack_298._8_4_;
			SStack_270.value.z = (float)auStack_298._12_4_;
			SStack_270.hasValue = (bool)auStack_298[0];
			SStack_270._1_3_ = auStack_298._1_3_;
			SStack_270.value.x = (float)auStack_298._4_4_;
			pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar45.TestRight).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestRight).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestRight).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestRight).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestRight).value.x = (float)auStack_298._4_4_;
			pWVar45 = pWVar6.static_fields;
			(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar67 = 5;
			break;
		case 6:
			this.__1__state = -1;
			if (__this_03 == null) goto code_r0x02b2dcbc;
			pSVar14 = Wardraft_Dev_SightFixSelfTest.BrightnessCheck(__this_03,this._tag_5__2,this._scope_5__10,this._lensPos_5__34, (this.__8__1).axis,this._up_5__24,this._right_5__23, this._eyeT_5__32);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar67 = 7;
			break;
		case 7:
			this.__1__state = -1;
			if (__this_03 == null) goto code_r0x02b2dcbc;
			pSVar14 = Wardraft_Dev_SightFixSelfTest.ScopeEyeCheck(__this_03,this._tag_5__2,this._scope_5__10,this._lensPos_5__34, (this.__8__1).axis,this._up_5__24,this._right_5__23, this._eyeT_5__32);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar67 = 8;
			break;
		case 8:
			this.__1__state = -1;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
			}
			Wardraft_Weapons_ScopeView.InstantWeightForTests = false;
			if (this._eyeT_5__32 == null) goto code_r0x02b2dcbc;
			uVar107 = pUVar1.x;
			uVar111 = pUVar1.y;
			uVar115 = (this._lensPos_5__34).x;
			uVar120 = (this._lensPos_5__34).y;
			UVar145.z = (this._lensPos_5__34).z + (this._up_5__24).z * 0.5;
			UVar145.x = (float)uVar115 + (float)uVar107 * 0.5;
			UVar145.y = (float)uVar120 + (float)uVar111 * 0.5;
			UnityEngine_Transform.set_position(this._eyeT_5__32,UVar145);
			Wardraft_Weapons_ScopeView.TestEye = this._eyeT_5__32;
			func_0x026009b8();
			if (this._eyeT_5__32 == null) goto code_r0x02b2dcbc;
			UVar147 = UnityEngine_Transform.get_position(this._eyeT_5__32);
			auStack_298._0_8_ = 0x0;
			auStack_298._8_4_ = 0.0;
			auStack_298._12_4_ = 0.0;
			System_Nullable<Vector3>.ctor(auStack_298,UVar147, Method_System_Nullable<Vector3>__ctor__);
			pWVar6 = Wardraft_Weapons_SightEye_TypeInfo;
			SStack_270.value.y = (float)auStack_298._8_4_;
			SStack_270.value.z = (float)auStack_298._12_4_;
			SStack_270.hasValue = (bool)auStack_298[0];
			SStack_270._1_3_ = auStack_298._1_3_;
			SStack_270.value.x = (float)auStack_298._4_4_;
			pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar45.TestRight).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestRight).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestRight).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestRight).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestRight).value.x = (float)auStack_298._4_4_;
			pWVar45 = pWVar6.static_fields;
			(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
			this.__7__wrap38 = 0;
		code_r0x02b2915c:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar67 = 9;
			break;
		case 9:
			this.__1__state = -1;
			iVar67 = this.__7__wrap38 + 1;
			this.__7__wrap38 = iVar67;
			if (iVar67 < 0x1e) goto code_r0x02b2915c;
			if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
			pUVar2 = &this._o0_5__35;
			Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,pUVar2,&UStack_e0);
			pUVar1 = &(this.__8__1).axis;
			fVar75 = pUVar1.x;
			fVar95 = (this.__8__1).axis.y;
			fVar127 = (this.__8__1).axis.z;
			pUVar24 = this._eyeT_5__32;
			fVar133 = (this._lensPos_5__34).x;
			fVar138 = (this._lensPos_5__34).y;
			fVar140 = (this._lensPos_5__34).z;
			UVar148 = UnityEngine_Quaternion.LookRotation(*pUVar1,this._up_5__24);
			if (pUVar24 == null) goto code_r0x02b2dcbc;
			UVar147.z = fVar140 - fVar127 * 0.07;
			UVar147.y = fVar138 - fVar95 * 0.07;
			UVar147.x = fVar133 - fVar75 * 0.07;
			UnityEngine_Transform.SetPositionAndRotation(pUVar24,UVar147,UVar148);
			if (this._eyeT_5__32 == null) goto code_r0x02b2dcbc;
			UVar147 = UnityEngine_Transform.get_position(this._eyeT_5__32);
			auStack_298._0_8_ = 0x0;
			auStack_298._8_4_ = 0.0;
			auStack_298._12_4_ = 0.0;
			System_Nullable<Vector3>.ctor(auStack_298,UVar147, Method_System_Nullable<Vector3>__ctor__);
			pWVar6 = Wardraft_Weapons_SightEye_TypeInfo;
			SStack_270.value.y = (float)auStack_298._8_4_;
			SStack_270.value.z = (float)auStack_298._12_4_;
			SStack_270.hasValue = (bool)auStack_298[0];
			SStack_270._1_3_ = auStack_298._1_3_;
			SStack_270.value.x = (float)auStack_298._4_4_;
			pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar45.TestRight).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestRight).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestRight).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestRight).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestRight).value.x = (float)auStack_298._4_4_;
			pWVar45 = pWVar6.static_fields;
			(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
			fVar75 = pUVar2.x;
			fVar95 = pUVar2.y;
			(this._prev_5__36).z = (this._o0_5__35).z;
			(this._prev_5__36).x = fVar75;
			(this._prev_5__36).y = fVar95;
			this._maxStep_5__37 = 0.0;
			this._f_5__33 = -1;
			this.__7__wrap38 = 0;
		code_r0x02b29068:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar67 = 10;
			break;
		case 10:
			this.__1__state = -1;
			if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
			Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_110,&UStack_e0);
			fVar133 = UStack_110.z;
			fVar127 = UStack_110.y;
			fVar95 = UStack_110.x;
			fVar75 = this._maxStep_5__37;
			fVar138 = (this._prev_5__36).x;
			uVar137 = (this._prev_5__36).y;
			uVar139 = (this._prev_5__36).z;
			fVar95 = fVar95 - fVar138;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar95 = SQRT((fVar133 - (float)uVar139) * (fVar133 - (float)uVar139) + fVar95 * fVar95 + (fVar127 - (float)uVar137) * (fVar127 - (float)uVar137));
			if (fVar75 <= fVar95) {
				fVar75 = fVar95;
			}
			this._maxStep_5__37 = fVar75;
			(this._prev_5__36).z = UStack_110.z;
			(this._prev_5__36).x = UStack_110.x;
			(this._prev_5__36).y = UStack_110.y;
			if (this._f_5__33 < 0) {
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				if (1.0 <= this._gun_5__6._AimWeight_k__BackingField) {
					this._f_5__33 = this.__7__wrap38;
				}
			}
			iVar67 = this.__7__wrap38 + 1;
			this.__7__wrap38 = iVar67;
			if (iVar67 < 0x3c) goto code_r0x02b29068;
			fVar75 = (this._prev_5__36).x;
			fVar127 = (this._prev_5__36).y;
			fVar95 = (this._prev_5__36).z;
			fVar133 = (this._o0_5__35).x;
			fVar138 = (this._o0_5__35).y;
			fVar140 = (this._o0_5__35).z;
			fVar75 = fVar75 - fVar133;
			fVar127 = fVar127 - fVar138;
			fVar95 = fVar95 - fVar140;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar75 = SQRT(fVar95 * fVar95 + fVar75 * fVar75 + fVar127 * fVar127);
			if (this._f_5__33 < 3) {
				bVar8 = false;
			}
			else if (0.0001 <= fVar75) {
				bVar8 = this._maxStep_5__37 <= fVar75 * 0.5;
			}
			else {
				bVar8 = true;
			}
			pSVar26 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar26 == null) goto code_r0x02b2dcbc;
			pSVar56 = this._tag_5__2;
			if ((pSVar56 != null) && (lVar27 = func_0x02600b70(pSVar56,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
			if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
			pSVar26[0] = pSVar56;
			func_0x026009b8(pSVar26.m_Items,pSVar56);
			auStack_298._0_4_ = this._maxStep_5__37 * 1000.0;
			pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
			if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
			if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
			pSVar26[1] = pIVar17;
			func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
			SStack_270._0_4_ = fVar75 * 1000.0;
			pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_270);
			if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
			if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
			pSVar26[2] = pIVar17;
			func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
			fStack_244 = (float)this._f_5__33;
			pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_244);
			if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
			if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
			pSVar26[3] = pIVar17;
			func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
			pSVar56 = System_String.Format("{0}: scope-in jumps (largest frame step {1:F1} of {2:F1} mm, weight 1 after {3} frames)",pSVar26);
			if (__this_03 == null) goto code_r0x02b2dcbc;
			Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = Wardraft_Weapons_ScopeView_TypeInfo.static_fields;
			ppUVar62 = &pWVar22.TestEye;
			*ppUVar62 = 0x0;
			pWVar22.InstantWeightForTests = true;
			func_0x026009b8(ppUVar62,0);
			(this._prev_5__36).z = 0.0;
			*(undefined8 *)&(this._lensPos_5__34).z = 0;
			(this._lensPos_5__34).x = 0.0;
			(this._lensPos_5__34).y = 0.0;
			(this._prev_5__36).x = 0.0;
			(this._prev_5__36).y = 0.0;
			(this._o0_5__35).y = 0.0;
			(this._o0_5__35).z = 0.0;
			goto code_r0x02b2a154;
		case 0xb:
			this.__1__state = -1;
		code_r0x02b2a154:
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar62 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar62 = 0x0;
			func_0x026009b8(ppUVar62,0);
			uVar72 = (this._rear_5__21).x;
			uVar87 = (this._rear_5__21).y;
			uVar93 = (this._right_5__23).x;
			uVar99 = (this._right_5__23).y;
			uVar116 = pUVar1.x;
			uVar121 = pUVar1.y;
			value_02.x = (float)uVar72 + (float)uVar93 + (float)uVar116 * 0.5;
			value_02.z = (this._rear_5__21).z + (this._right_5__23).z + (this._up_5__24).z * 0.5;
			auStack_298._0_8_ = 0x0;
			auStack_298._8_4_ = 0.0;
			auStack_298._12_4_ = 0.0;
			value_02.y = (float)uVar87 + (float)uVar99 + (float)uVar121 * 0.5;
			System_Nullable<Vector3>.ctor(auStack_298,value_02, Method_System_Nullable<Vector3>__ctor__);
			pWVar6 = Wardraft_Weapons_SightEye_TypeInfo;
			SStack_270.value.y = (float)auStack_298._8_4_;
			SStack_270.value.z = (float)auStack_298._12_4_;
			SStack_270.hasValue = (bool)auStack_298[0];
			SStack_270._1_3_ = auStack_298._1_3_;
			SStack_270.value.x = (float)auStack_298._4_4_;
			pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar45.TestRight).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestRight).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestRight).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestRight).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestRight).value.x = (float)auStack_298._4_4_;
			pWVar45 = pWVar6.static_fields;
			(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
			(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
			(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
			*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
			(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
			fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
			this._maxStep_5__37 = fVar75 + 1.5;
		code_r0x02b2a218:
			fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
			if (this._maxStep_5__37 <= fVar75) {
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_180,&UStack_190);
				if (this._g_5__20 == null) goto code_r0x02b2dcbc;
				UVar147 = UnityEngine_Transform.get_position(this._g_5__20);
				fVar127 = (this._setPos_5__18).x;
				fVar75 = (this._setPos_5__18).y;
				fVar95 = (this._setPos_5__18).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (this._g_5__20 == null) goto code_r0x02b2dcbc;
				UVar145 = UnityEngine_Transform.get_forward(this._g_5__20);
				UVar148 = this._setRot_5__19;
				UVar146 = UnityEngine_Quaternion.op_Multiply(UVar148,UnityEngine_Vector3.forwardVector);
				UStack_150.x = UVar145.x - UVar146.x;
				UStack_150.y = UVar145.y - UVar146.y;
				UStack_150.z = UVar145.z - UVar146.z;
				fVar140 = UStack_150.z;
				fVar138 = UStack_150.y;
				fVar133 = UStack_150.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (this._g_5__20 == null) goto code_r0x02b2dcbc;
				fVar127 = UVar147.x - fVar127;
				fVar75 = UVar147.y - fVar75;
				fVar95 = UVar147.z - fVar95;
				UVar147 = UnityEngine_Transform.get_up(this._g_5__20);
				UVar148 = this._setRot_5__19;
				UVar145 = UnityEngine_Quaternion.op_Multiply(UVar148,UnityEngine_Vector3.upVector);
				UStack_150.x = UVar147.x - UVar145.x;
				UStack_150.y = UVar147.y - UVar145.y;
				UStack_150.z = UVar147.z - UVar145.z;
				UVar146.z = UStack_150.z;
				fVar94 = UStack_150.y;
				fVar73 = UStack_150.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar56 = this._tag_5__2;
				fVar75 = SQRT(fVar95 * fVar95 + fVar127 * fVar127 + fVar75 * fVar75) + SQRT(fVar133 * fVar133 + fVar138 * fVar138 + fVar140 * fVar140) + SQRT(fVar73 * fVar73 + fVar94 * fVar94 + UVar146.z * UVar146.z);
				auStack_298._0_4_ = fVar75;
				pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
				pSVar56 = System_String.Format("{0}: the test gun moved during the test ({1:E2})",pSVar56,pIVar17);
				if (__this_03 == null) goto code_r0x02b2dcbc;
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,fVar75 < 1e-05,pSVar56);
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				Wardraft_Weapons_Gun.SightLine(this._gun_5__6,&UStack_1a0,&UStack_1b0,abStack_1b4,&pUStack_1c0);
				if (this._g_5__20 == null) goto code_r0x02b2dcbc;
				UVar147 = UnityEngine_Transform.TransformDirection(this._g_5__20,UStack_1b0.x,UStack_1b0.y,UStack_1b0.z);
				fVar127 = UVar147.z;
				fVar95 = UVar147.y;
				fVar75 = UVar147.x;
				UStack_150._0_8_ = UVar147._0_8_;
				UStack_150.z = fVar127;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar133 = SQRT(fVar127 * fVar127 + fVar75 * fVar75 + fVar95 * fVar95);
				if (fVar133 <= 1e-05) {
					pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar75 = (pUVar35.zeroVector).x;
					fVar95 = (pUVar35.zeroVector).y;
					fVar127 = (pUVar35.zeroVector).z;
				}
				else {
					fVar75 = fVar75 / fVar133;
					fVar95 = fVar95 / fVar133;
					fVar127 = fVar127 / fVar133;
				}
				UStack_150.x = fVar75 - (this.__8__1).axis.x;
				UStack_150.y = fVar95 - (this.__8__1).axis.y;
				UStack_150.z = fVar127 - (this.__8__1).axis.z;
				fVar127 = UStack_150.z;
				fVar95 = UStack_150.y;
				fVar75 = UStack_150.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar75 = SQRT(fVar75 * fVar75 + fVar95 * fVar95 + fVar127 * fVar127);
				if (1e-05 < fVar75) {
					pSVar58 = __this_03.report;
					pSVar26 = func_0x02600adc(object___TypeInfo,4);
					if (pSVar26 == null) goto code_r0x02b2dcbc;
					pSVar56 = this._tag_5__2;
					if ((pSVar56 != null) && (lVar27 = func_0x02600b70(pSVar56,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
					pSVar26[0] = pSVar56;
					func_0x026009b8(pSVar26.m_Items,pSVar56);
					auStack_298._0_4_ = fVar75 * 57.29578;
					pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
					pSVar26[1] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
					pIVar17 = func_0x029028d4(&this._dl_5__15,"F5",0,0);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
					pSVar26[2] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
					pIVar17 = func_0x029028d4(&UStack_1b0,"F5",0,0);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
					pSVar26[3] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
					pSVar56 = System_String.Format("        {0}: sight axis changed during the test by {1:F4} deg (local {2} -> {3})",pSVar26);
					if (pSVar58 == null) goto code_r0x02b2dcbc;
					System_Text_StringBuilder.AppendLine(pSVar58,pSVar56);
				}
				fVar75 = UStack_180.z;
				pWVar23 = this._gun_5__6;
				if (pWVar23 == null) goto code_r0x02b2dcbc;
				if (pWVar23._AimWeight_k__BackingField == 0.0) {
					fVar95 = UStack_180.x;
					fVar127 = UStack_180.y;
					UVar147 = Wardraft_Weapons_Gun.get_BoreTip(pWVar23);
					fVar95 = fVar95 - UVar147.x;
					fVar127 = fVar127 - UVar147.y;
					fVar75 = fVar75 - UVar147.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (0.0001 <= SQRT(fVar75 * fVar75 + fVar95 * fVar95 + fVar127 * fVar127)) goto code_r0x02b2a8dc;
					uVar108 = (this.__8__1).axis.y;
					uVar112 = (this.__8__1).axis.z;
					bVar8 = 1.0 - (UStack_190.z * (float)uVar112 + UStack_190.x * (this.__8__1).axis.x + UStack_190.y * (float)uVar108) < 1e-06;
				}
				else {
		code_r0x02b2a8dc:
					bVar8 = false;
				}
				pSVar26 = func_0x02600adc(object___TypeInfo,4);
				if (pSVar26 == null) goto code_r0x02b2dcbc;
				pSVar56 = this._tag_5__2;
				if ((pSVar56 != null) && (lVar27 = func_0x02600b70(pSVar56,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
				if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
				pSVar26[0] = pSVar56;
				func_0x026009b8(pSVar26.m_Items,pSVar56);
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				auStack_298._0_4_ = this._gun_5__6._AimWeight_k__BackingField;
				pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
				if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
				if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
				pSVar26[1] = pIVar17;
				func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
				fVar75 = UStack_180.z;
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				fVar95 = UStack_180.x;
				fVar127 = UStack_180.y;
				UVar147 = Wardraft_Weapons_Gun.get_BoreTip(this._gun_5__6);
				fVar95 = fVar95 - UVar147.x;
				fVar127 = fVar127 - UVar147.y;
				fVar75 = fVar75 - UVar147.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_270._0_4_ = SQRT(fVar75 * fVar75 + fVar95 * fVar95 + fVar127 * fVar127) * 1000.0;
				pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_270);
				if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
				if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
				pSVar26[2] = pIVar17;
				func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
				fVar127 = UStack_190.z;
				fVar95 = UStack_190.y;
				fVar75 = UStack_190.x;
				fVar133 = (this.__8__1).axis.x;
				fVar138 = (this.__8__1).axis.y;
				fVar140 = (this.__8__1).axis.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar73 = SQRT((fVar127 * fVar127 + fVar75 * fVar75 + fVar95 * fVar95) * (fVar140 * fVar140 + fVar133 * fVar133 + fVar138 * fVar138));
				fVar94 = 0.0;
				if (1e-15 <= fVar73) {
					fVar73 = (fVar127 * fVar140 + fVar75 * fVar133 + fVar95 * fVar138) / fVar73;
					if (fVar73 < -1.0) {
						fVar73 = -1.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar83 = (double)FUN_05699c10((double)fVar73);
					fVar94 = (float)dVar83 * 57.29578;
				}
				fStack_244 = fVar94;
				pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_244);
				if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
				if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
				pSVar26[3] = pIVar17;
				func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
				pSVar56 = System_String.Format("{0}: hip shot not straight from the barrel (weight {1:F2}, start {2:F2} mm from the bore tip, {3:F3} deg)",pSVar26);
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
				fVar75 = this._worstImpact_5__25;
				pSVar56 = this._tag_5__2;
				fStack_248 = fVar75 * 1000.0;
				pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_248);
				pSVar56 = System_String.Format("{0}: bullet {1:F2} mm from the point under the reticle",pSVar56,pIVar17);
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,fVar75 <= 0.001,pSVar56);
				if (this._want_5__13 == 3) {
					pUVar55 = this._optic_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
					if (bVar8) {
						pUVar24 = this._lens_5__12;
					}
					else {
						if (this._g_5__20 == null) goto code_r0x02b2dcbc;
						pUVar24 = UnityEngine_Transform.Find(this._g_5__20,"ScopeLens");
					}
					if (pUVar24 == null) goto code_r0x02b2dcbc;
					UVar147 = UnityEngine_Transform.get_position(pUVar24);
					fVar75 = UVar147.z;
					in_s1 = UVar147.y;
					fVar95 = UVar147.x;
					fVar140 = 0.07;
					fVar127 = (this.__8__1).axis.x;
					fVar133 = (this.__8__1).axis.y;
					fVar138 = (this.__8__1).axis.z;
				}
				else {
					pSVar36 = this._dists_5__22;
					if (pSVar36 == null) goto code_r0x02b2dcbc;
					if ((int)pSVar36.Length == 0) goto code_r0x02b2e01c;
					fVar95 = (this._rear_5__21).x;
					in_s1 = (this._rear_5__21).y;
					fVar140 = pSVar36[0];
					fVar127 = (this.__8__1).axis.x;
					fVar133 = (this.__8__1).axis.y;
					fVar138 = (this.__8__1).axis.z;
					fVar75 = (this._rear_5__21).z;
				}
				pUVar24 = this._eyeT_5__32;
				forward.y = fVar133;
				forward.x = fVar127;
				forward.z = fVar138;
				UVar148 = UnityEngine_Quaternion.LookRotation(forward,this._up_5__24);
				if (pUVar24 == null) goto code_r0x02b2dcbc;
				fVar75 = fVar75 - fVar138 * fVar140;
				in_s1 = in_s1 - fVar133 * fVar140;
				fVar95 = fVar95 - fVar127 * fVar140;
				position.y = in_s1;
				position.x = fVar95;
				position.z = fVar75;
				UnityEngine_Transform.SetPositionAndRotation(pUVar24,position,UVar148);
				auStack_298._0_8_ = 0x0;
				auStack_298._8_4_ = 0.0;
				auStack_298._12_4_ = 0.0;
				value_03.y = in_s1;
				value_03.x = fVar95;
				value_03.z = fVar75;
				System_Nullable<Vector3>.ctor(auStack_298,value_03, Method_System_Nullable<Vector3>__ctor__);
				pWVar6 = Wardraft_Weapons_SightEye_TypeInfo;
				SStack_270.value.y = (float)auStack_298._8_4_;
				SStack_270.value.z = (float)auStack_298._12_4_;
				SStack_270.hasValue = (bool)auStack_298[0];
				SStack_270._1_3_ = auStack_298._1_3_;
				SStack_270.value.x = (float)auStack_298._4_4_;
				pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
				(pWVar45.TestRight).value.y = (float)auStack_298._8_4_;
				(pWVar45.TestRight).value.z = (float)auStack_298._12_4_;
				(pWVar45.TestRight).hasValue = (bool)auStack_298[0];
				*(undefined3 *)&(pWVar45.TestRight).field_0x1 = auStack_298._1_3_;
				(pWVar45.TestRight).value.x = (float)auStack_298._4_4_;
				pWVar45 = pWVar6.static_fields;
				(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
				(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
				(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
				*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
				(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
				if (this._want_5__13 == 3) {
					pUVar24 = this._eyeT_5__32;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar62 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar62 = pUVar24;
					func_0x026009b8(ppUVar62,pUVar24);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar67 = 0xd;
					break;
				}
		code_r0x02b2adcc:
				if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SightFixSelfTest.<TestOne>g__OnlyWall_26_0(2,&this.__8__1,0);
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_1d0,&UStack_1e0);
				o.z = UStack_1d0.z;
				o.x = UStack_1d0.x;
				o.y = UStack_1d0.y;
				d.z = UStack_1e0.z;
				d.x = UStack_1e0.x;
				d.y = UStack_1e0.y;
				uVar74 = Wardraft_Dev_SightFixSelfTest.<TestOne>g__WallP_26_1(2,&this.__8__1,0);
				p.y = in_s1;
				p.x = (float)uVar74;
				p.z = fVar75;
				UVar147 = Wardraft_Dev_SightFixSelfTest.Plane(o,d,p,(this.__8__1).axis);
				in_d2 = (ulong)(uint)UVar147.z;
				(this._prev_5__36).x = UVar147.x;
				(this._prev_5__36).y = UVar147.y;
				(this._prev_5__36).z = UVar147.z;
				if ((__this_03 == null) || (__this_03.hits == null)) goto code_r0x02b2dcbc;
				FUN_0434ca28(__this_03.hits, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_Clear__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar26 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(__this_01,pSVar26, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				sequence = (ushort)this.seed;
				Wardraft_Weapons_Gun.FireTestAimShot(this._gun_5__6,sequence * 0x1f + 7,sequence);
				pSVar25 =  func_0x02600c80(System_Collections_Generic_List<Bullet>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar25, Method_System_Collections_Generic_List<Bullet>__ctor__);
				this._mine_5__45 = pSVar25;
				func_0x026009b8(&this._mine_5__45,pSVar25);
				pSVar26 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				if (pSVar26 == null) goto code_r0x02b2dcbc;
				if (0 < (int)pSVar26.Length) {
					uVar65 = 0;
					uVar39 = pSVar26.Length & 0xffffffff;
					do {
						if (uVar39 <= uVar65) goto code_r0x02b2e01c;
						if (__this_01 == null) goto code_r0x02b2dcbc;
						item = pSVar26[uVar65];
						bVar8 = System_Collections_Generic_HashSet<object>.Contains(__this_01,item,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
						pMVar7 = Method_System_Collections_Generic_List<Bullet>_Add__;
						if (!bVar8) {
							pSVar25 = this._mine_5__45;
							if (pSVar25 == null) goto code_r0x02b2dcbc;
							pWVar37 = pSVar25._items;
							pSVar25._version = pSVar25._version + 1;
							if (pWVar37 == null) goto code_r0x02b2dcbc;
							uVar47 = pSVar25._size;
							if (uVar47 < (uint)pWVar37.Length) {
								pSVar25._size = uVar47 + 1;
								pWVar37[(int)uVar47] = item;
								func_0x026009b8(pWVar37.m_Items + (int)uVar47,item);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar25,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar47 = (uint)pSVar26.Length;
						uVar39 = (ulong)uVar47;
						uVar65 = uVar65 + 1;
					} while ((long)uVar65 < (long)(int)uVar47);
				}
				fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
				this._maxStep_5__37 = fVar75 + 3.0;
		code_r0x02b2b02c:
				fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
				fVar127 = (float)in_d2;
				fVar95 = this._maxStep_5__37;
				uVar65 = (ulong)(uint)fVar95;
				if (fVar75 < fVar95) {
					if (this._mine_5__45 == null) goto code_r0x02b2dcbc;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_298, this._mine_5__45,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					SStack_200._current = CONCAT44(fStack_284,auStack_298._16_4_);
					SStack_200._index = auStack_298._8_4_;
					SStack_200._version = auStack_298._12_4_;
					SStack_200._list = auStack_298._0_8_;
					uVar47 = 1;
					while( true ) {
						bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_200,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__);
						fVar127 = (float)in_d2;
						fVar95 = (float)uVar65;
						if (!bVar8) break;
						uVar11 = FUN_0434ca94(__this_03.hits,SStack_200._current, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_ContainsKey__);
						uVar47 = uVar11 & uVar47;
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_200,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
					if (uVar47 == 0) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar67 = 0xf;
						break;
					}
				}
				if ((this._gun_5__6 == null) || (pWVar38 = this._gun_5__6.data, pWVar38 == null)) goto code_r0x02b2dcbc;
				if (pWVar38.pelletsPerShot < 2) {
					pSVar25 = this._mine_5__45;
					if (pSVar25 == null) goto code_r0x02b2dcbc;
					if (pSVar25._size < 1) {
		code_r0x02b2b268:
						pSVar56 = System_String.Concat(this._tag_5__2,": real bullet ","did not hit", " at 25 m");
						if (__this_03 == null) goto code_r0x02b2dcbc;
						bVar8 = false;
					}
					else {
						if (__this_03 == null) goto code_r0x02b2dcbc;
						pSVar57 = __this_03.hits;
						pIVar17 = System_Collections_Generic_List<object>.get_Item(pSVar25,0,  Method_System_Collections_Generic_List<Bullet>_get_Item__);
						if (pSVar57 == null) goto code_r0x02b2dcbc;
						bVar8 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue(pSVar57, pIVar17,&UStack_210,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
						if (!bVar8) goto code_r0x02b2b268;
						if (this._mine_5__45 == null) goto code_r0x02b2dcbc;
						pSVar57 = __this_03.hits;
						pIVar17 = System_Collections_Generic_List<object>.get_Item(this._mine_5__45,0,  Method_System_Collections_Generic_List<Bullet>_get_Item__);
						if (pSVar57 == null) goto code_r0x02b2dcbc;
						fVar75 = (float)FUN_0434c7f0(pSVar57,pIVar17, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_get_Item__);
						fVar133 = (this._prev_5__36).x;
						fVar138 = (this._prev_5__36).y;
						fVar140 = (this._prev_5__36).z;
						fVar75 = fVar75 - fVar133;
						fVar95 = fVar95 - fVar138;
						fVar127 = fVar127 - fVar140;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar56 = ": real bullet ";
						pSVar28 = this._tag_5__2;
						fVar75 = SQRT(fVar127 * fVar127 + fVar75 * fVar75 + fVar95 * fVar95);
						fStack_214 = fVar75 * 1000.0;
						bVar8 = fVar75 < 0.02;
						pSVar69 = System_Single.ToString(fVar75,&fStack_214, "F1");
						pSVar69 = System_String.Concat(pSVar69," mm off");
						pSVar56 = System_String.Concat(pSVar28,pSVar56,pSVar69," at 25 m");
					}
					Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
				}
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppUVar62 = &Wardraft_Weapons_ScopeView.TestEye;
				*ppUVar62 = 0x0;
				func_0x026009b8(ppUVar62,0);
				(this._prev_5__36).z = 0.0;
				(this._prev_5__36).x = 0.0;
				(this._prev_5__36).y = 0.0;
				this._mine_5__45 = 0x0;
				func_0x026009b8(&this._mine_5__45,0);
				pUVar55 = this._optic_5__9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
				if (bVar8) {
					pWVar50 = this._att_5__7;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pWVar50 == null) goto code_r0x02b2dcbc;
					Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar50,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar67 = 0x10;
				}
				else {
					if (__this_03 == null) goto code_r0x02b2dcbc;
		code_r0x02b2b380:
					pSVar58 = __this_03.report;
					pSVar26 = func_0x02600adc(object___TypeInfo,5);
					pSVar56 = "  {0}  {1}: {2} eyes ({3} fully aiming), impact {4:F3} mm";
					ppSVar5 = &"PASS";
					if (__this_03.failures != this._failsBefore_5__3) {
						ppSVar5 = &"FAIL";
					}
					if (pSVar26 == null) goto code_r0x02b2dcbc;
					pSVar69 = *ppSVar5;
					if ((pSVar69 != null) && (lVar27 = func_0x02600b70(pSVar69,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) {
		code_r0x02b2db34:
						uVar32 = func_0x02600cac();
						FUN_02600b5c(uVar32,0);
					}
					if ((int)pSVar26.Length == 0) {
		code_r0x02b2e01c:
						ThrowIndexOutOfRangeException();
					}
					pSVar26[0] = pSVar69;
					func_0x026009b8(pSVar26.m_Items,pSVar69);
					pSVar69 = this._tag_5__2;
					if ((pSVar69 != null) && (lVar27 = func_0x02600b70(pSVar69,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
					pSVar26[1] = pSVar69;
					func_0x026009b8(pSVar26.m_Items + 1,pSVar69);
					auStack_298._0_4_ = this._eyes_5__28;
					pIVar17 = func_0x02600b74(int_TypeInfo,auStack_298);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
					pSVar26[2] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
					SStack_270._0_4_ = this._fullEyes_5__27;
					pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_270);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
					pSVar26[3] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
					fStack_244 = this._worstImpact_5__25 * 1000.0;
					pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_244);
					if ((pIVar17 != null) && (lVar27 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02b2db34;
					if ((uint)pSVar26.Length < 5) goto code_r0x02b2e01c;
					pSVar26[4] = pIVar17;
					func_0x026009b8(pSVar26.m_Items + 4,pIVar17);
					pSVar69 = System_String.Format(pSVar56,pSVar26);
					bVar9 = this._want_5__13;
					pSVar56 = "";
					if (bVar9 == 1) {
						auStack_298._0_4_ = this._worstFix_5__26 * 1000.0;
						pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
						pSVar56 = System_String.Format(", reticle drift {0:F4} mm, {1}",pIVar17,__this_03.lastVis);
						bVar9 = this._want_5__13;
					}
					pSVar28 = "";
					if (bVar9 == 3) {
						auStack_298._0_4_ = this._camDrift_5__31;
						pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
						pSVar28 = System_String.Format(", picture drift {0:F4}",pIVar17);
					}
					pUVar55 = this._optic_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
					str3 = "";
					if (bVar8) {
						auStack_298._0_4_ = this._folded_5__17;
						pIVar17 = func_0x02600b74(int_TypeInfo,auStack_298);
						str3 = System_String.Format(", irons folded {0}",pIVar17);
					}
					pSVar56 = System_String.Concat(pSVar69,pSVar56,pSVar28,str3);
					if (pSVar58 == null) goto code_r0x02b2dcbc;
					System_Text_StringBuilder.AppendLine(pSVar58,pSVar56);
					pUVar59 = (this.__8__1).walls;
					if (pUVar59 == null) goto code_r0x02b2dcbc;
					if (0 < (int)pUVar59.Length) {
						uVar65 = 0;
						uVar39 = pUVar59.Length & 0xffffffff;
						do {
							if (uVar39 <= uVar65) goto code_r0x02b2e01c;
							pUVar55 = pUVar59[uVar65];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar55);
							uVar47 = (uint)pUVar59.Length;
							uVar39 = (ulong)uVar47;
							uVar65 = uVar65 + 1;
						} while ((long)uVar65 < (long)(int)uVar47);
					}
					if (this._eyeT_5__32 == null) goto code_r0x02b2dcbc;
					pUVar55 =  UnityEngine_Component.get_gameObject(this._eyeT_5__32);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar55);
					UnityEngine_Object.Destroy(this._holder_5__4);
					pWVar6 = Wardraft_Weapons_SightEye_TypeInfo;
					pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
					(pWVar45.TestRight).hasValue = false;
					*(undefined3 *)&(pWVar45.TestRight).field_0x1 = 0;
					(pWVar45.TestRight).value.x = 0.0;
					(pWVar45.TestRight).value.y = 0.0;
					(pWVar45.TestRight).value.z = 0.0;
					pWVar45 = pWVar6.static_fields;
					(pWVar45.TestLeft).hasValue = false;
					*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = 0;
					(pWVar45.TestLeft).value.x = 0.0;
					(pWVar45.TestLeft).value.y = 0.0;
					(pWVar45.TestLeft).value.z = 0.0;
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar67 = 0x11;
				}
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar67 = 0xc;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			goto code_r0x02b2a218;
		case 0xd:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar67 = 0xe;
			break;
		case 0xe:
			this.__1__state = -1;
			goto code_r0x02b2adcc;
		case 0xf:
			this.__1__state = -1;
			goto code_r0x02b2b02c;
		case 0x10:
			this.__1__state = -1;
			if (this._origMeshes_5__8 == null) goto code_r0x02b2dcbc;
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(auStack_298, this._origMeshes_5__8,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_GetEnumerator__);
			SStack_240._current.key = CONCAT44(fStack_284,auStack_298._16_4_);
			iVar67 = 0;
			SStack_240._version = auStack_298._8_4_;
			SStack_240._index = auStack_298._12_4_;
			SStack_240._dictionary = auStack_298._0_8_;
			SStack_240._current.value = pUStack_280;
			SStack_240._getEnumeratorRetType = iStack_278;
			SStack_240._36_4_ = uStack_274;
			do {
				while( true ) {
					bVar8 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_240,  Method_System_Collections_Generic_Dictionary_Enumerator<MeshFilter,_Mesh>_MoveNext__);
					pUVar55 = SStack_240._current.value;
					pIVar17 = SStack_240._current.key;
					if (!bVar8) {
						System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_240,  Method_System_Collections_Generic_Dictionary_Enumerator<MeshFilter,_Mesh>_Dispose__);
						goto code_r0x02b29220;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pIVar17,null);
					iVar34 = 0;
					if (!bVar8) {
						iVar34 = 0xac;
					}
					if (iVar34 != 0) break;
					pUVar13 =  UnityEngine_MeshFilter.get_sharedMesh(pIVar17);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar13,pUVar55);
					iVar34 = 0;
					if (!bVar8) {
						iVar34 = 0xac;
					}
					if (iVar34 != 0xac) {
						if (iVar34 != 0) goto code_r0x02b29208;
						iVar67 = iVar67 + 1;
					}
				}
			} while (iVar34 == 0xac);
		code_r0x02b29208:
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_240,  Method_System_Collections_Generic_Dictionary_Enumerator<MeshFilter,_Mesh>_Dispose__);
			if (iVar34 != 0) goto LAB_02b2dcc8;
		code_r0x02b29220:
			pSVar56 = this._tag_5__2;
			auStack_298._0_4_ = iVar67;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_298);
			pSVar56 = System_String.Format("{0}: {1} gun meshes not back to the originals after removing the optic",pSVar56,pIVar17);
			if (__this_03 == null) goto code_r0x02b2dcbc;
			Wardraft_Dev_SightFixSelfTest.Check(__this_03,iVar67 == 0,pSVar56);
			if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
			bVar8 = Wardraft_Weapons_Gun.SightLine(this._gun_5__6,&UStack_150,&UStack_e0,abStack_218,&pUStack_1c0);
			bVar9 = abStack_218[0];
			if (bVar8) {
				if (this._go_5__5 == null) goto code_r0x02b2dcbc;
				pUVar55 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__5,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar55,null);
				bVar33 = 3;
				if (!bVar8) {
					bVar33 = 0;
				}
				bVar8 = bVar33 == bVar9;
			}
			else {
				bVar8 = false;
			}
			pSVar56 = System_String.Concat(this._tag_5__2,": after removing the optic the irons are not the active sight");
			Wardraft_Dev_SightFixSelfTest.Check(__this_03,bVar8,pSVar56);
			goto code_r0x02b2b380;
		case 0x11:
			pUVar55 = 0x0;
			this.__1__state = -1;
			goto LAB_02b2dcc8;
		}
		code_r0x02b2dcc0:
		this.__1__state = iVar67;
		pUVar55 = 0x1;
		LAB_02b2dcc8:
		return (bool)((byte)pUVar55 & 1);
		while( true ) {
			if (pSVar36 == null) goto code_r0x02b2dcbc;
			if (0 < (int)pSVar36.Length) {
				uVar39 = 0;
				uVar41 = pSVar36.Length & 0xffffffff;
				fVar75 = pSVar46[uVar65];
				do {
					if (uVar41 <= uVar39) goto code_r0x02b2e01c;
					fVar95 = pSVar36[uVar39];
					uVar47 = 0;
					uVar11 = 8;
					if (fVar95 == 0.0) {
						uVar11 = 1;
					}
					if (uVar11 < 2) {
						uVar11 = 1;
					}
					do {
						uVar41._0_4_ = (this._right_5__23).x;
						uVar41._4_4_ = (this._right_5__23).y;
						fVar138 = (this._right_5__23).z;
						func_0x05699b70((float)(int)uVar47 * 3.1415927 * 0.25,&fStack_29c,&fStack_2a0);
						uVar102 = pUVar1.x;
						uVar106 = pUVar1.y;
						uVar125 = (this.__8__1).axis.x;
						uVar126 = (this.__8__1).axis.y;
						uVar117 = (this._rear_5__21).x;
						uVar122 = (this._rear_5__21).y;
						auStack_298._0_8_ = 0x0;
						auStack_298._8_4_ = 0.0;
						auStack_298._12_4_ = 0.0;
						bVar8 = fStack_2a0 < 0.0;
						value_05.x = fVar95 * ((float)(undefined4)uVar41 * fStack_2a0 + (float)uVar102 * fStack_29c) + ((float)uVar117 - fVar75 * (float)uVar125);
						fVar133 = fVar95 * ((float)uVar41._4_4_ * fStack_2a0 + (float)uVar106 * fStack_29c) + ((float)uVar122 - fVar75 * (float)uVar126);
						uVar41 = uVar41 ^ (uVar41 ^ CONCAT44(-(float)uVar41._4_4_,-(float)(undefined4)uVar41)) & CONCAT44((int)((uint)bVar8 << 0x1f) >> 0x1f, (int)((uint)bVar8 << 0x1f) >> 0x1f);
						fVar127 = -fVar138;
						if (!bVar8) {
							fVar127 = fVar138;
						}
						fVar140 = fVar95 * (fStack_2a0 * fVar138 + fStack_29c * (this._up_5__24).z) + ((this._rear_5__21).z - fVar75 * (this.__8__1).axis.z);
						fVar138 = fVar133 + (float)(uVar41 >> 0x20) * 0.064;
						value_06.y = fVar138;
						value_06.x = value_05.x + (float)uVar41 * 0.064;
						fVar127 = fVar140 + fVar127 * 0.064;
						value_05.y = fVar133;
						value_05.z = fVar140;
						System_Nullable<Vector3>.ctor(auStack_298,value_05, Method_System_Nullable<Vector3>__ctor__);
						pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
						(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
						(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
						(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
						*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
						(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
						SStack_270._0_8_ = 0x0;
						SStack_270.value.y = 0.0;
						SStack_270.value.z = 0.0;
						uVar41 = (ulong)(uint)fVar138;
						value_06.z = fVar127;
						uVar104 = (ulong)(uint)fVar127;
						System_Nullable<Vector3>.ctor(&SStack_270,value_06, Method_System_Nullable<Vector3>__ctor__);
						pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
						(pWVar45.TestRight).value.y = SStack_270.value.y;
						(pWVar45.TestRight).value.z = SStack_270.value.z;
						(pWVar45.TestRight).hasValue = SStack_270.hasValue;
						*(undefined3 *)&(pWVar45.TestRight).field_0x1 = SStack_270._1_3_;
						(pWVar45.TestRight).value.x = SStack_270.value.x;
						if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
						Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_120,&UStack_130);
						if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
						fVar127 = this._gun_5__6._AimWeight_k__BackingField;
						this._eyes_5__28 = this._eyes_5__28 + 1;
						if (this._want_5__13 == 1) {
							uVar76 = (this.__8__1).aimPoint.x;
							uVar88 = (this.__8__1).aimPoint.y;
							fVar138 = (this.__8__1).aimPoint.z - fVar140;
							uVar32._0_4_ = (float)uVar76 - value_05.x;
							uVar32._4_4_ = (float)uVar88 - fVar133;
							UStack_e0._0_8_ = uVar32;
							UStack_e0.z = fVar138;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar73 = SQRT(fVar138 * fVar138 + (float)uVar32 * (float)uVar32 + uVar32._4_4_ * uVar32._4_4_);
							if (fVar73 <= 1e-05) {
								pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
								uStack_2d0._0_4_ = (pUVar35.zeroVector).x;
								uStack_2d0._4_4_ = (pUVar35.zeroVector).y;
								fVar138 = (pUVar35.zeroVector).z;
							}
							else {
								uStack_2d0 = CONCAT44(uVar32._4_4_ / fVar73,(float)uVar32 / fVar73);
								fVar138 = fVar138 / fVar73;
							}
							if (this._lens_5__12 == null) goto code_r0x02b2dcbc;
							UVar147 = UnityEngine_Transform.get_forward(this._lens_5__12);
							if (this._lens_5__12 == null) goto code_r0x02b2dcbc;
							UVar145 = UnityEngine_Transform.get_position(this._lens_5__12);
							if (this._lens_5__12 == null) goto code_r0x02b2dcbc;
							fVar94 = (float)((ulong)uStack_2d0 >> 0x20);
							fVar73 = (UVar147.z * (UVar145.z - fVar140) + UVar147.x * (UVar145.x - value_05.x) + UVar147.y * (UVar145.y - fVar133)) / (fVar138 * UVar147.z + UVar147.x * (float)uStack_2d0 + UVar147.y * fVar94);
							position_00.x = value_05.x + (float)uStack_2d0 * fVar73;
							position_00.z = fVar140 + fVar138 * fVar73;
							position_00.y = fVar133 + fVar94 * fVar73;
							uVar77 = 0;
							uVar74 = 0;
							UVar147 = UnityEngine_Transform.InverseTransformPoint(this._lens_5__12,position_00);
							fVar94 = UVar147.y;
							fVar73 = UVar147.x;
							fVar138 = this._worstFix_5__26;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (this._lens_5__12 == null) goto code_r0x02b2dcbc;
							UVar147 = UnityEngine_Transform.get_lossyScale(this._lens_5__12);
							uVar104 = (ulong)(uint)UVar147.z;
							uVar41 = (ulong)(uint)UVar147.y;
							fVar73 = SQRT(fVar73 * fVar73 + fVar94 * fVar94) * UVar147.x;
							if (fVar138 <= fVar73) {
								fVar138 = fVar73;
							}
							this._worstFix_5__26 = fVar138;
						}
						iVar67 = 0;
						while( true ) {
							fVar138 = (float)uVar104;
							uVar74 = (undefined4)uVar41;
							if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar42 = Wardraft_Dev_SightFixSelfTest.Ranges;
							if (pSVar42 == null) goto code_r0x02b2dcbc;
							if ((int)pSVar42.Length <= iVar67) break;
							o_01.z = UStack_120.z;
							o_01.x = UStack_120.x;
							o_01.y = UStack_120.y;
							d_01.z = UStack_130.z;
							d_01.x = UStack_130.x;
							d_01.y = UStack_130.y;
							if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar77 = Wardraft_Dev_SightFixSelfTest.<TestOne>g__WallP_26_1(iVar67,pWVar3,0);
							p_00.y = (float)uVar74;
							p_00.x = (float)uVar77;
							p_00.z = fVar138;
							UVar147 = Wardraft_Dev_SightFixSelfTest.Plane(o_01,d_01,p_00,(this.__8__1).axis);
							fVar73 = UVar147.z;
							fVar138 = UVar147.y;
							if (0.999 <= fVar127) {
								fVar94 = value_05.x;
								if (this._want_5__13 == 2) {
									if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_SightFixSelfTest.<TestOne>g__OnlyWall_26_0(iVar67,pWVar3,0);
									if (this._zero_5__11 == null) goto code_r0x02b2dcbc;
									Wardraft_Weapons_OpticZero.Predict(this._zero_5__11,-1.0);
									pWVar43 = this._zero_5__11;
									if (pWVar43 == null) goto code_r0x02b2dcbc;
									uVar78 = (pWVar43._TargetWorld_k__BackingField).x;
									uVar89 = (pWVar43._TargetWorld_k__BackingField).y;
									UVar146.z = (pWVar43._TargetWorld_k__BackingField).z - fVar140;
									uVar143._0_4_ = (float)uVar78 - value_05.x;
									uVar143._4_4_ = (float)uVar89 - fVar133;
									UStack_e0._0_8_ = uVar143;
									UStack_e0.z = UVar146.z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar32 = 0x3727c5ac;
									fVar129 = SQRT(UVar146.z * UVar146.z + (float)uVar143 * (float)uVar143 + uVar143._4_4_ * uVar143._4_4_);
									if (fVar129 <= 1e-05) {
										pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
										uStack_2d0._0_4_ = (pUVar35.zeroVector).x;
										uStack_2d0._4_4_ = (pUVar35.zeroVector).y;
										UVar146.z = (pUVar35.zeroVector).z;
									}
									else {
										uStack_2d0 = CONCAT44(uVar143._4_4_ / fVar129,(float)uVar143 / fVar129);
										UVar146.z = UVar146.z / fVar129;
										uVar32 = uStack_2d0;
									}
								}
								else {
									uVar79 = (this.__8__1).aimPoint.x;
									uVar90 = (this.__8__1).aimPoint.y;
									UVar146.z = (this.__8__1).aimPoint.z - fVar140;
									uVar144._0_4_ = (float)uVar79 - value_05.x;
									uVar144._4_4_ = (float)uVar90 - fVar133;
									UStack_e0._0_8_ = uVar144;
									UStack_e0.z = UVar146.z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar129 = SQRT(UVar146.z * UVar146.z + (float)uVar144 * (float)uVar144 + uVar144._4_4_ * uVar144._4_4_);
									if (fVar129 <= 1e-05) {
										pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
										uStack_2d0._0_4_ = (pUVar35.zeroVector).x;
										uStack_2d0._4_4_ = (pUVar35.zeroVector).y;
										UVar146.z = (pUVar35.zeroVector).z;
									}
									else {
										uStack_2d0 = CONCAT44(uVar144._4_4_ / fVar129,(float)uVar144 / fVar129);
										UVar146.z = UVar146.z / fVar129;
									}
									uVar32 = uStack_2d0;
									if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
								}
								uVar77 = (undefined4)uVar32;
								uVar74 = Wardraft_Dev_SightFixSelfTest.<TestOne>g__WallP_26_1(iVar67,pWVar3,0);
								p_01.y = (float)uVar77;
								p_01.x = (float)uVar74;
								p_01.z = fVar94;
								o_03.y = fVar133;
								o_03.x = value_05.x;
								o_03.z = fVar140;
								d_03.z = UVar146.z;
								d_03.x = (float)(undefined4)uStack_2d0;
								d_03.y = (float)uStack_2d0._4_4_;
								UVar145 = Wardraft_Dev_SightFixSelfTest.Plane(o_03,d_03,p_01,(this.__8__1).axis);
								fVar94 = this._worstImpact_5__25;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar146.z = UVar147.x - UVar145.x;
								fVar129 = fVar138 - UVar145.y;
								fVar73 = fVar73 - UVar145.z;
								fVar138 = fVar73 * fVar73;
								UVar146.z = SQRT(fVar138 + UVar146.z * UVar146.z + fVar129 * fVar129);
								if (fVar94 <= UVar146.z) {
									fVar94 = UVar146.z;
								}
								this._worstImpact_5__25 = fVar94;
							}
							uVar104 = (ulong)(uint)fVar73;
							uVar41 = (ulong)(uint)fVar138;
							iVar67 = iVar67 + 1;
						}
						if (0.999 <= fVar127) {
							this._fullEyes_5__27 = this._fullEyes_5__27 + 1;
						}
						uVar47 = uVar47 + 1;
					} while (uVar47 != uVar11);
					uVar47 = (uint)pSVar36.Length;
					uVar41 = (ulong)uVar47;
					uVar39 = uVar39 + 1;
				} while ((long)uVar39 < (long)(int)uVar47);
			}
			uVar47 = (uint)pSVar46.Length;
			uVar39 = (ulong)uVar47;
			uVar65 = uVar65 + 1;
			if ((long)(int)uVar47 <= (long)uVar65) break;
		code_r0x02b2c674:
			if (uVar39 <= uVar65) goto code_r0x02b2e01c;
		}
		code_r0x02b2cdac:
		if (this._want_5__13 == 1) {
			fVar75 = this._worstFix_5__26;
			pSVar56 = this._tag_5__2;
			auStack_298._0_4_ = fVar75 * 1000.0;
			pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
			pSVar56 = System_String.Format("{0}: the reticle centre moved on the glass ({1:F4} mm)",pSVar56,pIVar17);
			Wardraft_Dev_SightFixSelfTest.Check(__this_03,fVar75 < 5e-05,pSVar56);
		}
		iVar67 = this._fullEyes_5__27;
		pSVar56 = this._tag_5__2;
		auStack_298._0_4_ = iVar67;
		pIVar17 = func_0x02600b74(int_TypeInfo,auStack_298);
		pSVar56 = System_String.Format("{0}: only {1} eyes aimed through the sight",pSVar56,pIVar17);
		Wardraft_Dev_SightFixSelfTest.Check(__this_03,2 < iVar67,pSVar56);
		lVar27 = func_0x02600adc(float___TypeInfo,2);
		pSVar46 = this._dists_5__22;
		if (pSVar46 == null) goto code_r0x02b2dcbc;
		uVar47 = (uint)pSVar46.Length;
		if (uVar47 == 0) goto code_r0x02b2e01c;
		if (lVar27 == 0) goto code_r0x02b2dcbc;
		uVar11 = (uint)*(ulong *)(lVar27 + 0x18);
		if (((uVar11 == 0) || (*(float *)(lVar27 + 0x20) = pSVar46[0], uVar47 < 2)) || (uVar11 < 2)) goto code_r0x02b2e01c;
		*(float *)(lVar27 + 0x24) = pSVar46[1];
		if ((int)uVar11 < 1) {
			iStack_380 = 0;
			fVar75 = 0.0;
		}
		else {
			uVar39 = *(ulong *)(lVar27 + 0x18) & 0xffffffff;
			iStack_380 = 0;
			fStack_394 = -0.09;
			uVar65 = 0;
			fVar75 = 0.0;
			do {
				if (uVar39 <= uVar65) goto code_r0x02b2e01c;
				if ((this._gun_5__6 == null) || (pWVar30 = this._gun_5__6.EyePick, pWVar30 == null)) goto code_r0x02b2dcbc;
				fVar95 = *(float *)(lVar27 + uVar65 * 4 + 0x20);
				Wardraft_Weapons_SightEye_EyePick.Reset(pWVar30);
				if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
				Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_e0,&UStack_150);
				SStack_140.value.y = 0.0;
				SStack_140.value.z = 0.0;
				SStack_140.hasValue = false;
				SStack_140._1_3_ = 0;
				SStack_140.value.x = 0.0;
				iVar67 = 0;
				iVar34 = -1;
				pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar133 = 0.0;
				fVar138 = (pUVar35.zeroVector).x;
				fVar140 = (pUVar35.zeroVector).y;
				fVar73 = (pUVar35.zeroVector).z;
				fVar127 = fStack_394;
				do {
					uVar96 = (this.__8__1).axis.x;
					uVar100 = (this.__8__1).axis.y;
					uVar80 = (this._rear_5__21).x;
					uVar91 = (this._rear_5__21).y;
					uVar118 = (this._right_5__23).x;
					uVar123 = (this._right_5__23).y;
					uVar109 = pUVar1.x;
					uVar113 = pUVar1.y;
					value_07.x = ((float)uVar80 - fVar95 * (float)uVar96) + (float)uVar118 * fVar127 + (float)uVar109 * 0.0015;
					fVar94 = ((float)uVar91 - fVar95 * (float)uVar100) + (float)uVar123 * fVar127 + (float)uVar113 * 0.0015;
					UVar146.z = ((this._rear_5__21).z - fVar95 * (this.__8__1).axis.z) + fVar127 * (this._right_5__23).z + (this._up_5__24).z * 0.0015;
					auStack_298._0_8_ = 0x0;
					auStack_298._8_4_ = 0.0;
					auStack_298._12_4_ = 0.0;
					value_07.y = fVar94;
					value_07.z = UVar146.z;
					System_Nullable<Vector3>.ctor(auStack_298,value_07, Method_System_Nullable<Vector3>__ctor__);
					pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
					(pWVar45.TestLeft).value.y = (float)auStack_298._8_4_;
					(pWVar45.TestLeft).value.z = (float)auStack_298._12_4_;
					(pWVar45.TestLeft).hasValue = (bool)auStack_298[0];
					*(undefined3 *)&(pWVar45.TestLeft).field_0x1 = auStack_298._1_3_;
					(pWVar45.TestLeft).value.x = (float)auStack_298._4_4_;
					uVar81 = (this._right_5__23).x;
					uVar92 = (this._right_5__23).y;
					SStack_270._0_8_ = 0x0;
					SStack_270.value.y = 0.0;
					SStack_270.value.z = 0.0;
					UVar146.x = value_07.x + (float)uVar81 * 0.064;
					fVar94 = fVar94 + (float)uVar92 * 0.064;
					UVar146.z = UVar146.z + (this._right_5__23).z * 0.064;
					UVar146.y = fVar94;
					System_Nullable<Vector3>.ctor(&SStack_270,UVar146,Method_System_Nullable<Vector3>__ctor__);
					pWVar45 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
					(pWVar45.TestRight).value.y = SStack_270.value.y;
					(pWVar45.TestRight).value.z = SStack_270.value.z;
					(pWVar45.TestRight).hasValue = SStack_270.hasValue;
					*(undefined3 *)&(pWVar45.TestRight).field_0x1 = SStack_270._1_3_;
					(pWVar45.TestRight).value.x = SStack_270.value.x;
					if (this._gun_5__6 == null) goto code_r0x02b2dcbc;
					Wardraft_Weapons_Gun.GetAimRay(this._gun_5__6,&UStack_160,&UStack_170);
					o_00.z = UStack_160.z;
					o_00.x = UStack_160.x;
					o_00.y = UStack_160.y;
					d_00.y = UStack_170.y;
					d_00.x = UStack_170.x;
					d_00.z = UStack_170.z;
					if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar74 = Wardraft_Dev_SightFixSelfTest.<TestOne>g__WallP_26_1(2,pWVar3,0);
					p_02.y = fVar94;
					p_02.x = (float)uVar74;
					p_02.z = UVar146.z;
					UVar147 = Wardraft_Dev_SightFixSelfTest.Plane(o_00,d_00,p_02,(this.__8__1).axis);
					pWVar23 = this._gun_5__6;
					if (iVar34 < 0) {
						if ((pWVar23 == null) || (pWVar23.EyePick == null)) goto code_r0x02b2dcbc;
						iVar70 = pWVar23.EyePick._Switches_k__BackingField;
						iVar34 = iVar70;
					}
					else {
						iVar70 = iVar67;
						if (pWVar23 == null) goto code_r0x02b2dcbc;
					}
					if (pWVar23.EyePick == null) goto code_r0x02b2dcbc;
					iVar67 = pWVar23.EyePick._Switches_k__BackingField;
					if ((iVar67 == iVar70) && (SStack_140.hasValue != false)) {
						UVar145 = System_Nullable<Vector3>.get_Value(&SStack_140, Method_System_Nullable<Vector3>_get_Value__);
						fVar129 = UStack_170.z;
						UVar146.z = UStack_170.y;
						fVar94 = UStack_170.x;
						fVar103 = UVar145.z;
						fVar97 = UVar145.y;
						fVar131 = UVar145.x;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar82 = SQRT((fVar103 * fVar103 + fVar131 * fVar131 + fVar97 * fVar97) * (fVar129 * fVar129 + fVar94 * fVar94 + UVar146.z * UVar146.z));
						fVar98 = 0.0;
						if (1e-15 <= fVar82) {
							fVar82 = (fVar103 * fVar129 + fVar131 * fVar94 + fVar97 * UVar146.z) / fVar82;
							if (fVar82 < -1.0) {
								fVar82 = -1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar83 = (double)FUN_05699c10((double)fVar82);
							fVar98 = (float)dVar83 * 57.29578;
						}
						if (fVar75 <= fVar98) {
							fVar75 = fVar98;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar138 = fVar138 - UVar147.x;
						fVar140 = fVar140 - UVar147.y;
						fVar73 = fVar73 - UVar147.z;
						fVar138 = SQRT(fVar73 * fVar73 + fVar138 * fVar138 + fVar140 * fVar140);
						if (fVar133 <= fVar138) {
							fVar133 = fVar138;
						}
					}
					value.y = UStack_170.y;
					value.x = UStack_170.x;
					value.z = UStack_170.z;
					System_Nullable<Vector3>.ctor(&SStack_140,value,Method_System_Nullable<Vector3>__ctor__);
					fVar127 = fVar127 + 0.0001;
					fVar138 = UVar147.x;
					fVar140 = UVar147.y;
					fVar73 = UVar147.z;
				} while (fVar127 <= 0.09);
				if ((this._gun_5__6 == null) || (pWVar30 = this._gun_5__6.EyePick, pWVar30 == null)) goto code_r0x02b2dcbc;
				pSVar58 = __this_03.report;
				iVar67 = pWVar30._Switches_k__BackingField - iVar34;
				if (iStack_380 <= iVar67) {
					iStack_380 = iVar67;
				}
				pSVar26 = func_0x02600adc(object___TypeInfo,4);
				auStack_298._0_4_ = fVar95 * 100.0;
				pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
				if (pSVar26 == null) goto code_r0x02b2dcbc;
				if ((pIVar17 != null) && (lVar31 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar31 == 0)) goto code_r0x02b2db34;
				if ((int)pSVar26.Length == 0) goto code_r0x02b2e01c;
				pSVar26[0] = pIVar17;
				func_0x026009b8(pSVar26.m_Items,pIVar17);
				SStack_270._0_4_ = fVar75;
				pIVar17 = func_0x02600b74(float_TypeInfo,&SStack_270);
				if ((pIVar17 != null) && (lVar31 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar31 == 0)) goto code_r0x02b2db34;
				if ((uint)pSVar26.Length < 2) goto code_r0x02b2e01c;
				pSVar26[1] = pIVar17;
				func_0x026009b8(pSVar26.m_Items + 1,pIVar17);
				fStack_244 = fVar133 * 100.0;
				pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_244);
				if ((pIVar17 != null) && (lVar31 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar31 == 0)) goto code_r0x02b2db34;
				if ((uint)pSVar26.Length < 3) goto code_r0x02b2e01c;
				pSVar26[2] = pIVar17;
				func_0x026009b8(pSVar26.m_Items + 2,pIVar17);
				if ((this._gun_5__6 == null) || (pWVar30 = this._gun_5__6.EyePick, pWVar30 == null)) goto code_r0x02b2dcbc;
				fStack_248 = (float)(pWVar30._Switches_k__BackingField - iVar34);
				pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_248);
				if ((pIVar17 != null) && (lVar31 = func_0x02600b70(pIVar17,(((pSVar26.obj).klass)._1).element_class), lVar31 == 0)) goto code_r0x02b2db34;
				if ((uint)pSVar26.Length < 4) goto code_r0x02b2e01c;
				pSVar26[3] = pIVar17;
				func_0x026009b8(pSVar26.m_Items + 3,pIVar17);
				pSVar56 = System_String.Format("        sweep {0:F0} cm: largest step {1:F3} deg, dot step at 25 m {2:F1} cm, eye hand-overs {3}",pSVar26);
				if (pSVar58 == null) goto code_r0x02b2dcbc;
				System_Text_StringBuilder.AppendLine(pSVar58,pSVar56);
				uVar39 = (ulong)*(uint *)(lVar27 + 0x18);
				uVar65 = uVar65 + 1;
			} while ((long)uVar65 < (long)(int)*(uint *)(lVar27 + 0x18));
		}
		pSVar56 = this._tag_5__2;
		auStack_298._0_4_ = fVar75;
		pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
		pSVar56 = System_String.Format("{0}: the aim jumps ({1:F2} deg in one 0.1 mm eye step, outside the eye hand-over)",pSVar56,pIVar17);
		Wardraft_Dev_SightFixSelfTest.Check(__this_03,fVar75 <= 0.25,pSVar56);
		pSVar56 = this._tag_5__2;
		SStack_270._0_4_ = iStack_380;
		pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_270);
		pSVar56 = System_String.Format("{0}: the aiming eye changed {1} times in one sweep (max 1: no flip-flopping)",pSVar56,pIVar17);
		Wardraft_Dev_SightFixSelfTest.Check(__this_03,iStack_380 < 2,pSVar56);
		if (this._want_5__13 != 1) goto code_r0x02b2a154;
		pSVar14 = Wardraft_Dev_SightFixSelfTest.ReticleVisibility(__this_03,this._tag_5__2,this._go_5__5,this._optic_5__9, this._lens_5__12,this._rear_5__21,(this.__8__1).axis, this._right_5__23,this._up_5__24,this._dists_5__22,pSVar36);
		this.__2__current = pSVar14;
		func_0x026009b8(&this.__2__current,pSVar14);
		iVar67 = 0xb;
		goto code_r0x02b2dcc0;
		code_r0x02b2dd78:
		pSVar36 = this.__7__wrap37;
		if (pSVar36 == null) goto code_r0x02b2dcbc;
		uVar11 = (uint)pSVar36.Length;
		if ((int)uVar11 <= (int)uVar47) {
			this.__7__wrap37 = 0x0;
			func_0x026009b8(&this.__7__wrap37,0);
			fVar75 = this._camDrift_5__31;
			pSVar56 = this._tag_5__2;
			auStack_298._0_4_ = fVar75;
			pIVar17 = func_0x02600b74(float_TypeInfo,auStack_298);
			pSVar56 = System_String.Format("{0}: scope picture moved with the eye ({1:F3} mm / arc-min)",pSVar56,pIVar17);
			if (__this_03 != null) {
				Wardraft_Dev_SightFixSelfTest.Check(__this_03,fVar75 < 0.01,pSVar56);
				pSVar14 = Wardraft_Dev_SightFixSelfTest.MagnificationCheck(__this_03,this._tag_5__2,this._scope_5__10,this._lensPos_5__34, (this.__8__1).axis,this._up_5__24,this._eyeT_5__32);
				this.__2__current = pSVar14;
				func_0x026009b8(&this.__2__current,pSVar14);
				iVar67 = 6;
				goto code_r0x02b2dcc0;
			}
			goto code_r0x02b2dcbc;
		}
		if (uVar11 <= uVar47) goto code_r0x02b2e01c;
		this._dist_5__40 = pSVar36[(int)uVar47];
		pSVar36 = func_0x02600adc(float___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar36, _Field_<PrivateImplementationDetails>_6684CCDBC9A197293AE39030670041E8AFBB01614172D1CA5548CC8105557D25);
		this.__7__wrap40 = pSVar36;
		func_0x026009b8(&this.__7__wrap40,pSVar36);
		uVar47 = 0;
		this.__7__wrap41 = 0;
		code_r0x02b2dd48:
		pSVar36 = this.__7__wrap40;
		if (pSVar36 == null) goto code_r0x02b2dcbc;
		uVar11 = (uint)pSVar36.Length;
		if ((int)uVar47 < (int)uVar11) {
			if (uVar11 <= uVar47) goto code_r0x02b2e01c;
			fVar75 = pSVar36[(int)uVar47];
			iVar67 = 0;
			this._a_5__44 = 0;
			this._r_5__43 = fVar75;
			goto code_r0x02b2de70;
		}
		this.__7__wrap40 = 0x0;
		func_0x026009b8(&this.__7__wrap40,0);
		uVar47 = this.__7__wrap38 + 1;
		this.__7__wrap38 = uVar47;
		goto code_r0x02b2dd78;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<TestOne>d__26_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SightFixSelfTest.<TintCheck>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1487
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameObject optic; // 0x20
	public Transform lens; // 0x28
	public SightFixSelfTest <>4__this; // 0x30
	public string tag; // 0x38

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
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		Wardraft_Weapons_SightEye_c *pWVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *__this_00;
		System_Object_array *pSVar6;
		System_String_o *pSVar7;
		UnityEngine_Renderer_o *pUVar8;
		UnityEngine_Material_o *__this_01;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Shader_o *shader;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Object_o *obj;
		UnityEngine_RenderTexture_o *__this_02;
		UnityEngine_Texture2D_o *__this_03;
		long lVar11;
		System_Collections_Generic_List_bool__o *__this_04;
		long lVar12;
		Il2CppObject *pIVar13;
		System_String_array *values;
		undefined8 uVar14;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar15;
		UnityEngine_Vector3_StaticFields *pUVar16;
		System_Boolean_array *pSVar17;
		ulong uVar18;
		Wardraft_Weapons_SightEye_StaticFields *pWVar19;
		ulong uVar20;
		undefined8 *puVar21;
		undefined8 *puVar22;
		uint uVar23;
		UnityEngine_Object_o *pUVar24;
		System_Text_StringBuilder_o *__this_05;
		UnityEngine_Transform_o *pUVar25;
		Wardraft_Weapons_Attachments_ReticleEyeGate_o *__this_06;
		Wardraft_Dev_SightFixSelfTest_o *__this_07;
		int iVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o UVar35;
		UnityEngine_Quaternion_o UVar36;
		int iStack_10c;
		System_Collections_Generic_List_Enumerator_T__o SStack_108;
		System_Collections_Generic_List_T__o *apSStack_f0 [2];
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		UnityEngine_Camera_o *pUStack_b8;
		UnityEngine_RenderTexture_o *pUStack_b0;
		UnityEngine_Texture2D_o *pUStack_a8;

		pUStack_b8 = 0x0;
		pUStack_b0 = 0x0;
		pUStack_a8 = 0x0;
		uStack_c8 = 0;
		uStack_c0 = 0;
		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			return false;
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		__this_07 = this.__4__this;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Renderer>__ctor__);
		if ((this.optic == null) || (pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(this.optic,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__), pSVar6 == null)) goto LAB_02b2f434;
		uVar1 = (uint)pSVar6.Length;
		if (0 < (int)uVar1) {
			uVar23 = 0;
			do {
				if (uVar1 <= uVar23) goto LAB_02b2f438;
				pUVar24 = pSVar6[(int)uVar23];
				if (pUVar24 == null) goto LAB_02b2f434;
				pSVar7 = UnityEngine_Object.get_name(pUVar24);
				bVar4 = System_String.op_Equality(pSVar7,"Lens");
				if (bVar4) {
		LAB_02b2e3ec:
					pMVar3 = Method_System_Collections_Generic_List<Renderer>_Add__;
					if (__this_00 == null) goto LAB_02b2f434;
					pSVar15 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar15 == null) goto LAB_02b2f434;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar15.Length) {
						__this_00._size = uVar1 + 1;
						pSVar15[(int)uVar1] = pUVar24;
						func_0x026009b8(pSVar15.m_Items + (int)uVar1,pUVar24);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar24, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					}
				}
				else {
					pSVar7 = UnityEngine_Object.get_name(pUVar24);
					bVar4 = System_String.op_Equality(pSVar7,"FrontGlass");
					if (bVar4) goto LAB_02b2e3ec;
				}
				uVar1 = (uint)pSVar6.Length;
				uVar23 = uVar23 + 1;
			} while ((int)uVar23 < (int)uVar1);
		}
		pUVar25 = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar25,null);
		if (bVar4) {
			if (this.lens == null) goto LAB_02b2f434;
			pUVar24 =  UnityEngine_Component.GetComponent<object>(this.lens, Method_UnityEngine_Component_GetComponent<Renderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar24,null);
			if (bVar4) {
				if ((((this.lens == null) || (pUVar8 =  UnityEngine_Component.GetComponent<object>(this.lens,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar8 == null)) || (__this_01 = UnityEngine_Renderer.get_sharedMaterial(pUVar8), __this_01 == null)) || ((pUVar24 =  UnityEngine_Material.get_shader(__this_01), pUVar24 == 0x0 || (pSVar7 = UnityEngine_Object.get_name(pUVar24), pSVar7 == null)))) goto LAB_02b2f434;
				bVar4 = System_String.Contains(pSVar7,"ScopeLens");
				if (bVar4) {
					if ((this.optic == null) || (pUVar25 = UnityEngine_GameObject.get_transform(this.optic), pUVar25 == null)) goto LAB_02b2f434;
					pUVar25 = UnityEngine_Transform.Find(pUVar25,"FrontGlass");
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar25,null);
					pUVar24 = 0x0;
					if (bVar4) {
						if ((pUVar25 == null) || (pUVar8 =  UnityEngine_Component.GetComponent<object>(pUVar25,  Method_UnityEngine_Component_GetComponent<Renderer>__), pUVar8 == null)) goto LAB_02b2f434;
						pUVar24 =  UnityEngine_Renderer.get_sharedMaterial(pUVar8);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar24,null);
					if (bVar4) {
						if (pUVar24 == null) goto LAB_02b2f434;
						UVar35 = UnityEngine_Material.GetColor(pUVar24,"_Tint");
						if (0.001 < UVar35.a) goto LAB_02b2e5e8;
						UVar35 = UnityEngine_Material.GetColor(pUVar24,"_Coat");
						uStack_c8 = UVar35._0_8_;
						fVar27 = UVar35.r;
						if (UVar35.r <= UVar35.g) {
							fVar27 = UVar35.g;
						}
						if (fVar27 <= UVar35.b) {
							fVar27 = UVar35.b;
						}
						bVar4 = fVar27 <= 0.001;
						uStack_c0 = UVar35._8_8_;
					}
					else {
		LAB_02b2e5e8:
						bVar4 = false;
					}
					values = func_0x02600adc(string___TypeInfo,6);
					if (values != null) {
						if ((int)values.Length != 0) {
							values[0] = this.tag;
							func_0x026009b8(values.m_Items);
							if (1 < (uint)values.Length) {
								values[1] = ": the front lens is tinted (tint ";
								func_0x026009b8();
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Inequality(pUVar24,null);
								pSVar7 = "-";
								if (bVar5) {
									if (pUVar24 == null) goto LAB_02b2f434;
									UVar35 = UnityEngine_Material.GetColor(pUVar24,"_Tint");
									uStack_c8 = UVar35._0_8_;
									uStack_c0 = UVar35._8_8_;
									pSVar7 = func_0x02b3f654(&uStack_c8,0,0,0);
								}
								if (2 < (uint)values.Length) {
									values[2] = pSVar7;
									func_0x026009b8(values.m_Items + 2);
									if (3 < (uint)values.Length) {
										values[3] = ", coat ";
										func_0x026009b8();
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar5 = UnityEngine_Object.op_Inequality(pUVar24,null);
										pSVar7 = "-";
										if (bVar5) {
											if (pUVar24 == null) goto LAB_02b2f434;
											UVar35 = UnityEngine_Material.GetColor(pUVar24,"_Coat");
											uStack_c8 = UVar35._0_8_;
											uStack_c0 = UVar35._8_8_;
											pSVar7 = func_0x02b3f654(&uStack_c8,0,0,0);
										}
										if (4 < (uint)values.Length) {
											values[4] = pSVar7;
											func_0x026009b8(values.m_Items + 4);
											if (5 < (uint)values.Length) {
												values[5] = ")";
												func_0x026009b8();
												pSVar7 = System_String.Concat(values);
												if (__this_07 != null) {
													Wardraft_Dev_SightFixSelfTest.Check(__this_07,bVar4,pSVar7);
													return false;
												}
												goto LAB_02b2f434;
											}
										}
									}
								}
							}
						}
						goto LAB_02b2f438;
					}
					goto LAB_02b2f434;
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar25,null);
		if (bVar4) {
			pSVar7 = System_String.Concat(this.tag,": no glass to look through");
			if (__this_07 != null) {
				Wardraft_Dev_SightFixSelfTest.Fail(__this_07,pSVar7);
				return false;
			}
		}
		else if (pUVar25 != null) {
			UVar33 = UnityEngine_Transform.get_forward(pUVar25);
			upwards = UnityEngine_Transform.get_up(pUVar25);
			pUVar24 = UnityEngine_GameObject.CreatePrimitive(5);
			if (pUVar24 != null) {
				UnityEngine_Object.set_name(pUVar24,"__TintWall");
				pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pUVar24,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar9);
				shader = UnityEngine_Shader.Find("Unlit/Color");
				pUVar9 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar9,shader);
				if (pUVar9 != null) {
					UVar35.b = 0.3;
					UVar35.a = 1.0;
					UVar35.r = 0.62;
					UVar35.g = 0.45;
					UnityEngine_Material.set_color(pUVar9,UVar35);
					pUVar8 =  UnityEngine_GameObject.GetComponent<object>(pUVar24,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
					if (pUVar8 != null) {
						UnityEngine_Renderer.set_sharedMaterial(pUVar8,pUVar9);
						pUVar10 = UnityEngine_GameObject.get_transform(pUVar24);
						UVar34 = UnityEngine_Transform.get_position(pUVar25);
						UVar36 = UnityEngine_Quaternion.LookRotation(UVar33,upwards);
						if (pUVar10 != null) {
							position.z = UVar33.z * 0.6 + UVar34.z;
							position.y = UVar33.y * 0.6 + UVar34.y;
							position.x = UVar33.x * 0.6 + UVar34.x;
							UnityEngine_Transform.SetPositionAndRotation(pUVar10,position,UVar36);
							pUVar10 = UnityEngine_GameObject.get_transform(pUVar24);
							if (pUVar10 != null) {
								pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar28 = (pUVar16.oneVector).y;
								fVar27 = (pUVar16.oneVector).z;
								fVar30 = (pUVar16.oneVector).x;
								UVar34.z = fVar27 + fVar27;
								UVar34.y = fVar28 + fVar28;
								UVar34.x = fVar30 + fVar30;
								UnityEngine_Transform.set_localScale(pUVar10,UVar34);
								obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(obj,"__TintCam");
								if (obj != null) {
									pUStack_b8 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
									func_0x026009b8(&pUStack_b8,pUStack_b8);
									if ((((pUStack_b8 != null) && (UnityEngine_Behaviour.set_enabled(pUStack_b8,false), pUStack_b8 != null)) && (UnityEngine_Camera.set_clearFlags(pUStack_b8,2), pUStack_b8 != null)) && (((UnityEngine_Camera.set_backgroundColor(pUStack_b8, (UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40)), pUStack_b8 != 0x0 && (UnityEngine_Camera.set_nearClipPlane(pUStack_b8,0.005), pUStack_b8 != null)) && ((UnityEngine_Camera.set_farClipPlane(pUStack_b8,5.0), pUStack_b8 != 0x0 && (UnityEngine_Camera.set_fieldOfView(pUStack_b8,3.0), pUStack_b8 != null)))))) {
										UnityEngine_Camera.set_allowMSAA(pUStack_b8,false);
										__this_02 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
										UnityEngine_RenderTexture.ctor(__this_02,0x40,0x40,0x10);
										pUStack_b0 = __this_02;
										func_0x026009b8(&pUStack_b0,__this_02);
										__this_03 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
										UnityEngine_Texture2D.ctor(__this_03,0x40,0x40,3,false);
										pUStack_a8 = __this_03;
										func_0x026009b8(&pUStack_a8,__this_03);
										if (pUStack_b8 != null) {
											UnityEngine_Camera.set_targetTexture(pUStack_b8,pUStack_b0);
											UVar34 = UnityEngine_Transform.get_position(pUVar25);
											if (pUStack_b8 != null) {
												pUVar25 = UnityEngine_Component.get_transform(pUStack_b8);
												UVar36 = UnityEngine_Quaternion.LookRotation(UVar33,upwards);
												if (pUVar25 != null) {
													fVar30 = UVar34.x - UVar33.x * 0.12;
													fVar28 = UVar34.z - UVar33.z * 0.12;
													fVar27 = UVar34.y - UVar33.y * 0.12;
													UVar33.y = fVar27;
													UVar33.x = fVar30;
													UVar33.z = fVar28;
													UnityEngine_Transform.SetPositionAndRotation(pUVar25,UVar33,UVar36);
													value.x = upwards.x + upwards.x + fVar30;
													value.y = upwards.y + upwards.y + fVar27;
													value.z = upwards.z + upwards.z + fVar28;
													SStack_108._list = 0x0;
													SStack_108._index = 0;
													SStack_108._version = 0;
													System_Nullable<Vector3>.ctor(&SStack_108,value, Method_System_Nullable<Vector3>__ctor__);
													pWVar2 = Wardraft_Weapons_SightEye_TypeInfo;
													apSStack_f0[1] = SStack_108._8_8_;
													apSStack_f0[0] = SStack_108._list;
													pWVar19 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
													(pWVar19.TestRight).value.y = (float)SStack_108._index;
													(pWVar19.TestRight).value.z = (float)SStack_108._version;
													*(System_Collections_Generic_List_T__o **)&pWVar19.TestRight = SStack_108._list;
													pWVar19 = pWVar2.static_fields;
													(pWVar19.TestLeft).value.y = (float)SStack_108._index;
													(pWVar19.TestLeft).value.z = (float)SStack_108._version;
													*(System_Collections_Generic_List_T__o **)&pWVar19.TestLeft = SStack_108._list;
													pUVar25 = this.lens;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar4 = UnityEngine_Object.op_Inequality(pUVar25, 0x0);
													__this_06 = 0x0;
													if (bVar4) {
														if (this.lens == null) goto LAB_02b2f434;
														__this_06 =  UnityEngine_Component.GetComponent<object>(this.lens,  Method_UnityEngine_Component_GetComponent<ReticleEyeGate>__);
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar4 = UnityEngine_Object.op_Inequality(__this_06, 0x0);
													if (bVar4) {
														if (__this_06 == null) goto LAB_02b2f434;
														Wardraft_Weapons_Attachments_ReticleEyeGate.Refresh(__this_06,true);
													}
													if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													lVar11 = Wardraft_Dev_SightFixSelfTest.<TintCheck>g__Grab_34_0(&pUStack_b8,0);
													__this_04 =  func_0x02600c80(System_Collections_Generic_List<bool>_TypeInfo);
													System_Collections_Generic_List<bool>.ctor(__this_04,  Method_System_Collections_Generic_List<bool>__ctor__);
													if (__this_00 != null) {
														System_Collections_Generic_List<object>.GetEnumerator(&SStack_108,__this_00,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
														SStack_e0._index = SStack_108._index;
														SStack_e0._version = SStack_108._version;
														SStack_e0._list = SStack_108._list;
														SStack_e0._current = SStack_108._current;
														while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0, 

																										Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar13 = SStack_e0._current, bVar4) {
															bVar4 = UnityEngine_Renderer.get_enabled(SStack_e0._current);
															pMVar3 = Method_System_Collections_Generic_List<bool>_Add__;
															pSVar17 = __this_04._items;
															__this_04._version = __this_04._version + 1;
															uVar1 = __this_04._size;
															if (uVar1 < (uint)pSVar17.Length) {
																__this_04._size = uVar1 + 1;
																pSVar17[(int)uVar1] = bVar4;
															}
															else {
																System_Collections_Generic_List<bool>.AddWithResize(__this_04,bVar4, *(MethodInfo_34B802C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
															}
															UnityEngine_Renderer.set_enabled(pIVar13,false);
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
														if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														lVar12 = Wardraft_Dev_SightFixSelfTest.<TintCheck>g__Grab_34_0(&pUStack_b8,0);
														if (0 < __this_00._size) {
															iVar26 = 0;
															do {
																pUVar8 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar26,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
																if ((__this_04 == null) || (bVar4 = System_Collections_Generic_List<bool>.get_Item(__this_04,iVar26, 

																										Method_System_Collections_Generic_List<bool>_get_Item__), pUVar8 == null)) goto LAB_02b2f434;
																UnityEngine_Renderer.set_enabled(pUVar8,bVar4);
																iVar26 = iVar26 + 1;
															} while (iVar26 < __this_00._size);
														}
														if (lVar11 != 0) {
															iVar26 = 0;
															fVar27 = 0.0;
															if ((int)*(ulong *)(lVar11 + 0x18) < 1) {
																fVar28 = 0.0;
															}
															else {
																uVar18 = *(ulong *)(lVar11 + 0x18) & 0xffffffff;
																fVar28 = 0.0;
																fVar27 = 0.0;
																if (uVar18 != 0) {
																	iVar26 = 0;
																	uVar20 = 0;
																	puVar21 = (undefined8 *)(lVar12 + 0x24);
																	puVar22 = (undefined8 *)(lVar11 + 0x24);
																	fVar28 = 0.0;
																	fVar27 = 0.0;
																	do {
																		if (uVar18 == uVar20) goto LAB_02b2f438;
																		if (lVar12 == 0) goto LAB_02b2f434;
																		if (*(uint *)(lVar12 + 0x18) <= uVar20) goto LAB_02b2f438;
																		fVar30 = *(float *)((long)puVar21 + -4);
																		if (0.3 <= fVar30) {
																			fVar32 = *(float *)((long)puVar22 + -4) - fVar30;
																			fVar31 = (float)*puVar21;
																			fVar29 = (float)*puVar22;
																			if ((fVar32 <= 0.05) || (*(float *)((long)puVar22 + -4) - fVar29 <= (fVar30 - fVar31) + 0.05)) {
																				fVar30 = ABS(fVar29 - fVar31);
																				fVar29 = ABS((float)((ulong)*puVar22 >> 0x20) - (float)((ulong)*puVar21 >> 0x20));
																				fVar32 = ABS(fVar32);
																				if (fVar30 <= fVar29) {
																					fVar30 = fVar29;
																				}
																				if (fVar32 <= fVar30) {
																					fVar32 = fVar30;
																				}
																				fVar28 = fVar28 + fVar32;
																				if (fVar27 <= fVar32) {
																					fVar27 = fVar32;
																				}
																				iVar26 = iVar26 + 1;
																			}
																		}
																		uVar20 = uVar20 + 1;
																		puVar21 = puVar21 + 2;
																		puVar22 = puVar22 + 2;
																	} while (uVar18 != uVar20);
																}
															}
															if (iVar26 < 1) {
																fVar28 = 1.0;
															}
															else {
																fVar28 = fVar28 / (float)iVar26;
															}
															if (__this_07 != null) {
																__this_05 = __this_07.report;
																pSVar6 = func_0x02600adc(object___TypeInfo,4);
																if (pSVar6 != null) {
																	pSVar7 = this.tag;
																	if ((pSVar7 != null) && (lVar11 = func_0x02600b70(pSVar7,(((pSVar6.obj).klass)._1). element_class), lVar11 == 0)) {
		LAB_02b2f448:
																		uVar14 = func_0x02600cac();
																		FUN_02600b5c(uVar14,0);
																	}
																	if ((int)pSVar6.Length != 0) {
																		pSVar6[0] = pSVar7;
																		func_0x026009b8(pSVar6.m_Items,pSVar7);
																		SStack_108._list =  CONCAT44(SStack_108._list._4_4_,fVar28 * 255.0);
																		pIVar13 =  func_0x02600b74(float_TypeInfo,&SStack_108);
																		if ((pIVar13 != null) && (lVar11 = func_0x02600b70(pIVar13,(((pSVar6.obj).klass)._1). element_class), lVar11 == 0)) goto LAB_02b2f448;
																		if (1 < (uint)pSVar6.Length) {
																			pSVar6[1] = pIVar13;
																			func_0x026009b8(pSVar6.m_Items + 1,pIVar13);
																			apSStack_f0[0] =  CONCAT44(apSStack_f0[0]._4_4_,fVar27 * 255.0);
																			pIVar13 =  func_0x02600b74(float_TypeInfo,apSStack_f0);
																			if ((pIVar13 != null) && (lVar11 = func_0x02600b70(pIVar13,(((pSVar6.obj).klass)._1) .element_class), lVar11 == 0)) goto LAB_02b2f448;
																			if (2 < (uint)pSVar6.Length) {
																				pSVar6[2] = pIVar13;
																				func_0x026009b8(pSVar6.m_Items + 2,pIVar13);
																				iStack_10c = iVar26;
																				pIVar13 =  func_0x02600b74(int_TypeInfo,&iStack_10c);
																				if ((pIVar13 != null) && (lVar11 = func_0x02600b70(pIVar13,(((pSVar6.obj).klass). _1).element_class), lVar11 == 0)) goto LAB_02b2f448;
																				if (3 < (uint)pSVar6.Length) {
																					pSVar6[3] = pIVar13;
																					func_0x026009b8(pSVar6.m_Items + 3,pIVar13);
																					pSVar7 = System_String.Format("        {0} tint through the glass: mean {1:F1}/255, worst {2:F1}/255 over {3} px",pSVar6);
																					if (__this_05 != null) {
																						System_Text_StringBuilder.AppendLine(__this_05,pSVar7);
																						pSVar6 =  func_0x02600adc(object___TypeInfo,4);
																						if (pSVar6 != null) {
																							pSVar7 = this.tag;
																							if ((pSVar7 != null) && (lVar11 = func_0x02600b70(pSVar7,(((pSVar6.obj). klass)._1). element_class), lVar11 == 0)) goto LAB_02b2f448;
																							if ((int)pSVar6.Length != 0) {
																								pSVar6[0] = pSVar7;
																								func_0x026009b8(pSVar6.m_Items,pSVar7);
																								SStack_108._list =  CONCAT44(SStack_108._list._4_4_,fVar28 * 255.0);
																								pIVar13 =  func_0x02600b74(float_TypeInfo,&SStack_108);
																								if ((pIVar13 != null) && (lVar11 = func_0x02600b70(pIVar13,(((pSVar6.obj). klass)._1). element_class), lVar11 == 0)) goto LAB_02b2f448;
																								if (1 < (uint)pSVar6.Length) {
																									pSVar6[1] = pIVar13;
																									func_0x026009b8(pSVar6.m_Items + 1,pIVar13);
																									apSStack_f0[0] =  CONCAT44(apSStack_f0[0]._4_4_,fVar27 * 255.0);
																									pIVar13 =  func_0x02600b74(float_TypeInfo,apSStack_f0);
																									if ((pIVar13 != null) && (lVar11 = func_0x02600b70(pIVar13,(((pSVar6.obj) .klass)._1). element_class), lVar11 == 0)) goto LAB_02b2f448;
																									if (2 < (uint)pSVar6.Length) {
																										pSVar6[2] = pIVar13;
																										func_0x026009b8(pSVar6.m_Items + 2,pIVar13);
																										iStack_10c = iVar26;
																										pIVar13 =  func_0x02600b74(int_TypeInfo,&iStack_10c);
																										if ((pIVar13 != null) && (lVar11 = func_0x02600b70(pIVar13,(((pSVar6. obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02b2f448;
																										if (3 < (uint)pSVar6.Length) {
																											pSVar6[3] = pIVar13;
																											func_0x026009b8(pSVar6.m_Items + 3,pIVar13);
																											pSVar7 = System_String.Format("{0}: the glass tints the view (mean {1:F1}/255, worst {2:F1}/255, {3} px)",pSVar6);
																											Wardraft_Dev_SightFixSelfTest.Check(__this_07, (0x400 < iVar26 && fVar28 <= 0.019607844) && fVar27 <= 0.047058824,pSVar7);
																											if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											UnityEngine_Object.Destroy(pUVar24);
																											UnityEngine_Object.Destroy(pUVar9);
																											UnityEngine_Object.Destroy(obj);
																											if (pUStack_b0 != null) {
																												UnityEngine_RenderTexture.Release(pUStack_b0);
																												UnityEngine_Object.Destroy(pUStack_a8);
																												pWVar2 = Wardraft_Weapons_SightEye_TypeInfo;
																												pWVar19 = Wardraft_Weapons_SightEye_TypeInfo. static_fields;
																												(pWVar19.TestRight).hasValue = false;
																												*(undefined3 *)&(pWVar19.TestRight).field_0x1 = 0;
																												(pWVar19.TestRight).value.x = 0.0;
																												(pWVar19.TestRight).value.y = 0.0;
																												(pWVar19.TestRight).value.z = 0.0;
																												pWVar19 = pWVar2.static_fields;
																												(pWVar19.TestLeft).hasValue = false;
																												*(undefined3 *)&(pWVar19.TestLeft).field_0x1 = 0;
																												(pWVar19.TestLeft).value.x = 0.0;
																												(pWVar19.TestLeft).value.y = 0.0;
																												(pWVar19.TestLeft).value.z = 0.0;
																												this.__2__current = 0x0;
																												func_0x026009b8(&this.__2__current,0);
																												this.__1__state = 1;
																												return true;
																											}
																											goto LAB_02b2f434;
																										}
																									}
																								}
																							}
																							goto LAB_02b2f438;
																						}
																					}
																					goto LAB_02b2f434;
																				}
																			}
																		}
																	}
		LAB_02b2f438:
																	ThrowIndexOutOfRangeException();
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02b2f434:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SightFixSelfTest_<TintCheck>d__34_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SightFixSelfTest : MonoBehaviour // TypeDefIndex: 1488
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public static string Only; // 0x10
	private static readonly string[] Keys; // 0x18
	private static readonly float[] Ranges; // 0x20
	private const float Tol = 0.001;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private int checks; // 0x2C
	private readonly Dictionary<Bullet, Vector3> hits; // 0x30
	private string lastVis; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	private static Shader sh_ { get; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SightFixSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SightFixSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SightFixSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SightFixSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SightFixSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SightFixSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SightFixSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SightFixSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SightFixSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void OnHit(Bullet b, Vector3 p)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		uint uVar4;
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *pSVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		Il2CppClass *pIVar8;
		long lVar9;
		uint uVar10;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar11;
		System_Int32_array *pSVar12;
		ulonglong uVar13;
		ulong uVar14;
		int *piVar15;
		int *piVar16;
		undefined8 *puVar17;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar18;
		undefined8 uVar19;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar20;
		int iVar21;
		uint uVar22;
		long lVar23;

		pSVar5 = this.hits;
		lVar9 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_set_Item__ + 0x20) + 0xc0) + 0x100);
		if (b == null) {
			FUN_04b6142c(5);
		}
		pSVar5._version = pSVar5._version + 1;
		if (pSVar5._buckets == null) {
			FUN_0434d234(pSVar5,0,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x10));
		}
		pSVar18 = pSVar5._comparer;
		pSVar20 = pSVar5._entries;
		if (pSVar18 == null) {
			if (b == null) goto LAB_0434d748;
			uVar4 = (*(b.klass.vtable)._2_GetHashCode.methodPtr) (b,(b.klass.vtable)._2_GetHashCode.method);
		}
		else {
			pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 8);
			if (((pIVar8._2).field_0x6d & 1) == 0) {
				pIVar8 = func_0x025e34b4(pIVar8);
			}
			pSVar11 = pSVar18.klass;
			uVar1._0_1_ = (pSVar11._2).rank;
			uVar1._1_1_ = (pSVar11._2).minimumAlignment;
			uVar14 = (ulong)uVar1;
			if (uVar14 != 0) {
				piVar15 = &((pSVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == pIVar8) {
						pVVar6 = pSVar11.vtable + (*piVar15 + 1);
						goto LAB_0434d418;
					}
					uVar14 = uVar14 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar14 != 0);
			}
			pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar8,1);
		LAB_0434d418:
			uVar4 = (*pVVar6.methodPtr)(pSVar18,b,pVVar6.method);
		}
		pSVar12 = pSVar5._buckets;
		if (pSVar12 == null) goto LAB_0434d748;
		uVar22 = (uint)pSVar12.Length;
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar22 != 0) {
			iVar21 = (int)uVar4 / (int)uVar22;
		}
		uVar10 = uVar4 - iVar21 * uVar22;
		if (uVar10 < uVar22) {
			piVar15 = pSVar12.m_Items + uVar10;
			uVar22 = *piVar15 - 1;
			if (pSVar18 == null) {
				plVar7 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x18));
				if (pSVar20 == null) goto LAB_0434d748;
				uVar13 = pSVar20.Length;
				uVar10 = (uint)uVar13;
				if (uVar22 < uVar10) {
					iVar21 = 0;
					do {
						uVar10 = (uint)uVar13;
						lVar23 = (long)(int)uVar22;
						if (*(uint *)((long)pSVar20.m_Items + lVar23 * 0x20) == uVar4) {
							if (plVar7 == (long *)0x0) goto LAB_0434d748;
							uVar14 = (**(code **)(*plVar7 + 0x1b8)) (plVar7,*(undefined8 *)((long)pSVar20.m_Items + lVar23 * 0x20 + 8),b,*(undefined8 *)(*plVar7 + 0x1c0));
							if ((uVar14 & 1) != 0) {
								if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
								goto LAB_0434d724;
							}
							uVar10 = (uint)pSVar20.Length;
						}
						if (uVar10 <= uVar22) goto LAB_0434d744;
						uVar22 = *(uint *)((long)pSVar20.m_Items + lVar23 * 0x20 + 4);
						if ((int)uVar10 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = pSVar20.Length;
						iVar21 = iVar21 + 1;
						uVar10 = (uint)uVar13;
					} while (uVar22 < uVar10);
				}
			}
			else {
				if (pSVar20 == null) goto LAB_0434d748;
				uVar13 = pSVar20.Length;
				uVar10 = (uint)uVar13;
				if (uVar22 < uVar10) {
					iVar21 = 0;
					do {
						uVar10 = (uint)uVar13;
						lVar23 = (long)(int)uVar22;
						if (*(uint *)((long)pSVar20.m_Items + lVar23 * 0x20) == uVar4) {
							uVar19 = *(undefined8 *)((long)pSVar20.m_Items + lVar23 * 0x20 + 8);
							pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 8);
							if (((pIVar8._2).field_0x6d & 1) == 0) {
								pIVar8 = func_0x025e34b4(pIVar8);
							}
							pSVar11 = pSVar18.klass;
							uVar2._0_1_ = (pSVar11._2).rank;
							uVar2._1_1_ = (pSVar11._2).minimumAlignment;
							uVar14 = (ulong)uVar2;
							if (uVar14 != 0) {
								piVar16 = &((pSVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == pIVar8) {
										pVVar6 = pSVar11.vtable + *piVar16;
										goto LAB_0434d4ec;
									}
									uVar14 = uVar14 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar14 != 0);
							}
							pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar8,0);
		LAB_0434d4ec:
							uVar14 = (*pVVar6.methodPtr)(pSVar18,uVar19,b,pVVar6.method);
							if ((uVar14 & 1) != 0) {
								if (uVar22 < (uint)pSVar20.Length) {
		LAB_0434d724:
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x10) = p.x;
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x14) = p.y;
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x18) = p.z;
									return;
								}
								goto LAB_0434d744;
							}
							uVar10 = (uint)pSVar20.Length;
						}
						if (uVar10 <= uVar22) goto LAB_0434d744;
						uVar22 = *(uint *)((long)pSVar20.m_Items + lVar23 * 0x20 + 4);
						if ((int)uVar10 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = pSVar20.Length;
						iVar21 = iVar21 + 1;
						uVar10 = (uint)uVar13;
					} while (uVar22 < uVar10);
				}
			}
			if (pSVar5._freeCount < 1) {
				uVar22 = pSVar5._count;
				if (uVar22 == uVar10) {
					FUN_0434db0c(pSVar5,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x1a0));
					pSVar12 = pSVar5._buckets;
					pSVar5._count = uVar22 + 1;
					if (pSVar12 == null) goto LAB_0434d748;
					uVar10 = (uint)pSVar12.Length;
					iVar21 = 0;
					if (uVar10 != 0) {
						iVar21 = (int)uVar4 / (int)uVar10;
					}
					uVar3 = uVar4 - iVar21 * uVar10;
					if (uVar10 <= uVar3) goto LAB_0434d744;
					pSVar20 = pSVar5._entries;
					piVar15 = pSVar12.m_Items + uVar3;
				}
				else {
					pSVar20 = pSVar5._entries;
					pSVar5._count = uVar22 + 1;
				}
				if (pSVar20 == null) {
		LAB_0434d748:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
				lVar9 = (long)(int)uVar22;
			}
			else {
				pSVar5._freeCount = pSVar5._freeCount + -1;
				uVar22 = pSVar5._freeList;
				if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
				lVar9 = (long)(int)uVar22;
				pSVar5._freeList = *(int *)((long)pSVar20.m_Items + lVar9 * 0x20 + 4);
			}
			*(uint *)((long)pSVar20.m_Items + lVar9 * 0x20) = uVar4;
			iVar21 = *piVar15;
			puVar17 = (undefined8 *)((long)pSVar20.m_Items + lVar9 * 0x20 + 8);
			*puVar17 = b;
			*(int *)((long)pSVar20.m_Items + lVar9 * 0x20 + 4) = iVar21 + -1;
			func_0x026009b8(puVar17,b);
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x10) = p.x;
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x14) = p.y;
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x18) = p.z;
			*piVar15 = uVar22 + 1;
			return;
		}
		LAB_0434d744:
		ThrowIndexOutOfRangeException();
	}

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

		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SightFixSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SightFixSelfTest.Test(this,method);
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

	private void Fail(string s)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.failures = this.failures + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL  ",s);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	private void Check(bool ok, string what)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.checks = this.checks + 1;
		if (ok) {
			return;
		}
		this.failures = this.failures + 1;
		__this_00 = this.report;
		pSVar5 = System_String.Concat("  FAIL  ",what);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<Test>d__24))]
	private IEnumerator Test()
	{
		Wardraft_Dev_SightFixSelfTest__Test_d__24_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<Test>d__24_TypeInfo,method);
		Wardraft_Dev_SightFixSelfTest_<Test>d__24.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static string Name(GameObject p, AttachmentId s)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		Wardraft_Weapons_Attachments_AttachmentId_c *pWStack_38;
		undefined8 uStack_30;
		byte bStack_28;

		if (s == 0) {
			pSVar2 = UnityEngine_Object.get_name(p);
			bVar1 = System_String.op_Equality(pSVar2,"Osprey50");
			if (bVar1) {
				ppSVar3 = &"5x(built)";
			}
			else {
				ppSVar3 = &"Iron";
			}
			pSVar2 = *ppSVar3;
		}
		else {
			pWStack_38 = Wardraft_Weapons_Attachments_AttachmentId_TypeInfo;
			uStack_30 = 0xffffffffffffffff;
			bStack_28 = s;
			pSVar2 = System_Enum.ToString(&pWStack_38);
		}
		return pSVar2;
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<TestOne>d__26))]
	private IEnumerator TestOne(GameObject prefab, GunSpec spec, AttachmentId sight, int seed)
	{
		Wardraft_Dev_SightFixSelfTest__TestOne_d__26_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<TestOne>d__26_TypeInfo);
		Wardraft_Dev_SightFixSelfTest_<TestOne>d__26.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.prefab = prefab;
			func_0x026009b8(&__this_00.prefab,prefab);
			__this_00.spec = spec;
			func_0x026009b8(&__this_00.spec,spec);
			__this_00.sight = sight;
			__this_00.seed = seed;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<ReticleVisibility>d__28))]
	private IEnumerator ReticleVisibility(string tag, GameObject go, GameObject optic, Transform lens, Vector3 rear, Vector3 axis, Vector3 right, Vector3 up, float[] dists, float[] rings)
	{
		Wardraft_Dev_SightFixSelfTest__ReticleVisibility_d__28_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<ReticleVisibility>d__28_TypeInfo);
		Wardraft_Dev_SightFixSelfTest_<ReticleVisibility>d__28.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.tag = tag;
			func_0x026009b8(&__this_00.tag,tag);
			__this_00.go = go;
			func_0x026009b8(&__this_00.go,go);
			__this_00.lens = lens;
			func_0x026009b8(&__this_00.lens,lens);
			(__this_00.rear).x = rear.x;
			(__this_00.rear).y = rear.y;
			(__this_00.right).x = right.x;
			(__this_00.right).y = right.y;
			(__this_00.rear).z = rear.z;
			(__this_00.axis).x = axis.x;
			(__this_00.right).z = right.z;
			(__this_00.up).x = up.x;
			(__this_00.up).y = up.y;
			(__this_00.up).z = up.z;
			(__this_00.axis).y = axis.y;
			(__this_00.axis).z = axis.z;
			__this_00.dists = dists;
			func_0x026009b8(&__this_00.dists,dists);
			__this_00.rings = rings;
			func_0x026009b8(&__this_00.rings,rings);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<StereoAndSize>d__29))]
	private IEnumerator StereoAndSize(string tag, Gun gun, ReticleEyeGate gate, Transform lens, Vector3 rear, Vector3 axis, Vector3 right, Vector3 up, float dist)
	{
		Wardraft_Dev_SightFixSelfTest__StereoAndSize_d__29_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<StereoAndSize>d__29_TypeInfo);
		Wardraft_Dev_SightFixSelfTest_<StereoAndSize>d__29.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.tag = tag;
			func_0x026009b8(&__this_00.tag,tag);
			__this_00.gate = gate;
			func_0x026009b8(&__this_00.gate,gate);
			__this_00.lens = lens;
			func_0x026009b8(&__this_00.lens,lens);
			(__this_00.right).y = right.y;
			(__this_00.right).z = right.z;
			(__this_00.up).x = up.x;
			(__this_00.up).y = up.y;
			(__this_00.rear).x = rear.x;
			(__this_00.rear).y = rear.y;
			(__this_00.up).z = up.z;
			__this_00.dist = dist;
			(__this_00.right).x = right.x;
			(__this_00.rear).z = rear.z;
			(__this_00.axis).x = axis.x;
			(__this_00.axis).y = axis.y;
			(__this_00.axis).z = axis.z;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<ReflexCross>d__30))]
	private IEnumerator ReflexCross(string tag, ReticleEyeGate gate, Transform lens, Vector3 eyeA, Vector3 eyeB, Vector3 centre, Vector3 up, Material m)
	{
		Wardraft_Dev_SightFixSelfTest__ReflexCross_d__30_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<ReflexCross>d__30_TypeInfo);
		Wardraft_Dev_SightFixSelfTest_<ReflexCross>d__30.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.tag = tag;
			func_0x026009b8(&__this_00.tag,tag);
			__this_00.gate = gate;
			func_0x026009b8(&__this_00.gate,gate);
			(__this_00.eyeA).x = eyeA.x;
			(__this_00.eyeA).y = eyeA.y;
			(__this_00.centre).y = centre.y;
			(__this_00.centre).z = centre.z;
			(__this_00.eyeB).y = eyeB.y;
			(__this_00.eyeB).z = eyeB.z;
			(__this_00.up).x = up.x;
			(__this_00.up).y = up.y;
			(__this_00.eyeA).z = eyeA.z;
			(__this_00.centre).x = centre.x;
			(__this_00.up).z = up.z;
			(__this_00.eyeB).x = eyeB.x;
			__this_00.m = m;
			func_0x026009b8(&__this_00.m,m);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<MagnificationCheck>d__31))]
	private IEnumerator MagnificationCheck(string tag, ScopeView scope, Vector3 lensPos, Vector3 axis, Vector3 up, Transform eyeT)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<MagnificationCheck>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_SightFixSelfTest_o **)&__this_00[3].field_0x10 = this;
		func_0x026009b8(&__this_00[3].field_0x10,this);
		__this_00[4].klass = tag;
		func_0x026009b8(__this_00 + 4,tag);
		__this_00[3].monitor = scope;
		func_0x026009b8(&__this_00[3].monitor,scope);
		*(float *)&__this_00[1].monitor = lensPos.x;
		*(float *)((long)&__this_00[1].monitor + 4) = lensPos.y;
		*(float *)&__this_00[1].field_0x10 = lensPos.z;
		*(float *)&__this_00[1].field_0x14 = axis.x;
		*(float *)&__this_00[2].klass = axis.y;
		*(float *)((long)&__this_00[2].klass + 4) = axis.z;
		*(float *)&__this_00[2].monitor = up.x;
		*(float *)((long)&__this_00[2].monitor + 4) = up.y;
		*(float *)&__this_00[2].field_0x10 = up.z;
		__this_00[3].klass = eyeT;
		func_0x026009b8(__this_00 + 3,eyeT);
		return __this_00;
	}

	private static Shader get_sh_()
	{
		System_String_o *pSVar1;
		long *plVar2;
		UnityEngine_Shader_o *pUVar3;

		pSVar1 = "WARDRAFT/AttachmentReticle";
		if ((UnityEngine_ResourcesAPI_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar2 = (long *)FUN_0545eca0(0);
		if (plVar2 != (long *)0x0) {
			pUVar3 =  (**(code **)(*plVar2 + 0x188))(plVar2,pSVar1,*(undefined8 *)(*plVar2 + 400));
			return pUVar3;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<TintCheck>d__34))]
	private IEnumerator TintCheck(string tag, GameObject optic, Transform lens)
	{
		Wardraft_Dev_SightFixSelfTest__TintCheck_d__34_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<TintCheck>d__34_TypeInfo);
		Wardraft_Dev_SightFixSelfTest_<TintCheck>d__34.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.tag = tag;
			func_0x026009b8(&__this_00.tag,tag);
			__this_00.optic = optic;
			func_0x026009b8(&__this_00.optic,optic);
			__this_00.lens = lens;
			func_0x026009b8(&__this_00.lens,lens);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<BrightnessCheck>d__35))]
	private IEnumerator BrightnessCheck(string tag, ScopeView scope, Vector3 lensPos, Vector3 axis, Vector3 up, Vector3 right, Transform eyeT)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<BrightnessCheck>d__35_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[5].klass = this;
		func_0x026009b8(__this_00 + 5,this);
		__this_00[5].monitor = tag;
		func_0x026009b8(&__this_00[5].monitor,tag);
		__this_00[3].klass = scope;
		func_0x026009b8(__this_00 + 3,scope);
		*(float *)&__this_00[2].monitor = lensPos.x;
		*(float *)((long)&__this_00[2].monitor + 4) = lensPos.y;
		*(float *)&__this_00[2].field_0x10 = lensPos.z;
		*(float *)&__this_00[1].monitor = axis.x;
		*(float *)((long)&__this_00[1].monitor + 4) = axis.y;
		*(float *)&__this_00[2].klass = up.y;
		*(float *)((long)&__this_00[2].klass + 4) = up.z;
		*(float *)&__this_00[4].monitor = right.x;
		*(float *)((long)&__this_00[4].monitor + 4) = right.y;
		*(float *)&__this_00[1].field_0x10 = axis.z;
		*(float *)&__this_00[1].field_0x14 = up.x;
		*(float *)&__this_00[4].field_0x10 = right.z;
		__this_00[3].monitor = eyeT;
		func_0x026009b8(&__this_00[3].monitor,eyeT);
		return __this_00;
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<ScopeEyeCheck>d__36))]
	private IEnumerator ScopeEyeCheck(string tag, ScopeView scope, Vector3 lensPos, Vector3 axis, Vector3 up, Vector3 right, Transform eyeT)
	{
		Wardraft_Dev_SightFixSelfTest__ScopeEyeCheck_d__36_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<ScopeEyeCheck>d__36_TypeInfo);
		Wardraft_Dev_SightFixSelfTest_<ScopeEyeCheck>d__36.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.tag = tag;
			func_0x026009b8(&__this_00.tag,tag);
			__this_00.scope = scope;
			func_0x026009b8(&__this_00.scope,scope);
			(__this_00.lensPos).x = lensPos.x;
			(__this_00.lensPos).y = lensPos.y;
			(__this_00.up).y = up.y;
			(__this_00.up).z = up.z;
			(__this_00.axis).x = axis.x;
			(__this_00.axis).y = axis.y;
			(__this_00.right).y = right.y;
			(__this_00.right).z = right.z;
			(__this_00.lensPos).z = lensPos.z;
			(__this_00.up).x = up.x;
			(__this_00.axis).z = axis.z;
			(__this_00.right).x = right.x;
			__this_00.eyeT = eyeT;
			func_0x026009b8(&__this_00.eyeT,eyeT);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SightFixSelfTest.<NakedMatch>d__37))]
	private IEnumerator NakedMatch(string key, AttachmentId optic)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SightFixSelfTest_<NakedMatch>d__37_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_String_o **)&__this_00[1].field_0x10 = key;
		func_0x026009b8(&__this_00[1].field_0x10,key);
		*(byte *)&__this_00[2].klass = optic;
		return __this_00;
	}

	private static Vector3 Plane(Vector3 o, Vector3 d, Vector3 p, Vector3 n)
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		fVar1 = d.z * n.z + d.x * n.x + d.y * n.y;
		if (ABS(fVar1) <= 1e-06) {
			fVar1 = 1e-06;
		}
		fVar1 = ((p.z - o.z) * n.z + (p.x - o.x) * n.x + (p.y - o.y) * n.y) / fVar1;
		UVar2.x = o.x + d.x * fVar1;
		UVar2.y = o.y + d.y * fVar1;
		UVar2.z = o.z + d.z * fVar1;
		return UVar2;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Bullet,_Vector3>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_Vector3>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
		this.lastVis = "";
		func_0x026009b8();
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
		Wardraft_Dev_SightFixSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_SightFixSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_SightFixSelfTest_TypeInfo.static_fields;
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
	internal static void <TestOne>g__OnlyWall|26_0(int i, ref SightFixSelfTest.<>c__DisplayClass26_0 )
	{
		UnityEngine_GameObject_o *this;
		long lVar1;
		uint uVar2;
		long lVar3;

		lVar1 = *param_2;
		if (lVar1 != 0) {
			lVar3 = 0;
			do {
				uVar2 = (uint)lVar3;
				if ((int)*(uint *)(lVar1 + 0x18) <= (int)uVar2) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pcRam0000000005e1c340 == (code *)0x0) {
						pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
					}
					(*pcRam0000000005e1c340)();
					return;
				}
				this = *(UnityEngine_GameObject_o **)(lVar1 + lVar3 * 8 + 0x20);
				if (this == null) break;
				UnityEngine_GameObject.SetActive(this,param_1 == uVar2);
				lVar1 = *param_2;
				lVar3 = lVar3 + 1;
			} while (lVar1 != 0);
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <TestOne>g__WallP|26_1(int i, ref SightFixSelfTest.<>c__DisplayClass26_0 )
	{
		System_Single_array *pSVar1;

		if ((Wardraft_Dev_SightFixSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Dev_SightFixSelfTest.Ranges;
		if (pSVar1 != null) {
			if (param_1 < (uint)pSVar1.Length) {
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <ReticleVisibility>g__Eyes|28_0(Vector3 aim, Vector3 other, ref SightFixSelfTest.<>c__DisplayClass28_0 )
	{
		bool bVar1;
		Wardraft_Weapons_SightEye_StaticFields *pWVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		System_Nullable_Vector3__o SStack_80;
		System_Nullable_Vector3__o SStack_70;

		SStack_70.hasValue = false;
		SStack_70._1_3_ = 0;
		SStack_70.value.x = 0.0;
		SStack_70.value.y = 0.0;
		SStack_70.value.z = 0.0;
		value.y = (float)param_2;
		value.x = (float)param_1;
		value.z = param_3;
		System_Nullable<Vector3>.ctor(&SStack_70,value,Method_System_Nullable<Vector3>__ctor__);
		pWVar2 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
		(pWVar2.TestLeft).value.y = SStack_70.value.y;
		(pWVar2.TestLeft).value.z = SStack_70.value.z;
		(pWVar2.TestLeft).hasValue = SStack_70.hasValue;
		*(undefined3 *)&(pWVar2.TestLeft).field_0x1 = SStack_70._1_3_;
		(pWVar2.TestLeft).value.x = SStack_70.value.x;
		SStack_80.hasValue = false;
		SStack_80._1_3_ = 0;
		SStack_80.value.x = 0.0;
		SStack_80.value.y = 0.0;
		SStack_80.value.z = 0.0;
		value_00.y = (float)param_5;
		value_00.x = (float)param_4;
		value_00.z = param_6;
		System_Nullable<Vector3>.ctor(&SStack_80,value_00,Method_System_Nullable<Vector3>__ctor__);
		pWVar2 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
		(pWVar2.TestRight).value.y = SStack_80.value.y;
		(pWVar2.TestRight).value.z = SStack_80.value.z;
		(pWVar2.TestRight).hasValue = SStack_80.hasValue;
		*(undefined3 *)&(pWVar2.TestRight).field_0x1 = SStack_80._1_3_;
		(pWVar2.TestRight).value.x = SStack_80.value.x;
		x = *param_7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			Wardraft_Weapons_Attachments_ReticleEyeGate.Refresh(*param_7,true);
		}
		return;
	}

	[CompilerGenerated]
	internal static bool <ReticleVisibility>g__AnyRed|28_1(ref SightFixSelfTest.<>c__DisplayClass28_0 )
	{
		uint uVar1;
		UnityEngine_Color_array *pUVar2;
		ulong uVar3;
		float *pfVar4;
		float fVar5;

		if (*(UnityEngine_Camera_o **)(param_1 + 8) != null) {
			UnityEngine_Camera.Render(*(UnityEngine_Camera_o **)(param_1 + 8));
			UnityEngine_RenderTexture.set_active(*(UnityEngine_RenderTexture_o **)(param_1 + 0x10));
			if (*(UnityEngine_Texture2D_o **)(param_1 + 0x18) != null) {
				UnityEngine_Texture2D.ReadPixels(*(UnityEngine_Texture2D_o **)(param_1 + 0x18), (UnityEngine_Rect_o)(ZEXT816(0x42c0000042c00000) << 0x40),0,0);
				if (*(UnityEngine_Texture2D_o **)(param_1 + 0x18) != null) {
					UnityEngine_Texture2D.Apply(*(UnityEngine_Texture2D_o **)(param_1 + 0x18));
					UnityEngine_RenderTexture.set_active(null);
					if ((*(UnityEngine_Texture2D_o **)(param_1 + 0x18) != null) && (pUVar2 = UnityEngine_Texture2D.GetPixels(*(UnityEngine_Texture2D_o **)(param_1 + 0x18)), pUVar2 != null)) {
						uVar1 = (uint)pUVar2.Length;
						uVar3 = 0;
						if (0 < (long)((ulong)uVar1 << 0x20)) {
							pfVar4 = &pUVar2[0].b;
							do {
								fVar5 = pfVar4[-1];
								if (pfVar4[-1] <= *pfVar4) {
									fVar5 = *pfVar4;
								}
								if (0.15 < ((pfVar4 + -2)).r - fVar5) break;
								uVar3 = uVar3 + 1;
								pfVar4 = pfVar4 + 4;
							} while ((long)(int)uVar1 != uVar3);
						}
						return (long)uVar3 < (long)(int)uVar1;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static bool <ReticleVisibility>g__Blocked|28_2(Vector3 e, ref SightFixSelfTest.<>c__DisplayClass28_0 )
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o direction_00;
		UnityEngine_RaycastHit_o UStack_b0;

		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		fVar16 = *(float *)(param_4 + 0x20);
		fVar8 = *(float *)(param_4 + 0x24);
		fVar10 = *(float *)(param_4 + 0x28);
		fVar12 = fVar16 - param_1;
		fVar14 = fVar8 - param_2;
		fVar11 = fVar10 - param_3;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = SQRT(fVar11 * fVar11 + fVar12 * fVar12 + fVar14 * fVar14);
		if (fVar9 <= 1e-05) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = (pUVar4.zeroVector).x;
			fVar15 = (pUVar4.zeroVector).y;
			fVar17 = (pUVar4.zeroVector).z;
		}
		else {
			fVar13 = fVar12 / fVar9;
			fVar15 = fVar14 / fVar9;
			fVar17 = fVar11 / fVar9;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (fVar9 <= 1e-05) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar5 = (pUVar4.zeroVector).x;
			fVar6 = (pUVar4.zeroVector).y;
			fVar7 = (pUVar4.zeroVector).z;
		}
		else {
			fVar7 = fVar11 / fVar9;
			fVar5 = fVar12 / fVar9;
			fVar6 = fVar14 / fVar9;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = *(uint *)(param_4 + 0x2c);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = true;
		origin.y = fVar8 - fVar15 * 0.003;
		origin.x = fVar16 - fVar13 * 0.003;
		origin.z = fVar10 - fVar17 * 0.003;
		direction.y = -fVar6;
		direction.x = -fVar5;
		direction.z = -fVar7;
		bVar2 = UnityEngine_Physics.SphereCast(origin,0.0015,direction,&UStack_b0,fVar9 + -0.003,1 << (ulong)(uVar1 & 0x1f),2);
		if (!bVar2) {
			origin_00.y = param_2;
			origin_00.x = param_1;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar9 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar12 = (pUVar4.zeroVector).x;
				fVar14 = (pUVar4.zeroVector).y;
				fVar11 = (pUVar4.zeroVector).z;
			}
			else {
				fVar12 = fVar12 / fVar9;
				fVar14 = fVar14 / fVar9;
				fVar11 = fVar11 / fVar9;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar1 = *(uint *)(param_4 + 0x2c);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			origin_00.z = param_3;
			direction_00.y = fVar14;
			direction_00.x = fVar12;
			direction_00.z = fVar11;
			bVar3 = UnityEngine_Physics.SphereCast(origin_00,0.0015,direction_00,&UStack_b0,fVar9 + -0.003, 1 << (ulong)(uVar1 & 0x1f),2);
		}
		return bVar3;
	}

	[CompilerGenerated]
	internal static bool <ReticleVisibility>g__Render|28_3(Vector3 eye, out float offPx, ref SightFixSelfTest.<>c__DisplayClass28_0 )
	{
		UnityEngine_Transform_o *this;
		undefined8 uVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		int y;
		int x;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UVar11;
		float fStack_38;
		float fStack_34;

		if (*(UnityEngine_Component_o **)(param_5 + 8) != null) {
			this = UnityEngine_Component.get_transform(*(UnityEngine_Component_o **)(param_5 + 8));
			fVar7 = *(float *)(param_5 + 0x20);
			fVar8 = *(float *)(param_5 + 0x24);
			fVar9 = *(float *)(param_5 + 0x28);
			fVar7 = fVar7 - param_1;
			fVar8 = fVar8 - param_2;
			fVar9 = fVar9 - param_3;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar5 = SQRT(fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8);
			if (fVar5 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar7 = (pUVar2.zeroVector).x;
				fVar8 = (pUVar2.zeroVector).y;
				fVar9 = (pUVar2.zeroVector).z;
			}
			else {
				fVar7 = fVar7 / fVar5;
				fVar8 = fVar8 / fVar5;
				fVar9 = fVar9 / fVar5;
			}
			forward.y = fVar8;
			forward.x = fVar7;
			forward.z = fVar9;
			rotation = UnityEngine_Quaternion.LookRotation(forward,*(param_5 + 0x30));
			if (this != null) {
				position.y = param_2;
				position.x = param_1;
				position.z = param_3;
				UnityEngine_Transform.SetPositionAndRotation(this,position,rotation);
				if (*(UnityEngine_Camera_o **)(param_5 + 8) != null) {
					UnityEngine_Camera.Render(*(UnityEngine_Camera_o **)(param_5 + 8));
					UnityEngine_RenderTexture.set_active(*(UnityEngine_RenderTexture_o **)(param_5 + 0x10));
					if (*(UnityEngine_Texture2D_o **)(param_5 + 0x18) != null) {
						fVar7 = 0.0;
						UnityEngine_Texture2D.ReadPixels(*(UnityEngine_Texture2D_o **)(param_5 + 0x18), (UnityEngine_Rect_o)(ZEXT816(0x42c0000042c00000) << 0x40),0,0);
						if (*(UnityEngine_Texture2D_o **)(param_5 + 0x18) != null) {
							UnityEngine_Texture2D.Apply(*(UnityEngine_Texture2D_o **)(param_5 + 0x18));
							UnityEngine_RenderTexture.set_active(null);
							fStack_34 = 0.0;
							y = 0x28;
							fVar9 = 0.0;
							fVar8 = 0.0;
							fVar5 = 0.0;
							fVar10 = 0.0;
							fStack_38 = 0.0;
							do {
								x = 0x28;
								do {
									if (*(UnityEngine_Texture2D_o **)(param_5 + 0x18) == null) goto LAB_02b1bda0;
									UVar11 = UnityEngine_Texture2D.GetPixel(*(UnityEngine_Texture2D_o **)(param_5 + 0x18),x,y);
									fVar3 = UVar11.g;
									if (UVar11.g <= UVar11.b) {
										fVar3 = UVar11.b;
									}
									fVar3 = UVar11.r - fVar3;
									if (0.15 <= fVar3) {
										fVar6 = fVar3 * (float)x;
										fVar4 = fVar3 * (float)y;
										fVar7 = fVar7 + fVar3;
										fVar9 = fVar9 + fVar6;
										fVar8 = fVar8 + fVar4;
										if (ABS((float)y + -47.5) <= ABS((float)x + -47.5)) {
											fVar5 = fVar5 + fVar3;
											fStack_34 = fStack_34 + fVar4;
										}
										else {
											fVar10 = fVar10 + fVar3;
											fStack_38 = fStack_38 + fVar6;
										}
									}
									x = x + 1;
								} while (x != 0x38);
								y = y + 1;
								if (y == 0x38) {
									if (fVar7 <= 0.0) {
										uVar1 = 0;
										fVar7 = 99.0;
									}
									else {
										if (((fVar10 <= 0.0) || (fVar5 <= 0.0)) || (*(char *)(param_5 + 0x3c) == '\0')) {
											fStack_34 = fVar8 / fVar7;
											fVar7 = fVar9 / fVar7 + -47.5;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar7 = fVar7 * fVar7;
										}
										else {
											fStack_34 = fStack_34 / fVar5;
											fVar7 = fStack_38 / fVar10 + -47.5;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar7 = fVar7 * fVar7;
										}
										fVar7 = SQRT(fVar7 + (fStack_34 + -47.5) * (fStack_34 + -47.5));
										uVar1 = 1;
									}
									*param_4 = fVar7;
									return uVar1;
								}
							} while( true );
						}
					}
				}
			}
		}
		LAB_02b1bda0:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private float[,] <ReflexCross>g__Grab|30_0(int px, float moaPerPx, ref SightFixSelfTest.<>c__DisplayClass30_0 )
	{
		long lVar1;
		undefined1 auVar2 [16];
		bool bVar3;
		UnityEngine_RenderTexture_o *this;
		UnityEngine_Texture2D_o *__this_00;
		long lVar4;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Weapons_SightEye_StaticFields *pWVar6;
		ulong uVar7;
		UnityEngine_Object_o *pUVar8;
		ulong uVar9;
		ulong uVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;
		float fVar17;
		undefined8 uVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UVar22;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o value;
		System_Nullable_Vector3__o SStack_c0;
		System_Nullable_Vector3__o SStack_b0;

		if (*param_4 != null) {
			fVar14 = (float)(int)param_3;
			UnityEngine_Camera.set_fieldOfView(*param_4,(fVar14 * param_1) / 60.0);
			this = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
			UnityEngine_RenderTexture.ctor(this,param_3,param_3,0x10,2);
			if (this != null) {
				UnityEngine_RenderTexture.set_antiAliasing(this,1);
				UnityEngine_RenderTexture.set_useMipMap(this,false);
				if (*param_4 != null) {
					UnityEngine_Camera.set_targetTexture(*param_4,this);
					__this_00 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(__this_00,param_3,param_3,0x11,false);
					SStack_b0._0_8_ = SEXT48((int)param_3);
					SStack_b0.value._4_8_ = SStack_b0._0_8_;
					lVar4 = func_0x02600ae4(float____TypeInfo,&SStack_b0);
					if (*param_4 != null) {
						__this_01 = UnityEngine_Component.get_transform(*param_4);
						fVar21 = ((param_4 + 1)).x;
						fVar12 = *(float *)((long)param_4 + 0xc);
						fVar17 = *(float *)(param_4 + 2);
						UVar23 = *(param_4 + 1);
						fVar19 = *(float *)((long)param_4 + 0x14);
						fVar20 = *(float *)(param_4 + 3);
						fVar15 = *(float *)((long)param_4 + 0x1c);
						fVar19 = fVar19 - fVar21;
						fVar20 = fVar20 - fVar12;
						fVar15 = fVar15 - fVar17;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = SQRT(fVar15 * fVar15 + fVar19 * fVar19 + fVar20 * fVar20);
						if (fVar12 <= 1e-05) {
							pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar19 = (pUVar5.zeroVector).x;
							fVar20 = (pUVar5.zeroVector).y;
							fVar15 = (pUVar5.zeroVector).z;
						}
						else {
							fVar19 = fVar19 / fVar12;
							fVar20 = fVar20 / fVar12;
							fVar15 = fVar15 / fVar12;
						}
						forward.y = fVar20;
						forward.x = fVar19;
						forward.z = fVar15;
						rotation = UnityEngine_Quaternion.LookRotation(forward,*(param_4 + 4));
						if (__this_01 != null) {
							UnityEngine_Transform.SetPositionAndRotation(__this_01,UVar23,rotation);
							uVar16 = *(undefined8 *)((long)param_4 + 0x14);
							fVar19 = *(float *)((long)param_4 + 0x1c);
							uVar18 = param_4[1];
							fVar12 = *(float *)(param_4 + 2);
							fVar20 = (float)uVar16;
							fVar17 = fVar20 - (float)uVar18;
							fVar15 = (float)((ulong)uVar16 >> 0x20);
							fVar21 = fVar15 - (float)((ulong)uVar18 >> 0x20);
							fVar12 = fVar19 - fVar12;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar13 = SQRT(fVar12 * fVar12 + fVar17 * fVar17 + fVar21 * fVar21);
							if (fVar13 <= 1e-05) {
								pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar16._0_4_ = (pUVar5.zeroVector).x;
								uVar16._4_4_ = (pUVar5.zeroVector).y;
								fVar12 = (pUVar5.zeroVector).z;
							}
							else {
								uVar16 = CONCAT44(fVar21 / fVar13,fVar17 / fVar13);
								fVar12 = fVar12 / fVar13;
							}
							fVar19 = fVar19 + fVar12;
							fVar20 = fVar20 + (float)uVar16;
							fVar15 = fVar15 + (float)((ulong)uVar16 >> 0x20);
							iVar11 = 0;
							do {
								if (iVar11 == 0) {
									SStack_b0.hasValue = false;
									SStack_b0._1_3_ = 0;
									SStack_b0.value.x = 0.0;
									SStack_b0.value.y = 0.0;
									SStack_b0.value.z = 0.0;
									System_Nullable<Vector3>.ctor(&SStack_b0,*(param_4 + 1), Method_System_Nullable<Vector3>__ctor__);
									pWVar6 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
									(pWVar6.TestLeft).value.y = SStack_b0.value.y;
									(pWVar6.TestLeft).value.z = SStack_b0.value.z;
									(pWVar6.TestLeft).hasValue = SStack_b0.hasValue;
									*(undefined3 *)&(pWVar6.TestLeft).field_0x1 = SStack_b0._1_3_;
									(pWVar6.TestLeft).value.x = SStack_b0.value.x;
									fVar12 = *(float *)((long)param_4 + 0x2c);
									fVar17 = *(float *)(param_4 + 6);
									fVar21 = *(float *)((long)param_4 + 0x34);
								}
								else {
									SStack_b0.hasValue = false;
									SStack_b0._1_3_ = 0;
									SStack_b0.value.x = 0.0;
									SStack_b0.value.y = 0.0;
									SStack_b0.value.z = 0.0;
									UVar23.y = fVar15;
									UVar23.x = fVar20;
									UVar23.z = fVar19;
									System_Nullable<Vector3>.ctor(&SStack_b0,UVar23, Method_System_Nullable<Vector3>__ctor__);
									pWVar6 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
									(pWVar6.TestLeft).value.y = SStack_b0.value.y;
									(pWVar6.TestLeft).value.z = SStack_b0.value.z;
									(pWVar6.TestLeft).hasValue = SStack_b0.hasValue;
									*(undefined3 *)&(pWVar6.TestLeft).field_0x1 = SStack_b0._1_3_;
									(pWVar6.TestLeft).value.x = SStack_b0.value.x;
									fVar12 = fVar20 + (float)param_4[4] * 0.01;
									fVar17 = fVar15 + (float)((ulong)param_4[4] >> 0x20) * 0.01;
									fVar21 = fVar19 + *(float *)(param_4 + 5) * 0.01;
								}
								SStack_c0.value.y = 0.0;
								SStack_c0.value.z = 0.0;
								SStack_c0.hasValue = false;
								SStack_c0._1_3_ = 0;
								SStack_c0.value.x = 0.0;
								value.y = fVar17;
								value.x = fVar12;
								value.z = fVar21;
								System_Nullable<Vector3>.ctor(&SStack_c0,value, Method_System_Nullable<Vector3>__ctor__);
								pWVar6 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
								(pWVar6.TestRight).value.y = SStack_c0.value.y;
								(pWVar6.TestRight).value.z = SStack_c0.value.z;
								(pWVar6.TestRight).hasValue = SStack_c0.hasValue;
								*(undefined3 *)&(pWVar6.TestRight).field_0x1 = SStack_c0._1_3_;
								(pWVar6.TestRight).value.x = SStack_c0.value.x;
								pUVar8 = param_4[7];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
								if (bVar3) {
									if (param_4[7] == null) goto LAB_02b1c548;
									Wardraft_Weapons_Attachments_ReticleEyeGate.Refresh(param_4[7],true);
								}
								if (param_4[8] == null) goto LAB_02b1c548;
								fVar12 = UnityEngine_Material.GetFloat(param_4[8],"_CrossInner");
								if (param_4[8] == null) goto LAB_02b1c548;
								fVar17 = UnityEngine_Material.GetFloat(param_4[8],"_CrossOuter");
								if (iVar11 == 1) {
									if (param_4[8] == null) goto LAB_02b1c548;
									UnityEngine_Material.SetFloat(param_4[8],"_CrossInner",0.0);
									if (param_4[8] == null) goto LAB_02b1c548;
									UnityEngine_Material.SetFloat(param_4[8],"_CrossOuter",0.0);
									if (*param_4 == null) goto LAB_02b1c548;
									UnityEngine_Camera.Render(*param_4);
									if (param_4[8] == null) goto LAB_02b1c548;
									UnityEngine_Material.SetFloat(param_4[8],"_CrossInner",fVar12);
									if (param_4[8] == null) goto LAB_02b1c548;
									UnityEngine_Material.SetFloat(param_4[8],"_CrossOuter",fVar17);
								}
								else {
									if (*param_4 == null) goto LAB_02b1c548;
									UnityEngine_Camera.Render(*param_4);
								}
								UnityEngine_RenderTexture.set_active(this);
								if (__this_00 == null) goto LAB_02b1c548;
								auVar2._4_4_ = fVar14;
								auVar2._0_4_ = fVar14;
								auVar2._8_8_ = 0;
								UnityEngine_Texture2D.ReadPixels(__this_00,(UnityEngine_Rect_o)(auVar2 << 0x40),0,0);
								UnityEngine_Texture2D.Apply(__this_00);
								UnityEngine_RenderTexture.set_active(null);
								if (0 < (int)param_3) {
									uVar9 = 0;
									do {
										uVar10 = 0;
										do {
											UVar22 = UnityEngine_Texture2D.GetPixel(__this_00,(int)uVar10,(int)uVar9);
											fVar12 = UVar22.g;
											if (UVar22.g <= UVar22.b) {
												fVar12 = UVar22.b;
											}
											fVar12 = UVar22.r - fVar12;
											if (fVar12 <= 0.0) {
												fVar12 = 0.0;
											}
											fVar17 = *(float *)(param_4 + 9);
											if (*(float *)(param_4 + 9) <= 0.0001) {
												fVar17 = 0.0001;
											}
											if (iVar11 == 0) {
												fVar12 = fVar12 / fVar17;
												if (lVar4 == 0) goto LAB_02b1c548;
											}
											else {
												if (lVar4 == 0) goto LAB_02b1c548;
												if ((**(uint **)(lVar4 + 0x10) <= uVar10) || (uVar7 = *(ulong *)(*(uint **)(lVar4 + 0x10) + 4), (uVar7 & 0xffffffff) <= uVar9)) goto LAB_02b1c544;
												fVar12 = *(float *)(lVar4 + (uVar9 + uVar7 * uVar10) * 4 + 0x20) - fVar12 / fVar17;
												if (fVar12 <= 0.0) {
													fVar12 = 0.0;
												}
											}
											if ((**(uint **)(lVar4 + 0x10) <= uVar10) || (uVar7 = *(ulong *)(*(uint **)(lVar4 + 0x10) + 4), (uVar7 & 0xffffffff) <= uVar9)) {
		LAB_02b1c544:
												ThrowIndexOutOfRangeException();
											}
											lVar1 = uVar7 * uVar10;
											uVar10 = uVar10 + 1;
											*(float *)(lVar4 + (uVar9 + lVar1) * 4 + 0x20) = fVar12;
										} while (param_3 != uVar10);
										uVar9 = uVar9 + 1;
									} while (uVar9 != param_3);
								}
								iVar11 = iVar11 + 1;
							} while (iVar11 != 2);
							SStack_b0.hasValue = false;
							SStack_b0._1_3_ = 0;
							SStack_b0.value.x = 0.0;
							SStack_b0.value.y = 0.0;
							SStack_b0.value.z = 0.0;
							System_Nullable<Vector3>.ctor(&SStack_b0,*(param_4 + 1), Method_System_Nullable<Vector3>__ctor__);
							pWVar6 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
							(pWVar6.TestLeft).value.y = SStack_b0.value.y;
							(pWVar6.TestLeft).value.z = SStack_b0.value.z;
							(pWVar6.TestLeft).hasValue = SStack_b0.hasValue;
							*(undefined3 *)&(pWVar6.TestLeft).field_0x1 = SStack_b0._1_3_;
							(pWVar6.TestLeft).value.x = SStack_b0.value.x;
							SStack_c0.hasValue = false;
							SStack_c0._1_3_ = 0;
							SStack_c0.value.x = 0.0;
							SStack_c0.value.y = 0.0;
							SStack_c0.value.z = 0.0;
							System_Nullable<Vector3>.ctor(&SStack_c0,*((long)param_4 + 0x2c), Method_System_Nullable<Vector3>__ctor__);
							pWVar6 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
							(pWVar6.TestRight).value.y = SStack_c0.value.y;
							(pWVar6.TestRight).value.z = SStack_c0.value.z;
							(pWVar6.TestRight).hasValue = SStack_c0.hasValue;
							*(undefined3 *)&(pWVar6.TestRight).field_0x1 = SStack_c0._1_3_;
							(pWVar6.TestRight).value.x = SStack_c0.value.x;
							pUVar8 = param_4[7];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar3) {
								if (param_4[7] == null) goto LAB_02b1c548;
								Wardraft_Weapons_Attachments_ReticleEyeGate.Refresh(param_4[7],true);
							}
							UnityEngine_RenderTexture.Release(this);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(this);
							UnityEngine_Object.Destroy(__this_00);
							return lVar4;
						}
					}
				}
			}
		}
		LAB_02b1c548:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private void <ReflexCross>g__Save|30_1(float[,] img, int scale, string name, ref SightFixSelfTest.<>c__DisplayClass30_0 )
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		UnityEngine_Texture2D_o *this;
		System_String_o *pSVar4;
		System_String_array *values;
		System_String_o *pSVar5;
		System_Byte_array *bytes;
		long lVar6;
		int y;
		int x;
		float fVar7;
		float fVar8;
		UnityEngine_Color_o color;

		iVar3 = System_Array.GetLength(param_2,0);
		this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
		iVar3 = iVar3 * param_3;
		UnityEngine_Texture2D.ctor(this,iVar3,iVar3,3,false);
		if (iVar3 < 1) {
		}
		else {
			y = 0;
			do {
				uVar1 = 0;
				if (param_3 != 0) {
					uVar1 = y / param_3;
				}
				x = 0;
				do {
					uVar2 = 0;
					if (param_3 != 0) {
						uVar2 = x / param_3;
					}
					lVar6 = *(long *)(*(uint **)(param_2 + 0x10) + 4);
					fVar7 = *(float *)(param_2 + ((long)(int)uVar1 + lVar6 * (int)uVar2) * 4 + 0x20);
					fVar8 = fVar7;
					if (1.0 < fVar7) {
						fVar8 = 1.0;
					}
					if (fVar7 < 0.0) {
						fVar8 = 0.0;
					}
					color.b = fVar8 * 0.04;
					color.g = fVar8 * 0.07;
					color.r = fVar8;
					color.a = 1.0;
					UnityEngine_Texture2D.SetPixel(this,x,y,color);
					x = x + 1;
				} while (iVar3 != x);
				y = y + 1;
			} while (y != iVar3);
		}
		UnityEngine_Texture2D.Apply(this);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = UnityEngine_Application.get_dataPath();
		if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = System_IO_Path.GetDirectoryName(pSVar4);
		pSVar4 = System_IO_Path.Combine(pSVar4,"References","visuals_1118");
		System_IO_Directory.CreateDirectory(pSVar4);
		values = func_0x02600adc(string___TypeInfo,5);
		values[0] = "reflex_crosshair_";
		func_0x026009b8();
		pSVar5 = System_String.Replace(*(System_String_o **)(param_5 + 0x50),0x20,0x5f);
		pSVar5 = System_String.Replace(pSVar5,0x2f,0x5f);
		values[1] = pSVar5;
		func_0x026009b8();
		values[2] = "_";
		func_0x026009b8();
		if (3 < (uint)values.Length) {
			values[3] = param_4;
			func_0x026009b8(values.m_Items + 3,param_4);
			if (4 < (uint)values.Length) {
				values[4] = ".png";
				func_0x026009b8();
				pSVar5 = System_String.Concat(values);
				pSVar4 = System_IO_Path.Combine(pSVar4,pSVar5);
				bytes = UnityEngine_ImageConversion.EncodeToPNG(this);
				System_IO_File.WriteAllBytes(pSVar4,bytes);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(this);
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	internal static Color[] <TintCheck>g__Grab|34_0(ref SightFixSelfTest.<>c__DisplayClass34_0 )
	{
		int iVar1;
		int iVar2;
		long *plVar3;

		if (*param_1 != null) {
			UnityEngine_Camera.Render(*param_1);
			UnityEngine_RenderTexture.set_active(param_1[1]);
			if (param_1[2] != null) {
				UnityEngine_Texture2D.ReadPixels(param_1[2], (UnityEngine_Rect_o)(ZEXT816(0x4280000042800000) << 0x40),0,0);
				if (param_1[2] != null) {
					UnityEngine_Texture2D.Apply(param_1[2]);
					UnityEngine_RenderTexture.set_active(null);
					plVar3 = (long *)param_1[2];
					if (plVar3 != (long *)0x0) {
						iVar1 = (**(code **)(*plVar3 + 0x178))(plVar3,*(undefined8 *)(*plVar3 + 0x180));
						iVar2 = (**(code **)(*plVar3 + 0x198))(plVar3,*(undefined8 *)(*plVar3 + 0x1a0));
						if (pcRam0000000005e1a850 == (code *)0x0) {
							pcRam0000000005e1a850 = (code *)func_0x026009d0(&UNK_0116b2b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */);
						}
						if (iVar2 < 2) {
							iVar2 = 1;
						}
						if (iVar1 < 2) {
							iVar1 = 1;
						}
						(*pcRam0000000005e1a850)(plVar3,0,0,iVar1,iVar2,0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <BrightnessCheck>g__Lum|35_0(Vector3 world, ref SightFixSelfTest.<>c__DisplayClass35_0 )
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		double dVar5;
		undefined4 uVar7;
		float fVar8;
		double dVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Color_o UVar11;
		double dStack_58;
		float fVar6;

		if (*param_4 == null) {
		LAB_02b1cd3c:
			ThrowNullReferenceException();
		}
		UVar10.y = (undefined4)param_2;
		UVar10.x = (float)param_1;
		UVar10.z = param_3;
		uVar7 = (undefined4)((ulong)param_2 >> 0x20);
		UVar10 = UnityEngine_Camera.WorldToScreenPoint(*param_4,UVar10);
		fVar6 = UVar10.y;
		fVar8 = UVar10.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)fVar8;
		dVar5 = (double)func_0x05699b50(dVar9,&dStack_58);
		if (0.0 <= fVar8) {
			if (dVar5 == 0.5) {
				dVar5 = 1.0;
				goto LAB_02b1cba8;
			}
			dVar9 = (double)(long)(dVar9 + 0.5);
		}
		else if (dVar5 == -0.5) {
			dVar5 = -1.0;
		LAB_02b1cba8:
			dVar9 = dStack_58;
			if (((long)dStack_58 & 1U) != 0) {
				dVar9 = dStack_58 + dVar5;
			}
		}
		else {
			dVar9 = (double)(long)(dVar9 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dVar9 != INFINITY) {
			iVar1 = (int)dVar9;
		}
		if (0x9d < iVar1) {
			iVar1 = 0x9e;
		}
		if (iVar1 < 2) {
			iVar1 = 1;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)fVar6;
		dVar5 = (double)func_0x05699b50(dVar9,&dStack_58);
		if (0.0 <= fVar6) {
			if (dVar5 != 0.5) {
				dStack_58 = (double)(long)(dVar9 + 0.5);
				goto LAB_02b1cc94;
			}
			dVar5 = 1.0;
		}
		else {
			if (dVar5 != -0.5) {
				dStack_58 = (double)(long)(dVar9 + -0.5);
				goto LAB_02b1cc94;
			}
			dVar5 = -1.0;
		}
		if (((long)dStack_58 & 1U) != 0) {
			dStack_58 = dStack_58 + dVar5;
		}
		LAB_02b1cc94:
		iVar2 = -0x80000000;
		if (dStack_58 != INFINITY) {
			iVar2 = (int)dStack_58;
		}
		if (0x9d < iVar2) {
			iVar2 = 0x9e;
		}
		iVar3 = -1;
		fVar8 = 0.0;
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		do {
			iVar4 = -1;
			do {
				if (param_4[1] == null) goto LAB_02b1cd3c;
				UVar11 = UnityEngine_Texture2D.GetPixel(param_4[1],iVar1 + iVar4,iVar3 + iVar2);
				iVar4 = iVar4 + 1;
				fVar8 = fVar8 + (UVar11.b + UVar11.r + UVar11.g) / 3.0;
			} while (iVar4 != 2);
			iVar3 = iVar3 + 1;
			if (iVar3 == 2) {
				return fVar8 / 9.0;
			}
		} while( true );
	}

	[CompilerGenerated]
	internal static float <ScopeEyeCheck>g__Mean|36_0(Vector3 from, out int reticlePx, ref SightFixSelfTest.<>c__DisplayClass36_0 )
	{
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_StaticFields *pUVar1;
		int y;
		int x;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UVar7;

		if (*param_5 != null) {
			this = UnityEngine_Component.get_transform(*param_5);
			fVar4 = *(float *)(param_5 + 1);
			fVar5 = *(float *)((long)param_5 + 0xc);
			fVar6 = *(float *)(param_5 + 2);
			fVar4 = fVar4 - param_1;
			fVar5 = fVar5 - param_2;
			fVar6 = fVar6 - param_3;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar3 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
			if (fVar3 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar1.zeroVector).x;
				fVar5 = (pUVar1.zeroVector).y;
				fVar6 = (pUVar1.zeroVector).z;
			}
			else {
				fVar4 = fVar4 / fVar3;
				fVar5 = fVar5 / fVar3;
				fVar6 = fVar6 / fVar3;
			}
			forward.y = fVar5;
			forward.x = fVar4;
			forward.z = fVar6;
			rotation = UnityEngine_Quaternion.LookRotation(forward,*((long)param_5 + 0x14));
			if (this != null) {
				position.y = param_2;
				position.x = param_1;
				position.z = param_3;
				UnityEngine_Transform.SetPositionAndRotation(this,position,rotation);
				if (*param_5 != null) {
					UnityEngine_Camera.Render(*param_5);
					UnityEngine_RenderTexture.set_active(param_5[4]);
					if (param_5[5] != null) {
						fVar4 = 0.0;
						UnityEngine_Texture2D.ReadPixels(param_5[5], (UnityEngine_Rect_o)(ZEXT816(0x42c0000042c00000) << 0x40),0,0);
						if (param_5[5] != null) {
							UnityEngine_Texture2D.Apply(param_5[5]);
							UnityEngine_RenderTexture.set_active(null);
							iVar2 = 0;
							*param_4 = 0;
							y = 0x18;
							do {
								x = 0x18;
								do {
									if (param_5[5] == null) goto LAB_02b1cfe0;
									UVar7 = UnityEngine_Texture2D.GetPixel(param_5[5],x,y);
									fVar6 = UVar7.b;
									fVar5 = UVar7.g;
									fVar3 = (fVar6 + UVar7.r + fVar5) / 3.0;
									if (fVar3 < 0.35) {
		LAB_02b1cf60:
										*param_4 = *param_4 + 1;
									}
									else {
										if (fVar5 <= fVar6) {
											fVar5 = fVar6;
										}
										if (0.3 < UVar7.r - fVar5) goto LAB_02b1cf60;
										if ((x - 0x28U | y - 0x28U) < 0x10) {
											fVar4 = fVar4 + fVar3;
											iVar2 = iVar2 + 1;
										}
									}
									x = x + 1;
								} while (x != 0x48);
								y = y + 1;
								if (y == 0x48) {
									if (iVar2 < 1) {
										fVar4 = 0.0;
									}
									else {
										fVar4 = fVar4 / (float)iVar2;
									}
									return fVar4;
								}
							} while( true );
						}
					}
				}
			}
		}
		LAB_02b1cfe0:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <NakedMatch>g__TargetContrast|37_0(Texture2D img, ref SightFixSelfTest.<>c__DisplayClass37_0 )
	{
		int iVar1;
		int iVar2;
		int iVar3;
		uint y;
		uint x;
		int iVar4;
		int iVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Color_o UVar11;

		iVar3 = *param_2;
		iVar1 = param_2[1];
		fVar7 = 0.0;
		y = iVar3 + iVar1 * -4;
		if (iVar3 + iVar1 * 4 < (int)y) {
			iVar4 = 0;
			fVar7 = 1.0;
			fVar10 = 0.0;
			fVar9 = 0.0;
		}
		else {
			iVar2 = param_2[2];
			iVar4 = 0;
			iVar5 = 0;
			fVar10 = 0.0;
			fVar9 = 0.0;
			do {
				x = iVar2 + iVar1 * -4;
				if ((int)x <= iVar2 + iVar1 * 4) {
					do {
						if (((-1 < (int)(x | y)) && ((int)x < param_2[3])) && ((int)y < param_2[4])) {
							if (param_1 == null) {
								ThrowNullReferenceException(fVar7);
							}
							UVar11 = UnityEngine_Texture2D.GetPixel(param_1,x,y);
							iVar3 = param_2[2];
							iVar3 = x - iVar3;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								iVar6 = *param_2;
								iVar2 = -iVar3;
								if (-1 < iVar3) {
									iVar2 = iVar3;
								}
							}
							else {
								iVar6 = *param_2;
								iVar2 = -iVar3;
								if (-1 < iVar3) {
									iVar2 = iVar3;
								}
							}
							iVar6 = y - iVar6;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = param_2[1];
							iVar3 = -iVar6;
							if (-1 < iVar6) {
								iVar3 = iVar6;
							}
							iVar6 = iVar1;
							if (iVar1 < 0) {
								iVar6 = iVar1 + 1;
							}
							fVar7 = UVar11.b * 0.11 + UVar11.r * 0.3 + UVar11.g * 0.59;
							if ((iVar1 < iVar3) || (iVar6 >> 1 < iVar2)) {
								if ((iVar1 * 2 <= iVar2) || (iVar1 * 3 <= iVar3)) {
									fVar9 = fVar9 + fVar7;
									iVar5 = iVar5 + 1;
								}
							}
							else {
								fVar10 = fVar10 + fVar7;
								iVar4 = iVar4 + 1;
							}
						}
						iVar2 = param_2[2];
						x = x + 1;
					} while ((int)x <= iVar2 + iVar1 * 4);
					iVar3 = *param_2;
				}
				y = y + 1;
			} while ((int)y <= iVar3 + iVar1 * 4);
			if (iVar5 < 2) {
				iVar5 = 1;
			}
			fVar7 = (float)iVar5;
		}
		fVar8 = 0.0;
		fVar9 = fVar9 / fVar7;
		if (0.0001 < fVar9) {
			if (iVar4 < 2) {
				iVar4 = 1;
			}
			fVar8 = ABS(fVar9 - fVar10 / (float)iVar4) / fVar9;
		}
		return fVar8;
	}
}

