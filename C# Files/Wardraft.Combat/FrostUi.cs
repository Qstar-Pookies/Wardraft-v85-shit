// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public static class FrostUi // TypeDefIndex: 1673
{
	// Fields
	private static readonly List<Vector3> V; // 0x0
	private static readonly List<Color> C; // 0x8
	private static readonly List<Vector2> U; // 0x10
	private static readonly List<Vector2> U2; // 0x18
	private static readonly List<int> T; // 0x20
	private static readonly List<Vector2> P; // 0x28
	private static readonly Dictionary<ValueTuple<Material, int>, Material> queued; // 0x30

	// Methods

	public static Material Queued(Material mat, int queue)
	{
		System_ValueTuple_object__int__o key;
		System_ValueTuple_object__int__o key_00;
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		System_String_o *pSVar3;
		System_String_o *str2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar4;
		System_ValueTuple_object__int__o SStack_58;
		UnityEngine_Object_o *pUStack_48;
		int iStack_34;

		iStack_34 = queue;
		pUStack_48 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(mat,null);
		if (bVar1) {
			return 0x0;
		}
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 =  Wardraft_Combat_FrostUi.queued;
		SStack_58.Item1 = 0x0;
		SStack_58.Item2 = 0;
		SStack_58._12_4_ = 0;
		System_ValueTuple<object,_int>.ctor(&SStack_58,mat,queue, Method_System_ValueTuple<Material,_int>__ctor__);
		if (pSVar4 != null) {
			key.Item2 = SStack_58.Item2;
			key._12_4_ = SStack_58._12_4_;
			key.Item1 = SStack_58.Item1;
			bVar1 = System_Collections_Generic_Dictionary<ValueTuple<object,_int>,_object>.TryGetValue(pSVar4,key,(Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_int>,_Material>_TryGetValue__);
			pUVar2 = pUStack_48;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					return pUStack_48;
				}
			}
			pUVar2 = func_0x02600c80(UnityEngine_Material_TypeInfo);
			UnityEngine_Material.ctor(pUVar2,mat);
			if (mat != null) {
				pSVar3 = UnityEngine_Object.get_name(mat);
				str2 = System_Int32.ToString((int)&iStack_34);
				pSVar3 = System_String.Concat(pSVar3,"_q",str2);
				if (pUVar2 != null) {
					UnityEngine_Object.set_name(pUVar2,pSVar3);
					UnityEngine_Material.set_renderQueue(pUVar2,iStack_34);
					pUStack_48 = pUVar2;
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 =  Wardraft_Combat_FrostUi.queued;
					SStack_58.Item1 = 0x0;
					SStack_58.Item2 = 0;
					SStack_58._12_4_ = 0;
					System_ValueTuple<object,_int>.ctor(&SStack_58,mat,iStack_34, Method_System_ValueTuple<Material,_int>__ctor__);
					if (pSVar4 != null) {
						key_00.Item2 = SStack_58.Item2;
						key_00._12_4_ = SStack_58._12_4_;
						key_00.Item1 = SStack_58.Item1;
						System_Collections_Generic_Dictionary<ValueTuple<object,_int>,_object>.set_Item(pSVar4,key_00,pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_int>,_Material>_set_Item__);
						return pUStack_48;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static MeshRenderer Part(Transform parent, string name, Material mat, int queue, out Mesh mesh)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *__this_01;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Material_o *value;
		MethodInfo *method_00;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(__this_01);
			if (__this_01 != null) {
				UnityEngine_Object.set_name(__this_01,name);
				*mesh = __this_01;
				func_0x026009b8(mesh,__this_01);
				if (*mesh != null) {
					UnityEngine_Mesh.MarkDynamic(*mesh);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					if (__this_02 != null) {
						method_00 = 0x0;
						UnityEngine_MeshFilter.set_sharedMesh(__this_02,*mesh);
						__this_03 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
						}
						value = Wardraft_Combat_FrostUi.Queued(mat,queue,method_00);
						if (__this_03 != null) {
							UnityEngine_Renderer.set_sharedMaterial(__this_03,value);
							UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
							UnityEngine_Renderer.set_receiveShadows(__this_03,false);
							UnityEngine_Renderer.set_lightProbeUsage(__this_03,0);
							UnityEngine_Renderer.set_reflectionProbeUsage(__this_03,0);
							return __this_03;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Begin()
	{
		Wardraft_Combat_FrostUi_StaticFields *pWVar1;
		System_Collections_Generic_List_int__o *pSVar2;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		System_Collections_Generic_List_Color__o *pSVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;

		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_FrostUi_TypeInfo.static_fields;
		pSVar3 = pWVar1.V;
		if (pSVar3 != null) {
			pSVar3._size = 0;
			pSVar3._version = pSVar3._version + 1;
			pSVar4 = pWVar1.C;
			if (pSVar4 != null) {
				pSVar4._size = 0;
				pSVar4._version = pSVar4._version + 1;
				pSVar5 = pWVar1.U;
				if (pSVar5 != null) {
					pSVar5._size = 0;
					pSVar5._version = pSVar5._version + 1;
					pSVar5 = pWVar1.U2;
					if (pSVar5 != null) {
						pSVar5._size = 0;
						pSVar5._version = pSVar5._version + 1;
						pSVar2 = pWVar1.T;
						if (pSVar2 != null) {
							pSVar2._size = 0;
							pSVar2._version = pSVar2._version + 1;
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void End(Mesh m)
	{
		undefined8 *puVar1;
		ulong uVar2;
		System_String_o *pSVar3;
		long lVar4;
		int *piVar5;
		UnityEngine_ILogger_o *pUVar6;
		undefined1 auVar7 [16];

		auVar7._8_8_ = method;
		auVar7._0_8_ = m;
		if (m == null) {
			ThrowNullReferenceException(auVar7._0_8_,auVar7._8_8_);
		}
		UnityEngine_Mesh.Clear(m);
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
		UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
		UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
		UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
		UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
		if (pcRam0000000005e1a6f0 == (code *)0x0) {
			pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
		}
		uVar2 = (*pcRam0000000005e1a6f0)(m);
		if ((uVar2 & 1) != 0) {
			if (pcRam0000000005e1a718 == (code *)0x0) {
				pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			(*pcRam0000000005e1a718)(m,0);
			return;
		}
		pSVar3 = UnityEngine_Object.get_name(m);
		pSVar3 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar3);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar6;
		uVar2 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar2 != 0) {
			piVar5 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar5 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar1 = (undefined8 *)(lVar4 + (long)(*piVar5 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar2 = uVar2 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar2 != 0);
		}
		puVar1 = (undefined8 *)func_0x025e35b8(pUVar6,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar1)(pUVar6,0,pSVar3,puVar1[1]);
		return;
	}

	private static int Add(Vector2 p, Color c, Vector2 uv)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		System_Collections_Generic_List_Color__o *this;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Color_array *pUVar6;
		UnityEngine_Vector2_array *pUVar7;
		UnityEngine_Vector3_o item;

		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar3 = Wardraft_Combat_FrostUi.V;
		if (pSVar3 != null) {
			pUVar5 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pUVar5 != null) {
				uVar1 = pSVar3._size;
				if (uVar1 < (uint)pUVar5.Length) {
					pSVar3._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = p.x;
					pUVar5[(int)uVar1].y = p.y;
					pUVar5[(int)uVar1].z = 0.0;
				}
				else {
					item.z = 0.0;
					item._0_8_ = p;
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pMVar2 = Method_System_Collections_Generic_List<Color>_Add__;
				this = Wardraft_Combat_FrostUi.C;
				if (this != null) {
					pUVar6 = this._items;
					this._version = this._version + 1;
					if (pUVar6 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pUVar6.Length) {
							this._size = uVar1 + 1;
							pUVar6[(int)uVar1].r = c.r;
							pUVar6[(int)uVar1].g = c.g;
							pUVar6[(int)uVar1].b = c.b;
							pUVar6[(int)uVar1].a = c.a;
						}
						else {
							System_Collections_Generic_List<Color>.AddWithResize(this,c,*(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
						pSVar4 = Wardraft_Combat_FrostUi.U;
						if (pSVar4 != null) {
							pUVar7 = pSVar4._items;
							pSVar4._version = pSVar4._version + 1;
							if (pUVar7 != null) {
								uVar1 = pSVar4._size;
								if (uVar1 < (uint)pUVar7.Length) {
									pSVar4._size = uVar1 + 1;
									pUVar7[(int)uVar1].x = uv.x;
									pUVar7[(int)uVar1].y = uv.y;
								}
								else {
									System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,uv, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
								pSVar4 = Wardraft_Combat_FrostUi.U2;
								if (pSVar4 != null) {
									pUVar7 = pSVar4._items;
									pSVar4._version = pSVar4._version + 1;
									if (pUVar7 != null) {
										uVar1 = pSVar4._size;
										if (uVar1 < (uint)pUVar7.Length) {
											pSVar4._size = uVar1 + 1;
											pUVar7[(int)uVar1].x = p.x;
											pUVar7[(int)uVar1].y = p.y;
										}
										else {
											System_Collections_Generic_List<Vector2>.AddWithResize(pSVar4,p,*(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										pSVar3 = Wardraft_Combat_FrostUi.V;
										if (pSVar3 != null) {
											return pSVar3._size + -1;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Outline(float w, float h, float r, float grow, int seg)
	{
		long lVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		long lVar4;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		UnityEngine_Vector2_array *pUVar6;
		ulong uVar7;
		int iVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector2_o item;
		float fStack_58;
		float fStack_54;

		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo,method);
		}
		pSVar5 = Wardraft_Combat_FrostUi.P;
		if (pSVar5 != null) {
			fVar9 = w;
			if (h <= w) {
				fVar9 = h;
			}
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			fVar10 = fVar9 * 0.5;
			if (r <= fVar9 * 0.5) {
				fVar10 = r;
			}
			if (r < 0.0005) {
				fVar10 = 0.0005;
			}
			lVar4 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
			if (lVar4 != 0) {
				uVar2 = *(uint *)(lVar4 + 0x18);
				if (uVar2 != 0) {
					fVar9 = w * 0.5 - fVar10;
					fVar11 = h * 0.5 - fVar10;
					*(float *)(lVar4 + 0x20) = fVar9;
					*(float *)(lVar4 + 0x24) = fVar11;
					if (uVar2 != 1) {
						*(float *)(lVar4 + 0x28) = -fVar9;
						*(float *)(lVar4 + 0x2c) = fVar11;
						if (2 < uVar2) {
							*(float *)(lVar4 + 0x30) = -fVar9;
							*(float *)(lVar4 + 0x34) = -fVar11;
							if (uVar2 != 3) {
								uVar7 = 0;
								*(float *)(lVar4 + 0x38) = fVar9;
								*(float *)(lVar4 + 0x3c) = -fVar11;
								do {
									if (-1 < seg) {
										lVar1 = lVar4 + uVar7 * 8;
										iVar8 = 0;
										do {
											if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (*(uint *)(lVar4 + 0x18) <= uVar7) goto LAB_02bf7690;
											fVar9 = *(float *)(lVar1 + 0x20);
											pSVar5 = Wardraft_Combat_FrostUi.P;
											fVar11 = *(float *)(lVar1 + 0x24);
											func_0x05699b70(((float)(int)uVar7 * 90.0 + ((float)iVar8 * 90.0) / (float)seg) * 0.017453292,&fStack_54,&fStack_58);
											pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
											if (pSVar5 == null) goto LAB_02bf768c;
											pUVar6 = pSVar5._items;
											pSVar5._version = pSVar5._version + 1;
											if (pUVar6 == null) goto LAB_02bf768c;
											uVar2 = pSVar5._size;
											item.x = (fVar10 + grow) * fStack_58 + fVar9;
											item.y = (fVar10 + grow) * fStack_54 + fVar11;
											if (uVar2 < (uint)pUVar6.Length) {
												pSVar5._size = uVar2 + 1;
												pUVar6[(int)uVar2].x = item.x;
												pUVar6[(int)uVar2].y = item.y;
											}
											else {
												System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,item, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
											}
											iVar8 = iVar8 + 1;
										} while (iVar8 <= seg);
									}
									uVar7 = uVar7 + 1;
									if (uVar7 == 4) {
										return;
									}
								} while( true );
							}
						}
					}
				}
		LAB_02bf7690:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02bf768c:
		ThrowNullReferenceException();
	}

	private static Color Grad(Color bottom, Color top, float y, float h)
	{
		float fVar1;
		UnityEngine_Color_o UVar2;

		fVar1 = y / h + 0.5;
		if (fVar1 < 0.0) {
			fVar1 = 0.0;
		}
		UVar2.r = bottom.r + (top.r - bottom.r) * fVar1;
		UVar2.g = bottom.g + (top.g - bottom.g) * fVar1;
		UVar2.b = bottom.b + (top.b - bottom.b) * fVar1;
		UVar2.a = bottom.a + (top.a - bottom.a) * fVar1;
		return UVar2;
	}

	public static void RoundedRect(Mesh m, float w, float h, float r, Color bottom, Color top, float feather = 0.002, float centreDarken = 0.12, int seg = 6)
	{
		int iVar1;
		int item;
		int iVar2;
		int iVar3;
		uint uVar4;
		int iVar5;
		undefined1 auVar6 [12];
		int item_00;
		Wardraft_Combat_FrostUi_c *method_00;
		MethodInfo *extraout_x0;
		MethodInfo *pMVar7;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Collections_Generic_List_int__o *pSVar8;
		MethodInfo *method_03;
		MethodInfo *method_04;
		undefined8 *puVar9;
		ulong uVar10;
		System_String_o *pSVar11;
		MethodInfo *method_05;
		MethodInfo *method_06;
		System_Int32_array *pSVar12;
		System_Collections_Generic_List_Vector3__o *pSVar13;
		long lVar14;
		System_Collections_Generic_List_Vector2__o *pSVar15;
		int *piVar16;
		UnityEngine_ILogger_o *pUVar17;
		int iVar18;
		System_Collections_Generic_List_Vector2__o *collection;
		float fVar19;
		UnityEngine_Color_o UVar20;
		UnityEngine_Vector2_o UVar21;
		UnityEngine_Vector2_o UVar22;
		UnityEngine_Vector2_o UVar23;
		UnityEngine_Vector2_o uv;
		UnityEngine_Color_o c;
		undefined8 uVar24;
		float fVar25;

		method_00 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Combat_FrostUi.Begin(method_00);
		Wardraft_Combat_FrostUi.Outline(w,h,r,0.0,seg,method_05);
		fVar19 = 1.0 - centreDarken;
		pMVar7 = extraout_x0;
		UVar20.g = fVar19 * (bottom.g + (top.g - bottom.g) * 0.5);
		UVar20.r = fVar19 * (bottom.r + (top.r - bottom.r) * 0.5);
		UVar20.a = bottom.a + (top.a - bottom.a) * 0.5;
		UVar20.b = fVar19 * (bottom.b + (top.b - bottom.b) * 0.5);
		item_00 = Wardraft_Combat_FrostUi.Add(UnityEngine_Vector2.zeroVector,UVar20, (UnityEngine_Vector2_o)0x3f0000003f000000,pMVar7);
		pSVar15 = Wardraft_Combat_FrostUi.P;
		if (pSVar15 != null) {
			iVar3 = pSVar15._size;
			if (0 < iVar3) {
				iVar18 = 0;
				while( true ) {
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo);
					}
					pSVar15 = Wardraft_Combat_FrostUi.P;
					if (pSVar15 == null) goto LAB_02bf7f7c;
					UVar21 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					pSVar15 = Wardraft_Combat_FrostUi.P;
					if (pSVar15 == null) goto LAB_02bf7f7c;
					UVar22 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					UVar20 = Wardraft_Combat_FrostUi.Grad(bottom,top,UVar22.y,h,method_01);
					pSVar15 = Wardraft_Combat_FrostUi.P;
					if (pSVar15 == null) goto LAB_02bf7f7c;
					UVar22 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					pSVar15 = Wardraft_Combat_FrostUi.P;
					if (pSVar15 == null) goto LAB_02bf7f7c;
					UVar23 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					UVar22.x = UVar22.x / w + 0.5;
					UVar22.y = UVar23.y / h + 0.5;
					UVar21.y = (float)((ulong)UVar21 >> 0x20);
					Wardraft_Combat_FrostUi.Add(UVar21,UVar20,UVar22,method_02);
					if (iVar3 + -1 == iVar18) break;
					iVar18 = iVar18 + 1;
				}
				if (0 < iVar3) {
					iVar18 = 1;
					do {
						if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar8 = Wardraft_Combat_FrostUi.T;
						if (pSVar8 == null) goto LAB_02bf7f7c;
						pSVar12 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pSVar12 == null) goto LAB_02bf7f7c;
						uVar4 = pSVar8._size;
						if (uVar4 < (uint)pSVar12.Length) {
							pSVar8._size = uVar4 + 1;
							pSVar12[(int)uVar4] = item_00;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar8,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							pSVar8 = Wardraft_Combat_FrostUi.T;
							if (pSVar8 == null) goto LAB_02bf7f7c;
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar12 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pSVar12 == null) goto LAB_02bf7f7c;
						uVar4 = pSVar8._size;
						if (uVar4 < (uint)pSVar12.Length) {
							pSVar8._size = uVar4 + 1;
							pSVar12[(int)uVar4] = item_00 + iVar18;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar8,item_00 + iVar18, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							pSVar8 = Wardraft_Combat_FrostUi.T;
							if (pSVar8 == null) goto LAB_02bf7f7c;
						}
						pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar12 = pSVar8._items;
						iVar1 = 0;
						if (iVar18 != iVar3) {
							iVar1 = iVar18;
						}
						pSVar8._version = pSVar8._version + 1;
						if (pSVar12 == null) goto LAB_02bf7f7c;
						uVar4 = pSVar8._size;
						iVar1 = iVar1 + item_00 + 1;
						if (uVar4 < (uint)pSVar12.Length) {
							pSVar8._size = uVar4 + 1;
							pSVar12[(int)uVar4] = iVar1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
						}
						iVar18 = iVar18 + 1;
					} while (iVar18 - iVar3 != 1);
				}
			}
			if (0.0 < feather) {
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				collection = Wardraft_Combat_FrostUi.P;
				pSVar15 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
				System_Collections_Generic_List<Vector2>.ctor(pSVar15,collection, Method_System_Collections_Generic_List<Vector2>__ctor__);
				Wardraft_Combat_FrostUi.Outline(w,h,r,feather,seg,method_06);
				pSVar13 = Wardraft_Combat_FrostUi.V;
				if (pSVar13 == null) goto LAB_02bf7f7c;
				if (0 < iVar3) {
					iVar1 = pSVar13._size;
					iVar18 = 0;
					while( true ) {
						if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar15 = Wardraft_Combat_FrostUi.P;
						if (pSVar15 == null) goto LAB_02bf7f7c;
						UVar21 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar20 = Wardraft_Combat_FrostUi.Grad(bottom,top,UVar21.y,h,method_03);
						pSVar15 = Wardraft_Combat_FrostUi.P;
						if (pSVar15 == null) goto LAB_02bf7f7c;
						UVar21 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						pSVar15 = Wardraft_Combat_FrostUi.P;
						if (pSVar15 == null) goto LAB_02bf7f7c;
						UVar22 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						pSVar15 = Wardraft_Combat_FrostUi.P;
						if (pSVar15 == null) goto LAB_02bf7f7c;
						UVar23 = System_Collections_Generic_List<Vector2>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						uv.x = UVar22.x / w + 0.5;
						uv.y = UVar23.y / h + 0.5;
						UVar23.x = UVar21.x;
						UVar23.y = (float)((ulong)UVar21 >> 0x20);
						auVar6 = UVar20._0_12_;
						c.a = 0.0;
						c.r = (float)auVar6._0_4_;
						uVar24._4_4_ = (float)auVar6._4_4_;
						register0x00005080 = (float)auVar6._8_4_;
						Wardraft_Combat_FrostUi.Add(UVar23,c,uv,method_04);
						if (iVar3 + -1 == iVar18) break;
						iVar18 = iVar18 + 1;
					}
					if (0 < iVar3) {
						iVar18 = 1;
						do {
							iVar2 = 0;
							if (iVar18 != iVar3) {
								iVar2 = iVar18;
							}
							if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar8 = Wardraft_Combat_FrostUi.T;
							if (pSVar8 == null) goto LAB_02bf7f7c;
							pSVar12 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar12 == null) goto LAB_02bf7f7c;
							uVar4 = pSVar8._size;
							item = item_00 + iVar18;
							if (uVar4 < (uint)pSVar12.Length) {
								pSVar8._size = uVar4 + 1;
								pSVar12[(int)uVar4] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(pSVar8,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								pSVar8 = Wardraft_Combat_FrostUi.T;
								if (pSVar8 == null) goto LAB_02bf7f7c;
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar12 == null) goto LAB_02bf7f7c;
							uVar4 = pSVar8._size;
							iVar5 = iVar1 + iVar18 + -1;
							if (uVar4 < (uint)pSVar12.Length) {
								pSVar8._size = uVar4 + 1;
								pSVar12[(int)uVar4] = iVar5;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar5, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								pSVar8 = Wardraft_Combat_FrostUi.T;
								if (pSVar8 == null) goto LAB_02bf7f7c;
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar12 == null) goto LAB_02bf7f7c;
							uVar4 = pSVar8._size;
							iVar5 = iVar2 + iVar1;
							if (uVar4 < (uint)pSVar12.Length) {
								pSVar8._size = uVar4 + 1;
								pSVar12[(int)uVar4] = iVar5;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar5, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								pSVar8 = Wardraft_Combat_FrostUi.T;
								if (pSVar8 == null) goto LAB_02bf7f7c;
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar12 == null) goto LAB_02bf7f7c;
							uVar4 = pSVar8._size;
							if (uVar4 < (uint)pSVar12.Length) {
								pSVar8._size = uVar4 + 1;
								pSVar12[(int)uVar4] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(pSVar8,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								pSVar8 = Wardraft_Combat_FrostUi.T;
								if (pSVar8 == null) goto LAB_02bf7f7c;
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar12 == null) goto LAB_02bf7f7c;
							uVar4 = pSVar8._size;
							if (uVar4 < (uint)pSVar12.Length) {
								pSVar8._size = uVar4 + 1;
								pSVar12[(int)uVar4] = iVar5;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar5, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
								pSVar8 = Wardraft_Combat_FrostUi.T;
								if (pSVar8 == null) goto LAB_02bf7f7c;
							}
							pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar12 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar12 == null) goto LAB_02bf7f7c;
							uVar4 = pSVar8._size;
							iVar2 = iVar2 + item_00 + 1;
							if (uVar4 < (uint)pSVar12.Length) {
								pSVar8._size = uVar4 + 1;
								pSVar12[(int)uVar4] = iVar2;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar2, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
							iVar18 = iVar18 + 1;
						} while (iVar18 - iVar3 != 1);
					}
				}
			}
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Mesh.Clear(m);
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
			UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
			UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
			UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
			UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
			if (pcRam0000000005e1a6f0 == (code *)0x0) {
				pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			uVar10 = (*pcRam0000000005e1a6f0)(m);
			if ((uVar10 & 1) != 0) {
				if (pcRam0000000005e1a718 == (code *)0x0) {
					pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
				}
				(*pcRam0000000005e1a718)(m,0);
				return;
			}
			pSVar11 = UnityEngine_Object.get_name(m);
			pSVar11 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar11);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar17 = UnityEngine_Debug.s_Logger;
			lVar14 = *(long *)pUVar17;
			uVar10 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar10 != 0) {
				piVar16 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar16 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar9 = (undefined8 *)(lVar14 + (long)(*piVar16 + 3) * 0x10 + 0x138);
						goto LAB_054392a0;
					}
					uVar10 = uVar10 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar10 != 0);
			}
			puVar9 = (undefined8 *)func_0x025e35b8(pUVar17,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
			(*(code *)*puVar9)(pUVar17,0,pSVar11,puVar9[1]);
			return;
		}
		LAB_02bf7f7c:
		ThrowNullReferenceException();
	}

	public static void RoundedBorder(Mesh m, float w, float h, float r, float width, Color bottom, Color top, int seg = 6)
	{
		uint item;
		uint uVar1;
		Wardraft_Combat_FrostUi_c *pWVar2;
		System_Collections_Generic_List_Vector2__o *this;
		MethodInfo *extraout_x0;
		MethodInfo *pMVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x0_00;
		System_Collections_Generic_List_int__o *__this_00;
		undefined8 *puVar4;
		ulong uVar5;
		System_String_o *pSVar6;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Int32_array *pSVar7;
		long lVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		int iVar11;
		uint uVar12;
		System_Collections_Generic_List_Vector2__o *pSVar13;
		int iVar14;
		UnityEngine_Color_o UVar15;
		UnityEngine_Vector2_o UVar16;
		UnityEngine_Vector2_o UVar17;

		pWVar2 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		Wardraft_Combat_FrostUi.Begin(pWVar2);
		Wardraft_Combat_FrostUi.Outline(w,h,r,0.0,seg,method_01);
		pSVar13 = Wardraft_Combat_FrostUi.P;
		this =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(this,pSVar13, Method_System_Collections_Generic_List<Vector2>__ctor__);
		if (r * 0.9 <= width) {
			width = r * 0.9;
		}
		Wardraft_Combat_FrostUi.Outline(w,h,r,-width,seg,method_02);
		if (this == null) {
		LAB_02bf8518:
			ThrowNullReferenceException();
		}
		iVar14 = this._size;
		if (0 < iVar14) {
			iVar11 = 0;
			do {
				UVar16 = System_Collections_Generic_List<Vector2>.get_Item(this,iVar11,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
				UVar17 = System_Collections_Generic_List<Vector2>.get_Item(this,iVar11,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
				pWVar2 = Wardraft_Combat_FrostUi_TypeInfo;
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c((ulong)UVar17 & 0xffffffff);
				}
				UVar15 = Wardraft_Combat_FrostUi.Grad(bottom,top,UVar17.y,h,pWVar2);
				pMVar3 = extraout_x0;
				Wardraft_Combat_FrostUi.Add(UVar16,UVar15,UnityEngine_Vector2.zeroVector,pMVar3);
				pSVar13 = Wardraft_Combat_FrostUi.P;
				if (pSVar13 == null) goto LAB_02bf8518;
				UVar16 = System_Collections_Generic_List<Vector2>.get_Item(pSVar13,iVar11,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
				pSVar13 = Wardraft_Combat_FrostUi.P;
				if (pSVar13 == null) goto LAB_02bf8518;
				UVar17 = System_Collections_Generic_List<Vector2>.get_Item(pSVar13,iVar11,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
				UVar15 = Wardraft_Combat_FrostUi.Grad(bottom,top,UVar17.y,h,method_00);
				pMVar3 = extraout_x0_00;
				Wardraft_Combat_FrostUi.Add(UVar16,UVar15,UnityEngine_Vector2.zeroVector,pMVar3);
				iVar11 = iVar11 + 1;
			} while (iVar14 != iVar11);
			if (0 < iVar14) {
				uVar12 = 2;
				do {
					item = 0;
					if (iVar14 != 1) {
						item = uVar12;
					}
					if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					__this_00 = Wardraft_Combat_FrostUi.T;
					if (__this_00 == null) goto LAB_02bf8518;
					pSVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar7 == null) goto LAB_02bf8518;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar7.Length) {
						__this_00._size = uVar1 + 1;
						pSVar7[(int)uVar1] = uVar12 - 2;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,uVar12 - 2, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = Wardraft_Combat_FrostUi.T;
						if (__this_00 == null) goto LAB_02bf8518;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar7 == null) goto LAB_02bf8518;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar7.Length) {
						__this_00._size = uVar1 + 1;
						pSVar7[(int)uVar1] = item;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = Wardraft_Combat_FrostUi.T;
						if (__this_00 == null) goto LAB_02bf8518;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar7 == null) goto LAB_02bf8518;
					uVar1 = __this_00._size;
					iVar11 = uVar12 - 1;
					if (uVar1 < (uint)pSVar7.Length) {
						__this_00._size = uVar1 + 1;
						pSVar7[(int)uVar1] = iVar11;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar11, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = Wardraft_Combat_FrostUi.T;
						if (__this_00 == null) goto LAB_02bf8518;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar7 == null) goto LAB_02bf8518;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar7.Length) {
						__this_00._size = uVar1 + 1;
						pSVar7[(int)uVar1] = iVar11;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar11, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = Wardraft_Combat_FrostUi.T;
						if (__this_00 == null) goto LAB_02bf8518;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar7 == null) goto LAB_02bf8518;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar7.Length) {
						__this_00._size = uVar1 + 1;
						pSVar7[(int)uVar1] = item;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = Wardraft_Combat_FrostUi.T;
						if (__this_00 == null) goto LAB_02bf8518;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar7 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar7 == null) goto LAB_02bf8518;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar7.Length) {
						__this_00._size = uVar1 + 1;
						pSVar7[(int)uVar1] = item | 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item | 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					}
					iVar14 = iVar14 + -1;
					uVar12 = uVar12 + 2;
				} while (iVar14 != 0);
			}
		}
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.Clear(m);
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
		UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
		UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
		UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
		UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
		if (pcRam0000000005e1a6f0 == (code *)0x0) {
			pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
		}
		uVar5 = (*pcRam0000000005e1a6f0)(m);
		if ((uVar5 & 1) != 0) {
			if (pcRam0000000005e1a718 == (code *)0x0) {
				pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			(*pcRam0000000005e1a718)(m,0);
			return;
		}
		pSVar6 = UnityEngine_Object.get_name(m);
		pSVar6 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar6);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar8 = *(long *)pUVar10;
		uVar5 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar5 != 0) {
			piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar8 + (long)(*piVar9 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar5 = uVar5 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar5 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar4)(pUVar10,0,pSVar6,puVar4[1]);
		return;
	}

	public static void Arc(Mesh m, float radius, float thickness, float fraction, Color color, int segFull = 96)
	{
		int item;
		int item_00;
		float fVar1;
		float fVar2;
		uint uVar3;
		Wardraft_Combat_FrostUi_c *pWVar4;
		MethodInfo *pMVar5;
		System_Collections_Generic_List_int__o *this;
		undefined8 *puVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		System_Int32_array *pSVar9;
		long lVar10;
		int *piVar11;
		UnityEngine_ILogger_o *pUVar12;
		int iVar13;
		int iVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o UVar18;
		float fStack_48;
		float fStack_44;

		pWVar4 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		Wardraft_Combat_FrostUi.Begin(pWVar4);
		if ((0.0 <= fraction) && ((fVar17 = 1.0, 1.0 < fraction || (fVar17 = fraction, 0.0005 < fraction)))) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = -0x80000000;
			if ((float)(int)(fVar17 * (float)segFull) != INFINITY) {
				iVar14 = (int)(fVar17 * (float)segFull);
			}
			fVar15 = radius - thickness * 0.5;
			if (iVar14 < 3) {
				iVar14 = 2;
			}
			iVar13 = 0;
			fVar16 = thickness * 0.5 + radius;
			do {
				func_0x05699b70((90.0 - (fVar17 * 360.0 * (float)iVar13) / (float)iVar14) * 0.017453292, &fStack_44,&fStack_48);
				fVar2 = fStack_44;
				fVar1 = fStack_48;
				UVar18 = UnityEngine_Vector2.zeroVector;
				pWVar4 = Wardraft_Combat_FrostUi_TypeInfo;
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					pWVar4 = func_0x02600b6c();
				}
				p.x = fVar15 * fVar1;
				p.y = fVar15 * fVar2;
				uVar3 = Wardraft_Combat_FrostUi.Add(p,color,UVar18,pWVar4);
				pMVar5 = (ulong)uVar3;
				UVar18.x = fVar16 * fVar1;
				UVar18.y = fVar16 * fVar2;
				Wardraft_Combat_FrostUi.Add(UVar18,color,UnityEngine_Vector2.zeroVector,pMVar5);
				iVar13 = iVar13 + 1;
			} while (iVar13 <= iVar14);
			iVar13 = 3;
			do {
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				this = Wardraft_Combat_FrostUi.T;
				if (this == null) {
		LAB_02bf8a24:
					ThrowNullReferenceException();
				}
				pSVar9 = this._items;
				this._version = this._version + 1;
				if (pSVar9 == null) goto LAB_02bf8a24;
				uVar3 = this._size;
				if (uVar3 < (uint)pSVar9.Length) {
					this._size = uVar3 + 1;
					pSVar9[(int)uVar3] = iVar13 + -3;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,iVar13 + -3, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					this = Wardraft_Combat_FrostUi.T;
					if (this == null) goto LAB_02bf8a24;
				}
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar9 = this._items;
				this._version = this._version + 1;
				if (pSVar9 == null) goto LAB_02bf8a24;
				uVar3 = this._size;
				item = iVar13 + -1;
				if (uVar3 < (uint)pSVar9.Length) {
					this._size = uVar3 + 1;
					pSVar9[(int)uVar3] = item;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					this = Wardraft_Combat_FrostUi.T;
					if (this == null) goto LAB_02bf8a24;
				}
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar9 = this._items;
				this._version = this._version + 1;
				if (pSVar9 == null) goto LAB_02bf8a24;
				uVar3 = this._size;
				item_00 = iVar13 + -2;
				if (uVar3 < (uint)pSVar9.Length) {
					this._size = uVar3 + 1;
					pSVar9[(int)uVar3] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					this = Wardraft_Combat_FrostUi.T;
					if (this == null) goto LAB_02bf8a24;
				}
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar9 = this._items;
				this._version = this._version + 1;
				if (pSVar9 == null) goto LAB_02bf8a24;
				uVar3 = this._size;
				if (uVar3 < (uint)pSVar9.Length) {
					this._size = uVar3 + 1;
					pSVar9[(int)uVar3] = item_00;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					this = Wardraft_Combat_FrostUi.T;
					if (this == null) goto LAB_02bf8a24;
				}
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar9 = this._items;
				this._version = this._version + 1;
				if (pSVar9 == null) goto LAB_02bf8a24;
				uVar3 = this._size;
				if (uVar3 < (uint)pSVar9.Length) {
					this._size = uVar3 + 1;
					pSVar9[(int)uVar3] = item;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					this = Wardraft_Combat_FrostUi.T;
					if (this == null) goto LAB_02bf8a24;
				}
				pMVar5 = Method_System_Collections_Generic_List<int>_Add__;
				pSVar9 = this._items;
				this._version = this._version + 1;
				if (pSVar9 == null) goto LAB_02bf8a24;
				uVar3 = this._size;
				if (uVar3 < (uint)pSVar9.Length) {
					this._size = uVar3 + 1;
					pSVar9[(int)uVar3] = iVar13;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(this,iVar13, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
				}
				iVar14 = iVar14 + -1;
				iVar13 = iVar13 + 2;
			} while (iVar14 != 0);
		}
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.Clear(m);
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
		UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
		UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
		UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
		UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
		if (pcRam0000000005e1a6f0 == (code *)0x0) {
			pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
		}
		uVar7 = (*pcRam0000000005e1a6f0)(m);
		if ((uVar7 & 1) != 0) {
			if (pcRam0000000005e1a718 == (code *)0x0) {
				pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			(*pcRam0000000005e1a718)(m,0);
			return;
		}
		pSVar8 = UnityEngine_Object.get_name(m);
		pSVar8 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar8);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar12 = UnityEngine_Debug.s_Logger;
		lVar10 = *(long *)pUVar12;
		uVar7 = (ulong)*(ushort *)(lVar10 + 0x12e);
		if (uVar7 != 0) {
			piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar6 = (undefined8 *)(lVar10 + (long)(*piVar11 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar7 = uVar7 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar7 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pUVar12,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar6)(pUVar12,0,pSVar8,puVar6[1]);
		return;
	}

	public static void Disc(Mesh m, float radius, Color centre, Color edge, int seg = 40)
	{
		uint uVar1;
		int iVar2;
		float fVar3;
		float fVar4;
		Wardraft_Combat_FrostUi_c *pWVar5;
		MethodInfo *extraout_x0;
		MethodInfo *pMVar6;
		System_Collections_Generic_List_int__o *this;
		undefined8 *puVar7;
		ulong uVar8;
		System_String_o *pSVar9;
		System_Int32_array *pSVar10;
		long lVar11;
		int *piVar12;
		UnityEngine_ILogger_o *pUVar13;
		int iVar14;
		int iVar15;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o uv;
		float fStack_38;
		float fStack_34;

		pWVar5 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		Wardraft_Combat_FrostUi.Begin(pWVar5);
		pMVar6 = extraout_x0;
		Wardraft_Combat_FrostUi.Add(UnityEngine_Vector2.zeroVector,centre, (UnityEngine_Vector2_o)0x3f0000003f000000,pMVar6);
		if (seg < 1) {
			iVar15 = 0;
		}
		else {
			iVar14 = 0;
			do {
				func_0x05699b70(((float)iVar14 * 3.1415927 + (float)iVar14 * 3.1415927) / (float)seg, &fStack_34,&fStack_38);
				fVar4 = fStack_34;
				fVar3 = fStack_38;
				pWVar5 = Wardraft_Combat_FrostUi_TypeInfo;
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				p.x = fVar3 * radius;
				p.y = fVar4 * radius;
				uv.x = fVar3 * 0.5 + 0.5;
				uv.y = fVar4 * 0.5 + 0.5;
				Wardraft_Combat_FrostUi.Add(p,edge,uv,pWVar5);
				iVar14 = iVar14 + 1;
				iVar15 = seg;
			} while (seg != iVar14);
		}
		iVar14 = 0;
		while( true ) {
			if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
			if (iVar15 == iVar14) {
				UnityEngine_Mesh.Clear(m);
				if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
				UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
				UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
				UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
				UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
				if (pcRam0000000005e1a6f0 == (code *)0x0) {
					pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
				}
				uVar8 = (*pcRam0000000005e1a6f0)(m);
				if ((uVar8 & 1) != 0) {
					if (pcRam0000000005e1a718 == (code *)0x0) {
						pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
					}
					(*pcRam0000000005e1a718)(m,0);
					return;
				}
				pSVar9 = UnityEngine_Object.get_name(m);
				pSVar9 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar9);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar13 = UnityEngine_Debug.s_Logger;
				lVar11 = *(long *)pUVar13;
				uVar8 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar8 == 0) goto LAB_05439280;
				piVar12 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				goto LAB_05439268;
			}
			this = Wardraft_Combat_FrostUi.T;
			if (this == null) break;
			pSVar10 = this._items;
			this._version = this._version + 1;
			if (pSVar10 == null) break;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar10.Length) {
				this._size = uVar1 + 1;
				pSVar10[(int)uVar1] = 0;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(this,0,*(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
				this = Wardraft_Combat_FrostUi.T;
				if (this == null) break;
			}
			pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar10 = this._items;
			this._version = this._version + 1;
			if (pSVar10 == null) break;
			uVar1 = this._size;
			iVar14 = iVar14 + 1;
			if (uVar1 < (uint)pSVar10.Length) {
				this._size = uVar1 + 1;
				pSVar10[(int)uVar1] = iVar14;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(this,iVar14, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
				this = Wardraft_Combat_FrostUi.T;
				if (this == null) break;
			}
			pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar10 = this._items;
			this._version = this._version + 1;
			if (pSVar10 == null) break;
			uVar1 = this._size;
			iVar2 = 0;
			if (seg != 0) {
				iVar2 = iVar14 / seg;
			}
			iVar2 = (iVar14 - iVar2 * seg) + 1;
			if (uVar1 < (uint)pSVar10.Length) {
				this._size = uVar1 + 1;
				pSVar10[(int)uVar1] = iVar2;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(this,iVar2, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar12 = piVar12 + 4;
			if (uVar8 == 0) break;
		LAB_05439268:
			if (*(UnityEngine_ILogger_c **)(piVar12 + -2) == UnityEngine_ILogger_TypeInfo) {
				puVar7 = (undefined8 *)(lVar11 + (long)(*piVar12 + 3) * 0x10 + 0x138);
				goto LAB_054392a0;
			}
		}
		LAB_05439280:
		puVar7 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar7)(pUVar13,0,pSVar9,puVar7[1]);
		return;
	}

	public static void Quad(Mesh m, float w, float h, Color color)
	{
		uint uVar1;
		Wardraft_Combat_FrostUi_c *method_00;
		MethodInfo *method_01;
		System_Array_o *array;
		undefined8 *puVar2;
		ulong uVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		long lVar5;
		int *piVar6;
		System_Collections_Generic_List_int__o *this;
		UnityEngine_ILogger_o *pUVar7;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o p_00;
		UnityEngine_Vector2_o p_01;
		UnityEngine_Vector2_o p_02;

		method_00 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Combat_FrostUi_TypeInfo,method);
		}
		Wardraft_Combat_FrostUi.Begin(method_00);
		p.y = -(h * 0.5);
		p.x = -(w * 0.5);
		uVar1 = Wardraft_Combat_FrostUi.Add(p,color,(UnityEngine_Vector2_o)0x0,method_01);
		p_00.y = -(h * 0.5);
		p_00.x = w * 0.5;
		uVar1 = Wardraft_Combat_FrostUi.Add(p_00,color,(UnityEngine_Vector2_o)0x3f800000,(ulong)uVar1);
		p_01.y = h * 0.5;
		p_01.x = w * 0.5;
		uVar1 = Wardraft_Combat_FrostUi.Add(p_01,color,(UnityEngine_Vector2_o)0x3f8000003f800000,(ulong)uVar1);
		p_02.y = h * 0.5;
		p_02.x = -(w * 0.5);
		Wardraft_Combat_FrostUi.Add(p_02,color,(UnityEngine_Vector2_o)0x3f80000000000000,(ulong)uVar1);
		this = Wardraft_Combat_FrostUi.T;
		array = func_0x02600adc(int___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
		System_Collections_Generic_List<int>.AddRange(this,array, Method_System_Collections_Generic_List<int>_AddRange__);
		UnityEngine_Mesh.Clear(m);
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
		UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
		UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
		UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
		UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
		if (pcRam0000000005e1a6f0 == (code *)0x0) {
			pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
		}
		uVar3 = (*pcRam0000000005e1a6f0)(m);
		if ((uVar3 & 1) != 0) {
			if (pcRam0000000005e1a718 == (code *)0x0) {
				pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			(*pcRam0000000005e1a718)(m,0);
			return;
		}
		pSVar4 = UnityEngine_Object.get_name(m);
		pSVar4 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar4);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar7;
		uVar3 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar3 != 0) {
			piVar6 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar5 + (long)(*piVar6 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar3 = uVar3 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar3 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar2)(pUVar7,0,pSVar4,puVar2[1]);
		return;
	}

	public static void Line(Mesh m, float length, float thickness, Color color, bool fadeLeft, bool fadeRight)
	{
		undefined8 uVar1;
		float fVar2;
		float fVar3;
		uint uVar4;
		Wardraft_Combat_FrostUi_c *pWVar5;
		MethodInfo *pMVar6;
		System_Array_o *array;
		undefined8 *puVar7;
		ulong uVar8;
		System_String_o *pSVar9;
		long lVar10;
		int *piVar11;
		System_Collections_Generic_List_int__o *this;
		UnityEngine_ILogger_o *pUVar12;
		UnityEngine_Vector2_o p;
		UnityEngine_Vector2_o UVar13;
		UnityEngine_Vector2_o p_00;
		UnityEngine_Vector2_o p_01;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;

		c.b = color.b;
		pWVar5 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		Wardraft_Combat_FrostUi.Begin(pWVar5);
		fVar2 = 0.0;
		if (!fadeLeft) {
			fVar2 = color.a;
		}
		fVar3 = 0.0;
		if (!fadeRight) {
			fVar3 = color.a;
		}
		p.x = -(length * 0.5);
		UVar13 = UnityEngine_Vector2.zeroVector;
		pWVar5 = Wardraft_Combat_FrostUi_TypeInfo;
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		p.y = -(thickness * 0.5);
		uVar1 = color._0_8_;
		c.a = fVar2;
		c.r = (float)(int)uVar1;
		c.g = (float)(int)((ulong)uVar1 >> 0x20);
		uVar4 = Wardraft_Combat_FrostUi.Add(p,c,UVar13,pWVar5);
		pMVar6 = (ulong)uVar4;
		UVar13.y = -(thickness * 0.5);
		UVar13.x = length * 0.5;
		c_00.a = fVar3;
		c_00.b = c.b;
		c_00.r = (float)(int)uVar1;
		c_00.g = (float)(int)((ulong)uVar1 >> 0x20);
		uVar4 = Wardraft_Combat_FrostUi.Add(UVar13,c_00,UnityEngine_Vector2.zeroVector,pMVar6);
		pMVar6 = (ulong)uVar4;
		p_00.y = thickness * 0.5;
		p_00.x = length * 0.5;
		c_01.a = fVar3;
		c_01.b = c.b;
		c_01.r = (float)(int)uVar1;
		c_01.g = (float)(int)((ulong)uVar1 >> 0x20);
		uVar4 = Wardraft_Combat_FrostUi.Add(p_00,c_01,UnityEngine_Vector2.zeroVector,pMVar6);
		pMVar6 = (ulong)uVar4;
		p_01.y = thickness * 0.5;
		p_01.x = p.x;
		c_02.a = fVar2;
		c_02.b = c.b;
		c_02.r = (float)(int)uVar1;
		c_02.g = (float)(int)((ulong)uVar1 >> 0x20);
		Wardraft_Combat_FrostUi.Add(p_01,c_02,UnityEngine_Vector2.zeroVector,pMVar6);
		this = Wardraft_Combat_FrostUi.T;
		array = func_0x02600adc(int___TypeInfo,6);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567);
		System_Collections_Generic_List<int>.AddRange(this,array, Method_System_Collections_Generic_List<int>_AddRange__);
		UnityEngine_Mesh.Clear(m);
		if ((Wardraft_Combat_FrostUi_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Mesh.SetVertices(m,Wardraft_Combat_FrostUi.V);
		UnityEngine_Mesh.SetColors(m,Wardraft_Combat_FrostUi.C);
		UnityEngine_Mesh.SetUVs(m,0,Wardraft_Combat_FrostUi.U);
		UnityEngine_Mesh.SetUVs(m,1,Wardraft_Combat_FrostUi.U2);
		UnityEngine_Mesh.SetTriangles(m,Wardraft_Combat_FrostUi.T,0);
		if (pcRam0000000005e1a6f0 == (code *)0x0) {
			pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
		}
		uVar8 = (*pcRam0000000005e1a6f0)(m);
		if ((uVar8 & 1) != 0) {
			if (pcRam0000000005e1a718 == (code *)0x0) {
				pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
			}
			(*pcRam0000000005e1a718)(m,0);
			return;
		}
		pSVar9 = UnityEngine_Object.get_name(m);
		pSVar9 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar9);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar12 = UnityEngine_Debug.s_Logger;
		lVar10 = *(long *)pUVar12;
		uVar8 = (ulong)*(ushort *)(lVar10 + 0x12e);
		if (uVar8 != 0) {
			piVar11 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar11 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar7 = (undefined8 *)(lVar10 + (long)(*piVar11 + 3) * 0x10 + 0x138);
					goto LAB_054392a0;
				}
				uVar8 = uVar8 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar8 != 0);
		}
		puVar7 = (undefined8 *)func_0x025e35b8(pUVar12,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
		(*(code *)*puVar7)(pUVar12,0,pSVar9,puVar7[1]);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_Vector3__o *this;
		Wardraft_Combat_FrostUi_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(this,0x200, Method_System_Collections_Generic_List<Vector3>__ctor__);
		Wardraft_Combat_FrostUi.V = this;
		pWVar4 = Wardraft_Combat_FrostUi_TypeInfo.static_fields;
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

