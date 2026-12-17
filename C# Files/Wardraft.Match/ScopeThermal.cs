// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class ScopeThermal : MonoBehaviour // TypeDefIndex: 542
{
	// Fields
	private static readonly int RangeId; // 0x0
	private CommandBuffer cb; // 0x20
	private Material mat; // 0x28
	private Camera attached; // 0x30
	private bool prewarmed; // 0x38
	[CompilerGenerated]
	private int <PlayersDrawn>k__BackingField; // 0x3C

	// Properties
	public int PlayersDrawn { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_PlayersDrawn()
	{
		return this._PlayersDrawn_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PlayersDrawn(int value)
	{
		this._PlayersDrawn_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Action_Camera__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_Camera__o *pSVar6;
		MethodInfo *extraout_x1;

		pSVar3 = func_0x02600c80(System_Action<Camera>_TypeInfo,method);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Match_ScopeThermal_Fill__,null);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.add_ScopeRendering(pSVar3);
		__this_00 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(__this_00,this,(longlong)Method_Wardraft_Match_ScopeThermal_Done__, 0x0);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Weapons_ScopeView.ScopeRendered;
		do {
			pSVar4 = System_Delegate.Combine(pSVar3,__this_00);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x02600b70(pSVar4,System_Action<Camera>_TypeInfo);
				if (lVar5 == 0) {
					ThrowInvalidCastException(pSVar4,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendered, lVar5,pSVar3);
			bVar2 = pSVar3 != pSVar6;
			pSVar3 = pSVar6;
		} while (bVar2);
		return;
	}

	private void OnDisable()
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Action_Camera__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_Camera__o *pSVar6;
		MethodInfo *extraout_x1;

		pSVar3 = func_0x02600c80(System_Action<Camera>_TypeInfo,method);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Match_ScopeThermal_Fill__,null);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.remove_ScopeRendering(pSVar3);
		__this_00 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(__this_00,this,(longlong)Method_Wardraft_Match_ScopeThermal_Done__, 0x0);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Weapons_ScopeView.ScopeRendered;
		do {
			pSVar4 = System_Delegate.Remove(pSVar3,__this_00);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x02600b70(pSVar4,System_Action<Camera>_TypeInfo);
				if (lVar5 == 0) {
					ThrowInvalidCastException(pSVar4,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendered, lVar5,pSVar3);
			bVar2 = pSVar3 != pSVar6;
			pSVar3 = pSVar6;
		} while (bVar2);
		return;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *from;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Match_MatchDirector_o *__this_00;

		if (this.prewarmed == false) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			}
			__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
			x = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar1) {
				bVar1 = Wardraft_Match_MatchDirector.get_Running(__this_00);
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar1) {
						this.prewarmed = true;
						from = UnityEngine_Component.get_transform(x);
						if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_ScopeView.Prewarm(from,0x140);
					}
				}
			}
		}
		return;
	}

	private void Ensure(Camera c)
	{
		bool bVar1;
		UnityEngine_Material_o *pUVar2;
		UnityEngine_Rendering_CommandBuffer_o *pUVar3;
		ulong uVar4;
		Il2CppObject *arg0;
		System_String_o *pSVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		UnityEngine_Camera_o **ppUVar8;
		UnityEngine_Material_o **ppUVar9;
		UnityEngine_Rendering_CommandBuffer_o **ppUVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_Camera_o *pUVar12;

		ppUVar9 = &this.mat;
		pUVar11 = *ppUVar9;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar1) {
			pUVar2 =  UnityEngine_Resources.Load<object>("ThermalPlayer", Method_UnityEngine_Resources_Load<Material>__);
			*ppUVar9 = pUVar2;
			func_0x026009b8(ppUVar9,pUVar2);
			pUVar11 = *ppUVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar11,null);
			if (bVar1) {
				pUVar11 =  UnityEngine_Shader.Find("WARDRAFT/ThermalPlayer");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar11,null);
				if (bVar1) {
					return;
				}
				pUVar2 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar2,pUVar11);
				*ppUVar9 = pUVar2;
				func_0x026009b8(ppUVar9,pUVar2);
			}
		}
		ppUVar10 = &this.cb;
		if (*ppUVar10 == null) {
			pUVar3 =  func_0x02600c80(UnityEngine_Rendering_CommandBuffer_TypeInfo);
			UnityEngine_Rendering_CommandBuffer.ctor(pUVar3);
			if (pUVar3 == null) goto LAB_02808e2c;
			UnityEngine_Rendering_CommandBuffer.set_name(pUVar3,"ScopeThermal");
			*ppUVar10 = pUVar3;
			func_0x026009b8(ppUVar10,pUVar3);
		}
		ppUVar8 = &this.attached;
		pUVar12 = *ppUVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar12,c);
		if (!bVar1) {
			return;
		}
		pUVar12 = *ppUVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if (bVar1) {
			if (*ppUVar8 == null) goto LAB_02808e2c;
			UnityEngine_Camera.RemoveCommandBuffer(*ppUVar8,0xb,*ppUVar10);
		}
		*ppUVar8 = c;
		func_0x026009b8(ppUVar8,c);
		if (c != null) {
			pUVar3 = *ppUVar10;
			uVar4 = FUN_05476cf0(0xb,0,pUVar3,0);
			if ((uVar4 & 1) == 0) {
				uVar6 = func_0x02600a20(&int_TypeInfo);
				arg0 = func_0x02600b74(uVar6,&stack0xffffffffffffffdc);
				pSVar5 = func_0x02600a20(&"Invalid CameraEvent value \"{0}\".");
				pSVar5 = System_String.Format(pSVar5,arg0);
				func_0x02600a20(&System_ArgumentException_TypeInfo);
				uVar6 = func_0x02600c80();
				uVar7 = func_0x02600a20(&"evt");
				FUN_04a9ec48(uVar6,pSVar5,uVar7,0);
				uVar7 = func_0x02600a20(&Method_UnityEngine_Camera_AddCommandBuffer__);
				FUN_02600b5c(uVar6,uVar7);
			}
			if (pUVar3 == null) {
				func_0x02600a20(&System_NullReferenceException_TypeInfo);
				uVar6 = func_0x02600c80();
				uVar7 = func_0x02600a20(&"buffer is null");
				FUN_04b526d4(uVar6,uVar7,0);
				uVar7 = func_0x02600a20(&Method_UnityEngine_Camera_AddCommandBuffer__);
				FUN_02600b5c(uVar6,uVar7);
			}
			if (pcRam0000000005e19cb8 == (code *)0x0) {
				pcRam0000000005e19cb8 = (code *)func_0x026009d0(&UNK_0116fc49 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
			}
			(*pcRam0000000005e19cb8)(c,0xb,pUVar3);
			return;
		}
		LAB_02808e2c:
		ThrowNullReferenceException();
	}

	private void Fill(Camera c)
	{
		UnityEngine_Vector3_o b;
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		UnityEngine_Transform_o *__this_01;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_03;
		UnityEngine_Object_o *pUVar4;
		Wardraft_Combat_CombatNetwork_o *__this_04;
		int submeshIndex;
		UnityEngine_Material_o *__this_05;
		float fVar5;
		float fVar6;
		float fVar7;
		float value;
		UnityEngine_Vector3_o a;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		Wardraft_Combat_PlayerCombatState_o *pWStack_a8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_a0;

		SStack_a0._dictionary = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._currentValue = 0x0;
		Wardraft_Match_ScopeThermal.Ensure(this,c,method);
		if (this.cb != null) {
			pUVar4 = this.mat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (!bVar1) {
				if (this.cb != null) {
					UnityEngine_Rendering_CommandBuffer.Clear(this.cb);
					this._PlayersDrawn_k__BackingField = 0;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_04 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					if (__this_04 == null) {
						return;
					}
					pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar3 != null) {
						value = pWVar3.thermalRange;
						__this_05 = this.mat;
						if ((Wardraft_Match_ScopeThermal_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Match_ScopeThermal_TypeInfo);
						}
						if (__this_05 != null) {
							if (value <= 1.0) {
								value = 1.0;
							}
							UnityEngine_Material.SetFloat(__this_05,Wardraft_Match_ScopeThermal.RangeId,value);
							if ((c != null) && (__this_01 = UnityEngine_Component.get_transform(c), __this_01 != null)) {
								a = UnityEngine_Transform.get_position(__this_01);
								__this_02 =  Wardraft_Combat_CombatNetwork.get_Players(__this_04);
								if (__this_02 != null) {
									System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&fStack_b8,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
									SStack_a0._currentValue = pWStack_a8;
									while( true ) {
										do {
											bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
											__this_00 = SStack_a0._currentValue;
											if (!bVar1) {
												System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
												return;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
										} while (bVar1);
										if (__this_00 == null) break;
										if ((((*(bool *)((long)__this_00 + 0x54) == false) && (*(bool *)((long)__this_00 + 0x5c) == false)) && (bVar1 = Wardraft_Combat_PlayerCombatState.get_ModelShown(__this_00), bVar1)) && (*(bool *)((long)__this_00 + 0x128) == false)) {
											pUVar4 = *(UnityEngine_Object_o **)((long)__this_00 + 0x38);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
											if (!bVar1) {
												bVar1 = UnityEngine_Renderer.get_forceRenderingOff(pUVar4);
												if ((!bVar1) && (bVar1 = UnityEngine_Renderer.get_enabled(pUVar4), bVar1)) {
													x =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar4);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar1 = UnityEngine_Object.op_Equality(x,null);
													if (!bVar1) {
														UnityEngine_Renderer.get_bounds(&fStack_b8, pUVar4);
														b.y = fStack_b4;
														b.x = fStack_b8;
														b.z = fStack_b0;
														fVar5 = fStack_b8 - a.x;
														fVar6 = fStack_b4 - a.y;
														fVar7 = fStack_b0 - a.z;
														if (fVar5 * fVar5 + fVar6 * fVar6 + fVar7 * fVar7 <= value * value) {
															if ((Wardraft_Effects_SmokeOcclusion_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
															}
															bVar1 = Wardraft_Effects_SmokeOcclusion.Blocks(a,b);
															if (!bVar1) {
																__this_03 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar4);
																iVar2 = UnityEngine_Mesh.get_subMeshCount(__this_03);
																if (0 < iVar2) {
																	submeshIndex = 0;
																	do {
																		UnityEngine_Rendering_CommandBuffer.DrawRenderer(this.cb,pUVar4,this.mat,submeshIndex,0);
																		submeshIndex = submeshIndex + 1;
																	} while (iVar2 != submeshIndex);
																}
																this._PlayersDrawn_k__BackingField = this._PlayersDrawn_k__BackingField + 1;
															}
														}
													}
												}
											}
										}
									}
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Done(Camera c)
	{
		UnityEngine_Rendering_CommandBuffer_o *pUVar1;

		pUVar1 = this.cb;
		if (pUVar1 != null) {
			if (pcRam0000000005e1b618 == (code *)0x0) {
				pcRam0000000005e1b618 = (code *)func_0x026009d0(&UNK_01171996 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam0000000005e1b618)(pUVar1);
			return;
		}
		return;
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
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_ThermalRange");
		Wardraft_Match_ScopeThermal.RangeId = iVar1;
		return;
	}
}

