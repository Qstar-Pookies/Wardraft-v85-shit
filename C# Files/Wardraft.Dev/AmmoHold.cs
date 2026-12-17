// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum AmmoHold.Style // TypeDefIndex: 744
{
	// Fields
	public int value__; // 0x0
	public const AmmoHold.Style None = 0;
	public const AmmoHold.Style ArMag = 1;
	public const AmmoHold.Style AkMag = 2;
	public const AmmoHold.Style ShellPinch = 3;
	public const AmmoHold.Style PistolMag = 4;
	public const AmmoHold.Style TopMag = 5;
}

// Namespace: 
public sealed class AmmoHold.Profile // TypeDefIndex: 745
{
	// Fields
	private readonly float y0; // 0x10
	private readonly float[] front; // 0x18
	private readonly float[] back; // 0x20
	private const float Step = 1;

	// Methods

	public void .ctor(Transform root, float topMm = 10, float bottomMm = -240)
	{
		System_Single_array *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		ulong uVar4;
		uint uVar5;
		ulong uVar6;
		float *pfVar7;
		long lVar8;
		ulong uVar9;
		System_Single_array **ppSVar10;
		System_Single_array **ppSVar11;
		float fVar12;
		float in_s6;
		float fVar13;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o localDir;

		System_Object.ctor(this);
		this.y0 = topMm;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = 0x80000001;
		if ((float)(int)(topMm - bottomMm) != INFINITY) {
			uVar5 = (int)(topMm - bottomMm) + 1;
		}
		pSVar1 = func_0x02600adc(float___TypeInfo,uVar5);
		ppSVar11 = &this.front;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		pSVar1 = func_0x02600adc(float___TypeInfo,uVar5);
		ppSVar10 = &this.back;
		*ppSVar10 = pSVar1;
		func_0x026009b8(ppSVar10,pSVar1);
		pMVar2 = extraout_x1;
		if (0 < (int)uVar5) {
			uVar4 = 0;
			do {
				pSVar1 = *ppSVar11;
				fVar13 = (topMm - (float)(int)uVar4) * 0.001;
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				localDir.x = -(pUVar3.forwardVector).x;
				localDir.y = -(pUVar3.forwardVector).y;
				localDir.z = -(pUVar3.forwardVector).z;
				lVar8 = (ulong)(uint)fVar13 << 0x20;
				local.z = 0.25;
				local.x = (float)(int)lVar8;
				local.y = (float)(int)((ulong)lVar8 >> 0x20);
				fVar12 = Wardraft_Dev_AmmoHold_Profile.Hit(root,local,localDir,in_s6,pMVar2);
				if (pSVar1 == null) {
		LAB_028a76ec:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar1.Length <= uVar4) {
		LAB_028a76f0:
					ThrowIndexOutOfRangeException();
				}
				pSVar1[uVar4] = fVar12;
				pSVar1 = *ppSVar10;
				pMVar2 = extraout_x1_01;
				lVar8 = (ulong)(uint)fVar13 << 0x20;
				local_00.z = -0.25;
				local_00.x = (float)(int)lVar8;
				local_00.y = (float)(int)((ulong)lVar8 >> 0x20);
				fVar12 = Wardraft_Dev_AmmoHold_Profile.Hit(root,local_00,UnityEngine_Vector3.forwardVector, in_s6,pMVar2);
				if (pSVar1 == null) goto LAB_028a76ec;
				if ((uint)pSVar1.Length <= uVar4) goto LAB_028a76f0;
				uVar6 = uVar4 + 1;
				pSVar1[uVar4] = fVar12;
				pMVar2 = extraout_x1_03;
				uVar4 = uVar6;
			} while (uVar5 != uVar6);
		}
		Wardraft_Dev_AmmoHold_Profile.Fill(*ppSVar11,pMVar2);
		pSVar1 = *ppSVar10;
		uVar6 = pSVar1.Length;
		uVar4 = uVar6 & 0xffffffff;
		if (0 < (long)(uVar6 << 0x20)) {
			lVar8 = (long)(int)uVar6;
			pfVar7 = pSVar1.m_Items;
			uVar9 = uVar4;
			do {
				fVar12 = *pfVar7;
				if ((uint)ABS(fVar12) < 0x7f800001) goto LAB_028a789c;
				lVar8 = lVar8 + -1;
				pfVar7 = pfVar7 + 1;
				uVar9 = uVar9 - 1;
			} while (lVar8 != 0);
		}
		fVar12 = NAN;
		LAB_028a789c:
		if (0 < (int)uVar6) {
			pfVar7 = pSVar1.m_Items;
			do {
				fVar13 = *pfVar7;
				if (0x7f800000 < (uint)ABS(*pfVar7)) {
					*pfVar7 = fVar12;
					fVar13 = fVar12;
				}
				fVar12 = fVar13;
				uVar4 = uVar4 - 1;
				pfVar7 = pfVar7 + 1;
			} while (uVar4 != 0);
		}
		return;
	}

	private static float Hit(Transform root, Vector3 local, Vector3 localDir, float sign)
	{
		bool bVar1;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o direction;
		undefined1 auVar4 [16];
		UnityEngine_RaycastHit_o UStack_80;

		auVar4._8_8_ = method;
		auVar4._0_8_ = root;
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
		if (root != null) {
			UVar3 = UnityEngine_Transform.TransformPoint(root,local.x,local.y,local.z);
			direction = UnityEngine_Transform.TransformDirection(root,localDir.x,localDir.y,localDir.z);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Physics.Raycast(UVar3,direction,&UStack_80,0.5,0x40000000,2);
			if (bVar1) {
				UVar3 = UnityEngine_RaycastHit.get_point(&UStack_80);
				UVar3 = UnityEngine_Transform.InverseTransformPoint(root,UVar3);
				fVar2 = UVar3.z * 1000.0;
			}
			else {
				fVar2 = NAN;
			}
			return fVar2;
		}
		ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
	}

	private static void Fill(float[] a)
	{
		float fVar1;
		ulong uVar2;
		ulong uVar3;
		float *pfVar4;
		long lVar5;
		ulong uVar6;
		float fVar7;

		uVar3 = a.Length;
		uVar2 = uVar3 & 0xffffffff;
		if (0 < (long)(uVar3 << 0x20)) {
			lVar5 = (long)(int)uVar3;
			pfVar4 = a.m_Items;
			uVar6 = uVar2;
			do {
				fVar7 = *pfVar4;
				if ((uint)ABS(fVar7) < 0x7f800001) goto LAB_028a789c;
				lVar5 = lVar5 + -1;
				pfVar4 = pfVar4 + 1;
				uVar6 = uVar6 - 1;
			} while (lVar5 != 0);
		}
		fVar7 = NAN;
		LAB_028a789c:
		if (0 < (int)uVar3) {
			pfVar4 = a.m_Items;
			do {
				fVar1 = *pfVar4;
				if (0x7f800000 < (uint)ABS(*pfVar4)) {
					*pfVar4 = fVar7;
					fVar1 = fVar7;
				}
				fVar7 = fVar1;
				uVar2 = uVar2 - 1;
				pfVar4 = pfVar4 + 1;
			} while (uVar2 != 0);
		}
		return;
	}

	private float Get(float[] a, float yMm)
	{
		uint uVar1;
		uint uVar2;
		float fVar3;
		float fVar4;

		uVar2 = (uint)a.Length;
		fVar3 = this.y0 - yMm;
		fVar4 = (float)(int)uVar2 + -1.001;
		if (fVar3 <= (float)(int)uVar2 + -1.001) {
			fVar4 = fVar3;
		}
		if (fVar3 < 0.0) {
			fVar4 = 0.0;
		}
		uVar1 = 0x80000000;
		if (fVar4 != INFINITY) {
			uVar1 = (int)fVar4;
		}
		if ((uVar1 < uVar2) && (uVar1 + 1 < uVar2)) {
			fVar4 = fVar4 - (float)(int)uVar1;
			fVar3 = fVar4;
			if (1.0 < fVar4) {
				fVar3 = 1.0;
			}
			if (fVar4 < 0.0) {
				fVar3 = 0.0;
			}
			return a[(int)uVar1] + fVar3 * (a[(int)(uVar1 + 1)] - a[(int)uVar1]);
		}
		ThrowIndexOutOfRangeException();
	}

	public float Front(float yMm)
	{
		uint uVar1;
		uint uVar2;
		System_Single_array *pSVar3;
		float fVar4;
		float fVar5;

		pSVar3 = this.front;
		uVar2 = (uint)pSVar3.Length;
		fVar4 = this.y0 - yMm;
		fVar5 = (float)(int)uVar2 + -1.001;
		if (fVar4 <= (float)(int)uVar2 + -1.001) {
			fVar5 = fVar4;
		}
		if (fVar4 < 0.0) {
			fVar5 = 0.0;
		}
		uVar1 = 0x80000000;
		if (fVar5 != INFINITY) {
			uVar1 = (int)fVar5;
		}
		if ((uVar1 < uVar2) && (uVar1 + 1 < uVar2)) {
			fVar5 = fVar5 - (float)(int)uVar1;
			fVar4 = fVar5;
			if (1.0 < fVar5) {
				fVar4 = 1.0;
			}
			if (fVar5 < 0.0) {
				fVar4 = 0.0;
			}
			return pSVar3[(int)uVar1] + fVar4 * (pSVar3[(int)(uVar1 + 1)] - pSVar3[(int)uVar1]);
		}
		ThrowIndexOutOfRangeException();
	}

	public float Back(float yMm)
	{
		uint uVar1;
		uint uVar2;
		System_Single_array *pSVar3;
		float fVar4;
		float fVar5;

		pSVar3 = this.back;
		uVar2 = (uint)pSVar3.Length;
		fVar4 = this.y0 - yMm;
		fVar5 = (float)(int)uVar2 + -1.001;
		if (fVar4 <= (float)(int)uVar2 + -1.001) {
			fVar5 = fVar4;
		}
		if (fVar4 < 0.0) {
			fVar5 = 0.0;
		}
		uVar1 = 0x80000000;
		if (fVar5 != INFINITY) {
			uVar1 = (int)fVar5;
		}
		if ((uVar1 < uVar2) && (uVar1 + 1 < uVar2)) {
			fVar5 = fVar5 - (float)(int)uVar1;
			fVar4 = fVar5;
			if (1.0 < fVar5) {
				fVar4 = 1.0;
			}
			if (fVar5 < 0.0) {
				fVar4 = 0.0;
			}
			return pSVar3[(int)uVar1] + fVar4 * (pSVar3[(int)(uVar1 + 1)] - pSVar3[(int)uVar1]);
		}
		ThrowIndexOutOfRangeException();
	}

	public float Mid(float yMm)
	{
		MethodInfo *in_x2;
		float fVar1;
		float fVar2;

		fVar1 = Wardraft_Dev_AmmoHold_Profile.Get(this,this.front,yMm,in_x2);
		fVar2 = Wardraft_Dev_AmmoHold_Profile.Get(this,this.back,yMm,in_x2);
		return (fVar1 + fVar2) * 0.5;
	}

	public Vector3 Tangent(float yMm)
	{
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		fVar2 = Wardraft_Dev_AmmoHold_Profile.Mid(this,yMm + 15.0,method);
		fVar3 = Wardraft_Dev_AmmoHold_Profile.Mid(this,yMm + -15.0,method_00);
		fVar2 = fVar2 - fVar3;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar3 = SQRT(fVar2 * fVar2 + 900.0);
		if (fVar3 <= 1e-05) {
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar1.zeroVector).x;
			fVar5 = (pUVar1.zeroVector).y;
			fVar2 = (pUVar1.zeroVector).z;
		}
		else {
			fVar4 = 0.0 / fVar3;
			fVar5 = 30.0 / fVar3;
			fVar2 = fVar2 / fVar3;
		}
		UVar6.y = fVar5;
		UVar6.x = fVar4;
		UVar6.z = fVar2;
		return UVar6;
	}
}

// Namespace: 
public struct AmmoHold.Report // TypeDefIndex: 746
{
	// Fields
	public bool ok; // 0x0
	public float cost; // 0x4
	public string text; // 0x8

	// Methods

	public override string ToString()
	{
		return this.text;
	}
}

// Namespace: 
[CompilerGenerated]
private struct AmmoHold.<>c__DisplayClass16_0 // TypeDefIndex: 747
{
	// Fields
	public Transform root; // 0x0
	public float sx; // 0x8
	public float slack; // 0xC
	public float cost; // 0x10
	public AmmoHold.Report rep; // 0x18
	public StringBuilder sb; // 0x28
	public HandPoseFit.Hands h; // 0x30
	public Transform[][] chains; // 0x38
	public HandPoseFit fit; // 0x40
}

// Namespace: Wardraft.Dev
public static class AmmoHold // TypeDefIndex: 748
{
	// Fields
	public const float CheckSlack = 1.5;
	public const float TouchMm = 3;
	public const float BrassEndMm = 15;
	private static readonly Dictionary<Transform, AmmoHold.Profile> profiles; // 0x0

	// Methods

	public static AmmoHold.Style StyleOf(string itemKey)
	{
		bool bVar1;
		uint uVar2;
		System_String_o **ppSVar3;

		uVar2 = <PrivateImplementationDetails>__ComputeStringHash(itemKey);
		if (uVar2 < 0x9aca3f79) {
			if (uVar2 < 0x4cbc3b7c) {
				if (uVar2 == 0x444e4a70) {
					bVar1 = System_String.op_Equality(itemKey,"Taiga39Mag");
					if (!bVar1) {
						return 0;
					}
					return 2;
				}
				if (uVar2 != 0x4cbc3b7b) {
					return 0;
				}
				ppSVar3 = &"WrenPDWMag";
			}
			else {
				if (uVar2 != 0x9aca3f78) {
					if (uVar2 != 0x68df77ad) {
						return 0;
					}
					ppSVar3 = &"Osprey50Mag";
					goto LAB_028a3de8;
				}
				ppSVar3 = &"StoatA2Mag";
			}
			bVar1 = System_String.op_Equality(itemKey,*ppSVar3);
			if (bVar1) {
				return 4;
			}
		}
		else {
			if (0xa4589b39 < uVar2) {
				if (uVar2 == 0xafe82526) {
					ppSVar3 = &"BadgerRound";
				}
				else {
					if (uVar2 != 0xbcf3d2ab) {
						return 0;
					}
					ppSVar3 = &"Harrow12Shell";
				}
				bVar1 = System_String.op_Equality(itemKey,*ppSVar3);
				if (!bVar1) {
					return 0;
				}
				return 3;
			}
			if (uVar2 != 0xa2d8bcab) {
				if (uVar2 != 0xa4589b39) {
					return 0;
				}
				bVar1 = System_String.op_Equality(itemKey,"MartenC5Mag");
				if (!bVar1) {
					return 0;
				}
				return 1;
			}
			ppSVar3 = &"Hornet50Mag";
		LAB_028a3de8:
			bVar1 = System_String.op_Equality(itemKey,*ppSVar3);
			if (bVar1) {
				return 5;
			}
		}
		return 0;
	}

	public static string GunOf(string itemKey)
	{
		bool bVar1;
		System_String_o **ppSVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = itemKey;
		if (itemKey == null) {
			ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
		}
		bVar1 = System_String.StartsWith(itemKey,"Marten");
		if (bVar1) {
			ppSVar2 = &"MartenC5";
		}
		else {
			bVar1 = System_String.StartsWith(itemKey,"Taiga");
			if (bVar1) {
				ppSVar2 = &"Taiga39";
			}
			else {
				bVar1 = System_String.StartsWith(itemKey,"Stoat");
				if (bVar1) {
					ppSVar2 = &"StoatA2";
				}
				else {
					bVar1 = System_String.StartsWith(itemKey,"Wren");
					if (bVar1) {
						ppSVar2 = &"WrenPDW";
					}
					else {
						bVar1 = System_String.StartsWith(itemKey,"Osprey");
						if (bVar1) {
							ppSVar2 = &"Osprey50";
						}
						else {
							bVar1 = System_String.StartsWith(itemKey,"Hornet");
							if (bVar1) {
								ppSVar2 = &"Hornet50";
							}
							else {
								bVar1 = System_String.StartsWith(itemKey,"Badger");
								ppSVar2 = &"Badger";
								if (!bVar1) {
									ppSVar2 = &"Harrow12";
								}
							}
						}
					}
				}
			}
		}
		return *ppSVar2;
	}

	public static ValueTuple<float, float, float, float, float> Heights(AmmoHold.Style s, string itemKey)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		switch(s) {
		case 1:
			fVar2 = -135.0;
			fVar3 = -105.0;
			fVar4 = -122.0;
			fVar5 = -162.0;
			fVar6 = -32.0;
			__return_storage_ptr__.Item1 = 0.0;
			__return_storage_ptr__.Item2 = 0.0;
			__return_storage_ptr__.Item3 = 0.0;
			__return_storage_ptr__.Item4 = 0.0;
			goto code_r0x028a4154;
		case 2:
			fVar2 = -192.0;
			fVar3 = -170.0;
			__return_storage_ptr__.Item1 = 0.0;
			__return_storage_ptr__.Item2 = 0.0;
			__return_storage_ptr__.Item3 = 0.0;
			__return_storage_ptr__.Item4 = 0.0;
			fVar4 = -182.0;
			fVar6 = -20.0;
			__return_storage_ptr__.Item5 = 0.0;
			fVar5 = -216.0;
			break;
		default:
			__return_storage_ptr__.Item1 = 0.0;
			__return_storage_ptr__.Item2 = 0.0;
			__return_storage_ptr__.Item3 = 0.0;
			__return_storage_ptr__.Item4 = 0.0;
			fVar2 = 0.0;
			fVar3 = 0.0;
			fVar4 = 0.0;
			fVar5 = 0.0;
			__return_storage_ptr__.Item5 = 0.0;
			fVar6 = 3.4028235e+38;
			break;
		case 4:
			if (itemKey == null) {
		code_r0x028a42d0:
				ThrowNullReferenceException();
			}
			bVar1 = System_String.StartsWith(itemKey,"Osprey");
			if (!bVar1) {
				bVar1 = System_String.StartsWith(itemKey,"Wren");
				__return_storage_ptr__.Item1 = 0.0;
				__return_storage_ptr__.Item2 = 0.0;
				__return_storage_ptr__.Item3 = 0.0;
				__return_storage_ptr__.Item4 = 0.0;
				__return_storage_ptr__.Item5 = 0.0;
				if (bVar1) {
					fVar2 = -188.0;
					fVar4 = -172.0;
					fVar5 = -212.0;
					fVar6 = -112.0;
				}
				else {
					fVar2 = -195.0;
					fVar4 = -175.0;
					fVar5 = -222.0;
					fVar6 = -115.0;
				}
				fVar3 = -150.0;
				break;
			}
			fVar2 = -106.0;
			fVar3 = -90.0;
			fVar4 = -100.0;
			__return_storage_ptr__.Item1 = 0.0;
			__return_storage_ptr__.Item2 = 0.0;
			__return_storage_ptr__.Item3 = 0.0;
			__return_storage_ptr__.Item4 = 0.0;
			fVar5 = -127.0;
			fVar6 = -40.0;
		code_r0x028a4154:
			__return_storage_ptr__.Item5 = 0.0;
			break;
		case 5:
			if (itemKey == null) goto code_r0x028a42d0;
			bVar1 = System_String.StartsWith(itemKey,"Osprey");
			__return_storage_ptr__.Item1 = 0.0;
			__return_storage_ptr__.Item2 = 0.0;
			__return_storage_ptr__.Item3 = 0.0;
			__return_storage_ptr__.Item4 = 0.0;
			__return_storage_ptr__.Item5 = 0.0;
			if (bVar1) {
				fVar6 = -12.0;
				fVar2 = -130.0;
				fVar3 = -114.0;
				fVar4 = -122.0;
				fVar5 = -148.0;
			}
			else {
				fVar3 = -26.0;
				fVar6 = 22.0;
				fVar2 = -42.0;
				fVar4 = -34.0;
				fVar5 = -62.0;
			}
		}
		__return_storage_ptr__.Item1 = fVar2;
		__return_storage_ptr__.Item2 = fVar3;
		__return_storage_ptr__.Item3 = fVar4;
		__return_storage_ptr__.Item4 = fVar5;
		__return_storage_ptr__.Item5 = fVar6;
		return;
	}

	private static string KeyOf(Transform root)
	{
		int iVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		ulong uVar5;
		uint uVar6;
		int iVar7;
		long lVar8;

		if (pSVar3._stringLength < 1) {
			iVar7 = 0;
		}
		else {
			lVar8 = 0;
			uVar5 = (ulong)(uint)pSVar3._stringLength;
			do {
				if ((int)uVar5 <= lVar8) {
					FUN_04b70cdc(0);
				}
				uVar2 = (&pSVar3._firstChar)[lVar8];
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar5 = FUN_04aa8d24(uVar2,0);
				if ((uVar5 & 1) == 0) break;
				uVar5 = (ulong)pSVar3._stringLength;
				lVar8 = lVar8 + 1;
			} while (lVar8 < (long)uVar5);
			iVar7 = (int)lVar8;
		}
		uVar6 = pSVar3._stringLength;
		do {
			uVar6 = uVar6 - 1;
			if ((int)uVar6 < iVar7) break;
			if ((long)pSVar3._stringLength <= (long)(ulong)uVar6) {
				FUN_04b70cdc(0);
			}
			uVar2 = (&pSVar3._firstChar)[(int)uVar6];
			if ((char_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar5 = FUN_04aa8d24(uVar2,0);
		} while ((uVar5 & 1) != 0);
		iVar1 = (uVar6 - iVar7) + 1;
		if (iVar1 != pSVar3._stringLength) {
			if (iVar1 != 0) {
				pSVar4 = func_0x026167fc(iVar1);
				if (pSVar4 != null) {
					FUN_04b7d82c(&pSVar4._firstChar,&pSVar3._firstChar + iVar7,iVar1 * 2,0);
					return pSVar4;
				}
				ThrowNullReferenceException();
			}
			pSVar3 = string.Empty;
		}
		return pSVar3;
	}

	public static AmmoHold.Style StyleOf(HandGrabPoint p)
	{
		bool bVar1;
		uint uVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar4;
		UnityEngine_Object_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(p,null);
		x = 0x0;
		if (bVar1) {
			if (p == null) goto LAB_028a44a8;
			x =  UnityEngine_Component.GetComponentInParent<object>(p,true,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return 0;
		}
		if (((x == null) || (pSVar3 = UnityEngine_Object.get_name(x), pSVar3 == null)) || (pSVar3 = System_String.Replace(pSVar3,"(Clone)",""), pSVar3 == null)) {
		LAB_028a44a8:
			ThrowNullReferenceException();
		}
		pSVar3 = System_String.Trim(pSVar3);
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
		}
		uVar2 = <PrivateImplementationDetails>__ComputeStringHash(pSVar3);
		if (uVar2 < 0x9aca3f79) {
			if (uVar2 < 0x4cbc3b7c) {
				if (uVar2 == 0x444e4a70) {
					bVar1 = System_String.op_Equality(pSVar3,"Taiga39Mag");
					if (!bVar1) {
						return 0;
					}
					return 2;
				}
				if (uVar2 != 0x4cbc3b7b) {
					return 0;
				}
				ppSVar4 = &"WrenPDWMag";
			}
			else {
				if (uVar2 != 0x9aca3f78) {
					if (uVar2 != 0x68df77ad) {
						return 0;
					}
					ppSVar4 = &"Osprey50Mag";
					goto LAB_028a3de8;
				}
				ppSVar4 = &"StoatA2Mag";
			}
			bVar1 = System_String.op_Equality(pSVar3,*ppSVar4);
			if (bVar1) {
				return 4;
			}
		}
		else {
			if (0xa4589b39 < uVar2) {
				if (uVar2 == 0xafe82526) {
					ppSVar4 = &"BadgerRound";
				}
				else {
					if (uVar2 != 0xbcf3d2ab) {
						return 0;
					}
					ppSVar4 = &"Harrow12Shell";
				}
				bVar1 = System_String.op_Equality(pSVar3,*ppSVar4);
				if (!bVar1) {
					return 0;
				}
				return 3;
			}
			if (uVar2 != 0xa2d8bcab) {
				if (uVar2 != 0xa4589b39) {
					return 0;
				}
				bVar1 = System_String.op_Equality(pSVar3,"MartenC5Mag");
				if (!bVar1) {
					return 0;
				}
				return 1;
			}
			ppSVar4 = &"Hornet50Mag";
		LAB_028a3de8:
			bVar1 = System_String.op_Equality(pSVar3,*ppSVar4);
			if (bVar1) {
				return 5;
			}
		}
		return 0;
	}

	public static float TopLimit(AmmoHold.Style s)
	{
		float fVar1;
		float fVar2;

		fVar1 = -20.0;
		if (s != 2) {
			fVar1 = 3.4028235e+38;
		}
		fVar2 = -32.0;
		if (s != 1) {
			fVar2 = fVar1;
		}
		return fVar2;
	}

	public static AmmoHold.Profile ProfileOf(Transform root)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *pSVar2;
		Wardraft_Dev_AmmoHold_Profile_o *this;
		MethodInfo *extraout_x1;
		Wardraft_Dev_AmmoHold_Profile_o *pWStack_28;

		pWStack_28 = 0x0;
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo,method);
		}
		pSVar2 =  Wardraft_Dev_AmmoHold.profiles;
		if (pSVar2 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar2,root,(Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<Transform,_AmmoHold_Profile>_TryGetValue__);
			if ((pWStack_28 == null) || (!bVar1)) {
				if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 =  Wardraft_Dev_AmmoHold.profiles;
				this =  func_0x02600c80(Wardraft_Dev_AmmoHold_Profile_TypeInfo);
				Wardraft_Dev_AmmoHold_Profile.ctor(this,root,10.0,-240.0);
				pWStack_28 = this;
				if (pSVar2 == null) goto LAB_028a45fc;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar2,root,this,  Method_System_Collections_Generic_Dictionary<Transform,_AmmoHold_Profile>_set_Item__);
			}
			return pWStack_28;
		}
		LAB_028a45fc:
		ThrowNullReferenceException();
	}

	public static void ForgetProfiles()
	{
		int length;
		System_Collections_Generic_Dictionary_Transform__AmmoHold_Profile__o *pSVar1;
		System_Array_o *array;

		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Dev_AmmoHold.profiles;
		if (pSVar1 != null) {
			length = *(int *)(pSVar1 + 0x20);
			if (0 < length) {
				array = *(System_Array_o **)(pSVar1 + 0x10);
				if (array == null) {
					ThrowNullReferenceException(0, Method_System_Collections_Generic_Dictionary<Transform,_AmmoHold_Profile>_Clear__);
				}
				System_Array.Clear(array,0,*(int *)(array + 0x18));
				*(undefined8 *)(pSVar1 + 0x20) = 0xffffffff00000000;
				*(undefined4 *)(pSVar1 + 0x28) = 0;
				System_Array.Clear(*(System_Array_o **)(pSVar1 + 0x18),0,length);
			}
			*(int *)(pSVar1 + 0x2c) = *(int *)(pSVar1 + 0x2c) + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	private static Transform Tip(Transform t)
	{
		int iVar1;
		UnityEngine_Transform_o *pUVar2;

		iVar1 = UnityEngine_Transform.get_childCount(t);
		if (0 < iVar1) {
			if (pcRam0000000005e1b318 == (code *)0x0) {
				pcRam0000000005e1b318 = (code *)func_0x026009d0(&UNK_0117693e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			pUVar2 = (*pcRam0000000005e1b318)(t,0);
			return pUVar2;
		}
		return t;
	}

	public static AmmoHold.Report Measure(HandPoseFit fit, HandPoseFit.Hands h, bool left, AmmoHold.Style style, Transform root, HandPose pose, bool verbose = False, float slack = 0)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		Wardraft_Dev_AmmoHold_Report_o WVar3;
		Wardraft_Dev_HandPoseFit_o *pWVar4;
		bool bVar5;
		Wardraft_Player_FingerCurl_o *pWVar6;
		Wardraft_Player_ArmIK_o *pWVar7;
		long *plVar8;
		long lVar9;
		Wardraft_Dev_AmmoHold_Profile_o *this;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		undefined8 uVar12;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		uint uVar13;
		long lVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		float *pfVar16;
		int iVar17;
		int iVar18;
		UnityEngine_Transform_o *pUVar19;
		System_String_o *pSVar20;
		ulong uVar21;
		System_Text_StringBuilder_o *__this_00;
		UnityEngine_Transform_array *pUVar22;
		UnityEngine_Transform_o *pUVar23;
		ulong uVar24;
		float fVar25;
		float fVar26;
		undefined4 uVar27;
		float fVar28;
		undefined4 uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		double dVar38;
		undefined8 uVar39;
		float yMm;
		float fVar40;
		ulong uVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		UnityEngine_Vector3_o UVar54;
		UnityEngine_Vector3_o UVar55;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		System_ValueTuple_float__float__float__float__float__o SStack_100;
		UnityEngine_Transform_o *pUStack_e8;
		undefined8 uStack_e0;
		float fStack_d8;
		undefined4 uStack_d4;
		undefined4 uStack_d0;
		float fStack_cc;
		undefined1 uStack_c8;
		undefined7 uStack_c7;
		System_Text_StringBuilder_o *pSStack_c0;
		Wardraft_Dev_HandPoseFit_Hands_o *pWStack_b8;
		long *plStack_b0;
		Wardraft_Dev_HandPoseFit_o *pWStack_a8;

		pWStack_b8 = 0x0;
		pSStack_c0 = 0x0;
		pWStack_a8 = 0x0;
		plStack_b0 = (long *)0x0;
		fStack_d8 = 0.0;
		uStack_d4 = 0;
		uStack_e0 = 0;
		uStack_c8 = 0;
		uStack_c7 = 0;
		uStack_d0 = 0;
		fStack_cc = 0.0;
		pUStack_e8 = root;
		func_0x026009b8(&pUStack_e8,root);
		uStack_e0 = CONCAT44(slack,(undefined4)uStack_e0);
		pWStack_b8 = h;
		func_0x026009b8(&pWStack_b8,h);
		pWStack_a8 = fit;
		func_0x026009b8(&pWStack_a8,fit);
		fStack_cc = 0.0;
		uStack_c8 = 0;
		uStack_c7 = 0;
		uStack_d0 = 1;
		func_0x026009b8(&uStack_c8,0);
		__this_00 = 0x0;
		if (verbose) {
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00);
		}
		pSStack_c0 = __this_00;
		func_0x026009b8(&pSStack_c0,__this_00);
		uVar27 = 0xbf800000;
		if (!left) {
			uVar27 = 0x3f800000;
		}
		fStack_d8 = 0.0;
		uStack_e0 = CONCAT44(uStack_e0._4_4_,uVar27);
		if ((((pWStack_b8 == null) || (pWStack_b8.rig == null)) || (pWVar6 = Wardraft_Player_PlayerModelRig.Fingers(pWStack_b8.rig,left), pWStack_b8 == null)) || (pWStack_b8.rig == null)) goto LAB_028a6478;
		method_09 = 0x0;
		pWVar7 = Wardraft_Player_PlayerModelRig.Arm(pWStack_b8.rig,left);
		if (pWVar7 == null) goto LAB_028a6478;
		pUVar19 = pWVar7.hand;
		plVar8 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,3);
		if ((pWVar6 == null) || (plVar8 == (long *)0x0)) goto LAB_028a6478;
		pUVar22 = pWVar6.thumb;
		if ((pUVar22 != null) && (lVar9 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) {
		LAB_028a69fc:
			uVar12 = func_0x02600cac();
			FUN_02600b5c(uVar12,0);
		}
		if ((int)plVar8[3] == 0) goto LAB_028a683c;
		plVar8[4] = (long)pUVar22;
		func_0x026009b8(plVar8 + 4,pUVar22);
		pUVar22 = pWVar6.index;
		if ((pUVar22 != null) && (lVar9 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) goto LAB_028a69fc;
		if (*(uint *)(plVar8 + 3) < 2) goto LAB_028a683c;
		plVar8[5] = (long)pUVar22;
		func_0x026009b8(plVar8 + 5,pUVar22);
		pUVar22 = pWVar6.grip;
		if ((pUVar22 != null) && (lVar9 = func_0x02600b70(pUVar22,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) goto LAB_028a69fc;
		if (*(uint *)(plVar8 + 3) < 3) goto LAB_028a683c;
		plVar8[6] = (long)pUVar22;
		func_0x026009b8(plVar8 + 6,pUVar22);
		plStack_b0 = plVar8;
		func_0x026009b8(&plStack_b0,plVar8);
		plVar8 = (long *)func_0x02600adc(UnityEngine_Transform___TypeInfo,2);
		pUVar22 = pWVar6.index;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		if (plVar8 == (long *)0x0) goto LAB_028a6478;
		pUVar23 = pUVar22[0];
		if ((pUVar23 != null) && (lVar9 = func_0x02600b70(pUVar23,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) goto LAB_028a69fc;
		if ((int)plVar8[3] == 0) goto LAB_028a683c;
		plVar8[4] = (long)pUVar23;
		func_0x026009b8(plVar8 + 4,pUVar23);
		pUVar22 = pWVar6.grip;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		pUVar23 = pUVar22[0];
		if ((pUVar23 != null) && (lVar9 = func_0x02600b70(pUVar23,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) goto LAB_028a69fc;
		if (*(uint *)(plVar8 + 3) < 2) goto LAB_028a683c;
		plVar8[5] = (long)pUVar23;
		func_0x026009b8(plVar8 + 5,pUVar23);
		lVar9 = plVar8[3];
		if ((int)lVar9 < 1) {
			fVar33 = 3.4028235e+38;
		}
		else {
			uVar13 = 0;
			fVar33 = 3.4028235e+38;
			do {
				if ((uint)lVar9 <= uVar13) goto LAB_028a683c;
				if (pUVar19 == null) goto LAB_028a6478;
				pUVar23 = plVar8[(long)(int)uVar13 + 4];
				iVar17 = 1;
				do {
					pWVar4 = pWStack_a8;
					UVar54 = UnityEngine_Transform.get_position(pUVar19);
					if (pUVar23 == null) goto LAB_028a6478;
					UVar55 = UnityEngine_Transform.get_position(pUVar23);
					fVar47 = (float)iVar17 * 0.25;
					fVar50 = fVar47;
					if (1.0 < fVar47) {
						fVar50 = 1.0;
					}
					if (fVar47 < 0.0) {
						fVar50 = 0.0;
					}
					if ((pWVar4 == null) || (p.z = UVar54.z + fVar50 * (UVar55.z - UVar54.z), p.y = UVar54.y + fVar50 * (UVar55.y - UVar54.y), p.x = UVar54.x + fVar50 * (UVar55.x - UVar54.x), fVar50 = Wardraft_Dev_HandPoseFit.SignedDistance(pWVar4,p), pWStack_b8 == null)) goto LAB_028a6478;
					iVar17 = iVar17 + 1;
					fVar50 = (fVar50 - pWStack_b8.palmRadius) * 1000.0;
					if (fVar50 <= fVar33) {
						fVar33 = fVar50;
					}
				} while (iVar17 != 4);
				lVar9 = plVar8[3];
				uVar13 = uVar13 + 1;
			} while ((int)uVar13 < (int)lVar9);
		}
		pUVar22 = pWVar6.index;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		if (pUVar22[0] == null) goto LAB_028a6478;
		UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
		pUVar22 = pWVar6.grip;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		if (pUVar22[0] == null) goto LAB_028a6478;
		UVar55 = UnityEngine_Transform.get_position(pUVar22[0]);
		if (pUVar19 == null) goto LAB_028a6478;
		fVar53 = (UVar54.x + UVar55.x) * 0.5;
		fVar50 = (UVar54.y + UVar55.y) * 0.5;
		fVar47 = (UVar54.z + UVar55.z) * 0.5;
		UVar54 = UnityEngine_Transform.get_position(pUVar19);
		uVar41 = (ulong)(uint)(UVar54.y + (fVar50 - UVar54.y) * 0.5);
		uVar24 = (ulong)(uint)(UVar54.z + (fVar47 - UVar54.z) * 0.5);
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar25 = (float)Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x + (fVar53 - UVar54.x) * 0.5,&pUStack_e8);
		UVar55.y = (float)uVar41;
		fVar36 = (float)uVar24;
		UVar54 = UnityEngine_Transform.get_position(pUVar19);
		uVar29 = (undefined4)(uVar24 >> 0x20);
		fVar42 = UVar54.z;
		uVar27 = (undefined4)(uVar41 >> 0x20);
		fVar37 = UVar54.y;
		fVar26 = (float)Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,&pUStack_e8);
		pUVar22 = pWVar6.thumb;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		pUVar23 = Wardraft_Dev_AmmoHold.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)),method_00);
		if (pUVar23 == null) goto LAB_028a6478;
		UVar54 = UnityEngine_Transform.get_position(pUVar23);
		uVar39 = CONCAT44(uVar29,UVar54.z);
		uVar12 = CONCAT44(uVar27,UVar54.y);
		uVar27 = Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,uVar12,uVar39,&pUStack_e8);
		uVar45 = (undefined4)((ulong)uVar39 >> 0x20);
		uVar29 = (undefined4)((ulong)uVar12 >> 0x20);
		pUVar22 = pWVar6.index;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		pUVar23 = Wardraft_Dev_AmmoHold.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)),method_01);
		if (pUVar23 == null) goto LAB_028a6478;
		UVar54 = UnityEngine_Transform.get_position(pUVar23);
		fVar43 = UVar54.z;
		yMm = UVar54.y;
		fVar28 = (float)Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,&pUStack_e8);
		pUVar22 = pWVar6.grip;
		if (pUVar22 == null) goto LAB_028a6478;
		if ((int)pUVar22.Length == 0) goto LAB_028a683c;
		pUVar23 = Wardraft_Dev_AmmoHold.Tip(*(UnityEngine_Transform_o **) ((long)pUVar22.m_Items + ((long)((pUVar22.Length << 0x20) + -0x100000000) >> 0x1d)),method_02);
		if (pUVar23 == null) goto LAB_028a6478;
		UVar54 = UnityEngine_Transform.get_position(pUVar23);
		uVar41 = CONCAT44(uVar45,UVar54.z);
		uVar12 = CONCAT44(uVar29,UVar54.y);
		uVar29 = Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,&pUStack_e8);
		fVar34 = (float)uVar12;
		fVar35 = (float)uVar41;
		uVar13 = 0;
		UVar55.z = -3.4028235e+38;
		plVar8 = plStack_b0;
		do {
			if (plVar8 == (long *)0x0) goto LAB_028a6478;
			uVar24 = 0;
			while( true ) {
				if (*(uint *)(plVar8 + 3) <= uVar13) goto LAB_028a683c;
				if (plVar8[(long)(int)uVar13 + 4] == 0) goto LAB_028a6478;
				if ((long)*(int *)(plVar8[(long)(int)uVar13 + 4] + 0x18) <= (long)uVar24) break;
				iVar17 = 0;
				do {
					fVar32 = (float)uVar41;
					fVar40 = (float)uVar12;
					if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar30 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(uVar13,uVar24 & 0xffffffff,&pUStack_e8);
					method_09 = &pUStack_e8;
					fVar52 = fVar40;
					fVar44 = fVar32;
					fVar31 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(uVar13,uVar24 & 0xffffffff);
					fVar48 = (float)iVar17 * 0.5;
					fVar51 = fVar48;
					if (1.0 < fVar48) {
						fVar51 = 1.0;
					}
					if (fVar48 < 0.0) {
						fVar51 = 0.0;
					}
					fVar40 = fVar40 + fVar51 * (fVar52 - fVar40);
					uVar41 = (ulong)(uint)(fVar32 + fVar51 * (fVar44 - fVar32));
					Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(fVar30 + fVar51 * (fVar31 - fVar30),fVar40,uVar41,&pUStack_e8);
					if (plStack_b0 == (long *)0x0) goto LAB_028a6478;
					if (*(uint *)(plStack_b0 + 3) <= uVar13) goto LAB_028a683c;
					lVar9 = plStack_b0[(long)(int)uVar13 + 4];
					if (lVar9 == 0) goto LAB_028a6478;
					if (*(uint *)(lVar9 + 0x18) <= uVar24) goto LAB_028a683c;
					fVar32 = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(*(undefined8 *)(lVar9 + uVar24 * 8 + 0x20),&pUStack_e8);
					uVar12 = 0x447a0000;
					fVar40 = fVar40 + fVar32 * 1000.0;
					iVar17 = iVar17 + 1;
					if (UVar55.z <= fVar40) {
						UVar55.z = fVar40;
					}
				} while (iVar17 != 3);
				uVar24 = uVar24 + 1;
				plVar8 = plStack_b0;
				if (plStack_b0 == (long *)0x0) goto LAB_028a6478;
			}
			uVar13 = uVar13 + 1;
		} while (uVar13 != 3);
		lVar9 = func_0x02600adc(float___TypeInfo,3);
		uVar46 = (undefined4)(uVar41 >> 0x20);
		uVar45 = (undefined4)((ulong)uVar12 >> 0x20);
		if (lVar9 == 0) goto LAB_028a6478;
		if (*(int *)(lVar9 + 0x18) == 0) goto LAB_028a683c;
		*(float *)(lVar9 + 0x20) = UVar55.z;
		UVar54 = UnityEngine_Transform.get_position(pUVar19);
		uVar12 = CONCAT44(uVar45,UVar54.y);
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,uVar12,CONCAT44(uVar46,UVar54.z),&pUStack_e8);
		if (pWStack_b8 == null) goto LAB_028a6478;
		if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_028a683c;
		*(float *)(lVar9 + 0x24) = (float)uVar12 + pWStack_b8.palmRadius * 1000.0;
		uVar41 = (ulong)(uint)fVar50;
		Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(fVar53,uVar41,fVar47,&pUStack_e8);
		if (pWStack_b8 == null) goto LAB_028a6478;
		uVar13 = (uint)*(ulong *)(lVar9 + 0x18);
		if (uVar13 < 3) goto LAB_028a683c;
		UVar55.z = *(float *)(lVar9 + 0x20);
		uVar24 = 0x447a0000;
		*(float *)(lVar9 + 0x28) = (float)uVar41 + pWStack_b8.palmRadius * 1000.0;
		if (1 < (int)uVar13) {
			lVar14 = (*(ulong *)(lVar9 + 0x18) & 0xffffffff) - 1;
			pfVar16 = (float *)(lVar9 + 0x24);
			fVar40 = UVar55.z;
			do {
				UVar55.z = *pfVar16;
				if (*pfVar16 <= fVar40) {
					UVar55.z = fVar40;
				}
				lVar14 = lVar14 + -1;
				pfVar16 = pfVar16 + 1;
				fVar40 = UVar55.z;
			} while (lVar14 != 0);
		}
		uVar13 = 1;
		fVar40 = 3.4028235e+38;
		method_03 = extraout_x1;
		plVar8 = plStack_b0;
		do {
			if (plVar8 == (long *)0x0) goto LAB_028a6478;
			uVar21 = 0;
			while( true ) {
				pUVar19 = pUStack_e8;
				fVar32 = (float)uVar41;
				if (*(uint *)(plVar8 + 3) <= uVar13) goto LAB_028a683c;
				if (plVar8[(long)(int)uVar13 + 4] == 0) goto LAB_028a6478;
				if ((long)*(int *)(plVar8[(long)(int)uVar13 + 4] + 0x18) <= (long)uVar21) break;
				iVar17 = 0;
				do {
					fVar51 = (float)uVar24;
					fVar32 = (float)uVar41;
					if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar31 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(uVar13,uVar21 & 0xffffffff,&pUStack_e8);
					method_09 = &pUStack_e8;
					fVar44 = fVar32;
					fVar30 = fVar51;
					fVar48 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(uVar13,uVar21 & 0xffffffff);
					fVar49 = (float)iVar17 * 0.5;
					fVar52 = fVar49;
					if (1.0 < fVar49) {
						fVar52 = 1.0;
					}
					if (fVar49 < 0.0) {
						fVar52 = 0.0;
					}
					fVar32 = fVar32 + fVar52 * (fVar44 - fVar32);
					uVar24 = (ulong)(uint)(fVar51 + fVar52 * (fVar30 - fVar51));
					Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(fVar31 + fVar52 * (fVar48 - fVar31),&pUStack_e8);
					if (plStack_b0 == (long *)0x0) goto LAB_028a6478;
					if (*(uint *)(plStack_b0 + 3) <= uVar13) goto LAB_028a683c;
					lVar9 = plStack_b0[(long)(int)uVar13 + 4];
					if (lVar9 == 0) goto LAB_028a6478;
					if (*(uint *)(lVar9 + 0x18) <= uVar21) goto LAB_028a683c;
					fVar51 = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(*(undefined8 *)(lVar9 + uVar21 * 8 + 0x20),&pUStack_e8);
					uVar41 = 0xc47a0000;
					fVar32 = fVar32 + fVar51 * -1000.0;
					iVar17 = iVar17 + 1;
					if (fVar32 <= fVar40) {
						fVar40 = fVar32;
					}
				} while (iVar17 != 3);
				uVar21 = uVar21 + 1;
				method_03 = extraout_x1_00;
				plVar8 = plStack_b0;
				if (plStack_b0 == (long *)0x0) goto LAB_028a6478;
			}
			uVar13 = uVar13 + 1;
		} while (uVar13 != 3);
		switch(style) {
		case 1:
		case 2:
		case 4:
			if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_03 = extraout_x1_01;
			}
			this = Wardraft_Dev_AmmoHold.ProfileOf(pUVar19,method_03);
			pSVar11 = Wardraft_Dev_AmmoHold.KeyOf(pUStack_e8,method_04);
			Wardraft_Dev_AmmoHold.Heights(&SStack_100,style,pSVar11,method_09);
			fVar50 = SStack_100.Item1;
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0x40800000,0x3f800000,"palm gap",1,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar25,0x40c00000,0x3f800000,"palm on near side x",0,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(UVar55.y,fVar50,0x3f800000,"palm height",0,"mm",&pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(UVar55.y,SStack_100.Item2,0x3f800000,"palm height",1,"mm", &pUStack_e8);
			fStack_d8 = (UVar55.y - SStack_100.Item3) * (UVar55.y - SStack_100.Item3) * 0.03 + fStack_d8;
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar40,SStack_100.Item4,0x3f800000,"bottom of the hand above the baseplate bottom",0,"mm", &pUStack_e8);
			if (this != null) {
				fVar33 = Wardraft_Dev_AmmoHold_Profile.Mid(this,UVar55.y);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar36 - fVar33,0x41000000,0x3f800000,"palm centred on the mag (front)",1,"mm",&pUStack_e8);
				fVar33 = Wardraft_Dev_AmmoHold_Profile.Mid(this,UVar55.y);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar36 - fVar33,0xc1000000,0x3f800000,"palm centred on the mag (back)",0,"mm",&pUStack_e8);
				fVar33 = Wardraft_Dev_AmmoHold_Profile.Mid(this,UVar55.y);
				fStack_d8 = fStack_d8 + (fVar36 - fVar33) * (fVar36 - fVar33) * 0.05;
				uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__PadGap_16_8(0,&pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40400000,0x3f800000,"thumb pad gap",1,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar27,0x40800000,0x3f800000,"thumb tip near side x",0,"mm", &pUStack_e8);
				uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(2,1,&pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40400000,0x3f800000,"grip gap (mid)",1,"mm", &pUStack_e8);
				uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(2,2,&pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40400000,0x3f800000,"grip gap (tip)",1,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar29,0xc0800000,0x3f800000,"grip tip far side x",1,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar29,0xc1e00000,0x3f800000,"grip tip not past the far face x",0,"mm", &pUStack_e8);
				fVar33 = Wardraft_Dev_AmmoHold_Profile.Front(this,fVar34);
				uVar41 = 0x3f800000;
				uVar24 = 0xc0400000;
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar35 - fVar33,"grip tip behind the front edge",1,"mm",&pUStack_e8);
				pUVar22 = pWVar6.grip;
				if (pUVar22 != null) {
					iVar17 = 0;
					fVar33 = -3.4028235e+38;
					do {
						if ((int)pUVar22.Length <= iVar17) {
							if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0xc0400000,0x3f800000,"grip round the front",0,"mm", &pUStack_e8);
							uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(1,1,&pUStack_e8);
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40400000,0x3f800000,"index gap (mid)",1,"mm", &pUStack_e8);
							uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(1,2,&pUStack_e8);
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40400000,0x3f800000,"index gap (tip)",1,"mm", &pUStack_e8);
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar28,0xc0000000,0x3f800000,"index tip far side x",1,"mm", &pUStack_e8);
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar28,0xc1e00000,0x3f800000,"index tip not past the far face x",0,"mm", &pUStack_e8);
							fVar33 = Wardraft_Dev_AmmoHold_Profile.Front(this,yMm);
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar43 - fVar33,0xc0400000,0x3f800000,"index tip behind the front edge",1, "mm",&pUStack_e8);
							pUVar22 = pWVar6.index;
							if (pUVar22 != null) {
								if ((int)pUVar22.Length == 0) goto LAB_028a683c;
								if (pUVar22[0] != null) {
									UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
									fVar50 = UVar54.z;
									fVar33 = UVar54.y;
									Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,&pUStack_e8);
									pUVar22 = pWVar6.grip;
									if (pUVar22 != null) {
										if ((int)pUVar22.Length == 0) goto LAB_028a683c;
										if (pUVar22[0] != null) {
											UVar54 = UnityEngine_Transform.get_position(pUVar22[0]);
											fVar53 = UVar54.z;
											fVar47 = UVar54.y;
											Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,&pUStack_e8);
											fVar33 = fVar33 - fVar47;
											fVar50 = fVar50 - fVar53;
											UVar54 = Wardraft_Dev_AmmoHold_Profile.Tangent(this,UVar55.y);
											fVar25 = UVar54.z;
											fVar53 = UVar54.y;
											fVar47 = UVar54.x;
											fVar26 = 0.0;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar28 = SQRT((fVar50 * fVar50 + fVar33 * fVar33 + 0.0) * (fVar25 * fVar25 + fVar47 * fVar47 + fVar53 * fVar53));
											if (1e-15 <= fVar28) {
												fVar28 = (fVar50 * fVar25 + fVar47 * 0.0 + fVar33 * fVar53) / fVar28;
												fVar33 = fVar28;
												if (1.0 < fVar28) {
													fVar33 = 1.0;
												}
												if (fVar28 < -1.0) {
													fVar33 = -1.0;
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												dVar38 = (double)FUN_05699c10((double)fVar33);
												fVar26 = (float)dVar38 * 57.29578;
											}
											Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar26,0x41c80000,0x3e99999a,"knuckles along the curve",1, "deg",&pUStack_e8);
											Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(UVar55.z,SStack_100.Item5,0x3f800000,"top of the hand",1, "mm",&pUStack_e8);
											Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar37 - UVar55.y,0x41200000,0x3f800000,"wrist below palm",1, "mm",&pUStack_e8);
											Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar42 - fVar36,0xc1200000,0x3f800000,"wrist behind palm",1, "mm",&pUStack_e8);
											goto LAB_028a6988;
										}
									}
								}
							}
							break;
						}
						iVar18 = 0;
						do {
							fVar47 = (float)uVar41;
							fVar50 = (float)uVar24;
							if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar34 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(2,iVar17,&pUStack_e8);
							fVar25 = fVar50;
							fVar26 = fVar47;
							fVar35 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(2,iVar17,&pUStack_e8);
							fVar40 = (float)iVar18 * 0.5;
							fVar53 = fVar40;
							if (1.0 < fVar40) {
								fVar53 = 1.0;
							}
							if (fVar40 < 0.0) {
								fVar53 = 0.0;
							}
							uVar24 = (ulong)(uint)(fVar50 + fVar53 * (fVar25 - fVar50));
							uVar21 = (ulong)(uint)(fVar47 + fVar53 * (fVar26 - fVar47));
							Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(fVar34 + fVar53 * (fVar35 - fVar34),&pUStack_e8);
							uVar41 = uVar21;
							fVar50 = Wardraft_Dev_AmmoHold_Profile.Front(this,(float)uVar24);
							fVar50 = (float)uVar21 - fVar50;
							iVar18 = iVar18 + 1;
							if (fVar33 <= fVar50) {
								fVar33 = fVar50;
							}
						} while (iVar18 != 3);
						pUVar22 = pWVar6.grip;
						iVar17 = iVar17 + 1;
					} while (pUVar22 != null);
				}
			}
			break;
		case 3:
			if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_AmmoHold.<Measure>g__Pad_16_7(0,&pUStack_e8);
			UVar55.y = (float)Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(&pUStack_e8);
			uVar41 = uVar24;
			fVar25 = fVar32;
			Wardraft_Dev_AmmoHold.<Measure>g__Pad_16_7(1,&pUStack_e8);
			fVar36 = (float)Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(&pUStack_e8);
			uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__PadGap_16_8(0,&pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40200000,0x41c80000,"thumb pad gap",1,"mm", &pUStack_e8);
			uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__PadGap_16_8(1,&pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40200000,0x3f800000,"index pad gap",1,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar24,0x3f800000,0x3f800000,"thumb pad on brass z",0,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar24,0x41700000,0x3f800000,"thumb pad on brass z",1,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar41,0x3f800000,0x3f800000,"index pad on brass z",0,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar41,0x41700000,0x3f800000,"index pad on brass z",1,"mm", &pUStack_e8);
			UVar55.z = (float)uVar24 + -7.0;
			fVar34 = (float)uVar41 + -8.0;
			fStack_d8 = fVar34 * fVar34 * 0.05 + UVar55.z * UVar55.z * 0.05 + fStack_d8;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar55.z = SQRT((UVar55.y * UVar55.y + fVar32 * fVar32) * (fVar36 * fVar36 + fVar25 * fVar25));
			fVar34 = 0.0;
			if (1e-15 <= UVar55.z) {
				UVar55.z = (UVar55.y * fVar36 + fVar32 * fVar25) / UVar55.z;
				if (UVar55.z < -1.0) {
					UVar55.z = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar38 = (double)FUN_05699c10((double)UVar55.z);
				fVar34 = (float)dVar38 * 57.29578;
			}
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar34,0x43160000,0x3e99999a,"thumb pad opposite index pad",0,"deg", &pUStack_e8);
			UVar55.y = (UVar55.y + fVar36) * 0.5;
			fVar25 = (fVar32 + fVar25) * 0.5;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar36 = 4.0;
			UVar55.z = 1.0;
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(SQRT(UVar55.y * UVar55.y + fVar25 * fVar25),"pads centred on the shell axis",1, "mm",&pUStack_e8);
			pWVar4 = pWStack_a8;
			if (plStack_b0 == (long *)0x0) break;
			if (*(uint *)(plStack_b0 + 3) == 0) goto LAB_028a683c;
			if (plStack_b0[4] == 0) break;
			if (*(uint *)(plStack_b0 + 3) < 2) goto LAB_028a683c;
			if (plStack_b0[5] == 0) break;
			iVar17 = *(int *)(plStack_b0[5] + 0x18);
			uVar13 = *(int *)(plStack_b0[4] + 0x18) - 1;
			fVar34 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(0,uVar13,&pUStack_e8);
			fVar25 = UVar55.z;
			UVar55.y = fVar36;
			fVar35 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(0,uVar13,&pUStack_e8);
			if (pWVar4 == null) break;
			UVar55.z = UVar55.z + (fVar25 - UVar55.z) * 0.8;
			UVar55.y = fVar36 + (UVar55.y - fVar36) * 0.8;
			UVar55.x = fVar34 + (fVar35 - fVar34) * 0.8;
			fVar25 = Wardraft_Dev_HandPoseFit.SignedDistance(pWVar4,UVar55);
			if (plStack_b0 == (long *)0x0) break;
			if ((int)plStack_b0[3] == 0) goto LAB_028a683c;
			lVar9 = plStack_b0[4];
			if (lVar9 == 0) break;
			if (*(uint *)(lVar9 + 0x18) <= uVar13) goto LAB_028a683c;
			uVar2 = iVar17 - 1;
			fVar35 = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(*(undefined8 *)(lVar9 + (long)(int)uVar13 * 8 + 0x20),&pUStack_e8);
			pWVar4 = pWStack_a8;
			fVar40 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(1,uVar2,&pUStack_e8);
			fVar36 = UVar55.z;
			fVar34 = UVar55.y;
			fVar32 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(1,uVar2,&pUStack_e8);
			if ((pWVar4 == null) || (UVar54.z = UVar55.z + (fVar36 - UVar55.z) * 0.8, UVar54.y = UVar55.y + (fVar34 - UVar55.y) * 0.8, UVar54.x = fVar40 + (fVar32 - fVar40) * 0.8, UVar55.y = Wardraft_Dev_HandPoseFit.SignedDistance(pWVar4,UVar54), plStack_b0 == (long *)0x0)) break;
			if (*(uint *)(plStack_b0 + 3) < 2) goto LAB_028a683c;
			lVar9 = plStack_b0[5];
			if (lVar9 == 0) break;
			if (*(uint *)(lVar9 + 0x18) <= uVar2) goto LAB_028a683c;
			fVar36 = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(*(undefined8 *)(lVar9 + (long)(int)uVar2 * 8 + 0x20),&pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1((fVar25 - fVar35) * 1000.0,0x40400000,0x3f800000,"thumb tip on the shell",1, "mm",&pUStack_e8);
			uVar12 = 0x40400000;
			uVar39 = 0x3f800000;
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1((UVar55.y - fVar36) * 1000.0,"index tip on the shell",1,"mm", &pUStack_e8);
			pWVar4 = pWStack_a8;
			p_00.x = Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(0,uVar13,&pUStack_e8);
			if ((pWVar4 == null) || (p_00.y = (undefined4)uVar12, p_00.z = (float)uVar39, fVar25 = Wardraft_Dev_HandPoseFit.SignedDistance(pWVar4,p_00), plStack_b0 == (long *)0x0)) break;
			if ((int)plStack_b0[3] == 0) goto LAB_028a683c;
			lVar9 = plStack_b0[4];
			if (lVar9 == 0) break;
			if (*(uint *)(lVar9 + 0x18) <= uVar13) goto LAB_028a683c;
			UVar55.y = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(*(undefined8 *)(lVar9 + (long)(int)uVar13 * 8 + 0x20),&pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1((fVar25 - UVar55.y) * 1000.0,0x3fc00000,0x3f800000,"thumb base off the shell",0, "mm",&pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0x41000000,0x3f800000,"palm clear of the shell",0,"mm", &pUStack_e8);
			fVar33 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(2,0,&pUStack_e8);
			fVar25 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(2,1,&pUStack_e8);
			UVar55.y = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(2,2,&pUStack_e8);
			if (UVar55.y <= fVar25) {
				fVar25 = UVar55.y;
			}
			if (fVar25 <= fVar33) {
				fVar33 = fVar25;
			}
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0x3f000000,0x3f800000,"back fingers clear of the shell",0,"mm", &pUStack_e8);
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0x40e00000,0x3f800000,"middle finger lightly behind it",1,"mm", &pUStack_e8);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pose,null);
			if (bVar5) {
				if (pose == null) break;
				fVar33 = (pose.grip).curl.x;
				if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0x425c0000,0x3e99999a,"back fingers curled (knuckle)",0,"deg", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1((pose.grip).curl.y,0x42820000,0x3e99999a,"back fingers curled (mid)",0, "deg",&pUStack_e8);
			}
			if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar33 = (float)Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(fVar53,&pUStack_e8);
			fVar33 = fVar33 - fVar26;
			fVar50 = fVar50 - fVar37;
			fVar47 = fVar47 - fVar42;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar53 = SQRT(fVar47 * fVar47 + fVar33 * fVar33 + fVar50 * fVar50);
			if (fVar53 <= 1e-05) {
				pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar33 = (pUVar15.zeroVector).x;
				fVar50 = (pUVar15.zeroVector).y;
				fVar47 = (pUVar15.zeroVector).z;
			}
			else {
				fVar33 = fVar33 / fVar53;
				fVar50 = fVar50 / fVar53;
				fVar47 = fVar47 / fVar53;
			}
			pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
			Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar47 * (pUVar15.forwardVector).z + fVar33 * (pUVar15.forwardVector).x + fVar50 * (pUVar15.forwardVector).y,0x3f19999a, 0x43c80000,"shell along the fingers",0,"",&pUStack_e8);
			pSVar11 = Wardraft_Dev_AmmoHold.KeyOf(pUStack_e8,method_08);
			bVar5 = System_String.op_Equality(pSVar11,"BadgerRound");
			pSVar11 = "shell sticks out past the fingertips";
			fVar53 = 35.6;
			if (!bVar5) {
				fVar53 = 70.0;
			}
			fVar37 = (0.0 - fVar28) * fVar33 + (0.0 - yMm) * fVar50 + fVar47 * (fVar53 - fVar43);
			uVar27 = 0x41000000;
			if (!bVar5) {
				uVar27 = 0x41a00000;
			}
			if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar12 = 0;
			goto LAB_028a6984;
		case 5:
			if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_03 = extraout_x1_02;
			}
			pSVar11 = Wardraft_Dev_AmmoHold.KeyOf(pUVar19,method_03);
			Wardraft_Dev_AmmoHold.Heights(&SStack_100,5,pSVar11,method_09);
			fVar50 = SStack_100.Item1;
			pSVar11 = Wardraft_Dev_AmmoHold.KeyOf(pUStack_e8,method_05);
			if (pSVar11 != null) {
				bVar5 = System_String.StartsWith(pSVar11,"Osprey");
				fVar47 = 17.2;
				if (!bVar5) {
					fVar47 = 18.3;
				}
				if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
				}
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar33,0x40400000,0x40800000,"palm gap",1,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(UVar55.y,SStack_100.Item2,0x3f800000,"palm under the base",1,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(UVar55.y,fVar50,0x3f800000,"palm under the base",0,"mm", &pUStack_e8);
				fStack_d8 = (UVar55.y - SStack_100.Item3) * (UVar55.y - SStack_100.Item3) * 0.05 + fStack_d8;
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar36,0x41400000,0x3f800000,"palm centred along (front)",1,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar36,0xc1400000,0x3f800000,"palm centred along (back)",0,"mm", &pUStack_e8);
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(ABS(fVar25),0x41400000,0x3f800000,"palm centred across",1,"mm", &pUStack_e8);
				if (plStack_b0 != (long *)0x0) {
					fVar33 = 1.4013e-45;
					do {
						if ((int)plStack_b0[3] == 0) goto LAB_028a683c;
						if (plStack_b0[4] == 0) break;
						if (*(int *)(plStack_b0[4] + 0x18) <= (int)fVar33) {
							if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar41 = (ulong)(uint)(fVar47 + -6.0);
							uVar12 = 0;
							Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar27,uVar41,0x3f800000,"thumb tip on the near side x",0,"mm", &pUStack_e8);
							uVar13 = 1;
							plVar8 = plStack_b0;
							goto LAB_028a64d8;
						}
						SStack_100.Item1 = fVar33;
						pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_100);
						pSVar11 = System_String.Format("thumb seg {0} gap",pIVar10);
						if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
						}
						uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(0,fVar33,&pUStack_e8);
						Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,0x40400000,0x40000000,pSVar11,1,"mm",&pUStack_e8);
						fVar33 = (float)((int)fVar33 + 1);
					} while (plStack_b0 != (long *)0x0);
				}
			}
			break;
		default:
			goto LAB_028a6988;
		}
		LAB_028a6478:
		ThrowNullReferenceException();
		while( true ) {
			fVar33 = 0.0;
			while( true ) {
				pSVar11 = "{0} seg {1} gap";
				uVar45 = (undefined4)((ulong)uVar12 >> 0x20);
				uVar27 = (undefined4)(uVar41 >> 0x20);
				if ((uint)plVar8[3] <= uVar13) goto LAB_028a683c;
				if (plVar8[(long)(int)uVar13 + 4] == 0) goto LAB_028a6478;
				if (*(int *)(plVar8[(long)(int)uVar13 + 4] + 0x18) <= (int)fVar33) break;
				ppSVar1 = &"index";
				if (uVar13 != 1) {
					ppSVar1 = &"grip";
				}
				pSVar20 = *ppSVar1;
				SStack_100.Item1 = fVar33;
				pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_100);
				pSVar11 = System_String.Format(pSVar11,pSVar20,pIVar10);
				if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
				}
				uVar39 = Wardraft_Dev_AmmoHold.<Measure>g__SegGap_16_6(uVar13,fVar33,&pUStack_e8);
				uVar41 = 0;
				uVar12 = 0;
				Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar39,0x40400000,0x40000000,pSVar11,1,"mm",&pUStack_e8);
				fVar33 = (float)((int)fVar33 + 1);
				plVar8 = plStack_b0;
				if (plStack_b0 == (long *)0x0) goto LAB_028a6478;
			}
			uVar13 = uVar13 + 1;
			if (uVar13 == 3) break;
		LAB_028a64d8:
			if (plVar8 == (long *)0x0) goto LAB_028a6478;
		}
		if ((uint)plVar8[3] < 2) {
		LAB_028a683c:
			ThrowIndexOutOfRangeException();
		}
		lVar9 = plVar8[5];
		if (lVar9 == 0) goto LAB_028a6478;
		if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_028a683c;
		if (*(UnityEngine_Transform_o **)(lVar9 + 0x28) == null) goto LAB_028a6478;
		UVar54 = UnityEngine_Transform.get_position(*(UnityEngine_Transform_o **)(lVar9 + 0x28));
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,CONCAT44(uVar27,UVar54.y),CONCAT44(uVar45,UVar54.z),&pUStack_e8);
		uVar24 = (ulong)(uint)-(fVar47 + -8.0);
		uVar45 = 0;
		uVar41 = uVar24;
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,uVar24,0x3f800000,"index middle joint on the far side x",1,"mm",&pUStack_e8);
		uVar27 = (undefined4)(uVar41 >> 0x20);
		if (plStack_b0 == (long *)0x0) goto LAB_028a6478;
		if (*(uint *)(plStack_b0 + 3) < 3) goto LAB_028a683c;
		lVar9 = plStack_b0[6];
		if (lVar9 == 0) goto LAB_028a6478;
		if (*(uint *)(lVar9 + 0x18) < 2) goto LAB_028a683c;
		if (*(UnityEngine_Transform_o **)(lVar9 + 0x28) == null) goto LAB_028a6478;
		UVar54 = UnityEngine_Transform.get_position(*(UnityEngine_Transform_o **)(lVar9 + 0x28));
		uVar12 = Wardraft_Dev_AmmoHold.<Measure>g__L_16_0(UVar54.x,CONCAT44(uVar27,UVar54.y),CONCAT44(uVar45,UVar54.z),&pUStack_e8);
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar12,uVar24,0x3f800000,"grip middle joint on the far side x",1,"mm",&pUStack_e8);
		pSVar11 = Wardraft_Dev_AmmoHold.KeyOf(pUStack_e8,method_06);
		if (pSVar11 == null) goto LAB_028a6478;
		bVar5 = System_String.StartsWith(pSVar11,"Osprey");
		fVar33 = -(fVar47 + -8.0);
		if (!bVar5) {
			fVar33 = 0.0;
		}
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(uVar29,fVar33,0x3f800000,"grip tip on the far side x",1,"mm",&pUStack_e8);
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar28,fVar33,0x3f800000,"index tip on the far side x",1,"mm",&pUStack_e8);
		pSVar11 = Wardraft_Dev_AmmoHold.KeyOf(pUStack_e8,method_07);
		if (pSVar11 == null) goto LAB_028a6478;
		bVar5 = System_String.StartsWith(pSVar11,"Osprey");
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
		}
		uVar27 = 0xc2c90000;
		if (!bVar5) {
			uVar27 = 0xc154cccc;
		}
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar34,uVar27,0x3f800000,"grip tip up the side",0,"mm",&pUStack_e8);
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(yMm,uVar27,0x3f800000,"index tip up the side",0,"mm",&pUStack_e8);
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(UVar55.z,SStack_100.Item5,0x3f800000,"top of the hand",1,"mm", &pUStack_e8);
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar40,SStack_100.Item4,0x3f800000,"bottom of the hand",0,"mm", &pUStack_e8);
		uVar27 = 0x41700000;
		fVar37 = fVar37 - UVar55.y;
		uVar12 = 1;
		pSVar11 = "wrist not above the palm";
		LAB_028a6984:
		Wardraft_Dev_AmmoHold.<Measure>g__Rule_16_1(fVar37,uVar27,0x3f800000,pSVar11,uVar12,"mm",&pUStack_e8);
		LAB_028a6988:
		fStack_cc = fStack_d8;
		pSVar11 = 0x0;
		if (pSStack_c0 != null) {
			pSVar11 =  (*(pSStack_c0.klass.vtable)._3_ToString.methodPtr) (pSStack_c0,(pSStack_c0.klass.vtable)._3_ToString.method);
		}
		pSVar20 = "";
		if (pSVar11 != null) {
			pSVar20 = pSVar11;
		}
		uStack_c8 = SUB81(pSVar20,0);
		uStack_c7 = (undefined7)((ulong)pSVar20 >> 8);
		func_0x026009b8(&uStack_c8);
		WVar3.cost = fStack_cc;
		WVar3._0_4_ = uStack_d0;
		WVar3.text._0_1_ = uStack_c8;
		WVar3.text._1_7_ = uStack_c7;
		return WVar3;
	}

	public static float Cost(HandPoseFit fit, HandPoseFit.Hands h, HandGrabPoint point, bool left, AmmoHold.Style style, Transform root)
	{
		int kind;
		UnityEngine_Transform_o *frame;
		Wardraft_Interaction_HandPose_o *pose;
		MethodInfo *in_x7;
		float fVar1;
		Wardraft_Dev_AmmoHold_Report_o WVar2;
		Wardraft_Dev_HandPoseFit_Result_o WStack_b8;

		if ((Wardraft_Dev_HandPoseFit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HandPoseFit.Pose(h,point,left,0.0,(System_Nullable_Vector3__o)ZEXT816(0));
		kind = Wardraft_Dev_HandPoseFit.KindOf(point);
		if ((point != null) && (frame = UnityEngine_Component.get_transform(point), fit != null)) {
			Wardraft_Dev_HandPoseFit.Evaluate(&WStack_b8,fit,h,left,kind,1.0,frame);
			pose = Wardraft_Interaction_HandGrabPoint.GetPose(point,left);
			if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AmmoHold_TypeInfo);
			}
			fVar1 = (WStack_b8.maxClipMm + -2.0) * (WStack_b8.maxClipMm + -2.0) * 10.0;
			if (WStack_b8.maxClipMm <= 2.0) {
				fVar1 = 0.0;
			}
			WVar2 = Wardraft_Dev_AmmoHold.Measure(fit,h,left,style,root,pose,false,0.0,in_x7);
			return WStack_b8.cost + fVar1 + WVar2.cost;
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_object__object__o *this;
		Wardraft_Dev_AmmoHold_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_AmmoHold_Profile>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<Transform,_AmmoHold_Profile>__ctor__);
		Wardraft_Dev_AmmoHold.profiles = this;
		pWVar4 = Wardraft_Dev_AmmoHold_TypeInfo.static_fields;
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

	[CompilerGenerated]
	internal static Vector3 <Measure>g__L|16_0(Vector3 w, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		UnityEngine_Vector3_o UVar1;

		if (*param_4 != null) {
			UVar1.y = (float)param_2;
			UVar1.x = (float)param_1;
			UVar1.z = param_3;
			UVar1 = UnityEngine_Transform.InverseTransformPoint(*param_4,UVar1);
			return *(float *)(param_4 + 1) * UVar1.x * 1000.0;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <Measure>g__Rule|16_1(string name, float value, float limit, bool isMax, float weight = 1, string unit = "mm", ref AmmoHold.<>c__DisplayClass16_0 )
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_Object_array *args;
		long lVar3;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		undefined8 uVar6;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar7;
		float fVar8;
		float fVar9;
		float fStack_78;
		float fStack_74;

		fVar8 = param_1 - param_2;
		if ((param_5 & 1) == 0) {
			fVar8 = param_2 - param_1;
		}
		bVar2 = System_String.op_Equality(param_6,"");
		fVar9 = *(float *)(param_7 + 0xc) * 0.033;
		if (!bVar2) {
			fVar9 = *(float *)(param_7 + 0xc);
		}
		if (0.0 < fVar8) {
			*(float *)(param_7 + 0x10) = fVar8 * fVar8 * param_3 + *(float *)(param_7 + 0x10);
		}
		if (fVar9 < fVar8) {
			*(undefined1 *)(param_7 + 0x18) = 0;
		}
		this = *(System_Text_StringBuilder_o **)(param_7 + 0x28);
		if (this == null) {
			return;
		}
		args = func_0x02600adc(object___TypeInfo,6);
		pSVar5 = "{0}{1} {2:F1}{3} ({4} {5:0.##}); ";
		ppSVar1 = &"";
		if (fVar9 < fVar8) {
			ppSVar1 = &"!";
		}
		pSVar7 = *ppSVar1;
		if ((pSVar7 != null) && (lVar3 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_028a6f08:
			uVar6 = func_0x02600cac();
			FUN_02600b5c(uVar6,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar7;
			func_0x026009b8(args.m_Items,pSVar7);
			if ((param_4 != null) && (lVar3 = func_0x02600b70(param_4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028a6f08;
			if (1 < (uint)args.Length) {
				args[1] = param_4;
				func_0x026009b8(args.m_Items + 1,param_4);
				fStack_74 = param_1;
				pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_74);
				if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028a6f08;
				if (2 < (uint)args.Length) {
					args[2] = pIVar4;
					func_0x026009b8(args.m_Items + 2,pIVar4);
					if ((param_6 != null) && (lVar3 = func_0x02600b70(param_6,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028a6f08;
					if (3 < (uint)args.Length) {
						args[3] = param_6;
						func_0x026009b8(args.m_Items + 3,param_6);
						ppSVar1 = &"<=";
						if ((param_5 & 1) == 0) {
							ppSVar1 = &">=";
						}
						pSVar7 = *ppSVar1;
						if ((pSVar7 != null) && (lVar3 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028a6f08;
						if (4 < (uint)args.Length) {
							args[4] = pSVar7;
							func_0x026009b8(args.m_Items + 4,pSVar7);
							fStack_78 = param_2;
							pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_78);
							if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_028a6f08;
							if (5 < (uint)args.Length) {
								args[5] = pIVar4;
								func_0x026009b8(args.m_Items + 5,pIVar4);
								pSVar5 = System_String.Format(pSVar5,args);
								System_Text_StringBuilder.Append(this,pSVar5);
								return;
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	internal static void <Measure>g__Soft|16_2(float value, float target, float weight, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		*(float *)(param_4 + 0x10) = (param_1 - param_2) * (param_1 - param_2) * param_3 + *(float *)(param_4 + 0x10);
		return;
	}

	[CompilerGenerated]
	internal static float <Measure>g__Rad|16_3(Transform t, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__float__o *this;
		float fStack_24;

		fStack_24 = 0.0;
		if ((*(long *)(param_2 + 0x30) != 0) && (this = *(System_Collections_Generic_Dictionary_object__float__o **) (*(long *)(param_2 + 0x30) + 0x48), this != null)) {
			bVar1 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue(this,param_1,&fStack_24,  Method_System_Collections_Generic_Dictionary<Transform,_float>_TryGetValue__);
			if (!bVar1) {
				fStack_24 = 0.008;
			}
			return fStack_24;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Measure>g__SegA|16_4(int f, int i, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		long lVar1;
		undefined8 uStack_30;
		undefined4 uStack_28;

		lVar1 = *(long *)(param_3 + 0x38);
		if (lVar1 != 0) {
			if (*(uint *)(lVar1 + 0x18) <= param_1) {
		LAB_028a6a94:
				ThrowIndexOutOfRangeException();
			}
			lVar1 = *(long *)(lVar1 + (long)(int)param_1 * 8 + 0x20);
			if (lVar1 != 0) {
				if (*(uint *)(lVar1 + 0x18) <= param_2) goto LAB_028a6a94;
				lVar1 = *(long *)(lVar1 + (long)(int)param_2 * 8 + 0x20);
				if (lVar1 != 0) {
					uStack_28 = 0;
					uStack_30 = 0;
					if (pcRam0000000005e1b320 == (code *)0x0) {
						pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b320)(lVar1,&uStack_30);
					return (undefined4)uStack_30;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Measure>g__SegB|16_5(int f, int i, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		long lVar5;

		uVar3 = (uint)param_2;
		lVar5 = *(long *)(param_3 + 0x38);
		if (lVar5 != 0) {
			if (*(uint *)(lVar5 + 0x18) <= param_1) goto LAB_028a6b5c;
			lVar5 = *(long *)(lVar5 + (long)(int)param_1 * 8 + 0x20);
			if (lVar5 != 0) {
				uVar2 = *(uint *)(lVar5 + 0x18);
				uVar1 = uVar3 + 1;
				if ((int)uVar1 < (int)uVar2) {
					if (uVar2 <= uVar1) {
		LAB_028a6b5c:
						ThrowIndexOutOfRangeException();
					}
					pUVar4 = *(UnityEngine_Transform_o **)(lVar5 + (long)(int)uVar1 * 8 + 0x20);
				}
				else {
					if (uVar2 <= uVar3) goto LAB_028a6b5c;
					pUVar4 = *(UnityEngine_Transform_o **)(lVar5 + (long)(int)uVar3 * 8 + 0x20);
					if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						param_2 = extraout_x1_00;
					}
					pUVar4 = Wardraft_Dev_AmmoHold.Tip(pUVar4,param_2);
				}
				if (pUVar4 != null) {
					if (pcRam0000000005e1b320 == (code *)0x0) {
						pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b320)(pUVar4,&stack0xffffffffffffffd0);
					return 0;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <Measure>g__SegGap|16_6(int f, int i, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		long lVar1;
		undefined8 uVar2;
		Wardraft_Dev_HandPoseFit_o *this;
		int iVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o p;
		float fVar7;

		p.z = param_3;
		if ((bRam0000000005e09e34 & 1) == 0) {
			func_0x02600a0c(&Wardraft_Dev_AmmoHold_TypeInfo);
			bRam0000000005e09e34 = 1;
			p.z = param_3;
		}
		lVar1 = *(long *)(param_6 + 0x38);
		if (lVar1 != 0) {
			if (*(uint *)(lVar1 + 0x18) <= param_4) {
		LAB_028a71ac:
				ThrowIndexOutOfRangeException();
			}
			lVar1 = *(long *)(lVar1 + (long)(int)param_4 * 8 + 0x20);
			if (lVar1 != 0) {
				if (*(uint *)(lVar1 + 0x18) <= param_5) goto LAB_028a71ac;
				uVar2 = *(undefined8 *)(lVar1 + (long)(int)param_5 * 8 + 0x20);
				if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar4 = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(uVar2,param_6);
				iVar3 = 0;
				fVar11 = 3.4028235e+38;
				while( true ) {
					this = *(Wardraft_Dev_HandPoseFit_o **)(param_6 + 0x40);
					if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar5 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(param_4,param_5,param_6);
					fVar7 = param_2;
					fVar8 = p.z;
					fVar6 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(param_4,param_5,param_6);
					fVar9 = (float)iVar3 * 0.5;
					fVar10 = fVar9;
					if (1.0 < fVar9) {
						fVar10 = 1.0;
					}
					if (fVar9 < 0.0) {
						fVar10 = 0.0;
					}
					if (this == null) break;
					p.z = p.z + fVar10 * (fVar8 - p.z);
					p.y = param_2 + fVar10 * (fVar7 - param_2);
					p.x = fVar5 + fVar10 * (fVar6 - fVar5);
					fVar7 = Wardraft_Dev_HandPoseFit.SignedDistance(this,p);
					param_2 = 1000.0;
					fVar7 = (fVar7 - fVar4) * 1000.0;
					iVar3 = iVar3 + 1;
					if (fVar7 <= fVar11) {
						fVar11 = fVar7;
					}
					if (iVar3 == 3) {
						return fVar11;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <Measure>g__Pad|16_7(int f, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		int iVar1;
		long lVar2;
		float fVar3;
		float fVar4;

		lVar2 = *(long *)(param_2 + 0x38);
		if (lVar2 != 0) {
			lVar2 = *(long *)(lVar2 + (long)(int)param_1 * 8 + 0x20);
			if (lVar2 != 0) {
				iVar1 = *(int *)(lVar2 + 0x18) + -1;
				if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar3 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegA_16_4(param_1,iVar1,param_2);
				fVar4 = (float)Wardraft_Dev_AmmoHold.<Measure>g__SegB_16_5(param_1,iVar1,param_2);
				return fVar3 + (fVar4 - fVar3) * 0.55;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <Measure>g__PadGap|16_8(int f, ref AmmoHold.<>c__DisplayClass16_0 )
	{
		long lVar1;
		Wardraft_Dev_HandPoseFit_o *this;
		float fVar3;
		UnityEngine_Vector3_o p;
		float fVar2;

		this = *(Wardraft_Dev_HandPoseFit_o **)(param_5 + 0x40);
		if ((Wardraft_Dev_AmmoHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		p.x = Wardraft_Dev_AmmoHold.<Measure>g__Pad_16_7(param_4,param_5);
		if (this != null) {
			p.y = (float)param_2;
			p.z = param_3;
			fVar2 = Wardraft_Dev_HandPoseFit.SignedDistance(this,p);
			lVar1 = *(long *)(param_5 + 0x38);
			if (lVar1 != 0) {
				if (param_4 < *(uint *)(lVar1 + 0x18)) {
					lVar1 = *(long *)(lVar1 + (long)(int)param_4 * 8 + 0x20);
					if (lVar1 == 0) goto LAB_028a700c;
					if ((int)*(long *)(lVar1 + 0x18) != 0) {
						fVar3 = (float)Wardraft_Dev_AmmoHold.<Measure>g__Rad_16_3(*(undefined8 *) (lVar1 + ((*(long *)(lVar1 + 0x18) << 0x20) + -0x100000000 >> 0x1d) + 0x20),param_5);
						return (fVar2 - fVar3) * 1000.0;
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_028a700c:
		ThrowNullReferenceException();
	}
}

