// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class SkewTextExample.<WarpText>d__7 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 48
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SkewTextExample <>4__this; // 0x20
	private float <old_CurveScale>5__2; // 0x28
	private float <old_ShearValue>5__3; // 0x2C
	private AnimationCurve <old_curve>5__4; // 0x30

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
		TMPro_Examples_SkewTextExample_o *__this_00;
		UnityEngine_AnimationCurve_o *pUVar9;
		TMPro_TMP_Text_o *pTVar10;
		UnityEngine_Keyframe_array *pUVar11;
		TMPro_TMP_Text_o *extraout_x0;
		MethodInfo *in_x2;
		int iVar12;
		long lVar13;
		float *pfVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		long lVar16;
		float *pfVar17;
		float *pfVar18;
		ulong uVar19;
		long lVar20;
		float *pfVar21;
		UnityEngine_Vector3_o *pUVar22;
		float *pfVar23;
		long lVar24;
		float *pfVar25;
		long lVar26;
		float *pfVar27;
		TMPro_Examples_SkewTextExample_o *pTVar28;
		float *pfVar29;
		long lVar30;
		UnityEngine_Vector3_o *pUVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		UnityEngine_Quaternion_o q;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Vector3_o point;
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
		iVar12 = this.__1__state;
		pTVar28 = this.__4__this;
		if ((iVar12 == 2) || (iVar12 == 1)) {
			this.__1__state = -1;
		}
		else {
			if (iVar12 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pTVar28 == null) || (pTVar28.VertexCurve == null)) goto LAB_026b75f4;
			UnityEngine_AnimationCurve.set_preWrapMode(pTVar28.VertexCurve,1);
			if (pTVar28.VertexCurve == null) goto LAB_026b75f4;
			UnityEngine_AnimationCurve.set_postWrapMode(pTVar28.VertexCurve,1);
			if (pTVar28.m_TextComponent == null) goto LAB_026b75f4;
			in_x2 = 0x0;
			TMPro_TMP_Text.set_havePropertiesChanged(pTVar28.m_TextComponent,true);
			fVar32 = pTVar28.CurveScale * 10.0;
			pTVar28.CurveScale = fVar32;
			this._old_CurveScale_5__2 = fVar32;
			this._old_ShearValue_5__3 = pTVar28.ShearAmount;
			pUVar9 = TMPro_Examples_SkewTextExample.CopyAnimationCurve(__this_00,pTVar28.VertexCurve,in_x2);
			this._old_curve_5__4 = pUVar9;
			func_0x026009b8();
		}
		if (pTVar28 != null) {
			pTVar10 = pTVar28.m_TextComponent;
			do {
				if (pTVar10 == null) goto LAB_026b75f4;
				if ((*(char *)&pTVar10.m_marginLeft == '\0') && (this._old_CurveScale_5__2 == pTVar28.CurveScale)) {
					pUVar9 = this._old_curve_5__4;
					if ((pUVar9 == null) || (pUVar11 = UnityEngine_AnimationCurve.get_keys(pUVar9), pUVar11 == null)) goto LAB_026b75f4;
					if (*(uint *)(pUVar11 + 0x18) < 2) goto LAB_026b75f0;
					fVar32 = UnityEngine_Keyframe.get_value((pUVar11 + 0x3c));
					if ((pTVar28.VertexCurve == null) || (pUVar11 = UnityEngine_AnimationCurve.get_keys(pTVar28.VertexCurve), pUVar11 == null)) goto LAB_026b75f4;
					if (*(uint *)(pUVar11 + 0x18) < 2) goto LAB_026b75f0;
					fVar43 = UnityEngine_Keyframe.get_value((pUVar11 + 0x3c));
					pTVar10 = extraout_x0;
					if ((fVar32 == fVar43) && (this._old_ShearValue_5__3 == pTVar28.ShearAmount)) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar12 = 1;
						goto LAB_026b75b0;
					}
				}
				this._old_CurveScale_5__2 = pTVar28.CurveScale;
				pUVar9 = TMPro_Examples_SkewTextExample.CopyAnimationCurve(pTVar10,pTVar28.VertexCurve,in_x2);
				this._old_curve_5__4 = pUVar9;
				func_0x026009b8(&this._old_curve_5__4,pUVar9);
				this._old_ShearValue_5__3 = pTVar28.ShearAmount;
				pTVar10 = pTVar28.m_TextComponent;
				if (pTVar10 == null) goto LAB_026b75f4;
				in_x2 = 0x0;
				(*(pTVar10.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar10,0,0,(pTVar10.klass.vtable)._106_ForceMeshUpdate.method);
				pTVar10 = pTVar28.m_TextComponent;
				if ((pTVar10 == null) || (lVar24 = *(long *)&(pTVar10.m_margin).z, lVar24 == 0)) goto LAB_026b75f4;
				uVar5 = *(uint *)(lVar24 + 0x18);
			} while (uVar5 == 0);
			TMPro_TMP_Text.get_bounds(&UStack_120,pTVar10);
			fVar43 = UStack_120.m30;
			fVar32 = UStack_120.m00;
			if (pTVar28.m_TextComponent != null) {
				TMPro_TMP_Text.get_bounds(&UStack_120,pTVar28.m_TextComponent);
				if (0 < (int)uVar5) {
					fVar32 = fVar32 - fVar43;
					uVar19 = 0;
					lVar20 = 0x194;
					fVar43 = (UStack_120.m00 + UStack_120.m30) - fVar32;
					do {
						lVar13 = *(long *)(lVar24 + 0x38);
						if (lVar13 == 0) goto LAB_026b75f4;
						if (*(uint *)(lVar13 + 0x18) <= uVar19) goto LAB_026b75f0;
						if (*(char *)(lVar13 + lVar20) != '\0') {
							lVar16 = *(long *)(lVar24 + 0x60);
							if (lVar16 == 0) goto LAB_026b75f4;
							uVar6 = *(uint *)(lVar13 + lVar20 + -0x13c);
							if (*(uint *)(lVar16 + 0x18) <= uVar6) {
		LAB_026b75f0:
								ThrowIndexOutOfRangeException();
							}
							lVar16 = *(long *)(lVar16 + (long)(int)uVar6 * 0x50 + 0x30);
							if (lVar16 == 0) goto LAB_026b75f4;
							uVar6 = *(uint *)(lVar13 + lVar20 + -0x128);
							if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026b75f0;
							pfVar18 = (float *)(lVar16 + (long)(int)uVar6 * 0xc + 0x20);
							uVar1 = uVar6 + 2;
							if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026b75f0;
							pfVar17 = (float *)(lVar16 + 0x20 + (long)(int)uVar1 * 0xc);
							fVar41 = *pfVar17;
							lVar26 = lVar16 + 0x20 + (long)(int)uVar6 * 0xc;
							fVar50 = *(float *)(lVar13 + lVar20 + -0x48);
							pfVar27 = (float *)(lVar26 + 4);
							fVar33 = *pfVar27;
							fVar51 = (*pfVar18 + fVar41) * 0.5;
							fVar34 = *pfVar18 - fVar51;
							*pfVar18 = fVar34;
							*pfVar27 = fVar33 - fVar50;
							uVar2 = uVar6 + 1;
							if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026b75f0;
							lVar13 = lVar16 + (long)(int)uVar2 * 0xc;
							pUVar22 = (lVar13 + 0x20);
							pfVar25 = (float *)(lVar13 + 0x24);
							fVar40 = *pfVar25;
							pfVar14 = (float *)(lVar13 + 0x28);
							fVar37 = *pfVar14;
							fVar36 = pUVar22.x - fVar51;
							pUVar22.x = fVar36;
							*pfVar25 = fVar40 - fVar50;
							if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026b75f0;
							lVar13 = lVar16 + (long)(int)uVar1 * 0xc;
							pfVar29 = (float *)(lVar13 + 0x28);
							fVar35 = *pfVar29;
							fVar41 = fVar41 - fVar51;
							uVar3 = uVar6 + 3;
							pfVar23 = (float *)(lVar13 + 0x24);
							fVar42 = *pfVar23;
							*pfVar17 = fVar41;
							*pfVar23 = fVar42 - fVar50;
							if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026b75f0;
							lVar30 = lVar16 + (long)(int)uVar3 * 0xc;
							pUVar31 = (lVar30 + 0x20);
							pfVar21 = (float *)(lVar30 + 0x24);
							fVar45 = *pfVar21;
							fVar44 = pUVar31.x - fVar51;
							pUVar31.x = fVar44;
							*pfVar21 = fVar45 - fVar50;
							lVar13 = *(long *)(lVar24 + 0x38);
							if (lVar13 == 0) goto LAB_026b75f4;
							if ((*(uint *)(lVar13 + 0x18) <= uVar19) || (*(uint *)(lVar16 + 0x18) <= uVar6)) goto LAB_026b75f0;
							lVar13 = lVar13 + lVar20;
							fVar48 = *(float *)(lVar13 + -0x48);
							fVar49 = *(float *)(lVar13 + -0x68);
							fVar47 = pTVar28.ShearAmount * 0.01;
							fVar46 = (fVar48 - *(float *)(lVar13 + -0x5c)) * -fVar47;
							*pfVar18 = fVar34 + fVar46;
							*pfVar27 = fVar33 - fVar50;
							if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026b75f0;
							fVar47 = fVar47 * (fVar49 - fVar48);
							pUVar22.x = fVar36 + fVar47;
							*pfVar25 = (fVar40 - fVar50) + 0.0;
							*pfVar14 = fVar37 + 0.0;
							if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026b75f0;
							*pfVar17 = fVar41 + fVar47;
							*pfVar23 = (fVar42 - fVar50) + 0.0;
							*pfVar29 = fVar35 + 0.0;
							if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026b75f0;
							pUVar31.x = fVar44 + fVar46;
							*pfVar21 = fVar45 - fVar50;
							if (pTVar28.VertexCurve == null) goto LAB_026b75f4;
							fVar34 = (fVar51 - fVar32) / fVar43;
							fVar33 = UnityEngine_AnimationCurve.Evaluate(pTVar28.VertexCurve,fVar34);
							if (pTVar28.VertexCurve == null) goto LAB_026b75f4;
							fVar36 = pTVar28.CurveScale;
							fVar34 = fVar34 + 0.0001;
							fVar41 = UnityEngine_AnimationCurve.Evaluate(pTVar28.VertexCurve,fVar34);
							fVar37 = pTVar28.CurveScale;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar33 = fVar33 * fVar36;
							fVar41 = fVar41 * fVar37 - fVar33;
							fVar36 = (fVar32 + fVar43 * fVar34) - fVar51;
							fVar34 = SQRT(fVar36 * fVar36 + fVar41 * fVar41 + 0.0);
							if (fVar34 <= 1e-05) {
								pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar37 = (pUVar15.zeroVector).x;
								fVar40 = (pUVar15.zeroVector).y;
								fVar34 = (pUVar15.zeroVector).z;
							}
							else {
								fVar37 = fVar36 / fVar34;
								fVar40 = fVar41 / fVar34;
								fVar34 = 0.0 / fVar34;
							}
							fVar37 = (float)func_0x05699b20(fVar34 * 0.0 + fVar37 + fVar40 * 0.0);
							fVar34 = fVar37 * 57.29578;
							if (fVar41 - fVar36 * 0.0 <= 0.0) {
								fVar34 = 360.0 - fVar37 * 57.29578;
							}
							auVar8._4_8_ = 0;
							auVar8._0_4_ = fVar34 * 0.017453292;
							q = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar8 << 0x40));
							auVar7._4_8_ = 0;
							auVar7._0_4_ = fVar33;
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
							if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026b75f0;
							pfVar4 = (float *)(lVar26 + 8);
							UVar52.y = *pfVar27;
							UVar52.z = *pfVar4;
							UVar52.x = *pfVar18;
							UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,UVar52);
							if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026b75f0;
							*pfVar18 = UVar52.x;
							*pfVar27 = UVar52.y;
							*pfVar4 = UVar52.z;
							if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026b75f0;
							UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar22);
							if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026b75f0;
							pUVar22.x = UVar52.x;
							*pfVar25 = UVar52.y;
							*pfVar14 = UVar52.z;
							if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026b75f0;
							point.x = *pfVar17;
							point.y = *pfVar23;
							point.z = *pfVar29;
							UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,point);
							if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026b75f0;
							*pfVar17 = UVar52.x;
							*pfVar23 = UVar52.y;
							*pfVar29 = UVar52.z;
							if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026b75f0;
							UVar52 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar31);
							if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026b75f0;
							pUVar31.x = UVar52.x;
							*pfVar21 = UVar52.y;
							*(float *)(lVar30 + 0x28) = UVar52.z;
							if (*(uint *)(lVar16 + 0x18) <= uVar6) goto LAB_026b75f0;
							fVar33 = *pfVar4;
							*(ulong *)pfVar18 = CONCAT44(fVar50 + (float)((ulong)*(undefined8 *)pfVar18 >> 0x20), fVar51 + (float)*(undefined8 *)pfVar18);
							*pfVar4 = fVar33 + 0.0;
							if (*(uint *)(lVar16 + 0x18) <= uVar2) goto LAB_026b75f0;
							uVar38 = pUVar22.x;
							uVar39 = pUVar22.y;
							fVar33 = *pfVar14;
							pUVar22.x = fVar51 + (float)uVar38;
							pUVar22.y = fVar50 + (float)uVar39;
							*pfVar14 = fVar33 + 0.0;
							if (*(uint *)(lVar16 + 0x18) <= uVar1) goto LAB_026b75f0;
							fVar33 = *pfVar29;
							*(ulong *)pfVar17 = CONCAT44(fVar50 + (float)((ulong)*(undefined8 *)pfVar17 >> 0x20), fVar51 + (float)*(undefined8 *)pfVar17);
							*pfVar29 = fVar33 + 0.0;
							if (*(uint *)(lVar16 + 0x18) <= uVar3) goto LAB_026b75f0;
							pUVar31.x = fVar51 + UVar52.x;
							*pfVar21 = fVar50 + UVar52.y;
							*(float *)(lVar30 + 0x28) = UVar52.z + 0.0;
						}
						uVar19 = uVar19 + 1;
						lVar20 = lVar20 + 0x178;
					} while (uVar5 != uVar19);
				}
				pTVar10 = pTVar28.m_TextComponent;
				if (pTVar10 != null) {
					(*(pTVar10.klass.vtable)._109_UpdateVertexData.methodPtr) (pTVar10,(pTVar10.klass.vtable)._109_UpdateVertexData.method);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 2;
		LAB_026b75b0:
					this.__1__state = iVar12;
					return true;
				}
			}
		}
		LAB_026b75f4:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_SkewTextExample_<WarpText>d__7_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class SkewTextExample : MonoBehaviour // TypeDefIndex: 49
{
	// Fields
	private TMP_Text m_TextComponent; // 0x20
	public AnimationCurve VertexCurve; // 0x28
	public float CurveScale; // 0x30
	public float ShearAmount; // 0x34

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

		pSVar1 = TMPro_Examples_SkewTextExample.WarpText(this,method);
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

	[IteratorStateMachine(typeof(SkewTextExample.<WarpText>d__7))]
	private IEnumerator WarpText()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_SkewTextExample_<WarpText>d__7_TypeInfo,method);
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
								this.CurveScale = (float)(int)uVar1;
								this.ShearAmount = (float)(int)((ulong)uVar1 >> 0x20);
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

