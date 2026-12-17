// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class VertexZoom.<>c__DisplayClass10_0 // TypeDefIndex: 80
{
	// Fields
	public List<float> modifiedCharScale; // 0x10
	public Comparison<int> <>9__0; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal int <AnimateVertexColors>b__0(int a, int b)
	{
		int iVar1;
		float __this_00;
		float in_s1;
		float fStack_24;

		if (this.modifiedCharScale != null) {
			fStack_24 = System_Collections_Generic_List<float>.get_Item(this.modifiedCharScale,a,  Method_System_Collections_Generic_List<float>_get_Item__);
			if (this.modifiedCharScale != null) {
				__this_00 = System_Collections_Generic_List<float>.get_Item(this.modifiedCharScale,b,  Method_System_Collections_Generic_List<float>_get_Item__);
				iVar1 = System_Single.CompareTo(__this_00,in_s1,&fStack_24);
				return iVar1;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class VertexZoom.<AnimateVertexColors>d__10 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 81
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VertexZoom <>4__this; // 0x20
	private VertexZoom.<>c__DisplayClass10_0 <>8__1; // 0x28
	private TMP_TextInfo <textInfo>5__2; // 0x30
	private TMP_MeshInfo[] <cachedMeshInfoVertexData>5__3; // 0x38
	private List<int> <scaleSortingOrder>5__4; // 0x40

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
		uint uVar7;
		UnityEngine_Quaternion_o q;
		MethodInfo *pMVar8;
		TMPro_TMP_MeshInfo_array *pTVar9;
		UnityEngine_Mesh_o *pUVar10;
		TMPro_TMP_Text_o *pTVar11;
		Il2CppObject *pIVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar13;
		TMPro_TMP_TextInfo_o *pTVar14;
		TMPro_Examples_VertexZoom___c__DisplayClass10_0_o *pTVar15;
		System_Int32_array *pSVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		UnityEngine_Vector2_array *pUVar18;
		UnityEngine_Color32_array *pUVar19;
		System_Collections_Generic_List_float__o *pSVar20;
		System_Collections_Generic_List_int__o *pSVar21;
		TMPro_TMP_CharacterInfo_array *pTVar22;
		UnityEngine_Vector3_array *pUVar23;
		System_Single_array *pSVar24;
		TMPro_TMP_MeshInfo_array *pTVar25;
		UnityEngine_Vector2_array *pUVar26;
		UnityEngine_Color32_array *pUVar27;
		TMPro_Examples_VertexZoom_o *pTVar28;
		UnityEngine_Vector3_o *pUVar29;
		ulong uVar30;
		long lVar31;
		float *pfVar32;
		uint uVar33;
		TMPro_TMP_TextInfo_o **ppTVar34;
		System_Collections_Generic_List_float__o **ppSVar35;
		UnityEngine_Vector3_o *pUVar36;
		float *pfVar37;
		System_Comparison_int__o *__this_00;
		UnityEngine_Vector3_o *pUVar38;
		UnityEngine_Vector3_array *pUVar39;
		float *pfVar40;
		UnityEngine_Vector3_o *pUVar41;
		float *pfVar42;
		float fVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		float fVar53;
		undefined4 uVar54;
		float fVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined4 uVar61;
		UnityEngine_Vector3_o UVar62;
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
			if (pTVar28 == null) goto LAB_026c20c0;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pTVar15 =  func_0x02600c80(TMPro_Examples_VertexZoom_<>c__DisplayClass10_0_TypeInfo,method);
			System_Object.ctor(pTVar15);
			this.__8__1 = pTVar15;
			func_0x026009b8(&this.__8__1,pTVar15);
			if ((pTVar28 == null) || (pTVar11 = pTVar28.m_TextComponent, pTVar11 == null)) goto LAB_026c20c0;
			(*(pTVar11.klass.vtable)._106_ForceMeshUpdate.methodPtr) (pTVar11,0,0,(pTVar11.klass.vtable)._106_ForceMeshUpdate.method);
			if (pTVar28.m_TextComponent == null) goto LAB_026c20c0;
			ppTVar34 = &this._textInfo_5__2;
			*ppTVar34 = *(TMPro_TMP_TextInfo_o **)&(pTVar28.m_TextComponent.m_margin).z;
			func_0x026009b8(ppTVar34);
			if (*ppTVar34 == null) goto LAB_026c20c0;
			pTVar9 = TMPro_TMP_TextInfo.CopyMeshInfoVertexData(*ppTVar34);
			this._cachedMeshInfoVertexData_5__3 = pTVar9;
			func_0x026009b8(&this._cachedMeshInfoVertexData_5__3,pTVar9);
			pTVar15 = this.__8__1;
			pSVar20 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
			System_Collections_Generic_List<float>.ctor(pSVar20,Method_System_Collections_Generic_List<float>__ctor__);
			if (pTVar15 == null) goto LAB_026c20c0;
			ppSVar35 = &pTVar15.modifiedCharScale;
			*ppSVar35 = pSVar20;
			func_0x026009b8(ppSVar35,pSVar20);
			pSVar21 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(pSVar21,Method_System_Collections_Generic_List<int>__ctor__);
			this._scaleSortingOrder_5__4 = pSVar21;
			func_0x026009b8(&this._scaleSortingOrder_5__4,pSVar21);
			pTVar28.hasTextChanged = true;
			method = extraout_x1_00;
		}
		if (pTVar28.hasTextChanged != false) {
			if (this._textInfo_5__2 == null) goto LAB_026c20c0;
			pTVar9 = TMPro_TMP_TextInfo.CopyMeshInfoVertexData(this._textInfo_5__2);
			this._cachedMeshInfoVertexData_5__3 = pTVar9;
			func_0x026009b8();
			pTVar28.hasTextChanged = false;
			method = extraout_x1_01;
		}
		pTVar14 = this._textInfo_5__2;
		if (pTVar14 != null) {
			uVar33 = pTVar14.characterCount;
			if (uVar33 == 0) {
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
				UnityEngine_WaitForSeconds.ctor(pIVar12,0.25);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				iVar13 = 1;
		LAB_026c2134:
				this.__1__state = iVar13;
				return true;
			}
			if ((this.__8__1 != null) && (pSVar20 = this.__8__1.modifiedCharScale, pSVar20 != null)) {
				pSVar20._size = 0;
				pSVar20._version = pSVar20._version + 1;
				pSVar21 = this._scaleSortingOrder_5__4;
				if (pSVar21 != null) {
					pSVar21._size = 0;
					pSVar21._version = pSVar21._version + 1;
					if (0 < (int)uVar33) {
						uVar30 = 0;
						lVar31 = 0x194;
						do {
							if ((pTVar14 == null) || (pTVar22 = pTVar14.characterInfo, pTVar22 == null)) goto LAB_026c20c0;
							if ((uint)pTVar22.Length <= uVar30) goto LAB_026c2174;
							if (*(char *)((long)pTVar22.m_Items + lVar31 + -0x20) != '\0') {
								pTVar9 = this._cachedMeshInfoVertexData_5__3;
								if (pTVar9 == null) goto LAB_026c20c0;
								uVar5 = *(uint *)((long)pTVar22 + lVar31 + -0x13c);
								if ((uint)pTVar9.Length <= uVar5) goto LAB_026c2174;
								pUVar23 = pTVar9[(int)uVar5].vertices;
								if (pUVar23 == null) goto LAB_026c20c0;
								uVar6 = *(uint *)((long)pTVar22 + lVar31 + -0x128);
								uVar2 = (uint)pUVar23.Length;
								if ((uVar2 <= uVar6) || (uVar1 = uVar6 + 2, uVar2 <= uVar1)) goto LAB_026c2174;
								uVar50 = pUVar23[(int)uVar6].x;
								uVar51 = pUVar23[(int)uVar6].y;
								fVar43 = pUVar23[(int)uVar6].z;
								pUVar29 = pUVar23.m_Items + (int)uVar1;
								uVar52 = pUVar29.x;
								uVar54 = pUVar29.y;
								pTVar9 = pTVar14.meshInfo;
								if (pTVar9 == null) goto LAB_026c20c0;
								if ((uint)pTVar9.Length <= uVar5) goto LAB_026c2174;
								pUVar39 = pTVar9[(int)uVar5].vertices;
								if (pUVar39 == null) goto LAB_026c20c0;
								if ((uint)pUVar39.Length <= uVar6) goto LAB_026c2174;
								fVar53 = ((float)uVar50 + (float)uVar52) * 0.5;
								fVar55 = ((float)uVar51 + (float)uVar54) * 0.5;
								pUVar41 = pUVar39.m_Items + (int)uVar6;
								pUVar41.x = (float)uVar50 - fVar53;
								pUVar41.y = (float)uVar51 - fVar55;
								pfVar40 = &pUVar39[(int)uVar6].z;
								*pfVar40 = fVar43;
								uVar2 = uVar6 + 1;
								if (((uint)pUVar23.Length <= uVar2) || ((uint)pUVar39.Length <= uVar2)) goto LAB_026c2174;
								uVar44 = pUVar23[(int)uVar2].x;
								uVar47 = pUVar23[(int)uVar2].y;
								fVar43 = pUVar23[(int)uVar2].z;
								pUVar38 = pUVar39.m_Items + (int)uVar2;
								pUVar38.x = (float)uVar44 - fVar53;
								pUVar38.y = (float)uVar47 - fVar55;
								pfVar37 = &pUVar39[(int)uVar2].z;
								*pfVar37 = fVar43;
								if (((uint)pUVar23.Length <= uVar1) || ((uint)pUVar39.Length <= uVar1)) goto LAB_026c2174;
								uVar45 = pUVar29.x;
								uVar48 = pUVar29.y;
								fVar43 = pUVar23[(int)uVar1].z;
								pUVar29 = pUVar39.m_Items + (int)uVar1;
								pUVar29.x = (float)uVar45 - fVar53;
								pUVar29.y = (float)uVar48 - fVar55;
								pfVar32 = &pUVar39[(int)uVar1].z;
								*pfVar32 = fVar43;
								uVar3 = uVar6 + 3;
								if (((uint)pUVar23.Length <= uVar3) || ((uint)pUVar39.Length <= uVar3)) goto LAB_026c2174;
								uVar46 = pUVar23[(int)uVar3].x;
								uVar49 = pUVar23[(int)uVar3].y;
								fVar43 = pUVar23[(int)uVar3].z;
								pUVar36 = pUVar39.m_Items + (int)uVar3;
								pUVar36.x = (float)uVar46 - fVar53;
								pUVar36.y = (float)uVar49 - fVar55;
								pfVar42 = &pUVar39[(int)uVar3].z;
								*pfVar42 = fVar43;
								fVar43 = UnityEngine_Random.Range(1.0,1.5);
								pMVar8 = Method_System_Collections_Generic_List<float>_Add__;
								pTVar15 = this.__8__1;
								if ((pTVar15 == null) || (pSVar20 = pTVar15.modifiedCharScale, pSVar20 == null)) goto LAB_026c20c0;
								pSVar24 = pSVar20._items;
								pSVar20._version = pSVar20._version + 1;
								if (pSVar24 == null) goto LAB_026c20c0;
								uVar7 = pSVar20._size;
								if (uVar7 < (uint)pSVar24.Length) {
									pSVar20._size = uVar7 + 1;
									pSVar24[(int)uVar7] = fVar43;
								}
								else {
									System_Collections_Generic_List<float>.AddWithResize(pSVar20,fVar43, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
									pTVar15 = this.__8__1;
									if (pTVar15 == null) goto LAB_026c20c0;
								}
								pMVar8 = Method_System_Collections_Generic_List<int>_Add__;
								if ((pTVar15.modifiedCharScale == null) || (pSVar21 = this._scaleSortingOrder_5__4, pSVar21 == null)) goto LAB_026c20c0;
								iVar13 = pTVar15.modifiedCharScale._size;
								pSVar16 = pSVar21._items;
								pSVar21._version = pSVar21._version + 1;
								if (pSVar16 == null) goto LAB_026c20c0;
								uVar7 = pSVar21._size;
								iVar13 = iVar13 + -1;
								if (uVar7 < (uint)pSVar16.Length) {
									pSVar21._size = uVar7 + 1;
									pSVar16[(int)uVar7] = iVar13;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(pSVar21,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
								}
								q = UnityEngine_Quaternion.identityQuaternion;
								pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
								UVar62.y = fVar43 * (pUVar17.oneVector).y;
								UVar62.x = fVar43 * (pUVar17.oneVector).x;
								UVar62.z = fVar43 * (pUVar17.oneVector).z;
								UnityEngine_Matrix4x4.TRS(&UStack_120,(UnityEngine_Vector3_o)ZEXT412(0),q,UVar62);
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
								if ((uint)pUVar39.Length <= uVar6) goto LAB_026c2174;
								UVar62 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar41);
								if ((uint)pUVar39.Length <= uVar6) goto LAB_026c2174;
								pUVar41.x = UVar62.x;
								pUVar39[(int)uVar6].y = UVar62.y;
								*pfVar40 = UVar62.z;
								if ((uint)pUVar39.Length <= uVar2) goto LAB_026c2174;
								UVar62 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar38);
								if ((uint)pUVar39.Length <= uVar2) goto LAB_026c2174;
								pUVar38.x = UVar62.x;
								pUVar39[(int)uVar2].y = UVar62.y;
								*pfVar37 = UVar62.z;
								if ((uint)pUVar39.Length <= uVar1) goto LAB_026c2174;
								UVar62 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar29);
								if ((uint)pUVar39.Length <= uVar1) goto LAB_026c2174;
								pUVar29.x = UVar62.x;
								pUVar39[(int)uVar1].y = UVar62.y;
								*pfVar32 = UVar62.z;
								if ((uint)pUVar39.Length <= uVar3) goto LAB_026c2174;
								pfVar4 = &pUVar39[(int)uVar3].y;
								UVar62 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,*pUVar36);
								if ((uint)pUVar39.Length <= uVar3) goto LAB_026c2174;
								pUVar36.x = UVar62.x;
								*pfVar4 = UVar62.y;
								*pfVar42 = UVar62.z;
								if ((uint)pUVar39.Length <= uVar6) goto LAB_026c2174;
								uVar56 = pUVar41.x;
								uVar59 = pUVar41.y;
								fVar43 = *pfVar40;
								pUVar41.x = fVar53 + (float)uVar56;
								pUVar41.y = fVar55 + (float)uVar59;
								*pfVar40 = fVar43 + 0.0;
								if ((uint)pUVar39.Length <= uVar2) goto LAB_026c2174;
								uVar57 = pUVar38.x;
								uVar60 = pUVar38.y;
								fVar43 = *pfVar37;
								pUVar38.x = fVar53 + (float)uVar57;
								pUVar38.y = fVar55 + (float)uVar60;
								*pfVar37 = fVar43 + 0.0;
								if ((uint)pUVar39.Length <= uVar1) goto LAB_026c2174;
								uVar58 = pUVar29.x;
								uVar61 = pUVar29.y;
								fVar43 = *pfVar32;
								pUVar29.x = fVar53 + (float)uVar58;
								pUVar29.y = fVar55 + (float)uVar61;
								*pfVar32 = fVar43 + 0.0;
								if ((uint)pUVar39.Length <= uVar3) goto LAB_026c2174;
								pUVar36.x = fVar53 + UVar62.x;
								*pfVar4 = fVar55 + UVar62.y;
								*pfVar42 = UVar62.z + 0.0;
								pTVar9 = this._cachedMeshInfoVertexData_5__3;
								if (pTVar9 == null) goto LAB_026c20c0;
								if ((uint)pTVar9.Length <= uVar5) goto LAB_026c2174;
								if ((this._textInfo_5__2 == null) || (pTVar25 = this._textInfo_5__2.meshInfo, pTVar25 == null)) goto LAB_026c20c0;
								if ((uint)pTVar25.Length <= uVar5) goto LAB_026c2174;
								pUVar18 = pTVar9[(int)uVar5].uvs0;
								if (pUVar18 == null) goto LAB_026c20c0;
								if ((uint)pUVar18.Length <= uVar6) goto LAB_026c2174;
								pUVar26 = pTVar25[(int)uVar5].uvs0;
								if (pUVar26 == null) goto LAB_026c20c0;
								if ((((((uint)pUVar26.Length <= uVar6) || (pUVar26[(int)uVar6] = pUVar18[(int)uVar6], (uint)pUVar18.Length <= uVar2)) || ((uint)pUVar26.Length <= uVar2)) || ((pUVar26[(int)uVar2] = pUVar18[(int)uVar2], (uint)pUVar18.Length <= uVar1 || ((uint)pUVar26.Length <= uVar1)))) || ((pUVar26[(int)uVar1] = pUVar18[(int)uVar1], (uint)pUVar18.Length <= uVar3 || ((uint)pUVar26.Length <= uVar3)))) goto LAB_026c2174;
								pUVar26[(int)uVar3] = pUVar18[(int)uVar3];
								pTVar9 = this._cachedMeshInfoVertexData_5__3;
								if (pTVar9 == null) goto LAB_026c20c0;
								if ((uint)pTVar9.Length <= uVar5) goto LAB_026c2174;
								if ((this._textInfo_5__2 == null) || (pTVar25 = this._textInfo_5__2.meshInfo, pTVar25 == null)) goto LAB_026c20c0;
								if ((uint)pTVar25.Length <= uVar5) goto LAB_026c2174;
								pUVar19 = pTVar9[(int)uVar5].colors32;
								if (pUVar19 == null) goto LAB_026c20c0;
								if ((uint)pUVar19.Length <= uVar6) goto LAB_026c2174;
								pUVar27 = pTVar25[(int)uVar5].colors32;
								if (pUVar27 == null) goto LAB_026c20c0;
								if (((((uint)pUVar27.Length <= uVar6) || ((&pUVar27[0].rgba)[(int)uVar6] = (&pUVar19[0].rgba)[(int)uVar6], (uint)pUVar19.Length <= uVar2)) || ((uint)pUVar27.Length <= uVar2)) || ((((&pUVar27[0].rgba)[(int)uVar2] = (&pUVar19[0].rgba)[(int)uVar2], (uint)pUVar19.Length <= uVar1 || ((uint)pUVar27.Length <= uVar1)) || (((&pUVar27[0].rgba)[(int)uVar1] = (&pUVar19[0].rgba)[(int)uVar1], (uint)pUVar19.Length <= uVar3 || ((uint)pUVar27.Length <= uVar3)))))) goto LAB_026c2174;
								(&pUVar27[0].rgba)[(int)uVar3] = (&pUVar19[0].rgba)[(int)uVar3];
							}
							pTVar14 = this._textInfo_5__2;
							uVar30 = uVar30 + 1;
							lVar31 = lVar31 + 0x178;
						} while (uVar33 != uVar30);
						if (pTVar14 == null) goto LAB_026c20c0;
					}
					lVar31 = 0;
					uVar33 = 0;
					while (pTVar14.meshInfo != null) {
						if ((int)pTVar14.meshInfo.Length <= (int)uVar33) {
							pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar12,0.1);
							this.__2__current = pIVar12;
							func_0x026009b8(&this.__2__current,pIVar12);
							iVar13 = 2;
							goto LAB_026c2134;
						}
						pTVar15 = this.__8__1;
						if (pTVar15 == null) break;
						pSVar21 = this._scaleSortingOrder_5__4;
						__this_00 = pTVar15.__9__0;
						if (__this_00 == null) {
							__this_00 = func_0x02600c80(System_Comparison<int>_TypeInfo);
							System_Comparison<int>.ctor(__this_00,pTVar15, (longlong) Method_TMPro_Examples_VertexZoom_<>c__DisplayClass10_0_<AnimateVertexColors>b__0__,null);
							pTVar15.__9__0 = __this_00;
							func_0x026009b8(&pTVar15.__9__0,__this_00);
						}
						if (pSVar21 == null) break;
						System_Collections_Generic_List<int>.Sort(pSVar21,__this_00, Method_System_Collections_Generic_List<int>_Sort__);
						if ((this._textInfo_5__2 == null) || (pTVar9 = this._textInfo_5__2.meshInfo, pTVar9 == null)) break;
						pSVar21 = this._scaleSortingOrder_5__4;
						if ((TMPro_TMP_MeshInfo_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((uint)pTVar9.Length <= uVar33) {
		LAB_026c2174:
							ThrowIndexOutOfRangeException();
						}
						TMPro_TMP_MeshInfo.SortGeometry(((long)&pTVar9[0].mesh + lVar31), pSVar21);
						if ((this._textInfo_5__2 == null) || (pTVar9 = this._textInfo_5__2.meshInfo, pTVar9 == null)) break;
						if ((uint)pTVar9.Length <= uVar33) goto LAB_026c2174;
						pUVar10 = *(UnityEngine_Mesh_o **)((long)&pTVar9[0].mesh + lVar31);
						if (pUVar10 == null) break;
						UnityEngine_Mesh.set_vertices(pUVar10,*(UnityEngine_Vector3_array **) ((long)&pTVar9[0].vertices + lVar31));
						if ((this._textInfo_5__2 == null) || (pTVar9 = this._textInfo_5__2.meshInfo, pTVar9 == null)) break;
						if ((uint)pTVar9.Length <= uVar33) goto LAB_026c2174;
						pUVar10 = *(UnityEngine_Mesh_o **)((long)&pTVar9[0].mesh + lVar31);
						if (pUVar10 == null) break;
						UnityEngine_Mesh.set_uv(pUVar10,*(UnityEngine_Vector2_array **) ((long)&pTVar9[0].uvs0 + lVar31));
						if ((this._textInfo_5__2 == null) || (pTVar9 = this._textInfo_5__2.meshInfo, pTVar9 == null)) break;
						if ((uint)pTVar9.Length <= uVar33) goto LAB_026c2174;
						pUVar10 = *(UnityEngine_Mesh_o **)((long)&pTVar9[0].mesh + lVar31);
						if (pUVar10 == null) break;
						UnityEngine_Mesh.set_colors32(pUVar10,*(UnityEngine_Color32_array **) ((long)&pTVar9[0].colors32 + lVar31));
						if ((this._textInfo_5__2 == null) || (pTVar9 = this._textInfo_5__2.meshInfo, pTVar9 == null)) break;
						if ((uint)pTVar9.Length <= uVar33) goto LAB_026c2174;
						pTVar11 = pTVar28.m_TextComponent;
						if (pTVar11 == null) break;
						(*(pTVar11.klass.vtable)._107_UpdateGeometry.methodPtr) (pTVar11,*(undefined8 *)((long)&pTVar9[0].mesh + lVar31),uVar33, (pTVar11.klass.vtable)._107_UpdateGeometry.method);
						pTVar14 = this._textInfo_5__2;
						uVar33 = uVar33 + 1;
						lVar31 = lVar31 + 0x50;
						if (pTVar14 == null) break;
					}
				}
			}
		}
		LAB_026c20c0:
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
		uVar1 = func_0x02600a20(& Method_TMPro_Examples_VertexZoom_<AnimateVertexColors>d__10_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: TMPro.Examples
public class VertexZoom : MonoBehaviour // TypeDefIndex: 82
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
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexZoom_ON_TEXT_CHANGED__,null);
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
		System_Action<object>.ctor(__this_00,this, (longlong)Method_TMPro_Examples_VertexZoom_ON_TEXT_CHANGED__,null);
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

		pSVar1 = TMPro_Examples_VertexZoom.AnimateVertexColors(this,method);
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

	[IteratorStateMachine(typeof(VertexZoom.<AnimateVertexColors>d__10))]
	private IEnumerator AnimateVertexColors()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(TMPro_Examples_VertexZoom_<AnimateVertexColors>d__10_TypeInfo,method);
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

