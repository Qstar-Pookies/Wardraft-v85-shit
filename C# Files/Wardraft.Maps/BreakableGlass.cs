// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
[RequireComponent(typeof(BoxCollider))]
public class BreakableGlass : MonoBehaviour, IShotReactive, IMeleeBreakable, IThrownCopyBreakable // TypeDefIndex: 569
{
	// Fields
	[Tooltip("Index in the map's MapBreakables list (set by the builder; the same on every machine).")]
	public int id; // 0x20
	public Vector2 size; // 0x24
	public MapOpening opening; // 0x30
	[CompilerGenerated]
	private bool <Broken>k__BackingField; // 0x38
	[CompilerGenerated]
	private BoxCollider <Collider>k__BackingField; // 0x40
	[CompilerGenerated]
	private MeshRenderer <Renderer>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector2 <LastImpact>k__BackingField; // 0x50
	internal GlassShards shards; // 0x58
	internal GlassBreakRecord record; // 0x60
	internal GameObject shardGo; // 0x88
	internal Mesh shardMesh; // 0x90
	internal MeshRenderer shardRenderer; // 0x98

	// Properties
	public bool Broken { get; set; }
	public BoxCollider Collider { get; set; }
	public MeshRenderer Renderer { get; set; }
	public Vector2 LastImpact { get; set; }

	// Methods

	[CompilerGenerated]
	public bool get_Broken()
	{
		return this._Broken_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Broken(bool value)
	{
		this._Broken_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public BoxCollider get_Collider()
	{
		return this._Collider_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Collider(BoxCollider value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_BoxCollider_o **ppUVar4;

		ppUVar4 = &this._Collider_k__BackingField;
		*ppUVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public MeshRenderer get_Renderer()
	{
		return this._Renderer_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Renderer(MeshRenderer value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_MeshRenderer_o **ppUVar4;

		ppUVar4 = &this._Renderer_k__BackingField;
		*ppUVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public Vector2 get_LastImpact()
	{
		return this._LastImpact_k__BackingField;
	}

	[CompilerGenerated]
	internal void set_LastImpact(Vector2 value)
	{
		(this._LastImpact_k__BackingField).x = value.x;
		(this._LastImpact_k__BackingField).y = value.y;
		return;
	}

	internal void PrepareShards(Transform parent, Material mat)
	{
		UnityEngine_Vector3_o position;
		bool bVar1;
		int __this_00;
		int value;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar5;
		UnityEngine_MeshRenderer_o **ppUVar6;
		UnityEngine_GameObject_o **ppUVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Mesh_o **ppUVar9;
		UnityEngine_GameObject_o *__this_02;

		ppUVar7 = &this.shardGo;
		pUVar8 = *ppUVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			return;
		}
		__this_00 = (int)this + 0x20;
		pSVar2 = System_Int32.ToString(__this_00);
		pSVar2 = System_String.Concat("Shards_",pSVar2);
		pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar3,pSVar2);
		this.shardGo = pUVar3;
		func_0x026009b8(ppUVar7,pUVar3);
		if ((this.shardGo != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this.shardGo), pUVar4 != null)) {
			UnityEngine_Transform.SetParent(pUVar4,parent,false);
			if (*ppUVar7 != null) {
				pUVar4 = UnityEngine_GameObject.get_transform(*ppUVar7);
				position = UnityEngine_Vector3.zeroVector;
				if (pUVar4 != null) {
					UnityEngine_Transform.SetPositionAndRotation(pUVar4,position, UnityEngine_Quaternion.identityQuaternion);
					__this_02 = this.shardGo;
					pUVar3 = UnityEngine_Component.get_gameObject(this);
					if (pUVar3 != null) {
						value = UnityEngine_GameObject.get_layer(pUVar3);
						if (__this_02 != null) {
							UnityEngine_GameObject.set_layer(__this_02,value);
							pUVar8 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
							UnityEngine_Mesh.ctor(pUVar8);
							pSVar2 = System_Int32.ToString(__this_00);
							pSVar2 = System_String.Concat("GlassShards_",pSVar2);
							if (pUVar8 != null) {
								UnityEngine_Object.set_name(pUVar8,pSVar2);
								ppUVar9 = &this.shardMesh;
								*ppUVar9 = pUVar8;
								func_0x026009b8(ppUVar9,pUVar8);
								if (*ppUVar9 != null) {
									UnityEngine_Mesh.MarkDynamic(*ppUVar9);
									if ((*ppUVar7 != null) && (__this_01 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar7,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), __this_01 != null)) {
										UnityEngine_MeshFilter.set_sharedMesh(__this_01,*ppUVar9);
										if (*ppUVar7 != null) {
											pUVar5 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar7, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
											ppUVar6 = &this.shardRenderer;
											*ppUVar6 = pUVar5;
											func_0x026009b8(ppUVar6,pUVar5);
											if (*ppUVar6 != null) {
												UnityEngine_Renderer.set_sharedMaterial(*ppUVar6,mat);
												if (*ppUVar6 != null) {
													UnityEngine_Renderer.set_shadowCastingMode(*ppUVar6,0);
													if (*ppUVar6 != null) {
														UnityEngine_Renderer.set_receiveShadows(*ppUVar6,false);
														if (*ppUVar6 != null) {
															UnityEngine_Renderer.set_lightProbeUsage(*ppUVar6,0);
															if (*ppUVar6 != null)
															{
																UnityEngine_Renderer.set_reflectionProbeUsage(*ppUVar6,0);
																pUVar5 = *ppUVar6;
																if (pUVar5 != null) {
																	if (pcRam0000000005e1a1e8 == (code *)0x0) {
																		pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
																	}
																	(*pcRam0000000005e1a1e8)(pUVar5,0);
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
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_BoxCollider_o *pUVar4;
		UnityEngine_BoxCollider_o **ppUVar5;

		pUVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<BoxCollider>__);
		ppUVar5 = &this._Collider_k__BackingField;
		*ppUVar5 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public Vector2 ToPane(Vector3 world)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector2_o UStack_40;
		undefined4 uStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			uStack_38 = 0;
			UStack_40.x = 0.0;
			UStack_40.y = 0.0;
			fStack_30 = world.x;
			fStack_2c = world.y;
			fStack_28 = world.z;
			if (pcRam0000000005e1b3c8 == (code *)0x0) {
				pcRam0000000005e1b3c8 = (code *)func_0x026009d0(&UNK_0118a6cb /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b3c8)(pUVar1,&fStack_30,&UStack_40);
			return UStack_40;
		}
		ThrowNullReferenceException();
	}

	public Vector3 ClosestPoint(Vector3 world, float inset = 0)
	{
		UnityEngine_Transform_o *pUVar1;

		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UnityEngine_Transform.InverseTransformPoint(pUVar1,world);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				if (pcRam0000000005e1b3c0 == (code *)0x0) {
					pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b3c0)(pUVar1,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return (UnityEngine_Vector3_o)ZEXT812(0);
			}
		}
		ThrowNullReferenceException();
	}

	public bool OnBulletHit(in RaycastHit hit, Vector3 direction, bool authoritative)
	{
		bool bVar1;
		Wardraft_Maps_MapBreakables_o *pWVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Vector3_o worldPoint;
		UnityEngine_RaycastHit_o UStack_80;

		UStack_80.m_UV.y = 0.0;
		UStack_80.m_Collider = 0;
		UStack_80.m_UV.x = 0.0;
		UStack_80.m_Point.z = 0.0;
		UStack_80.m_Normal.x = 0.0;
		UStack_80.m_Point.x = 0.0;
		UStack_80.m_Point.y = 0.0;
		UStack_80.m_FaceID = 0;
		UStack_80.m_Distance = 0.0;
		UStack_80.m_Normal.y = 0.0;
		UStack_80.m_Normal.z = 0.0;
		if (this._Broken_k__BackingField == false) {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
			if (bVar1) {
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_80._36_8_ = *(undefined8 *)&(hit.m_UV).y;
				uVar3 = (hit.m_UV).x;
				UStack_80._8_8_ = *(undefined8 *)&(hit.m_Point).z;
				UStack_80.m_Point.x = (hit.m_Point).x;
				UStack_80.m_Point.y = (hit.m_Point).y;
				uVar4 = hit.m_FaceID;
				uVar5 = hit.m_Distance;
				UStack_80.m_Normal.y = (hit.m_Normal).y;
				UStack_80.m_Normal.z = (hit.m_Normal).z;
				pWVar2 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
				UStack_80.m_FaceID = uVar4;
				UStack_80.m_Distance = (float)uVar5;
				UStack_80.m_UV.x = (float)uVar3;
				worldPoint = UnityEngine_RaycastHit.get_point(&UStack_80);
				if (authoritative) {
					if (pWVar2 == null) {
		LAB_0282017c:
						ThrowNullReferenceException();
					}
					Wardraft_Maps_MapBreakables.BreakGlassLocal(pWVar2,this,worldPoint,direction,0,method);
				}
				else {
					if (pWVar2 == null) goto LAB_0282017c;
					Wardraft_Maps_MapBreakables.PredictGlass(pWVar2,this,worldPoint,direction,0,method);
				}
			}
		}
		return true;
	}

	public void OnMeleeHit(Vector3 point, Vector3 direction, bool thrown)
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Maps_MapEvents_c *method_00;
		Wardraft_Maps_GlassBreakRecord_array *recs;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		undefined1 uVar4;
		Wardraft_Maps_MapBreakables_o *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		Wardraft_Maps_GlassBreakRecord_o WStack_100;
		undefined8 uStack_d0;
		UnityEngine_Vector2_o UStack_c8;
		undefined1 auStack_c0 [8];
		ulong uStack_b8;
		undefined8 uStack_b0;
		ulong uStack_a0;
		UnityEngine_Vector2_o UStack_98;
		undefined1 auStack_90 [48];

		fVar7 = direction.z;
		fVar6 = direction.x;
		if (this._Broken_k__BackingField == false) {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar2) {
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
				uVar4 = 1;
				if (thrown) {
					uVar4 = 2;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(this,null);
				if (!bVar2) {
					if (this == null) {
		LAB_02820484:
						ThrowNullReferenceException();
					}
					if (this._Broken_k__BackingField == false) {
						uStack_b0._0_4_ = 0;
						uStack_b0._4_4_ = 0;
						UStack_c8.x = 0.0;
						UStack_c8.y = 0.0;
						uStack_b8 = 0;
						auStack_c0._0_4_ = 0.0;
						auStack_c0._4_4_ = 0.0;
						uStack_d0 = (ulong)CONCAT14(uVar4,this.id);
						UStack_c8 = Wardraft_Maps_BreakableGlass.ToPane(this,point,method_01);
						fVar8 = fVar7 * fVar7 + fVar6 * fVar6 + direction.y * direction.y;
						if (fVar8 <= 1e-06) {
							__this_00 = UnityEngine_Component.get_transform(this);
							if (__this_00 == null) goto LAB_02820484;
							UVar9 = UnityEngine_Transform.get_forward(__this_00);
							fVar6 = -UVar9.x;
							fVar7 = -UVar9.z;
						}
						else {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar8 = SQRT(fVar8);
							if (fVar8 <= 1e-05) {
								fVar6 = (UnityEngine_Vector3.zeroVector).x;
								fVar7 = (UnityEngine_Vector3.zeroVector).z;
							}
							else {
								fVar6 = fVar6 / fVar8;
								fVar7 = fVar7 / fVar8;
							}
						}
						auStack_c0._0_4_ = fVar6;
						uStack_b8._0_4_ = fVar7;
						iVar1 = this.id;
						if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uStack_b8 = CONCAT44(iVar1 * 0x9e37 + 0xce70,(float)uStack_b8) & 0xfffeffffffff | 0x100000000;
						method_00 = Wardraft_Maps_MapEvents_TypeInfo;
						if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						uVar3 = Wardraft_Maps_MapEvents.get_NowMs(method_00);
						uStack_b0 = CONCAT44(uStack_b0._4_4_,uVar3);
						auStack_90._20_4_ = Wardraft_Maps_MapEvents.get_LocalActor((ulong)uVar3);
						uStack_b0._4_4_ = auStack_90._20_4_;
						method_02 = 0x1;
						UStack_98 = UStack_c8;
						uStack_a0 = uStack_d0;
						auStack_90._8_8_ = uStack_b8;
						auStack_90._0_8_ = auStack_c0;
						WStack_100.impact = UStack_c8;
						WStack_100.id = (undefined4)uStack_d0;
						WStack_100.cause = uStack_d0._4_1_;
						WStack_100._5_3_ = uStack_d0._5_3_;
						WStack_100.vec.z = (float)uStack_b8;
						WStack_100.seed = uStack_b8._4_4_;
						WStack_100.vec.x = (float)auStack_c0._0_4_;
						WStack_100.vec.y = (float)auStack_c0._4_4_;
						auStack_90._16_4_ = (int)uStack_b0;
						WStack_100.timeMs = (int)uStack_b0;
						WStack_100.actor = auStack_90._20_4_;
						Wardraft_Maps_MapBreakables.Apply(pWVar5,&WStack_100,true,in_x3);
						recs =  func_0x02600adc(Wardraft_Maps_GlassBreakRecord___TypeInfo,1);
						if (recs == null) goto LAB_02820484;
						recs[0].timeMs = auStack_90._16_4_;
						recs[0].actor = auStack_90._20_4_;
						recs[0].impact = UStack_98;
						recs[0].id = (undefined4)uStack_a0;
						recs[0].cause = uStack_a0._4_1_;
						*(undefined3 *)&recs[0].field_0x5 = uStack_a0._5_3_;
						*(undefined8 *)&recs[0].vec.z = auStack_90._8_8_;
						recs[0].vec.x = (float)auStack_90._0_4_;
						recs[0].vec.y = (float)auStack_90._4_4_;
						Wardraft_Maps_MapBreakables.SendGlass(pWVar5,recs,method_02);
					}
				}
				return;
			}
		}
		return;
	}

	public void OnThrownCopyHit(Vector3 point, Vector3 direction, bool panesOnly)
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Maps_MapEvents_c *method_00;
		MethodInfo *method_01;
		Wardraft_Maps_GlassBreakRecord_o *rec;
		ulong uVar4;
		ulong extraout_x1;
		ulong extraout_x1_00;
		MethodInfo *method_02;
		Wardraft_Maps_MapBreakables_o *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		Wardraft_Maps_GlassBreakRecord_o WStack_160;
		Wardraft_Maps_GlassBreakRecord_o WStack_130;
		undefined8 uStack_100;
		UnityEngine_Vector2_o UStack_f8;
		undefined1 auStack_f0 [8];
		ulong uStack_e8;
		ulong uStack_e0;
		ulong uStack_d0;
		UnityEngine_Vector2_o UStack_c8;
		undefined1 auStack_c0 [16];
		ulong uStack_b0;
		System_ValueTuple_GlassBreakRecord__float__o SStack_a0;

		fVar7 = direction.z;
		fVar6 = direction.x;
		uVar4 = (ulong)panesOnly;
		if (this._Broken_k__BackingField == false) {
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar4 = extraout_x1_00;
			}
			if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar2) {
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
				rec = &WStack_160;
				SStack_a0.Item1.actor = 0;
				SStack_a0.Item2 = 0.0;
				SStack_a0.Item1.timeMs = 0;
				SStack_a0.Item1.impact.x = 0.0;
				SStack_a0.Item1.impact.y = 0.0;
				SStack_a0.Item1.id = 0;
				SStack_a0.Item1.cause = 0;
				SStack_a0.Item1._5_3_ = 0;
				SStack_a0.Item1.vec.z = 0.0;
				SStack_a0.Item1.seed = 0;
				SStack_a0.Item1.vec.x = 0.0;
				SStack_a0.Item1.vec.y = 0.0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(this,null);
				if (!bVar2) {
					if (this == null) {
		LAB_028207e0:
						ThrowNullReferenceException();
					}
					if ((this._Broken_k__BackingField == false) && (pWVar5._Ready_k__BackingField != false))
					{
						if (pWVar5.heldGlass ==  0x0) goto LAB_028207e0;
						method_02 = Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_TryGetValue__;
						bVar2 = System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.TryGetValue(pWVar5.heldGlass,this.id,&SStack_a0,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_TryGetValue__);
						if (bVar2) {
							if (pWVar5.heldGlass == null) goto LAB_028207e0;
							System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>.Remove(pWVar5.heldGlass,this.id,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GlassBreakRecord,_float>>_Remove__);
							WStack_130.seed = SStack_a0.Item1.seed;
							WStack_130.vec.z = SStack_a0.Item1.vec.z;
							WStack_130.actor = SStack_a0.Item1.actor;
							WStack_130.timeMs = SStack_a0.Item1.timeMs;
							rec = &WStack_130;
							WStack_130.impact = SStack_a0.Item1.impact;
							WStack_130.id = SStack_a0.Item1.id;
							WStack_130.cause = SStack_a0.Item1.cause;
							WStack_130._5_3_ = SStack_a0.Item1._5_3_;
							WStack_130.vec.x = SStack_a0.Item1.vec.x;
							WStack_130.vec.y = SStack_a0.Item1.vec.y;
						}
						else {
							uStack_e0 = 0;
							UStack_f8.x = 0.0;
							UStack_f8.y = 0.0;
							uStack_e8 = 0;
							auStack_f0._0_4_ = 0.0;
							auStack_f0._4_4_ = 0.0;
							uStack_100 = (ulong)CONCAT14(2,this.id);
							UStack_f8 = Wardraft_Maps_BreakableGlass.ToPane(this,point,method_01);
							fVar8 = fVar7 * fVar7 + fVar6 * fVar6 + direction.y * direction.y;
							if (fVar8 <= 1e-06) {
								__this_00 = UnityEngine_Component.get_transform(this);
								if (__this_00 == null) goto LAB_028207e0;
								UVar9 = UnityEngine_Transform.get_forward(__this_00);
								fVar6 = -UVar9.x;
								fVar7 = -UVar9.z;
							}
							else {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar8 = SQRT(fVar8);
								if (fVar8 <= 1e-05) {
									fVar6 = (UnityEngine_Vector3.zeroVector).x;
									fVar7 = (UnityEngine_Vector3.zeroVector).z;
								}
								else {
									fVar6 = fVar6 / fVar8;
									fVar7 = fVar7 / fVar8;
								}
							}
							auStack_f0._0_4_ = fVar6;
							uStack_e8._0_4_ = fVar7;
							iVar1 = this.id;
							if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uStack_e8 = CONCAT44(iVar1 * 0x9e37 + 0xce70,(float)uStack_e8) & 0xfffeffffffff | 0x100000000;
							method_00 = Wardraft_Maps_MapEvents_TypeInfo;
							if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							uVar3 = Wardraft_Maps_MapEvents.get_NowMs(method_00);
							uStack_e0 = (ulong)uVar3;
							UStack_c8 = UStack_f8;
							uStack_d0 = uStack_100;
							auStack_c0._8_8_ = uStack_e8;
							auStack_c0._0_8_ = auStack_f0;
							uStack_b0 = uStack_e0;
							if (pWVar5.predictedGlass == null) goto LAB_028207e0;
							System_Collections_Generic_HashSet<int>.Add(pWVar5.predictedGlass,this.id, Method_System_Collections_Generic_HashSet<int>_Add__);
							pWVar5._Predicted_k__BackingField = pWVar5._Predicted_k__BackingField + 1;
							WStack_160.impact = UStack_c8;
							WStack_160.id = (undefined4)uStack_d0;
							WStack_160.cause = uStack_d0._4_1_;
							WStack_160._5_3_ = uStack_d0._5_3_;
							WStack_160.vec.z = (float)auStack_c0._8_4_;
							WStack_160.seed = auStack_c0._12_4_;
							WStack_160.vec.x = (float)auStack_c0._0_4_;
							WStack_160.vec.y = (float)auStack_c0._4_4_;
							WStack_160.timeMs = (undefined4)uStack_b0;
							WStack_160.actor = uStack_b0._4_4_;
						}
						Wardraft_Maps_MapBreakables.Apply(pWVar5,rec,true,method_02);
					}
				}
				return;
			}
		}
		return;
	}

	internal void SetBroken(bool broken)
	{
		bool bVar1;
		MethodInfo *method_00;
		System_Action_MapOpening__o *pSVar2;
		UnityEngine_Object_o *pUVar3;
		Wardraft_Maps_MapOpening_o *pWVar4;

		pUVar3 = this._Collider_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			Wardraft_Maps_BreakableGlass.Awake(this,method_00);
		}
		this._Broken_k__BackingField = broken;
		pUVar3 = this._Collider_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this._Collider_k__BackingField == null) goto LAB_02820c64;
			UnityEngine_Collider.set_enabled(this._Collider_k__BackingField,(bool)(~broken & 1));
		}
		pUVar3 = this._Renderer_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this._Renderer_k__BackingField == null) goto LAB_02820c64;
			UnityEngine_Renderer.set_enabled(this._Renderer_k__BackingField,(bool)(~broken & 1));
		}
		pWVar4 = this.opening;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (!bVar1) {
			return;
		}
		pWVar4 = this.opening;
		if (pWVar4 != null) {
			if (pWVar4.isOpen != broken) {
				pSVar2 = pWVar4.OpenChanged;
				pWVar4.isOpen = broken;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pWVar4,pSVar2.method);
					return;
				}
			}
			return;
		}
		LAB_02820c64:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		(this.size).x = 1.2;
		(this.size).y = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private bool Wardraft.Effects.IShotReactive.OnBulletHit(in RaycastHit hit, Vector3 direction, bool authoritative)
	{
		Wardraft_Maps_BreakableGlass.OnBulletHit(this,hit,direction,authoritative,method);
		return true;
	}
}

