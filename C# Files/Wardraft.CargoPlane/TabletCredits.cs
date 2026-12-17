// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct TabletCredits.Row // TypeDefIndex: 354
{
	// Fields
	public bool header; // 0x0
	public string title; // 0x8
	public string[] lines; // 0x10
}

// Namespace: Wardraft.CargoPlane
public static class TabletCredits // TypeDefIndex: 355
{
	// Fields
	private const int LineChars = 66;
	private static List<TabletCredits.Row> rows; // 0x0

	// Properties
	public static IReadOnlyList<TabletCredits.Row> Rows { get; }

	// Methods

	public static IReadOnlyList<TabletCredits.Row> get_Rows()
	{
		if (Wardraft_CargoPlane_TabletCredits.rows == null) {
			Wardraft_CargoPlane_TabletCredits.Load(method);
		}
		return  Wardraft_CargoPlane_TabletCredits.rows;
	}

	private static string[] Wrap(string s)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		ushort uVar3;
		System_Collections_Generic_List_object__o *this;
		System_String_array *pSVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		long lVar7;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar8;
		System_String_o **ppSVar9;
		System_String_o *pSVar10;
		uint uVar11;
		uint uVar12;
		int iVar13;

		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		if ((s != null) && (pSVar4 = System_String.Split(s,0x20,0), pSVar4 != null)) {
			uVar11 = (uint)pSVar4.Length;
			pSVar6 = "";
			if (0 < (int)uVar11) {
				uVar12 = 0;
				do {
					pSVar10 = pSVar4[(int)uVar12];
					if (pSVar10 == null) goto LAB_026fc3f8;
					if (pSVar10._stringLength == 0) {
						if (pSVar6 == null) goto LAB_026fc3f8;
						if (0 < pSVar6._stringLength) {
							pSVar6 = System_String.Concat(pSVar6," ");
						}
					}
					else {
						while( true ) {
							if (pSVar6 == null) goto LAB_026fc3f8;
							if (pSVar10._stringLength < 0x43) break;
							pSVar5 = System_String.Trim(pSVar6);
							if (pSVar5 == null) goto LAB_026fc3f8;
							if (0 < pSVar5._stringLength) {
								pSVar6 = System_String.Trim(pSVar6);
								pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
								if (this == null) goto LAB_026fc3f8;
								pSVar8 = this._items;
								this._version = this._version + 1;
								if (pSVar8 == null) goto LAB_026fc3f8;
								uVar11 = this._size;
								if (uVar11 < (uint)pSVar8.Length) {
									this._size = uVar11 + 1;
									pSVar8[(int)uVar11] = pSVar6;
									func_0x026009b8();
									pSVar6 = "";
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(this,pSVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
									pSVar6 = "";
								}
							}
							uVar11 = 0x41;
							do {
								uVar3 = System_String.get_Chars(pSVar10,uVar11);
								if ((uVar3 == 0x2f) || (uVar3 = System_String.get_Chars(pSVar10,uVar11), uVar3 == 0x2d)) {
									iVar13 = 0x42;
									if (-2 < (int)uVar11) {
										iVar13 = uVar11 + 1;
									}
									goto LAB_026fc1d8;
								}
								bVar2 = 0x21 < uVar11;
								uVar11 = uVar11 - 1;
							} while (bVar2);
							iVar13 = 0x42;
		LAB_026fc1d8:
							pSVar5 = System_String.Substring(pSVar10,0,iVar13);
							pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
							if (this == null) goto LAB_026fc3f8;
							pSVar8 = this._items;
							this._version = this._version + 1;
							if (pSVar8 == null) goto LAB_026fc3f8;
							uVar11 = this._size;
							if (uVar11 < (uint)pSVar8.Length) {
								this._size = uVar11 + 1;
								pSVar8[(int)uVar11] = pSVar5;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
							}
							pSVar10 = System_String.Substring(pSVar10,iVar13);
							if (pSVar10 == null) goto LAB_026fc3f8;
						}
						if (0 < pSVar6._stringLength) {
							pSVar5 = System_String.TrimEnd(pSVar6);
							if (pSVar5 == null) goto LAB_026fc3f8;
							if (0x42 < pSVar5._stringLength + pSVar10._stringLength + 1) {
								pSVar6 = System_String.Trim(pSVar6);
								pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
								if (this == null) goto LAB_026fc3f8;
								pSVar8 = this._items;
								this._version = this._version + 1;
								if (pSVar8 == null) goto LAB_026fc3f8;
								uVar11 = this._size;
								if (uVar11 < (uint)pSVar8.Length) {
									this._size = uVar11 + 1;
									pSVar8[(int)uVar11] = pSVar6;
									func_0x026009b8();
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(this,pSVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
								}
								pSVar6 = "";
								if ("" == null) goto LAB_026fc3f8;
							}
						}
						ppSVar9 = &"";
						if ((0 < pSVar6._stringLength) && (bVar2 = System_String.EndsWith(pSVar6," "), !bVar2)) {
							ppSVar9 = &" ";
						}
						pSVar6 = System_String.Concat(pSVar6,*ppSVar9,pSVar10);
					}
					uVar11 = (uint)pSVar4.Length;
					uVar12 = uVar12 + 1;
				} while ((int)uVar12 < (int)uVar11);
			}
			if ((pSVar6 != null) && (pSVar10 = System_String.Trim(pSVar6), pSVar10 != null))
			{
				if (pSVar10._stringLength < 1) {
					if (this != null) {
		LAB_026fc410:
						pMVar1 = Method_System_Collections_Generic_List<string>_ToArray__;
						iVar13 = this._size;
						if (iVar13 == 0) {
							lVar7 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<string>_ToArray__ + 0x20) + 0xc0) + 0x10);
							if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
								lVar7 = func_0x025e34b4();
							}
							if (*(int *)(lVar7 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar7 = *(long *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x10);
							if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
								lVar7 = func_0x025e34b4();
							}
							pSVar4 = **(undefined8 **)(lVar7 + 0xb8);
						}
						else {
							lVar7 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<string>_ToArray__ + 0x20) + 0xc0) + 0x18);
							if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
								lVar7 = func_0x025e34b4();
							}
							pSVar4 = func_0x02600adc(lVar7,iVar13);
							System_Array.Copy(this._items,0,pSVar4,0, this._size);
						}
						return pSVar4;
					}
				}
				else {
					pSVar6 = System_String.Trim(pSVar6);
					pMVar1 = Method_System_Collections_Generic_List<string>_Add__;
					if (this != null) {
						pSVar8 = this._items;
						this._version = this._version + 1;
						if (pSVar8 != null) {
							uVar11 = this._size;
							if (uVar11 < (uint)pSVar8.Length) {
								this._size = uVar11 + 1;
								pSVar8[(int)uVar11] = pSVar6;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(this,pSVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
							}
							goto LAB_026fc410;
						}
					}
				}
			}
		}
		LAB_026fc3f8:
		ThrowNullReferenceException();
	}

	private static void Load()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_List_TabletCredits_Row__o *pSVar5;
		UnityEngine_Object_o *x;
		System_String_o *pSVar6;
		System_String_array *pSVar7;
		System_String_array *pSVar8;
		System_String_o *pSVar9;
		System_String_o *str2;
		MethodInfo *method_00;
		long lVar10;
		uint uVar11;
		System_String_o *pSStack_b0;
		System_String_array *pSStack_a8;
		Wardraft_CargoPlane_TabletCredits_Row_o WStack_a0;
		Wardraft_CargoPlane_TabletCredits_Row_o WStack_80;

		pSStack_b0 = 0x0;
		pSStack_a8 = 0x0;
		pSVar5 =  func_0x02600c80(System_Collections_Generic_List<TabletCredits_Row>_TypeInfo);
		System_Collections_Generic_List<TabletCredits_Row>.ctor(pSVar5,0x40, Method_System_Collections_Generic_List<TabletCredits_Row>__ctor__);
		Wardraft_CargoPlane_TabletCredits.rows = pSVar5;
		func_0x026009b8(Wardraft_CargoPlane_TabletCredits_TypeInfo.static_fields,pSVar5);
		x =  UnityEngine_Resources.Load<object>("CreditsData", Method_UnityEngine_Resources_Load<TextAsset>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (bVar4) {
			pSStack_b0 = "CREDITS FILE MISSING";
			pSVar5 = Wardraft_CargoPlane_TabletCredits.rows;
			pSStack_a8 = 0x0;
			func_0x026009b8(&pSStack_b0);
			pSStack_a8 = func_0x02600adc(string___TypeInfo,0);
			func_0x026009b8(&pSStack_a8,pSStack_a8);
			pMVar3 = Method_System_Collections_Generic_List<TabletCredits_Row>_Add__;
			if (pSVar5 != null) {
				WStack_a0.title = pSStack_b0;
				WStack_a0.header = true;
				WStack_a0._1_7_ = 0;
				WStack_a0.lines = pSStack_a8;
				lVar10 = *(long *)(pSVar5 + 0x10);
				*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
				if (lVar10 != 0) {
					uVar2 = *(uint *)(pSVar5 + 0x18);
					if (uVar2 < *(uint *)(lVar10 + 0x18)) {
						*(uint *)(pSVar5 + 0x18) = uVar2 + 1;
						lVar10 = lVar10 + (long)(int)uVar2 * 0x18;
						*(System_String_array **)(lVar10 + 0x30) = pSStack_a8;
						*(System_String_o **)(lVar10 + 0x28) = pSStack_b0;
						*(undefined8 *)(lVar10 + 0x20) = 1;
						func_0x026009b8(lVar10 + 0x28,0);
						return;
					}
					WStack_80.title = pSStack_b0;
					WStack_80.header = true;
					WStack_80._1_7_ = 0;
					WStack_80.lines = pSStack_a8;
					System_Collections_Generic_List<TabletCredits_Row>.AddWithResize(pSVar5,&WStack_80, *(MethodInfo_3683CE8 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
					return;
				}
			}
		}
		else if (((x != null) && (pSVar6 = UnityEngine_TextAsset.get_text(x), pSVar6 != null)) && (pSVar7 = System_String.Split(pSVar6,10,0), pSVar7 != null)) {
			uVar2 = (uint)pSVar7.Length;
			if (0 < (int)uVar2) {
				uVar11 = 0;
				do {
					if (uVar2 <= uVar11) {
		LAB_026fbfdc:
						ThrowIndexOutOfRangeException();
					}
					if ((pSVar7[(int)uVar11] == null) || (pSVar6 = System_String.Trim(pSVar7[(int)uVar11]), pSVar6 == null)) goto LAB_026fbfd8;
					if (pSVar6._stringLength != 0) {
						bVar4 = System_String.StartsWith(pSVar6,"##");
						if (bVar4) {
							pSVar5 = Wardraft_CargoPlane_TabletCredits.rows;
							pSStack_b0 = 0x0;
							pSStack_a8 = 0x0;
							pSVar6 = System_String.Substring(pSVar6,2);
							if ((pSVar6 == null) || (pSVar6 = System_String.Trim(pSVar6), pSVar6 == null)) goto LAB_026fbfd8;
							pSStack_b0 = System_String.ToUpperInvariant(pSVar6);
							func_0x026009b8(&pSStack_b0,pSStack_b0);
							pSStack_a8 = func_0x02600adc(string___TypeInfo,0);
							func_0x026009b8(&pSStack_a8,pSStack_a8);
							pMVar3 = Method_System_Collections_Generic_List<TabletCredits_Row>_Add__;
							if (pSVar5 == null) goto LAB_026fbfd8;
							WStack_a0.header = true;
							WStack_a0._1_7_ = 0;
							lVar10 = *(long *)(pSVar5 + 0x10);
							*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
						}
						else {
							bVar4 = System_String.StartsWith(pSVar6,"#");
							if (bVar4) goto LAB_026fbf7c;
							pSVar8 = System_String.Split(pSVar6,0x7c,0);
							if (pSVar8 == null) goto LAB_026fbfd8;
							if ((int)pSVar8.Length == 0) goto LAB_026fbfdc;
							if (pSVar8[0] == null) goto LAB_026fbfd8;
							pSVar9 = System_String.Trim(pSVar8[0]);
							uVar2 = (uint)pSVar8.Length;
							pSVar6 = "";
							if (1 < (int)uVar2) {
								lVar10 = 5;
								do {
									if (uVar2 <= (int)lVar10 - 4U) goto LAB_026fbfdc;
									if ((pSVar8[lVar10 + -4] == null) || (str2 = System_String.Trim(pSVar8[lVar10 + -4]), str2 == null)) goto LAB_026fbfd8;
									if (str2._stringLength != 0) {
										if (pSVar6 == null) goto LAB_026fbfd8;
										ppSVar1 = &"  /  ";
										if (pSVar6._stringLength < 1) {
											ppSVar1 = &"";
										}
										pSVar6 = System_String.Concat(pSVar6,*ppSVar1,str2);
									}
									uVar2 = (uint)pSVar8.Length;
									lVar10 = lVar10 + 1;
								} while ((int)lVar10 + -4 < (int)uVar2);
							}
							pSVar5 = Wardraft_CargoPlane_TabletCredits.rows;
							pSStack_a8 = 0x0;
							pSStack_b0 = pSVar9;
							func_0x026009b8(&pSStack_b0,pSVar9);
							pSStack_a8 = Wardraft_CargoPlane_TabletCredits.Wrap(pSVar6,method_00);
							func_0x026009b8(&pSStack_a8,pSStack_a8);
							pMVar3 = Method_System_Collections_Generic_List<TabletCredits_Row>_Add__;
							if (pSVar5 == null) goto LAB_026fbfd8;
							WStack_a0.header = false;
							WStack_a0._1_7_ = 0;
							lVar10 = *(long *)(pSVar5 + 0x10);
							*(int *)(pSVar5 + 0x1c) = *(int *)(pSVar5 + 0x1c) + 1;
						}
						WStack_a0.title = pSStack_b0;
						WStack_a0.lines = pSStack_a8;
						if (lVar10 == 0) goto LAB_026fbfd8;
						uVar2 = *(uint *)(pSVar5 + 0x18);
						if (uVar2 < *(uint *)(lVar10 + 0x18)) {
							*(uint *)(pSVar5 + 0x18) = uVar2 + 1;
							lVar10 = lVar10 + (long)(int)uVar2 * 0x18;
							*(System_String_array **)(lVar10 + 0x30) = pSStack_a8;
							*(System_String_o **)(lVar10 + 0x28) = pSStack_b0;
							*(undefined8 *)(lVar10 + 0x20) = WStack_a0._0_8_;
							func_0x026009b8(lVar10 + 0x28,0);
						}
						else {
							WStack_80._0_8_ = WStack_a0._0_8_;
							WStack_80.title = pSStack_b0;
							WStack_80.lines = pSStack_a8;
							System_Collections_Generic_List<TabletCredits_Row>.AddWithResize(pSVar5,&WStack_80, *(MethodInfo_3683CE8 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
					}
		LAB_026fbf7c:
					uVar2 = (uint)pSVar7.Length;
					uVar11 = uVar11 + 1;
				} while ((int)uVar11 < (int)uVar2);
			}
			return;
		}
		LAB_026fbfd8:
		ThrowNullReferenceException();
	}
}

