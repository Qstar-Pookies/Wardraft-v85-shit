// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public struct FireSelector.Position // TypeDefIndex: 101
{
	// Fields
	public SelectorMode mode; // 0x0
	[Tooltip("Lever local rotation in this position (degrees).")]
	public Vector3 leverRotation; // 0x4
	[Tooltip("Lever local offset in this position (meters, e.g. a push-button safety).")]
	public Vector3 leverOffset; // 0x10
}

// Namespace: Wardraft.Weapons
public class FireSelector : MonoBehaviour // TypeDefIndex: 102
{
	// Fields
	[SerializeField]
	[Tooltip("The lever / button model that moves (optional).")]
	private Transform lever; // 0x20
	[SerializeField]
	private FireSelector.Position[] positions; // 0x28
	[Tooltip("Position the gun spawns in (index into Positions). A Safe entry is never used (v39 C1).")]
	[SerializeField]
	private int startIndex; // 0x30
	[SerializeField]
	[Tooltip("How fast the lever swings to its new position (per second, 0..1 of the way).")]
	private float leverSpeed; // 0x34
	[CompilerGenerated]
	private int <Index>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <SpawnIndex>k__BackingField; // 0x3C
	[CompilerGenerated]
	private Action<bool> Changed; // 0x40
	private Quaternion leverRestRotation; // 0x48
	private Vector3 leverRestPosition; // 0x58
	private float leverBlend; // 0x64
	private int shownFrom; // 0x68
	private bool init; // 0x6C

	// Properties
	public int Index { get; set; }
	public int Count { get; }
	public SelectorMode Mode { get; }
	public bool IsSafe { get; }
	public Transform Lever { get; }
	public int SpawnIndex { get; set; }
	public int FiringPositions { get; }
	public bool AtSpawn { get; }

	// Methods

	[CompilerGenerated]
	public int get_Index()
	{
		return this._Index_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Index(int value)
	{
		this._Index_k__BackingField = value;
		return;
	}

	public int get_Count()
	{
		if (this.positions != null) {
			return (int)this.positions.Length;
		}
		return 0;
	}

	public SelectorMode get_Mode()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		Wardraft_Weapons_FireSelector_Position_array *pWVar5;

		pWVar5 = this.positions;
		if (pWVar5 != null) {
			uVar3 = (uint)pWVar5.Length;
			if (0 < (int)uVar3) {
				uVar4 = this._Index_k__BackingField;
				uVar1 = uVar4;
				if ((int)uVar3 <= (int)uVar4) {
					uVar1 = uVar3 - 1;
				}
				uVar2 = 0;
				if (-1 < (int)uVar4) {
					uVar2 = uVar1;
				}
				if (uVar2 < uVar3) {
					return pWVar5[(int)uVar2].mode;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 1;
	}

	public bool get_IsSafe()
	{
		return false;
	}

	public Transform get_Lever()
	{
		return this.lever;
	}

	[CompilerGenerated]
	public int get_SpawnIndex()
	{
		return this._SpawnIndex_k__BackingField;
	}

	[CompilerGenerated]
	private void set_SpawnIndex(int value)
	{
		this._SpawnIndex_k__BackingField = value;
		return;
	}

	public int get_FiringPositions()
	{
		int iVar1;
		Wardraft_Weapons_FireSelector_Position_array *pWVar2;
		ulong uVar3;
		Wardraft_Weapons_FireSelector_Position_o *pWVar4;

		pWVar2 = this.positions;
		if (pWVar2 == null) {
			iVar1 = 0;
		}
		else {
			iVar1 = 0;
			uVar3 = 0xffffffffffffffff;
			pWVar4 = pWVar2.m_Items;
			do {
				uVar3 = uVar3 + 1;
				if ((long)(int)pWVar2.Length <= (long)uVar3) {
					return iVar1;
				}
				if (pWVar4.mode != 0) {
					iVar1 = iVar1 + 1;
				}
				pWVar4 = pWVar4 + 1;
			} while (pWVar2 != null);
		}
		return iVar1;
	}

	public bool get_AtSpawn()
	{
		return this._Index_k__BackingField == this._SpawnIndex_k__BackingField;
	}

	[CompilerGenerated]
	public void add_Changed(Action<bool> value)
	{
		System_Action_bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__o *pSVar5;
		System_Action_bool__o *a;

		a = this.Changed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Changed,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Changed(Action<bool> value)
	{
		System_Action_bool__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_bool__o *pSVar5;
		System_Action_bool__o *source;

		source = this.Changed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<bool>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<bool>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.Changed,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	private void Awake()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector3_o *pUVar5;
		UnityEngine_Vector3_o *pUVar6;
		bool bVar7;
		int iVar8;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar9;
		uint uVar10;
		Wardraft_Weapons_FireSelector_Position_array *pWVar11;
		UnityEngine_Transform_o *pUVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o b;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;

		if (this.init == false) {
			uVar3 = this.startIndex;
			this.init = true;
			uVar10 = 0;
			if (this.positions != null) {
				uVar10 = (int)this.positions.Length - 1;
				uVar10 = uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU);
			}
			if ((int)uVar3 <= (int)uVar10) {
				uVar10 = uVar3;
			}
			uVar2 = 0;
			if (-1 < (int)uVar3) {
				uVar2 = uVar10;
			}
			iVar8 = Wardraft_Weapons_FireSelector.FiringIndexNear(this,uVar2,in_x2);
			this._Index_k__BackingField = iVar8;
			this._SpawnIndex_k__BackingField = iVar8;
			this.shownFrom = iVar8;
			pUVar12 = this.lever;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar7) {
				if (this.lever != null) {
					UVar21 = UnityEngine_Transform.get_localRotation(this.lever);
					fVar19 = UVar21.w;
					fVar16 = UVar21.z;
					fVar15 = UVar21.y;
					fVar14 = UVar21.x;
					pWVar11 = this.positions;
					if ((pWVar11 == null) || ((int)pWVar11.Length < 1)) {
						pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar5 = &pUVar9.zeroVector;
						pUVar6 = &pUVar9.zeroVector;
					}
					else {
						pUVar9 = (UnityEngine_Vector3_StaticFields *)&pWVar11[0].leverRotation;
						pUVar5 = &pWVar11[0].leverRotation;
						pUVar6 = &pWVar11[0].leverRotation;
					}
					UVar22.x = (pUVar9.zeroVector).x * 0.017453292;
					UVar22.y = pUVar5.y * 0.017453292;
					UVar22.z = pUVar6.z * 0.017453292;
					UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar22);
					UVar21 = UnityEngine_Quaternion.Inverse(UVar21);
					fVar20 = UVar21.w;
					fVar18 = UVar21.z;
					fVar17 = UVar21.y;
					fVar13 = UVar21.x;
					pUVar12 = this.lever;
					(this.leverRestRotation).x = (fVar15 * fVar18 + fVar19 * fVar13 + fVar14 * fVar20) - fVar16 * fVar17;
					(this.leverRestRotation).y = (fVar16 * fVar13 + fVar19 * fVar17 + fVar15 * fVar20) - fVar14 * fVar18;
					(this.leverRestRotation).z = (fVar14 * fVar17 + fVar19 * fVar18 + fVar16 * fVar20) - fVar15 * fVar13;
					(this.leverRestRotation).w = ((fVar19 * fVar20 - fVar14 * fVar13) - fVar15 * fVar17) - fVar16 * fVar18;
					if (pUVar12 != null) {
						UVar22 = UnityEngine_Transform.get_localPosition(pUVar12);
						pWVar11 = this.positions;
						if ((pWVar11 == null) || ((int)pWVar11.Length < 1)) {
							pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar5 = &pUVar9.zeroVector;
							pUVar6 = &pUVar9.zeroVector;
						}
						else {
							pUVar9 = (UnityEngine_Vector3_StaticFields *)&pWVar11[0].leverOffset;
							pUVar5 = &pWVar11[0].leverOffset;
							pUVar6 = &pWVar11[0].leverOffset;
						}
						fVar14 = pUVar6.z;
						fVar15 = pUVar5.y;
						uVar10 = this._Index_k__BackingField;
						(this.leverRestPosition).x = UVar22.x - (pUVar9.zeroVector).x;
						(this.leverRestPosition).y = UVar22.y - fVar15;
						(this.leverRestPosition).z = UVar22.z - fVar14;
						pUVar12 = this.lever;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Equality(pUVar12,null);
						if (((!bVar7) && (pWVar11 = this.positions, pWVar11 != null)) && (uVar3 = (uint)pWVar11.Length, uVar3 != 0)) {
							uVar4 = uVar3 - 1;
							uVar2 = uVar4;
							if ((int)uVar10 <= (int)uVar4) {
								uVar2 = uVar10;
							}
							uVar1 = 0;
							if (-1 < (int)uVar10) {
								uVar1 = uVar2;
							}
							if (uVar1 < uVar3) {
								if ((int)uVar10 <= (int)uVar4) {
									uVar4 = uVar10;
								}
								uVar2 = 0;
								if (-1 < (int)uVar10) {
									uVar2 = uVar4;
								}
								if (uVar2 < uVar3) {
									fVar14 = (this.leverRestRotation).z;
									fVar18 = (this.leverRestRotation).w;
									pUVar12 = this.lever;
									fVar17 = (this.leverRestRotation).x;
									fVar20 = (this.leverRestRotation).y;
									fVar15 = pWVar11[(int)uVar2].leverRotation.x;
									fVar16 = pWVar11[(int)uVar2].leverRotation.y;
									fVar19 = pWVar11[(int)uVar2].leverRotation.z;
									euler.x = pWVar11[(int)uVar1].leverRotation.x * 0.017453292;
									euler.y = pWVar11[(int)uVar1].leverRotation.y * 0.017453292;
									euler.z = pWVar11[(int)uVar1].leverRotation.z * 0.017453292;
									UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
									euler_00.x = fVar15 * 0.017453292;
									euler_00.y = fVar16 * 0.017453292;
									euler_00.z = fVar19 * 0.017453292;
									b = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
									UVar21 = UnityEngine_Quaternion.Slerp(UVar21,b,1.0);
									fVar13 = UVar21.w;
									fVar19 = UVar21.z;
									fVar16 = UVar21.y;
									fVar15 = UVar21.x;
									if (pUVar12 != null) {
										UVar21.w = ((fVar18 * fVar13 - fVar17 * fVar15) - fVar20 * fVar16) - fVar14 * fVar19;
										UVar21.z = (fVar17 * fVar16 + fVar18 * fVar19 + fVar14 * fVar13) - fVar20 * fVar15;
										UVar21.y = (fVar14 * fVar15 + fVar18 * fVar16 + fVar20 * fVar13) - fVar17 * fVar19;
										UVar21.x = (fVar20 * fVar19 + fVar18 * fVar15 + fVar17 * fVar13) - fVar14 * fVar16;
										UnityEngine_Transform.set_localRotation(pUVar12,UVar21);
										pUVar12 = this.lever;
										if (pUVar12 != null) {
											if (pcRam0000000005e1b338 == (code *)0x0) {
												pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
											}
											(*pcRam0000000005e1b338)(pUVar12,&stack0xffffffffffffffd0);
											return;
										}
									}
									ThrowNullReferenceException();
								}
							}
							ThrowIndexOutOfRangeException();
						}
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Init()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector3_o *pUVar5;
		UnityEngine_Vector3_o *pUVar6;
		bool bVar7;
		int iVar8;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar9;
		uint uVar10;
		Wardraft_Weapons_FireSelector_Position_array *pWVar11;
		UnityEngine_Transform_o *pUVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Quaternion_o UVar22;
		UnityEngine_Quaternion_o b;

		if (this.init == false) {
			uVar3 = this.startIndex;
			this.init = true;
			uVar10 = 0;
			if (this.positions != null) {
				uVar10 = (int)this.positions.Length - 1;
				uVar10 = uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU);
			}
			if ((int)uVar3 <= (int)uVar10) {
				uVar10 = uVar3;
			}
			uVar2 = 0;
			if (-1 < (int)uVar3) {
				uVar2 = uVar10;
			}
			iVar8 = Wardraft_Weapons_FireSelector.FiringIndexNear(this,uVar2,in_x2);
			this._Index_k__BackingField = iVar8;
			this._SpawnIndex_k__BackingField = iVar8;
			this.shownFrom = iVar8;
			pUVar12 = this.lever;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar7) {
				if (this.lever != null) {
					UVar22 = UnityEngine_Transform.get_localRotation(this.lever);
					fVar19 = UVar22.w;
					fVar16 = UVar22.z;
					fVar15 = UVar22.y;
					fVar14 = UVar22.x;
					pWVar11 = this.positions;
					if ((pWVar11 == null) || ((int)pWVar11.Length < 1)) {
						pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar5 = &pUVar9.zeroVector;
						pUVar6 = &pUVar9.zeroVector;
					}
					else {
						pUVar9 = (UnityEngine_Vector3_StaticFields *)&pWVar11[0].leverRotation;
						pUVar5 = &pWVar11[0].leverRotation;
						pUVar6 = &pWVar11[0].leverRotation;
					}
					UVar21.x = (pUVar9.zeroVector).x * 0.017453292;
					UVar21.y = pUVar5.y * 0.017453292;
					UVar21.z = pUVar6.z * 0.017453292;
					UVar22 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar21);
					UVar22 = UnityEngine_Quaternion.Inverse(UVar22);
					fVar20 = UVar22.w;
					fVar18 = UVar22.z;
					fVar17 = UVar22.y;
					fVar13 = UVar22.x;
					pUVar12 = this.lever;
					(this.leverRestRotation).x = (fVar15 * fVar18 + fVar19 * fVar13 + fVar14 * fVar20) - fVar16 * fVar17;
					(this.leverRestRotation).y = (fVar16 * fVar13 + fVar19 * fVar17 + fVar15 * fVar20) - fVar14 * fVar18;
					(this.leverRestRotation).z = (fVar14 * fVar17 + fVar19 * fVar18 + fVar16 * fVar20) - fVar15 * fVar13;
					(this.leverRestRotation).w = ((fVar19 * fVar20 - fVar14 * fVar13) - fVar15 * fVar17) - fVar16 * fVar18;
					if (pUVar12 != null) {
						UVar21 = UnityEngine_Transform.get_localPosition(pUVar12);
						pWVar11 = this.positions;
						if ((pWVar11 == null) || ((int)pWVar11.Length < 1)) {
							pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
							pUVar5 = &pUVar9.zeroVector;
							pUVar6 = &pUVar9.zeroVector;
						}
						else {
							pUVar9 = (UnityEngine_Vector3_StaticFields *)&pWVar11[0].leverOffset;
							pUVar5 = &pWVar11[0].leverOffset;
							pUVar6 = &pWVar11[0].leverOffset;
						}
						fVar14 = pUVar6.z;
						fVar15 = pUVar5.y;
						uVar10 = this._Index_k__BackingField;
						(this.leverRestPosition).x = UVar21.x - (pUVar9.zeroVector).x;
						(this.leverRestPosition).y = UVar21.y - fVar15;
						(this.leverRestPosition).z = UVar21.z - fVar14;
						pUVar12 = this.lever;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Equality(pUVar12,null);
						if (((!bVar7) && (pWVar11 = this.positions, pWVar11 != null)) && (uVar3 = (uint)pWVar11.Length, uVar3 != 0)) {
							uVar4 = uVar3 - 1;
							uVar2 = uVar4;
							if ((int)uVar10 <= (int)uVar4) {
								uVar2 = uVar10;
							}
							uVar1 = 0;
							if (-1 < (int)uVar10) {
								uVar1 = uVar2;
							}
							if (uVar1 < uVar3) {
								if ((int)uVar10 <= (int)uVar4) {
									uVar4 = uVar10;
								}
								uVar2 = 0;
								if (-1 < (int)uVar10) {
									uVar2 = uVar4;
								}
								if (uVar2 < uVar3) {
									fVar14 = (this.leverRestRotation).z;
									fVar18 = (this.leverRestRotation).w;
									pUVar12 = this.lever;
									fVar17 = (this.leverRestRotation).x;
									fVar20 = (this.leverRestRotation).y;
									fVar15 = pWVar11[(int)uVar2].leverRotation.x;
									fVar16 = pWVar11[(int)uVar2].leverRotation.y;
									fVar19 = pWVar11[(int)uVar2].leverRotation.z;
									euler.x = pWVar11[(int)uVar1].leverRotation.x * 0.017453292;
									euler.y = pWVar11[(int)uVar1].leverRotation.y * 0.017453292;
									euler.z = pWVar11[(int)uVar1].leverRotation.z * 0.017453292;
									UVar22 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
									euler_00.x = fVar15 * 0.017453292;
									euler_00.y = fVar16 * 0.017453292;
									euler_00.z = fVar19 * 0.017453292;
									b = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
									UVar22 = UnityEngine_Quaternion.Slerp(UVar22,b,1.0);
									fVar13 = UVar22.w;
									fVar19 = UVar22.z;
									fVar16 = UVar22.y;
									fVar15 = UVar22.x;
									if (pUVar12 != null) {
										UVar22.w = ((fVar18 * fVar13 - fVar17 * fVar15) - fVar20 * fVar16) - fVar14 * fVar19;
										UVar22.z = (fVar17 * fVar16 + fVar18 * fVar19 + fVar14 * fVar13) - fVar20 * fVar15;
										UVar22.y = (fVar14 * fVar15 + fVar18 * fVar16 + fVar20 * fVar13) - fVar17 * fVar19;
										UVar22.x = (fVar20 * fVar19 + fVar18 * fVar15 + fVar17 * fVar13) - fVar14 * fVar16;
										UnityEngine_Transform.set_localRotation(pUVar12,UVar22);
										pUVar12 = this.lever;
										if (pUVar12 != null) {
											if (pcRam0000000005e1b338 == (code *)0x0) {
												pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
											}
											(*pcRam0000000005e1b338)(pUVar12,&stack0xffffffffffffffd0);
											return;
										}
									}
									ThrowNullReferenceException();
								}
							}
							ThrowIndexOutOfRangeException();
						}
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private bool IsFiring(int i)
	{
		bool bVar1;
		Wardraft_Weapons_FireSelector_Position_array *pWVar2;

		if (((i < 0) || (pWVar2 = this.positions, pWVar2 == null)) || ((int)pWVar2.Length <= i)) {
			bVar1 = false;
		}
		else {
			bVar1 = pWVar2[(uint)i].mode != 0;
		}
		return bVar1;
	}

	private int FiringIndexNear(int i)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_FireSelector_Position_array *pWVar3;
		uint uVar4;
		int iVar5;
		int iVar6;

		bVar1 = Wardraft_Weapons_FireSelector.IsFiring(this,i,method);
		pWVar3 = this.positions;
		if (bVar1) {
			if (pWVar3 == null) {
		LAB_026ce9a4:
				uVar4 = 0;
				goto joined_r0x026ce984;
			}
		}
		else {
			if (pWVar3 == null) goto LAB_026ce9a4;
			iVar2 = (int)pWVar3.Length;
			if (iVar2 != 0) {
				if (1 < iVar2) {
					iVar5 = 1;
					iVar6 = -1;
					do {
						bVar1 = Wardraft_Weapons_FireSelector.IsFiring(this,i + iVar5,method);
						if (bVar1) {
							return i + iVar5;
						}
						bVar1 = Wardraft_Weapons_FireSelector.IsFiring(this,i + iVar6,method);
						if (bVar1) {
							return i + iVar6;
						}
						if (this.positions == null) {
							uVar4 = 0xffffffff;
							goto joined_r0x026ce984;
						}
						iVar5 = iVar5 + 1;
						iVar6 = iVar6 + -1;
						iVar2 = (int)this.positions.Length;
					} while (iVar5 < iVar2);
				}
				uVar4 = iVar2 - 1;
				goto joined_r0x026ce984;
			}
		}
		uVar4 = (int)pWVar3.Length - 1;
		uVar4 = uVar4 & ((int)uVar4 >> 0x1f ^ 0xffffffffU);
		joined_r0x026ce984:
		if (i < 0) {
			uVar4 = 0;
		}
		else if (i <= (int)uVar4) {
			uVar4 = i;
		}
		return uVar4;
	}

	public bool Step(int flick)
	{
		int iVar1;
		bool bVar2;
		int i;
		Wardraft_Weapons_FireSelector_Position_array *pWVar3;
		System_Action_bool__o *pSVar4;

		Wardraft_Weapons_FireSelector.Init(this,(ulong)(uint)flick);
		if (((flick != 0) && (this.positions != null)) && (1 < (int)this.positions.Length)) {
			i = this._Index_k__BackingField;
			iVar1 = 1;
			if (-1 < flick) {
				iVar1 = -1;
			}
			do {
				i = iVar1 + i;
				if (i < 0) {
					return false;
				}
				pWVar3 = this.positions;
				if (pWVar3 == null) {
					return false;
				}
				if ((int)pWVar3.Length <= i) goto LAB_026ced50;
				bVar2 = Wardraft_Weapons_FireSelector.IsFiring(this,i,method);
			} while (!bVar2);
			pWVar3 = this.positions;
			if (pWVar3 != null) {
		LAB_026ced50:
				if ((i < (int)pWVar3.Length) && (iVar1 = this._Index_k__BackingField, iVar1 != i)) {
					pSVar4 = this.Changed;
					this._Index_k__BackingField = i;
					this.leverBlend = 0.0;
					this.shownFrom = iVar1;
					if (pSVar4 == null) {
						return true;
					}
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,1,pSVar4.method);
					return true;
				}
			}
		}
		return false;
	}

	public void SetFromNetwork(int index, bool effects)
	{
		bool bVar1;
		MethodInfo *method_00;
		uint uVar2;
		System_Action_bool__o *pSVar3;
		uint i;

		method_00 = (ulong)effects;
		Wardraft_Weapons_FireSelector.Init(this,(ulong)(uint)index);
		uVar2 = 0;
		if (this.positions != null) {
			uVar2 = (int)this.positions.Length - 1;
			uVar2 = uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU);
		}
		if (index <= (int)uVar2) {
			uVar2 = index;
		}
		i = 0;
		if (-1 < index) {
			i = uVar2;
		}
		bVar1 = Wardraft_Weapons_FireSelector.IsFiring(this,i,method_00);
		if (!bVar1) {
			i = this._SpawnIndex_k__BackingField;
		}
		uVar2 = this._Index_k__BackingField;
		if (i != uVar2) {
			this._Index_k__BackingField = i;
			this.leverBlend = 0.0;
			this.shownFrom = uVar2;
			if ((effects) && (pSVar3 = this.Changed, pSVar3 != null)) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,0,pSVar3.method);
				return;
			}
		}
		return;
	}

	public bool ResetToSpawn()
	{
		int iVar1;
		int iVar2;

		Wardraft_Weapons_FireSelector.Init(this,method);
		iVar1 = this._Index_k__BackingField;
		iVar2 = this._SpawnIndex_k__BackingField;
		if (iVar1 != iVar2) {
			this._Index_k__BackingField = iVar2;
			this.leverBlend = 0.0;
			this.shownFrom = iVar1;
		}
		return iVar1 != iVar2;
	}

	public bool TrySetMode(SelectorMode mode)
	{
		int iVar1;
		uint uVar2;
		Wardraft_Weapons_FireSelector_Position_array *pWVar3;
		Wardraft_Weapons_FireSelector_Position_o *pWVar4;

		Wardraft_Weapons_FireSelector.Init(this,(ulong)mode);
		if ((mode != 0) && (pWVar3 = this.positions, pWVar3 != null)) {
			uVar2 = 0;
			pWVar4 = pWVar3.m_Items;
			do {
				if ((int)pWVar3.Length <= (int)uVar2) {
					return false;
				}
				if (pWVar4.mode == mode) {
					iVar1 = this._Index_k__BackingField;
					this._Index_k__BackingField = uVar2;
					this.leverBlend = 0.0;
					this.shownFrom = iVar1;
					return true;
				}
				uVar2 = uVar2 + 1;
				pWVar4 = pWVar4 + 1;
			} while (pWVar3 != null);
		}
		return false;
	}

	private void MoveTo(int index)
	{
		int iVar1;

		iVar1 = this._Index_k__BackingField;
		this._Index_k__BackingField = index;
		this.leverBlend = 0.0;
		this.shownFrom = iVar1;
		return;
	}

	private void Update()
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		bool bVar7;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_FireSelector_Position_array *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Quaternion_o UVar18;
		UnityEngine_Quaternion_o b;

		pUVar9 = this.lever;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar7 = UnityEngine_Object.op_Equality(pUVar9,null);
		if ((bVar7) || (fVar11 = this.leverBlend, 1.0 <= fVar11)) {
			return;
		}
		fVar12 = this.leverSpeed;
		fVar10 = UnityEngine_Time.get_deltaTime();
		fVar11 = fVar11 + fVar12 * fVar10;
		if (1.0 < fVar11) {
			fVar11 = 1.0;
		}
		uVar4 = this.shownFrom;
		uVar5 = this._Index_k__BackingField;
		this.leverBlend = fVar11;
		pUVar9 = this.lever;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (((bVar7) || (pWVar8 = this.positions, pWVar8 == null)) || (uVar3 = (uint)pWVar8.Length, uVar3 == 0)) {
			return;
		}
		uVar6 = uVar3 - 1;
		uVar1 = uVar6;
		if ((int)uVar4 <= (int)uVar6) {
			uVar1 = uVar4;
		}
		uVar2 = 0;
		if (-1 < (int)uVar4) {
			uVar2 = uVar1;
		}
		if (uVar2 < uVar3) {
			if ((int)uVar5 <= (int)uVar6) {
				uVar6 = uVar5;
			}
			uVar4 = 0;
			if (-1 < (int)uVar5) {
				uVar4 = uVar6;
			}
			if (uVar4 < uVar3) {
				fVar10 = (this.leverRestRotation).z;
				fVar15 = (this.leverRestRotation).w;
				pUVar9 = this.lever;
				fVar14 = (this.leverRestRotation).x;
				fVar17 = (this.leverRestRotation).y;
				fVar12 = pWVar8[(int)uVar4].leverRotation.x;
				fVar13 = pWVar8[(int)uVar4].leverRotation.y;
				fVar16 = pWVar8[(int)uVar4].leverRotation.z;
				euler.x = pWVar8[(int)uVar2].leverRotation.x * 0.017453292;
				euler.y = pWVar8[(int)uVar2].leverRotation.y * 0.017453292;
				euler.z = pWVar8[(int)uVar2].leverRotation.z * 0.017453292;
				UVar18 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
				euler_00.x = fVar12 * 0.017453292;
				euler_00.y = fVar13 * 0.017453292;
				euler_00.z = fVar16 * 0.017453292;
				b = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
				UVar18 = UnityEngine_Quaternion.Slerp(UVar18,b,1.0 - (1.0 - fVar11) * (1.0 - fVar11));
				fVar16 = UVar18.w;
				fVar13 = UVar18.z;
				fVar12 = UVar18.y;
				fVar11 = UVar18.x;
				if (pUVar9 != null) {
					UVar18.w = ((fVar15 * fVar16 - fVar14 * fVar11) - fVar17 * fVar12) - fVar10 * fVar13;
					UVar18.z = (fVar14 * fVar12 + fVar15 * fVar13 + fVar10 * fVar16) - fVar17 * fVar11;
					UVar18.y = (fVar10 * fVar11 + fVar15 * fVar12 + fVar17 * fVar16) - fVar14 * fVar13;
					UVar18.x = (fVar17 * fVar13 + fVar15 * fVar11 + fVar14 * fVar16) - fVar10 * fVar12;
					UnityEngine_Transform.set_localRotation(pUVar9,UVar18);
					pUVar9 = this.lever;
					if (pUVar9 != null) {
						if (pcRam0000000005e1b338 == (code *)0x0) {
							pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b338)(pUVar9,&stack0xffffffffffffffd0);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void ApplyLever(int from, int to, float t)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		bool bVar5;
		Wardraft_Weapons_FireSelector_Position_array *pWVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Quaternion_o UVar16;
		UnityEngine_Quaternion_o b;

		pUVar7 = this.lever;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (((!bVar5) && (pWVar6 = this.positions, pWVar6 != null)) && (uVar3 = (uint)pWVar6.Length, uVar3 != 0)) {
			uVar4 = uVar3 - 1;
			uVar2 = uVar4;
			if (from <= (int)uVar4) {
				uVar2 = from;
			}
			uVar1 = 0;
			if (-1 < from) {
				uVar1 = uVar2;
			}
			if (uVar1 < uVar3) {
				if (to <= (int)uVar4) {
					uVar4 = to;
				}
				uVar2 = 0;
				if (-1 < to) {
					uVar2 = uVar4;
				}
				if (uVar2 < uVar3) {
					fVar8 = (this.leverRestRotation).z;
					fVar13 = (this.leverRestRotation).w;
					pUVar7 = this.lever;
					fVar12 = (this.leverRestRotation).x;
					fVar15 = (this.leverRestRotation).y;
					fVar10 = pWVar6[(int)uVar2].leverRotation.x;
					fVar11 = pWVar6[(int)uVar2].leverRotation.y;
					fVar14 = pWVar6[(int)uVar2].leverRotation.z;
					euler.x = pWVar6[(int)uVar1].leverRotation.x * 0.017453292;
					euler.y = pWVar6[(int)uVar1].leverRotation.y * 0.017453292;
					euler.z = pWVar6[(int)uVar1].leverRotation.z * 0.017453292;
					UVar16 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
					euler_00.x = fVar10 * 0.017453292;
					euler_00.y = fVar11 * 0.017453292;
					euler_00.z = fVar14 * 0.017453292;
					b = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
					UVar16 = UnityEngine_Quaternion.Slerp(UVar16,b,1.0 - (1.0 - t) * (1.0 - t));
					fVar9 = UVar16.w;
					fVar14 = UVar16.z;
					fVar11 = UVar16.y;
					fVar10 = UVar16.x;
					if (pUVar7 != null) {
						UVar16.w = ((fVar13 * fVar9 - fVar12 * fVar10) - fVar15 * fVar11) - fVar8 * fVar14;
						UVar16.z = (fVar12 * fVar11 + fVar13 * fVar14 + fVar8 * fVar9) - fVar15 * fVar10;
						UVar16.y = (fVar8 * fVar10 + fVar13 * fVar11 + fVar15 * fVar9) - fVar12 * fVar14;
						UVar16.x = (fVar15 * fVar14 + fVar13 * fVar10 + fVar12 * fVar9) - fVar8 * fVar11;
						UnityEngine_Transform.set_localRotation(pUVar7,UVar16);
						pUVar7 = this.lever;
						if (pUVar7 != null) {
							if (pcRam0000000005e1b338 == (code *)0x0) {
								pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b338)(pUVar7,&stack0xffffffffffffffd0);
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
			ThrowIndexOutOfRangeException();
		}
		return;
	}

	public void .ctor()
	{
		int iVar1;
		Wardraft_Weapons_FireSelector_Position_array *pWVar2;

		pWVar2 =  func_0x02600adc(Wardraft_Weapons_FireSelector_Position___TypeInfo,2);
		if (pWVar2 != null) {
			iVar1 = (int)pWVar2.Length;
			if (iVar1 != 0) {
				pWVar2[0].mode = 0;
				pWVar2[0].leverRotation.x = 0.0;
				*(undefined2 *)&pWVar2[0].field_0x1 = 0;
				pWVar2[0].field_0x3 = 0;
				pWVar2[0].leverOffset.z = 0.0;
				pWVar2[0].leverRotation.y = 0.0;
				pWVar2[0].leverRotation.z = 0.0;
				pWVar2[0].leverOffset.x = 0.0;
				pWVar2[0].leverOffset.y = 0.0;
				if (iVar1 != 1) {
					pWVar2[1].mode = 1;
					pWVar2[1].leverRotation.z = 0.0;
					pWVar2[1].leverRotation.x = 90.0;
					pWVar2[1].leverRotation.y = 0.0;
					pWVar2[1].field_0x3 = 0;
					*(undefined2 *)&pWVar2[1].field_0x1 = 0;
					pWVar2[1].leverOffset.z = 0.0;
					pWVar2[1].leverOffset.x = 0.0;
					pWVar2[1].leverOffset.y = 0.0;
					this.positions = pWVar2;
					func_0x026009b8();
					this.startIndex = 1;
					this.leverSpeed = 18.0;
					this.leverBlend = 1.0;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

