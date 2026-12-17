// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class VertexShakeB.<AnimateVertexColors>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 78
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VertexShakeB <>4__this; // 0x20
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
		UnityEngine_Quaternion_o q;
		UnityEngine_Vector3_o s;
		UnityEngine_Vector3_array_array *pUVar8;
		undefined8 uVar9;
		UnityEngine_Mesh_o *__this_00;
		TMPro_TMP_Text_o *pTVar10;
		Il2CppObject *pIVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		char cVar12;
		int iVar13;
		TMPro_TMP_TextInfo_o *pTVar14;
		long lVar15;
		TMPro_TMP_CharacterInfo_array *pTVar16;
		UnityEngine_Vector3_array *pUVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		TMPro_TMP_MeshInfo_array *pTVar19;
		TMPro_TMP_LineInfo_array *pTVar20;
		UnityEngine_Vector3_o *pUVar21;
		float *pfVar22;
		UnityEngine_Vector3_array *pUVar23;
		uint uVar24;
		UnityEngine_Vector3_array_array **ppUVar25;
		ulong uVar26;
		uint uVar27;
		uint uVar28;
		long lVar29;
		long lVar30;
		TMPro_Examples_VertexShakeB_o *pTVar31;
		float fVar32;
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
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined4 uVar61;
		undefined4 uVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		float fVar66;
		undefined4 uVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		undefined8 uVar72;
		float fVar73;
		UnityEngine_Vector3_o UVar74;
		UnityEngine_Quaternion_o q_00;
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
		pTVar31 = this.__4__this;
		if (this.__1__state - 1U < 2) {
			this.__1__state = -1;
			if (pTVar31 == null) goto LAB_026c1014;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pTVar31 == null) || (pTVar10 = pTVar31.m_TextComponent, pTVar10 == null)) goto LAB_026c1014;
			(*(pTVar10.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar10,0,0,(pTVar10.klass.vtable)._106_ForceMeshUpdate.method);
			if (pTVar31.m_TextComponent == null) goto LAB_026c1014;
			this._textInfo_5__2 = *(TMPro_TMP_TextInfo_o **)&(pTVar31.m_TextComponent.m_margin).z;
			func_0x026009b8();
			pUVar8 = func_0x02600adc(UnityEngine_Vector3_____TypeInfo,0);
			this._copyOfVertices_5__3 = pUVar8;
			func_0x026009b8();
			pTVar31.hasTextChanged = true;
			method = extraout_x1_00;
		}
		if (pTVar31.hasTextChanged == false) {
			pTVar14 = this._textInfo_5__2;
			if (pTVar14 != null) {
		LAB_026c03cc:
				if (pTVar14.characterCount == 0) {
					pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
					UnityEngine_WaitForSeconds.ctor(pIVar11,0.25);
					this.__2__current = pIVar11;
					func_0x026009b8(&this.__2__current,pIVar11);
					iVar13 = 1;
		LAB_026c1088:
					this.__1__state = iVar13;
					return true;
				}
				uVar27 = pTVar14.lineCount;
				if (0 < (int)uVar27) {
					uVar24 = 0;
					ppUVar25 = &this._copyOfVertices_5__3;
					do {
						if ((pTVar14 == null) || (pTVar20 = pTVar14.lineInfo, pTVar20 == null)) goto LAB_026c1014;
						if ((uint)pTVar20.Length <= uVar24) goto LAB_026c10c8;
						pTVar16 = pTVar14.characterInfo;
						if (pTVar16 == null) goto LAB_026c1014;
						uVar28 = pTVar20[(int)uVar24].firstCharacterIndex;
						uVar5 = (uint)pTVar16.Length;
						if (uVar5 <= uVar28) goto LAB_026c10c8;
						uVar4 = pTVar20[(int)uVar24].lastCharacterIndex;
						if (uVar5 <= uVar4) goto LAB_026c10c8;
						uVar9 = *(undefined8 *) ((long)&pTVar16[0].vertex_BR + (long)(int)uVar28 * 0x178 + 0x28);
						uVar72 = *(undefined8 *) ((long)&pTVar16[0].topLeft + (long)(int)uVar4 * 0x178 + 8);
						fVar73 = *(float *)((long)&pTVar16[0].bottomLeft + (long)(int)uVar4 * 0x178 + 4);
						fVar71 = *(float *)((long)&pTVar16[0].topLeft + (long)(int)uVar28 * 0x178 + 4);
						fVar32 = UnityEngine_Random.Range(-0.25,0.25);
						auVar7._4_8_ = 0;
						auVar7._0_4_ = fVar32 * 0.017453292;
						q_00 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar7 << 0x40));
						if ((int)uVar28 <= (int)uVar4) {
							fVar32 = ((float)uVar9 + (float)uVar72) * 0.5;
							fVar70 = ((float)((ulong)uVar9 >> 0x20) + (float)((ulong)uVar72 >> 0x20)) * 0.5;
							fVar71 = (fVar71 + fVar73) * 0.5;
							do {
								pTVar14 = this._textInfo_5__2;
								if ((pTVar14 == null) || (pTVar16 = pTVar14.characterInfo, pTVar16 == null)) goto LAB_026c1014;
								if ((uint)pTVar16.Length <= uVar28) goto LAB_026c10c8;
								if ((char)(&pTVar16[0].highlightColor)[(long)(int)uVar28 * 0x2f].rgba != '\0') {
									pTVar19 = pTVar14.meshInfo;
									if (pTVar19 == null) goto LAB_026c1014;
									uVar5 = (&pTVar16[0].materialReferenceIndex)[(long)(int)uVar28 * 0x5e];
									if ((uint)pTVar19.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pTVar19[(int)uVar5].vertices;
									if (pUVar17 == null) goto LAB_026c1014;
									uVar6 = (&pTVar16[0].vertexIndex)[(long)(int)uVar28 * 0x5e];
									uVar2 = (uint)pUVar17.Length;
									if ((uVar2 <= uVar6) || (uVar1 = uVar6 + 2, uVar2 <= uVar1)) goto LAB_026c10c8;
									uVar63 = pUVar17[(int)uVar6].x;
									uVar64 = pUVar17[(int)uVar6].y;
									fVar73 = pUVar17[(int)uVar6].z;
									pUVar21 = pUVar17.m_Items + (int)uVar1;
									uVar65 = pUVar21.x;
									uVar67 = pUVar21.y;
									pfVar22 = &pUVar17[(int)uVar1].z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar23 = pUVar8[(int)uVar5];
									if (pUVar23 == null) goto LAB_026c1014;
									if ((uint)pUVar23.Length <= uVar6) goto LAB_026c10c8;
									fVar68 = ((float)uVar63 + (float)uVar65) * 0.5;
									fVar69 = ((float)uVar64 + (float)uVar67) * 0.5;
									fVar66 = (fVar73 + *pfVar22) * 0.5;
									pUVar23[(int)uVar6].x = (float)uVar63 - fVar68;
									pUVar23[(int)uVar6].y = (float)uVar64 - fVar69;
									pUVar23[(int)uVar6].z = fVar73 - fVar66;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if (((uint)pUVar8.Length <= uVar5) || (uVar2 = uVar6 + 1, (uint)pUVar17.Length <= uVar2)) goto LAB_026c10c8;
									pUVar23 = pUVar8[(int)uVar5];
									if (pUVar23 == null) goto LAB_026c1014;
									if ((uint)pUVar23.Length <= uVar2) goto LAB_026c10c8;
									uVar33 = pUVar17[(int)uVar2].x;
									uVar48 = pUVar17[(int)uVar2].y;
									fVar73 = pUVar17[(int)uVar2].z;
									pUVar23[(int)uVar2].x = (float)uVar33 - fVar68;
									pUVar23[(int)uVar2].y = (float)uVar48 - fVar69;
									pUVar23[(int)uVar2].z = fVar73 - fVar66;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if (((uint)pUVar8.Length <= uVar5) || ((uint)pUVar17.Length <= uVar1)) goto LAB_026c10c8;
									pUVar23 = pUVar8[(int)uVar5];
									if (pUVar23 == null) goto LAB_026c1014;
									if ((uint)pUVar23.Length <= uVar1) goto LAB_026c10c8;
									uVar34 = pUVar21.x;
									uVar49 = pUVar21.y;
									fVar73 = *pfVar22;
									pUVar23[(int)uVar1].x = (float)uVar34 - fVar68;
									pUVar23[(int)uVar1].y = (float)uVar49 - fVar69;
									pUVar23[(int)uVar1].z = fVar73 - fVar66;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if (((uint)pUVar8.Length <= uVar5) || (uVar3 = uVar6 + 3, (uint)pUVar17.Length <= uVar3)) goto LAB_026c10c8;
									pUVar23 = pUVar8[(int)uVar5];
									if (pUVar23 == null) goto LAB_026c1014;
									if ((uint)pUVar23.Length <= uVar3) goto LAB_026c10c8;
									uVar35 = pUVar17[(int)uVar3].x;
									uVar50 = pUVar17[(int)uVar3].y;
									fVar73 = pUVar17[(int)uVar3].z;
									pUVar23[(int)uVar3].x = (float)uVar35 - fVar68;
									pUVar23[(int)uVar3].y = (float)uVar50 - fVar69;
									pUVar23[(int)uVar3].z = fVar73 - fVar66;
									fVar73 = UnityEngine_Random.Range(0.95,1.05);
									UVar74 = UnityEngine_Vector3.oneVector;
									else {
										cVar12 = '\x01';
									}
									q = UnityEngine_Quaternion.identityQuaternion;
									if (cVar12 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09063 = '\x01';
									}
									pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
									s.y = fVar73 * (pUVar18.oneVector).y;
									s.x = fVar73 * (pUVar18.oneVector).x;
									s.z = fVar73 * (pUVar18.oneVector).z;
									UnityEngine_Matrix4x4.TRS(&UStack_120,UVar74,q,s);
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
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar6]);
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									pUVar17[(int)uVar6].x = UVar74.x;
									pUVar17[(int)uVar6].y = UVar74.y;
									pUVar17[(int)uVar6].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar2]);
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									pUVar17[(int)uVar2].x = UVar74.x;
									pUVar17[(int)uVar2].y = UVar74.y;
									pUVar17[(int)uVar2].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar1]);
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									pUVar17[(int)uVar1].x = UVar74.x;
									pUVar17[(int)uVar1].y = UVar74.y;
									pUVar17[(int)uVar1].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar3]);
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									pUVar17[(int)uVar3].x = UVar74.x;
									pUVar17[(int)uVar3].y = UVar74.y;
									pUVar17[(int)uVar3].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									uVar36 = pUVar17[(int)uVar6].x;
									uVar51 = pUVar17[(int)uVar6].y;
									fVar73 = pUVar17[(int)uVar6].z;
									pUVar17[(int)uVar6].x = fVar68 + (float)uVar36;
									pUVar17[(int)uVar6].y = fVar69 + (float)uVar51;
									pUVar17[(int)uVar6].z = fVar66 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									uVar37 = pUVar17[(int)uVar2].x;
									uVar52 = pUVar17[(int)uVar2].y;
									fVar73 = pUVar17[(int)uVar2].z;
									pUVar17[(int)uVar2].x = fVar68 + (float)uVar37;
									pUVar17[(int)uVar2].y = fVar69 + (float)uVar52;
									pUVar17[(int)uVar2].z = fVar66 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									uVar38 = pUVar17[(int)uVar1].x;
									uVar53 = pUVar17[(int)uVar1].y;
									fVar73 = pUVar17[(int)uVar1].z;
									pUVar17[(int)uVar1].x = fVar68 + (float)uVar38;
									pUVar17[(int)uVar1].y = fVar69 + (float)uVar53;
									pUVar17[(int)uVar1].z = fVar66 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									uVar39 = pUVar17[(int)uVar3].x;
									uVar54 = pUVar17[(int)uVar3].y;
									fVar73 = pUVar17[(int)uVar3].z;
									pUVar17[(int)uVar3].x = fVar68 + (float)uVar39;
									pUVar17[(int)uVar3].y = fVar69 + (float)uVar54;
									pUVar17[(int)uVar3].z = fVar66 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									uVar40 = pUVar17[(int)uVar6].x;
									uVar55 = pUVar17[(int)uVar6].y;
									fVar73 = pUVar17[(int)uVar6].z;
									pUVar17[(int)uVar6].x = (float)uVar40 - fVar32;
									pUVar17[(int)uVar6].y = (float)uVar55 - fVar70;
									pUVar17[(int)uVar6].z = fVar73 - fVar71;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									uVar41 = pUVar17[(int)uVar2].x;
									uVar56 = pUVar17[(int)uVar2].y;
									fVar73 = pUVar17[(int)uVar2].z;
									pUVar17[(int)uVar2].x = (float)uVar41 - fVar32;
									pUVar17[(int)uVar2].y = (float)uVar56 - fVar70;
									pUVar17[(int)uVar2].z = fVar73 - fVar71;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									uVar42 = pUVar17[(int)uVar1].x;
									uVar57 = pUVar17[(int)uVar1].y;
									fVar73 = pUVar17[(int)uVar1].z;
									pUVar17[(int)uVar1].x = (float)uVar42 - fVar32;
									pUVar17[(int)uVar1].y = (float)uVar57 - fVar70;
									pUVar17[(int)uVar1].z = fVar73 - fVar71;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									uVar43 = pUVar17[(int)uVar3].x;
									uVar58 = pUVar17[(int)uVar3].y;
									fVar73 = pUVar17[(int)uVar3].z;
									pUVar17[(int)uVar3].x = (float)uVar43 - fVar32;
									pUVar17[(int)uVar3].y = (float)uVar58 - fVar70;
									pUVar17[(int)uVar3].z = fVar73 - fVar71;
									pUVar21 = &UnityEngine_Vector3.oneVector;
									UnityEngine_Matrix4x4.TRS(&UStack_120,*pUVar21,q_00,*pUVar21);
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
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar6]);
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									pUVar17[(int)uVar6].x = UVar74.x;
									pUVar17[(int)uVar6].y = UVar74.y;
									pUVar17[(int)uVar6].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar2]);
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									pUVar17[(int)uVar2].x = UVar74.x;
									pUVar17[(int)uVar2].y = UVar74.y;
									pUVar17[(int)uVar2].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar1]);
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									pUVar17[(int)uVar1].x = UVar74.x;
									pUVar17[(int)uVar1].y = UVar74.y;
									pUVar17[(int)uVar1].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									UVar74 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,pUVar17[(int)uVar3]);
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									pUVar17[(int)uVar3].x = UVar74.x;
									pUVar17[(int)uVar3].y = UVar74.y;
									pUVar17[(int)uVar3].z = UVar74.z;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar6) goto LAB_026c10c8;
									uVar44 = pUVar17[(int)uVar6].x;
									uVar59 = pUVar17[(int)uVar6].y;
									fVar73 = pUVar17[(int)uVar6].z;
									pUVar17[(int)uVar6].x = fVar32 + (float)uVar44;
									pUVar17[(int)uVar6].y = fVar70 + (float)uVar59;
									pUVar17[(int)uVar6].z = fVar71 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar2) goto LAB_026c10c8;
									uVar45 = pUVar17[(int)uVar2].x;
									uVar60 = pUVar17[(int)uVar2].y;
									fVar73 = pUVar17[(int)uVar2].z;
									pUVar17[(int)uVar2].x = fVar32 + (float)uVar45;
									pUVar17[(int)uVar2].y = fVar70 + (float)uVar60;
									pUVar17[(int)uVar2].z = fVar71 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar1) goto LAB_026c10c8;
									uVar46 = pUVar17[(int)uVar1].x;
									uVar61 = pUVar17[(int)uVar1].y;
									fVar73 = pUVar17[(int)uVar1].z;
									pUVar17[(int)uVar1].x = fVar32 + (float)uVar46;
									pUVar17[(int)uVar1].y = fVar70 + (float)uVar61;
									pUVar17[(int)uVar1].z = fVar71 + fVar73;
									pUVar8 = *ppUVar25;
									if (pUVar8 == null) goto LAB_026c1014;
									if ((uint)pUVar8.Length <= uVar5) goto LAB_026c10c8;
									pUVar17 = pUVar8[(int)uVar5];
									if (pUVar17 == null) goto LAB_026c1014;
									if ((uint)pUVar17.Length <= uVar3) goto LAB_026c10c8;
									uVar47 = pUVar17[(int)uVar3].x;
									uVar62 = pUVar17[(int)uVar3].y;
									fVar73 = pUVar17[(int)uVar3].z;
									pUVar17[(int)uVar3].x = fVar32 + (float)uVar47;
									pUVar17[(int)uVar3].y = fVar70 + (float)uVar62;
									pUVar17[(int)uVar3].z = fVar71 + fVar73;
								}
								uVar28 = uVar28 + 1;
							} while ((int)uVar28 <= (int)uVar4);
						}
						pTVar14 = this._textInfo_5__2;
						uVar24 = uVar24 + 1;
					} while (uVar24 != uVar27);
					if (pTVar14 == null) goto LAB_026c1014;
				}
				uVar26 = 0;
				lVar29 = 0x20;
				while (pTVar19 = pTVar14.meshInfo, pTVar19 != null) {
					uVar27 = (uint)pTVar19.Length;
					uVar24 = (uint)uVar26;
					if ((int)uVar27 <= (int)uVar24) {
						pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar11,0.1);
						this.__2__current = pIVar11;
						func_0x026009b8(&this.__2__current,pIVar11);
						iVar13 = 2;
						goto LAB_026c1088;
					}
					if (uVar27 <= uVar24) {
		LAB_026c10c8:
						ThrowIndexOutOfRangeException();
					}
					pUVar8 = this._copyOfVertices_5__3;
					if (pUVar8 == null) break;
					if ((uint)pUVar8.Length <= uVar24) goto LAB_026c10c8;
					__this_00 = *(UnityEngine_Mesh_o **)((long)pTVar19.m_Items + lVar29 + -0x20);
					if (__this_00 == null) break;
					UnityEngine_Mesh.set_vertices(__this_00,pUVar8[uVar26]);
					if ((this._textInfo_5__2 == null) || (pTVar19 = this._textInfo_5__2.meshInfo, pTVar19 == null)) break;
					if ((uint)pTVar19.Length <= uVar24) goto LAB_026c10c8;
					pTVar10 = pTVar31.m_TextComponent;
					if (pTVar10 == null) break;
					(*(pTVar10.klass.vtable)._107_UpdateGeometry.methodPtr) (pTVar10,*(undefined8 *)((long)pTVar19.m_Items + lVar29 + -0x20), uVar26 & 0xffffffff,(pTVar10.klass.vtable)._107_UpdateGeometry.method);
					pTVar14 = this._textInfo_5__2;
					uVar26 = uVar26 + 1;
					lVar29 = lVar29 + 0x50;
					if (pTVar14 == null) break;
				}
			}
		}
		else {
			ppUVar25 = &this._copyOfVertices_5__3;
			if (((*ppUVar25 != null) && (pTVar14 = this._textInfo_5__2, pTVar14 != null)) && (pTVar14.meshInfo != null)) {
				uVar27 = (uint)pTVar14.meshInfo.Length;
				method = (ulong)uVar27;
				if ((int)(*ppUVar25).Length < (int)uVar27) {
					pUVar8 =  func_0x02600adc(UnityEngine_Vector3_____TypeInfo);
					this._copyOfVertices_5__3 = pUVar8;
					func_0x026009b8(ppUVar25,pUVar8);
					pTVar14 = this._textInfo_5__2;
					method = extraout_x1_01;
					if (pTVar14 == null) goto LAB_026c1014;
				}
				uVar27 = 0;
				lVar29 = 0x30;
				lVar30 = 0x20;
				do {
					pTVar19 = pTVar14.meshInfo;
					if (pTVar19 == null) break;
					uVar24 = (uint)pTVar19.Length;
					if ((int)uVar24 <= (int)uVar27) {
						pTVar31.hasTextChanged = false;
						goto LAB_026c03cc;
					}
					if (uVar24 <= uVar27) goto LAB_026c10c8;
					lVar15 = *(long *)((long)pTVar19.m_Items + lVar29 + -0x20);
					if (lVar15 == 0) break;
					pUVar8 = *ppUVar25;
					uVar9 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,*(undefined4 *)(lVar15 + 0x18));
					if (pUVar8 == null) break;
					if ((uint)pUVar8.Length <= uVar27) goto LAB_026c10c8;
					*(undefined8 *)((long)pUVar8.m_Items + lVar30 + -0x20) = uVar9;
					func_0x026009b8();
					pTVar14 = this._textInfo_5__2;
					uVar27 = uVar27 + 1;
					lVar29 = lVar29 + 0x50;
					lVar30 = lVar30 + 8;
					method = extraout_x1_02;
				} while (pTVar14 != null);
			}
		}
		LAB_026c1014:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_VertexShakeB_<AnimateVertexColors>d__10_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class VertexShakeB : MonoBehaviour // TypeDefIndex: 79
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
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexShakeB_ON_TEXT_CHANGED__, 0x0);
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
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexShakeB_ON_TEXT_CHANGED__, 0x0);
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

		pSVar1 = TMPro_Examples_VertexShakeB.AnimateVertexColors(this,method);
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

	[IteratorStateMachine(typeof(VertexShakeB.<AnimateVertexColors>d__10))]
	private IEnumerator AnimateVertexColors()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_VertexShakeB_<AnimateVertexColors>d__10_TypeInfo,method);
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

