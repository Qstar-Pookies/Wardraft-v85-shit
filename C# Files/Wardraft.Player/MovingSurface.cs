// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
[DefaultExecutionOrder(-6)]
[RequireComponent(typeof(Rigidbody))]
public sealed class MovingSurface : MonoBehaviour // TypeDefIndex: 236
{
	// Fields
	private static readonly List<MovingSurface> Active; // 0x0
	[Tooltip("A hand / body this close (m) to the surface counts as resting on it (carried).")]
	public float contactReach; // 0x20
	[Tooltip("Gap (m) left between a pushed-out hand / head / body and the surface.")]
	public float skin; // 0x24
	[CompilerGenerated]
	private IMovingSurfaceDriver <Driver>k__BackingField; // 0x28
	private Rigidbody body; // 0x30
	private Collider[] cols; // 0x38
	private Collider[] bodyCols; // 0x40
	private Vector3 prevPos; // 0x48
	private Vector3 curPos; // 0x54
	private Quaternion prevRot; // 0x60
	private Quaternion curRot; // 0x70
	private float frameTime; // 0x80
	private bool moved; // 0x84
	private bool teleported; // 0x85

	// Properties
	public IMovingSurfaceDriver Driver { get; set; }

	// Methods

	[CompilerGenerated]
	public IMovingSurfaceDriver get_Driver()
	{
		return this._Driver_k__BackingField;
	}

	[CompilerGenerated]
	public void set_Driver(IMovingSurfaceDriver value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_IMovingSurfaceDriver_o **ppWVar4;

		ppWVar4 = &this._Driver_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		int capacity;
		byte bVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		Il2CppObject *item;
		bool bVar4;
		UnityEngine_Rigidbody_o *pUVar5;
		System_Object_array *pSVar6;
		System_Collections_Generic_List_object__o *__this_00;
		System_String_array *values;
		System_String_o *pSVar7;
		UnityEngine_Collider_array *pUVar8;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_Transform_o *pUVar9;
		ulong uVar10;
		System_Object_array *pSVar11;
		UnityEngine_Rigidbody_o **ppUVar12;
		UnityEngine_Object_o *pUVar13;
		ulong uVar14;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Vector3_o UVar16;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pUVar5 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		ppUVar12 = &this.body;
		*ppUVar12 = pUVar5;
		func_0x026009b8(ppUVar12,pUVar5);
		if (*ppUVar12 != null) {
			UnityEngine_Rigidbody.set_isKinematic(*ppUVar12,true);
			if (*ppUVar12 != null) {
				UnityEngine_Rigidbody.set_useGravity(*ppUVar12,false);
				if (*ppUVar12 != null) {
					UnityEngine_Rigidbody.set_interpolation(*ppUVar12,0);
					if (*ppUVar12 != null) {
						UnityEngine_Rigidbody.set_collisionDetectionMode(*ppUVar12,3);
						pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
						if (pSVar6 != null) {
							__this_00 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
							System_Collections_Generic_List<object>.ctor(__this_00,(int)pSVar6.Length,  Method_System_Collections_Generic_List<Collider>__ctor__);
							if (0 < (int)pSVar6.Length) {
								uVar14 = 0;
								uVar10 = pSVar6.Length & 0xffffffff;
								do {
									if (uVar10 <= uVar14) goto LAB_02ba6c18;
									pUVar13 = pSVar6[uVar14];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(pUVar13,null);
									if (!bVar4) {
										if (pUVar13 == null) goto LAB_02ba6c14;
										bVar4 = UnityEngine_Collider.get_isTrigger(pUVar13);
										if (!bVar4) {
											bVar1 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
											if ((((pUVar13.klass._2).naturalAligment < bVar1) || ((pUVar13.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_MeshCollider_TypeInfo)) || (bVar4 = UnityEngine_MeshCollider.get_convex(pUVar13), bVar4)) {
												pMVar3 = Method_System_Collections_Generic_List<Collider>_Add__;
												if (__this_00 == null) goto LAB_02ba6c14;
												pSVar11 = __this_00._items;
												__this_00._version = __this_00._version + 1;
												if (pSVar11 == null) goto LAB_02ba6c14;
												uVar2 = __this_00._size;
												if (uVar2 < (uint)pSVar11.Length) {
													__this_00._size = uVar2 + 1;
													pSVar11[(int)uVar2] = pUVar13;
													func_0x026009b8(pSVar11.m_Items + (int)uVar2,pUVar13);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_00,pUVar13, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
												}
											}
											else {
												values = func_0x02600adc(string___TypeInfo,5);
												if (values == null) goto LAB_02ba6c14;
												if ((int)values.Length == 0) {
		LAB_02ba6c18:
													ThrowIndexOutOfRangeException();
												}
												values[0] = "[MovingSurface] ";
												func_0x026009b8(values.m_Items);
												pSVar7 = UnityEngine_Object.get_name(this);
												if ((uint)values.Length < 2) goto LAB_02ba6c18;
												values[1] = pSVar7;
												func_0x026009b8(values.m_Items + 1,pSVar7);
												if ((uint)values.Length < 3) goto LAB_02ba6c18;
												values[2] = ": concave mesh collider '";
												func_0x026009b8(values.m_Items + 2);
												pSVar7 = UnityEngine_Object.get_name(pUVar13);
												if ((uint)values.Length < 4) goto LAB_02ba6c18;
												values[3] = pSVar7;
												func_0x026009b8(values.m_Items + 3,pSVar7);
												if ((uint)values.Length < 5) goto LAB_02ba6c18;
												values[4] = "' skipped.";
												func_0x026009b8();
												pSVar7 = System_String.Concat(values);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.LogWarning(pSVar7,pUVar13);
											}
										}
									}
									uVar2 = (uint)pSVar6.Length;
									uVar10 = (ulong)uVar2;
									uVar14 = uVar14 + 1;
								} while ((long)uVar14 < (long)(int)uVar2);
							}
							if (__this_00 != null) {
								pUVar8 =  System_Collections_Generic_List<object>.ToArray(__this_00,  Method_System_Collections_Generic_List<Collider>_ToArray__);
								this.cols = pUVar8;
								func_0x026009b8();
								capacity = __this_00._size;
								__this_01 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
								System_Collections_Generic_List<object>.ctor(__this_01,capacity,  Method_System_Collections_Generic_List<Collider>__ctor__);
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
								SStack_80._index = SStack_98._index;
								SStack_80._version = SStack_98._version;
								SStack_80._list = SStack_98._list;
								SStack_80._current = SStack_98._current;
								while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), item = SStack_80._current, bVar4) {
									if (SStack_80._current == null)
									{
										ThrowNullReferenceException();
									}
									pUVar13 =  UnityEngine_Component.GetComponent<object>(SStack_80._current,  Method_UnityEngine_Component_GetComponent<MovingSurfaceHandsOnly>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(pUVar13,null);
									pMVar3 = Method_System_Collections_Generic_List<Collider>_Add__;
									if (bVar4) {
										pSVar6 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										uVar2 = __this_01._size;
										if (uVar2 < (uint)pSVar6.Length) {
											__this_01._size = uVar2 + 1;
											pSVar6[(int)uVar2] = item;
											func_0x026009b8(pSVar6.m_Items + (int)uVar2,item);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_01,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
								if (__this_01 != null) {
									pUVar8 =  System_Collections_Generic_List<object>.ToArray(__this_01,  Method_System_Collections_Generic_List<Collider>_ToArray__);
									this.bodyCols = pUVar8;
									func_0x026009b8();
									pUVar9 = UnityEngine_Component.get_transform(this);
									if (pUVar9 != null) {
										UVar16 = UnityEngine_Transform.get_position(pUVar9);
										(this.prevPos).x = UVar16.x;
										(this.prevPos).y = UVar16.y;
										(this.prevPos).z = UVar16.z;
										(this.curPos).x = UVar16.x;
										(this.curPos).y = UVar16.y;
										(this.curPos).z = UVar16.z;
										pUVar9 = UnityEngine_Component.get_transform(this);
										if (pUVar9 != null) {
											UVar15 = UnityEngine_Transform.get_rotation(pUVar9);
											(this.prevRot).x = UVar15.x;
											(this.prevRot).y = UVar15.y;
											(this.prevRot).z = UVar15.z;
											(this.prevRot).w = UVar15.w;
											(this.curRot).x = UVar15.x;
											(this.curRot).y = UVar15.y;
											(this.curRot).z = UVar15.z;
											(this.curRot).w = UVar15.w;
											return;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02ba6c14:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *pSVar4;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar5;

		if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_MovingSurface_TypeInfo,method);
		}
		pSVar4 =  Wardraft_Player_MovingSurface.Active;
		if (pSVar4 != null) {
			bVar3 = System_Collections_Generic_List<object>.Contains(pSVar4,this,  Method_System_Collections_Generic_List<MovingSurface>_Contains__);
			if (bVar3) {
		LAB_02ba6da4:
				this.moved = false;
				return;
			}
			if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar2 = Method_System_Collections_Generic_List<MovingSurface>_Add__;
			pSVar4 =  Wardraft_Player_MovingSurface.Active;
			if (pSVar4 != null) {
				pSVar5 = pSVar4._items;
				pSVar4._version = pSVar4._version + 1;
				if (pSVar5 != null) {
					uVar1 = pSVar4._size;
					if (uVar1 < (uint)pSVar5.Length) {
						pSVar4._size = uVar1 + 1;
						pSVar5[(int)uVar1] = this;
						func_0x026009b8(pSVar5.m_Items + (int)uVar1,this);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar4,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					goto LAB_02ba6da4;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_MovingSurface_TypeInfo,method);
		}
		__this_00 =  Wardraft_Player_MovingSurface.Active;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<MovingSurface>_Remove__);
			this.moved = false;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Pose(float ahead, out Vector3 p, out Quaternion r)
	{
		ushort uVar1;
		bool bVar2;
		VirtualInvokeData *pVVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Player_IMovingSurfaceDriver_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Player_IMovingSurfaceDriver_o *pWVar8;
		float fVar9;
		undefined4 in_register_00005004;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o UVar14;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		float fStack_38;

		fStack_38 = 0.0;
		uStack_48 = 0;
		uStack_40 = 0;
		uStack_50 = 0;
		pWVar8 = this._Driver_k__BackingField;
		if (pWVar8 != null) {
			pWVar5 = pWVar8.klass;
			uVar1._0_1_ = (pWVar5._2).rank;
			uVar1._1_1_ = (pWVar5._2).minimumAlignment;
			uVar6 = (ulong)uVar1;
			if (uVar6 != 0) {
				piVar7 = &((pWVar5._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Player_IMovingSurfaceDriver_TypeInfo) {
						pVVar3 = pWVar5.vtable + *piVar7;
						goto LAB_02ba6ef8;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Player_IMovingSurfaceDriver_TypeInfo,0);
		LAB_02ba6ef8:
			(*pVVar3.methodPtr) (CONCAT44(in_register_00005004,ahead),pWVar8,&uStack_40,&uStack_50,pVVar3.method);
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				pUVar4 = UnityEngine_Transform.get_parent(pUVar4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					if (pUVar4 == null) goto LAB_02ba703c;
					UVar13 = UnityEngine_Transform.TransformPoint(pUVar4,(float)uStack_40,uStack_40._4_4_,fStack_38);
					p.x = UVar13.x;
					p.y = UVar13.y;
					p.z = UVar13.z;
					UVar14 = UnityEngine_Transform.get_rotation(pUVar4);
					fVar12 = UVar14.w;
					fVar11 = UVar14.z;
					fVar10 = UVar14.y;
					fVar9 = UVar14.x;
					r.x = (fVar10 * (float)uStack_48 + fVar12 * (float)uStack_50 + fVar9 * uStack_48._4_4_) - fVar11 * uStack_50._4_4_;
					r.y = (fVar11 * (float)uStack_50 + fVar12 * uStack_50._4_4_ + fVar10 * uStack_48._4_4_) - fVar9 * (float)uStack_48;
					r.z = (fVar9 * uStack_50._4_4_ + fVar12 * (float)uStack_48 + fVar11 * uStack_48._4_4_) - fVar10 * (float)uStack_50;
					r.w = ((fVar12 * uStack_48._4_4_ - fVar9 * (float)uStack_50) - fVar10 * uStack_50._4_4_) - fVar11 * (float)uStack_48;
				}
				else {
					p.z = fStack_38;
					p.x = (float)uStack_40;
					p.y = uStack_40._4_4_;
					r.z = (float)uStack_48;
					r.w = uStack_48._4_4_;
					r.x = (float)uStack_50;
					r.y = uStack_50._4_4_;
				}
				return;
			}
		}
		LAB_02ba703c:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Rigidbody_o *pUVar6;
		UnityEngine_Vector3_o *p;
		MethodInfo *in_x3;
		bool bVar7;
		Wardraft_Player_IMovingSurfaceDriver_o *pWVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		undefined4 uVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Quaternion_o UVar34;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		fVar9 = UnityEngine_Time.get_time();
		p = &this.curPos;
		fVar16 = p.x;
		fVar22 = p.y;
		fVar10 = (this.curPos).z;
		fVar1 = (this.curRot).z;
		fVar2 = (this.curRot).w;
		fVar3 = (this.curRot).x;
		fVar4 = (this.curRot).y;
		pWVar8 = this._Driver_k__BackingField;
		this.frameTime = fVar9;
		(this.prevPos).x = fVar16;
		(this.prevPos).y = fVar22;
		(this.prevPos).z = fVar10;
		(this.prevRot).z = fVar1;
		(this.prevRot).w = fVar2;
		(this.prevRot).x = fVar3;
		(this.prevRot).y = fVar4;
		if (pWVar8 == null) {
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_02ba7358;
			UVar33 = UnityEngine_Transform.get_position(pUVar5);
			(this.curPos).x = UVar33.x;
			(this.curPos).y = UVar33.y;
			(this.curPos).z = UVar33.z;
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 == null) goto LAB_02ba7358;
			UVar34 = UnityEngine_Transform.get_rotation(pUVar5);
			(this.curRot).x = UVar34.x;
			(this.curRot).y = UVar34.y;
			(this.curRot).z = UVar34.z;
			(this.curRot).w = UVar34.w;
		}
		else {
			Wardraft_Player_MovingSurface.Pose(this,0.0,p,&this.curRot,in_x3);
		}
		uVar13 = (this.curPos).y;
		uVar17 = (this.curPos).z;
		uVar25 = (this.prevPos).y;
		uVar28 = (this.prevPos).z;
		fVar10 = (this.curPos).x - (this.prevPos).x;
		fVar10 = ((float)uVar17 - (float)uVar28) * ((float)uVar17 - (float)uVar28) + fVar10 * fVar10 + ((float)uVar13 - (float)uVar25) * ((float)uVar13 - (float)uVar25);
		if (fVar10 < 9.9999994e-11) {
			uVar14 = (this.prevRot).x;
			uVar18 = (this.prevRot).y;
			uVar31 = (this.prevRot).z;
			uVar32 = (this.prevRot).w;
			uVar20 = (this.curRot).x;
			uVar23 = (this.curRot).y;
			uVar26 = (this.curRot).z;
			uVar29 = (this.curRot).w;
			fVar16 = (float)uVar29 * (float)uVar32 + (float)uVar26 * (float)uVar31 + (float)uVar20 * (float)uVar14 + (float)uVar23 * (float)uVar18;
			this.moved = fVar16 <= 0.999999;
			if (fVar16 <= 0.999999) goto LAB_02ba7154;
		LAB_02ba71d4:
			bVar7 = false;
		}
		else {
			this.moved = true;
		LAB_02ba7154:
			if (fVar10 <= 0.04) {
				uVar21 = (this.prevRot).z;
				uVar24 = (this.prevRot).w;
				uVar11 = (this.curRot).x;
				uVar12 = (this.curRot).y;
				uVar15 = (this.prevRot).x;
				uVar19 = (this.prevRot).y;
				uVar27 = (this.curRot).z;
				uVar30 = (this.curRot).w;
				fVar10 = (float)NEON_fminnm(ABS((float)uVar24 * (float)uVar30 + (float)uVar21 * (float)uVar27 + (float)uVar15 * (float)uVar11 + (float)uVar19 * (float)uVar12),0x3f800000);
				if (0.999999 < fVar10) goto LAB_02ba71d4;
				fVar10 = (float)func_0x05699b20();
				bVar7 = 5.0 < (fVar10 + fVar10) * 57.29578;
			}
			else {
				bVar7 = true;
			}
		}
		this.teleported = bVar7;
		if (this.body != null) {
			UVar33 = UnityEngine_Rigidbody.get_position(this.body);
			fVar10 = UVar33.x - (this.curPos).x;
			fVar16 = UVar33.y - (this.curPos).y;
			fVar22 = UVar33.z - (this.curPos).z;
			if (fVar22 * fVar22 + fVar10 * fVar10 + fVar16 * fVar16 < 9.9999994e-11) {
				if (this.body == null) goto LAB_02ba7358;
				UVar34 = UnityEngine_Rigidbody.get_rotation(this.body);
				if (0.999999 < UVar34.w * (this.curRot).w + UVar34.z * (this.curRot).z + UVar34.x * (this.curRot).x + UVar34.y * (this.curRot).y) {
					pUVar5 = UnityEngine_Component.get_transform(this);
					if (pUVar5 == null) goto LAB_02ba7358;
					UVar33 = UnityEngine_Transform.get_position(pUVar5);
					fVar10 = UVar33.x - (this.curPos).x;
					fVar16 = UVar33.y - (this.curPos).y;
					fVar22 = UVar33.z - (this.curPos).z;
					if (fVar22 * fVar22 + fVar10 * fVar10 + fVar16 * fVar16 < 9.9999994e-11) {
						pUVar5 = UnityEngine_Component.get_transform(this);
						if (pUVar5 == null) goto LAB_02ba7358;
						UVar34 = UnityEngine_Transform.get_rotation(pUVar5);
						if (0.999999 < UVar34.w * (this.curRot).w + UVar34.z * (this.curRot).z + UVar34.x * (this.curRot).x + UVar34.y * (this.curRot).y) {
							return;
						}
					}
				}
			}
			pUVar5 = UnityEngine_Component.get_transform(this);
			if (pUVar5 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar5,this.curPos,this.curRot);
				if (this.body != null) {
					UnityEngine_Rigidbody.set_position(this.body,this.curPos);
					pUVar6 = this.body;
					if (pUVar6 != null) {
						fStack_28 = (this.curRot).z;
						fStack_24 = (this.curRot).w;
						fStack_30 = (this.curRot).x;
						fStack_2c = (this.curRot).y;
						if (pcRam0000000005e1c5a0 == (code *)0x0) {
							pcRam0000000005e1c5a0 = (code *)func_0x026009d0(&UNK_0117d4e7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */,0);
						}
						(*pcRam0000000005e1c5a0)(pUVar6,&fStack_30);
						return;
					}
				}
			}
		}
		LAB_02ba7358:
		ThrowNullReferenceException();
	}

	private void FixedUpdate()
	{
		UnityEngine_Quaternion_o rot;
		UnityEngine_Vector3_o position;
		float fVar1;
		MethodInfo *in_x3;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Quaternion_o UVar6;
		UnityEngine_Quaternion_o UStack_50;
		UnityEngine_Vector3_o UStack_40;

		UStack_40.z = 0.0;
		UStack_50.z = 0.0;
		UStack_50.w = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		if (this._Driver_k__BackingField == null) {
			return;
		}
		Wardraft_Player_MovingSurface.Pose(this,0.0,&UStack_40,&UStack_50,in_x3);
		fVar4 = UStack_40.z;
		fVar3 = UStack_40.y;
		fVar2 = UStack_40.x;
		if (this.body != null) {
			position.y = UStack_40.y;
			position.x = UStack_40.x;
			position.z = UStack_40.z;
			UVar5 = UnityEngine_Rigidbody.get_position(this.body);
			fVar2 = fVar2 - UVar5.x;
			fVar3 = fVar3 - UVar5.y;
			fVar4 = fVar4 - UVar5.z;
			if (9.9999994e-11 <= fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3) {
				if (this.body == null) goto LAB_02ba7470;
				UnityEngine_Rigidbody.MovePosition(this.body,position);
			}
			fVar1 = UStack_50.w;
			fVar4 = UStack_50.z;
			fVar3 = UStack_50.y;
			fVar2 = UStack_50.x;
			if (this.body != null) {
				rot.y = UStack_50.y;
				rot.x = UStack_50.x;
				rot.z = UStack_50.z;
				rot.w = UStack_50.w;
				UVar6 = UnityEngine_Rigidbody.get_rotation(this.body);
				if (fVar1 * UVar6.w + fVar4 * UVar6.z + fVar2 * UVar6.x + fVar3 * UVar6.y <= 0.999999) {
					if (this.body == null) goto LAB_02ba7470;
					UnityEngine_Rigidbody.MoveRotation(this.body,rot);
				}
				return;
			}
		}
		LAB_02ba7470:
		ThrowNullReferenceException();
	}

	private Vector3 Carry(Vector3 x)
	{
		UnityEngine_Quaternion_o rotation;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Quaternion_o rotation_00;

		fVar2 = (this.curPos).x;
		fVar1 = (this.curPos).y;
		fVar3 = (this.curPos).z;
		rotation = this.curRot;
		rotation_00 = UnityEngine_Quaternion.Inverse(this.prevRot);
		UVar4.x = x.x - (this.prevPos).x;
		UVar4.y = x.y - (this.prevPos).y;
		UVar4.z = x.z - (this.prevPos).z;
		UVar4 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar4);
		UVar4 = UnityEngine_Quaternion.op_Multiply(rotation,UVar4);
		UVar5.z = fVar3 + UVar4.z;
		UVar5.x = fVar2 + UVar4.x;
		UVar5.y = fVar1 + UVar4.y;
		return UVar5;
	}

	private Vector3 Uncarry(Vector3 y)
	{
		UnityEngine_Quaternion_o rotation;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Quaternion_o rotation_00;

		fVar3 = (this.prevPos).x;
		fVar2 = (this.prevPos).y;
		fVar1 = (this.prevPos).z;
		rotation = this.prevRot;
		rotation_00 = UnityEngine_Quaternion.Inverse(this.curRot);
		UVar4.x = y.x - (this.curPos).x;
		UVar4.y = y.y - (this.curPos).y;
		UVar4.z = y.z - (this.curPos).z;
		UVar4 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar4);
		UVar4 = UnityEngine_Quaternion.op_Multiply(rotation,UVar4);
		UVar5.x = fVar3 + UVar4.x;
		UVar5.y = fVar2 + UVar4.y;
		UVar5.z = fVar1 + UVar4.z;
		return UVar5;
	}

	private bool NearAny(Vector3 p, float reach)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Collider_array *pUVar3;
		UnityEngine_Object_o *x;
		ulong uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Bounds_o UStack_98;
		UnityEngine_Bounds_o UStack_80;

		UStack_80.m_Center.x = 0.0;
		UStack_80.m_Center.y = 0.0;
		UStack_80.m_Center.z = 0.0;
		UStack_80.m_Extents.x = 0.0;
		UStack_80.m_Extents.y = 0.0;
		UStack_80.m_Extents.z = 0.0;
		pUVar3 = this.cols;
		if (pUVar3 != null) {
			uVar4 = 0;
			do {
				uVar1 = (uint)pUVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar4) {
		LAB_02ba7778:
					return (long)uVar4 < (long)(int)uVar1;
				}
				x = pUVar3[uVar4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (x == null) break;
					bVar2 = UnityEngine_Collider.get_enabled(x);
					if (bVar2) {
						__this_00 = UnityEngine_Component.get_gameObject(x);
						if (__this_00 == null) break;
						bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
						if (bVar2) {
							UnityEngine_Collider.get_bounds(&UStack_98,x);
							UStack_80.m_Center.z = UStack_98.m_Center.z;
							UStack_80.m_Extents.x = UStack_98.m_Extents.x;
							UStack_80.m_Center.x = UStack_98.m_Center.x;
							UStack_80.m_Center.y = UStack_98.m_Center.y;
							UStack_80.m_Extents.y = UStack_98.m_Extents.y;
							UStack_80.m_Extents.z = UStack_98.m_Extents.z;
							UnityEngine_Bounds.Expand(&UStack_80,reach + reach);
							bVar2 = UnityEngine_Bounds.Contains(&UStack_80,p);
							if ((bVar2) && (UVar8 = UnityEngine_Collider.ClosestPoint(x,p), fVar5 = UVar8.x - p.x, fVar6 = UVar8.y - p.y, fVar7 = UVar8.z - p.z, fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6 <= reach * reach)) goto LAB_02ba7778;
						}
					}
				}
				pUVar3 = this.cols;
				uVar4 = uVar4 + 1;
			} while (pUVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private bool PushSphere(ref Vector3 p, float radius)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Collider_array *pUVar3;
		ulong uVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Object_o *x;
		ulong uVar6;
		bool bVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Ray_o UStack_120;
		UnityEngine_Bounds_o UStack_108;
		UnityEngine_RaycastHit_o UStack_f0;
		UnityEngine_Bounds_o UStack_c0;

		pUVar3 = this.cols;
		UStack_c0.m_Center.x = 0.0;
		UStack_c0.m_Center.y = 0.0;
		UStack_c0.m_Center.z = 0.0;
		UStack_c0.m_Extents.x = 0.0;
		UStack_c0.m_Extents.y = 0.0;
		UStack_c0.m_Extents.z = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		if (pUVar3 != null) {
			if ((int)pUVar3.Length < 1) {
				bVar7 = false;
			}
			else {
				bVar7 = false;
				uVar6 = 0;
				uVar4 = pUVar3.Length & 0xffffffff;
				do {
					x = pUVar3[uVar6];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						if (x == null) goto LAB_02ba7cbc;
						bVar2 = UnityEngine_Collider.get_enabled(x);
						if (bVar2) {
							__this_00 = UnityEngine_Component.get_gameObject(x);
							if (__this_00 == null) goto LAB_02ba7cbc;
							bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
							if (bVar2) {
								UnityEngine_Collider.get_bounds(&UStack_108,x);
								UStack_c0.m_Extents.x = UStack_108.m_Extents.x;
								UStack_c0.m_Center.z = UStack_108.m_Center.z;
								UStack_c0.m_Extents.z = UStack_108.m_Extents.z;
								UStack_c0.m_Extents.y = UStack_108.m_Extents.y;
								UStack_c0.m_Center.x = UStack_108.m_Center.x;
								UStack_c0.m_Center.y = UStack_108.m_Center.y;
								UnityEngine_Bounds.Expand(&UStack_c0,radius + radius);
								bVar2 = UnityEngine_Bounds.Contains(&UStack_c0,*p);
								if (bVar2) {
									UVar18 = UnityEngine_Collider.ClosestPoint(x,*p);
									fVar17 = p.x;
									fVar14 = p.y;
									fVar13 = p.z;
									fVar8 = fVar17 - UVar18.x;
									fVar9 = fVar14 - UVar18.y;
									fVar10 = fVar13 - UVar18.z;
									fVar11 = fVar8 * fVar8 + fVar9 * fVar9 + fVar10 * fVar10;
									if (fVar11 < radius * radius) {
										if (fVar11 <= 1e-12) {
											UVar18 = Wardraft_Player_MovingSurface.Uncarry(this,*p,method_00);
											fVar17 = fVar17 - UVar18.x;
											fVar14 = fVar14 - UVar18.y;
											fVar13 = fVar13 - UVar18.z;
											fVar8 = fVar13 * fVar13 + fVar17 * fVar17 + fVar14 * fVar14;
											if (fVar8 <= 1e-12) {
												rotation = this.curRot;
												UVar18 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3. upVector);
												fVar13 = UVar18.z;
												fVar14 = UVar18.y;
												fVar17 = UVar18.x;
											}
											else {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar8 = SQRT(fVar8);
												if (fVar8 <= 1e-05) {
													pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar17 = (pUVar5.zeroVector).x;
													fVar14 = (pUVar5.zeroVector).y;
													fVar13 = (pUVar5.zeroVector).z;
												}
												else {
													fVar17 = fVar17 / fVar8;
													fVar14 = fVar14 / fVar8;
													fVar13 = fVar13 / fVar8;
												}
											}
											UnityEngine_Collider.get_bounds(&UStack_108,x);
											fVar10 = UStack_108.m_Extents.z;
											fVar9 = UStack_108.m_Extents.y;
											fVar8 = UStack_108.m_Extents.x;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uVar15 = p.x;
											uVar16 = p.y;
											fVar11 = p.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar12 = SQRT(fVar13 * fVar13 + fVar17 * fVar17 + fVar14 * fVar14);
											if (fVar12 <= 1e-05) {
												pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
												UStack_120.m_Direction.x = (pUVar5.zeroVector).x;
												UStack_120.m_Direction.y = (pUVar5.zeroVector).y;
												UStack_120.m_Direction.z = (pUVar5.zeroVector).z;
											}
											else {
												UStack_120.m_Direction.x = -fVar17 / fVar12;
												UStack_120.m_Direction.y = -fVar14 / fVar12;
												UStack_120.m_Direction.z = -fVar13 / fVar12;
											}
											fVar8 = fVar8 + fVar8;
											fVar9 = fVar9 + fVar9;
											fVar10 = fVar10 + fVar10;
											fVar8 = SQRT(fVar8 * fVar8 + fVar9 * fVar9 + fVar10 * fVar10) + radius + 0.1;
											UStack_120.m_Origin.x = fVar17 * fVar8 + (float)uVar15;
											UStack_120.m_Origin.y = fVar14 * fVar8 + (float)uVar16;
											UStack_120.m_Origin.z = fVar13 * fVar8 + fVar11;
											bVar2 = UnityEngine_Collider.Raycast(x,&UStack_120,&UStack_f0,fVar8);
											if (!bVar2) goto LAB_02ba7c6c;
											UVar18 = UnityEngine_RaycastHit.get_point(&UStack_f0);
											fVar8 = this.skin + radius;
											fVar17 = UVar18.x + fVar17 * fVar8;
											fVar14 = UVar18.y + fVar14 * fVar8;
											fVar13 = UVar18.z + fVar13 * fVar8;
										}
										else {
											fVar11 = SQRT(fVar11);
											fVar12 = (radius - fVar11) + this.skin;
											fVar17 = fVar17 + (fVar8 / fVar11) * fVar12;
											fVar14 = fVar14 + (fVar9 / fVar11) * fVar12;
											fVar13 = fVar13 + (fVar10 / fVar11) * fVar12;
										}
										bVar7 = true;
										p.x = fVar17;
										p.y = fVar14;
										p.z = fVar13;
									}
								}
							}
						}
					}
		LAB_02ba7c6c:
					uVar1 = (uint)pUVar3.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			return bVar7;
		}
		LAB_02ba7cbc:
		ThrowNullReferenceException();
	}

	private bool PushSphere(ref Vector3 p, float radius, Collider[] cols)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *method_00;
		ulong uVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Object_o *x;
		ulong uVar5;
		bool bVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Ray_o UStack_120;
		UnityEngine_Bounds_o UStack_108;
		UnityEngine_RaycastHit_o UStack_f0;
		UnityEngine_Bounds_o UStack_c0;

		UStack_c0.m_Center.x = 0.0;
		UStack_c0.m_Center.y = 0.0;
		UStack_c0.m_Center.z = 0.0;
		UStack_c0.m_Extents.x = 0.0;
		UStack_c0.m_Extents.y = 0.0;
		UStack_c0.m_Extents.z = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		if (cols != null) {
			if ((int)cols.Length < 1) {
				bVar6 = false;
			}
			else {
				bVar6 = false;
				uVar5 = 0;
				uVar3 = cols.Length & 0xffffffff;
				do {
					x = cols[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						if (x == null) goto LAB_02ba7cbc;
						bVar2 = UnityEngine_Collider.get_enabled(x);
						if (bVar2) {
							__this_00 = UnityEngine_Component.get_gameObject(x);
							if (__this_00 == null) goto LAB_02ba7cbc;
							bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
							if (bVar2) {
								UnityEngine_Collider.get_bounds(&UStack_108,x);
								UStack_c0.m_Extents.x = UStack_108.m_Extents.x;
								UStack_c0.m_Center.z = UStack_108.m_Center.z;
								UStack_c0.m_Extents.z = UStack_108.m_Extents.z;
								UStack_c0.m_Extents.y = UStack_108.m_Extents.y;
								UStack_c0.m_Center.x = UStack_108.m_Center.x;
								UStack_c0.m_Center.y = UStack_108.m_Center.y;
								UnityEngine_Bounds.Expand(&UStack_c0,radius + radius);
								bVar2 = UnityEngine_Bounds.Contains(&UStack_c0,*p);
								if (bVar2) {
									UVar17 = UnityEngine_Collider.ClosestPoint(x,*p);
									fVar16 = p.x;
									fVar13 = p.y;
									fVar12 = p.z;
									fVar7 = fVar16 - UVar17.x;
									fVar8 = fVar13 - UVar17.y;
									fVar9 = fVar12 - UVar17.z;
									fVar10 = fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9;
									if (fVar10 < radius * radius) {
										if (fVar10 <= 1e-12) {
											UVar17 = Wardraft_Player_MovingSurface.Uncarry(this,*p,method_00);
											fVar16 = fVar16 - UVar17.x;
											fVar13 = fVar13 - UVar17.y;
											fVar12 = fVar12 - UVar17.z;
											fVar7 = fVar12 * fVar12 + fVar16 * fVar16 + fVar13 * fVar13;
											if (fVar7 <= 1e-12) {
												rotation = this.curRot;
												UVar17 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3. upVector);
												fVar12 = UVar17.z;
												fVar13 = UVar17.y;
												fVar16 = UVar17.x;
											}
											else {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar7 = SQRT(fVar7);
												if (fVar7 <= 1e-05) {
													pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar16 = (pUVar4.zeroVector).x;
													fVar13 = (pUVar4.zeroVector).y;
													fVar12 = (pUVar4.zeroVector).z;
												}
												else {
													fVar16 = fVar16 / fVar7;
													fVar13 = fVar13 / fVar7;
													fVar12 = fVar12 / fVar7;
												}
											}
											UnityEngine_Collider.get_bounds(&UStack_108,x);
											fVar9 = UStack_108.m_Extents.z;
											fVar8 = UStack_108.m_Extents.y;
											fVar7 = UStack_108.m_Extents.x;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uVar14 = p.x;
											uVar15 = p.y;
											fVar10 = p.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar11 = SQRT(fVar12 * fVar12 + fVar16 * fVar16 + fVar13 * fVar13);
											if (fVar11 <= 1e-05) {
												pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
												UStack_120.m_Direction.x = (pUVar4.zeroVector).x;
												UStack_120.m_Direction.y = (pUVar4.zeroVector).y;
												UStack_120.m_Direction.z = (pUVar4.zeroVector).z;
											}
											else {
												UStack_120.m_Direction.x = -fVar16 / fVar11;
												UStack_120.m_Direction.y = -fVar13 / fVar11;
												UStack_120.m_Direction.z = -fVar12 / fVar11;
											}
											fVar7 = fVar7 + fVar7;
											fVar8 = fVar8 + fVar8;
											fVar9 = fVar9 + fVar9;
											fVar7 = SQRT(fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9) + radius + 0.1;
											UStack_120.m_Origin.x = fVar16 * fVar7 + (float)uVar14;
											UStack_120.m_Origin.y = fVar13 * fVar7 + (float)uVar15;
											UStack_120.m_Origin.z = fVar12 * fVar7 + fVar10;
											bVar2 = UnityEngine_Collider.Raycast(x,&UStack_120,&UStack_f0,fVar7);
											if (!bVar2) goto LAB_02ba7c6c;
											UVar17 = UnityEngine_RaycastHit.get_point(&UStack_f0);
											fVar7 = this.skin + radius;
											fVar16 = UVar17.x + fVar16 * fVar7;
											fVar13 = UVar17.y + fVar13 * fVar7;
											fVar12 = UVar17.z + fVar12 * fVar7;
										}
										else {
											fVar10 = SQRT(fVar10);
											fVar11 = (radius - fVar10) + this.skin;
											fVar16 = fVar16 + (fVar7 / fVar10) * fVar11;
											fVar13 = fVar13 + (fVar8 / fVar10) * fVar11;
											fVar12 = fVar12 + (fVar9 / fVar10) * fVar11;
										}
										bVar6 = true;
										p.x = fVar16;
										p.y = fVar13;
										p.z = fVar12;
									}
								}
							}
						}
					}
		LAB_02ba7c6c:
					uVar1 = (uint)cols.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			return bVar6;
		}
		LAB_02ba7cbc:
		ThrowNullReferenceException();
	}

	private Vector3 PushCollider(Collider own)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Collider_array *pUVar4;
		UnityEngine_Object_o *x;
		ulong uVar5;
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
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o positionB;
		UnityEngine_Vector3_o positionA;
		UnityEngine_Quaternion_o rotationA;
		UnityEngine_Quaternion_o rotationB;
		UnityEngine_Bounds_o UStack_c0;
		float fStack_a4;
		UnityEngine_Vector3_o UStack_a0;

		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		fStack_a4 = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar10 = (pUVar3.zeroVector).x;
		fVar9 = (pUVar3.zeroVector).y;
		fVar8 = (pUVar3.zeroVector).z;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(own,null);
		if (!bVar2) {
			if (own != null) {
				bVar2 = UnityEngine_Collider.get_enabled(own);
				if (!bVar2) goto LAB_02ba8018;
				__this_00 = UnityEngine_Component.get_transform(own);
				UnityEngine_Collider.get_bounds(&UStack_c0,own);
				pUVar4 = this.bodyCols;
				if (pUVar4 != null) {
					fVar11 = UStack_c0.m_Center.x + UStack_c0.m_Extents.x;
					fVar13 = UStack_c0.m_Center.x - UStack_c0.m_Extents.x;
					fVar6 = UStack_c0.m_Center.z + UStack_c0.m_Extents.z;
					uVar5 = 0;
					fVar12 = UStack_c0.m_Center.y + UStack_c0.m_Extents.y;
					fVar14 = UStack_c0.m_Center.y - UStack_c0.m_Extents.y;
					fVar15 = UStack_c0.m_Center.z - UStack_c0.m_Extents.z;
					do {
						uVar1 = (uint)pUVar4.Length;
						if ((long)(int)uVar1 <= (long)uVar5) goto LAB_02ba8018;
						x = pUVar4[uVar5];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar2) {
							if (x == null) break;
							bVar2 = UnityEngine_Collider.get_enabled(x);
							if (bVar2) {
								__this_01 = UnityEngine_Component.get_gameObject(x);
								if (__this_01 == null) break;
								bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
								if ((((bVar2) && (UnityEngine_Collider.get_bounds(&UStack_c0,x), UStack_c0.m_Center.x - UStack_c0.m_Extents.x <= fVar11)) && (fVar14 <= UStack_c0.m_Center.y + UStack_c0.m_Extents.y)) && (((fVar13 <= UStack_c0.m_Center.x + UStack_c0.m_Extents.x && (UStack_c0.m_Center.y - UStack_c0.m_Extents.y <= fVar12)) && ((UStack_c0.m_Center.z - UStack_c0.m_Extents.z <= fVar6 && (fVar15 <= UStack_c0.m_Center.z + UStack_c0.m_Extents.z)))))) {
									__this_02 = UnityEngine_Component.get_transform(x);
									if (__this_00 == null) break;
									UVar16 = UnityEngine_Transform.get_position(__this_00);
									rotationA = UnityEngine_Transform.get_rotation(__this_00);
									if (__this_02 == null) break;
									positionB = UnityEngine_Transform.get_position(__this_02);
									rotationB = UnityEngine_Transform.get_rotation(__this_02);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									positionA.x = fVar10 + UVar16.x;
									positionA.y = fVar9 + UVar16.y;
									positionA.z = fVar8 + UVar16.z;
									bVar2 = UnityEngine_Physics.ComputePenetration(own,positionA,rotationA,x,positionB, rotationB,&UStack_a0,&fStack_a4);
									if (bVar2) {
										fVar7 = fStack_a4 + this.skin;
										fVar10 = fVar10 + UStack_a0.x * fVar7;
										fVar9 = fVar9 + UStack_a0.y * fVar7;
										fVar8 = fVar8 + UStack_a0.z * fVar7;
									}
								}
							}
						}
						pUVar4 = this.bodyCols;
						uVar5 = uVar5 + 1;
					} while (pUVar4 != null);
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02ba8018:
		UVar16.y = fVar9;
		UVar16.x = fVar10;
		UVar16.z = fVar8;
		return UVar16;
	}

	private bool BodyResting(Collider own, float reach, out Vector3 contact)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Collider_array *pUVar3;
		UnityEngine_Object_o *x;
		ulong uVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o positionB;
		UnityEngine_Vector3_o positionA;
		UnityEngine_Quaternion_o UVar7;
		UnityEngine_Quaternion_o rotationB;
		UnityEngine_Bounds_o UStack_e8;
		UnityEngine_Vector3_o UStack_d0;
		UnityEngine_Bounds_o UStack_c0;
		float fStack_54;

		UStack_c0.m_Center.x = 0.0;
		UStack_c0.m_Center.y = 0.0;
		UStack_c0.m_Center.z = 0.0;
		UStack_c0.m_Extents.x = 0.0;
		UStack_c0.m_Extents.y = 0.0;
		UStack_c0.m_Extents.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		fStack_54 = 0.0;
		contact.z = 0.0;
		contact.x = 0.0;
		contact.y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(own,null);
		if (bVar2) {
			return false;
		}
		if (own != null) {
			bVar2 = UnityEngine_Collider.get_enabled(own);
			if (!bVar2) {
				return false;
			}
			__this_00 = UnityEngine_Component.get_transform(own);
			UVar7 = this.curRot;
			UVar5 = UnityEngine_Quaternion.op_Multiply(UVar7,UnityEngine_Vector3.upVector);
			UnityEngine_Collider.get_bounds(&UStack_e8,own);
			UStack_c0.m_Extents.x = UStack_e8.m_Extents.x;
			UStack_c0.m_Center.z = UStack_e8.m_Center.z;
			UStack_c0.m_Center.y = UStack_e8.m_Center.y;
			UStack_c0.m_Center.x = UStack_e8.m_Center.x;
			UStack_c0.m_Extents.z = UStack_e8.m_Extents.z;
			UStack_c0.m_Extents.y = UStack_e8.m_Extents.y;
			UnityEngine_Bounds.Expand(&UStack_c0,reach + reach);
			pUVar3 = this.bodyCols;
			if (pUVar3 != null) {
				uVar4 = 0;
				do {
					uVar1 = (uint)pUVar3.Length;
					if ((long)(int)uVar1 <= (long)uVar4) {
						return false;
					}
					x = pUVar3[uVar4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						if (x == null) break;
						bVar2 = UnityEngine_Collider.get_enabled(x);
						if (bVar2) {
							__this_01 = UnityEngine_Component.get_gameObject(x);
							if (__this_01 == null) break;
							bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
							if (bVar2) {
								UnityEngine_Collider.get_bounds(&UStack_e8,x);
								if (UStack_e8.m_Center.x - UStack_e8.m_Extents.x <= UStack_c0.m_Center.x + UStack_c0.m_Extents.x) {
									if (((UStack_c0.m_Center.y - UStack_c0.m_Extents.y <= UStack_e8.m_Center.y + UStack_e8.m_Extents.y) && (UStack_c0.m_Center.x - UStack_c0.m_Extents.x <= UStack_e8.m_Center.x + UStack_e8.m_Extents.x)) && (UStack_e8.m_Center.y - UStack_e8.m_Extents.y <= UStack_c0.m_Center.y + UStack_c0.m_Extents.y)) {
										if ((UStack_e8.m_Center.z - UStack_e8.m_Extents.z <= UStack_c0.m_Center.z + UStack_c0.m_Extents.z) && (UStack_c0.m_Center.z - UStack_c0.m_Extents.z <= UStack_e8.m_Center.z + UStack_e8.m_Extents.z)) {
											__this_02 = UnityEngine_Component.get_transform(x);
											if (__this_00 == null) break;
											UVar6 = UnityEngine_Transform.get_position(__this_00);
											UVar7 = UnityEngine_Transform.get_rotation(__this_00);
											if (__this_02 == null) break;
											positionB = UnityEngine_Transform.get_position(__this_02);
											rotationB = UnityEngine_Transform.get_rotation(__this_02);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											positionA.x = UVar6.x - UVar5.x * reach;
											positionA.y = UVar6.y - UVar5.y * reach;
											positionA.z = UVar6.z - UVar5.z * reach;
											bVar2 = UnityEngine_Physics.ComputePenetration(own,positionA,UVar7,x,positionB, rotationB,&UStack_d0,&fStack_54);
											if (bVar2) {
												UnityEngine_Collider.get_bounds(&UStack_e8,own);
												UVar5.y = UStack_e8.m_Center.y;
												UVar5.x = UStack_e8.m_Center.x;
												UVar5.z = UStack_e8.m_Center.z;
												UVar5 = UnityEngine_Collider.ClosestPoint(x,UVar5);
												contact.x = UVar5.x;
												contact.y = UVar5.y;
												contact.z = UVar5.z;
												return true;
											}
										}
									}
								}
							}
						}
					}
					pUVar3 = this.bodyCols;
					uVar4 = uVar4 + 1;
				} while (pUVar3 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public static void BeforeLocomotion(Player p, Rigidbody rig, ref Vector3 leftHand, ref Vector3 rightHand, ref Vector3 lastHead)
	{
		UnityEngine_CapsuleCollider_o **ppUVar1;
		UnityEngine_SphereCollider_o **ppUVar2;
		UnityEngine_CapsuleCollider_o **ppUVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		Wardraft_Player_MovingSurface_o *this;
		UnityEngine_Transform_o *pUVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar8;
		UnityEngine_Collider_array *cols;
		UnityEngine_Vector3_o *method_03;
		System_Collections_Generic_List_MovingSurface__o *pSVar9;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar10;
		int index;
		UnityEngine_Object_o *pUVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float radius;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		Il2CppArrayBounds *pIStack_b0;
		float fStack_a8;

		method_03 = rightHand;
		fStack_a8 = 0.0;
		pIStack_b0 = (Il2CppArrayBounds *)0x0;
		fStack_b8 = 0.0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar9 = Wardraft_Player_MovingSurface.Active;
		if (pSVar9 == null) {
		LAB_02ba8bc0:
			ThrowNullReferenceException();
		}
		if (pSVar9._size != 0) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(p,null);
			if (!bVar4) {
				if (p != null) {
					radius = p.minimumRaycastDistance;
					ppUVar1 = &p.bodyCollider;
					index = 0;
					ppUVar2 = &p.headCollider;
					do {
						if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 =  Wardraft_Player_MovingSurface.Active;
						if (__this_00 == null) break;
						if (__this_00._size <= index) {
							return;
						}
						if ((Wardraft_Player_MovingSurface_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							__this_00 =  Wardraft_Player_MovingSurface.Active;
							if (__this_00 == null) break;
						}
						this =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<MovingSurface>_get_Item__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						cols = 0x0;
						bVar4 = UnityEngine_Object.op_Equality(this,null);
						if (!bVar4) {
							if (this == null) break;
							if (this.moved != false) {
								if (this.teleported == false) {
									pMVar8 = method_00;
									if (p.wasLeftHandTouching == false) {
										bVar4 = false;
									}
									else {
										if ((p.leftGripAnchor).hasValue == false) {
											UVar18 = Wardraft_Player_MovingSurface.Carry(this,*leftHand,method_00);
											bVar4 = Wardraft_Player_MovingSurface.NearAny(this,UVar18,radius + this.contactReach,method_01);
											pMVar8 = extraout_x1;
											if (!bVar4) goto LAB_02ba883c;
											bVar4 = true;
											leftHand.x = UVar18.x;
											leftHand.y = UVar18.y;
											leftHand.z = UVar18.z;
										}
										else {
		LAB_02ba883c:
											bVar4 = false;
										}
										if (this.teleported != false) {
											bVar5 = false;
											goto LAB_02ba8660;
										}
									}
									if ((p.wasRightHandTouching == false) || ((p.rightGripAnchor).hasValue != false))
									{
		LAB_02ba88ac:
										bVar5 = false;
									}
									else {
										UVar18 = Wardraft_Player_MovingSurface.Carry(this,*rightHand,pMVar8);
										bVar5 = Wardraft_Player_MovingSurface.NearAny(this,UVar18,radius + this.contactReach,method_02);
										if (!bVar5) goto LAB_02ba88ac;
										rightHand.x = UVar18.x;
										rightHand.y = UVar18.y;
										rightHand.z = UVar18.z;
										bVar5 = true;
									}
									if (((this.teleported == false) && (p.wasLeftHandTouching == false)) && (p.wasRightHandTouching == false)) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										cols = 0x0;
										bVar6 = UnityEngine_Object.op_Inequality(rig,null);
										if (bVar6) {
											pUVar11 = *ppUVar1;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar6 = UnityEngine_Object.op_Inequality(pUVar11,null);
											ppUVar3 = ppUVar1;
											if (!bVar6) {
												ppUVar3 = (UnityEngine_CapsuleCollider_o **)ppUVar2;
											}
											cols = &fStack_c0;
											bVar6 = Wardraft_Player_MovingSurface.BodyResting(this,*ppUVar3, this.contactReach,cols, method_03);
											pMVar8 = extraout_x1_00;
											if (!bVar6) {
												cols = &fStack_c0;
												bVar6 = Wardraft_Player_MovingSurface.BodyResting(this,*ppUVar2, this.contactReach,cols, method_03);
												pMVar8 = extraout_x1_01;
												if (!bVar6) goto LAB_02ba8660;
											}
											fVar15 = fStack_b8;
											fVar17 = fStack_bc;
											fVar16 = fStack_c0;
											UVar18.y = fStack_bc;
											UVar18.x = fStack_c0;
											UVar18.z = fStack_b8;
											UVar18 = Wardraft_Player_MovingSurface.Uncarry(this,UVar18,pMVar8);
											pUVar7 = UnityEngine_Component.get_transform(p);
											if (pUVar7 == null) break;
											fVar16 = fVar16 - UVar18.x;
											fVar17 = fVar17 - UVar18.y;
											fVar15 = fVar15 - UVar18.z;
											UVar18 = UnityEngine_Transform.get_position(pUVar7);
											value_00.x = fVar16 + UVar18.x;
											value_00.y = fVar17 + UVar18.y;
											value_00.z = fVar15 + UVar18.z;
											UnityEngine_Transform.set_position(pUVar7,value_00);
											lastHead.x = fVar16 + lastHead.x;
											lastHead.y = fVar17 + lastHead.y;
											lastHead.z = fVar15 + lastHead.z;
										}
									}
								}
								else {
									bVar5 = false;
									bVar4 = false;
								}
		LAB_02ba8660:
								if ((p.leftGripAnchor).hasValue == false) {
									cols = this.cols;
									Wardraft_Player_MovingSurface.PushSphere(this,leftHand,radius,cols,method_03);
								}
								if ((p.rightGripAnchor).hasValue == false) {
									cols = this.cols;
									Wardraft_Player_MovingSurface.PushSphere(this,rightHand,radius,cols,method_03);
								}
								UVar18 = Wardraft_Player_MovingSurface.PushCollider(this,*ppUVar2,cols);
								fVar14 = UVar18.z;
								fVar13 = UVar18.y;
								fVar12 = UVar18.x;
								UVar18 = Wardraft_Player_MovingSurface.PushCollider(this,*ppUVar1,cols);
								fVar17 = UVar18.z;
								fVar16 = UVar18.y;
								fVar15 = UVar18.x;
								if (fVar17 * fVar17 + fVar15 * fVar15 + fVar16 * fVar16 <= fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13) {
									fVar15 = fVar12;
									fVar16 = fVar13;
									fVar17 = fVar14;
								}
								pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar12 = fVar15 - (pUVar10.zeroVector).x;
								fVar13 = fVar16 - (pUVar10.zeroVector).y;
								fVar14 = fVar17 - (pUVar10.zeroVector).z;
								if (9.9999994e-11 <= fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13) {
									pUVar7 = UnityEngine_Component.get_transform(p);
									if (pUVar7 == null) break;
									UVar18 = UnityEngine_Transform.get_position(pUVar7);
									value.x = fVar15 + UVar18.x;
									value.y = fVar16 + UVar18.y;
									value.z = fVar17 + UVar18.z;
									UnityEngine_Transform.set_position(pUVar7,value);
									lastHead.x = fVar15 + lastHead.x;
									lastHead.y = fVar16 + lastHead.y;
									lastHead.z = fVar17 + lastHead.z;
									if ((!bVar4) && (p.wasLeftHandTouching == false)) {
										leftHand.x = fVar15 + leftHand.x;
										leftHand.y = fVar16 + leftHand.y;
										leftHand.z = fVar17 + leftHand.z;
									}
									if ((!bVar5) && (p.wasRightHandTouching == false)) {
										rightHand.x = fVar15 + rightHand.x;
										rightHand.y = fVar16 + rightHand.y;
										rightHand.z = fVar17 + rightHand.z;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(rig,null);
									if (bVar4) {
										if (rig == null) break;
										bVar4 = UnityEngine_Rigidbody.get_isKinematic(rig);
										if (!bVar4) {
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar12 = SQRT(fVar17 * fVar17 + fVar15 * fVar15 + fVar16 * fVar16);
											if (fVar12 <= 1e-05) {
												pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar15 = (pUVar10.zeroVector).x;
												fVar16 = (pUVar10.zeroVector).y;
												fVar17 = (pUVar10.zeroVector).z;
											}
											else {
												fVar15 = fVar15 / fVar12;
												fVar16 = fVar16 / fVar12;
												fVar17 = fVar17 / fVar12;
											}
											UVar18 = UnityEngine_Rigidbody.get_velocity(rig);
											fVar12 = fVar17 * UVar18.z + fVar15 * UVar18.x + fVar16 * UVar18.y;
											if (fVar12 < 0.0) {
												UVar18 = UnityEngine_Rigidbody.get_velocity(rig);
												value_01.x = UVar18.x - fVar15 * fVar12;
												value_01.y = UVar18.y - fVar16 * fVar12;
												value_01.z = UVar18.z - fVar17 * fVar12;
												UnityEngine_Rigidbody.set_velocity(rig,value_01);
											}
										}
									}
								}
								fStack_a8 = lastHead.z;
								pIStack_b0 = *(Il2CppArrayBounds **)lastHead;
								pUVar11 = *ppUVar2;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar11,null);
								if (bVar4) {
									if (*ppUVar2 == null) break;
									fVar16 = UnityEngine_SphereCollider.get_radius(*ppUVar2);
									bVar4 = Wardraft_Player_MovingSurface.PushSphere(this,&pIStack_b0,fVar16, this.bodyCols,method_03);
									if (bVar4) {
										lastHead.z = fStack_a8;
										*(Il2CppArrayBounds **)lastHead = pIStack_b0;
									}
								}
							}
						}
						index = index + 1;
					} while( true );
				}
				goto LAB_02ba8bc0;
			}
		}
		return;
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Quaternion_c *pUVar4;
		UnityEngine_Collider_array *pUVar5;
		UnityEngine_Quaternion_StaticFields *pUVar6;

		this.contactReach = 0.02;
		this.skin = 0.001;
		pUVar5 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0);
		this.cols = pUVar5;
		func_0x026009b8();
		pUVar5 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0);
		this.bodyCols = pUVar5;
		func_0x026009b8();
		pUVar4 = UnityEngine_Quaternion_TypeInfo;
		pUVar6 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar6.identityQuaternion).w;
		fVar2 = (pUVar6.identityQuaternion).x;
		fVar3 = (pUVar6.identityQuaternion).y;
		(this.prevRot).z = (pUVar6.identityQuaternion).z;
		(this.prevRot).w = fVar1;
		(this.prevRot).x = fVar2;
		(this.prevRot).y = fVar3;
		pUVar6 = pUVar4.static_fields;
		fVar1 = (pUVar6.identityQuaternion).w;
		fVar2 = (pUVar6.identityQuaternion).x;
		fVar3 = (pUVar6.identityQuaternion).y;
		(this.curRot).z = (pUVar6.identityQuaternion).z;
		(this.curRot).w = fVar1;
		(this.curRot).x = fVar2;
		(this.curRot).y = fVar3;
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
		System_Collections_Generic_List_object__o *this;
		Wardraft_Player_MovingSurface_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<MovingSurface>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,4, Method_System_Collections_Generic_List<MovingSurface>__ctor__);
		Wardraft_Player_MovingSurface.Active = this;
		pWVar4 = Wardraft_Player_MovingSurface_TypeInfo.static_fields;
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

