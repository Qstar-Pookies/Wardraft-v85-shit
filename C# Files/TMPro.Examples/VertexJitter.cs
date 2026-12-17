// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct VertexJitter.VertexAnim // TypeDefIndex: 73
{
	// Fields
	public float angleRange; // 0x0
	public float angle; // 0x4
	public float speed; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class VertexJitter.<AnimateVertexColors>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 74
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VertexJitter <>4__this; // 0x20
	private TMP_TextInfo <textInfo>5__2; // 0x28
	private int <loopCount>5__3; // 0x30
	private VertexJitter.VertexAnim[] <vertexAnim>5__4; // 0x38
	private TMP_MeshInfo[] <cachedMeshInfo>5__5; // 0x40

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
		float *pfVar3;
		uint uVar4;
		uint uVar5;
		undefined1 auVar6 [12];
		TMPro_TMP_Text_o *pTVar7;
		TMPro_Examples_VertexJitter_VertexAnim_array *pTVar8;
		TMPro_TMP_MeshInfo_array *pTVar9;
		UnityEngine_Mesh_o *__this_00;
		Il2CppObject *pIVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar11;
		TMPro_TMP_TextInfo_o *pTVar12;
		float *pfVar13;
		TMPro_TMP_CharacterInfo_array *pTVar14;
		UnityEngine_Vector3_array *pUVar15;
		UnityEngine_Vector3_o *pUVar16;
		long lVar17;
		long lVar18;
		float *pfVar19;
		uint uVar20;
		TMPro_TMP_TextInfo_o **ppTVar21;
		UnityEngine_Vector3_array *pUVar22;
		TMPro_Examples_VertexJitter_o *pTVar23;
		TMPro_Examples_VertexJitter_VertexAnim_array **ppTVar24;
		float *pfVar25;
		ulong uVar26;
		UnityEngine_Vector3_o *pUVar27;
		UnityEngine_Vector3_o *pUVar28;
		float *pfVar29;
		UnityEngine_Vector3_o *pUVar30;
		float fVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		float fVar44;
		undefined4 uVar45;
		float fVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		UnityEngine_Vector3_o UVar56;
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
		iVar11 = this.__1__state;
		pTVar23 = this.__4__this;
		if ((iVar11 == 2) || (iVar11 == 1)) {
			this.__1__state = -1;
		}
		else {
			if (iVar11 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pTVar23 == null) || (pTVar7 = pTVar23.m_TextComponent, pTVar7 == null)) goto LAB_026bf018;
			(*(pTVar7.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar7,0,0,(pTVar7.klass.vtable)._106_ForceMeshUpdate.method);
			if (pTVar23.m_TextComponent == null) goto LAB_026bf018;
			ppTVar21 = &this._textInfo_5__2;
			*ppTVar21 = *(TMPro_TMP_TextInfo_o **)&(pTVar23.m_TextComponent.m_margin).z;
			func_0x026009b8(ppTVar21);
			this._loopCount_5__3 = 0;
			pTVar23.hasTextChanged = true;
			pTVar8 =  func_0x02600adc(TMPro_Examples_VertexJitter_VertexAnim___TypeInfo,0x400);
			ppTVar24 = &this._vertexAnim_5__4;
			*ppTVar24 = pTVar8;
			func_0x026009b8(ppTVar24,pTVar8);
			uVar26 = 0;
			lVar17 = 0;
			do {
				pTVar8 = *ppTVar24;
				if (pTVar8 == null) goto LAB_026bf018;
				fVar31 = UnityEngine_Random.Range(10.0,25.0);
				if ((uint)pTVar8.Length <= uVar26) goto LAB_026bf0d8;
				*(float *)((long)&pTVar8[0].angleRange + lVar17) = fVar31;
				pTVar8 = *ppTVar24;
				if (pTVar8 == null) goto LAB_026bf018;
				fVar31 = UnityEngine_Random.Range(1.0,3.0);
				if ((uint)pTVar8.Length <= uVar26) goto LAB_026bf0d8;
				uVar26 = uVar26 + 1;
				*(float *)((long)&pTVar8[0].speed + lVar17) = fVar31;
				lVar17 = lVar17 + 0xc;
			} while (uVar26 != 0x400);
			if (*ppTVar21 == null) goto LAB_026bf018;
			pTVar9 = TMPro_TMP_TextInfo.CopyMeshInfoVertexData(*ppTVar21);
			this._cachedMeshInfo_5__5 = pTVar9;
			func_0x026009b8();
			method = extraout_x1_00;
		}
		if (pTVar23 != null) {
			if (pTVar23.hasTextChanged != false) {
				if (this._textInfo_5__2 == null) goto LAB_026bf018;
				pTVar9 = TMPro_TMP_TextInfo.CopyMeshInfoVertexData(this._textInfo_5__2);
				this._cachedMeshInfo_5__5 = pTVar9;
				func_0x026009b8();
				pTVar23.hasTextChanged = false;
				method = extraout_x1_01;
			}
			pTVar12 = this._textInfo_5__2;
			if (pTVar12 != null) {
				uVar20 = pTVar12.characterCount;
				if (uVar20 == 0) {
					pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
					UnityEngine_WaitForSeconds.ctor(pIVar10,0.25);
					this.__2__current = pIVar10;
					func_0x026009b8(&this.__2__current,pIVar10);
					iVar11 = 1;
		LAB_026bf098:
					this.__1__state = iVar11;
					return true;
				}
				if (0 < (int)uVar20) {
					uVar26 = 0;
					lVar17 = 0x20;
					lVar18 = 0x194;
					do {
						if ((pTVar12 == null) || (pTVar14 = pTVar12.characterInfo, pTVar14 == null)) goto LAB_026bf018;
						if ((uint)pTVar14.Length <= uVar26) goto LAB_026bf0d8;
						if (*(char *)((long)pTVar14.m_Items + lVar18 + -0x20) != '\0') {
							pTVar8 = this._vertexAnim_5__4;
							if (pTVar8 == null) goto LAB_026bf018;
							if ((uint)pTVar8.Length <= uVar26) goto LAB_026bf0d8;
							pTVar9 = this._cachedMeshInfo_5__5;
							if (pTVar9 == null) goto LAB_026bf018;
							uVar4 = *(uint *)((long)pTVar14 + lVar18 + -0x13c);
							if ((uint)pTVar9.Length <= uVar4) goto LAB_026bf0d8;
							pUVar15 = pTVar9[(int)uVar4].vertices;
							if (pUVar15 == null) goto LAB_026bf018;
							uVar5 = *(uint *)((long)pTVar14 + lVar18 + -0x128);
							uVar2 = (uint)pUVar15.Length;
							if ((uVar2 <= uVar5) || (uVar1 = uVar5 + 2, uVar2 <= uVar1)) goto LAB_026bf0d8;
							pfVar25 = (float *)((long)pTVar8.m_Items + lVar17 + -0x20);
							fVar54 = *pfVar25;
							fVar53 = pfVar25[2];
							uVar40 = pUVar15[(int)uVar5].x;
							uVar42 = pUVar15[(int)uVar5].y;
							fVar31 = pUVar15[(int)uVar5].z;
							pUVar16 = pUVar15.m_Items + (int)uVar1;
							uVar43 = pUVar16.x;
							uVar45 = pUVar16.y;
							pTVar9 = pTVar12.meshInfo;
							if (pTVar9 == null) goto LAB_026bf018;
							if ((uint)pTVar9.Length <= uVar4) goto LAB_026bf0d8;
							pUVar22 = pTVar9[(int)uVar4].vertices;
							if (pUVar22 == null) goto LAB_026bf018;
							if ((uint)pUVar22.Length <= uVar5) goto LAB_026bf0d8;
							fVar44 = ((float)uVar40 + (float)uVar43) * 0.5;
							fVar46 = ((float)uVar42 + (float)uVar45) * 0.5;
							pUVar30 = pUVar22.m_Items + (int)uVar5;
							pUVar30.x = (float)uVar40 - fVar44;
							pUVar30.y = (float)uVar42 - fVar46;
							pfVar25 = &pUVar22[(int)uVar5].z;
							*pfVar25 = fVar31;
							uVar4 = uVar5 + 1;
							if (((uint)pUVar15.Length <= uVar4) || ((uint)pUVar22.Length <= uVar4)) goto LAB_026bf0d8;
							uVar32 = pUVar15[(int)uVar4].x;
							uVar37 = pUVar15[(int)uVar4].y;
							fVar31 = pUVar15[(int)uVar4].z;
							pUVar27 = pUVar22.m_Items + (int)uVar4;
							pUVar27.x = (float)uVar32 - fVar44;
							pUVar27.y = (float)uVar37 - fVar46;
							pfVar19 = &pUVar22[(int)uVar4].z;
							*pfVar19 = fVar31;
							if (((uint)pUVar15.Length <= uVar1) || ((uint)pUVar22.Length <= uVar1)) goto LAB_026bf0d8;
							uVar33 = pUVar16.x;
							uVar38 = pUVar16.y;
							fVar31 = pUVar15[(int)uVar1].z;
							pUVar16 = pUVar22.m_Items + (int)uVar1;
							pUVar16.x = (float)uVar33 - fVar44;
							pUVar16.y = (float)uVar38 - fVar46;
							pfVar29 = &pUVar22[(int)uVar1].z;
							*pfVar29 = fVar31;
							uVar2 = uVar5 + 3;
							if (((uint)pUVar15.Length <= uVar2) || ((uint)pUVar22.Length <= uVar2)) goto LAB_026bf0d8;
							uVar34 = pUVar15[(int)uVar2].x;
							uVar39 = pUVar15[(int)uVar2].y;
							fVar31 = pUVar15[(int)uVar2].z;
							pUVar28 = pUVar22.m_Items + (int)uVar2;
							pUVar28.x = (float)uVar34 - fVar44;
							pUVar28.y = (float)uVar39 - fVar46;
							pfVar13 = &pUVar22[(int)uVar2].z;
							*pfVar13 = fVar31;
							fVar31 = fVar53 * ((float)this._loopCount_5__3 / 25.0);
							fVar41 = (float)(int)(fVar31 * 0.5);
							fVar31 = fVar31 - (fVar41 + fVar41);
							fVar41 = fVar31 + -1.0;
							if (fVar31 < 0.0) {
								fVar41 = -1.0;
							}
							fVar41 = 1.0 - ABS(fVar41);
							fVar31 = fVar41;
							if (1.0 < fVar41) {
								fVar31 = 1.0;
							}
							if (fVar41 < 0.0) {
								fVar31 = 0.0;
							}
							fVar41 = UnityEngine_Random.Range(-0.25,0.25);
							fVar35 = UnityEngine_Random.Range(-0.25,0.25);
							fVar55 = pTVar23.CurveScale;
							fVar36 = UnityEngine_Random.Range(-5.0,5.0);
							auVar6._4_8_ = 0;
							auVar6._0_4_ = fVar36 * pTVar23.AngleMultiplier * 0.017453292;
							q = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar6 << 0x40));
							UVar56.x = fVar41 * fVar55;
							UVar56.y = fVar35 * fVar55;
							UVar56.z = fVar55 * 0.0;
							UnityEngine_Matrix4x4.TRS(&UStack_120,UVar56,q,UnityEngine_Vector3.oneVector);
							UStack_e0.m20 = UStack_120.m20;
							UStack_e0.m30 = UStack_120.m30;
							UStack_e0.m00 = UStack_120.m00;
							UStack_e0.m10 = UStack_120.m10;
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
							if ((uint)pUVar22.Length <= uVar5) goto LAB_026bf0d8;
							UVar56 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar30);
							if ((uint)pUVar22.Length <= uVar5) goto LAB_026bf0d8;
							pUVar30.x = UVar56.x;
							pUVar22[(int)uVar5].y = UVar56.y;
							*pfVar25 = UVar56.z;
							if ((uint)pUVar22.Length <= uVar4) goto LAB_026bf0d8;
							UVar56 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar27);
							if ((uint)pUVar22.Length <= uVar4) goto LAB_026bf0d8;
							pUVar27.x = UVar56.x;
							pUVar22[(int)uVar4].y = UVar56.y;
							*pfVar19 = UVar56.z;
							if ((uint)pUVar22.Length <= uVar1) goto LAB_026bf0d8;
							UVar56 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar16);
							if ((uint)pUVar22.Length <= uVar1) goto LAB_026bf0d8;
							pUVar16.x = UVar56.x;
							pUVar22[(int)uVar1].y = UVar56.y;
							*pfVar29 = UVar56.z;
							if ((uint)pUVar22.Length <= uVar2) goto LAB_026bf0d8;
							pfVar3 = &pUVar22[(int)uVar2].y;
							UVar56 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar28);
							if ((uint)pUVar22.Length <= uVar2) goto LAB_026bf0d8;
							pUVar28.x = UVar56.x;
							*pfVar3 = UVar56.y;
							*pfVar13 = UVar56.z;
							if ((uint)pUVar22.Length <= uVar5) goto LAB_026bf0d8;
							uVar47 = pUVar30.x;
							uVar50 = pUVar30.y;
							fVar41 = *pfVar25;
							pUVar30.x = fVar44 + (float)uVar47;
							pUVar30.y = fVar46 + (float)uVar50;
							*pfVar25 = fVar41 + 0.0;
							if ((uint)pUVar22.Length <= uVar4) goto LAB_026bf0d8;
							uVar48 = pUVar27.x;
							uVar51 = pUVar27.y;
							fVar41 = *pfVar19;
							pUVar27.x = fVar44 + (float)uVar48;
							pUVar27.y = fVar46 + (float)uVar51;
							*pfVar19 = fVar41 + 0.0;
							if ((uint)pUVar22.Length <= uVar1) goto LAB_026bf0d8;
							uVar49 = pUVar16.x;
							uVar52 = pUVar16.y;
							fVar41 = *pfVar29;
							pUVar16.x = fVar44 + (float)uVar49;
							pUVar16.y = fVar46 + (float)uVar52;
							*pfVar29 = fVar41 + 0.0;
							if ((uint)pUVar22.Length <= uVar2) goto LAB_026bf0d8;
							pUVar28.x = fVar44 + UVar56.x;
							*pfVar3 = fVar46 + UVar56.y;
							*pfVar13 = UVar56.z + 0.0;
							pTVar8 = this._vertexAnim_5__4;
							if (pTVar8 == null) goto LAB_026bf018;
							if ((uint)pTVar8.Length <= uVar26) goto LAB_026bf0d8;
							fVar31 = fVar31 * fVar31 * 3.0 - fVar31 * fVar31 * (fVar31 + fVar31);
							pfVar25 = (float *)((long)pTVar8.m_Items + lVar17 + -0x20);
							*pfVar25 = fVar54;
							pfVar25[1] = fVar54 * fVar31 - fVar54 * (1.0 - fVar31);
							pfVar25[2] = fVar53;
						}
						pTVar12 = this._textInfo_5__2;
						uVar26 = uVar26 + 1;
						lVar17 = lVar17 + 0xc;
						lVar18 = lVar18 + 0x178;
					} while (uVar20 != uVar26);
					if (pTVar12 == null) goto LAB_026bf018;
				}
				lVar17 = 0;
				uVar20 = 0;
				while (pTVar9 = pTVar12.meshInfo, pTVar9 != null) {
					uVar4 = (uint)pTVar9.Length;
					if ((int)uVar4 <= (int)uVar20) {
						this._loopCount_5__3 = this._loopCount_5__3 + 1;
						pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar10,0.1);
						this.__2__current = pIVar10;
						func_0x026009b8(&this.__2__current,pIVar10);
						iVar11 = 2;
						goto LAB_026bf098;
					}
					if (uVar4 <= uVar20) {
		LAB_026bf0d8:
						ThrowIndexOutOfRangeException();
					}
					__this_00 = *(UnityEngine_Mesh_o **)((long)&pTVar9[0].mesh + lVar17);
					if (__this_00 == null) break;
					UnityEngine_Mesh.set_vertices(__this_00, *(UnityEngine_Vector3_array **)((long)&pTVar9[0].vertices + lVar17));
					if ((this._textInfo_5__2 == null) || (pTVar9 = this._textInfo_5__2.meshInfo, pTVar9 == null)) break;
					if ((uint)pTVar9.Length <= uVar20) goto LAB_026bf0d8;
					pTVar7 = pTVar23.m_TextComponent;
					if (pTVar7 == null) break;
					(*(pTVar7.klass.vtable)._107_UpdateGeometry.methodPtr) (pTVar7,*(undefined8 *)((long)&pTVar9[0].mesh + lVar17),uVar20, (pTVar7.klass.vtable)._107_UpdateGeometry.method);
					pTVar12 = this._textInfo_5__2;
					uVar20 = uVar20 + 1;
					lVar17 = lVar17 + 0x50;
					if (pTVar12 == null) break;
				}
			}
		}
		LAB_026bf018:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_VertexJitter_<AnimateVertexColors>d__11_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class VertexJitter : MonoBehaviour // TypeDefIndex: 75
{
	// Fields
	public float AngleMultiplier; // 0x20
	public float SpeedMultiplier; // 0x24
	public float CurveScale; // 0x28
	private TMP_Text m_TextComponent; // 0x30
	private bool hasTextChanged; // 0x38

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		TMPro_TMP_Text_o *pTVar4;
		TMPro_TMP_Text_o **ppTVar5;

		pTVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<TMP_Text>__);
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

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		System_Action_object__o *__this_00;
		undefined8 *puVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		long lVar7;
		long lVar8;
		uint uVar9;
		long lVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		uint uVar15;
		TMPro_FastAction_Object__o *pTVar16;
		long lVar17;
		long *plVar18;
		long lVar19;
		int *piVar20;
		int iVar21;

		if ((TMPro_TMPro_EventManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(TMPro_TMPro_EventManager_TypeInfo,method);
		}
		pTVar16 = TMPro_TMPro_EventManager.TEXT_CHANGED_EVENT;
		__this_00 = func_0x02600c80(System_Action<Object>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexJitter_ON_TEXT_CHANGED__, 0x0);
		pMVar2 = Method_TMPro_FastAction<Object>_Add__;
		if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar16 + 0x18) == null) {
		LAB_045ec030:
			ThrowNullReferenceException();
		}
		bVar3 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar16 + 0x18), __this_00, *(MethodInfo_4229CF8 **) (*(long *)(*(long *)(Method_TMPro_FastAction<Object>_Add__ + 0x20) + 0xc0) + 0x18));
		if (bVar3) {
			return;
		}
		if (*(long *)(pTVar16 + 0x10) == 0) goto LAB_045ec030;
		lVar17 = *(long *)(pTVar16 + 0x18);
		uVar6 = FUN_034aa6e8(*(long *)(pTVar16 + 0x10),__this_00, *(undefined8 *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x28));
		if (lVar17 == 0) goto LAB_045ec030;
		lVar8 = *(long *)(*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x38) + 0x20) + 0xc0) + 0x100);
		if (__this_00 == null) {
			FUN_04b6142c(5);
		}
		*(int *)(lVar17 + 0x2c) = *(int *)(lVar17 + 0x2c) + 1;
		if (*(long *)(lVar17 + 0x10) == 0) {
			FUN_0432a4a8(lVar17,0,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x10));
		}
		plVar18 = *(long **)(lVar17 + 0x30);
		lVar19 = *(long *)(lVar17 + 0x18);
		if (plVar18 == (long *)0x0) {
			if (__this_00 == null) goto LAB_0432a9fc;
			uVar4 = (**(code **)(__this_00.klass + 0x158)) (__this_00,*(undefined8 *)(__this_00.klass + 0x160));
		}
		else {
			lVar7 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4(lVar7);
			}
			lVar10 = *plVar18;
			uVar13 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar13 != 0) {
				piVar20 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(long *)(piVar20 + -2) == lVar7) {
						puVar5 = (undefined8 *)(lVar10 + (long)(*piVar20 + 1) * 0x10 + 0x138);
						goto LAB_0432a680;
					}
					uVar13 = uVar13 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar13 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar18,lVar7,1);
		LAB_0432a680:
			uVar4 = (*(code *)*puVar5)(plVar18,__this_00,puVar5[1]);
		}
		lVar7 = *(long *)(lVar17 + 0x10);
		if (lVar7 == 0) goto LAB_0432a9fc;
		uVar15 = *(uint *)(lVar7 + 0x18);
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar15 != 0) {
			iVar21 = (int)uVar4 / (int)uVar15;
		}
		uVar9 = uVar4 - iVar21 * uVar15;
		if (uVar9 < uVar15) {
			piVar20 = (int *)(lVar7 + (ulong)uVar9 * 4 + 0x20);
			uVar15 = *piVar20 - 1;
			if (plVar18 == (long *)0x0) {
				plVar18 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x18));
				if (lVar19 == 0) goto LAB_0432a9fc;
				uVar11 = *(undefined8 *)(lVar19 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar15 < uVar9) {
					iVar21 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar15;
						if (*(uint *)(lVar19 + (long)(int)uVar15 * 0x18 + 0x20) == uVar4) {
							if (plVar18 == (long *)0x0) goto LAB_0432a9fc;
							uVar13 = (**(code **)(*plVar18 + 0x1b8)) (plVar18,*(undefined8 *)(lVar19 + lVar7 * 0x18 + 0x28),__this_00, *(undefined8 *)(*plVar18 + 0x1c0));
							if ((uVar13 & 1) != 0) {
								if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
								puVar5 = (undefined8 *)(lVar19 + lVar7 * 0x18 + 0x30);
								*puVar5 = uVar6;
								goto LAB_0432a9dc;
							}
							uVar9 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar9 <= uVar15) goto LAB_0432a9f8;
						uVar15 = *(uint *)(lVar19 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar15 < uVar9);
				}
			}
			else {
				if (lVar19 == 0) goto LAB_0432a9fc;
				uVar11 = *(undefined8 *)(lVar19 + 0x18);
				uVar9 = (uint)uVar11;
				if (uVar15 < uVar9) {
					iVar21 = 0;
					do {
						uVar9 = (uint)uVar11;
						lVar7 = (long)(int)uVar15;
						if (*(uint *)(lVar19 + (long)(int)uVar15 * 0x18 + 0x20) == uVar4) {
							lVar10 = *(long *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 8);
							uVar11 = *(undefined8 *)(lVar19 + lVar7 * 0x18 + 0x28);
							if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
								lVar10 = func_0x025e34b4(lVar10);
							}
							lVar12 = *plVar18;
							uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar13 != 0) {
								piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(long *)(piVar14 + -2) == lVar10) {
										puVar5 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
										goto LAB_0432a768;
									}
									uVar13 = uVar13 - 1;
									piVar14 = piVar14 + 4;
								} while (uVar13 != 0);
							}
							puVar5 = (undefined8 *)func_0x025e35b8(plVar18,lVar10,0);
		LAB_0432a768:
							uVar13 = (*(code *)*puVar5)(plVar18,uVar11,__this_00,puVar5[1]);
							if ((uVar13 & 1) != 0) {
								if (uVar15 < *(uint *)(lVar19 + 0x18)) {
									puVar5 = (undefined8 *)(lVar19 + lVar7 * 0x18 + 0x30);
									*puVar5 = uVar6;
		LAB_0432a9dc:
									func_0x026009b8(puVar5,uVar6);
									return;
								}
								goto LAB_0432a9f8;
							}
							uVar9 = *(uint *)(lVar19 + 0x18);
						}
						if (uVar9 <= uVar15) goto LAB_0432a9f8;
						uVar15 = *(uint *)(lVar19 + lVar7 * 0x18 + 0x24);
						if ((int)uVar9 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar11 = *(undefined8 *)(lVar19 + 0x18);
						iVar21 = iVar21 + 1;
						uVar9 = (uint)uVar11;
					} while (uVar15 < uVar9);
				}
			}
			if (*(int *)(lVar17 + 0x28) < 1) {
				uVar15 = *(uint *)(lVar17 + 0x20);
				if (uVar15 == uVar9) {
					FUN_0432adb4(lVar17,*(undefined8 *)(*(long *)(*(long *)(lVar8 + 0x20) + 0xc0) + 0x1a0));
					lVar8 = *(long *)(lVar17 + 0x10);
					*(uint *)(lVar17 + 0x20) = uVar15 + 1;
					if (lVar8 == 0) goto LAB_0432a9fc;
					uVar9 = *(uint *)(lVar8 + 0x18);
					iVar21 = 0;
					if (uVar9 != 0) {
						iVar21 = (int)uVar4 / (int)uVar9;
					}
					uVar1 = uVar4 - iVar21 * uVar9;
					if (uVar9 <= uVar1) goto LAB_0432a9f8;
					lVar19 = *(long *)(lVar17 + 0x18);
					piVar20 = (int *)(lVar8 + (ulong)uVar1 * 4 + 0x20);
				}
				else {
					lVar19 = *(long *)(lVar17 + 0x18);
					*(uint *)(lVar17 + 0x20) = uVar15 + 1;
				}
				if (lVar19 == 0) {
		LAB_0432a9fc:
					ThrowNullReferenceException();
				}
				if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
				lVar8 = (long)(int)uVar15;
			}
			else {
				*(int *)(lVar17 + 0x28) = *(int *)(lVar17 + 0x28) + -1;
				uVar15 = *(uint *)(lVar17 + 0x24);
				if (*(uint *)(lVar19 + 0x18) <= uVar15) goto LAB_0432a9f8;
				lVar8 = (long)(int)uVar15;
				*(undefined4 *)(lVar17 + 0x24) = *(undefined4 *)(lVar19 + lVar8 * 0x18 + 0x24);
			}
			lVar19 = lVar19 + lVar8 * 0x18;
			*(uint *)(lVar19 + 0x20) = uVar4;
			*(int *)(lVar19 + 0x24) = *piVar20 + -1;
			*(undefined8 *)(lVar19 + 0x28) = __this_00;
			func_0x026009b8((undefined8 *)(lVar19 + 0x28),__this_00);
			*(undefined8 *)(lVar19 + 0x30) = uVar6;
			func_0x026009b8((undefined8 *)(lVar19 + 0x30),uVar6);
			*piVar20 = uVar15 + 1;
			return;
		}
		LAB_0432a9f8:
		ThrowIndexOutOfRangeException();
	}

	private void OnDisable()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		TMPro_FastAction_Object__o *pTVar3;
		Il2CppObject *pIStack_28;

		if ((TMPro_TMPro_EventManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(TMPro_TMPro_EventManager_TypeInfo,method);
		}
		pTVar3 = TMPro_TMPro_EventManager.TEXT_CHANGED_EVENT;
		__this_00 = func_0x02600c80(System_Action<Object>_TypeInfo);
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexJitter_ON_TEXT_CHANGED__, 0x0);
		pMVar1 = Method_TMPro_FastAction<Object>_Remove__;
		if (pTVar3 != null) {
			pIStack_28 = 0x0;
			if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18) != null) {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(*(System_Collections_Generic_Dictionary_object__object__o **) (pTVar3 + 0x18),__this_00,&pIStack_28, *(MethodInfo_422B638 **) (*(long *)(*(long *)(Method_TMPro_FastAction<Object>_Remove__ + 0x20) + 0xc0) + 0x40));
				if (!bVar2) {
					return;
				}
				if (*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18) != null) {
					System_Collections_Generic_Dictionary<object,_object>.Remove(*(System_Collections_Generic_Dictionary_object__object__o **)(pTVar3 + 0x18), __this_00, *(MethodInfo_422B000 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x50));
					if (*(long *)(pTVar3 + 0x10) != 0) {
						FUN_034aabc4(*(long *)(pTVar3 + 0x10),pIStack_28, *(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x58));
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		pSVar1 = TMPro_Examples_VertexJitter.AnimateVertexColors(this,method);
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

	private void ON_TEXT_CHANGED(Object obj)
	{
		bool bVar1;
		TMPro_TMP_Text_o *y;

		y = this.m_TextComponent;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(obj,y);
		if (bVar1) {
			this.hasTextChanged = true;
		}
		return;
	}

	[IteratorStateMachine(typeof(VertexJitter.<AnimateVertexColors>d__11))]
	private IEnumerator AnimateVertexColors()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_VertexJitter_<AnimateVertexColors>d__11_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		undefined8 uVar1;

		uVar1 = NEON_fmov(0x3f800000,4);
		this.AngleMultiplier = (float)(int)uVar1;
		this.SpeedMultiplier = (float)(int)((ulong)uVar1 >> 0x20);
		this.CurveScale = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

