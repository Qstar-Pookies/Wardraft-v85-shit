// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class KillFeed.Row // TypeDefIndex: 497
{
	// Fields
	public Transform t; // 0x10
	public MeshRenderer glass; // 0x18
	public MeshRenderer border; // 0x20
	public TextMeshPro line; // 0x28
	public float born; // 0x30
	public float width; // 0x34

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KillFeed.<WarmInView>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 498
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KillFeed <>4__this; // 0x20
	private float <until>5__2; // 0x28
	private KillFeed.Row <r>5__3; // 0x30
	[TupleElementNames(new[] { "go", "layer" })]
	private List<ValueTuple<GameObject, int>> <layers>5__4; // 0x38
	private Transform <parent0>5__5; // 0x40
	private Vector3 <pos0>5__6; // 0x48
	private Quaternion <rot0>5__7; // 0x54
	private Vector3 <scale0>5__8; // 0x64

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
		System_ValueTuple_object__int__o item;
		Il2CppObject *x;
		bool bVar2;
		int item2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Camera_o *pUVar4;
		System_Collections_Generic_List_ValueTuple_GameObject__int___o *pSVar5;
		System_Object_array *pSVar6;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Match_KillFeed_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		Wardraft_Match_KillFeed_Row_array *pWVar8;
		System_ValueTuple_GameObject__int__array *pSVar9;
		Wardraft_Match_KillFeed_Row_o *pWVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		int iVar12;
		Wardraft_Match_KillFeed_o *__this_02;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Match_KillFeed_Row_o **ppWVar14;
		UnityEngine_Transform_o *__this_03;
		System_Collections_Generic_List_ValueTuple_GameObject__int___o **ppSVar15;
		UnityEngine_Component_o *__this_04;
		uint uVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Quaternion_o UVar19;
		System_ValueTuple_object__int__o SStack_90;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined8 uStack_68;

		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._list = 0x0;
		uStack_68 = 0;
		SStack_80._current = 0x0;
		if (4 < (uint)this.__1__state) goto LAB_027b5168;
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar17 + 120.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 3;
			goto code_r0x027b4c9c;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 4;
		code_r0x027b4c9c:
			this.__1__state = iVar12;
			return true;
		case 4:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x027b5190;
			__this_02.warming = false;
			if (this._r_5__3 == null) goto code_r0x027b5190;
			pUVar13 = this._r_5__3.t;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
			if (!bVar2) {
				if (((this._r_5__3 == null) || (pUVar13 = this._r_5__3.t, pUVar13 == null)) || (pUVar3 = UnityEngine_Component.get_gameObject(pUVar13), pUVar3 == null)) goto code_r0x027b5190;
				UnityEngine_GameObject.SetActive(pUVar3,false);
				if ((this._r_5__3 == null) || (pUVar13 = this._r_5__3.t, pUVar13 == null)) goto code_r0x027b5190;
				UnityEngine_Transform.SetParent(pUVar13,this._parent0_5__5,false);
				if ((this._r_5__3 == null) || (pUVar13 = this._r_5__3.t, pUVar13 == null)) goto code_r0x027b5190;
				UnityEngine_Transform.set_localPosition(pUVar13,this._pos0_5__6);
				if ((this._r_5__3 == null) || (pUVar13 = this._r_5__3.t, pUVar13 == null)) goto code_r0x027b5190;
				UnityEngine_Transform.set_localRotation(pUVar13,this._rot0_5__7);
				if ((this._r_5__3 == null) || (pUVar13 = this._r_5__3.t, pUVar13 == null)) goto code_r0x027b5190;
				UnityEngine_Transform.set_localScale(pUVar13,this._scale0_5__8);
				if (this._layers_5__4 == null) goto code_r0x027b5190;
				System_Collections_Generic_List<ValueTuple<object,_int>>.GetEnumerator(&SStack_80,this._layers_5__4,  Method_System_Collections_Generic_List<ValueTuple<GameObject,_int>>_GetEnumerator__);
				while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_int>>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<GameObject,_int>>_MoveNext__), x = SStack_80._current, bVar2) {
					iVar12 = (int)uStack_68;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						UnityEngine_GameObject.set_layer(x,iVar12);
					}
				}
				System_Collections_Generic_List_Enumerator<ValueTuple<object,_int>>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<GameObject,_int>>_Dispose__);
			}
			goto LAB_027b5168;
		}
		pUVar4 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
		if ((!bVar2) || (fVar17 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar17)) {
			pUVar4 = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar2) {
				if ((__this_02 == null) || (pWVar8 = __this_02.rows, pWVar8 == null)) {
		code_r0x027b5190:
					ThrowNullReferenceException();
				}
				if ((int)pWVar8.Length == 0) {
		code_r0x027b5194:
					ThrowIndexOutOfRangeException();
				}
				if (pWVar8[0] != null) {
					ppWVar14 = &this._r_5__3;
					*ppWVar14 = pWVar8[0];
					func_0x026009b8(ppWVar14);
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Loading_LoadingScreen.get_Masking();
					iVar12 = 0x1c;
					if (!bVar2) {
						iVar12 = 0;
					}
					pSVar5 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<GameObject,_int>>_TypeInfo);
					System_Collections_Generic_List<ValueTuple<object,_int>>.ctor(pSVar5,  Method_System_Collections_Generic_List<ValueTuple<GameObject,_int>>__ctor__);
					ppSVar15 = &this._layers_5__4;
					*ppSVar15 = pSVar5;
					func_0x026009b8(ppSVar15,pSVar5);
					if (((this._r_5__3 != null) && (pUVar13 = this._r_5__3.t, pUVar13 != null)) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar13,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__), pSVar6 != null)) {
						uVar1 = (uint)pSVar6.Length;
						if (0 < (int)uVar1) {
							uVar16 = 0;
							do {
								if (uVar1 <= uVar16) goto code_r0x027b5194;
								__this_04 = pSVar6[(int)uVar16];
								if (__this_04 == null) goto code_r0x027b5190;
								pSVar5 = *ppSVar15;
								pUVar3 = UnityEngine_Component.get_gameObject(__this_04);
								__this_00 = UnityEngine_Component.get_gameObject(__this_04);
								if (__this_00 == null) goto code_r0x027b5190;
								item2 = UnityEngine_GameObject.get_layer(__this_00);
								SStack_90.Item1 = 0x0;
								SStack_90.Item2 = 0;
								SStack_90._12_4_ = 0;
								in_x3 = Method_System_ValueTuple<GameObject,_int>__ctor__;
								System_ValueTuple<object,_int>.ctor(&SStack_90,pUVar3,item2, Method_System_ValueTuple<GameObject,_int>__ctor__);
								pMVar7 = Method_System_Collections_Generic_List<ValueTuple<GameObject,_int>>_Add__;
								if (pSVar5 == null) goto code_r0x027b5190;
								item.Item2 = SStack_90.Item2;
								item._12_4_ = SStack_90._12_4_;
								item.Item1 = SStack_90.Item1;
								pSVar9 = pSVar5._items;
								pSVar5._version = pSVar5._version + 1;
								if (pSVar9 == null) goto code_r0x027b5190;
								uVar1 = pSVar5._size;
								if (uVar1 < (uint)pSVar9.Length) {
									pSVar5._size = uVar1 + 1;
									pSVar9[(int)uVar1].Item1 = SStack_90.Item1;
									pSVar9[(int)uVar1].Item2 = SStack_90.Item2;
									*(undefined4 *)&pSVar9[(int)uVar1].field_0xc = SStack_90._12_4_;
									func_0x026009b8(pSVar9.m_Items + (int)uVar1,0);
								}
								else {
									in_x3 = *(MethodInfo **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70);
									System_Collections_Generic_List<ValueTuple<object,_int>>.AddWithResize(pSVar5,item, in_x3);
								}
								pUVar3 = UnityEngine_Component.get_gameObject(__this_04);
								if (pUVar3 == null) goto code_r0x027b5190;
								UnityEngine_GameObject.set_layer(pUVar3,iVar12);
								uVar1 = (uint)pSVar6.Length;
								uVar16 = uVar16 + 1;
							} while ((int)uVar16 < (int)uVar1);
						}
						if ((*ppWVar14 != null) && (pUVar13 = (*ppWVar14).t, pUVar13 != null)) {
							pUVar13 = UnityEngine_Transform.get_parent(pUVar13);
							this._parent0_5__5 = pUVar13;
							func_0x026009b8(&this._parent0_5__5,pUVar13);
							if ((this._r_5__3 != null) && (pUVar13 = this._r_5__3.t, pUVar13 != null)) {
								UVar18 = UnityEngine_Transform.get_localPosition(pUVar13);
								pWVar10 = this._r_5__3;
								(this._pos0_5__6).x = UVar18.x;
								(this._pos0_5__6).y = UVar18.y;
								(this._pos0_5__6).z = UVar18.z;
								if ((pWVar10 != null) && (pUVar13 = pWVar10.t, pUVar13 != null)) {
									UVar19 = UnityEngine_Transform.get_localRotation(pUVar13);
									pWVar10 = this._r_5__3;
									(this._rot0_5__7).x = UVar19.x;
									(this._rot0_5__7).y = UVar19.y;
									(this._rot0_5__7).z = UVar19.z;
									(this._rot0_5__7).w = UVar19.w;
									if ((pWVar10 != null) && (pUVar13 = pWVar10.t, pUVar13 != null)) {
										UVar18 = UnityEngine_Transform.get_localScale(pUVar13);
										(this._scale0_5__8).x = UVar18.x;
										(this._scale0_5__8).y = UVar18.y;
										(this._scale0_5__8).z = UVar18.z;
										__this_02.warming = true;
										pWVar10 = this._r_5__3;
										__this_01 =  System_String.Concat(__this_02.nameOpen,"<noparse>WARM</noparse></color> shot WARM");
										Wardraft_Match_KillFeed.Layout(__this_01,pWVar10,__this_01,in_x3);
										if ((this._r_5__3 != null) && (pUVar4 != null)) {
											__this_03 = this._r_5__3.t;
											pUVar13 = UnityEngine_Component.get_transform(pUVar4);
											if (__this_03 != null) {
												pMVar7 = 0x0;
												UnityEngine_Transform.SetParent(__this_03,pUVar13,false);
												if ((*ppWVar14 != null) && (pUVar13 = (*ppWVar14).t, pUVar13 != null)) {
													UnityEngine_Transform.set_localPosition(pUVar13,(UnityEngine_Vector3_o)(ZEXT412(0x3f19999a) << 0x40));
													if (*ppWVar14 != null) {
														pUVar13 = (*ppWVar14).t;
														if (pUVar13 != null) {
															UnityEngine_Transform.set_localRotation(pUVar13,UnityEngine_Quaternion. identityQuaternion);
															if (*ppWVar14 != null) {
																pUVar13 = (*ppWVar14).t;
																if (pUVar13 != null) {
																	pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
																	UVar18.z = (pUVar11.oneVector).z * 0.002;
																	UVar18.y = (pUVar11.oneVector).y * 0.002;
																	UVar18.x = (pUVar11.oneVector).x * 0.002;
																	UnityEngine_Transform.set_localScale(pUVar13,UVar18);
																	Wardraft_Match_KillFeed.Alpha(__this_02,*ppWVar14,1.0,pMVar7);
																	if (((*ppWVar14 != null) && (pUVar13 = (*ppWVar14).t, pUVar13 != null)) && (pUVar3 = UnityEngine_Component.get_gameObject(pUVar13), pUVar3 != null)) {
																		UnityEngine_GameObject.SetActive(pUVar3,true);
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
										}
									}
								}
							}
						}
					}
					goto code_r0x027b5190;
				}
			}
		LAB_027b5168:
			bVar2 = false;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			this.__1__state = 1;
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_KillFeed_<WarmInView>d__15_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Match
public sealed class KillFeed : MonoBehaviour // TypeDefIndex: 499
{
	// Fields
	private const int Pool = 6;
	private const float RowH = 0.034;
	private const float Pad = 0.012;
	private const float MaxText = 0.46;
	private Transform root; // 0x20
	private readonly KillFeed.Row[] rows; // 0x28
	private int next; // 0x30
	private readonly HeadFollow follow; // 0x38
	private CombatNetwork hooked; // 0x40
	private MaterialPropertyBlock mpb; // 0x48
	private static readonly int ColorId; // 0x0
	private bool warming; // 0x50
	private string nameOpen; // 0x58
	private const char NameStart = '\x1';
	private const char NameEnd = '\x2';
	private static readonly Func<int, string> markedName; // 0x8
	[CompilerGenerated]
	private static string <LastLine>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <LinesShown>k__BackingField; // 0x18

	// Properties
	private static DeathmatchSettings S { get; }
	public static string LastLine { get; set; }
	public static int LinesShown { get; set; }

	// Methods

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	private void Start()
	{
		UnityEngine_Vector3_o local;
		UnityEngine_Color_o color;
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Match_KillFeed_Row_o *__this_01;
		System_String_o *pSVar4;
		UnityEngine_MeshRenderer_o *pUVar5;
		TMPro_TextMeshPro_o *pTVar6;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *method_00;
		Wardraft_Match_KillFeed_Row_array *pWVar7;
		UnityEngine_Transform_o **ppUVar8;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o **ppUVar9;
		UnityEngine_MeshRenderer_o **ppUVar10;
		TMPro_TextMeshPro_o **ppTVar11;
		UnityEngine_Material_o *mat;
		float fVar12;
		UnityEngine_Mesh_o *pUStack_b0;
		uint uStack_a4;

		pUStack_b0 = 0x0;
		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		this.mpb = __this_00;
		func_0x026009b8(&this.mpb,__this_00);
		pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar2,"[KillFeed]");
		if (pUVar2 != null) {
			pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar8 = &this.root;
			*ppUVar8 = pUVar3;
			func_0x026009b8(ppUVar8,pUVar3);
			__this_02 = *ppUVar8;
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (__this_02 != null) {
				UnityEngine_Transform.SetParent(__this_02,pUVar3,false);
				uStack_a4 = 0;
				while( true ) {
					__this_01 =  func_0x02600c80(Wardraft_Match_KillFeed_Row_TypeInfo);
					System_Object.ctor(__this_01);
					pSVar4 = System_Int32.ToString((int)&uStack_a4);
					pSVar4 = System_String.Concat("Row",pSVar4);
					pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar2,pSVar4);
					if ((pUVar2 == null) || (pUVar3 = UnityEngine_GameObject.get_transform(pUVar2), __this_01 == null)) break;
					ppUVar9 = &__this_01.t;
					*ppUVar9 = pUVar3;
					func_0x026009b8(ppUVar9,pUVar3);
					if ((*ppUVar9 == null) || (UnityEngine_Transform.SetParent(*ppUVar9,*ppUVar8,false), pWVar1 == null)) break;
					pUVar3 = *ppUVar9;
					mat = pWVar1.frostMaterial;
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = Wardraft_Combat_FrostUi.Part(pUVar3,"Glass",mat,0xfd8,&pUStack_b0);
					ppUVar10 = &__this_01.glass;
					*ppUVar10 = pUVar5;
					func_0x026009b8(ppUVar10,pUVar5);
					if ((*ppUVar10 == null) || (pUVar3 = UnityEngine_Component.get_transform(*ppUVar10), pUVar3 == null)) break;
					UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)(ZEXT412(0x3b03126f) << 0x40));
					pUVar5 = Wardraft_Combat_FrostUi.Part(__this_01.t,"Border",pWVar1.uiMaterial,0xfd9,&pUStack_b0);
					__this_01.border = pUVar5;
					func_0x026009b8();
					pUVar3 = __this_01.t;
					fVar12 = pWVar1.popupNameSize;
					local = UnityEngine_Vector3.zeroVector;
					color = pWVar1.subColor;
					if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pTVar6 = Wardraft_Match_MatchUi.Text(pUVar3,"Line",local, (UnityEngine_Vector2_o)0x3d0b43963eeb851f,fVar12 * 0.62,0.0,color,0x202, false,0);
					ppTVar11 = &__this_01.line;
					*ppTVar11 = pTVar6;
					func_0x026009b8(ppTVar11,pTVar6);
					if (*ppTVar11 == null) break;
					TMPro_TMP_Text.set_characterSpacing(*ppTVar11,1.0);
					if (*ppTVar11 == null) break;
					TMPro_TMP_Text.set_richText(*ppTVar11,true);
					if ((*ppUVar9 == null) || (pUVar2 = UnityEngine_Component.get_gameObject(*ppUVar9), pUVar2 == null)) break;
					UnityEngine_GameObject.SetActive(pUVar2,false);
					pWVar7 = this.rows;
					if (pWVar7 == null) break;
					pWVar7[(int)uStack_a4] = __this_01;
					func_0x026009b8(pWVar7.m_Items + (int)uStack_a4,__this_01);
					uStack_a4 = uStack_a4 + 1;
					if (5 < (int)uStack_a4) {
						pSVar4 = UnityEngine_ColorUtility.ToHtmlStringRGB(pWVar1.titleColor);
						pSVar4 = System_String.Concat("<color=#",pSVar4,">");
						this.nameOpen = pSVar4;
						func_0x026009b8();
						routine = Wardraft_Match_KillFeed.WarmInView(this,method_00);
						UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(KillFeed.<WarmInView>d__15))]
	private IEnumerator WarmInView()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Match_KillFeed_<WarmInView>d__15_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static string MarkedName(int actor)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		bool bVar7;

		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo,method);
		}
		pSVar3 = Wardraft_Combat_PlayerNames.Of(actor);
		pSVar2 = "";
		pSVar4 = "";
		pSVar6 = pSVar3;
		pSVar5 = "";
		if ((((("" != null) && (""._stringLength != 0)) && (pSVar6 = "", pSVar3 != null)) && ((pSVar3._stringLength != 0 && (pSVar5 = pSVar3, "" != null)))) && (""._stringLength != 0)) {
			pSVar5 =  func_0x026167fc(pSVar3._stringLength + ""._stringLength + ""._stringLength);
			FUN_049b0c54(pSVar5,0,pSVar4);
			FUN_049b0c54(pSVar5,pSVar4._stringLength,pSVar3);
			FUN_049b0c54(pSVar5,pSVar3._stringLength + pSVar4._stringLength,pSVar2);
			return pSVar5;
		}
		if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
			bVar7 = true;
		}
		else {
			bVar7 = false;
		}
		if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
			pSVar5 = pSVar6;
			if (bVar7) {
				pSVar5 = string.Empty;
			}
		}
		else if (!bVar7) {
			iVar1 = pSVar6._stringLength;
			pSVar4 = func_0x026167fc(pSVar5._stringLength + iVar1);
			FUN_049b0c54(pSVar4,0,pSVar6);
			FUN_049b0c54(pSVar4,iVar1,pSVar5);
			pSVar5 = pSVar4;
		}
		return pSVar5;
	}

	[CompilerGenerated]
	public static string get_LastLine()
	{
		if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_KillFeed._LastLine_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastLine(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_KillFeed_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Match_KillFeed._LastLine_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_LinesShown()
	{
		if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_KillFeed._LinesShown_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LinesShown(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_KillFeed_TypeInfo,method);
		}
		Wardraft_Match_KillFeed._LinesShown_k__BackingField = value;
		return;
	}

	public void Clear()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Match_KillFeed_Row_array *pWVar1;
		ulong uVar2;

		uVar2 = 0;
		while (pWVar1 = this.rows, pWVar1 != null) {
			if (pWVar1[uVar2] != null) {
				__this_00 = pWVar1[uVar2].t;
				if ((__this_00 == null) || (__this_01 = UnityEngine_Component.get_gameObject(__this_00), __this_01 == null)) break;
				UnityEngine_GameObject.SetActive(__this_01,false);
			}
			uVar2 = uVar2 + 1;
			if (uVar2 == 6) {
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnKilled(KillInfo k)
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		Wardraft_Combat_DeathScreenSettings_o *s;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o **ppSVar7;
		Wardraft_Match_KillFeed_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *method_00;
		Wardraft_Match_KillFeed_Row_array *pWVar8;
		uint uVar9;
		Wardraft_Match_MatchDirector_o *__this_02;
		Wardraft_Match_KillFeed_Row_o *r;
		System_Func_int__string__o *nameOf;
		float fVar10;
		Wardraft_Combat_KillInfo_o WStack_80;
		Wardraft_Combat_KillInfo_o WStack_60;
		undefined2 auStack_34 [2];

		auStack_34[0] = 0;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(__this_02,null);
		if (bVar3) {
			return;
		}
		if (__this_02 != null) {
			bVar3 = Wardraft_Match_MatchDirector.get_Running(__this_02);
			if (!bVar3) {
				return;
			}
			if (__this_02._Phase_k__BackingField != 2) {
				return;
			}
			pWVar8 = this.rows;
			if (pWVar8 != null) {
				uVar1 = (uint)pWVar8.Length;
				if (uVar1 != 0) {
					if (pWVar8[0] == null) {
						return;
					}
					uVar9 = this.next;
					if ((this.warming != false) && (uVar9 == 0)) {
						uVar9 = 1;
						this.next = 1;
					}
					if (uVar9 < uVar1) {
						r = pWVar8[(int)uVar9];
						this.next = (int)(uVar9 + 1) % 6;
						WStack_60.cause = k.cause;
						WStack_60.self = k.self;
						WStack_60.headshot = k.headshot;
						WStack_60._11_1_ = k.field_0xb;
						WStack_60.time = k.time;
						WStack_60.victim = k.victim;
						WStack_60.killer = k.killer;
						WStack_60.thrown = k.thrown;
						WStack_60._25_7_ = *(undefined7 *)&k.field_0x19;
						WStack_60.weapon = k.weapon;
						if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						nameOf = Wardraft_Match_KillFeed.markedName;
						s = Wardraft_Combat_DeathScreenSettings.Get();
						if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
						}
						WStack_80.cause = WStack_60.cause;
						WStack_80.self = WStack_60.self;
						WStack_80.headshot = WStack_60.headshot;
						WStack_80._11_1_ = WStack_60._11_1_;
						WStack_80.time = WStack_60.time;
						WStack_80.victim = WStack_60.victim;
						WStack_80.killer = WStack_60.killer;
						WStack_80.thrown = WStack_60.thrown;
						WStack_80._25_7_ = WStack_60._25_7_;
						WStack_80.weapon = WStack_60.weapon;
						pSVar4 = Wardraft_Combat_DeathMessages.Sentence(&WStack_80,false,nameOf,s);
						auStack_34[0] = 1;
						if ((char_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(char_TypeInfo);
						}
						pSVar5 = System_Char.ToString((ushort)auStack_34);
						if (pSVar4 != null) {
							pSVar5 = System_String.Replace(pSVar4,pSVar5,"");
							auStack_34[0] = 2;
							pSVar6 = System_Char.ToString((ushort)auStack_34);
							if (pSVar5 != null) {
								pSVar5 = System_String.Replace(pSVar5,pSVar6,"");
								if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppSVar7 = &Wardraft_Match_KillFeed._LastLine_k__BackingField;
								*ppSVar7 = pSVar5;
								func_0x026009b8(ppSVar7,pSVar5);
								if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar2 = Wardraft_Match_KillFeed._LinesShown_k__BackingField;
								if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Match_KillFeed._LinesShown_k__BackingField = iVar2 + 1;
								auStack_34[0] = 1;
								pSVar5 = System_Char.ToString((ushort)auStack_34);
								pSVar6 = System_String.Concat(this.nameOpen,"<noparse>");
								pSVar4 = System_String.Replace(pSVar4,pSVar5,pSVar6);
								auStack_34[0] = 2;
								pSVar5 = System_Char.ToString((ushort)auStack_34);
								if (pSVar4 != null) {
									method_00 = 0x0;
									__this_00 =  System_String.Replace(pSVar4,pSVar5,"</noparse></color>");
									Wardraft_Match_KillFeed.Layout(__this_00,r,__this_00,method_00);
									fVar10 = UnityEngine_Time.get_time();
									if (r != null) {
										r.born = fVar10;
										if ((r.t != null) && (__this_01 = UnityEngine_Component.get_gameObject(r.t), __this_01 != null)) {
											UnityEngine_GameObject.SetActive(__this_01,true);
											return;
										}
									}
								}
							}
						}
						goto LAB_027b3e18;
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_027b3e18:
		ThrowNullReferenceException();
	}

	private void Layout(KillFeed.Row r, string text)
	{
		UnityEngine_Color_o UVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		UnityEngine_Color_o top;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Combat_DeathScreenSettings_o *pWVar5;
		UnityEngine_MeshFilter_o *pUVar6;
		UnityEngine_Mesh_o *m;
		System_String_o *method_00;
		undefined4 uVar7;
		TMPro_TextMeshPro_o *t;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;

		method_00 = text;
		if (r != null) {
			t = r.line;
			if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = Wardraft_Match_KillFeed.Fit(t,text,method_00);
			this = 0x0;
			if ((r.line != null) && (pUVar4 = TMPro_TextMeshPro.get_transform(r.line), this = 0x0, pUVar4 != null)) {
				fVar8 = fVar8 + 0.012 + 0.012;
				fVar9 = fVar8 * -0.5;
				value.y = 0.0;
				value.z = 0.0;
				value.x = fVar9;
				UnityEngine_Transform.set_localPosition(pUVar4,value);
				pWVar5 = Wardraft_Combat_DeathScreenSettings.Get();
				this = pWVar5;
				if ((r.glass != null) && (pUVar4 = UnityEngine_Component.get_transform(r.glass), this = 0x0, pUVar4 != null)) {
					value_00.y = 0.0;
					value_00.x = fVar9;
					value_00.z = 0.002;
					UnityEngine_Transform.set_localPosition(pUVar4,value_00);
					this = 0x0;
					if ((r.border != null) && (pUVar4 = UnityEngine_Component.get_transform(r.border), this = 0x0, pUVar4 != null)) {
						value_01.y = 0.0;
						value_01.z = 0.0;
						value_01.x = fVar9;
						UnityEngine_Transform.set_localPosition(pUVar4,value_01);
						this = 0x0;
						if (r.glass != null) {
							pUVar6 =  UnityEngine_Component.GetComponent<object>(r.glass,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
							this = 0x0;
							if (pUVar6 != null) {
								this =  UnityEngine_MeshFilter.get_sharedMesh(pUVar6);
								if (pWVar5 != null) {
									UVar1 = pWVar5.popupBottom;
									top = pWVar5.popupTop;
									if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Combat_FrostUi.RoundedRect(this,fVar8,0.034,0.01,UVar1,top,0.0015,0.08,6);
									this = 0x0;
									if ((r.border != null) && (pUVar6 =  UnityEngine_Component.GetComponent<object>(r.border,  Method_UnityEngine_Component_GetComponent<MeshFilter>__), this = 0x0, pUVar6 != null)) {
										m = UnityEngine_MeshFilter.get_sharedMesh(pUVar6);
										uVar7 = (pWVar5.popupBorderTop).b;
										uVar2 = (pWVar5.popupBorderTop).r;
										uVar3 = (pWVar5.popupBorderTop).g;
										UVar1.g = (float)uVar3;
										UVar1.r = (float)uVar2;
										UVar1.b = (float)uVar7;
										UVar1.a = (pWVar5.popupBorderTop).a;
										Wardraft_Combat_FrostUi.RoundedBorder(m,fVar8,0.034,0.01,0.0014,pWVar5.popupBorderBottom,UVar1,6);
										r.width = fVar8;
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	private static float Fit(TextMeshPro t, string s)
	{
		Wardraft_Combat_DeathScreenSettings_o *pWVar1;
		UnityEngine_RectTransform_o *pUVar2;
		float fVar3;
		float fVar4;
		float value;
		UnityEngine_Vector2_o value_00;

		pWVar1 = Wardraft_Combat_DeathScreenSettings.Get();
		if ((pWVar1 != null) && (t != null))
		{
			value = pWVar1.popupNameSize * 0.62;
			TMPro_TMP_Text.set_fontSize(t,value);
			(*(t.klass.vtable)._66_set_text.methodPtr)(t,s,(t.klass.vtable)._66_set_text.method);
			pUVar2 = TMPro_TMP_Text.get_rectTransform(t);
			if (pUVar2 != null) {
				UnityEngine_RectTransform.set_sizeDelta(pUVar2,(UnityEngine_Vector2_o)0x3d0b43963eeb851f);
				(*(t.klass.vtable)._106_ForceMeshUpdate.methodPtr) (t,0,0,(t.klass.vtable)._106_ForceMeshUpdate.method);
				fVar3 = (float)(*(t.klass.vtable)._84_get_preferredWidth.methodPtr) (t,(t.klass.vtable)._84_get_preferredWidth.method);
				if (0.46 < fVar3) {
					fVar4 = ((value * 0.46) / fVar3) * 0.98;
					fVar3 = value * 0.7;
					if (value * 0.7 <= fVar4) {
						fVar3 = fVar4;
					}
					TMPro_TMP_Text.set_fontSize(t,fVar3);
					(*(t.klass.vtable)._106_ForceMeshUpdate.methodPtr) (t,0,0,(t.klass.vtable)._106_ForceMeshUpdate.method);
					fVar3 = (float)(*(t.klass.vtable)._84_get_preferredWidth.methodPtr) (t,(t.klass.vtable)._84_get_preferredWidth.method);
					if (0.46 < fVar3) {
						fVar3 = 0.46;
					}
				}
				pUVar2 = TMPro_TMP_Text.get_rectTransform(t);
				if (pUVar2 != null) {
					value_00.x = fVar3 + 0.004;
					value_00.y = 0.034;
					UnityEngine_RectTransform.set_sizeDelta(pUVar2,value_00);
					return fVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		int iVar1;
		uint uVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		System_Action_KillInfo__o *pSVar5;
		Wardraft_Match_DeathmatchSettings_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Camera_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_Match_KillFeed_Row_array *pWVar8;
		long lVar9;
		UnityEngine_Transform_o *x_00;
		Wardraft_Combat_CombatNetwork_o **ppWVar10;
		UnityEngine_Transform_o *pUVar11;
		Wardraft_Match_KillFeed_Row_o *r;
		Wardraft_Match_HeadFollow_o *pWVar12;
		Wardraft_Combat_CombatNetwork_o *pWVar13;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		int iVar14;
		int iVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		pWVar13 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		ppWVar10 = &this.hooked;
		__this_00 = *ppWVar10;
		if (pWVar13 != __this_00) {
			if (__this_00 != null) {
				pSVar5 = func_0x02600c80(System_Action<KillInfo>_TypeInfo);
				System_Action<KillInfo>.ctor(pSVar5,this,(longlong)Method_Wardraft_Match_KillFeed_OnKilled__, 0x0);
				Wardraft_Combat_CombatNetwork.remove_PlayerKilled(__this_00,pSVar5);
			}
			*ppWVar10 = pWVar13;
			func_0x026009b8(ppWVar10,pWVar13);
			pWVar13 = *ppWVar10;
			if (pWVar13 != null) {
				pSVar5 = func_0x02600c80(System_Action<KillInfo>_TypeInfo);
				System_Action<KillInfo>.ctor(pSVar5,this,(longlong)Method_Wardraft_Match_KillFeed_OnKilled__, 0x0);
				Wardraft_Combat_CombatNetwork.add_PlayerKilled(pWVar13,pSVar5);
			}
		}
		pUVar11 = this.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar4) {
			return;
		}
		fVar19 = UnityEngine_Time.get_time();
		if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar6 != null) {
			fVar22 = pWVar6.feedStay;
			pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar6 != null) {
				fVar23 = pWVar6.feedFade;
				iVar14 = 0;
				iVar15 = -1;
				do {
					pWVar8 = this.rows;
					if (pWVar8 == null) goto LAB_027b46e0;
					iVar1 = iVar15 + this.next;
					lVar9 = (long)iVar1 * 0x2aaaaaab;
					uVar2 = (int)(char)((char)iVar1 + ((char)((ulong)lVar9 >> 0x20) - (char)(lVar9 >> 0x3f)) * -6 + '\x06') % 6;
					r = pWVar8[(byte)uVar2];
					if ((this.warming == false) || (r != pWVar8[0])) {
						if (r == null) goto LAB_027b46e0;
						pUVar11 = r.t;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
						if (!bVar4) {
							if ((r.t == null) || (pUVar7 = UnityEngine_Component.get_gameObject(r.t), pUVar7 == null)) goto LAB_027b46e0;
							bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar7);
							if (bVar4) {
								fVar26 = fVar19 - r.born;
								if (fVar26 <= fVar22 + fVar23) {
									if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
									if (pWVar6 == null) goto LAB_027b46e0;
									if (iVar14 < pWVar6.feedMaxRows) {
										if (fVar26 <= fVar22) {
											fVar26 = fVar26 / 0.12;
											fVar24 = 0.0;
											if ((0.0 <= fVar26) && (fVar24 = fVar26, 1.0 < fVar26)) {
												fVar24 = 1.0;
											}
										}
										else {
											fVar24 = 1.0 - (fVar26 - fVar22) / fVar23;
										}
										Wardraft_Match_KillFeed.Alpha(this,r,fVar24,method_00);
										if (r.t != null) {
											auVar3._4_8_ = 0;
											auVar3._0_4_ = (float)iVar14 * 0.040000003;
											UnityEngine_Transform.set_localPosition(r.t,(UnityEngine_Vector3_o)(auVar3 << 0x20));
											iVar14 = iVar14 + 1;
											goto LAB_027b45ac;
										}
										goto LAB_027b46e0;
									}
								}
								if ((r.t == null) || (pUVar7 = UnityEngine_Component.get_gameObject(r.t), pUVar7 == null)) goto LAB_027b46e0;
								UnityEngine_GameObject.SetActive(pUVar7,false);
							}
						}
					}
		LAB_027b45ac:
					iVar15 = iVar15 + -1;
				} while (iVar15 != -7);
				if (iVar14 != 0) {
					x = UnityEngine_Camera.get_main();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar4) {
						if (x != null) {
							pWVar12 = this.follow;
							x_00 = this.root;
							pUVar11 = UnityEngine_Component.get_transform(x);
							if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_KillFeed_TypeInfo);
							}
							pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
							if (pWVar6 != null) {
								fVar19 = pWVar6.feedDistance;
								pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
								if (pWVar6 != null) {
									fVar22 = pWVar6.feedRight;
									pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
									if (pWVar6 != null) {
										fVar23 = pWVar6.feedDown;
										uVar20 = 0;
										pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
										if (pWVar6 != null) {
											fVar24 = pWVar6.feedFollowRate;
											fVar26 = UnityEngine_Time.get_deltaTime();
											if (pWVar12 != null) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Equality(x_00,null);
												if (!bVar4) {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar4 = UnityEngine_Object.op_Equality(pUVar11, 0x0);
													if (!bVar4) {
														if (pUVar11 != null) {
															UVar27 = UnityEngine_Transform.get_forward(pUVar11);
															fVar16 = (float)func_0x05699b90(UVar27.x,CONCAT44(uVar20,UVar27.z));
															fVar21 = UVar27.y;
															if (UVar27.y < -1.0) {
																fVar21 = -1.0;
															}
															fVar17 = (float)func_0x05699bc0(fVar21);
															fVar17 = fVar17 * -57.29578;
															fVar21 = fVar17;
															if (60.0 < fVar17) {
																fVar21 = 60.0;
															}
															if (fVar17 < -60.0) {
																fVar21 = -60.0;
															}
															if (pWVar12.init == false) {
																pWVar12.init = true;
																fVar17 = fVar16 * 57.29578;
																fVar18 = fVar21;
															}
															else {
																fVar17 = pWVar12.yaw;
																fVar18 = pWVar12.pitch;
															}
															fVar16 = fVar16 * 57.29578 - fVar17;
															fVar16 = fVar16 + (float)(int)(fVar16 / 360.0) * -360.0;
															fVar21 = fVar21 - fVar18;
															if (fVar16 < 0.0) {
																fVar16 = 0.0;
															}
															fVar25 = fVar16 + -360.0;
															if (fVar16 <= 180.0) {
																fVar25 = fVar16;
															}
															fVar26 = (float)func_0x05699b80(-fVar24 * fVar26);
															fVar26 = 1.0 - fVar26;
															if (ABS(fVar25) <= 14.0) {
																fVar24 = fVar26 * fVar25 * 0.15;
															}
															else {
																fVar24 = 14.0;
																if (fVar25 < 0.0) {
																	fVar24 = -14.0;
																}
																fVar24 = fVar26 * (fVar25 - fVar24);
															}
															pWVar12.yaw = fVar17 + fVar24;
															if (ABS(fVar21) <= 14.0) {
																fVar16 = 0.15;
																fVar26 = fVar26 * fVar21;
															}
															else {
																fVar16 = 14.0;
																if (fVar21 < 0.0) {
																	fVar16 = -14.0;
																}
																fVar16 = fVar21 - fVar16;
															}
															fVar18 = fVar18 + fVar26 * fVar16;
															pWVar12.pitch = fVar18;
															UVar27.x = (fVar18 + fVar23) * 0.017453292;
															UVar27.y = (fVar17 + fVar24 + fVar22) * 0.017453292;
															UVar27.z = 0.0;
															rotation = UnityEngine_Quaternion.Internal_FromEulerRad(UVar27);
															UVar27 = UnityEngine_Transform.get_position(pUVar11);
															UVar28 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3_TypeInfo.static_fields .forwardVector);
															UVar29 = UnityEngine_Transform.get_position(pUVar11);
															forward.y = (UVar27.y + UVar28.y * fVar19) - UVar29.y;
															forward.x = (UVar27.x + UVar28.x * fVar19) - UVar29.x;
															forward.z = (UVar27.z + UVar28.z * fVar19) - UVar29.z;
															UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
															if (x_00 != null) {
																if (pcRam0000000005e1b380 == (code *)0x0) {
																	pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
																}
																(*pcRam0000000005e1b380) (x_00,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
																return;
															}
														}
														ThrowNullReferenceException();
													}
												}
												return;
											}
										}
									}
								}
							}
						}
						goto LAB_027b46e0;
					}
				}
				return;
			}
		}
		LAB_027b46e0:
		ThrowNullReferenceException();
	}

	private void Alpha(KillFeed.Row r, float a)
	{
		UnityEngine_MeshRenderer_o *pUVar1;
		Wardraft_Match_KillFeed_Row_o *extraout_x1;
		Wardraft_Match_KillFeed_Row_o *extraout_x1_00;
		Wardraft_Match_KillFeed_Row_o *method_00;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		TMPro_TextMeshPro_o *t;
		UnityEngine_Color_o value;

		method_00 = r;
		if (r != null) {
			t = r.line;
			if ((Wardraft_Match_KillFeed_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			Wardraft_Match_KillFeed.SetA(t,a,method_00);
			if (this.mpb != null) {
				value.a = a;
				value.b = 1.0;
				value.r = 1.0;
				value.g = 1.0;
				UnityEngine_MaterialPropertyBlock.SetColor(this.mpb,Wardraft_Match_KillFeed.ColorId,value);
				if (r.glass != null) {
					UnityEngine_Renderer.SetPropertyBlock(r.glass,this.mpb);
					pUVar1 = r.border;
					if (pUVar1 != null) {
						pUVar2 = this.mpb;
						if (pcRam0000000005e1a1c0 == (code *)0x0) {
							pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam0000000005e1a1c0)(pUVar1,pUVar2);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetA(TextMeshPro t, float a)
	{
		float in_s3;

		(*(t.klass.vtable)._22_get_color.methodPtr)(t,(t.klass.vtable)._22_get_color.method);
		if (0.004 <= ABS(in_s3 - a)) {
			(*(t.klass.vtable)._23_set_color.methodPtr)(t,(t.klass.vtable)._23_set_color.method);
			return;
		}
		return;
	}

	public void .ctor()
	{
		Wardraft_Match_KillFeed_Row_array *pWVar1;
		Wardraft_Match_HeadFollow_o *__this_00;

		pWVar1 =  func_0x02600adc(Wardraft_Match_KillFeed_Row___TypeInfo,6);
		this.rows = pWVar1;
		func_0x026009b8();
		__this_00 = func_0x02600c80(Wardraft_Match_HeadFollow_TypeInfo);
		System_Object.ctor(__this_00);
		this.follow = __this_00;
		func_0x026009b8(&this.follow,__this_00);
		this.nameOpen = "<color=#FFFFFF>";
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
		int iVar4;
		System_Func_int__string__o *this;
		System_Func_int__string__o **ppSVar5;

		iVar4 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_Match_KillFeed.ColorId = iVar4;
		this = func_0x02600c80(System_Func<int,_string>_TypeInfo);
		System_Func<int,_object>.ctor(this,0x0, (longlong)Method_Wardraft_Match_KillFeed_MarkedName__,null);
		ppSVar5 = &Wardraft_Match_KillFeed.markedName;
		*ppSVar5 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

