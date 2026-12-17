// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public static class ItemPlacement // TypeDefIndex: 683
{
	// Fields
	public const float Skin = 0.004;
	private static readonly Collider[] overlap; // 0x0
	private static readonly RaycastHit[] hits; // 0x8
	private static readonly List<Collider> own; // 0x10
	private static readonly List<MeshFilter> meshes; // 0x18
	public static int PathFixes; // 0x20
	public static int Depenetrations; // 0x24
	public static int Fallbacks; // 0x28
	private static readonly List<Vector3> meshCorners; // 0x30
	private static readonly List<Collider> grounds; // 0x38
	private static readonly List<Terrain> activeTerrains; // 0x40
	public const float SpawnMaxDrop = 200;
	public const float SettleMinLift = 0.002;
	public static float LastSettle; // 0x48
	public static int Settles; // 0x4C
	private static readonly RaycastHit[] sweepHits; // 0x50
	private static readonly List<Collider> solid; // 0x58

	// Properties
	public static int WorldMask { get; }

	// Methods

	public static int get_WorldMask()
	{
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar1;

		pWVar1 = Wardraft_Weapons_MuzzleCheckSettings.Get();
		if (pWVar1 != null) {
			return (pWVar1.worldLayers).m_Mask;
		}
		ThrowNullReferenceException();
	}

	public static bool ResolveRelease(Grabbable item, Transform hand)
	{
		bool bVar1;
		uint mask;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		Wardraft_Weapons_MuzzleCheckSettings_o *settings;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *pMVar3;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Quaternion_o headRotation;
		UnityEngine_Bounds_o UStack_98;

		UStack_98.m_Center.x = 0.0;
		UStack_98.m_Center.y = 0.0;
		UStack_98.m_Center.z = 0.0;
		UStack_98.m_Extents.x = 0.0;
		UStack_98.m_Extents.y = 0.0;
		UStack_98.m_Extents.z = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return false;
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Interaction_ItemPlacement.GetOwnBounds(item,&UStack_98,pMVar3);
		if (!bVar1) {
			return false;
		}
		if ((item == null) || (pUVar2 = UnityEngine_Component.get_transform(item), pUVar2 == null)) goto LAB_0286799c;
		UVar7 = UnityEngine_Transform.get_position(pUVar2);
		method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		mask = Wardraft_Interaction_ItemPlacement.get_WorldMask(method_00);
		pMVar3 = (ulong)mask;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar1) {
			pUVar2 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_01 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (hand == null) goto LAB_0286799c;
				UVar8 = UnityEngine_Transform.get_position(hand);
				if (pUVar2 == null) goto LAB_0286799c;
				UVar9 = UnityEngine_Transform.get_position(pUVar2);
				fVar4 = UVar8.x - UVar9.x;
				fVar5 = UVar8.y - UVar9.y;
				fVar6 = UVar8.z - UVar9.z;
				if (fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < 9.0) {
					UVar8 = UnityEngine_Transform.get_position(hand);
					UVar9 = UnityEngine_Transform.get_position(pUVar2);
					UVar10 = UnityEngine_Transform.get_right(pUVar2);
					headPosition = UnityEngine_Transform.get_position(pUVar2);
					headRotation = UnityEngine_Transform.get_rotation(pUVar2);
					settings = Wardraft_Weapons_MuzzleCheckSettings.Get();
					if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo);
					}
					UVar8 = Wardraft_Weapons_MuzzleCheck.ShoulderPosition(headPosition,headRotation, 0.0 <= (UVar8.z - UVar9.z) * UVar10.z + (UVar8.x - UVar9.x) * UVar10.x + (UVar8.y - UVar9.y) * UVar10.y, settings);
					UVar9 = UnityEngine_Transform.get_position(pUVar2);
					UVar10 = UnityEngine_Transform.get_position(hand);
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Interaction_ItemPlacement.PathFix(item,&UStack_98,mask,UVar9,UVar8,UVar10,in_x3);
					method_01 = pMVar3;
				}
			}
		}
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_ItemPlacement.Depenetrate(item,mask,method_01);
		pUVar2 = UnityEngine_Component.get_transform(item);
		if (pUVar2 != null) {
			UVar8 = UnityEngine_Transform.get_position(pUVar2);
			fVar4 = UVar8.x - UVar7.x;
			fVar5 = UVar8.y - UVar7.y;
			fVar6 = UVar8.z - UVar7.z;
			return 1e-08 < fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5;
		}
		LAB_0286799c:
		ThrowNullReferenceException();
	}

	private static void PathFix(Grabbable item, ref Bounds b, int mask, Vector3 head, Vector3 shoulder, Vector3 hand)
	{
		bool bVar1;
		UnityEngine_RaycastHit_o *hit;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar6;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o delta;
		UnityEngine_Vector3_o to;
		UnityEngine_Vector3_o to_00;
		UnityEngine_RaycastHit_o UStack_e0;
		UnityEngine_RaycastHit_o UStack_b0;
		float fVar5;
		float fVar7;
		float fVar8;

		iVar2 = 0;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		fVar3 = (b.m_Center).x;
		fVar6 = (b.m_Center).y;
		fVar4 = (b.m_Center).z;
		while( true ) {
			fVar12 = head.z;
			fVar14 = shoulder.z;
			fVar10 = head.x;
			fVar9 = shoulder.x;
			fVar11 = head.y;
			fVar13 = shoulder.y;
			if ((iVar2 != 0) && (fVar12 = hand.z, fVar14 = fVar4, fVar10 = hand.x, fVar9 = fVar3, fVar11 = hand.y, fVar13 = fVar6, iVar2 == 1)) {
				fVar12 = shoulder.z;
				fVar14 = hand.z;
				fVar10 = shoulder.x;
				fVar9 = hand.x;
				fVar11 = shoulder.y;
				fVar13 = hand.y;
			}
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar18.y = fVar11;
			UVar18.x = fVar10;
			UVar18.z = fVar12;
			to.y = fVar13;
			to.x = fVar9;
			to.z = fVar14;
			bVar1 = Wardraft_Interaction_ItemPlacement.Linecast(UVar18,to,mask,item,&UStack_b0,method);
			if (bVar1) break;
			iVar2 = iVar2 + 1;
			if (iVar2 == 3) {
				return;
			}
		}
		UVar18 = UnityEngine_RaycastHit.get_normal(&UStack_b0);
		fVar8 = UVar18.z;
		fVar7 = UVar18.y;
		fVar5 = UVar18.x;
		fVar9 = (fVar14 - fVar12) * fVar8 + (fVar9 - fVar10) * fVar5 + (fVar13 - fVar11) * fVar7;
		fVar13 = (b.m_Extents).x;
		fVar17 = (b.m_Extents).y;
		fVar16 = (b.m_Extents).z;
		fVar14 = -fVar7;
		if (fVar9 <= 0.0) {
			fVar14 = fVar7;
		}
		fVar15 = -fVar5;
		fVar7 = -fVar8;
		if (fVar9 <= 0.0) {
			fVar15 = fVar5;
			fVar7 = fVar8;
		}
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar18 = UnityEngine_RaycastHit.get_point(&UStack_b0);
		hit = &UStack_e0;
		fVar9 = ABS(fVar16 * fVar7) + ABS(fVar13 * fVar15) + ABS(fVar17 * fVar14) + 0.004;
		fVar13 = fVar15 * fVar9 + UVar18.x;
		fVar14 = fVar14 * fVar9 + UVar18.y;
		fVar9 = fVar7 * fVar9 + UVar18.z;
		from.y = fVar11;
		from.x = fVar10;
		from.z = fVar12;
		to_00.y = fVar14;
		to_00.x = fVar13;
		to_00.z = fVar9;
		bVar1 = Wardraft_Interaction_ItemPlacement.Linecast(from,to_00,mask,item,hit,method);
		if (bVar1) {
			UVar18 = UnityEngine_RaycastHit.get_point(&UStack_b0);
			fVar13 = fVar10 + (UVar18.x - fVar10) * 0.5;
			fVar14 = fVar11 + (UVar18.y - fVar11) * 0.5;
			fVar9 = fVar12 + (UVar18.z - fVar12) * 0.5;
		}
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		delta.y = fVar14 - fVar6;
		delta.x = fVar13 - fVar3;
		delta.z = fVar9 - fVar4;
		Wardraft_Interaction_ItemPlacement.Move(item,delta,b,hit);
		Wardraft_Interaction_ItemPlacement.PathFixes = Wardraft_Interaction_ItemPlacement.PathFixes + 1;
		return;
	}

	private static float Support(Vector3 extents, Vector3 n)
	{
		return ABS(extents.z * n.z) + ABS(extents.x * n.x) + ABS(extents.y * n.y);
	}

	private static void Move(Grabbable item, Vector3 delta, ref Bounds b)
	{
		UnityEngine_Transform_o *this;
		undefined4 uVar1;
		undefined4 uVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o value;

		if ((item != null) && (this = UnityEngine_Component.get_transform(item), this != null)) {
			UVar3 = UnityEngine_Transform.get_position(this);
			value.z = delta.z + UVar3.z;
			value.x = delta.x + UVar3.x;
			value.y = delta.y + UVar3.y;
			UnityEngine_Transform.set_position(this,value);
			uVar1 = (b.m_Center).x;
			uVar2 = (b.m_Center).y;
			(b.m_Center).x = delta.x + (float)uVar1;
			(b.m_Center).y = delta.y + (float)uVar2;
			(b.m_Center).z = delta.z + (b.m_Center).z;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1c340 == (code *)0x0) {
				pcRam0000000005e1c340 = (code *)func_0x026009d0(&UNK_0118db1e /* constant table: int[] {1953066581, 1735279993, 778399337, 1937336400} */);
			}
			(*pcRam0000000005e1c340)();
			return;
		}
		ThrowNullReferenceException();
	}

	public static bool Depenetrate(Grabbable item, int mask)
	{
		float fVar1;
		float fVar2;
		Il2CppObject *this;
		undefined8 uVar3;
		undefined8 uVar4;
		bool bVar5;
		bool bVar6;
		uint uVar7;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		UnityEngine_Collider_o **ppUVar8;
		System_Collections_Generic_List_Collider__o *__this_00;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *method_01;
		UnityEngine_Vector3_o *direction;
		UnityEngine_Vector3_StaticFields *pUVar10;
		UnityEngine_Collider_array *pUVar11;
		UnityEngine_Object_o *x;
		int iVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o delta;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o rotationB;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		float fStack_120;
		float fStack_11c;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		float fStack_e4;
		UnityEngine_Vector3_o UStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		UnityEngine_Bounds_o UStack_b8;

		UStack_b8.m_Center.x = 0.0;
		UStack_b8.m_Center.y = 0.0;
		UStack_b8.m_Center.z = 0.0;
		UStack_b8.m_Extents.x = 0.0;
		UStack_b8.m_Extents.y = 0.0;
		UStack_b8.m_Extents.z = 0.0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		fStack_e4 = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar5 = UnityEngine_Object.op_Equality(item,null);
		if (!bVar5) {
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Interaction_ItemPlacement.GetOwnBounds(item,&UStack_b8,method_01);
			if (bVar5) {
				bVar5 = false;
				iVar12 = 0;
				do {
					pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
					fStack_130 = (pUVar10.zeroVector).x;
					fVar16 = (pUVar10.zeroVector).y;
					fStack_120 = (pUVar10.zeroVector).z;
					method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fStack_12c = Wardraft_Interaction_ItemPlacement.GroundLift(method_00);
					fVar15 = UStack_b8.m_Extents.z;
					fVar1 = UStack_b8.m_Extents.y;
					fVar2 = UStack_b8.m_Extents.x;
					fVar14 = UStack_b8.m_Center.z;
					uVar3 = UStack_b8.m_Center._0_8_;
					if (fStack_12c <= 0.0) {
						fStack_12c = fVar16;
					}
					pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar17 = (pUVar10.oneVector).x;
					uVar18 = (pUVar10.oneVector).y;
					fVar16 = (pUVar10.oneVector).z;
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar11 = Wardraft_Interaction_ItemPlacement.overlap;
					UVar21 = UnityEngine_Quaternion.identityQuaternion;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar4 = UStack_b8.m_Center._0_8_;
					UVar20.x = fVar2 + (float)uVar17 * 0.01;
					UVar20.z = fVar15 + fVar16 * 0.01;
					direction = 0x1;
					UVar19.z = fVar14;
					UStack_b8.m_Center.x = (float)uVar3;
					UStack_b8.m_Center.y = SUB84(uVar3,4);
					UVar19.x = UStack_b8.m_Center.x;
					UVar19.y = UStack_b8.m_Center.y;
					UVar20.y = fVar1 + (float)uVar18 * 0.01;
					UStack_b8.m_Center._0_8_ = uVar4;
					uVar7 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar19,UVar20,pUVar11,UVar21,mask,1);
					if (0 < (int)uVar7) {
						uVar13 = 0;
						fStack_124 = fStack_12c;
						fStack_11c = fStack_130;
						do {
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar11 = Wardraft_Interaction_ItemPlacement.overlap;
							if (pUVar11 == null) goto LAB_0286f524;
							ppUVar8 = pUVar11.m_Items + uVar13;
							x = *ppUVar8;
							*ppUVar8 = 0x0;
							func_0x026009b8(ppUVar8,0);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							direction = 0x0;
							bVar6 = UnityEngine_Object.op_Equality(x,null);
							fStack_130 = fStack_11c;
							fStack_12c = fStack_124;
							fStack_128 = fStack_120;
							if (!bVar6) {
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = Wardraft_Interaction_ItemPlacement.IsOwn(item,x,direction);
								if (!bVar6) {
									if (x != null) {
										if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) goto LAB_0286f364;
									}
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_00 = Wardraft_Interaction_ItemPlacement.own;
									if (__this_00 == null) {
		LAB_0286f524:
										ThrowNullReferenceException();
									}
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_100,__this_00,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
									SStack_d0._index = SStack_100._index;
									SStack_d0._version = SStack_100._version;
									SStack_d0._list = SStack_100._list;
									SStack_d0._current = SStack_100._current;
									fVar16 = fStack_128;
									while (fStack_128 = fVar16, bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), this = SStack_d0._current, bVar6) {
										pUVar9 = UnityEngine_Component.get_transform(SStack_d0._current);
										UVar19 = UnityEngine_Transform.get_position(pUVar9);
										pUVar9 = UnityEngine_Component.get_transform(this);
										UVar21 = UnityEngine_Transform.get_rotation(pUVar9);
										pUVar9 = UnityEngine_Component.get_transform(x);
										UVar20 = UnityEngine_Transform.get_position(pUVar9);
										pUVar9 = UnityEngine_Component.get_transform(x);
										rotationB = UnityEngine_Transform.get_rotation(pUVar9);
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										direction = &UStack_e0;
										bVar6 = UnityEngine_Physics.ComputePenetration(this,UVar19,UVar21, x,UVar20,rotationB,direction, &fStack_e4);
										fVar2 = UStack_e0.z;
										fVar14 = fStack_e4;
										fVar16 = fStack_128;
										if (bVar6) {
											fVar16 = UStack_e0.x;
											fVar1 = UStack_e0.y;
											if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar14 = fVar14 + 0.004;
											fVar15 = fVar16 * fVar14;
											if (ABS(fVar16 * fVar14) <= ABS(fStack_130)) {
												fVar15 = fStack_130;
											}
											fVar16 = fVar1 * fVar14;
											if (ABS(fVar1 * fVar14) <= ABS(fStack_12c)) {
												fVar16 = fStack_12c;
											}
											fStack_130 = fVar15;
											fStack_12c = fVar16;
											fVar16 = fVar2 * fVar14;
											if (ABS(fVar2 * fVar14) <= ABS(fStack_128)) {
												fVar16 = fStack_128;
											}
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
								}
							}
		LAB_0286f364:
							uVar13 = uVar13 + 1;
							fStack_124 = fStack_12c;
							fStack_120 = fStack_128;
							fStack_11c = fStack_130;
						} while (uVar13 != uVar7);
					}
					if (fStack_120 * fStack_120 + fStack_12c * fStack_12c + fStack_130 * fStack_130 < 1e-08) {
						if (!bVar5) {
							return false;
						}
						goto LAB_0286f4c4;
					}
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					delta.y = fStack_12c;
					delta.x = fStack_130;
					delta.z = fStack_120;
					Wardraft_Interaction_ItemPlacement.Move(item,delta,&UStack_b8,direction);
					iVar12 = iVar12 + 1;
					bVar5 = true;
					if (iVar12 == 6) {
		LAB_0286f4c4:
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Interaction_ItemPlacement.Depenetrations = Wardraft_Interaction_ItemPlacement.Depenetrations + 1;
						return true;
					}
				} while( true );
			}
		}
		return false;
	}

	private static float BiggerAbs(float a, float b)
	{
		if (ABS(b) <= ABS(a)) {
			b = a;
		}
		return b;
	}

	private static float GroundLift()
	{
		byte bVar1;
		byte bVar2;
		Il2CppObject *this;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_Collider__o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *pUVar5;
		System_Collections_Generic_List_Vector3__o *__this_01;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		UnityEngine_MeshCollider_c *pUVar8;
		uint uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		float fStack_104;
		undefined8 uStack_100;
		float afStack_f8 [2];
		undefined1 auStack_f0 [16];
		float fStack_e0;
		float fStack_dc;
		undefined8 uStack_d8;
		float fStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		fStack_c4 = 0.0;
		auStack_f0._8_4_ = 0;
		auStack_f0._12_4_ = 0;
		auStack_f0._0_8_ = 0x0;
		uStack_d8 = 0;
		fStack_e0 = 0.0;
		fStack_dc = 0.0;
		afStack_f8[0] = 0.0;
		afStack_f8[1] = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Interaction_ItemPlacement.own;
		System_Collections_Generic_List<object>.GetEnumerator(&fStack_118, __this_00, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
		SStack_c0._current = CONCAT44(fStack_104,fStack_108);
		fStack_11c = 0.0;
		do {
			while( true ) {
				while( true ) {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
					this = SStack_c0._current;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
						if (fStack_11c <= 0.0005) {
							fStack_11c = 0.0;
						}
						return fStack_11c;
					}
					pUVar8 = (SStack_c0._current).klass;
					bVar1 = (pUVar8._2).naturalAligment;
					bVar2 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
					if ((bVar1 < bVar2) || ((pUVar8._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_BoxCollider_TypeInfo)) break;
					UVar13 = UnityEngine_BoxCollider.get_size(SStack_c0._current);
					uVar9 = 0;
					do {
						pUVar6 = UnityEngine_Component.get_transform(this);
						UVar14 = UnityEngine_BoxCollider.get_center(this);
						fVar10 = -(UVar13.y * 0.5);
						if ((uVar9 & 2) != 0) {
							fVar10 = UVar13.y * 0.5;
						}
						fVar12 = -(UVar13.x * 0.5);
						if ((uVar9 & 1) != 0) {
							fVar12 = UVar13.x * 0.5;
						}
						fVar11 = -(UVar13.z * 0.5);
						if ((uVar9 & 4) != 0) {
							fVar11 = UVar13.z * 0.5;
						}
						UVar14 = UnityEngine_Transform.TransformPoint(pUVar6,fVar12 + UVar14.x,fVar10 + UVar14.y,fVar11 + UVar14.z);
						pMVar7 = extraout_x1_01;
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar7 = extraout_x1_02;
						}
						bVar3 = Wardraft_Interaction_ItemPlacement.GroundHeight(UVar14,&fStack_c4,pMVar7);
						if ((bVar3) && (fVar10 = (fStack_c4 + 0.004) - UVar14.y, fStack_11c <= fVar10)) {
							fStack_11c = fVar10;
						}
						uVar9 = uVar9 + 1;
					} while (uVar9 != 8);
				}
				bVar2 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
				if ((bVar2 <= bVar1) && (((pUVar8._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_MeshCollider_TypeInfo && (bVar3 = UnityEngine_MeshCollider.get_convex(SStack_c0._current), bVar3)))) break;
		LAB_0286fc40:
				UnityEngine_Collider.get_bounds(&fStack_118,this);
				fVar12 = fStack_108;
				fVar10 = fStack_114;
				UVar13.y = fStack_114;
				UVar13.x = fStack_118;
				UVar13.z = fStack_110;
				pMVar7 = extraout_x1_03;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_04;
				}
				bVar3 = Wardraft_Interaction_ItemPlacement.GroundHeight(UVar13,afStack_f8,pMVar7);
				if (bVar3) {
					fVar10 = (afStack_f8[0] + 0.004) - (fVar10 - fVar12);
					if (fStack_11c <= fVar10) {
						fStack_11c = fVar10;
					}
				}
			}
			x =  UnityEngine_MeshCollider.get_sharedMesh(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar3) goto LAB_0286fc40;
			pUVar5 = UnityEngine_MeshCollider.get_sharedMesh(this);
			iVar4 = UnityEngine_Mesh.get_vertexCount(pUVar5);
			if (0x40 < iVar4) goto LAB_0286fc40;
			pUVar5 = UnityEngine_MeshCollider.get_sharedMesh(this);
			bVar3 = UnityEngine_Mesh.get_isReadable(pUVar5);
			if (!bVar3) goto LAB_0286fc40;
			pUVar5 = UnityEngine_MeshCollider.get_sharedMesh(this);
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Mesh.GetVertices(pUVar5,Wardraft_Interaction_ItemPlacement.meshCorners);
			__this_01 = Wardraft_Interaction_ItemPlacement.meshCorners;
			System_Collections_Generic_List<Vector3>.GetEnumerator(&fStack_118,__this_01, Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
			auStack_f0._12_4_ = fStack_10c;
			auStack_f0._8_4_ = fStack_110;
			auStack_f0._0_8_ = CONCAT44(fStack_114,fStack_118);
			fStack_e0 = fStack_108;
			fStack_dc = fStack_104;
			uStack_d8 = uStack_100;
			while (bVar3 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), fVar12 = fStack_dc, fVar10 = fStack_e0, bVar3) {
				fVar11 = (float)uStack_d8;
				pUVar6 = UnityEngine_Component.get_transform(this);
				UVar13 = UnityEngine_Transform.TransformPoint(pUVar6,fVar10,fVar12,fVar11);
				pMVar7 = extraout_x1;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_00;
				}
				bVar3 = Wardraft_Interaction_ItemPlacement.GroundHeight(UVar13,afStack_f8 + 1,pMVar7);
				if (bVar3) {
					fVar10 = (afStack_f8[1] + 0.004) - UVar13.y;
					if (fStack_11c <= fVar10) {
						fStack_11c = fVar10;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
		} while( true );
	}

	private static void FindGrounds()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *x;
		bool bVar3;
		System_Collections_Generic_List_object__o *pSVar4;
		UnityEngine_Object_o *pUVar5;
		System_Object_array *pSVar6;
		UnityEngine_GameObject_o *this;
		System_Collections_Generic_List_Collider__o *pSVar7;
		UnityEngine_Collider_array *pUVar8;
		int iVar9;
		UnityEngine_Collider_o *__this_00;
		uint uVar10;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_Interaction_ItemPlacement.grounds;
		if (pSVar7 != null) {
			iVar9 = pSVar7._size;
			pSVar7._size = 0;
			pSVar7._version = pSVar7._version + 1;
			if (0 < iVar9) {
				System_Array.Clear(pSVar7._items,0,iVar9);
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Application.get_isPlaying();
			if (bVar3) {
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Terrain.GetActiveTerrains(Wardraft_Interaction_ItemPlacement.activeTerrains);
				pSVar4 =  Wardraft_Interaction_ItemPlacement.activeTerrains;
				if (pSVar4 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,pSVar4,  Method_System_Collections_Generic_List<Terrain>_GetEnumerator__);
					SStack_70._index = SStack_88._index;
					SStack_70._version = SStack_88._version;
					SStack_70._list = SStack_88._list;
					SStack_70._current = SStack_88._current;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<Terrain>_MoveNext__), x = SStack_70._current, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar3) {
							pUVar5 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<TerrainCollider>__);
						}
						else {
							pUVar5 = 0x0;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar3) {
							bVar3 = UnityEngine_Collider.get_enabled(pUVar5);
							if (bVar3) {
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
								pSVar7 = Wardraft_Interaction_ItemPlacement.grounds;
								pUVar8 = pSVar7._items;
								pSVar7._version = pSVar7._version + 1;
								uVar1 = pSVar7._size;
								if (uVar1 < (uint)pUVar8.Length) {
									pSVar7._size = uVar1 + 1;
									pUVar8[(int)uVar1] = pUVar5;
									func_0x026009b8(pUVar8.m_Items + (int)uVar1,pUVar5);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar7, pUVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<Terrain>_Dispose__);
					if ((Wardraft_Environment_LowPolyTerrain_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 =  Wardraft_Environment_LowPolyTerrain.All;
					if (pSVar4 != null) {
						if (0 < pSVar4._size) {
							iVar9 = 0;
							do {
								pUVar5 =  System_Collections_Generic_List<object>.get_Item(pSVar4,iVar9,  Method_System_Collections_Generic_List<LowPolyTerrain>_get_Item__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
								if (!bVar3) {
									if ((pUVar5 == null) || (this = UnityEngine_Component.get_gameObject(pUVar5), this == null)) goto LAB_02870b18;
									bVar3 = UnityEngine_GameObject.get_activeInHierarchy(this);
									if (bVar3) {
										pUVar5 =  UnityEngine_Component.GetComponent<object>(pUVar5,  Method_UnityEngine_Component_GetComponent<Collider>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
										if (bVar3) {
											if (pUVar5 == null) goto LAB_02870b18;
											bVar3 = UnityEngine_Collider.get_enabled(pUVar5);
											if (bVar3) {
												if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
												pSVar7 = Wardraft_Interaction_ItemPlacement.grounds;
												if (pSVar7 == null) goto LAB_02870b18;
												pUVar8 = pSVar7._items;
												pSVar7._version = pSVar7._version + 1;
												if (pUVar8 == null) goto LAB_02870b18;
												uVar1 = pSVar7._size;
												if (uVar1 < (uint)pUVar8.Length) {
													pSVar7._size = uVar1 + 1;
													pUVar8[(int)uVar1] = pUVar5;
													func_0x026009b8(pUVar8.m_Items + (int)uVar1,pUVar5);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar7, pUVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
											}
										}
									}
								}
								iVar9 = iVar9 + 1;
							} while (iVar9 < pSVar4._size);
						}
						return;
					}
				}
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<TerrainCollider>__);
				if (pSVar6 != null) {
					uVar1 = (uint)pSVar6.Length;
					if (0 < (int)uVar1) {
						uVar10 = 0;
						do {
							if (uVar1 <= uVar10) goto LAB_02870b1c;
							__this_00 = pSVar6[(int)uVar10];
							if (__this_00 == null) goto LAB_02870b18;
							bVar3 = UnityEngine_Collider.get_enabled(__this_00);
							if (bVar3) {
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
								pSVar7 = Wardraft_Interaction_ItemPlacement.grounds;
								if (pSVar7 == null) goto LAB_02870b18;
								pUVar8 = pSVar7._items;
								pSVar7._version = pSVar7._version + 1;
								if (pUVar8 == null) goto LAB_02870b18;
								uVar1 = pSVar7._size;
								if (uVar1 < (uint)pUVar8.Length) {
									pSVar7._size = uVar1 + 1;
									pUVar8[(int)uVar1] = __this_00;
									func_0x026009b8(pUVar8.m_Items + (int)uVar1,__this_00);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar7, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
							uVar1 = (uint)pSVar6.Length;
							uVar10 = uVar10 + 1;
						} while ((int)uVar10 < (int)uVar1);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<LowPolyTerrain>__);
					if (pSVar6 != null) {
						uVar1 = (uint)pSVar6.Length;
						if ((int)uVar1 < 1) {
							return;
						}
						uVar10 = 0;
						do {
							if (uVar1 <= uVar10) {
		LAB_02870b1c:
								ThrowIndexOutOfRangeException();
							}
							if (pSVar6[(int)uVar10] == null) break;
							pUVar5 =  UnityEngine_Component.GetComponent<object>(pSVar6[(int)uVar10],  Method_UnityEngine_Component_GetComponent<Collider>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (bVar3) {
								if (pUVar5 == null) break;
								bVar3 = UnityEngine_Collider.get_enabled(pUVar5);
								if (bVar3) {
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
									pSVar7 = Wardraft_Interaction_ItemPlacement.grounds;
									if (pSVar7 == null) break;
									pUVar8 = pSVar7._items;
									pSVar7._version = pSVar7._version + 1;
									if (pUVar8 == null) break;
									uVar1 = pSVar7._size;
									if (uVar1 < (uint)pUVar8.Length) {
										pSVar7._size = uVar1 + 1;
										pUVar8[(int)uVar1] = pUVar5;
										func_0x026009b8(pUVar8.m_Items + (int)uVar1,pUVar5);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar7, pUVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
							uVar1 = (uint)pSVar6.Length;
							uVar10 = uVar10 + 1;
							if ((int)uVar1 <= (int)uVar10) {
								return;
							}
						} while( true );
					}
				}
			}
		}
		LAB_02870b18:
		ThrowNullReferenceException();
	}

	public static bool GroundHeight(Vector3 p, out float height)
	{
		bool bVar1;
		Il2CppObject *x;
		bool bVar2;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		System_Collections_Generic_List_Collider__o *this;
		UnityEngine_Object_o *x_00;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Ray_o UStack_120;
		float fStack_108;
		float fStack_104;
		float fStack_100;
		float fStack_fc;
		float fStack_f8;
		float fStack_f4;
		UnityEngine_RaycastHit_o UStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		fVar7 = p.z;
		fVar4 = p.x;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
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
		method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo,method);
		}
		Wardraft_Interaction_ItemPlacement.FindGrounds(method_00);
		*height = -3.4028235e+38;
		this = Wardraft_Interaction_ItemPlacement.grounds;
		System_Collections_Generic_List<object>.GetEnumerator(&fStack_108, this, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
		bVar1 = false;
		SStack_c0._current = CONCAT44(fStack_f4,fStack_f8);
		LAB_02870104:
		do {
			do {
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
					x = SStack_c0._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
						return bVar1;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
				} while (bVar2);
				UnityEngine_Collider.get_bounds(&fStack_108,x);
				fVar5 = fStack_f8;
				fVar9 = fStack_104;
			} while ((((fVar4 < fStack_108 - fStack_fc) || (fStack_100 + fStack_f4 < fVar7)) || (fStack_108 + fStack_fc < fVar4)) || (fVar7 < fStack_100 - fStack_f4));
			if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= ((x.klass)._2).naturalAligment) && (((x.klass)._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) goto LAB_028702c0;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar10 = (pUVar3.downVector).x;
			uVar11 = (pUVar3.downVector).y;
			fVar8 = (pUVar3.downVector).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = SQRT(fVar8 * fVar8 + (float)uVar10 * (float)uVar10 + (float)uVar11 * (float)uVar11);
			if (fVar6 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				UStack_120.m_Direction.x = (pUVar3.zeroVector).x;
				UStack_120.m_Direction.y = (pUVar3.zeroVector).y;
				UStack_120.m_Direction.z = (pUVar3.zeroVector).z;
			}
			else {
				UStack_120.m_Direction.x = (float)uVar10 / fVar6;
				UStack_120.m_Direction.y = (float)uVar11 / fVar6;
				UStack_120.m_Direction.z = fVar8 / fVar6;
			}
			UStack_120.m_Origin.y = fVar9 + fVar5 + 1.0;
			UStack_120.m_Origin.x = fVar4;
			UStack_120.m_Origin.z = fVar7;
			bVar2 = UnityEngine_Collider.Raycast(x,&UStack_120,&UStack_f0,fVar5 + fVar5 + 2.0);
		} while (!bVar2);
		fVar9 = *height;
		UVar12 = UnityEngine_RaycastHit.get_point(&UStack_f0);
		if (fVar9 <= UVar12.y) {
			fVar9 = UVar12.y;
		}
		goto LAB_028702b0;
		LAB_028702c0:
		x_00 =  UnityEngine_Component.GetComponent<object>(x, Method_UnityEngine_Component_GetComponent<Terrain>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (!bVar2) {
			fVar9 = *height;
			fVar5 = UnityEngine_Terrain.SampleHeight(x_00,p);
			__this_00 = UnityEngine_Component.get_transform(x_00);
			UVar12 = UnityEngine_Transform.get_position(__this_00);
			fVar5 = fVar5 + UVar12.y;
			if (fVar9 <= fVar5) {
				fVar9 = fVar5;
			}
		LAB_028702b0:
			*height = fVar9;
			bVar1 = true;
		}
		goto LAB_02870104;
	}

	public static bool BelowGround(Vector3 p, float margin = 0.05)
	{
		bool bVar1;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		float fStack_14;

		fStack_14 = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		bVar1 = Wardraft_Interaction_ItemPlacement.GroundHeight(p,&fStack_14,in_x1);
		return bVar1 && p.y < fStack_14 - margin;
	}

	public static bool IsInsideWorld(Grabbable item, int mask)
	{
		Il2CppObject *this;
		undefined8 uVar1;
		undefined8 uVar2;
		float fVar3;
		bool bVar4;
		bool bVar5;
		uint uVar6;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		UnityEngine_Collider_o **ppUVar7;
		System_Collections_Generic_List_Collider__o *__this_00;
		UnityEngine_Transform_o *pUVar8;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_array *pUVar9;
		ulong uVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Quaternion_o rotationB;
		System_Collections_Generic_List_Enumerator_T__o SStack_f8;
		undefined1 auStack_e0 [12];
		float fStack_d4;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		UnityEngine_Bounds_o UStack_b8;

		UStack_b8.m_Center.x = 0.0;
		UStack_b8.m_Center.y = 0.0;
		UStack_b8.m_Center.z = 0.0;
		UStack_b8.m_Extents.x = 0.0;
		UStack_b8.m_Extents.y = 0.0;
		UStack_b8.m_Extents.z = 0.0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		stack0xffffffffffffff28 = 0;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Interaction_ItemPlacement.GetOwnBounds(item,&UStack_b8,method);
		if (bVar4) {
			method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar11 = Wardraft_Interaction_ItemPlacement.GroundLift(method_00);
			fVar3 = UStack_b8.m_Center.z;
			uVar1 = UStack_b8.m_Center._0_8_;
			if (0.01 < fVar11) {
				return true;
			}
			UVar12.y = UStack_b8.m_Extents.y;
			UVar12.z = UStack_b8.m_Extents.z;
			UVar12.x = UStack_b8.m_Extents.x;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar9 = Wardraft_Interaction_ItemPlacement.overlap;
			UVar14 = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar2 = UStack_b8.m_Center._0_8_;
			UVar13.z = fVar3;
			UStack_b8.m_Center.x = (float)uVar1;
			UStack_b8.m_Center.y = SUB84(uVar1,4);
			UVar13.x = UStack_b8.m_Center.x;
			UVar13.y = UStack_b8.m_Center.y;
			UStack_b8.m_Center._0_8_ = uVar2;
			uVar6 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar13,UVar12,pUVar9,UVar14,mask,1);
			if (0 < (int)uVar6) {
				uVar10 = 0;
				bVar4 = false;
				do {
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar9 = Wardraft_Interaction_ItemPlacement.overlap;
					if (pUVar9 == null) goto LAB_02871198;
					ppUVar7 = pUVar9.m_Items + uVar10;
					x = *ppUVar7;
					*ppUVar7 = 0x0;
					func_0x026009b8(ppUVar7,0);
					if (bVar4 == false) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_01 = 0x0;
						bVar4 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar4) {
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_Interaction_ItemPlacement.IsOwn(item,x,method_01);
							if (!bVar4) {
								if (x != null) {
									if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) goto LAB_02870efc;
								}
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_00 = Wardraft_Interaction_ItemPlacement.own;
								if (__this_00 == null) {
		LAB_02871198:
									ThrowNullReferenceException();
								}
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8,__this_00,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
								SStack_d0._index = SStack_f8._index;
								SStack_d0._version = SStack_f8._version;
								SStack_d0._list = SStack_f8._list;
								SStack_d0._current = SStack_f8._current;
								do {
									bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
									this = SStack_d0._current;
									if (!bVar4) break;
									if (SStack_d0._current == null)
									{
										ThrowNullReferenceException();
									}
									pUVar8 = UnityEngine_Component.get_transform(SStack_d0._current);
									UVar12 = UnityEngine_Transform.get_position(pUVar8);
									pUVar8 = UnityEngine_Component.get_transform(this);
									UVar14 = UnityEngine_Transform.get_rotation(pUVar8);
									pUVar8 = UnityEngine_Component.get_transform(x);
									UVar13 = UnityEngine_Transform.get_position(pUVar8);
									pUVar8 = UnityEngine_Component.get_transform(x);
									rotationB = UnityEngine_Transform.get_rotation(pUVar8);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Physics.ComputePenetration(this,UVar12,UVar14, x,UVar13,rotationB, auStack_e0,&fStack_d4);
								} while (!bVar5 || fStack_d4 <= 0.006);
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
								goto LAB_0287109c;
							}
						}
		LAB_02870efc:
						bVar4 = false;
					}
					else {
						bVar4 = true;
					}
		LAB_0287109c:
					uVar10 = uVar10 + 1;
					if (uVar10 == uVar6) {
						return bVar4;
					}
				} while( true );
			}
		}
		return false;
	}

	public static float MaxPenetration(Grabbable item, int mask)
	{
		Il2CppObject *this;
		undefined8 uVar1;
		undefined8 uVar2;
		float fVar3;
		bool bVar4;
		uint uVar5;
		UnityEngine_Collider_o **ppUVar6;
		System_Collections_Generic_List_Collider__o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		MethodInfo *pMVar8;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_array *pUVar9;
		ulong uVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Quaternion_o rotationB;
		float fStack_118;
		float fStack_114;
		System_Collections_Generic_List_Enumerator_T__o SStack_f8;
		undefined1 auStack_e0 [12];
		float fStack_d4;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		UnityEngine_Bounds_o UStack_b8;

		UStack_b8.m_Center.x = 0.0;
		UStack_b8.m_Center.y = 0.0;
		UStack_b8.m_Center.z = 0.0;
		UStack_b8.m_Extents.x = 0.0;
		UStack_b8.m_Extents.y = 0.0;
		UStack_b8.m_Extents.z = 0.0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		stack0xffffffffffffff28 = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(item,null);
		if (!bVar4) {
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Interaction_ItemPlacement.GetOwnBounds(item,&UStack_b8,pMVar8);
			fVar3 = UStack_b8.m_Center.z;
			uVar1 = UStack_b8.m_Center._0_8_;
			if (bVar4) {
				UVar11.y = UStack_b8.m_Extents.y;
				UVar11.z = UStack_b8.m_Extents.z;
				UVar11.x = UStack_b8.m_Extents.x;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar9 = Wardraft_Interaction_ItemPlacement.overlap;
				UVar13 = UnityEngine_Quaternion.identityQuaternion;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar2 = UStack_b8.m_Center._0_8_;
				UVar12.z = fVar3;
				UStack_b8.m_Center.x = (float)uVar1;
				UStack_b8.m_Center.y = SUB84(uVar1,4);
				UVar12.x = UStack_b8.m_Center.x;
				UVar12.y = UStack_b8.m_Center.y;
				UStack_b8.m_Center._0_8_ = uVar2;
				uVar5 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar12,UVar11,pUVar9,UVar13,mask,1);
				if ((int)uVar5 < 1) {
					return 0.0;
				}
				fStack_114 = 0.0;
				uVar10 = 0;
				do {
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar9 = Wardraft_Interaction_ItemPlacement.overlap;
					if (pUVar9 == null) goto LAB_028716f4;
					ppUVar6 = pUVar9.m_Items + uVar10;
					x = *ppUVar6;
					*ppUVar6 = 0x0;
					func_0x026009b8(ppUVar6,0);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar8 = 0x0;
					bVar4 = UnityEngine_Object.op_Equality(x,null);
					fStack_118 = fStack_114;
					if (!bVar4) {
						if (x != null) {
							if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) goto LAB_028715f0;
						}
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = Wardraft_Interaction_ItemPlacement.IsOwn(item,x,pMVar8);
						if (!bVar4) {
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Interaction_ItemPlacement.own;
							if (__this_00 == null) {
		LAB_028716f4:
								ThrowNullReferenceException();
							}
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8,__this_00,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
							SStack_d0._index = SStack_f8._index;
							SStack_d0._version = SStack_f8._version;
							SStack_d0._list = SStack_f8._list;
							SStack_d0._current = SStack_f8._current;
							while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), this = SStack_d0._current, bVar4) {
								pUVar7 = UnityEngine_Component.get_transform(SStack_d0._current);
								UVar11 = UnityEngine_Transform.get_position(pUVar7);
								pUVar7 = UnityEngine_Component.get_transform(this);
								UVar13 = UnityEngine_Transform.get_rotation(pUVar7);
								pUVar7 = UnityEngine_Component.get_transform(x);
								UVar12 = UnityEngine_Transform.get_position(pUVar7);
								pUVar7 = UnityEngine_Component.get_transform(x);
								rotationB = UnityEngine_Transform.get_rotation(pUVar7);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Physics.ComputePenetration(this,UVar11,UVar13, x,UVar12,rotationB, auStack_e0,&fStack_d4);
								if ((bVar4) && (fStack_118 <= fStack_d4)) {
									fStack_118 = fStack_d4;
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
						}
					}
		LAB_028715f0:
					uVar10 = uVar10 + 1;
					fStack_114 = fStack_118;
					if (uVar10 == uVar5) {
						return fStack_118;
					}
				} while( true );
			}
		}
		return 0.0;
	}

	public static bool PlaceOnSurface(Grabbable item, Vector3 spot, Quaternion spotRotation, float maxDrop = 4)
	{
		undefined8 uVar1;
		undefined8 uVar2;
		bool bVar3;
		int mask;
		Wardraft_Interaction_ItemPlacement_c *method_00;
		UnityEngine_Transform_o *pUVar4;
		System_Array_o *array;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *method_01;
		ulong uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		ulong uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar19;
		UnityEngine_Quaternion_o rotation;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_ac;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;

		fVar9 = spotRotation.w;
		fVar16 = spotRotation.z;
		fVar14 = spotRotation.y;
		fVar13 = spotRotation.x;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo,method);
		}
		bVar3 = Wardraft_Interaction_ItemPlacement.PlaceOnce(item,spot,spotRotation,maxDrop,&UStack_90,in_x2);
		if (bVar3) {
			method_00 = Wardraft_Interaction_ItemPlacement_TypeInfo;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			mask = Wardraft_Interaction_ItemPlacement.get_WorldMask(method_00);
			fStack_ac = Wardraft_Interaction_ItemPlacement.MaxPenetration(item,mask,in_x2);
			if (0.01 < fStack_ac) {
				if ((item == null) || (pUVar4 = UnityEngine_Component.get_transform(item), pUVar4 == null)) {
		LAB_02871dfc:
					ThrowNullReferenceException();
				}
				UVar17 = UnityEngine_Transform.get_position(pUVar4);
				fStack_c8 = UVar17.z;
				fStack_c4 = UVar17.y;
				fStack_c0 = UVar17.x;
				pUVar4 = UnityEngine_Component.get_transform(item);
				if (pUVar4 == null) goto LAB_02871dfc;
				UVar19 = UnityEngine_Transform.get_rotation(pUVar4);
				fStack_d8 = UVar19.w;
				fStack_d4 = UVar19.z;
				fStack_d0 = UVar19.y;
				fStack_cc = UVar19.x;
				array = func_0x02600adc(float___TypeInfo,0xb);
				method_01 = 0x0;
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_BD415B26DCB9F917667039C055C555973F36D56BD3E6866A82BB27CC3414BA23);
				fVar12 = UStack_90.z;
				uVar1 = UStack_90._0_8_;
				if (array == null) goto LAB_02871dfc;
				if (0 < (int)*(ulong *)(array + 0x18)) {
					uVar7 = 0;
					uVar5 = *(ulong *)(array + 0x18) & 0xffffffff;
					do {
						uVar2 = UStack_90._0_8_;
						UVar17.z = fVar12;
						UStack_90.x = (float)uVar1;
						UStack_90.y = SUB84(uVar1,4);
						UVar17.x = UStack_90.x;
						UVar17.y = UStack_90.y;
						UStack_90._0_8_ = uVar2;
						UVar19 = UnityEngine_Quaternion.AngleAxis(*(float *)(array + uVar7 * 4 + 0x20),UVar17);
						fVar11 = UVar19.w;
						fVar10 = UVar19.z;
						fVar15 = UVar19.y;
						fVar8 = UVar19.x;
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar19.x = (fVar16 * fVar15 + fVar13 * fVar11 + fVar9 * fVar8) - fVar14 * fVar10;
						UVar19.y = (fVar13 * fVar10 + fVar14 * fVar11 + fVar9 * fVar15) - fVar16 * fVar8;
						UVar19.z = (fVar14 * fVar8 + fVar16 * fVar11 + fVar9 * fVar10) - fVar13 * fVar15;
						UVar19.w = ((fVar9 * fVar11 - fVar13 * fVar8) - fVar14 * fVar15) - fVar16 * fVar10;
						bVar3 = Wardraft_Interaction_ItemPlacement.PlaceOnce(item,spot,UVar19,maxDrop,&UStack_a0,method_01);
						if (bVar3) {
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar8 = Wardraft_Interaction_ItemPlacement.MaxPenetration(item,mask,method_01);
							if (fVar8 < fStack_ac) {
								pUVar4 = UnityEngine_Component.get_transform(item);
								if (pUVar4 == null) goto LAB_02871dfc;
								UVar17 = UnityEngine_Transform.get_position(pUVar4);
								fStack_c8 = UVar17.z;
								fStack_c4 = UVar17.y;
								fStack_c0 = UVar17.x;
								pUVar4 = UnityEngine_Component.get_transform(item);
								if (pUVar4 == null) goto LAB_02871dfc;
								UVar19 = UnityEngine_Transform.get_rotation(pUVar4);
								fStack_d8 = UVar19.w;
								fStack_d4 = UVar19.z;
								fStack_d0 = UVar19.y;
								fStack_cc = UVar19.x;
								fStack_ac = fVar8;
							}
							if (fVar8 <= 0.01) goto LAB_02871dd0;
						}
						uVar5 = (ulong)*(uint *)(array + 0x18);
						uVar7 = uVar7 + 1;
					} while ((long)uVar7 < (long)(int)*(uint *)(array + 0x18));
				}
				pUVar4 = UnityEngine_Component.get_transform(item);
				if (pUVar4 == null) goto LAB_02871dfc;
				UVar17 = UnityEngine_Transform.get_position(pUVar4);
				pUVar4 = UnityEngine_Component.get_transform(item);
				if (pUVar4 == null) goto LAB_02871dfc;
				UVar18 = UnityEngine_Transform.get_position(pUVar4);
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar18 = Wardraft_Interaction_ItemPlacement.ObstacleCentre(item,mask,UVar18,method_01);
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = (pUVar6.upVector).x;
				fVar13 = (pUVar6.upVector).y;
				fVar16 = (pUVar6.upVector).z;
				fVar12 = UVar17.x - UVar18.x;
				fVar8 = UVar17.y - UVar18.y;
				fVar9 = fVar16 * fVar16 + fVar14 * fVar14 + fVar13 * fVar13;
				fVar15 = UVar17.z - UVar18.z;
				if (UnityEngine_Mathf.Epsilon <= fVar9) {
					fVar10 = fVar15 * fVar16 + fVar12 * fVar14 + fVar8 * fVar13;
					fVar12 = fVar12 - (fVar14 * fVar10) / fVar9;
					fVar8 = fVar8 - (fVar13 * fVar10) / fVar9;
					fVar15 = fVar15 - (fVar16 * fVar10) / fVar9;
				}
				fVar13 = fVar12 * fVar12 + fVar8 * fVar8 + fVar15 * fVar15;
				if (1e-06 < fVar13) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar13 = SQRT(fVar13);
					if (fVar13 <= 1e-05) {
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar12 = (pUVar6.zeroVector).x;
						fVar8 = (pUVar6.zeroVector).y;
						fVar15 = (pUVar6.zeroVector).z;
					}
					else {
						fVar12 = fVar12 / fVar13;
						fVar8 = fVar8 / fVar13;
						fVar15 = fVar15 / fVar13;
					}
					fVar13 = 0.05;
					do {
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar18.x = spot.x + fVar12 * fVar13;
						UVar18.y = spot.y + fVar8 * fVar13;
						UVar18.z = spot.z + fVar15 * fVar13;
						bVar3 = Wardraft_Interaction_ItemPlacement.PlaceOnce(item,UVar18,spotRotation,maxDrop,&UStack_a0,method_01);
						if (bVar3) {
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar14 = Wardraft_Interaction_ItemPlacement.MaxPenetration(item,mask,method_01);
							if (fVar14 < fStack_ac) {
								pUVar4 = UnityEngine_Component.get_transform(item);
								if (pUVar4 == null) goto LAB_02871dfc;
								UVar17 = UnityEngine_Transform.get_position(pUVar4);
								fStack_c8 = UVar17.z;
								fStack_c4 = UVar17.y;
								fStack_c0 = UVar17.x;
								pUVar4 = UnityEngine_Component.get_transform(item);
								if (pUVar4 == null) goto LAB_02871dfc;
								UVar19 = UnityEngine_Transform.get_rotation(pUVar4);
								fStack_d8 = UVar19.w;
								fStack_d4 = UVar19.z;
								fStack_d0 = UVar19.y;
								fStack_cc = UVar19.x;
								fStack_ac = fVar14;
							}
							if (fVar14 <= 0.01) goto LAB_02871dd0;
						}
						fVar13 = fVar13 + 0.05;
					} while (fVar13 <= 0.5);
				}
				pUVar4 = UnityEngine_Component.get_transform(item);
				if (pUVar4 == null) goto LAB_02871dfc;
				position.y = fStack_c4;
				position.x = fStack_c0;
				position.z = fStack_c8;
				rotation.y = fStack_d0;
				rotation.x = fStack_cc;
				rotation.w = fStack_d8;
				rotation.z = fStack_d4;
				UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,rotation);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
			}
		LAB_02871dd0:
			bVar3 = true;
		}
		else {
			bVar3 = false;
		}
		return bVar3;
	}

	private static Vector3 ObstacleCentre(Grabbable item, int mask, Vector3 fallback)
	{
		Il2CppObject *this;
		undefined8 uVar1;
		undefined8 uVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_Collider_o **ppUVar5;
		System_Collections_Generic_List_Collider__o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_array *pUVar7;
		ulong uVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Quaternion_o rotationB;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		UnityEngine_Component_o *pUStack_e8;
		undefined1 auStack_e0 [12];
		float fStack_d4;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		UnityEngine_Bounds_o UStack_b8;

		fStack_128 = fallback.z;
		fStack_12c = fallback.y;
		fStack_130 = fallback.x;
		UStack_b8.m_Center.x = 0.0;
		UStack_b8.m_Center.y = 0.0;
		UStack_b8.m_Center.z = 0.0;
		UStack_b8.m_Extents.x = 0.0;
		UStack_b8.m_Extents.y = 0.0;
		UStack_b8.m_Extents.z = 0.0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		stack0xffffffffffffff28 = 0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Interaction_ItemPlacement.GetOwnBounds(item,&UStack_b8,method);
		fVar9 = UStack_b8.m_Center.z;
		uVar1 = UStack_b8.m_Center._0_8_;
		if (bVar3) {
			UVar10.y = UStack_b8.m_Extents.y;
			UVar10.z = UStack_b8.m_Extents.z;
			UVar10.x = UStack_b8.m_Extents.x;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar7 = Wardraft_Interaction_ItemPlacement.overlap;
			UVar13 = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar2 = UStack_b8.m_Center._0_8_;
			UVar11.z = fVar9;
			UStack_b8.m_Center.x = (float)uVar1;
			UStack_b8.m_Center.y = SUB84(uVar1,4);
			UVar11.x = UStack_b8.m_Center.x;
			UVar11.y = UStack_b8.m_Center.y;
			UStack_b8.m_Center._0_8_ = uVar2;
			uVar4 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar11,UVar10,pUVar7,UVar13,mask,1);
			if (0 < (int)uVar4) {
				fStack_124 = 0.0;
				uVar8 = 0;
				fStack_120 = fStack_128;
				fStack_11c = fStack_12c;
				fStack_118 = fStack_130;
				do {
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar7 = Wardraft_Interaction_ItemPlacement.overlap;
					if (pUVar7 == null) goto LAB_02872d68;
					ppUVar5 = pUVar7.m_Items + uVar8;
					x = *ppUVar5;
					*ppUVar5 = 0x0;
					func_0x026009b8(ppUVar5,0);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					fStack_12c = fStack_11c;
					fStack_128 = fStack_120;
					fStack_130 = fStack_118;
					fStack_114 = fStack_124;
					if (!bVar3) {
						if (x != null) {
							if (((byte)UnityEngine_TerrainCollider_TypeInfo[0x130] <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] == UnityEngine_TerrainCollider_TypeInfo)) goto LAB_02872c34;
						}
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = Wardraft_Interaction_ItemPlacement.IsOwn(item,x,method_00);
						if (!bVar3) {
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Interaction_ItemPlacement.own;
							if (__this_00 == null) {
		LAB_02872d68:
								ThrowNullReferenceException();
							}
							System_Collections_Generic_List<object>.GetEnumerator(&fStack_f8, __this_00,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
							SStack_d0._version = (int)fStack_ec;
							SStack_d0._index = (int)fStack_f0;
							SStack_d0._list = CONCAT44(fStack_f4,fStack_f8);
							SStack_d0._current = pUStack_e8;
							while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), this = SStack_d0._current, bVar3) {
								pUVar6 = UnityEngine_Component.get_transform(SStack_d0._current);
								UVar10 = UnityEngine_Transform.get_position(pUVar6);
								pUVar6 = UnityEngine_Component.get_transform(this);
								UVar13 = UnityEngine_Transform.get_rotation(pUVar6);
								pUVar6 = UnityEngine_Component.get_transform(x);
								UVar11 = UnityEngine_Transform.get_position(pUVar6);
								pUVar6 = UnityEngine_Component.get_transform(x);
								rotationB = UnityEngine_Transform.get_rotation(pUVar6);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Physics.ComputePenetration(this,UVar10,UVar13, x,UVar11,rotationB, auStack_e0,&fStack_d4);
								fVar9 = fStack_d4;
								if (bVar3 && fStack_114 < fStack_d4) {
									UnityEngine_Collider.get_bounds(&fStack_f8,x);
									fStack_130 = fStack_f8;
									fStack_12c = fStack_f4;
									fStack_128 = fStack_f0;
									fStack_114 = fVar9;
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
						}
					}
		LAB_02872c34:
					uVar8 = uVar8 + 1;
					fStack_124 = fStack_114;
					fStack_120 = fStack_128;
					fStack_11c = fStack_12c;
					fStack_118 = fStack_130;
				} while (uVar8 != uVar4);
			}
		}
		UVar12.y = fStack_12c;
		UVar12.x = fStack_130;
		UVar12.z = fStack_128;
		return UVar12;
	}

	private static bool PlaceOnce(Grabbable item, Vector3 spot, Quaternion spotRotation, float maxDrop, out Vector3 surfaceNormal)
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		bool bVar1;
		int mask;
		Wardraft_Interaction_ItemPlacement_c *pWVar2;
		UnityEngine_Transform_o *root;
		UnityEngine_RaycastHit_o *best;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar3;
		UnityEngine_Vector3_o *pUVar4;
		float *pfVar5;
		float *pfVar6;
		float fVar7;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o fromDirection;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar28;
		UnityEngine_Vector3_o toDirection;
		UnityEngine_Vector3_o to;
		float fStack_1f0;
		float fStack_1dc;
		float fStack_1d8;
		float fStack_1d4;
		System_Collections_Generic_List_Enumerator_T__o SStack_1c0;
		undefined8 uStack_1a8;
		UnityEngine_RaycastHit_o UStack_1a0;
		UnityEngine_RaycastHit_o UStack_170;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		float fStack_128;
		undefined4 uStack_124;
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_RaycastHit_o UStack_f0;
		UnityEngine_Bounds_o UStack_c0;
		System_Collections_Generic_List_Vector3__o *pSStack_a8;
		float fVar8;
		float fVar13;
		float fVar18;

		fVar24 = spotRotation.w;
		fVar10 = spotRotation.z;
		fVar9 = spotRotation.y;
		fVar16 = spotRotation.x;
		fVar11 = spot.z;
		fVar19 = spot.x;
		UStack_c0.m_Extents.y = 0.0;
		UStack_c0.m_Extents.z = 0.0;
		pSStack_a8 = 0x0;
		UStack_c0.m_Center.x = 0.0;
		UStack_c0.m_Center.y = 0.0;
		UStack_c0.m_Center.z = 0.0;
		UStack_c0.m_Extents.x = 0.0;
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
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		SStack_140._index = 0;
		SStack_140._version = 0;
		SStack_140._list = 0x0;
		fStack_128 = 0.0;
		uStack_124 = 0;
		SStack_140._current = 0x0;
		UStack_170.m_UV.y = 0.0;
		UStack_170.m_Collider = 0;
		UStack_170.m_UV.x = 0.0;
		UStack_170.m_Point.z = 0.0;
		UStack_170.m_Normal.x = 0.0;
		UStack_170.m_Point.x = 0.0;
		UStack_170.m_Point.y = 0.0;
		UStack_170.m_FaceID = 0;
		UStack_170.m_Distance = 0.0;
		UStack_170.m_Normal.y = 0.0;
		UStack_170.m_Normal.z = 0.0;
		UStack_1a0.m_UV.y = 0.0;
		UStack_1a0.m_Collider = 0;
		UStack_1a0.m_UV.x = 0.0;
		UStack_1a0.m_Point.z = 0.0;
		UStack_1a0.m_Normal.x = 0.0;
		UStack_1a0.m_Point.x = 0.0;
		UStack_1a0.m_Point.y = 0.0;
		UStack_1a0.m_FaceID = 0;
		UStack_1a0.m_Distance = 0.0;
		UStack_1a0.m_Normal.y = 0.0;
		UStack_1a0.m_Normal.z = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar22 = (pUVar3.upVector).y;
		fVar12 = (pUVar3.upVector).z;
		surfaceNormal.x = (pUVar3.upVector).x;
		surfaceNormal.y = fVar22;
		surfaceNormal.z = fVar12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (!bVar1) {
			pWVar2 = Wardraft_Interaction_ItemPlacement_TypeInfo;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			mask = Wardraft_Interaction_ItemPlacement.get_WorldMask(pWVar2);
			if (item == null) {
		LAB_028726ec:
				ThrowNullReferenceException();
			}
			root = UnityEngine_Component.get_transform(item);
			bVar1 = Wardraft_Interaction_ItemPlacement.LocalMeshCorners(root,&pSStack_a8,&UStack_c0,in_x3);
			if (bVar1) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_1d4 = fVar19 + (pUVar3.upVector).x * 0.25;
				fStack_1d8 = spot.y + (pUVar3.upVector).y * 0.25;
				fStack_1dc = fVar11 + (pUVar3.upVector).z * 0.25;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar25.y = fStack_1d8;
				UVar25.x = fStack_1d4;
				UVar25.z = fStack_1dc;
				bVar1 = Wardraft_Interaction_ItemPlacement.Linecast(spot,UVar25,mask,item,&UStack_f0,in_x3);
				if (bVar1) {
					UVar25 = UnityEngine_RaycastHit.get_point(&UStack_f0);
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fStack_1d4 = UVar25.x - (pUVar3.upVector).x * 0.01;
					fStack_1d8 = UVar25.y - (pUVar3.upVector).y * 0.01;
					fStack_1dc = UVar25.z - (pUVar3.upVector).z * 0.01;
				}
				UVar25 = UnityEngine_Vector3.downVector;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				best = &UStack_120;
				UVar26.y = fStack_1d8;
				UVar26.x = fStack_1d4;
				UVar26.z = fStack_1dc;
				uVar20 = 0;
				uVar17 = 0;
				bVar1 = Wardraft_Interaction_ItemPlacement.Raycast(UVar26,UVar25,(fStack_1d8 - spot.y) + maxDrop,mask,item,best,in_x3);
				if (bVar1) {
					UVar25 = UnityEngine_RaycastHit.get_normal(&UStack_120);
					if (UVar25.y <= 0.3) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar22 = (pUVar3.upVector).x;
						fVar12 = (pUVar3.upVector).y;
						fVar23 = (pUVar3.upVector).z;
					}
					else {
						UVar25 = UnityEngine_RaycastHit.get_normal(&UStack_120);
						fVar23 = UVar25.z;
						fVar12 = UVar25.y;
						fVar22 = UVar25.x;
					}
					surfaceNormal.x = fVar22;
					surfaceNormal.y = fVar12;
					surfaceNormal.z = fVar23;
					if ((UStack_c0.m_Extents.y < UStack_c0.m_Extents.x) || (UStack_c0.m_Extents.z < UStack_c0.m_Extents.x)) {
						if (UStack_c0.m_Extents.y <= UStack_c0.m_Extents.z) {
							pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar4 = &pUVar3.upVector;
							pfVar5 = &(pUVar3.upVector).y;
							pfVar6 = &(pUVar3.upVector).z;
						}
						else {
							pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar4 = &pUVar3.forwardVector;
							pfVar5 = &(pUVar3.forwardVector).y;
							pfVar6 = &(pUVar3.forwardVector).z;
						}
					}
					else {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar4 = &pUVar3.rightVector;
						pfVar5 = &(pUVar3.rightVector).y;
						pfVar6 = &(pUVar3.rightVector).z;
					}
					UVar27.z = *pfVar6;
					UVar27.y = *pfVar5;
					UVar27.x = pUVar4.x;
					UVar25 = UnityEngine_Quaternion.op_Multiply(spotRotation,UVar27);
					fVar15 = UVar25.z;
					fVar14 = UVar25.y;
					fVar7 = UVar25.x;
					fVar18 = -fVar7;
					fVar8 = -fVar14;
					fVar13 = -fVar15;
					if (0.0 <= fVar23 * fVar15 + fVar22 * fVar7 + fVar12 * fVar14) {
						fVar18 = fVar7;
						fVar8 = fVar14;
						fVar13 = fVar15;
					}
					fromDirection.y = fVar8;
					fromDirection.x = fVar18;
					fromDirection.z = fVar13;
					toDirection.y = fVar12;
					toDirection.x = fVar22;
					toDirection.z = fVar23;
					UVar28 = UnityEngine_Quaternion.FromToRotation(fromDirection,toDirection);
					fVar7 = UVar28.w;
					fVar18 = UVar28.z;
					fVar13 = UVar28.y;
					fVar8 = UVar28.x;
					if (pSStack_a8 != null) {
						fVar21 = ((fVar24 * fVar7 - fVar16 * fVar8) - fVar9 * fVar13) - fVar10 * fVar18;
						fVar14 = (fVar9 * fVar8 + fVar10 * fVar7 + fVar24 * fVar18) - fVar16 * fVar13;
						fVar15 = (fVar16 * fVar18 + fVar9 * fVar7 + fVar24 * fVar13) - fVar10 * fVar8;
						fVar9 = (fVar10 * fVar13 + fVar16 * fVar7 + fVar24 * fVar8) - fVar9 * fVar18;
						System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_1c0,pSStack_a8,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
						SStack_140._index = SStack_1c0._index;
						SStack_140._version = SStack_1c0._version;
						SStack_140._list = SStack_1c0._list;
						fStack_128 = (float)uStack_1a8;
						uStack_124 = (undefined4)((ulong)uStack_1a8 >> 0x20);
						SStack_140._current = SStack_1c0._current;
						fVar16 = 3.4028235e+38;
						while (bVar1 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar1) {
							point.z = fStack_128;
							point._0_8_ = SStack_140._current;
							UVar28.y = fVar15;
							UVar28.x = fVar9;
							UVar28.z = fVar14;
							UVar28.w = fVar21;
							UVar25 = UnityEngine_Quaternion.op_Multiply(UVar28,point);
							fVar10 = fVar23 * UVar25.z + fVar22 * UVar25.x + fVar12 * UVar25.y;
							if (fVar10 <= fVar16) {
								fVar16 = fVar10;
							}
						}
						System_Collections_Generic_List_Enumerator<Vector3>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
						UVar25 = UnityEngine_RaycastHit.get_point(&UStack_120);
						fVar10 = 0.0;
						if (0.001 < fVar12) {
							UVar26 = UnityEngine_RaycastHit.get_point(&UStack_120);
							UVar27 = UnityEngine_RaycastHit.get_point(&UStack_120);
							fVar10 = (fVar23 * (UVar26.z - fVar11) + fVar22 * (UVar26.x - fVar19) + fVar12 * (UVar26.y - UVar27.y)) / fVar12;
						}
						if (pSStack_a8 != null) {
							fVar16 = 0.004 - fVar16;
							fVar10 = fVar12 * fVar16 + UVar25.y + fVar10;
							fVar19 = fVar19 + fVar22 * fVar16;
							fVar11 = fVar23 * fVar16 + fVar11;
							System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_1c0,pSStack_a8,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
							fStack_1f0 = 0.0;
							SStack_140._index = SStack_1c0._index;
							SStack_140._version = SStack_1c0._version;
							SStack_140._list = SStack_1c0._list;
							fStack_128 = (float)uStack_1a8;
							uStack_124 = (undefined4)((ulong)uStack_1a8 >> 0x20);
							SStack_140._current = SStack_1c0._current;
							while (bVar1 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar1) {
								point_00.z = fStack_128;
								point_00._0_8_ = SStack_140._current;
								rotation.y = fVar15;
								rotation.x = fVar9;
								rotation.z = fVar14;
								rotation.w = fVar21;
								uVar20 = 0;
								uVar17 = 0;
								UVar25 = UnityEngine_Quaternion.op_Multiply(rotation,point_00);
								UVar26 = UnityEngine_RaycastHit.get_point(&UStack_120);
								fVar22 = UVar26.y;
								fVar24 = fVar10 + UVar25.y;
								fVar16 = fVar24;
								if (fVar24 <= fVar22) {
									fVar16 = fVar22;
								}
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(fVar10,CONCAT44(uVar17,fVar22),CONCAT44(uVar20,UVar26.z));
								}
								fVar22 = fVar19 + UVar25.x;
								fVar12 = fVar11 + UVar25.z;
								best = &UStack_1a0;
								from.y = fStack_1d8;
								from.x = fStack_1d4;
								from.z = fStack_1dc;
								to.y = fVar16 + 0.2;
								to.x = fVar22;
								to.z = fVar12;
								bVar1 = Wardraft_Interaction_ItemPlacement.Linecast(from,to,mask,item,best,in_x3);
								if (!bVar1) {
									UVar25 = UnityEngine_Vector3.downVector;
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									best = &UStack_170;
									from_00.y = fVar16 + 0.2;
									from_00.x = fVar22;
									from_00.z = fVar12;
									bVar1 = Wardraft_Interaction_ItemPlacement.Raycast(from_00,UVar25,0.6,mask,item,best,in_x3);
									if (bVar1) {
										UVar25 = UnityEngine_RaycastHit.get_point(&UStack_170);
										fVar24 = (UVar25.y + 0.004) - fVar24;
										if (fStack_1f0 <= fVar24) {
											fStack_1f0 = fVar24;
										}
									}
								}
							}
							System_Collections_Generic_List_Enumerator<Vector3>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
							if (root != null) {
								rotation_00.y = fVar15;
								rotation_00.x = fVar9;
								rotation_00.z = fVar14;
								rotation_00.w = fVar21;
								fVar16 = (float)NEON_fminnm(fStack_1f0,0x3e99999a);
								position.y = fVar10 + fVar16;
								position.x = fVar19;
								position.z = fVar11;
								UnityEngine_Transform.SetPositionAndRotation(root,position,rotation_00);
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar19 = 0.0;
								if (0.002 < fVar16) {
									fVar19 = Wardraft_Interaction_ItemPlacement.SettleDown(item,mask,fVar16,best);
								}
								pWVar2 = Wardraft_Interaction_ItemPlacement_TypeInfo;
								Wardraft_Interaction_ItemPlacement.LastSettle = fVar19;
								if ((pWVar2._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Interaction_ItemPlacement.Depenetrate(item,mask,best);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Physics.SyncTransforms();
								return true;
							}
						}
					}
					goto LAB_028726ec;
				}
			}
		}
		return false;
	}

	private static float SettleDown(Grabbable item, int mask, float maxDown)
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *c;
		bool bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Transform_o *this;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Collider__o *pSVar5;
		ulong uVar6;
		UnityEngine_Collider_array *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Object_o *x;
		ulong uVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Interaction_ItemPlacement.solid;
		if (pSVar5 != null) {
			length = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < length) {
				in_x3 = 0x0;
				System_Array.Clear(pSVar5._items,0,length);
			}
			if ((item != null) && (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(item,false,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar4 != null)) {
				if (0 < (int)pSVar4.Length) {
					uVar9 = 0;
					uVar6 = pSVar4.Length & 0xffffffff;
					do {
						x = pSVar4[uVar9];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar3) {
							if (x == null) goto LAB_02873adc;
							bVar3 = UnityEngine_Collider.get_enabled(x);
							if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(x), !bVar3)) {
								if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
								pSVar5 = Wardraft_Interaction_ItemPlacement.solid;
								if (pSVar5 == null) goto LAB_02873adc;
								pUVar7 = pSVar5._items;
								pSVar5._version = pSVar5._version + 1;
								if (pUVar7 == null) goto LAB_02873adc;
								uVar1 = pSVar5._size;
								if (uVar1 < (uint)pUVar7.Length) {
									pSVar5._size = uVar1 + 1;
									pUVar7[(int)uVar1] = x;
									func_0x026009b8(pUVar7.m_Items + (int)uVar1,x);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar5,x, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						uVar1 = (uint)pSVar4.Length;
						uVar6 = (ulong)uVar1;
						uVar9 = uVar9 + 1;
					} while ((long)uVar9 < (long)(int)uVar1);
				}
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Interaction_ItemPlacement.solid;
				if (pSVar5 != null) {
					if (pSVar5._size != 0) {
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pSVar5 = Wardraft_Interaction_ItemPlacement.solid;
							if (pSVar5 == null) goto LAB_02873adc;
						}
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar5,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
						SStack_a0._index = SStack_b8._index;
						SStack_a0._version = SStack_b8._version;
						SStack_a0._list = SStack_b8._list;
						SStack_a0._current = SStack_b8._current;
						fVar11 = maxDown + 0.004;
						do {
							bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
							c = SStack_a0._current;
							if (!bVar3) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
								fVar11 = fVar11 + -0.004;
								if (fVar11 < 0.0) {
									return 0.0;
								}
								if (fVar11 <= maxDown) {
									maxDown = fVar11;
								}
								if (maxDown <= 0.0001) {
									return 0.0;
								}
								this = UnityEngine_Component.get_transform(item);
								if (this != null) {
									UVar12 = UnityEngine_Transform.get_position(this);
									pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
									value.x = UVar12.x + maxDown * (pUVar8.downVector).x;
									value.y = UVar12.y + maxDown * (pUVar8.downVector).y;
									value.z = UVar12.z + maxDown * (pUVar8.downVector).z;
									UnityEngine_Transform.set_position(this,value);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Physics.SyncTransforms();
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Interaction_ItemPlacement.Settles = Wardraft_Interaction_ItemPlacement.Settles + 1;
									return maxDown;
								}
								goto LAB_02873adc;
							}
							if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar10 = Wardraft_Interaction_ItemPlacement.SweepDown(c,item,maxDown + 0.004,mask,in_x3);
							if (fVar11 <= fVar10) {
								fVar10 = fVar11;
							}
							fVar11 = fVar10;
						} while (0.0 < fVar11);
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
					}
					return 0.0;
				}
			}
		}
		LAB_02873adc:
		ThrowNullReferenceException();
	}

	private static float SweepDown(Collider c, Grabbable item, float range, int mask)
	{
		undefined8 *puVar1;
		byte bVar2;
		byte bVar3;
		bool bVar4;
		uint uVar5;
		int iVar6;
		UnityEngine_Transform_o *this;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *c_00;
		MethodInfo *method_00;
		UnityEngine_Collider_c *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Quaternion_StaticFields *pUVar9;
		long lVar10;
		UnityEngine_Vector3_o *pUVar11;
		float *pfVar12;
		float *pfVar13;
		UnityEngine_RaycastHit_array *pUVar14;
		ulong uVar15;
		long lVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Quaternion_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o halfExtents;
		UnityEngine_Vector3_o point2;
		UnityEngine_Bounds_o UStack_d8;
		UnityEngine_RaycastHit_o UStack_c0;

		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		if (c == null) {
		LAB_02874560:
			ThrowNullReferenceException();
		}
		this = UnityEngine_Component.get_transform(c);
		pUVar7 = c.klass;
		bVar2 = (pUVar7._2).naturalAligment;
		bVar3 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
		if ((bVar2 < bVar3) || ((pUVar7._2).typeHierarchy[(ulong)bVar3 - 1] != UnityEngine_BoxCollider_TypeInfo)) {
			bVar3 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
			if ((bVar3 <= bVar2) && ((pUVar7._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_SphereCollider_TypeInfo)) {
				if (this != null) {
					UVar29 = UnityEngine_Transform.get_lossyScale(this);
					fVar18 = UnityEngine_SphereCollider.get_radius(c);
					lVar16 = func_0x02600adc(float___TypeInfo,3);
					if (lVar16 != 0) {
						uVar5 = (uint)*(ulong *)(lVar16 + 0x18);
						if (uVar5 != 0) {
							fVar19 = ABS(UVar29.x);
							*(float *)(lVar16 + 0x20) = fVar19;
							if (uVar5 != 1) {
								fVar26 = ABS(UVar29.y);
								*(float *)(lVar16 + 0x24) = fVar26;
								if (2 < uVar5) {
									*(float *)(lVar16 + 0x28) = ABS(UVar29.z);
									if (1 < (int)uVar5) {
										if (fVar26 <= fVar19) {
											fVar26 = fVar19;
										}
										fVar19 = fVar26;
										lVar10 = (*(ulong *)(lVar16 + 0x18) & 0xffffffff) - 2;
										if (lVar10 != 0) {
											pfVar12 = (float *)(lVar16 + 0x28);
											do {
												fVar26 = *pfVar12;
												if (*pfVar12 <= fVar19) {
													fVar26 = fVar19;
												}
												fVar19 = fVar26;
												lVar10 = lVar10 + -1;
												pfVar12 = pfVar12 + 1;
											} while (lVar10 != 0);
										}
									}
									UVar29 = UnityEngine_SphereCollider.get_center(c);
									UVar29 = UnityEngine_Transform.TransformPoint(this,UVar29.x,UVar29.y,UVar29.z);
									UVar30 = UnityEngine_Vector3.downVector;
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar14 = Wardraft_Interaction_ItemPlacement.sweepHits;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Physics_TypeInfo);
									}
									uVar5 = UnityEngine_Physics.SphereCastNonAlloc(UVar29,fVar18 * fVar19,UVar30,pUVar14,range,mask,1);
									goto LAB_02873f00;
								}
							}
						}
		LAB_0287455c:
						ThrowIndexOutOfRangeException();
					}
				}
				goto LAB_02874560;
			}
			bVar3 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
			if ((bVar3 <= bVar2) && ((pUVar7._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_CapsuleCollider_TypeInfo)) {
				if (this == null) goto LAB_02874560;
				UVar29 = UnityEngine_Transform.get_lossyScale(this);
				fVar18 = UVar29.z;
				fVar19 = UVar29.y;
				iVar6 = UnityEngine_CapsuleCollider.get_direction(c);
				if (iVar6 == 0) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar11 = &pUVar8.rightVector;
					pfVar12 = &(pUVar8.rightVector).y;
					pfVar13 = &(pUVar8.rightVector).z;
				}
				else {
					iVar6 = UnityEngine_CapsuleCollider.get_direction(c);
					if (iVar6 == 1) {
						pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar11 = &pUVar8.upVector;
						pfVar12 = &(pUVar8.upVector).y;
						pfVar13 = &(pUVar8.upVector).z;
					}
					else {
						pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar11 = &pUVar8.forwardVector;
						pfVar12 = &(pUVar8.forwardVector).y;
						pfVar13 = &(pUVar8.forwardVector).z;
					}
				}
				fVar20 = *pfVar13;
				fVar21 = *pfVar12;
				fVar22 = pUVar11.x;
				iVar6 = UnityEngine_CapsuleCollider.get_direction(c);
				fVar26 = UVar29.x;
				if ((iVar6 != 0) && (iVar6 = UnityEngine_CapsuleCollider.get_direction(c), fVar26 = fVar19, iVar6 != 1)) {
					fVar26 = fVar18;
				}
				iVar6 = UnityEngine_CapsuleCollider.get_direction(c);
				if (iVar6 == 0) {
					fVar24 = ABS(fVar19);
				}
				else {
					iVar6 = UnityEngine_CapsuleCollider.get_direction(c);
					fVar24 = ABS(UVar29.x);
					if (iVar6 != 1) {
						fVar18 = fVar19;
					}
				}
				if (fVar24 <= ABS(fVar18)) {
					fVar24 = ABS(fVar18);
				}
				fVar18 = UnityEngine_CapsuleCollider.get_radius(c);
				fVar19 = UnityEngine_CapsuleCollider.get_height(c);
				UVar29 = UnityEngine_CapsuleCollider.get_center(c);
				UVar29 = UnityEngine_Transform.TransformPoint(this,UVar29.x,UVar29.y,UVar29.z);
				UVar30 = UnityEngine_Transform.TransformDirection(this,fVar22,fVar21,fVar20);
				fVar22 = UVar30.z;
				fVar21 = UVar30.y;
				fVar20 = UVar30.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = SQRT(fVar22 * fVar22 + fVar20 * fVar20 + fVar21 * fVar21);
				fVar19 = ABS(fVar26) * fVar19 * 0.5 - fVar24 * fVar18;
				if (fVar17 <= 1e-05) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar20 = (pUVar8.zeroVector).x;
					fVar21 = (pUVar8.zeroVector).y;
					fVar22 = (pUVar8.zeroVector).z;
				}
				else {
					fVar20 = fVar20 / fVar17;
					fVar21 = fVar21 / fVar17;
					fVar22 = fVar22 / fVar17;
				}
				UVar30 = UnityEngine_Vector3.downVector;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar14 = Wardraft_Interaction_ItemPlacement.sweepHits;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				UVar28.y = UVar29.y + fVar19 * fVar21;
				UVar28.x = UVar29.x + fVar19 * fVar20;
				UVar28.z = UVar29.z + fVar19 * fVar22;
				point2.y = UVar29.y - fVar19 * fVar21;
				point2.x = UVar29.x - fVar19 * fVar20;
				point2.z = UVar29.z - fVar19 * fVar22;
				uVar5 = UnityEngine_Physics.CapsuleCastNonAlloc(UVar28,point2,fVar24 * fVar18,UVar30,pUVar14,range,mask,1);
				goto LAB_02873f00;
			}
			UnityEngine_Collider.get_bounds(&UStack_d8,c);
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar26 = (pUVar8.downVector).x;
			fVar18 = (pUVar8.downVector).y;
			fVar19 = (pUVar8.downVector).z;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar14 = Wardraft_Interaction_ItemPlacement.sweepHits;
			pUVar9 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar20 = (pUVar9.identityQuaternion).x;
			fVar21 = (pUVar9.identityQuaternion).y;
			fVar22 = (pUVar9.identityQuaternion).z;
			fVar24 = (pUVar9.identityQuaternion).w;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			if (this == null) goto LAB_02874560;
			UVar29 = UnityEngine_Transform.get_lossyScale(this);
			UVar30 = UnityEngine_BoxCollider.get_size(c);
			UVar28 = UnityEngine_BoxCollider.get_center(c);
			UVar28 = UnityEngine_Transform.TransformPoint(this,UVar28.x,UVar28.y,UVar28.z);
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar26 = (pUVar8.downVector).x;
			fVar18 = (pUVar8.downVector).y;
			fVar19 = (pUVar8.downVector).z;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar17 = ABS(UVar29.x) * UVar30.x * 0.5;
			pUVar14 = Wardraft_Interaction_ItemPlacement.sweepHits;
			fVar23 = ABS(UVar29.y) * UVar30.y * 0.5;
			fVar25 = ABS(UVar29.z) * UVar30.z * 0.5;
			UVar27 = UnityEngine_Transform.get_rotation(this);
			fVar24 = UVar27.w;
			fVar22 = UVar27.z;
			fVar21 = UVar27.y;
			fVar20 = UVar27.x;
			UStack_d8.m_Center.x = UVar28.x;
			UStack_d8.m_Center.y = UVar28.y;
			UStack_d8.m_Center.z = UVar28.z;
			UStack_d8.m_Extents.x = fVar17;
			UStack_d8.m_Extents.y = fVar23;
			UStack_d8.m_Extents.z = fVar25;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		UVar29.y = fVar18;
		UVar29.x = fVar26;
		UVar29.z = fVar19;
		UVar27.y = fVar21;
		UVar27.x = fVar20;
		UVar27.z = fVar22;
		UVar27.w = fVar24;
		UVar30.y = UStack_d8.m_Center.y;
		UVar30.x = UStack_d8.m_Center.x;
		UVar30.z = UStack_d8.m_Center.z;
		halfExtents.y = UStack_d8.m_Extents.y;
		halfExtents.x = UStack_d8.m_Extents.x;
		halfExtents.z = UStack_d8.m_Extents.z;
		uVar5 = UnityEngine_Physics.BoxCastNonAlloc(UVar30,halfExtents,UVar29,pUVar14,UVar27,range,mask,1);
		LAB_02873f00:
		if (0 < (int)uVar5) {
			uVar15 = 0;
			lVar16 = 0x20;
			do {
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar14 = Wardraft_Interaction_ItemPlacement.sweepHits;
				if (pUVar14 == null) goto LAB_02874560;
				if ((uint)pUVar14.Length <= uVar15) goto LAB_0287455c;
				puVar1 = (undefined8 *)((long)pUVar14.m_Items + lVar16 + -0x20);
				UStack_c0.m_Collider = *(int *)(puVar1 + 5);
				UStack_c0._8_8_ = puVar1[1];
				UStack_c0.m_Point._0_8_ = *puVar1;
				UStack_c0.m_Normal._4_8_ = puVar1[2];
				UStack_c0.m_UV.x = (float)puVar1[4];
				UStack_c0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
				UStack_c0.m_FaceID = (uint)puVar1[3];
				UStack_c0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
				if ((uint)pUVar14.Length <= uVar15) goto LAB_0287455c;
				*(undefined8 *)((long)puVar1 + 0x24) = 0;
				*(undefined8 *)((long)puVar1 + 0x1c) = 0;
				puVar1[1] = 0;
				*puVar1 = 0;
				puVar1[3] = 0;
				puVar1[2] = 0;
				x = UnityEngine_RaycastHit.get_collider(&UStack_c0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_00 = 0x0;
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar4) {
					c_00 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo);
					}
					bVar4 = Wardraft_Interaction_ItemPlacement.IsOwn(item,c_00,method_00);
					if (((!bVar4) && (fVar18 = UnityEngine_RaycastHit.get_distance(&UStack_c0), fVar18 < range)) && (range = UnityEngine_RaycastHit.get_distance(&UStack_c0), range <= 0.0)) {
						range = 0.0;
					}
				}
				uVar15 = uVar15 + 1;
				lVar16 = lVar16 + 0x2c;
			} while (uVar5 != uVar15);
		}
		return range;
	}

	private static bool GetOwnBounds(Grabbable item, out Bounds bounds)
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_Collider__o *pSVar5;
		ulong uVar6;
		UnityEngine_Collider_array *pUVar7;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *x_01;
		ulong uVar8;
		float fVar9;
		float fVar10;
		ulong uVar11;
		ulong uVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Bounds_o UStack_a8;
		UnityEngine_Bounds_o UStack_90;

		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Interaction_ItemPlacement.own;
		if (pSVar5 != null) {
			length = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar5._items,0,length);
			}
			(bounds.m_Center).x = 0.0;
			(bounds.m_Center).y = 0.0;
			*(undefined8 *)&(bounds.m_Center).z = 0;
			(bounds.m_Extents).y = 0.0;
			(bounds.m_Extents).z = 0.0;
			if (item != null) {
				x_00 = item.body;
				pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(item,false,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
				if (pSVar4 != null) {
					if (0 < (int)pSVar4.Length) {
						uVar8 = 0;
						uVar6 = pSVar4.Length & 0xffffffff;
						do {
							x_01 = pSVar4[uVar8];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(x_01,null);
							if (!bVar3) {
								if (x_01 == null) goto LAB_0286eb1c;
								bVar3 = UnityEngine_Collider.get_enabled(x_01);
								if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(x_01), !bVar3)) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
									if (bVar3) {
										x =  UnityEngine_Collider.get_attachedRigidbody(x_01);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar3 = UnityEngine_Object.op_Inequality(x,x_00);
										if (bVar3) goto LAB_0286eab8;
									}
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar5 = Wardraft_Interaction_ItemPlacement.own;
									if (pSVar5 == null) goto LAB_0286eb1c;
									if (pSVar5._size == 0) {
										UnityEngine_Collider.get_bounds(&UStack_a8,x_01);
										UStack_90.m_Extents.y = UStack_a8.m_Extents.y;
										UStack_90.m_Extents.z = UStack_a8.m_Extents.z;
										UStack_90.m_Center.z = UStack_a8.m_Center.z;
										UStack_90.m_Extents.x = UStack_a8.m_Extents.x;
										UStack_90.m_Center.x = UStack_a8.m_Center.x;
										UStack_90.m_Center.y = UStack_a8.m_Center.y;
										(bounds.m_Extents).y = UStack_a8.m_Extents.y;
										(bounds.m_Extents).z = UStack_a8.m_Extents.z;
										*(undefined8 *)&(bounds.m_Center).z = UStack_a8._8_8_;
										(bounds.m_Center).x = UStack_a8.m_Center.x;
										(bounds.m_Center).y = UStack_a8.m_Center.y;
									}
									else {
										UnityEngine_Collider.get_bounds(&UStack_90,x_01);
										fVar16 = (bounds.m_Center).z;
										fVar21 = (bounds.m_Extents).z;
										uVar14 = (bounds.m_Center).x;
										uVar15 = (bounds.m_Center).y;
										uVar17 = (bounds.m_Extents).x;
										uVar19 = (bounds.m_Extents).y;
										fVar24 = UStack_90.m_Center.z - UStack_90.m_Extents.z;
										fVar25 = fVar16 - fVar21;
										fVar22 = UStack_90.m_Center.x - UStack_90.m_Extents.x;
										fVar23 = UStack_90.m_Center.y - UStack_90.m_Extents.y;
										fVar16 = fVar16 + fVar21;
										fVar21 = UStack_90.m_Center.x + UStack_90.m_Extents.x;
										fVar9 = UStack_90.m_Center.y + UStack_90.m_Extents.y;
										uVar6 = CONCAT44(fVar9,fVar21);
										fVar10 = UStack_90.m_Center.z + UStack_90.m_Extents.z;
										if (fVar24 <= fVar25) {
											fVar25 = fVar24;
										}
										uVar11 = CONCAT44(fVar23,fVar22) ^ (CONCAT44(fVar23,fVar22) ^ CONCAT44((float)uVar15 - (float)uVar19,(float)uVar14 - (float)uVar17)) & CONCAT44(-(uint)((float)uVar15 - (float)uVar19 < fVar23), -(uint)((float)uVar14 - (float)uVar17 < fVar22));
										uVar12 = CONCAT44(fVar23,fVar22) ^ (CONCAT44(fVar23,fVar22) ^ CONCAT44((float)uVar15 + (float)uVar19,(float)uVar14 + (float)uVar17)) & CONCAT44(-(uint)(fVar23 < (float)uVar15 + (float)uVar19), -(uint)(fVar22 < (float)uVar14 + (float)uVar17));
										if (fVar16 <= fVar24) {
											fVar16 = fVar24;
										}
										fVar22 = (float)uVar11;
										fVar24 = (float)(uVar11 >> 0x20);
										fVar23 = ((float)uVar12 - fVar22) * 0.5;
										fVar13 = ((float)(uVar12 >> 0x20) - fVar24) * 0.5;
										fVar16 = (fVar16 - fVar25) * 0.5;
										fVar22 = fVar22 + fVar23;
										fVar24 = fVar24 + fVar13;
										fVar18 = fVar22 - fVar23;
										fVar20 = fVar24 - fVar13;
										uVar11 = CONCAT44(fVar20,fVar18);
										fVar23 = fVar23 + fVar22;
										fVar13 = fVar13 + fVar24;
										fVar22 = (fVar25 + fVar16) - fVar16;
										fVar16 = fVar16 + fVar25 + fVar16;
										uVar11 = uVar11 ^ (uVar11 ^ uVar6) & ~CONCAT44(-(uint)(fVar20 < fVar9),-(uint)(fVar18 < fVar21));
										uVar6 = uVar6 ^ (uVar6 ^ CONCAT44(fVar13,fVar23)) & CONCAT44(-(uint)(fVar9 < fVar13),-(uint)(fVar21 < fVar23));
										if (fVar10 <= fVar22) {
											fVar22 = fVar10;
										}
										if (fVar16 <= fVar10) {
											fVar16 = fVar10;
										}
										fVar9 = (float)uVar11;
										fVar10 = (float)(uVar11 >> 0x20);
										fVar25 = ((float)uVar6 - fVar9) * 0.5;
										fVar21 = ((float)(uVar6 >> 0x20) - fVar10) * 0.5;
										fVar16 = (fVar16 - fVar22) * 0.5;
										(bounds.m_Extents).x = fVar25;
										(bounds.m_Extents).y = fVar21;
										(bounds.m_Extents).z = fVar16;
										(bounds.m_Center).x = fVar9 + fVar25;
										(bounds.m_Center).y = fVar10 + fVar21;
										(bounds.m_Center).z = fVar22 + fVar16;
									}
									if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
									pSVar5 = Wardraft_Interaction_ItemPlacement.own;
									if (pSVar5 == null) goto LAB_0286eb1c;
									pUVar7 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pUVar7 == null) goto LAB_0286eb1c;
									uVar1 = pSVar5._size;
									if (uVar1 < (uint)pUVar7.Length) {
										pSVar5._size = uVar1 + 1;
										pUVar7[(int)uVar1] = x_01;
										func_0x026009b8(pUVar7.m_Items + (int)uVar1,x_01);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar5, x_01, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
		LAB_0286eab8:
							uVar1 = (uint)pSVar4.Length;
							uVar6 = (ulong)uVar1;
							uVar8 = uVar8 + 1;
						} while ((long)uVar8 < (long)(int)uVar1);
					}
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = Wardraft_Interaction_ItemPlacement.own;
					if (pSVar5 != null) {
						return 0 < pSVar5._size;
					}
				}
			}
		}
		LAB_0286eb1c:
		ThrowNullReferenceException();
	}

	private static bool IsOwn(Grabbable item, Collider c)
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Object_o *y;

		if (c != null) {
			pUVar3 =  UnityEngine_Collider.get_attachedRigidbody(c);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar3 =  UnityEngine_Collider.get_attachedRigidbody(c);
				if (item == null) goto LAB_0286ff88;
				y = item.body;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar3,y);
				if (bVar1) {
					return true;
				}
				pUVar4 = UnityEngine_Component.get_transform(c);
			}
			else {
				pUVar4 = UnityEngine_Component.get_transform(c);
				if (item == null) goto LAB_0286ff88;
			}
			pUVar5 = UnityEngine_Component.get_transform(item);
			if (pUVar4 != null) {
				if (pcRam0000000005e1b2f8 == (code *)0x0) {
					pcRam0000000005e1b2f8 = (code *)func_0x026009d0(&UNK_011661c1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				uVar2 = (*pcRam0000000005e1b2f8)(pUVar4,pUVar5);
				return (bool)uVar2;
			}
		}
		LAB_0286ff88:
		ThrowNullReferenceException();
	}

	private static bool Linecast(Vector3 from, Vector3 to, int mask, Grabbable item, out RaycastHit hit)
	{
		undefined8 *puVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *c;
		MethodInfo *method_00;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		long lVar6;
		float maxDistance;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o direction;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar8 = to.x - from.x;
		fVar7 = to.y - from.y;
		fVar9 = to.z - from.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		maxDistance = SQRT(fVar9 * fVar9 + fVar8 * fVar8 + fVar7 * fVar7);
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		if (maxDistance < 1e-05) {
			return false;
		}
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Interaction_ItemPlacement.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		direction.y = fVar7 / maxDistance;
		direction.x = fVar8 / maxDistance;
		direction.z = fVar9 / maxDistance;
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(from,direction,pUVar4,maxDistance,mask,1);
		if ((int)uVar3 < 1) {
			fVar7 = 3.4028235e+38;
		}
		else {
			uVar5 = 0;
			fVar7 = 3.4028235e+38;
			lVar6 = 0x20;
			do {
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Interaction_ItemPlacement.hits;
				puVar1 = (undefined8 *)((long)pUVar4.m_Items + lVar6 + -0x20);
				UStack_b0.m_Collider = *(int *)(puVar1 + 5);
				UStack_b0._8_8_ = puVar1[1];
				UStack_b0.m_Point._0_8_ = *puVar1;
				UStack_b0.m_Normal._4_8_ = puVar1[2];
				UStack_b0.m_UV.x = (float)puVar1[4];
				UStack_b0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
				UStack_b0.m_FaceID = (uint)puVar1[3];
				UStack_b0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
				x = UnityEngine_RaycastHit.get_collider(&UStack_b0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(item,null);
					if (bVar2) {
						c = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo);
						}
						bVar2 = Wardraft_Interaction_ItemPlacement.IsOwn(item,c,method_00);
						if (bVar2) goto LAB_028735f8;
					}
					fVar8 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
					if (fVar8 < fVar7) {
						fVar7 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
						*(undefined8 *)&(hit.m_Point).z = UStack_b0._8_8_;
						(hit.m_Point).x = UStack_b0.m_Point.x;
						(hit.m_Point).y = UStack_b0.m_Point.y;
						hit.m_FaceID = UStack_b0.m_FaceID;
						hit.m_Distance = UStack_b0.m_Distance;
						(hit.m_Normal).y = UStack_b0.m_Normal.y;
						(hit.m_Normal).z = UStack_b0.m_Normal.z;
						*(ulong *)&(hit.m_UV).y = CONCAT44(UStack_b0.m_Collider,UStack_b0.m_UV.y);
						hit.m_Distance = UStack_b0.m_Distance;
						(hit.m_UV).x = UStack_b0.m_UV.x;
					}
				}
		LAB_028735f8:
				uVar5 = uVar5 + 1;
				lVar6 = lVar6 + 0x2c;
			} while (uVar3 != uVar5);
		}
		return fVar7 < 3.4028235e+38;
	}

	private static bool Raycast(Vector3 from, Vector3 dir, float distance, int mask, Grabbable item, out RaycastHit best)
	{
		undefined8 *puVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *c;
		MethodInfo *method_00;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		long lVar6;
		float fVar7;
		float fVar8;
		UnityEngine_RaycastHit_o UStack_b0;

		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		*(undefined8 *)&(best.m_UV).y = 0;
		best.m_Distance = 0.0;
		(best.m_UV).x = 0.0;
		*(undefined8 *)&(best.m_Point).z = 0;
		(best.m_Point).x = 0.0;
		(best.m_Point).y = 0.0;
		best.m_FaceID = 0;
		best.m_Distance = 0.0;
		(best.m_Normal).y = 0.0;
		(best.m_Normal).z = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Interaction_ItemPlacement.hits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar3 = UnityEngine_Physics.RaycastNonAlloc(from,dir,pUVar4,distance,mask,1);
		if ((int)uVar3 < 1) {
			fVar8 = 3.4028235e+38;
		}
		else {
			uVar5 = 0;
			fVar8 = 3.4028235e+38;
			lVar6 = 0x20;
			do {
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = Wardraft_Interaction_ItemPlacement.hits;
				puVar1 = (undefined8 *)((long)pUVar4.m_Items + lVar6 + -0x20);
				UStack_b0.m_Collider = *(int *)(puVar1 + 5);
				UStack_b0._8_8_ = puVar1[1];
				UStack_b0.m_Point._0_8_ = *puVar1;
				UStack_b0.m_Normal._4_8_ = puVar1[2];
				UStack_b0.m_UV.x = (float)puVar1[4];
				UStack_b0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
				UStack_b0.m_FaceID = (uint)puVar1[3];
				UStack_b0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
				x = UnityEngine_RaycastHit.get_collider(&UStack_b0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(item,null);
					if (bVar2) {
						c = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo);
						}
						bVar2 = Wardraft_Interaction_ItemPlacement.IsOwn(item,c,method_00);
						if (bVar2) goto LAB_028735f8;
					}
					fVar7 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
					if (fVar7 < fVar8) {
						fVar8 = UnityEngine_RaycastHit.get_distance(&UStack_b0);
						*(undefined8 *)&(best.m_Point).z = UStack_b0._8_8_;
						(best.m_Point).x = UStack_b0.m_Point.x;
						(best.m_Point).y = UStack_b0.m_Point.y;
						best.m_FaceID = UStack_b0.m_FaceID;
						best.m_Distance = UStack_b0.m_Distance;
						(best.m_Normal).y = UStack_b0.m_Normal.y;
						(best.m_Normal).z = UStack_b0.m_Normal.z;
						*(ulong *)&(best.m_UV).y = CONCAT44(UStack_b0.m_Collider,UStack_b0.m_UV.y);
						best.m_Distance = UStack_b0.m_Distance;
						(best.m_UV).x = UStack_b0.m_UV.x;
					}
				}
		LAB_028735f8:
				uVar5 = uVar5 + 1;
				lVar6 = lVar6 + 0x2c;
			} while (uVar3 != uVar5);
		}
		return fVar8 < 3.4028235e+38;
	}

	private static bool LocalMeshCorners(Transform root, out List<Vector3> corners, out Bounds bounds)
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		Il2CppObject *this;
		bool bVar9;
		System_Collections_Generic_List_Vector3__o *pSVar10;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_Mesh_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		System_Collections_Generic_List_MeshFilter__o *pSVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Vector3_array *pUVar14;
		uint uVar15;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar21;
		ulong uVar20;
		float fVar22;
		undefined4 uVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		undefined4 uVar27;
		float fVar28;
		undefined4 uVar30;
		ulong uVar29;
		float fVar31;
		float fVar32;
		ulong uVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Quaternion_o UVar39;
		UnityEngine_Vector3_o point;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		pSVar10 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar10,Method_System_Collections_Generic_List<Vector3>__ctor__);
		*corners = pSVar10;
		func_0x026009b8(corners,pSVar10);
		(bounds.m_Center).x = 0.0;
		(bounds.m_Center).y = 0.0;
		*(undefined8 *)&(bounds.m_Center).z = 0;
		(bounds.m_Extents).y = 0.0;
		(bounds.m_Extents).z = 0.0;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar12 = Wardraft_Interaction_ItemPlacement.meshes;
		if (pSVar12 != null) {
			length = *(int *)(pSVar12 + 0x18);
			*(undefined4 *)(pSVar12 + 0x18) = 0;
			*(int *)(pSVar12 + 0x1c) = *(int *)(pSVar12 + 0x1c) + 1;
			if (0 < length) {
				System_Array.Clear(*(System_Array_o **)(pSVar12 + 0x10),0,length);
			}
			if (root != null) {
				UnityEngine_Component.GetComponentsInChildren<object>(root,false,  Wardraft_Interaction_ItemPlacement.meshes,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
				UVar39 = UnityEngine_Transform.get_rotation(root);
				UVar39 = UnityEngine_Quaternion.Inverse(UVar39);
				__this_00 =  Wardraft_Interaction_ItemPlacement.meshes;
				if (__this_00 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&fStack_d8,__this_00,  Method_System_Collections_Generic_List<MeshFilter>_GetEnumerator__);
					SStack_c0._version = (int)fStack_cc;
					SStack_c0._index = (int)fStack_d0;
					SStack_c0._list = CONCAT44(fStack_d4,fStack_d8);
					SStack_c0._current = CONCAT44(fStack_c4,fStack_c8);
					while (bVar9 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<MeshFilter>_MoveNext__), this = SStack_c0._current, bVar9) {
						pUVar11 =  UnityEngine_MeshFilter.get_sharedMesh(SStack_c0._current);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar9 = UnityEngine_Object.op_Equality(pUVar11,null);
						if (!bVar9) {
							pUVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Renderer>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar9 = UnityEngine_Object.op_Equality(pUVar11,null);
							if (!bVar9) {
								bVar9 = UnityEngine_Renderer.get_enabled(pUVar11);
								if (bVar9) {
									__this_01 = UnityEngine_MeshFilter.get_sharedMesh(this);
									UnityEngine_Mesh.get_bounds(&fStack_d8,__this_01);
									fVar8 = fStack_c4;
									fVar7 = fStack_c8;
									fVar6 = fStack_cc;
									fVar5 = fStack_d0;
									fVar4 = fStack_d4;
									fVar3 = fStack_d8;
									uVar15 = 0;
									fVar36 = -fStack_c8;
									fVar35 = -fStack_c4;
									fVar16 = -fStack_cc;
									do {
										fVar17 = fVar16;
										if ((uVar15 & 1) != 0) {
											fVar17 = fVar6;
										}
										fVar24 = fVar36;
										if ((uVar15 & 2) != 0) {
											fVar24 = fVar7;
										}
										fVar26 = fVar35;
										if ((uVar15 & 4) != 0) {
											fVar26 = fVar8;
										}
										__this_02 = UnityEngine_Component.get_transform(this);
										UVar37 = UnityEngine_Transform.TransformPoint(__this_02,fVar3 + fVar17,fVar4 + fVar24,fVar5 + fVar26);
										UVar38 = UnityEngine_Transform.get_position(root);
										point.x = UVar37.x - UVar38.x;
										point.y = UVar37.y - UVar38.y;
										point.z = UVar37.z - UVar38.z;
										UVar37 = UnityEngine_Quaternion.op_Multiply(UVar39,point);
										fVar26 = UVar37.z;
										fVar24 = UVar37.y;
										fVar17 = UVar37.x;
										uVar33 = UVar37._0_8_;
										if ((*corners)._size == 0) {
											pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar19 = (pUVar13.zeroVector).x;
											uVar23 = (pUVar13.zeroVector).y;
											fVar34 = (pUVar13.zeroVector).z;
											(bounds.m_Center).x = fVar17;
											(bounds.m_Center).y = fVar24;
											(bounds.m_Center).z = fVar26;
											(bounds.m_Extents).x = (float)uVar19 * 0.5;
											(bounds.m_Extents).y = (float)uVar23 * 0.5;
											(bounds.m_Extents).z = fVar34 * 0.5;
										}
										else {
											uVar18 = (bounds.m_Center).x;
											uVar21 = (bounds.m_Center).y;
											fVar25 = (bounds.m_Center).z;
											uVar27 = (bounds.m_Extents).x;
											uVar30 = (bounds.m_Extents).y;
											fVar32 = (bounds.m_Extents).z;
											fVar34 = fVar25 - fVar32;
											uVar20 = CONCAT44((float)uVar21 + (float)uVar30,(float)uVar18 + (float)uVar27);
											fVar25 = fVar25 + fVar32;
											uVar29 = uVar33 ^ (uVar33 ^ CONCAT44((float)uVar21 - (float)uVar30, (float)uVar18 - (float)uVar27)) & CONCAT44(-(uint)((float)uVar21 - (float)uVar30 < fVar24), -(uint)((float)uVar18 - (float)uVar27 < fVar17));
											if (fVar26 <= fVar34) {
												fVar34 = fVar26;
											}
											uVar20 = uVar20 ^ (uVar20 ^ uVar33) & ~CONCAT44(-(uint)(fVar24 < (float)uVar21 + (float)uVar30), -(uint)(fVar17 < (float)uVar18 + (float)uVar27));
											if (fVar25 <= fVar26) {
												fVar25 = fVar26;
											}
											fVar28 = (float)uVar29;
											fVar31 = (float)(uVar29 >> 0x20);
											fVar32 = ((float)uVar20 - fVar28) * 0.5;
											fVar22 = ((float)(uVar20 >> 0x20) - fVar31) * 0.5;
											fVar25 = (fVar25 - fVar34) * 0.5;
											(bounds.m_Extents).x = fVar32;
											(bounds.m_Extents).y = fVar22;
											(bounds.m_Extents).z = fVar25;
											(bounds.m_Center).x = fVar28 + fVar32;
											(bounds.m_Center).y = fVar31 + fVar22;
											(bounds.m_Center).z = fVar34 + fVar25;
										}
										pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pSVar10 = *corners;
										pUVar14 = pSVar10._items;
										pSVar10._version = pSVar10._version + 1;
										uVar1 = pSVar10._size;
										if (uVar1 < (uint)pUVar14.Length) {
											pSVar10._size = uVar1 + 1;
											pUVar14[(int)uVar1].x = fVar17;
											pUVar14[(int)uVar1].y = fVar24;
											pUVar14[(int)uVar1].z = fVar26;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar10,UVar37, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										uVar15 = uVar15 + 1;
									} while (uVar15 != 8);
								}
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<MeshFilter>_Dispose__);
					if (*corners != null) {
						return 0 < (*corners)._size;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Collider_array *pUVar4;
		Wardraft_Interaction_ItemPlacement_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
		Wardraft_Interaction_ItemPlacement.overlap = pUVar4;
		pWVar5 = Wardraft_Interaction_ItemPlacement_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

