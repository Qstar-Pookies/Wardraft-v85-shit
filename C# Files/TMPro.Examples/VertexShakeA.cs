// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class VertexShakeA.<AnimateVertexColors>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 76
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VertexShakeA <>4__this; // 0x20
	private TMP_TextInfo <textInfo>5__2; // 0x28
	private Vector3[][] <copyOfVertices>5__3; // 0x30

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
		uint uVar4;
		uint uVar5;
		uint uVar6;
		undefined1 auVar7 [12];
		UnityEngine_Vector3_array_array *pUVar8;
		undefined8 uVar9;
		UnityEngine_Mesh_o *__this_00;
		TMPro_TMP_Text_o *pTVar10;
		Il2CppObject *pIVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		int iVar12;
		TMPro_TMP_TextInfo_o *pTVar13;
		long lVar14;
		TMPro_TMP_CharacterInfo_array *pTVar15;
		UnityEngine_Vector3_array *pUVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		TMPro_TMP_MeshInfo_array *pTVar18;
		TMPro_TMP_LineInfo_array *pTVar19;
		UnityEngine_Vector3_array *pUVar20;
		uint uVar21;
		UnityEngine_Vector3_array_array **ppUVar22;
		ulong uVar23;
		uint uVar24;
		uint uVar25;
		long lVar26;
		long lVar27;
		TMPro_Examples_VertexShakeA_o *pTVar28;
		float fVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		float fVar46;
		float fVar47;
		undefined8 uVar48;
		float fVar49;
		UnityEngine_Vector3_o UVar50;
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
		pTVar28 = this.__4__this;
		if (this.__1__state - 1U < 2) {
			this.__1__state = -1;
			if (pTVar28 == null) goto LAB_026bfda4;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pTVar28 == null) || (pTVar10 = pTVar28.m_TextComponent, pTVar10 == null)) goto LAB_026bfda4;
			(*(pTVar10.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar10,0,0,(pTVar10.klass.vtable)._106_ForceMeshUpdate.method);
			if (pTVar28.m_TextComponent == null) goto LAB_026bfda4;
			this._textInfo_5__2 = *(TMPro_TMP_TextInfo_o **)&(pTVar28.m_TextComponent.m_margin).z;
			func_0x026009b8();
			pUVar8 = func_0x02600adc(UnityEngine_Vector3_____TypeInfo,0);
			this._copyOfVertices_5__3 = pUVar8;
			func_0x026009b8();
			pTVar28.hasTextChanged = true;
			method = extraout_x1_00;
		}
		if (pTVar28.hasTextChanged == false) {
			pTVar13 = this._textInfo_5__2;
			if (pTVar13 != null) {
		LAB_026bf64c:
				if (pTVar13.characterCount == 0) {
					pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
					UnityEngine_WaitForSeconds.ctor(pIVar11,0.25);
					this.__2__current = pIVar11;
					func_0x026009b8(&this.__2__current,pIVar11);
					iVar12 = 1;
		LAB_026bfe18:
					this.__1__state = iVar12;
					return true;
				}
				uVar24 = pTVar13.lineCount;
				if (0 < (int)uVar24) {
					uVar21 = 0;
					do {
						if ((pTVar13 == null) || (pTVar19 = pTVar13.lineInfo, pTVar19 == null)) goto LAB_026bfda4;
						if ((uint)pTVar19.Length <= uVar21) goto LAB_026bfe58;
						pTVar15 = pTVar13.characterInfo;
						if (pTVar15 == null) goto LAB_026bfda4;
						uVar25 = pTVar19[(int)uVar21].firstCharacterIndex;
						uVar5 = (uint)pTVar15.Length;
						if (uVar5 <= uVar25) goto LAB_026bfe58;
						uVar4 = pTVar19[(int)uVar21].lastCharacterIndex;
						if (uVar5 <= uVar4) goto LAB_026bfe58;
						uVar9 = *(undefined8 *) ((long)&pTVar15[0].vertex_BR + (long)(int)uVar25 * 0x178 + 0x28);
						uVar48 = *(undefined8 *) ((long)&pTVar15[0].topLeft + (long)(int)uVar4 * 0x178 + 8);
						fVar49 = *(float *)((long)&pTVar15[0].bottomLeft + (long)(int)uVar4 * 0x178 + 4);
						fVar46 = *(float *)((long)&pTVar15[0].topLeft + (long)(int)uVar25 * 0x178 + 4);
						fVar29 = UnityEngine_Random.Range(-0.25,0.25);
						auVar7._4_8_ = 0;
						auVar7._0_4_ = fVar29 * pTVar28.RotationMultiplier * 0.017453292;
						q = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar7 << 0x40));
						if ((int)uVar25 <= (int)uVar4) {
							fVar29 = ((float)uVar9 + (float)uVar48) * 0.5;
							fVar47 = ((float)((ulong)uVar9 >> 0x20) + (float)((ulong)uVar48 >> 0x20)) * 0.5;
							fVar46 = (fVar46 + fVar49) * 0.5;
							do {
								pTVar13 = this._textInfo_5__2;
								if ((pTVar13 == null) || (pTVar15 = pTVar13.characterInfo, pTVar15 == null)) goto LAB_026bfda4;
								if ((uint)pTVar15.Length <= uVar25) goto LAB_026bfe58;
								if ((char)(&pTVar15[0].highlightColor)[(long)(int)uVar25 * 0x2f].rgba != '\0') {
									pTVar18 = pTVar13.meshInfo;
									if (pTVar18 == null) goto LAB_026bfda4;
									uVar5 = (&pTVar15[0].materialReferenceIndex)[(long)(int)uVar25 * 0x5e];
									if ((uint)pTVar18.Length <= uVar5) goto LAB_026bfe58;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pTVar18[(int)uVar5].vertices;
									if (pUVar16 == null) goto LAB_026bfda4;
									uVar6 = (&pTVar15[0].vertexIndex)[(long)(int)uVar25 * 0x5e];
									if ((uint)pUVar16.Length <= uVar6) goto LAB_026bfe58;
									pUVar20 = pUVar8[(int)uVar5];
									if (pUVar20 == null) goto LAB_026bfda4;
									if ((uint)pUVar20.Length <= uVar6) goto LAB_026bfe58;
									uVar30 = pUVar16[(int)uVar6].x;
									uVar38 = pUVar16[(int)uVar6].y;
									fVar49 = pUVar16[(int)uVar6].z;
									pUVar20[(int)uVar6].x = (float)uVar30 - fVar29;
									pUVar20[(int)uVar6].y = (float)uVar38 - fVar47;
									pUVar20[(int)uVar6].z = fVar49 - fVar46;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if (((uint)pUVar8.Length <= uVar5) || (uVar1 = uVar6 + 1, (uint)pUVar16.Length <= uVar1)) goto LAB_026bfe58;
									pUVar20 = pUVar8[(int)uVar5];
									if (pUVar20 == null) goto LAB_026bfda4;
									if ((uint)pUVar20.Length <= uVar1) goto LAB_026bfe58;
									uVar31 = pUVar16[(int)uVar1].x;
									uVar39 = pUVar16[(int)uVar1].y;
									fVar49 = pUVar16[(int)uVar1].z;
									pUVar20[(int)uVar1].x = (float)uVar31 - fVar29;
									pUVar20[(int)uVar1].y = (float)uVar39 - fVar47;
									pUVar20[(int)uVar1].z = fVar49 - fVar46;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if (((uint)pUVar8.Length <= uVar5) || (uVar2 = uVar6 + 2, (uint)pUVar16.Length <= uVar2)) goto LAB_026bfe58;
									pUVar20 = pUVar8[(int)uVar5];
									if (pUVar20 == null) goto LAB_026bfda4;
									if ((uint)pUVar20.Length <= uVar2) goto LAB_026bfe58;
									uVar32 = pUVar16[(int)uVar2].x;
									uVar40 = pUVar16[(int)uVar2].y;
									fVar49 = pUVar16[(int)uVar2].z;
									pUVar20[(int)uVar2].x = (float)uVar32 - fVar29;
									pUVar20[(int)uVar2].y = (float)uVar40 - fVar47;
									pUVar20[(int)uVar2].z = fVar49 - fVar46;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if (((uint)pUVar8.Length <= uVar5) || (uVar3 = uVar6 + 3, (uint)pUVar16.Length <= uVar3)) goto LAB_026bfe58;
									pUVar20 = pUVar8[(int)uVar5];
									if (pUVar20 == null) goto LAB_026bfda4;
									if ((uint)pUVar20.Length <= uVar3) goto LAB_026bfe58;
									uVar33 = pUVar16[(int)uVar3].x;
									uVar41 = pUVar16[(int)uVar3].y;
									fVar49 = pUVar16[(int)uVar3].z;
									pUVar20[(int)uVar3].x = (float)uVar33 - fVar29;
									pUVar20[(int)uVar3].y = (float)uVar41 - fVar47;
									pUVar20[(int)uVar3].z = fVar49 - fVar46;
									fVar49 = pTVar28.ScaleMultiplier * 0.001;
									fVar49 = UnityEngine_Random.Range(0.995 - fVar49,fVar49 + 1.005);
									pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
									UVar50.y = fVar49 * (pUVar17.oneVector).y;
									UVar50.x = fVar49 * (pUVar17.oneVector).x;
									UVar50.z = fVar49 * (pUVar17.oneVector).z;
									UnityEngine_Matrix4x4.TRS(&UStack_120,pUVar17.oneVector,q,UVar50);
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
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar6) goto LAB_026bfe58;
									UVar50 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar16[(int)uVar6]);
									if ((uint)pUVar16.Length <= uVar6) goto LAB_026bfe58;
									pUVar16[(int)uVar6].x = UVar50.x;
									pUVar16[(int)uVar6].y = UVar50.y;
									pUVar16[(int)uVar6].z = UVar50.z;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar1) goto LAB_026bfe58;
									UVar50 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar16[(int)uVar1]);
									if ((uint)pUVar16.Length <= uVar1) goto LAB_026bfe58;
									pUVar16[(int)uVar1].x = UVar50.x;
									pUVar16[(int)uVar1].y = UVar50.y;
									pUVar16[(int)uVar1].z = UVar50.z;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar2) goto LAB_026bfe58;
									UVar50 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar16[(int)uVar2]);
									if ((uint)pUVar16.Length <= uVar2) goto LAB_026bfe58;
									pUVar16[(int)uVar2].x = UVar50.x;
									pUVar16[(int)uVar2].y = UVar50.y;
									pUVar16[(int)uVar2].z = UVar50.z;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar3) goto LAB_026bfe58;
									UVar50 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar16[(int)uVar3]);
									if ((uint)pUVar16.Length <= uVar3) goto LAB_026bfe58;
									pUVar16[(int)uVar3].x = UVar50.x;
									pUVar16[(int)uVar3].y = UVar50.y;
									pUVar16[(int)uVar3].z = UVar50.z;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar6) goto LAB_026bfe58;
									uVar34 = pUVar16[(int)uVar6].x;
									uVar42 = pUVar16[(int)uVar6].y;
									fVar49 = pUVar16[(int)uVar6].z;
									pUVar16[(int)uVar6].x = fVar29 + (float)uVar34;
									pUVar16[(int)uVar6].y = fVar47 + (float)uVar42;
									pUVar16[(int)uVar6].z = fVar46 + fVar49;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar1) goto LAB_026bfe58;
									uVar35 = pUVar16[(int)uVar1].x;
									uVar43 = pUVar16[(int)uVar1].y;
									fVar49 = pUVar16[(int)uVar1].z;
									pUVar16[(int)uVar1].x = fVar29 + (float)uVar35;
									pUVar16[(int)uVar1].y = fVar47 + (float)uVar43;
									pUVar16[(int)uVar1].z = fVar46 + fVar49;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar2) goto LAB_026bfe58;
									uVar36 = pUVar16[(int)uVar2].x;
									uVar44 = pUVar16[(int)uVar2].y;
									fVar49 = pUVar16[(int)uVar2].z;
									pUVar16[(int)uVar2].x = fVar29 + (float)uVar36;
									pUVar16[(int)uVar2].y = fVar47 + (float)uVar44;
									pUVar16[(int)uVar2].z = fVar46 + fVar49;
									pUVar8 = this._copyOfVertices_5__3;
									if (pUVar8 == null) goto LAB_026bfda4;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026bfe58;
									pUVar16 = pUVar8[(int)uVar5];
									if (pUVar16 == null) goto LAB_026bfda4;
									if ((uint)pUVar16.Length <= uVar3) goto LAB_026bfe58;
									uVar37 = pUVar16[(int)uVar3].x;
									uVar45 = pUVar16[(int)uVar3].y;
									fVar49 = pUVar16[(int)uVar3].z;
									pUVar16[(int)uVar3].x = fVar29 + (float)uVar37;
									pUVar16[(int)uVar3].y = fVar47 + (float)uVar45;
									pUVar16[(int)uVar3].z = fVar46 + fVar49;
								}
								uVar25 = uVar25 + 1;
							} while ((int)uVar25 <= (int)uVar4);
						}
						pTVar13 = this._textInfo_5__2;
						uVar21 = uVar21 + 1;
					} while (uVar21 != uVar24);
					if (pTVar13 == null) goto LAB_026bfda4;
				}
				uVar23 = 0;
				lVar26 = 0x20;
				while (pTVar18 = pTVar13.meshInfo, pTVar18 != null) {
					uVar24 = (uint)pTVar18.Length;
					uVar21 = (uint)uVar23;
					if ((int)uVar24 <= (int)uVar21) {
						pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar11,0.1);
						this.__2__current = pIVar11;
						func_0x026009b8(&this.__2__current,pIVar11);
						iVar12 = 2;
						goto LAB_026bfe18;
					}
					if (uVar24 <= uVar21) {
		LAB_026bfe58:
						ThrowIndexOutOfRangeException();
					}
					pUVar8 = this._copyOfVertices_5__3;
					if (pUVar8 == null) break;
					if ((uint)pUVar8.Length <= uVar21) goto LAB_026bfe58;
					__this_00 = *(UnityEngine_Mesh_o **)((long)pTVar18.m_Items + lVar26 + -0x20);
					if (__this_00 == null) break;
					UnityEngine_Mesh.set_vertices(__this_00,pUVar8[uVar23]);
					if ((this._textInfo_5__2 == null) || (pTVar18 = this._textInfo_5__2.meshInfo, pTVar18 == null)) break;
					if ((uint)pTVar18.Length <= uVar21) goto LAB_026bfe58;
					pTVar10 = pTVar28.m_TextComponent;
					if (pTVar10 == null) break;
					(*(pTVar10.klass.vtable)._107_UpdateGeometry.methodPtr) (pTVar10,*(undefined8 *)((long)pTVar18.m_Items + lVar26 + -0x20), uVar23 & 0xffffffff,(pTVar10.klass.vtable)._107_UpdateGeometry.method);
					pTVar13 = this._textInfo_5__2;
					uVar23 = uVar23 + 1;
					lVar26 = lVar26 + 0x50;
					if (pTVar13 == null) break;
				}
			}
		}
		else {
			ppUVar22 = &this._copyOfVertices_5__3;
			if (((*ppUVar22 != null) && (pTVar13 = this._textInfo_5__2, pTVar13 != null)) && (pTVar13.meshInfo != null)) {
				uVar24 = (uint)pTVar13.meshInfo.Length;
				method = (ulong)uVar24;
				if ((int)(*ppUVar22).Length < (int)uVar24) {
					pUVar8 =  func_0x02600adc(UnityEngine_Vector3_____TypeInfo);
					this._copyOfVertices_5__3 = pUVar8;
					func_0x026009b8(ppUVar22,pUVar8);
					pTVar13 = this._textInfo_5__2;
					method = extraout_x1_01;
					if (pTVar13 == null) goto LAB_026bfda4;
				}
				uVar24 = 0;
				lVar26 = 0x30;
				lVar27 = 0x20;
				do {
					pTVar18 = pTVar13.meshInfo;
					if (pTVar18 == null) break;
					uVar21 = (uint)pTVar18.Length;
					if ((int)uVar21 <= (int)uVar24) {
						pTVar28.hasTextChanged = false;
						goto LAB_026bf64c;
					}
					if (uVar21 <= uVar24) goto LAB_026bfe58;
					lVar14 = *(long *)((long)pTVar18.m_Items + lVar26 + -0x20);
					if (lVar14 == 0) break;
					pUVar8 = *ppUVar22;
					uVar9 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,*(undefined4 *)(lVar14 + 0x18));
					if (pUVar8 == null) break;
					if ((uint)pUVar8.Length <= uVar24) goto LAB_026bfe58;
					*(undefined8 *)((long)pUVar8.m_Items + lVar27 + -0x20) = uVar9;
					func_0x026009b8();
					uVar24 = uVar24 + 1;
					lVar26 = lVar26 + 0x50;
					lVar27 = lVar27 + 8;
					pTVar13 = this._textInfo_5__2;
					method = extraout_x1_02;
				} while (pTVar13 != null);
			}
		}
		LAB_026bfda4:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_VertexShakeA_<AnimateVertexColors>d__11_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class VertexShakeA : MonoBehaviour // TypeDefIndex: 77
{
	// Fields
	public float AngleMultiplier; // 0x20
	public float SpeedMultiplier; // 0x24
	public float ScaleMultiplier; // 0x28
	public float RotationMultiplier; // 0x2C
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
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexShakeA_ON_TEXT_CHANGED__, 0x0);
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
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexShakeA_ON_TEXT_CHANGED__, 0x0);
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

		pSVar1 = TMPro_Examples_VertexShakeA.AnimateVertexColors(this,method);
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
		UnityEngine_Object_o *extraout_x1;
		TMPro_TMP_Text_o *exists;

		exists = this.m_TextComponent;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,obj);
		}
		bVar1 = UnityEngine_Object.op_Implicit(exists);
		if (bVar1) {
			this.hasTextChanged = true;
		}
		return;
	}

	[IteratorStateMachine(typeof(VertexShakeA.<AnimateVertexColors>d__11))]
	private IEnumerator AnimateVertexColors()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_VertexShakeA_<AnimateVertexColors>d__11_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		undefined1 auVar1 [16];

		auVar1 = NEON_fmov(0x3f800000,4);
		this.ScaleMultiplier = (float)(int)auVar1._8_8_;
		this.RotationMultiplier = (float)(int)((ulong)auVar1._8_8_ >> 0x20);
		this.AngleMultiplier = (float)(int)auVar1._0_8_;
		this.SpeedMultiplier = (float)(int)((ulong)auVar1._0_8_ >> 0x20);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

