// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct ImpactManager.Look // TypeDefIndex: 723
{
	// Fields
	public int cell; // 0x0
	public Vector2 size; // 0x4
	public Color32 tint; // 0xC
}

// Namespace: Wardraft.Effects
public class ImpactManager : MonoBehaviour // TypeDefIndex: 724
{
	// Fields
	public const int CellMetal = 0;
	public const int CellWood = 1;
	public const int CellConcrete = 2;
	public const int CellSnow = 3;
	public const int CellSoft = 4;
	public const int CellGlass = 5;
	public const int CellNone = -1;
	private static readonly Color32 TintDirt; // 0x0
	private static readonly Color32 TintConcrete; // 0x4
	private static readonly Color32 TintWood; // 0x8
	private static readonly Color32 TintMetal; // 0xC
	[SerializeField]
	private SurfaceType defaultSurface; // 0x20
	[SerializeField]
	private BulletHoleRenderer bulletHoles; // 0x28
	[CompilerGenerated]
	private static ImpactManager <Instance>k__BackingField; // 0x10
	public static Vector3 LastPoint; // 0x18
	public static Vector3 LastNormal; // 0x24
	public static SurfaceType LastSurface; // 0x30
	public static bool LastMarked; // 0x34
	private static int layerMaskNoMarks; // 0x38

	// Properties
	public static ImpactManager Instance { get; set; }
	public BulletHoleRenderer Marks { get; }
	private static int NoMarkLayers { get; }

	// Methods

	private static ImpactManager.Look L(int cell, float min, float max, Color32 tint)
	{
		return;
	}

	public static ImpactManager.Look LookOf(SurfaceType s)
	{
		MethodInfo *extraout_x1;

		switch(s) {
		case 0:
		case 4:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
			break;
		default:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
			break;
		case 2:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
			break;
		case 3:
		case 5:
		case 10:
		case 0xc:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
			break;
		case 7:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
			break;
		case 8:
		case 0xb:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
			break;
		case 9:
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			}
		}
		return;
	}

	[CompilerGenerated]
	public static ImpactManager get_Instance()
	{
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return  Wardraft_Effects_ImpactManager.TintWood;
	}

	[CompilerGenerated]
	private static void set_Instance(ImpactManager value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Color32_o *pUVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
		}
		pUVar4 = &Wardraft_Effects_ImpactManager.TintWood;
		*pUVar4 = (UnityEngine_Color32_o)value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public BulletHoleRenderer get_Marks()
	{
		return this.bulletHoles;
	}

	private void Awake()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Color32_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Color32_o UVar4;

		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			method = extraout_x1_02;
		}
		UVar4 = Wardraft_Effects_ImpactManager.TintWood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(UVar4,null);
		if (bVar1) {
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar4 = Wardraft_Effects_ImpactManager.TintWood;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(UVar4,this);
			if (bVar1) {
				pUVar2 = UnityEngine_Component.get_gameObject(this);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1af70 == (code *)0x0) {
					pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam0000000005e1af70)(0,pUVar2);
				return;
			}
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar3 = &Wardraft_Effects_ImpactManager.TintWood;
		*pUVar3 = (UnityEngine_Color32_o)this;
		func_0x026009b8(pUVar3,this);
		pUVar2 = UnityEngine_Component.get_gameObject(this);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		if (pcRam0000000005e1afa0 == (code *)0x0) {
			pcRam0000000005e1afa0 = (code *)func_0x026009d0(&UNK_0117ce9b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
		}
		(*pcRam0000000005e1afa0)(pUVar2);
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Color32_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Color32_o x;

		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Effects_ImpactManager.TintWood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar4 = &Wardraft_Effects_ImpactManager.TintWood;
			pUVar4.rgba = 0;
			pUVar4.r = 0;
			pUVar4.g = 0;
			pUVar4.b = 0;
			pUVar4.a = 0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)pUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)pUVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Bootstrap()
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Color32_o x;

		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Effects_ImpactManager.TintWood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar3 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<ImpactManager>__);
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar2) {
				pUVar3 =  UnityEngine_Resources.Load<object>("WeaponFX/ImpactManager", Method_UnityEngine_Resources_Load<ImpactManager>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pIVar4 = UnityEngine_Object.Instantiate<object>(pUVar3,  Method_UnityEngine_Object_Instantiate<ImpactManager>__);
					pSVar1 = "ImpactManager";
					if (pIVar4 != null) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pcRam0000000005e1aff0 == (code *)0x0) {
							pcRam0000000005e1aff0 = (code *)func_0x026009d0(&UNK_0115fb81 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
						}
						(*pcRam0000000005e1aff0)(pIVar4,pSVar1);
						return;
					}
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	public static void Spawn(RaycastHit hit, Vector3 bulletDirection)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		UnityEngine_Color32_o UVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_RaycastHit_o UStack_a0;
		UnityEngine_Vector3_o aUStack_70 [2];
		uint uStack_58;
		float fStack_54;
		float fStack_50;
		undefined8 uStack_4c;

		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ImpactManager_TypeInfo,method);
			method = extraout_x1_02;
		}
		UVar2 = Wardraft_Effects_ImpactManager.TintWood;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(UVar2,null);
		if (bVar1) {
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_a0._36_8_ = *(undefined8 *)&(hit.m_UV).y;
			uVar3 = (hit.m_UV).x;
			UStack_a0._8_8_ = *(undefined8 *)&(hit.m_Point).z;
			UStack_a0.m_Point.x = (hit.m_Point).x;
			UStack_a0.m_Point.y = (hit.m_Point).y;
			uVar4 = hit.m_FaceID;
			uVar5 = hit.m_Distance;
			UStack_a0.m_Normal.y = (hit.m_Normal).y;
			UStack_a0.m_Normal.z = (hit.m_Normal).z;
			UVar2 = Wardraft_Effects_ImpactManager.TintWood;
			aUStack_70[0]._0_8_ = UStack_a0.m_Point._0_8_;
			aUStack_70._8_8_ = UStack_a0._8_8_;
			aUStack_70[1]._4_8_ = UStack_a0.m_Normal._4_8_;
			uStack_58 = uVar4;
			fStack_54 = (float)uVar5;
			fStack_50 = (float)uVar3;
			uStack_4c = UStack_a0._36_8_;
			UStack_a0.m_Distance = (float)uVar5;
			UStack_a0.m_UV.x = (float)uVar3;
			UStack_a0.m_FaceID = uVar4;
			Wardraft_Effects_ImpactManager.SpawnImpact(UVar2,&UStack_a0,bulletDirection,method_00);
		}
		return;
	}

	private static int get_NoMarkLayers()
	{
		uint uVar1;
		long lVar2;
		Wardraft_Effects_ImpactManager_StaticFields *pWVar3;
		ulong uVar4;
		ulong uVar5;

		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Effects_ImpactManager_TypeInfo.static_fields;
		if ((pWVar3.LastNormal).y == -NAN) {
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Effects_ImpactManager_TypeInfo.static_fields;
			}
			(pWVar3.LastNormal).y = 0.0;
			lVar2 = func_0x02600adc(string___TypeInfo,8);
			if (*(int *)(lVar2 + 0x18) != 0) {
				*(undefined8 *)(lVar2 + 0x20) = "Grabbable";
				func_0x026009b8((undefined8 *)(lVar2 + 0x20));
				if (1 < *(uint *)(lVar2 + 0x18)) {
					*(undefined8 *)(lVar2 + 0x28) = "FirstPersonOnly";
					func_0x026009b8((undefined8 *)(lVar2 + 0x28));
					if (2 < *(uint *)(lVar2 + 0x18)) {
						*(undefined8 *)(lVar2 + 0x30) = "FirstPersonHidden";
						func_0x026009b8((undefined8 *)(lVar2 + 0x30));
						if (3 < *(uint *)(lVar2 + 0x18)) {
							*(undefined8 *)(lVar2 + 0x38) = "Hitbox";
							func_0x026009b8((undefined8 *)(lVar2 + 0x38));
							if (4 < *(uint *)(lVar2 + 0x18)) {
								*(undefined8 *)(lVar2 + 0x40) = "BoundaryBarrier";
								func_0x026009b8((undefined8 *)(lVar2 + 0x40));
								if (5 < *(uint *)(lVar2 + 0x18)) {
									*(undefined8 *)(lVar2 + 0x48) = "Ragdoll";
									func_0x026009b8((undefined8 *)(lVar2 + 0x48));
									if (6 < *(uint *)(lVar2 + 0x18)) {
										*(undefined8 *)(lVar2 + 0x50) = "Left Hand";
										func_0x026009b8((undefined8 *)(lVar2 + 0x50));
										if (7 < *(uint *)(lVar2 + 0x18)) {
											*(undefined8 *)(lVar2 + 0x58) = "Right Hand";
											func_0x026009b8((undefined8 *)(lVar2 + 0x58));
											if (0 < (int)*(ulong *)(lVar2 + 0x18)) {
												uVar5 = 0;
												uVar4 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
												do {
													if (uVar4 <= uVar5) goto LAB_028916b8;
													uVar1 = UnityEngine_LayerMask.NameToLayer(*(System_String_o **)(lVar2 + 0x20 + uVar5 * 8));
													if (-1 < (int)uVar1) {
														if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														(Wardraft_Effects_ImpactManager.LastNormal).y = (float)((uint)(Wardraft_Effects_ImpactManager_TypeInfo.static_fields .LastNormal).y | 1 << (ulong)(uVar1 & 0x1f));
													}
													uVar4 = (ulong)*(uint *)(lVar2 + 0x18);
													uVar5 = uVar5 + 1;
												} while ((long)uVar5 < (long)(int)*(uint *)(lVar2 + 0x18));
											}
											goto LAB_02891688;
										}
									}
								}
							}
						}
					}
				}
			}
		LAB_028916b8:
			ThrowIndexOutOfRangeException();
		}
		LAB_02891688:
		if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return (int)(Wardraft_Effects_ImpactManager.LastNormal).y;
	}

	public static bool CanMark(Collider c)
	{
		bool bVar1;
		uint uVar2;
		uint uVar3;
		Wardraft_Effects_ImpactManager_c *method_00;
		UnityEngine_GameObject_o *this;
		UnityEngine_Object_o *pUVar4;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar1) {
			if (c == null) {
		LAB_02891828:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Collider.get_isTrigger(c);
			if (!bVar1) {
				method_00 = Wardraft_Effects_ImpactManager_TypeInfo;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				uVar2 = Wardraft_Effects_ImpactManager.get_NoMarkLayers(method_00);
				this = UnityEngine_Component.get_gameObject(c);
				if (this == null) goto LAB_02891828;
				uVar3 = UnityEngine_GameObject.get_layer(this);
				if ((uVar2 >> (ulong)(uVar3 & 0x1f) & 1) == 0) {
					pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(c,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (!bVar1) {
						pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(c,  Method_UnityEngine_Component_GetComponentInParent<PlayerCombatState>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						return (bool)(~bVar1 & 1);
					}
				}
			}
		}
		return false;
	}

	private void SpawnImpact(RaycastHit hit, Vector3 bulletDirection)
	{
		uint uVar1;
		Wardraft_Effects_ImpactManager_c *pWVar2;
		bool bVar3;
		float fVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		undefined8 extraout_x0;
		UnityEngine_Transform_o *anchor;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		ulong extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		MethodInfo *in_x4;
		float fVar6;
		Wardraft_Effects_ImpactManager_Look_o *__return_storage_ptr__;
		Wardraft_Effects_ImpactManager_Look_o *extraout_x8;
		Wardraft_Effects_ImpactManager_StaticFields *pWVar7;
		Wardraft_Effects_BulletHoleRenderer_o *pWVar8;
		undefined1 uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar14;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Object_o *pUStack_48;
		float fVar13;
		float fVar15;

		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		pUStack_48 = 0x0;
		x = UnityEngine_RaycastHit.get_collider(hit);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			UVar17 = UnityEngine_RaycastHit.get_point(hit);
			fVar15 = UVar17.z;
			fVar13 = UVar17.y;
			fVar10 = UVar17.x;
			UVar17 = UnityEngine_RaycastHit.get_normal(hit);
			fVar16 = UVar17.z;
			fVar14 = UVar17.y;
			fVar11 = UVar17.x;
			UVar17 = UnityEngine_RaycastHit.get_point(hit);
			if ((Wardraft_Effects_ImpactVisibleSurface_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Effects_ImpactVisibleSurface.ResolveNearest(x,UVar17,bulletDirection,&UStack_a0,&UStack_b0, (UnityEngine_Collider_o **)&pUStack_48,in_x4);
			if (bVar3) {
				x = pUStack_48;
				fVar10 = UStack_a0.x;
				fVar11 = UStack_b0.x;
				fVar13 = UStack_a0.y;
				fVar15 = UStack_a0.z;
				fVar14 = UStack_b0.y;
				fVar16 = UStack_b0.z;
			}
			if (x == null) {
		LAB_028913dc:
				ThrowNullReferenceException();
			}
			x_00 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				if (x_00 == null) goto LAB_028913dc;
				fVar4 = (float)(*x_00.klass[1]._1.image)(fVar10,fVar13,fVar15,x_00,x_00.klass[1]._1.gc_desc);
			}
			else {
				fVar4 = (float)this.defaultSurface;
			}
			if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar17.y = fVar13;
			UVar17.x = fVar10;
			UVar17.z = fVar15;
			Wardraft_Audio_SurfaceAudio.PlayImpact((int)fVar4,UVar17);
			uVar1 = (Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished;
			__return_storage_ptr__ = (ulong)uVar1;
			pMVar5 = extraout_x1;
			if (uVar1 == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_00;
				__return_storage_ptr__ = extraout_x8;
			}
			Wardraft_Effects_ImpactManager.LookOf(__return_storage_ptr__,(int)fVar4,pMVar5);
			pWVar8 = this.bulletHoles;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar8,null);
			uVar9 = 0;
			fVar12 = fVar4;
			if (!bVar3) {
				fVar12 = 0.0;
			}
			if ((-1 < (int)extraout_x0) && (bVar3)) {
				pMVar5 = extraout_x1_02;
				if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar5 = extraout_x1_03;
				}
				bVar3 = Wardraft_Effects_ImpactManager.CanMark(x,pMVar5);
				fVar4 = fVar12;
				if (bVar3) {
					fVar12 = fVar15 * 3.3 + fVar13 * 7.7 + fVar10 * 13.1;
					pWVar8 = this.bulletHoles;
					fVar12 = fVar12 - (float)(int)fVar12;
					if (fVar12 < 0.0) {
						fVar12 = 0.0;
					}
					anchor = UnityEngine_Component.get_transform(x);
					if (pWVar8 == null) goto LAB_028913dc;
					fVar6 = (float)((ulong)extraout_x0 >> 0x20);
					if (fVar12 <= 0.0) {
						fVar12 = 0.0;
					}
					point.y = fVar13;
					point.x = fVar10;
					point.z = fVar15;
					normal.y = fVar14;
					normal.x = fVar11;
					normal.z = fVar16;
					Wardraft_Effects_BulletHoleRenderer.Add(pWVar8,point,normal,fVar12 * ((float)extraout_x1_01 - fVar6) + fVar6, (int)extraout_x0,anchor,(UnityEngine_Color32_o)(extraout_x1_01 >> 0x20),in_x4);
					uVar9 = 1;
				}
				else {
					uVar9 = 0;
				}
			}
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Effects_ImpactManager_TypeInfo;
			pWVar7 = Wardraft_Effects_ImpactManager_TypeInfo.static_fields;
			(pWVar7.TintMetal).rgba = (int)fVar10;
			*(float *)&(pWVar7.TintMetal).r = fVar13;
			*(float *)&pWVar7._Instance_k__BackingField = fVar15;
			pWVar7 = pWVar2.static_fields;
			*(float *)((long)&pWVar7._Instance_k__BackingField + 4) = fVar11;
			(pWVar7.LastPoint).x = fVar14;
			(pWVar7.LastPoint).y = fVar16;
			pWVar7 = pWVar2.static_fields;
			(pWVar7.LastPoint).z = fVar4;
			*(undefined1 *)&(pWVar7.LastNormal).x = uVar9;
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
		Wardraft_Effects_ImpactManager_c *pWVar1;
		Wardraft_Effects_ImpactManager_StaticFields *pWVar2;

		(Wardraft_Effects_ImpactManager.TintDirt).rgba = -0x1987786a;
		pWVar2 = Wardraft_Effects_ImpactManager_TypeInfo.static_fields;
		(pWVar2.TintDirt).r = 0xff;
		pWVar1 = Wardraft_Effects_ImpactManager_TypeInfo;
		(pWVar2.TintDirt).g = 0xff;
		(pWVar2.TintDirt).b = 0xff;
		(pWVar2.TintDirt).a = 0xff;
		(Wardraft_Effects_ImpactManager.TintConcrete).rgba = -0x735638;
		pWVar2 = pWVar1.static_fields;
		(pWVar2.TintConcrete).r = 0xdc;
		(pWVar2.TintConcrete).g = 0xdc;
		(pWVar2.TintConcrete).b = 0xe1;
		(pWVar2.TintConcrete).a = 0xff;
		(pWVar1.static_fields.LastNormal).y = -NAN;
		return;
	}
}

