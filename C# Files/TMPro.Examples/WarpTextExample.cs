// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class WarpTextExample.<WarpText>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 83
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WarpTextExample <>4__this; // 0x20
	private float <old_CurveScale>5__2; // 0x28
	private AnimationCurve <old_curve>5__3; // 0x30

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
		uint uVar2;
		uint uVar3;
		float *pfVar4;
		uint uVar5;
		uint uVar6;
		undefined1 auVar7 [12];
		undefined1 auVar8 [12];
		TMPro_Examples_WarpTextExample_o *__this_00;
		TMPro_TMP_Text_o *pTVar9;
		UnityEngine_AnimationCurve_o *pUVar10;
		UnityEngine_Keyframe_array *pUVar11;
		TMPro_TMP_Text_o *extraout_x0;
		Il2CppObject *__this_01;
		MethodInfo *in_x2;
		int iVar12;
		long lVar13;
		float *pfVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		long lVar16;
		float *pfVar17;
		ulong uVar18;
		long lVar19;
		long lVar20;
		UnityEngine_Vector3_o *pUVar21;
		long lVar22;
		UnityEngine_Vector3_o *pUVar23;
		TMPro_Examples_WarpTextExample_o *pTVar24;
		long lVar25;
		float *pfVar26;
		long lVar27;
		float *pfVar28;
		float *pfVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		undefined4 uVar33;
		float fVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		float fVar37;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o point;
		UnityEngine_Quaternion_o q;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;

		UStack_e0.m22 = 0.0;
		UStack_e0.m32 = 0.0;
		UStack_e0.m02 = 0.0;
		UStack_e0.m12 = 0.0;
		UStack_e0.m23 = 0.0;
		UStack_e0.m33 = 0.0;
		UStack_e0.m03 = 0.0;
		UStack_e0.m13 = 0.0;
		UStack_e0.m20 = 0.0;
		UStack_e0.m30 = 0.0;
		UStack_e0.m00 = 0.0;
		UStack_e0.m10 = 0.0;
		UStack_e0.m21 = 0.0;
		UStack_e0.m31 = 0.0;
		UStack_e0.m01 = 0.0;
		UStack_e0.m11 = 0.0;
		pTVar24 = this.__4__this;
		if (this.__1__state - 1U < 2) {
			this.__1__state = -1;
			if (pTVar24 == null) goto LAB_026c2de4;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pTVar24 == null) || (pTVar24.VertexCurve == null)) goto LAB_026c2de4;
			UnityEngine_AnimationCurve.set_preWrapMode(pTVar24.VertexCurve,1);
			if (pTVar24.VertexCurve == null) goto LAB_026c2de4;
			UnityEngine_AnimationCurve.set_postWrapMode(pTVar24.VertexCurve,1);
			if (pTVar24.m_TextComponent == null) goto LAB_026c2de4;
			in_x2 = 0x0;
			TMPro_TMP_Text.set_havePropertiesChanged(pTVar24.m_TextComponent,true);
			fVar30 = pTVar24.CurveScale * 10.0;
			pTVar24.CurveScale = fVar30;
			this._old_CurveScale_5__2 = fVar30;
			pUVar10 = TMPro_Examples_WarpTextExample.CopyAnimationCurve(__this_00,pTVar24.VertexCurve,in_x2);
			this._old_curve_5__3 = pUVar10;
			func_0x026009b8();
		}
		pTVar9 = pTVar24.m_TextComponent;
		do {
			if (pTVar9 == null) goto LAB_026c2de4;
			if ((*(char *)&pTVar9.m_marginLeft == '\0') && (this._old_CurveScale_5__2 == pTVar24.CurveScale)) {
				pUVar10 = this._old_curve_5__3;
				if ((pUVar10 == null) || (pUVar11 = UnityEngine_AnimationCurve.get_keys(pUVar10), pUVar11 == null)) goto LAB_026c2de4;
				if (*(uint *)(pUVar11 + 0x18) < 2) goto LAB_026c2de0;
				fVar30 = UnityEngine_Keyframe.get_value((pUVar11 + 0x3c));
				if ((pTVar24.VertexCurve == null) || (pUVar11 = UnityEngine_AnimationCurve.get_keys(pTVar24.VertexCurve), pUVar11 == null)) goto LAB_026c2de4;
				if (*(uint *)(pUVar11 + 0x18) < 2) goto LAB_026c2de0;
				fVar31 = UnityEngine_Keyframe.get_value((pUVar11 + 0x3c));
				pTVar9 = extraout_x0;
				if (fVar30 == fVar31) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 1;
					goto LAB_026c2d88;
				}
			}
			this._old_CurveScale_5__2 = pTVar24.CurveScale;
			pUVar10 = TMPro_Examples_WarpTextExample.CopyAnimationCurve(pTVar9,pTVar24.VertexCurve,in_x2);
			this._old_curve_5__3 = pUVar10;
			func_0x026009b8(&this._old_curve_5__3,pUVar10);
			pTVar9 = pTVar24.m_TextComponent;
			if (pTVar9 == null) goto LAB_026c2de4;
			in_x2 = 0x0;
			(*(pTVar9.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar9,0,0,(pTVar9.klass.vtable)._106_ForceMeshUpdate.method);
			pTVar9 = pTVar24.m_TextComponent;
			if ((pTVar9 == null) || (lVar20 = *(long *)&(pTVar9.m_margin).z, lVar20 == 0)) goto LAB_026c2de4;
			uVar5 = *(uint *)(lVar20 + 0x18);
		} while (uVar5 == 0);
		TMPro_TMP_Text.get_bounds(&UStack_120,pTVar9);
		fVar31 = UStack_120.m30;
		fVar30 = UStack_120.m00;
		if (pTVar24.m_TextComponent != null) {
			TMPro_TMP_Text.get_bounds(&UStack_120,pTVar24.m_TextComponent);
			if (0 < (int)uVar5) {
				fVar30 = fVar30 - fVar31;
				uVar18 = 0;
				lVar19 = 0x194;
				fVar31 = (UStack_120.m00 + UStack_120.m30) - fVar30;
				do {
					lVar13 = *(long *)(lVar20 + 0x38);
					if (lVar13 == 0) goto LAB_026c2de4;
					if (*(uint *)(lVar13 + 0x18) <= uVar18) goto LAB_026c2de0;
					if (*(char *)(lVar13 + lVar19) != '\0') {
						lVar16 = *(long *)(lVar20 + 0x60);
						if (lVar16 == 0) goto LAB_026c2de4;
						uVar6 = *(uint *)(lVar13 + lVar19 + -0x13c);
						if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		LAB_026c2de0:
							ThrowIndexOutOfRangeException();
						}
						lVar16 = *(long *)(lVar16 + (long)(int)uVar6 * 0x50 + 0x30);
						if (lVar16 == 0) goto LAB_026c2de4;
						uVar6 = *(uint *)(lVar13 + lVar19 + -0x128);
						if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026c2de0;
						pfVar29 = (float *)(lVar16 + (long)(int)uVar6 * 0xc + 0x20);
						uVar1 = uVar6 + 2;
						if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026c2de0;
						pfVar17 = (float *)(lVar16 + 0x20 + (long)(int)uVar1 * 0xc);
						fVar32 = *pfVar17;
						lVar25 = lVar16 + 0x20 + (long)(int)uVar6 * 0xc;
						fVar43 = *(float *)(lVar13 + lVar19 + -0x48);
						pfVar26 = (float *)(lVar25 + 4);
						fVar39 = *pfVar26;
						fVar40 = (*pfVar29 + fVar32) * 0.5;
						*pfVar29 = *pfVar29 - fVar40;
						*pfVar26 = fVar39 - fVar43;
						uVar2 = uVar6 + 1;
						if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026c2de0;
						lVar13 = lVar16 + (long)(int)uVar2 * 0xc;
						pUVar21 = (lVar13 + 0x20);
						uVar36 = pUVar21.x;
						uVar38 = pUVar21.y;
						pfVar14 = (float *)(lVar13 + 0x28);
						pUVar21.x = (float)uVar36 - fVar40;
						pUVar21.y = (float)uVar38 - fVar43;
						if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026c2de0;
						lVar27 = lVar16 + (long)(int)uVar1 * 0xc;
						pfVar28 = (float *)(lVar27 + 0x24);
						fVar39 = *pfVar28;
						*pfVar17 = fVar32 - fVar40;
						*pfVar28 = fVar39 - fVar43;
						uVar3 = uVar6 + 3;
						if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026c2de0;
						lVar22 = lVar16 + (long)(int)uVar3 * 0xc;
						pUVar23 = (lVar22 + 0x20);
						uVar33 = pUVar23.x;
						uVar35 = pUVar23.y;
						pUVar23.x = (float)uVar33 - fVar40;
						pUVar23.y = (float)uVar35 - fVar43;
						if (pTVar24.VertexCurve == null) goto LAB_026c2de4;
						fVar39 = (fVar40 - fVar30) / fVar31;
						fVar32 = UnityEngine_AnimationCurve.Evaluate(pTVar24.VertexCurve,fVar39);
						if (pTVar24.VertexCurve == null) goto LAB_026c2de4;
						fVar44 = pTVar24.CurveScale;
						fVar39 = fVar39 + 0.0001;
						fVar34 = UnityEngine_AnimationCurve.Evaluate(pTVar24.VertexCurve,fVar39);
						fVar45 = pTVar24.CurveScale;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar32 = fVar32 * fVar44;
						fVar34 = fVar34 * fVar45 - fVar32;
						fVar44 = (fVar30 + fVar31 * fVar39) - fVar40;
						fVar39 = SQRT(fVar44 * fVar44 + fVar34 * fVar34 + 0.0);
						if (fVar39 <= 1e-05) {
							pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar45 = (pUVar15.zeroVector).x;
							fVar37 = (pUVar15.zeroVector).y;
							fVar39 = (pUVar15.zeroVector).z;
						}
						else {
							fVar45 = fVar44 / fVar39;
							fVar37 = fVar34 / fVar39;
							fVar39 = 0.0 / fVar39;
						}
						fVar45 = (float)func_0x05699b20(fVar39 * 0.0 + fVar45 + fVar37 * 0.0);
						fVar39 = fVar45 * 57.29578;
						if (fVar34 - fVar44 * 0.0 <= 0.0) {
							fVar39 = 360.0 - fVar45 * 57.29578;
						}
						auVar8._4_8_ = 0;
						auVar8._0_4_ = fVar39 * 0.017453292;
						q = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar8 << 0x40));
						auVar7._4_8_ = 0;
						auVar7._0_4_ = fVar32;
						UnityEngine_Matrix4x4.TRS(&UStack_120,(UnityEngine_Vector3_o)(auVar7 << 0x20),q, UnityEngine_Vector3.oneVector);
						UStack_e0.m30 = UStack_120.m30;
						UStack_e0.m20 = UStack_120.m20;
						UStack_e0.m10 = UStack_120.m10;
						UStack_e0.m00 = UStack_120.m00;
						UStack_e0.m21 = UStack_120.m21;
						UStack_e0.m31 = UStack_120.m31;
						UStack_e0.m01 = UStack_120.m01;
						UStack_e0.m11 = UStack_120.m11;
						UStack_e0.m22 = UStack_120.m22;
						UStack_e0.m32 = UStack_120.m32;
						UStack_e0.m02 = UStack_120.m02;
						UStack_e0.m12 = UStack_120.m12;
						UStack_e0.m23 = UStack_120.m23;
						UStack_e0.m33 = UStack_120.m33;
						UStack_e0.m03 = UStack_120.m03;
						UStack_e0.m13 = UStack_120.m13;
						if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026c2de0;
						pfVar4 = (float *)(lVar25 + 8);
						UVar46.x = *pfVar29;
						UVar46.y = *pfVar26;
						UVar46.z = *pfVar4;
						UVar46 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,UVar46);
						if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026c2de0;
						*pfVar29 = UVar46.x;
						*pfVar26 = UVar46.y;
						*pfVar4 = UVar46.z;
						if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026c2de0;
						UVar46 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar21);
						if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026c2de0;
						pUVar21.x = UVar46.x;
						*(float *)(lVar13 + 0x24) = UVar46.y;
						*pfVar14 = UVar46.z;
						if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026c2de0;
						pfVar26 = (float *)(lVar27 + 0x28);
						point.x = *pfVar17;
						point.y = *pfVar28;
						point.z = *pfVar26;
						UVar46 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,point);
						if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026c2de0;
						*pfVar17 = UVar46.x;
						*pfVar28 = UVar46.y;
						*pfVar26 = UVar46.z;
						if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026c2de0;
						UVar46 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar23);
						if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026c2de0;
						pUVar23.x = UVar46.x;
						*(float *)(lVar22 + 0x24) = UVar46.y;
						*(float *)(lVar22 + 0x28) = UVar46.z;
						if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026c2de0;
						fVar32 = *pfVar4;
						*(ulong *)pfVar29 = CONCAT44(fVar43 + (float)((ulong)*(undefined8 *)pfVar29 >> 0x20), fVar40 + (float)*(undefined8 *)pfVar29);
						*pfVar4 = fVar32 + 0.0;
						if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026c2de0;
						uVar41 = pUVar21.x;
						uVar42 = pUVar21.y;
						fVar32 = *pfVar14;
						pUVar21.x = fVar40 + (float)uVar41;
						pUVar21.y = fVar43 + (float)uVar42;
						*pfVar14 = fVar32 + 0.0;
						if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026c2de0;
						fVar32 = *pfVar26;
						*(ulong *)pfVar17 = CONCAT44(fVar43 + (float)((ulong)*(undefined8 *)pfVar17 >> 0x20), fVar40 + (float)*(undefined8 *)pfVar17);
						*pfVar26 = fVar32 + 0.0;
						if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026c2de0;
						pUVar23.x = fVar40 + UVar46.x;
						*(float *)(lVar22 + 0x24) = fVar43 + UVar46.y;
						*(float *)(lVar22 + 0x28) = UVar46.z + 0.0;
					}
					uVar18 = uVar18 + 1;
					lVar19 = lVar19 + 0x178;
				} while (uVar5 != uVar18);
			}
			pTVar9 = pTVar24.m_TextComponent;
			if (pTVar9 != null) {
				(*(pTVar9.klass.vtable)._109_UpdateVertexData.methodPtr) (pTVar9,(pTVar9.klass.vtable)._109_UpdateVertexData.method);
				__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_01,0.025);
				this.__2__current = __this_01;
				func_0x026009b8(&this.__2__current,__this_01);
				iVar12 = 2;
		LAB_026c2d88:
				this.__1__state = iVar12;
				return true;
			}
		}
		LAB_026c2de4:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_WarpTextExample_<WarpText>d__8_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class WarpTextExample : MonoBehaviour // TypeDefIndex: 84
{
	// Fields
	private TMP_Text m_TextComponent; // 0x20
	public AnimationCurve VertexCurve; // 0x28
	public float AngleMultiplier; // 0x30
	public float SpeedMultiplier; // 0x34
	public float CurveScale; // 0x38

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TMP_Text_o *pTVar4;
		TMPro_TMP_Text_o **ppTVar5;

		__this_00 = UnityEngine_Component.get_gameObject(this);
		if (__this_00 != null) {
			pTVar4 =  UnityEngine_GameObject.GetComponent<object>(__this_00, Method_UnityEngine_GameObject_GetComponent<TMP_Text>__);
			ppTVar5 = &this.m_TextComponent;
			*ppTVar5 = pTVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppTVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppTVar5 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		pSVar1 = TMPro_Examples_WarpTextExample.WarpText(this,method);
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

	private AnimationCurve CopyAnimationCurve(AnimationCurve curve)
	{
		UnityEngine_AnimationCurve_o *__this_00;
		UnityEngine_Keyframe_array *value;

		__this_00 = func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
		UnityEngine_AnimationCurve.ctor(__this_00);
		if ((curve != null) && (value = UnityEngine_AnimationCurve.get_keys(curve), __this_00 != null)) {
			UnityEngine_AnimationCurve.set_keys(__this_00,value);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WarpTextExample.<WarpText>d__8))]
	private IEnumerator WarpText()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_WarpTextExample_<WarpText>d__8_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_00;
		undefined8 uVar1;
		UnityEngine_Keyframe_o UStack_150;
		UnityEngine_Keyframe_o UStack_130;
		UnityEngine_Keyframe_o UStack_110;
		UnityEngine_Keyframe_o UStack_f0;
		UnityEngine_Keyframe_o UStack_d0;
		UnityEngine_Keyframe_o UStack_b0;
		UnityEngine_Keyframe_o UStack_90;
		UnityEngine_Keyframe_o UStack_70;
		UnityEngine_Keyframe_o UStack_50;

		keys = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,5);
		UStack_50.m_Time = 0.0;
		UStack_50.m_Value = 0.0;
		UStack_50.m_InTangent = 0.0;
		UStack_50.m_OutTangent = 0.0;
		UStack_50.m_OutWeight = 0.0;
		UStack_50.m_WeightedMode = 0;
		UStack_50.m_InWeight = 0.0;
		UnityEngine_Keyframe.ctor(&UStack_50,0.0,0.0);
		if (keys != null) {
			UStack_70._20_8_ = CONCAT44(UStack_50.m_OutWeight,UStack_50.m_InWeight);
			UStack_70.m_InTangent = UStack_50.m_InTangent;
			UStack_70.m_Time = UStack_50.m_Time;
			UStack_70.m_Value = UStack_50.m_Value;
			UStack_70.m_OutTangent = UStack_50.m_OutTangent;
			UStack_70.m_WeightedMode = UStack_50.m_WeightedMode;
			if (*(int *)(keys + 0x18) != 0) {
				*(undefined8 *)(keys + 0x34) = UStack_70._20_8_;
				*(ulong *)(keys + 0x2c) = CONCAT44(UStack_50.m_WeightedMode,UStack_50.m_OutTangent);
				*(ulong *)(keys + 0x28) = CONCAT44(UStack_50.m_OutTangent,UStack_50.m_InTangent);
				*(undefined8 *)(keys + 0x20) = UStack_50._0_8_;
				UStack_90.m_Time = 0.0;
				UStack_90.m_Value = 0.0;
				UStack_90.m_InTangent = 0.0;
				UStack_90.m_OutTangent = 0.0;
				UStack_90.m_OutWeight = 0.0;
				UStack_90.m_WeightedMode = 0;
				UStack_90.m_InWeight = 0.0;
				UnityEngine_Keyframe.ctor(&UStack_90,0.25,2.0);
				UStack_b0._20_8_ = CONCAT44(UStack_90.m_OutWeight,UStack_90.m_InWeight);
				UStack_b0.m_WeightedMode = UStack_90.m_WeightedMode;
				UStack_b0.m_InTangent = UStack_90.m_InTangent;
				UStack_b0.m_OutTangent = UStack_90.m_OutTangent;
				UStack_b0.m_Time = UStack_90.m_Time;
				UStack_b0.m_Value = UStack_90.m_Value;
				if (1 < *(uint *)(keys + 0x18)) {
					*(undefined8 *)(keys + 0x50) = UStack_b0._20_8_;
					*(ulong *)(keys + 0x48) = CONCAT44(UStack_90.m_WeightedMode,UStack_90.m_OutTangent);
					*(ulong *)(keys + 0x44) = CONCAT44(UStack_90.m_OutTangent,UStack_90.m_InTangent);
					*(undefined8 *)(keys + 0x3c) = UStack_90._0_8_;
					UStack_d0.m_Time = 0.0;
					UStack_d0.m_Value = 0.0;
					UStack_d0.m_InTangent = 0.0;
					UStack_d0.m_OutTangent = 0.0;
					UStack_d0.m_OutWeight = 0.0;
					UStack_d0.m_WeightedMode = 0;
					UStack_d0.m_InWeight = 0.0;
					UnityEngine_Keyframe.ctor(&UStack_d0,0.5,0.0);
					UStack_f0._20_8_ = CONCAT44(UStack_d0.m_OutWeight,UStack_d0.m_InWeight);
					UStack_f0.m_WeightedMode = UStack_d0.m_WeightedMode;
					UStack_f0.m_InTangent = UStack_d0.m_InTangent;
					UStack_f0.m_OutTangent = UStack_d0.m_OutTangent;
					UStack_f0.m_Time = UStack_d0.m_Time;
					UStack_f0.m_Value = UStack_d0.m_Value;
					if (2 < *(uint *)(keys + 0x18)) {
						*(undefined8 *)(keys + 0x6c) = UStack_f0._20_8_;
						*(ulong *)(keys + 100) = CONCAT44(UStack_d0.m_WeightedMode,UStack_d0.m_OutTangent);
						*(ulong *)(keys + 0x60) = CONCAT44(UStack_d0.m_OutTangent,UStack_d0.m_InTangent);
						*(undefined8 *)(keys + 0x58) = UStack_d0._0_8_;
						UStack_110.m_Time = 0.0;
						UStack_110.m_Value = 0.0;
						UStack_110.m_InTangent = 0.0;
						UStack_110.m_OutTangent = 0.0;
						UStack_110.m_OutWeight = 0.0;
						UStack_110.m_WeightedMode = 0;
						UStack_110.m_InWeight = 0.0;
						UnityEngine_Keyframe.ctor(&UStack_110,0.75,2.0);
						UStack_130._20_8_ = CONCAT44(UStack_110.m_OutWeight,UStack_110.m_InWeight);
						UStack_130.m_WeightedMode = UStack_110.m_WeightedMode;
						UStack_130.m_InTangent = UStack_110.m_InTangent;
						UStack_130.m_OutTangent = UStack_110.m_OutTangent;
						UStack_130.m_Time = UStack_110.m_Time;
						UStack_130.m_Value = UStack_110.m_Value;
						if (3 < *(uint *)(keys + 0x18)) {
							*(undefined8 *)(keys + 0x88) = UStack_130._20_8_;
							*(ulong *)(keys + 0x80) = CONCAT44(UStack_110.m_WeightedMode,UStack_110.m_OutTangent);
							*(ulong *)(keys + 0x7c) = CONCAT44(UStack_110.m_OutTangent,UStack_110.m_InTangent);
							*(undefined8 *)(keys + 0x74) = UStack_110._0_8_;
							UStack_150.m_Time = 0.0;
							UStack_150.m_Value = 0.0;
							UStack_150.m_InTangent = 0.0;
							UStack_150.m_OutTangent = 0.0;
							UStack_150.m_OutWeight = 0.0;
							UStack_150.m_WeightedMode = 0;
							UStack_150.m_InWeight = 0.0;
							UnityEngine_Keyframe.ctor(&UStack_150,1.0,0.0);
							if (4 < *(uint *)(keys + 0x18)) {
								*(ulong *)(keys + 0xa4) = CONCAT44(UStack_150.m_OutWeight,UStack_150.m_InWeight);
								*(ulong *)(keys + 0x9c) = CONCAT44(UStack_150.m_WeightedMode,UStack_150.m_OutTangent);
								*(ulong *)(keys + 0x98) = CONCAT44(UStack_150.m_OutTangent,UStack_150.m_InTangent);
								*(undefined8 *)(keys + 0x90) = UStack_150._0_8_;
								__this_00 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
								UnityEngine_AnimationCurve.ctor(__this_00,keys);
								this.VertexCurve = __this_00;
								func_0x026009b8(&this.VertexCurve,__this_00);
								uVar1 = NEON_fmov(0x3f800000,4);
								this.AngleMultiplier = (float)(int)uVar1;
								this.SpeedMultiplier = (float)(int)((ulong)uVar1 >> 0x20);
								this.CurveScale = 1.0;
								UnityEngine_MonoBehaviour.ctor(this);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

