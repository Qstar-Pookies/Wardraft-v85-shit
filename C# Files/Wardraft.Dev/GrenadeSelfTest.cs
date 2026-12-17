// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GrenadeSelfTest.<>c // TypeDefIndex: 996
{
	// Fields
	public static readonly GrenadeSelfTest.<>c <>9; // 0x0
	public static Func<int, bool> <>9__38_0; // 0x8
	public static Func<int, bool> <>9__38_1; // 0x10
	public static Func<int> <>9__38_2; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GrenadeSelfTest___c_o *this;
		Wardraft_Dev_GrenadeSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_GrenadeSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal bool <LedgerRules>b__38_0(int a)
	{
		return true;
	}

	internal bool <LedgerRules>b__38_1(int a)
	{
		return false;
	}

	internal int <LedgerRules>b__38_2()
	{
		return 0;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Belt>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 997
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	public ArmsTestKit.World A; // 0x28
	public ArmsTestKit.World B; // 0x30
	private ArmsTestKit.Rig <me>5__2; // 0x38
	private Grenade <g>5__3; // 0x40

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
		byte bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		System_String_o *what;
		UnityEngine_GameObject_o *pUVar5;
		System_Collections_IEnumerator_o *pSVar6;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *pIVar7;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar8;
		Wardraft_Interaction_HandGrabber_o *pWVar9;
		Wardraft_Weapons_GrenadeBelt_o *pWVar10;
		Wardraft_Dev_GrenadeSelfTest_o *__this_01;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		Wardraft_Dev_ArmsTestKit_Rig_o **ppWVar11;
		Wardraft_Weapons_Grenade_o **ppWVar12;
		Wardraft_Weapons_Grenade_o *pWVar13;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar14;
		Wardraft_Interaction_Grabbable_o *pWVar15;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar16;
		UnityEngine_Object_o *pUVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o world;
		int iStack_44;

		if (0xe < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_01.report,"Belt / pin");
				if (this.A != null) {
					pWVar8 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.A);
					ppWVar11 = &this._me_5__2;
					*ppWVar11 = pWVar8;
					func_0x026009b8(ppWVar11,pWVar8);
					if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get();
					if (pWVar4 != null) {
						pWVar8 = *ppWVar11;
						if (pWVar4.grenadesPerLife == 1) {
							if ((pWVar8 == null) || (pWVar8.belt == null)) break;
							bVar2 = pWVar8.belt._Count_k__BackingField == 1;
						}
						else {
							if (pWVar8 == null) break;
							bVar2 = false;
						}
						if (pWVar8.belt != null) {
							iStack_44 = pWVar8.belt._Count_k__BackingField;
							pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_44);
							what = System_String.Format("1 grenade per life ({0})",pIVar7);
							Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,what,in_x3);
							pWVar8 = *ppWVar11;
							if ((pWVar8 != null) && (pWVar8.head != null)) {
								pWVar9 = pWVar8.right;
								UVar18 = UnityEngine_Transform.get_position(pWVar8.head);
								if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								world.y = UVar18.y + -0.4;
								world.x = UVar18.x + 0.25;
								world.z = UVar18.z + 0.35;
								pSVar6 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar9,world);
								this.__2__current = pSVar6;
								func_0x026009b8(&this.__2__current,pSVar6);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this._me_5__2 == null) break;
			pWVar9 = this._me_5__2.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
			}
			pSVar6 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar9);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar3 = 2;
			goto code_r0x02971dc8;
		case 2:
			this.__1__state = -1;
			if ((this._me_5__2 == null) || (pWVar10 = this._me_5__2.belt, pWVar10 == null)) break;
			ppWVar12 = &this._g_5__3;
			*ppWVar12 = pWVar10._Current_k__BackingField;
			func_0x026009b8(ppWVar12);
			pWVar13 = *ppWVar12;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar2) {
				if (((this._me_5__2 == null) || (pWVar9 = this._me_5__2.right, pWVar9 == null)) || (*ppWVar12 == null)) break;
				pUVar17 = pWVar9._Held_k__BackingField;
				pWVar15 = (*ppWVar12)._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar17 == null) {
		code_r0x029712ac:
					pUVar17 = 0x0;
				}
				else {
					bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
					if (((pUVar17.klass)._2).naturalAligment < bVar1) goto code_r0x029712ac;
					if (((pUVar17.klass)._2).typeHierarchy [(ulong)bVar1 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
						pUVar17 = 0x0;
					}
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar17,pWVar15);
				if (!bVar2) goto code_r0x02971c38;
				if ((this._me_5__2 == null) || (pWVar10 = this._me_5__2.belt, pWVar10 == null)) break;
				if (pWVar10._Count_k__BackingField == 0) {
					iVar3 = Wardraft_Weapons_GrenadeBelt.get_Available(pWVar10);
					bVar2 = iVar3 == 1;
				}
				else {
					bVar2 = false;
				}
			}
			else {
		code_r0x02971c38:
				bVar2 = false;
			}
			if (__this_01 != null) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"B with an empty right hand: a grenade in that hand",in_x3);
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar3 = 3;
		code_r0x02971dc8:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			pWVar13 = this._g_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			pWVar16 = 0x0;
			if (bVar2) {
				if (this._g_5__3 == null) break;
				pWVar14 = this.B;
				pWVar16 = this._g_5__3._Item_k__BackingField;
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Dev_ArmsTestKit.Same(pWVar14,pWVar16);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar16,null);
			if (bVar2) {
				if ((pWVar16 == null) || (pWVar16._Grabbable_k__BackingField == null)) break;
				bVar2 = pWVar16._Grabbable_k__BackingField._HeldElsewhere_k__BackingField != false;
			}
			else {
				bVar2 = false;
			}
			if (__this_01 != null) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"the others see it in A's hand",in_x3);
				if (this._me_5__2 != null) {
					pWVar9 = this._me_5__2.left;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar9);
					this.__2__current = pSVar6;
					func_0x026009b8(&this.__2__current,pSVar6);
					iVar3 = 4;
					goto code_r0x02971dc8;
				}
			}
			break;
		case 4:
			pWVar8 = this._me_5__2;
			this.__1__state = -1;
			if ((pWVar8 != null) && (pWVar8.left != null)) {
				if (pWVar8.left._Held_k__BackingField == null) {
					if (pWVar8.belt == null) break;
					bVar2 = pWVar8.belt._TakenOut_k__BackingField == 1;
				}
				else {
					bVar2 = false;
				}
				if (__this_01 != null) {
					Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"Y with the other hand: nothing (only 1)",in_x3);
					if (this._me_5__2 != null) {
						pWVar9 = this._me_5__2.right;
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar9);
						this.__2__current = pSVar6;
						func_0x026009b8(&this.__2__current,pSVar6);
						iVar3 = 5;
						goto code_r0x02971dc8;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			this.__1__state = 6;
			return true;
		case 6:
			pWVar8 = this._me_5__2;
			this.__1__state = -1;
			if ((pWVar8 == null) || (pWVar8.right == null)) break;
			if (pWVar8.right._Held_k__BackingField == null) {
				pWVar10 = pWVar8.belt;
				if (pWVar10 == null) break;
				if (pWVar10._Count_k__BackingField != 1) goto code_r0x02971818;
				pWVar13 = pWVar10._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
				if (bVar2) {
					if (this.B == null) break;
					__this_02 = this.B.items;
					pWVar13 = this._g_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
					if (bVar2) {
						if ((this._g_5__3 == null) || (pWVar16 = this._g_5__3._Item_k__BackingField, pWVar16 == null)) break;
						iVar3 = pWVar16.itemId;
					}
					else {
						iVar3 = 0;
					}
					if (__this_02 == null) break;
					pWVar16 = Wardraft_Network_Items_ItemNetwork.Find(__this_02,iVar3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar16,null);
				}
				else {
					bVar2 = false;
				}
			}
			else {
		code_r0x02971818:
				bVar2 = false;
			}
			if (__this_01 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"B again before the pin is pulled: put away (back on the belt, gone for everybody)",in_x3);
			if (this._me_5__2 == null) break;
			pWVar9 = this._me_5__2.left;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar9);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar3 = 7;
			goto code_r0x02971dc8;
		case 7:
			this.__1__state = -1;
			if ((this._me_5__2 == null) || (pWVar10 = this._me_5__2.belt, pWVar10 == null)) break;
			ppWVar12 = &this._g_5__3;
			*ppWVar12 = pWVar10._Current_k__BackingField;
			func_0x026009b8(ppWVar12);
			pWVar13 = *ppWVar12;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar2) {
				if (((this._me_5__2 == null) || (pWVar9 = this._me_5__2.left, pWVar9 == null)) || (*ppWVar12 == null)) break;
				pUVar17 = pWVar9._Held_k__BackingField;
				pWVar15 = (*ppWVar12)._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar17 == null) {
		code_r0x02971544:
					pUVar17 = 0x0;
				}
				else {
					bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
					if (((pUVar17.klass)._2).naturalAligment < bVar1) goto code_r0x02971544;
					if (((pUVar17.klass)._2).typeHierarchy [(ulong)bVar1 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
						pUVar17 = 0x0;
					}
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar17,pWVar15);
			}
			else {
				bVar2 = false;
			}
			if (__this_01 != null) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"Y with the empty left hand: grenade in the left hand",in_x3);
				if (this._me_5__2 != null) {
					pWVar9 = this._me_5__2.left;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Dev_ArmsTestKit.Grip(pWVar9,true,0.0);
					this.__2__current = pSVar6;
					func_0x026009b8(&this.__2__current,pSVar6);
					iVar3 = 8;
		code_r0x02971cd0:
					this.__1__state = iVar3;
					return true;
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (this._me_5__2 != null) {
				pWVar9 = this._me_5__2.left;
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
				}
				pSVar6 = Wardraft_Dev_ArmsTestKit.Grip(pWVar9,false,0.0);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar3 = 9;
				goto code_r0x02971dc8;
			}
			break;
		case 9:
			this.__1__state = -1;
			if ((this._me_5__2 != null) && (pWVar10 = this._me_5__2.belt, pWVar10 != null)) {
				if (pWVar10._Count_k__BackingField == 1) {
					pWVar13 = pWVar10._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
				}
				else {
					bVar2 = false;
				}
				if (__this_01 != null) {
					Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"letting go with the pin still in: back on the belt (never left lying around)",in_x3);
					if (this._me_5__2 != null) {
						pWVar9 = this._me_5__2.right;
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar6 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar9);
						this.__2__current = pSVar6;
						func_0x026009b8(&this.__2__current,pSVar6);
						iVar3 = 10;
						goto code_r0x02971dc8;
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if (this._me_5__2 == null) break;
			pWVar9 = this._me_5__2.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
			}
			pSVar6 = Wardraft_Dev_ArmsTestKit.Grip(pWVar9,true,0.0);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar3 = 0xb;
			goto code_r0x02971cd0;
		case 0xb:
			this.__1__state = -1;
			if ((this._me_5__2 != null) && (pWVar10 = this._me_5__2.belt, pWVar10 != null)) {
				this._g_5__3 = pWVar10._Current_k__BackingField;
				func_0x026009b8(&this._g_5__3);
				if (this._me_5__2 != null) {
					pWVar9 = this._me_5__2.right;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Dev_ArmsTestKit.Grip(pWVar9,true,1.0);
					this.__2__current = pSVar6;
					func_0x026009b8(&this.__2__current,pSVar6);
					iVar3 = 0xc;
					goto code_r0x02971cd0;
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			pWVar13 = this._g_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar2) {
				pWVar13 = this._g_5__3;
				if (pWVar13 == null) break;
				if (pWVar13._State_k__BackingField != 1) goto code_r0x02971884;
				if ((pWVar13.pin == null) || (pUVar5 = UnityEngine_Component.get_gameObject(pWVar13.pin), pUVar5 == null)) break;
				bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar5);
				if (bVar2) {
					bVar2 = false;
				}
				else {
					if (((this._g_5__3 == null) || (__this_00 = this._g_5__3.spoon, __this_00 == null)) || (pUVar5 = UnityEngine_Component.get_gameObject(__this_00), pUVar5 == null)) break;
					bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar5);
					bVar2 = !bVar2;
				}
			}
			else {
		code_r0x02971884:
				bVar2 = false;
			}
			if (__this_01 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"trigger: pin + spoon pop off (Armed)",in_x3);
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar3 = 0xd;
			goto code_r0x02971dc8;
		case 0xd:
			this.__1__state = -1;
			if (this._g_5__3 == null) break;
			pWVar14 = this.B;
			pWVar16 = this._g_5__3._Item_k__BackingField;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
			}
			pWVar16 = Wardraft_Dev_ArmsTestKit.Same(pWVar14,pWVar16);
			if (pWVar16 == null) {
				pUVar17 = 0x0;
			}
			else {
				pUVar17 =  UnityEngine_Component.GetComponent<object>(pWVar16,  Method_UnityEngine_Component_GetComponent<Grenade>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar17,null);
			if (bVar2) {
				if (pUVar17 == null) break;
				if (*(int *)&pUVar17[2].klass != 1) goto code_r0x02971b1c;
				if ((pUVar17[1].monitor == null) || (pUVar5 = UnityEngine_Component.get_gameObject(pUVar17[1].monitor), pUVar5 == null)) break;
				bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar5);
				bVar2 = !bVar2;
			}
			else {
		code_r0x02971b1c:
				bVar2 = false;
			}
			if (__this_01 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"B sees the pin + spoon gone",in_x3);
			if (this._me_5__2 == null) break;
			pWVar9 = this._me_5__2.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar9);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar3 = 0xe;
			goto code_r0x02971dc8;
		case 0xe:
			this.__1__state = -1;
			if (((this._me_5__2 == null) || (pWVar9 = this._me_5__2.right, pWVar9 == null)) || (this._g_5__3 == null)) break;
			pUVar17 = pWVar9._Held_k__BackingField;
			pWVar15 = this._g_5__3._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			if (pUVar17 == null) {
		code_r0x02971810:
				pUVar17 = 0x0;
			}
			else {
				bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar17.klass)._2).naturalAligment < bVar1) goto code_r0x02971810;
				if (((pUVar17.klass)._2).typeHierarchy [(ulong)bVar1 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar17 = 0x0;
				}
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar17,pWVar15);
			if (bVar2) {
				if ((this._me_5__2 == null) || (pWVar10 = this._me_5__2.belt, pWVar10 == null)) break;
				bVar2 = pWVar10._Count_k__BackingField == 0;
			}
			else {
				bVar2 = false;
			}
			if (__this_01 != null) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_01,bVar2,"pin pulled: can't be put away any more",in_x3);
				__this_01.armed = this._g_5__3;
				func_0x026009b8(&__this_01.armed);
				return false;
			}
		}
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Belt>d__25_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Blast>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 998
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmsTestKit.World from; // 0x20
	public Vector3 rel; // 0x28
	public int thrower; // 0x34
	public GrenadeSelfTest <>4__this; // 0x38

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
		Wardraft_Dev_ArmsTestKit_World_o *__this_00;
		Il2CppObject *__this_01;
		MethodInfo *extraout_x1;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		UnityEngine_Vector3_o position;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (this.__4__this == null) goto LAB_02971f84;
			if (this.__4__this.clearFires != false) {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
				}
				Wardraft_Combat_FireSystem.Clear();
			}
		}
		else if (this.__1__state == 0) {
			__this_00 = this.from;
			this.__1__state = -1;
			if (__this_00 != null) {
				__this_02 = __this_00.combat;
				position = Wardraft_Dev_ArmsTestKit_World.W(__this_00,this.rel);
				if (__this_02 != null) {
					Wardraft_Combat_CombatNetwork.Explode(__this_02,position,this.thrower,0);
					__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(__this_01,0.25);
					this.__2__current = __this_01;
					func_0x026009b8(&this.__2__current,__this_01);
					this.__1__state = 1;
					return true;
				}
			}
		LAB_02971f84:
			ThrowNullReferenceException();
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Blast>d__31_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Damage>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 999
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	public ArmsTestKit.World A; // 0x28
	public ArmsTestKit.World C; // 0x30
	public ArmsTestKit.World B; // 0x38
	private ExplosiveSettings <s>5__2; // 0x40
	private Vector3 <bChest>5__3; // 0x48
	private float <credit0>5__4; // 0x54
	private ValueTuple<string, Vector3>[] <>7__wrap4; // 0x58
	private int <>7__wrap5; // 0x60
	private string <what>5__7; // 0x68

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
		bool bVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		ushort uVar10;
		ushort uVar11;
		byte bVar12;
		bool bVar13;
		int iVar14;
		int iVar15;
		int iVar16;
		Wardraft_Dev_GrenadeSelfTest_o *__this_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar17;
		System_Object_array *pSVar18;
		long lVar19;
		System_ValueTuple_string__Vector3__array **ppSVar20;
		System_Collections_Generic_Dictionary_CombatNetwork__ExplosionSystem_Result__o *pSVar21;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar22;
		System_Collections_IEnumerator_o *pSVar23;
		Wardraft_Combat_MatchStats_o *pWVar24;
		Wardraft_Combat_MatchStats_Line_o *pWVar25;
		VirtualInvokeData *pVVar26;
		Wardraft_Dev_GrenadeSelfTest_o *__this_01;
		Il2CppObject *pIVar27;
		Il2CppObject *pIVar28;
		Wardraft_Dev_GrenadeSelfTest_o *__this_02;
		System_String_o *pSVar29;
		System_String_array *values;
		Il2CppObject *pIVar30;
		System_String_o *pSVar31;
		UnityEngine_AnimationCurve_o *pUVar32;
		Wardraft_Dev_GrenadeSelfTest_o *__this_03;
		Wardraft_Combat_DeathScreenSettings_o *pWVar33;
		undefined8 uVar34;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar35;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar36;
		uint uVar37;
		UnityEngine_Vector3_StaticFields *pUVar38;
		Wardraft_Combat_CombatNetwork_o *pWVar39;
		System_Collections_Generic_List_KillInfo__c *pSVar40;
		System_ValueTuple_string__Vector3__array *pSVar41;
		ulong uVar42;
		int *piVar43;
		Wardraft_Dev_GrenadeSelfTest_o *__this_04;
		System_Collections_Generic_List_KillInfo__o *pSVar44;
		Wardraft_Weapons_ExplosiveSettings_o **ppWVar45;
		Wardraft_Combat_PlayerCombatState_o *pWVar46;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar47;
		undefined4 uVar48;
		float fVar49;
		undefined4 uVar50;
		float fVar51;
		float fVar52;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o rel_00;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o rel_01;
		UnityEngine_Vector3_o rel_02;
		UnityEngine_Vector3_o rel_03;
		UnityEngine_Vector3_o rel_04;
		UnityEngine_Vector3_o rel_05;
		UnityEngine_Vector3_o rel_06;
		UnityEngine_Vector3_o rel_07;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o rel_08;
		UnityEngine_Vector3_o rel_09;
		UnityEngine_Vector3_o rel_10;
		UnityEngine_Vector3_o rel_11;
		undefined1 auVar54 [16];
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;
		bool bStack_1f4;
		System_String_o *apSStack_1f0 [2];
		System_String_o *pSStack_1e0;
		bool bStack_1d8;
		undefined7 uStack_1d7;
		System_String_o *apSStack_1d0 [2];
		System_String_o *pSStack_1c0;
		bool bStack_1b8;
		undefined7 uStack_1b7;
		System_String_o *apSStack_1b0 [2];
		System_String_o *pSStack_1a0;
		bool bStack_198;
		undefined7 uStack_197;
		System_String_o *apSStack_190 [2];
		System_String_o *pSStack_180;
		bool bStack_178;
		undefined7 uStack_177;
		System_String_o *pSStack_170;
		undefined8 uStack_168;
		System_String_o *pSStack_160;
		bool bStack_158;
		undefined7 uStack_157;
		System_String_o *pSStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		System_String_o *pSStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		System_String_o *pSStack_120;
		byte bStack_118;
		bool bStack_117;
		bool bStack_116;
		undefined1 uStack_115;
		float fStack_114;
		System_String_o *pSStack_110;
		int iStack_100;
		int iStack_fc;
		float fStack_f8;
		float fStack_f4;
		int iStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		UnityEngine_Vector3_o UStack_e0;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined4 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		uint uStack_98;

		auVar54._8_8_ = method;
		auVar54._0_8_ = this;
		pMVar36 = auVar54._8_8_;
		__this_00 = auVar54._0_8_;
		uStack_b0 = 0;
		uStack_a8 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_d0 = 0;
		uStack_c8 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		piVar43 = &this.__1__state;
		if (0x1e < (uint)*piVar43) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(*piVar43) {
		case 0:
			*piVar43 = -1;
			if ((__this_04 == null) || (__this_04.report == null)) break;
			System_Text_StringBuilder.AppendLine(__this_04.report,"Blast damage");
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 = Wardraft_Weapons_ExplosiveSettings.Get();
			ppWVar45 = &this._s_5__2;
			*ppWVar45 = pWVar17;
			func_0x026009b8(ppWVar45,pWVar17);
			pWVar17 = *ppWVar45;
			if (pWVar17 == null) break;
			if ((pWVar17.killRadius == 4.0) && (pWVar17.heavyRadius == 6.5)) {
				if (pWVar17.damageRadius == 9.0) {
					iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(pWVar17,0.2,0.2);
					if (iVar15 < 100) {
		code_r0x02972334:
						bStack_1f4 = false;
					}
					else {
						if (*ppWVar45 == null) break;
						iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,3.99,0.2);
						if (iVar15 < 100) {
		code_r0x02974250:
							bStack_1f4 = false;
						}
						else {
							if (*ppWVar45 == null) break;
							iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,4.01,1.0);
							if (0x5a < iVar15) goto code_r0x02974794;
							if (*ppWVar45 == null) break;
							iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,4.01,1.0);
							if (iVar15 < 0x55) {
								bStack_1f4 = false;
							}
							else {
								if (*ppWVar45 == null) break;
								iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,6.5,1.0);
								uVar37 = iVar15 - 0x2d;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar1 = -uVar37;
								if (-1 < (int)uVar37) {
									uVar1 = uVar37;
								}
								if (1 < uVar1) goto code_r0x02974250;
								if (*ppWVar45 == null) break;
								iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,8.99,1.0);
								if (iVar15 < 5) goto code_r0x02972334;
								if (*ppWVar45 == null) break;
								iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,8.99,1.0);
								if (6 < iVar15) goto code_r0x02974794;
								if (*ppWVar45 == null) break;
								iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,9.01,1.0);
								bStack_1f4 = iVar15 == 0;
							}
						}
					}
				}
				else {
		code_r0x02974794:
					bStack_1f4 = false;
				}
			}
			else {
				bStack_1f4 = false;
			}
			pSVar18 = func_0x02600adc(object___TypeInfo,6);
			if (*ppWVar45 == null) break;
			pSStack_170 = CONCAT44(pSStack_170._4_4_,(*ppWVar45).killRadius);
			pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
			if (pSVar18 == null) break;
			if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0))
			{
		code_r0x02974f8c:
				uVar34 = func_0x02600cac();
				FUN_02600b5c(uVar34,0);
			}
			if ((int)pSVar18.Length != 0) {
				pSVar18[0] = pIVar30;
				func_0x026009b8(pSVar18.m_Items,pIVar30);
				if (*ppWVar45 == null) break;
				iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,3.99,0.2);
				pSStack_138 = CONCAT44(pSStack_138._4_4_,iVar15);
				pIVar30 = func_0x02600b74(int_TypeInfo,&pSStack_138);
				if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
				if ((uint)pSVar18.Length < 2) goto code_r0x02974f88;
				pSVar18[1] = pIVar30;
				func_0x026009b8(pSVar18.m_Items + 1,pIVar30);
				if (*ppWVar45 == null) break;
				fStack_e4 = (*ppWVar45).killRadius;
				pIVar30 = func_0x02600b74(float_TypeInfo,&fStack_e4);
				if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
				if ((uint)pSVar18.Length < 3) goto code_r0x02974f88;
				pSVar18[2] = pIVar30;
				func_0x026009b8(pSVar18.m_Items + 2,pIVar30);
				if (*ppWVar45 == null) break;
				fStack_e8 = (*ppWVar45).heavyRadius;
				pIVar30 = func_0x02600b74(float_TypeInfo,&fStack_e8);
				if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
				if ((uint)pSVar18.Length < 4) goto code_r0x02974f88;
				pSVar18[3] = pIVar30;
				func_0x026009b8(pSVar18.m_Items + 3,pIVar30);
				if (*ppWVar45 == null) break;
				fStack_ec = (float)Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,4.01,1.0);
				pIVar30 = func_0x02600b74(int_TypeInfo,&fStack_ec);
				if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
				if ((uint)pSVar18.Length < 5) goto code_r0x02974f88;
				pSVar18[4] = pIVar30;
				func_0x026009b8(pSVar18.m_Items + 4,pIVar30);
				if (*ppWVar45 == null) break;
				iStack_f0 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,6.5,1.0);
				pIVar30 = func_0x02600b74(int_TypeInfo,&iStack_f0);
				if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
				if ((uint)pSVar18.Length < 6) goto code_r0x02974f88;
				pSVar18[5] = pIVar30;
				func_0x026009b8(pSVar18.m_Items + 5,pIVar30);
				pSVar29 = System_String.Format("curve: <= {0} m = kill whatever is exposed ({1}), {2}-{3} m {4} → {5}, ",pSVar18);
				pSVar18 = func_0x02600adc(object___TypeInfo,4);
				if (*ppWVar45 != null) {
					fStack_f4 = (*ppWVar45).heavyRadius;
					pIVar30 = func_0x02600b74(float_TypeInfo,&fStack_f4);
					if (pSVar18 != null) {
						if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
						if ((int)pSVar18.Length == 0) goto code_r0x02974f88;
						pSVar18[0] = pIVar30;
						func_0x026009b8(pSVar18.m_Items,pIVar30);
						if (*ppWVar45 == null) break;
						fStack_f8 = (*ppWVar45).damageRadius;
						pIVar30 = func_0x02600b74(float_TypeInfo,&fStack_f8);
						if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
						if ((uint)pSVar18.Length < 2) goto code_r0x02974f88;
						pSVar18[1] = pIVar30;
						func_0x026009b8(pSVar18.m_Items + 1,pIVar30);
						if (*ppWVar45 == null) break;
						iStack_fc = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,6.5,1.0);
						pIVar30 = func_0x02600b74(int_TypeInfo,&iStack_fc);
						if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
						if ((uint)pSVar18.Length < 3) goto code_r0x02974f88;
						pSVar18[2] = pIVar30;
						func_0x026009b8(pSVar18.m_Items + 2,pIVar30);
						if (*ppWVar45 == null) break;
						iStack_100 = Wardraft_Weapons_ExplosiveSettings.DamageAt(*ppWVar45,8.99,1.0);
						pIVar30 = func_0x02600b74(int_TypeInfo,&iStack_100);
						if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
						if ((uint)pSVar18.Length < 4) goto code_r0x02974f88;
						pSVar18[3] = pIVar30;
						func_0x026009b8(pSVar18.m_Items + 3,pIVar30);
						pSVar31 = System_String.Format("{0}-{1} m {2} → {3}, beyond 0",pSVar18);
						pSVar29 = System_String.Concat(pSVar29,pSVar31);
						if (__this_04 != null) {
							Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bStack_1f4,pSVar29,in_x3);
							pWVar17 = *ppWVar45;
							if (pWVar17 != null) {
								if ((12.0 < pWVar17.pushRadius) || (8.0 < pWVar17.itemPushRadius)) {
									bVar13 = false;
								}
								else if (pWVar17.fireRadius <= 2.5) {
									if (pWVar17.explosionRolloff == null) break;
									fVar51 = UnityEngine_AnimationCurve.Evaluate(pWVar17.explosionRolloff,10.0);
									pWVar17 = *ppWVar45;
									bVar13 = 0.8 <= fVar51;
									if (pWVar17 == null) break;
								}
								else {
									bVar13 = false;
								}
								pSStack_170 = CONCAT44(pSStack_170._4_4_,pWVar17.pushRadius);
								pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
								if (*ppWVar45 != null) {
									pSStack_138 =  CONCAT44(pSStack_138._4_4_,(*ppWVar45).itemPushRadius);
									pIVar28 = func_0x02600b74(float_TypeInfo,&pSStack_138);
									if (*ppWVar45 != null) {
										fStack_e4 = (*ppWVar45).fireRadius;
										pIVar27 = func_0x02600b74(float_TypeInfo,&fStack_e4);
										pSVar29 = System_String.Format("push ({0} m), item push ({1} m) and fire patch ({2} m) scaled to the blast; still loud ",pIVar30,pIVar28,pIVar27);
										if ((*ppWVar45 != null) && (pUVar32 = (*ppWVar45).explosionRolloff, pUVar32 != null)) {
											fStack_e8 = UnityEngine_AnimationCurve.Evaluate(pUVar32,10.0);
											pIVar30 = func_0x02600b74(float_TypeInfo,&fStack_e8);
											if ((*ppWVar45 != null) && (pUVar32 = (*ppWVar45).explosionRolloff, pUVar32 != null)) {
												fStack_ec = UnityEngine_AnimationCurve.Evaluate(pUVar32,50.0);
												pIVar28 = func_0x02600b74(float_TypeInfo,&fStack_ec);
												pMVar36 = 0x0;
												pSVar31 = System_String.Format("({0:P0} volume at 10 m, {1:P0} at 50 m)",pIVar30,pIVar28);
												pSVar29 = System_String.Concat(pSVar29,pSVar31);
												if (__this_04 != null) {
													Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pMVar36);
													rel_11.z = -28.0;
													rel_11.x = -28.0;
													rel_11.y = 0.0;
													pSVar23 = Wardraft_Dev_GrenadeSelfTest.Place(__this_03,this.A,rel_11,pSVar29);
													this.__2__current = pSVar23;
													func_0x026009b8(&this.__2__current,pSVar23);
													this.__1__state = 1;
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
				break;
			}
			goto code_r0x02974f88;
		case 1:
			*piVar43 = -1;
			if (__this_04 == null) break;
			rel.z = -28.0;
			rel.x = 28.0;
			rel.y = 0.0;
			pSVar23 = Wardraft_Dev_GrenadeSelfTest.Place(__this_00,this.C,rel,in_x2);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar15 = 2;
			goto code_r0x0297471c;
		case 2:
			*piVar43 = -1;
			if (__this_04 != null) {
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Place(__this_00,this.B,(UnityEngine_Vector3_o)ZEXT412(0),in_x2);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 3;
				goto code_r0x0297471c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (this.B != null) {
				pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
				}
				UVar53 = Wardraft_Dev_ArmsTestKit.Part(pWVar22,1);
				pWVar35 = this.B;
				if (pWVar35 != null) {
					uVar48 = (pWVar35.origin).x;
					uVar50 = (pWVar35.origin).y;
					fVar51 = UVar53.x - (float)uVar48;
					fVar52 = UVar53.z - (pWVar35.origin).z;
					(this._bChest_5__3).x = fVar51;
					(this._bChest_5__3).y = UVar53.y - (float)uVar50;
					(this._bChest_5__3).z = fVar52;
					if (__this_04 != null) {
						rel_00.z = fVar52 + 0.1;
						rel_00.x = fVar51 + 0.15;
						rel_00.y = 0.04;
						pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,this.A,rel_00,1,in_x3);
						this.__2__current = pSVar23;
						func_0x026009b8(&this.__2__current,pSVar23);
						iVar15 = 4;
						goto code_r0x0297412c;
					}
				}
			}
			break;
		case 4:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B == null) || (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 == null)) break;
			FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0, Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__);
			if ((this.B == null) || (pWVar39 = this.B.combat, pWVar39 == null)) break;
			if ((pWVar39._LocalDead_k__BackingField == false) || (pWVar39._LocalKilledBy_k__BackingField != 1)) {
				bVar13 = false;
			}
			else if (pWVar39._LocalDeathCause_k__BackingField == 2) {
				if (pWVar39._LocalKilledSelf_k__BackingField == false) {
					bVar13 = (uStack_98 & 0x100) == 0;
				}
				else {
					bVar13 = false;
				}
			}
			else {
				bVar13 = false;
			}
			pSStack_170 = CONCAT44(pSStack_170._4_4_,(float)uStack_b0);
			pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
			pSStack_138 = CONCAT44(pSStack_138._4_4_,uStack_b0._4_4_);
			pIVar28 = func_0x02600b74(float_TypeInfo,&pSStack_138);
			pMVar36 = 0x0;
			pSVar29 = System_String.Format("grenade on the floor at my feet ({0:F2} m to the nearest body point, {1:P0} exposed): dead, killed by A (grenade)",pIVar30,pIVar28);
			if (__this_04 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pMVar36);
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._credit0_5__4 = fVar51;
			goto code_r0x02973d0c;
		case 5:
			*piVar43 = -1;
		code_r0x02973d0c:
			if ((((this.A == null) || (pWVar39 = this.A.combat, pWVar39 == null)) || (pWVar24 = pWVar39.Stats, pWVar24 == null)) || (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,1), pWVar25 == null)) break;
			if (pWVar25.kills < 1) {
		code_r0x02973d74:
				fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar51 - this._credit0_5__4 < 2.0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar15 = 5;
					goto code_r0x0297471c;
				}
			}
			else {
				if (((this.C == null) || (pWVar39 = this.C.combat, pWVar39 == null)) || ((pWVar24 = pWVar39.Stats, pWVar24 == 0x0 || (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,2), pWVar25 == null)))) break;
				if (pWVar25.deaths < 1) goto code_r0x02973d74;
			}
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			if (((this.A != null) && (pWVar39 = this.A.combat, pWVar39 != null)) && (pWVar24 = pWVar39.Stats, pWVar24 != null)) {
				fVar52 = this._credit0_5__4;
				pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,1);
				if (pWVar25 != null) {
					fVar51 = (fVar51 - fVar52) + 0.25;
					if (pWVar25.kills < 1) {
						bVar13 = false;
					}
					else {
						if ((((this.C == null) || (pWVar39 = this.C.combat, pWVar39 == null)) || (pWVar24 = pWVar39.Stats, pWVar24 == null)) || (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,2), pWVar25 == null)) break;
						bVar13 = fVar51 <= 1.0 && 0 < pWVar25.deaths;
					}
					if (((this.A != null) && (pWVar39 = this.A.combat, pWVar39 != null)) && ((pWVar24 = pWVar39.Stats, pWVar24 != 0x0 && (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,1), pWVar25 != null)))) {
						pSStack_170 = CONCAT44(pSStack_170._4_4_,pWVar25.kills);
						pIVar30 = func_0x02600b74(int_TypeInfo,&pSStack_170);
						if (((this.C != null) && (pWVar39 = this.C.combat, pWVar39 != null)) && ((pWVar24 = pWVar39.Stats, pWVar24 != 0x0 && (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,2), pWVar25 != null)))) {
							pSStack_138 = CONCAT44(pSStack_138._4_4_,pWVar25.deaths);
							pIVar28 = func_0x02600b74(int_TypeInfo,&pSStack_138);
							fStack_e4 = fVar51 * 1000.0;
							pIVar27 = func_0x02600b74(float_TypeInfo,&fStack_e4);
							pSVar29 = System_String.Format("credited to the thrower everywhere (A kills {0}, C sees B's deaths {1}, {2:F0} ms after the blast, limit 1000 ms)",pIVar30,pIVar28,pIVar27);
							if (__this_04 != null) {
								Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pIVar27);
								if (this.B != null) {
									pWVar39 = this.B.combat;
									UStack_e0.z = 0.0;
									UStack_e0.x = 0.0;
									UStack_e0.y = 0.0;
									if (pWVar39 != null) {
										Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
										pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
										this.__2__current = pIVar30;
										func_0x026009b8(&this.__2__current,pIVar30);
										iVar15 = 6;
		code_r0x0297471c:
										this.__1__state = iVar15;
										return true;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			pWVar47 = this.A;
			pWVar35 = this.B;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar36 = extraout_x1;
			}
			UVar53 = Wardraft_Dev_GrenadeSelfTest.OnGround(pWVar35,3.5,pMVar36);
			if (__this_04 == null) break;
			pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,pWVar47,UVar53,1,in_x3);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar15 = 7;
			goto code_r0x0297412c;
		case 7:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				pMVar36 = Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__;
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					bVar13 = pWVar39._LocalDead_k__BackingField;
					bVar12 = (byte)uStack_98;
					pSStack_170 = CONCAT44(pSStack_170._4_4_,(float)uStack_b0);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					pSVar29 = System_String.Format("3.5 m in the open ({0:F2} m to the closest hitbox): dead",pIVar30);
					if (__this_04 != null) {
						Wardraft_Dev_GrenadeSelfTest.Check(__this_04,(bool)(bVar12 & bVar13 != false),pSVar29,pMVar36);
						if (this.B != null) {
							pWVar39 = this.B.combat;
							UStack_e0.z = 0.0;
							UStack_e0.x = 0.0;
							UStack_e0.y = 0.0;
							if (pWVar39 != null) {
								Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
								pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
								this.__2__current = pIVar30;
								func_0x026009b8(&this.__2__current,pIVar30);
								iVar15 = 8;
								goto code_r0x0297471c;
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			pWVar47 = this.A;
			pWVar35 = this.B;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar36 = extraout_x1_00;
			}
			UVar53 = Wardraft_Dev_GrenadeSelfTest.OnGround(pWVar35,5.0,pMVar36);
			if (__this_04 != null) {
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,pWVar47,UVar53,1,in_x3);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 9;
				goto code_r0x0297412c;
			}
			break;
		case 9:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0, Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					iVar15 = pWVar39._LocalHealth_k__BackingField;
					if ((pWVar39._LocalDead_k__BackingField == false) && (0 < iVar15)) {
						if (iVar15 < 0x29) {
							if (this._s_5__2 == null) break;
							iVar14 = (int)(float)uStack_a8;
							iVar16 = Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,(float)uStack_b0,uStack_b0._4_4_);
							if (iVar14 == iVar16) {
								bVar13 = uStack_b0._4_4_ == 1.0;
							}
							else {
								bVar13 = false;
							}
						}
						else {
							bVar13 = false;
						}
					}
					else {
						bVar13 = false;
					}
					pSStack_170 = CONCAT44(pSStack_170._4_4_,(float)uStack_b0);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					pSStack_138 = CONCAT44(pSStack_138._4_4_,iVar15);
					pIVar28 = func_0x02600b74(int_TypeInfo,&pSStack_138);
					fStack_e4 = (float)uStack_a8;
					pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_e4);
					pSVar29 = System_String.Format("5 m in the open from full HP ({0:F2} m): alive with {1} HP ({2} damage)",pIVar30,pIVar28,pIVar27);
					if (__this_04 != null) {
						Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pIVar27);
						if (this.B != null) {
							pWVar39 = this.B.combat;
							UStack_e0.z = 0.0;
							UStack_e0.x = 0.0;
							UStack_e0.y = 0.0;
							if (pWVar39 != null) {
								Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
								pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
								this.__2__current = pIVar30;
								func_0x026009b8(&this.__2__current,pIVar30);
								iVar15 = 10;
								goto code_r0x0297471c;
							}
						}
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			pWVar47 = this.A;
			pWVar35 = this.B;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar36 = extraout_x1_01;
			}
			UVar53 = Wardraft_Dev_GrenadeSelfTest.OnGround(pWVar35,8.0,pMVar36);
			if (__this_04 != null) {
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,pWVar47,UVar53,1,in_x3);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 0xb;
				goto code_r0x0297412c;
			}
			break;
		case 0xb:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0, Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					bVar13 = pWVar39._LocalDead_k__BackingField;
					uVar37 = (int)(float)uStack_a8 - 5;
					pSStack_170 = CONCAT44(pSStack_170._4_4_,(float)uStack_b0);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					pSStack_138 = CONCAT44(pSStack_138._4_4_,(float)uStack_a8);
					pIVar28 = func_0x02600b74(int_TypeInfo,&pSStack_138);
					if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
						fStack_e4 = (float)pWVar39._LocalHealth_k__BackingField;
						pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_e4);
						pSVar29 = System_String.Format("8 m ({0:F2} m): small damage, {1} (HP {2})",pIVar30,pIVar28,pIVar27);
						if (__this_04 != null) {
							Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13 == false && uVar37 < 0x15,pSVar29,pIVar27);
							if (this.B != null) {
								pWVar39 = this.B.combat;
								UStack_e0.z = 0.0;
								UStack_e0.x = 0.0;
								UStack_e0.y = 0.0;
								if (pWVar39 != null) {
									Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
									pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
									this.__2__current = pIVar30;
									func_0x026009b8(&this.__2__current,pIVar30);
									iVar15 = 0xc;
									goto code_r0x0297471c;
								}
							}
						}
					}
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			pWVar47 = this.A;
			pWVar35 = this.B;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar36 = extraout_x1_02;
			}
			UVar53 = Wardraft_Dev_GrenadeSelfTest.OnGround(pWVar35,12.0,pMVar36);
			if (__this_04 != null) {
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,pWVar47,UVar53,1,in_x3);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 0xd;
				goto code_r0x0297412c;
			}
			break;
		case 0xd:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				pMVar36 = Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__;
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					iVar15 = pWVar39._LocalHealth_k__BackingField;
					iVar14 = (int)(float)uStack_a8;
					pSStack_170 = CONCAT44(pSStack_170._4_4_,(float)uStack_b0);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					pSVar29 = System_String.Format("12 m ({0:F2} m): nothing",pIVar30);
					if (__this_04 != null) {
						Wardraft_Dev_GrenadeSelfTest.Check(__this_04,iVar15 == 100 && iVar14 == 0,pSVar29,pMVar36);
						if (this.B != null) {
							pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
							if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
							}
							UVar53 = Wardraft_Dev_ArmsTestKit.Part(pWVar22,1);
							if ((this.B != null) && (pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B), pWVar22 != null)) {
								pWVar46 = pWVar22.state;
								pUVar38 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar51 = (pUVar38.downVector).x;
								fVar52 = (pUVar38.downVector).y;
								fVar49 = (pUVar38.downVector).z;
								if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								p.y = UVar53.y + fVar52 * 8.0;
								p.x = UVar53.x + fVar51 * 8.0;
								p.z = UVar53.z + fVar49 * 8.0;
								fVar51 = Wardraft_Combat_ExplosionSystem.NearestHitbox(pWVar46,p,&UStack_e0);
								if ((this.B != null) && (pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B), pWVar22 != null)) {
									pWVar46 = pWVar22.state;
									pUVar38 = UnityEngine_Vector3_TypeInfo.static_fields;
									p_00.x = UVar53.x + (pUVar38.forwardVector).x * 8.0;
									p_00.y = UVar53.y + (pUVar38.forwardVector).y * 8.0;
									p_00.z = UVar53.z + (pUVar38.forwardVector).z * 8.0;
									fVar52 = Wardraft_Combat_ExplosionSystem.NearestHitbox(pWVar46,p_00,&UStack_e0);
									bVar13 = false;
									if ((7.0 < fVar51) && (fVar51 < 8.0)) {
										if (0.8 <= ABS(fVar51 - fVar52)) {
											bVar13 = false;
										}
										else {
											if (this._s_5__2 == null) break;
											iVar15 = Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,fVar51,1.0);
											bVar13 = iVar15 < 0x1e;
										}
									}
									pSStack_170 = CONCAT44(pSStack_170._4_4_,fVar51);
									pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
									pSStack_138 = CONCAT44(pSStack_138._4_4_,fVar52);
									pIVar28 = func_0x02600b74(float_TypeInfo,&pSStack_138);
									if (this._s_5__2 != null) {
										fStack_e4 = (float)Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,fVar51,1.0);
										pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_e4);
										pSVar29 = System_String.Format("height counts fully: 8 m below the chest = {0:F2} m to the closest hitbox (8 m to the side: {1:F2} m) = {2} damage in the open",pIVar30,pIVar28,pIVar27);
										if (__this_04 != null) {
											Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pIVar27);
											if (__this_04.kit != null) {
												rel_09.z = (this._bChest_5__3).z;
												rel_09.x = (this._bChest_5__3).x;
												rel_09.y = 5.85;
												size_02.z = 6.0;
												size_02.x = 6.0;
												size_02.y = 0.3;
												Wardraft_Dev_ArmsTestKit.Block(__this_04.kit,"Roof",rel_09,size_02,1);
												if (__this_04.kit != null) {
													rel_10.z = (this._bChest_5__3).z;
													rel_10.x = (this._bChest_5__3).x + 3.1;
													pMVar36 = 0x1;
													rel_10.y = 2.85;
													size_03.z = 6.0;
													size_03.x = 0.4;
													size_03.y = 5.7;
													Wardraft_Dev_ArmsTestKit.Block(__this_04.kit,"CastleWall",rel_10,size_03,1);
													pSVar23 = Wardraft_Dev_GrenadeSelfTest.Place(__this_02,this.B, (UnityEngine_Vector3_o)ZEXT812(0x40c0000000000000), pMVar36);
													this.__2__current = pSVar23;
													func_0x026009b8(&this.__2__current,pSVar23);
													iVar15 = 0xe;
													goto code_r0x0297412c;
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
			break;
		case 0xe:
			this.__1__state = -1;
			if (this.B == null) break;
			pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
			}
			UVar53 = Wardraft_Dev_ArmsTestKit.Part(pWVar22,1);
			pWVar35 = this.B;
			if (pWVar35 == null) break;
			fVar51 = UVar53.x - (pWVar35.origin).x;
			fVar52 = UVar53.z - (pWVar35.origin).z;
			pSVar41 =  func_0x02600adc(System_ValueTuple<string,_Vector3>___TypeInfo,2);
			pSStack_170 = 0x0;
			uStack_168._0_1_ = 0;
			uStack_168._1_1_ = false;
			uStack_168._2_1_ = false;
			uStack_168._3_1_ = 0;
			uStack_168._4_4_ = 0.0;
			pSStack_160 = 0x0;
			FUN_03cb1698(fVar51 + 3.8,0x3d23d70a,fVar52,&pSStack_170,"outside at the foot of the wall", Method_System_ValueTuple<string,_Vector3>__ctor__);
			if (pSVar41 == null) break;
			bStack_118 = (byte)uStack_168;
			bStack_117 = uStack_168._1_1_;
			bStack_116 = uStack_168._2_1_;
			uStack_115 = uStack_168._3_1_;
			fStack_114 = uStack_168._4_4_;
			pSStack_120 = pSStack_170;
			pSStack_110 = pSStack_160;
			if ((int)pSVar41.Length == 0) goto code_r0x02974f88;
			*(System_String_o **)&pSVar41[0].Item2.z = pSStack_160;
			*(undefined8 *)&pSVar41[0].Item2 = uStack_168;
			pSVar41[0].Item1 = pSStack_170;
			func_0x026009b8(pSVar41.m_Items,0);
			pSStack_138 = 0x0;
			uStack_130 = 0;
			uStack_128 = 0;
			FUN_03cb1698(fVar51,0x3d23d70a,fVar52 + 1.0,&pSStack_138,"inside, right under the roof", Method_System_ValueTuple<string,_Vector3>__ctor__);
			uStack_140 = uStack_128;
			uStack_148 = uStack_130;
			pSStack_150 = pSStack_138;
			if ((uint)pSVar41.Length < 2) goto code_r0x02974f88;
			*(undefined8 *)&pSVar41[1].Item2.z = uStack_128;
			pSVar41[1].Item2.x = (float)(undefined4)uStack_130;
			pSVar41[1].Item2.y = (float)uStack_130._4_4_;
			pSVar41[1].Item1 = pSStack_138;
			func_0x026009b8(pSVar41.m_Items + 1,0);
			this.__7__wrap4 = pSVar41;
			func_0x026009b8(&this.__7__wrap4,pSVar41);
			uVar37 = 0;
			this.__7__wrap5 = 0;
			goto code_r0x02973138;
		case 0xf:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B == null) || (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 == null)) break;
			pMVar36 = Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__;
			FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0);
			if ((this.B == null) || (pWVar39 = this.B.combat, pWVar39 == null)) break;
			bVar2 = pWVar39._LocalDead_k__BackingField;
			bVar13 = (int)(float)uStack_a8 < 6;
			pSVar18 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar18 == null) break;
			pSVar29 = this._what_5__7;
			if ((pSVar29 == null) || (lVar19 = func_0x02600b70(pSVar29,(((pSVar18.obj).klass)._1).element_class), lVar19 != 0))
			{
				if ((int)pSVar18.Length != 0) {
					pSVar18[0] = pSVar29;
					func_0x026009b8(pSVar18.m_Items,pSVar29);
					pSStack_170 = CONCAT44(pSStack_170._4_4_,(float)uStack_b0);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
					if (1 < (uint)pSVar18.Length) {
						pSVar18[1] = pIVar30;
						func_0x026009b8(pSVar18.m_Items + 1,pIVar30);
						pSStack_138 = CONCAT44(pSStack_138._4_4_,uStack_b0._4_4_);
						pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_138);
						if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
						if (2 < (uint)pSVar18.Length) {
							pSVar18[2] = pIVar30;
							func_0x026009b8(pSVar18.m_Items + 2,pIVar30);
							fStack_e4 = (float)uStack_a8;
							pIVar30 = func_0x02600b74(int_TypeInfo,&fStack_e4);
							if ((pIVar30 != null) && (lVar19 = func_0x02600b70(pIVar30,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02974f8c;
							if (3 < (uint)pSVar18.Length) {
								pSVar18[3] = pIVar30;
								func_0x026009b8(pSVar18.m_Items + 3,pIVar30);
								pSVar29 = System_String.Format("castle top, grenade {0} ({1:F2} m 3D, {2:P0} exposed): {3} damage",pSVar18);
								if (__this_04 != null) {
									Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar2 == false && bVar13,pSVar29,pMVar36);
									if (this.B != null) {
										pWVar39 = this.B.combat;
										UStack_e0.z = 0.0;
										UStack_e0.x = 0.0;
										UStack_e0.y = 0.0;
										if (pWVar39 != null) {
											Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
											pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
											this.__2__current = pIVar30;
											func_0x026009b8(&this.__2__current,pIVar30);
											iVar15 = 0x10;
											goto code_r0x0297471c;
										}
									}
								}
								break;
							}
						}
					}
				}
				goto code_r0x02974f88;
			}
			goto code_r0x02974f8c;
		case 0x10:
			this._what_5__7 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._what_5__7,0);
			uVar37 = this.__7__wrap5 + 1;
			this.__7__wrap5 = uVar37;
		code_r0x02973138:
			ppSVar20 = &this.__7__wrap4;
			pSVar41 = *ppSVar20;
			if (pSVar41 == null) break;
			uVar1 = (uint)pSVar41.Length;
			if ((int)uVar37 < (int)uVar1) {
				if (uVar1 <= uVar37) {
		code_r0x02974f88:
					ThrowIndexOutOfRangeException();
				}
				UVar53 = pSVar41[(int)uVar37].Item2;
				this._what_5__7 = pSVar41[(int)uVar37].Item1;
				func_0x026009b8();
				if (__this_04 != null) {
					pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,this.A,UVar53,1,in_x3);
					this.__2__current = pSVar23;
					func_0x026009b8(&this.__2__current,pSVar23);
					iVar15 = 0xf;
		code_r0x0297412c:
					this.__1__state = iVar15;
					return true;
				}
				break;
			}
			*ppSVar20 = 0x0;
			func_0x026009b8(ppSVar20,0);
			if ((__this_04 == null) || (__this_04.kit == null)) break;
			Wardraft_Dev_ArmsTestKit.Unblock(__this_04.kit,"Roof");
			if (__this_04.kit == null) break;
			pMVar36 = 0x0;
			Wardraft_Dev_ArmsTestKit.Unblock(__this_04.kit,"CastleWall");
			pSVar23 = Wardraft_Dev_GrenadeSelfTest.Place(__this_01,this.B,(UnityEngine_Vector3_o)ZEXT412(0),pMVar36);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar15 = 0x11;
			goto code_r0x0297471c;
		case 0x11:
			*piVar43 = -1;
			if ((__this_04 != null) && (__this_04.kit != null)) {
				rel_01.x = (this._bChest_5__3).x;
				rel_01.z = (this._bChest_5__3).z + 0.55;
				pMVar36 = 0x0;
				rel_01.y = 0.15;
				size.z = 0.2;
				size.x = 2.0;
				size.y = 0.3;
				Wardraft_Dev_ArmsTestKit.Block(__this_04.kit,"Kerb",rel_01,size,1);
				rel_02.x = (this._bChest_5__3).x;
				rel_02.z = (this._bChest_5__3).z + 0.75;
				rel_02.y = 0.04;
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,this.A,rel_02,1,pMVar36);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 0x12;
				goto code_r0x0297412c;
			}
			break;
		case 0x12:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				pMVar36 = Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__;
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0);
				if ((this.B != null) && ((pWVar39 = this.B.combat, pWVar39 != 0x0 && (__this_04 != null)))) {
					Wardraft_Dev_GrenadeSelfTest.Check(__this_04, pWVar39._LocalDead_k__BackingField != false && (uStack_98 & 0x100) == 0, "30 cm kerb between the grenade and my feet: still dead (not cover)",pMVar36);
					if (this.B != null) {
						pWVar39 = this.B.combat;
						UStack_e0.z = 0.0;
						UStack_e0.x = 0.0;
						UStack_e0.y = 0.0;
						if (pWVar39 != null) {
							Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
							pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
							this.__2__current = pIVar30;
							func_0x026009b8(&this.__2__current,pIVar30);
							iVar15 = 0x13;
							goto code_r0x0297471c;
						}
					}
				}
			}
			break;
		case 0x13:
			*piVar43 = -1;
			if ((__this_04 != null) && (__this_04.kit != null)) {
				Wardraft_Dev_ArmsTestKit.Unblock(__this_04.kit,"Kerb");
				if (this.B != null) {
					pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
					}
					UVar53 = Wardraft_Dev_ArmsTestKit.Part(pWVar22,1);
					if ((this.B != null) && (__this_04.kit != null)) {
						rel_03.x = (this._bChest_5__3).x;
						rel_03.z = (this._bChest_5__3).z + 1.0;
						size_00.y = (UVar53.y - (this.B.origin).y) + -0.05;
						rel_03.y = size_00.y * 0.5;
						pMVar36 = 0x0;
						size_00.x = 4.0;
						size_00.z = 0.3;
						Wardraft_Dev_ArmsTestKit.Block(__this_04.kit,"LowWall",rel_03,size_00,1);
						rel_04.x = (this._bChest_5__3).x;
						rel_04.z = (this._bChest_5__3).z + 3.0;
						rel_04.y = 0.04;
						pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,this.A,rel_04,1,pMVar36);
						this.__2__current = pSVar23;
						func_0x026009b8(&this.__2__current,pSVar23);
						iVar15 = 0x14;
						goto code_r0x0297412c;
					}
				}
			}
			break;
		case 0x14:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				pMVar36 = Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__;
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					bVar13 = pWVar39._LocalDead_k__BackingField;
					uVar37 = uStack_98 & 0x100;
					if (this._s_5__2 != null) {
						pSStack_170 = CONCAT44(pSStack_170._4_4_,this._s_5__2.killRadius);
						pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
						pSVar29 = System_String.Format("waist-high wall at 1 m, grenade at 3 m: dead (low cover doesn't help inside {0} m)",pIVar30);
						if (__this_04 != null) {
							Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13 != false && uVar37 == 0,pSVar29,pMVar36);
							if (this.B != null) {
								pWVar39 = this.B.combat;
								UStack_e0.z = 0.0;
								UStack_e0.x = 0.0;
								UStack_e0.y = 0.0;
								if (pWVar39 != null) {
									Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
									pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
									this.__2__current = pIVar30;
									func_0x026009b8(&this.__2__current,pIVar30);
									iVar15 = 0x15;
									goto code_r0x0297471c;
								}
							}
						}
					}
				}
			}
			break;
		case 0x15:
			*piVar43 = -1;
			if (__this_04 != null) {
				rel_05.x = (this._bChest_5__3).x;
				rel_05.z = (this._bChest_5__3).z + 5.5;
				rel_05.y = 0.04;
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,this.A,rel_05,1,in_x3);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 0x16;
				goto code_r0x0297412c;
			}
			break;
		case 0x16:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_d0, Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					if ((pWVar39._LocalDead_k__BackingField != false) || (uStack_d0._4_4_ <= 0.0)) {
						bVar13 = false;
					}
					else if (1.0 <= uStack_d0._4_4_) {
						bVar13 = false;
					}
					else {
						if (this._s_5__2 == null) break;
						iVar15 = (int)uStack_c8;
						iVar14 = Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,(float)uStack_d0,1.0);
						bVar13 = iVar15 < iVar14;
					}
					pSStack_170 = CONCAT44(pSStack_170._4_4_,uStack_d0._4_4_);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					pSStack_138 = CONCAT44(pSStack_138._4_4_,(int)uStack_c8);
					pIVar28 = func_0x02600b74(int_TypeInfo,&pSStack_138);
					if (this._s_5__2 != null) {
						fStack_e4 = (float)Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,(float)uStack_d0,1.0);
						pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_e4);
						pSVar29 = System_String.Format("same wall, grenade at 5.5 m: partial cover, {0:P0} exposed → {1} instead of {2}",pIVar30,pIVar28,pIVar27);
						if (__this_04 != null) {
							Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pIVar27);
							if (this.B != null) {
								pWVar39 = this.B.combat;
								UStack_e0.z = 0.0;
								UStack_e0.x = 0.0;
								UStack_e0.y = 0.0;
								if (pWVar39 != null) {
									Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
									pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
									this.__2__current = pIVar30;
									func_0x026009b8(&this.__2__current,pIVar30);
									iVar15 = 0x17;
									goto code_r0x0297471c;
								}
							}
						}
					}
				}
			}
			break;
		case 0x17:
			*piVar43 = -1;
			if ((__this_04 != null) && (__this_04.kit != null)) {
				Wardraft_Dev_ArmsTestKit.Unblock(__this_04.kit,"LowWall");
				if (__this_04.kit != null) {
					rel_06.x = (this._bChest_5__3).x;
					rel_06.z = (this._bChest_5__3).z + 1.4;
					pMVar36 = 0x0;
					rel_06.y = 1.5;
					size_01.z = 0.3;
					size_01.x = 4.0;
					size_01.y = 3.0;
					Wardraft_Dev_ArmsTestKit.Block(__this_04.kit,"Wall",rel_06,size_01,1);
					rel_07.x = (this._bChest_5__3).x;
					rel_07.z = (this._bChest_5__3).z + 3.0;
					rel_07.y = 0.04;
					pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,this.A,rel_07,1,pMVar36);
					this.__2__current = pSVar23;
					func_0x026009b8(&this.__2__current,pSVar23);
					iVar15 = 0x18;
					goto code_r0x0297412c;
				}
			}
			break;
		case 0x18:
			*piVar43 = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((this.B != null) && (pSVar21 = Wardraft_Combat_ExplosionSystem.LastResult, pSVar21 != null)) {
				FUN_04357ca4(pSVar21,this.B.combat,&uStack_b0, Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_TryGetValue__);
				if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
					if ((pWVar39._LocalDead_k__BackingField == false) && (pWVar39._LocalHealth_k__BackingField == 100)) {
						if ((uStack_98 & 0x100) == 0) {
							bVar13 = false;
						}
						else {
							bVar13 = (bool)((byte)uStack_98 & 1);
						}
					}
					else {
						bVar13 = false;
					}
					pSStack_170 = CONCAT44(pSStack_170._4_4_,uStack_b0._4_4_);
					pIVar30 = func_0x02600b74(float_TypeInfo,&pSStack_170);
					if ((this.B != null) && (pWVar39 = this.B.combat, pWVar39 != null)) {
						pSStack_138 =  CONCAT44(pSStack_138._4_4_,pWVar39._LocalHealth_k__BackingField);
						pIVar28 = func_0x02600b74(int_TypeInfo,&pSStack_138);
						pMVar36 = 0x0;
						pSVar29 = System_String.Format("behind a solid wall, grenade at 3 m: protected ({0:P0} exposed, HP {1})",pIVar30,pIVar28);
						if ((__this_04 != null) && ((Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,pMVar36), __this_04 != 0x0 && (__this_04.kit != null)))) {
							Wardraft_Dev_ArmsTestKit.Unblock(__this_04.kit,"Wall");
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar15 = 0x19;
							goto code_r0x0297471c;
						}
					}
				}
			}
			break;
		case 0x19:
			this.__1__state = -1;
			if (this.B != null) {
				pWVar39 = this.B.combat;
				UStack_e0.z = 0.0;
				UStack_e0.x = 0.0;
				UStack_e0.y = 0.0;
				if (pWVar39 != null) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
					this.__2__current = pIVar30;
					func_0x026009b8(&this.__2__current,pIVar30);
					iVar15 = 0x1a;
					goto code_r0x0297471c;
				}
			}
			break;
		case 0x1a:
			*piVar43 = -1;
			if (__this_04 != null) {
				UVar53.z = 10.0;
				UVar53.x = -20.0;
				UVar53.y = 0.0;
				pSVar23 = Wardraft_Dev_GrenadeSelfTest.Place(__this_00,this.A,UVar53,in_x2);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar15 = 0x1b;
				goto code_r0x0297471c;
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			if (this.A != null) {
				pWVar22 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.A);
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
				}
				UVar53 = Wardraft_Dev_ArmsTestKit.Part(pWVar22,1);
				pWVar35 = this.A;
				if ((pWVar35 != null) && (__this_04 != null)) {
					rel_08.z = (UVar53.z - (pWVar35.origin).z) + 1.0;
					rel_08.y = (UVar53.y - (pWVar35.origin).y) + -1.0;
					rel_08.x = (UVar53.x - (pWVar35.origin).x) + 0.0;
					pSVar23 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_04,pWVar35,rel_08,1,in_x3);
					this.__2__current = pSVar23;
					func_0x026009b8(&this.__2__current,pSVar23);
					iVar15 = 0x1c;
					goto code_r0x0297412c;
				}
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			if ((this.A != null) && (pWVar39 = this.A.combat, pWVar39 != null)) {
				if ((pWVar39._LocalDead_k__BackingField == false) || (pWVar39._LocalKilledSelf_k__BackingField == false)) {
					bVar13 = false;
				}
				else if (pWVar39._LocalKilledBy_k__BackingField == 1) {
					if ((pWVar39.Stats == null) || (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar39.Stats,1), pWVar25 == null)) break;
					bVar13 = pWVar25.suicides == 1;
				}
				else {
					bVar13 = false;
				}
				if (__this_04 != null) {
					Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,"own grenade: you die, counted as a suicide",in_x3);
					pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
					this.__2__current = pIVar30;
					func_0x026009b8(&this.__2__current,pIVar30);
					iVar15 = 0x1d;
					goto code_r0x0297471c;
				}
			}
			break;
		case 0x1d:
			this.__1__state = -1;
			if ((((this.B == null) || (pWVar39 = this.B.combat, pWVar39 == null)) || (pWVar24 = pWVar39.Stats, pWVar24 == null)) || (pWVar25 = Wardraft_Combat_MatchStats.Of(pWVar24,1), pWVar25 == null)) break;
			if (pWVar25.suicides == 1) {
				if (((this.B == null) || (pWVar39 = this.B.combat, pWVar39 == null)) || ((pWVar24 = pWVar39.Stats, pWVar24 == 0x0 || (pSVar44 = pWVar24.feed, pSVar44 == null)))) break;
				pSVar40 = pSVar44.klass;
				uVar3._0_1_ = (pSVar40._2).rank;
				uVar3._1_1_ = (pSVar40._2).minimumAlignment;
				uVar42 = (ulong)uVar3;
				if (uVar42 != 0) {
					piVar43 = &((pSVar40._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
							pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
							goto code_r0x0297419c;
						}
						uVar42 = uVar42 - 1;
						piVar43 = piVar43 + 4;
					} while (uVar42 != 0);
				}
				pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo,0);
		code_r0x0297419c:
				iVar15 = (*pVVar26.methodPtr)(pSVar44,pVVar26.method);
				if (iVar15 < 1) {
					bVar13 = false;
				}
				else {
					if (((this.B == null) || (pWVar39 = this.B.combat, pWVar39 == null)) || ((pWVar39.Stats == 0x0 || (pSVar44 = pWVar39.Stats.feed, pSVar44 == null)))) break;
					pSVar40 = pSVar44.klass;
					uVar4._0_1_ = (pSVar40._2).rank;
					uVar4._1_1_ = (pSVar40._2).minimumAlignment;
					uVar42 = (ulong)uVar4;
					if (uVar42 != 0) {
						piVar43 = &((pSVar40._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
								pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
								goto code_r0x029742a0;
							}
							uVar42 = uVar42 - 1;
							piVar43 = piVar43 + 4;
						} while (uVar42 != 0);
					}
					pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo, 0);
		code_r0x029742a0:
					iVar15 = (*pVVar26.methodPtr)(pSVar44,pVVar26.method);
					pSVar40 = pSVar44.klass;
					uVar5._0_1_ = (pSVar40._2).rank;
					uVar5._1_1_ = (pSVar40._2).minimumAlignment;
					uVar42 = (ulong)uVar5;
					if (uVar42 != 0) {
						piVar43 = &((pSVar40._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo) {
								pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
								goto code_r0x02974304;
							}
							uVar42 = uVar42 - 1;
							piVar43 = piVar43 + 4;
						} while (uVar42 != 0);
					}
					pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo,0);
		code_r0x02974304:
					(*pVVar26.methodPtr)(&pSStack_170,pSVar44,iVar15 + -1,pVVar26.method);
					apSStack_190[1] = uStack_168;
					apSStack_190[0] = pSStack_170;
					bStack_178 = bStack_158;
					uStack_177 = uStack_157;
					pSStack_180 = pSStack_160;
					pSVar29 = Wardraft_Combat_CombatNetwork.Describe(pWVar39,apSStack_190);
					if (pSVar29 == null) break;
					bVar13 = System_String.Contains(pSVar29,"blew themselves up");
					if (!bVar13) goto code_r0x029743b4;
					if ((((this.A == null) || (pWVar39 = this.A.combat, pWVar39 == null)) || (pWVar39.Stats == null)) || (pSVar44 = pWVar39.Stats.feed, pSVar44 == null)) break;
					pSVar40 = pSVar44.klass;
					uVar6._0_1_ = (pSVar40._2).rank;
					uVar6._1_1_ = (pSVar40._2).minimumAlignment;
					uVar42 = (ulong)uVar6;
					if (uVar42 != 0) {
						piVar43 = &((pSVar40._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
								pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
								goto code_r0x02974dc0;
							}
							uVar42 = uVar42 - 1;
							piVar43 = piVar43 + 4;
						} while (uVar42 != 0);
					}
					pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo, 0);
		code_r0x02974dc0:
					iVar15 = (*pVVar26.methodPtr)(pSVar44,pVVar26.method);
					pSVar40 = pSVar44.klass;
					uVar11._0_1_ = (pSVar40._2).rank;
					uVar11._1_1_ = (pSVar40._2).minimumAlignment;
					uVar42 = (ulong)uVar11;
					if (uVar42 != 0) {
						piVar43 = &((pSVar40._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo) {
								pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
								goto code_r0x02974e1c;
							}
							uVar42 = uVar42 - 1;
							piVar43 = piVar43 + 4;
						} while (uVar42 != 0);
					}
					pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo,0);
		code_r0x02974e1c:
					(*pVVar26.methodPtr)(&pSStack_170,pSVar44,iVar15 + -1,pVVar26.method);
					apSStack_1b0[1] = uStack_168;
					apSStack_1b0[0] = pSStack_170;
					bStack_198 = bStack_158;
					uStack_197 = uStack_157;
					pSStack_1a0 = pSStack_160;
					pSVar29 = Wardraft_Combat_CombatNetwork.Describe(pWVar39,apSStack_1b0);
					pWVar33 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar33 == null) break;
					in_x3 = 0x0;
					bVar13 = System_String.Equals(pSVar29,pWVar33.deathSelfGrenade,5);
				}
			}
			else {
		code_r0x029743b4:
				bVar13 = false;
			}
			values = func_0x02600adc(string___TypeInfo,5);
			if (values == null) break;
			if ((int)values.Length == 0) goto code_r0x02974f88;
			values[0] = "everybody records the suicide (A: \"";
			func_0x026009b8();
			if (((this.A == null) || (pWVar39 = this.A.combat, pWVar39 == null)) || ((pWVar39.Stats == 0x0 || (pSVar44 = pWVar39.Stats.feed, pSVar44 == null)))) break;
			pSVar40 = pSVar44.klass;
			uVar7._0_1_ = (pSVar40._2).rank;
			uVar7._1_1_ = (pSVar40._2).minimumAlignment;
			uVar42 = (ulong)uVar7;
			if (uVar42 != 0) {
				piVar43 = &((pSVar40._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
						pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
						goto code_r0x02974468;
					}
					uVar42 = uVar42 - 1;
					piVar43 = piVar43 + 4;
				} while (uVar42 != 0);
			}
			pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo,0);
		code_r0x02974468:
			iVar15 = (*pVVar26.methodPtr)(pSVar44,pVVar26.method);
			pSVar40 = pSVar44.klass;
			uVar8._0_1_ = (pSVar40._2).rank;
			uVar8._1_1_ = (pSVar40._2).minimumAlignment;
			uVar42 = (ulong)uVar8;
			if (uVar42 != 0) {
				piVar43 = &((pSVar40._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo) {
						pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
						goto code_r0x029744cc;
					}
					uVar42 = uVar42 - 1;
					piVar43 = piVar43 + 4;
				} while (uVar42 != 0);
			}
			pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44,System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo,0);
		code_r0x029744cc:
			(*pVVar26.methodPtr)(&pSStack_170,pSVar44,iVar15 + -1,pVVar26.method);
			apSStack_1d0[1] = uStack_168;
			apSStack_1d0[0] = pSStack_170;
			bStack_1b8 = bStack_158;
			uStack_1b7 = uStack_157;
			pSStack_1c0 = pSStack_160;
			pSVar29 = Wardraft_Combat_CombatNetwork.Describe(pWVar39,apSStack_1d0);
			if (1 < (uint)values.Length) {
				values[1] = pSVar29;
				func_0x026009b8(values.m_Items + 1,pSVar29);
				if ((uint)values.Length < 3) goto code_r0x02974f88;
				values[2] = "\" / B: \"";
				func_0x026009b8();
				if (((this.B == null) || (pWVar39 = this.B.combat, pWVar39 == null)) || ((pWVar39.Stats == 0x0 || (pSVar44 = pWVar39.Stats.feed, pSVar44 == null)))) break;
				pSVar40 = pSVar44.klass;
				uVar9._0_1_ = (pSVar40._2).rank;
				uVar9._1_1_ = (pSVar40._2).minimumAlignment;
				uVar42 = (ulong)uVar9;
				if (uVar42 != 0) {
					piVar43 = &((pSVar40._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo) {
							pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
							goto code_r0x029745a8;
						}
						uVar42 = uVar42 - 1;
						piVar43 = piVar43 + 4;
					} while (uVar42 != 0);
				}
				pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44, System_Collections_Generic_IReadOnlyCollection<KillInfo>_TypeInfo,0);
		code_r0x029745a8:
				iVar15 = (*pVVar26.methodPtr)(pSVar44,pVVar26.method);
				pSVar40 = pSVar44.klass;
				uVar10._0_1_ = (pSVar40._2).rank;
				uVar10._1_1_ = (pSVar40._2).minimumAlignment;
				uVar42 = (ulong)uVar10;
				if (uVar42 != 0) {
					piVar43 = &((pSVar40._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar43 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo) {
							pVVar26 = &(pSVar40.vtable)._0_Equals + *piVar43;
							goto code_r0x02974604;
						}
						uVar42 = uVar42 - 1;
						piVar43 = piVar43 + 4;
					} while (uVar42 != 0);
				}
				pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar44,System_Collections_Generic_IReadOnlyList<KillInfo>_TypeInfo, 0);
		code_r0x02974604:
				(*pVVar26.methodPtr)(&pSStack_170,pSVar44,iVar15 + -1,pVVar26.method);
				apSStack_1f0[1] = uStack_168;
				apSStack_1f0[0] = pSStack_170;
				bStack_1d8 = bStack_158;
				uStack_1d7 = uStack_157;
				pSStack_1e0 = pSStack_160;
				pSVar29 = Wardraft_Combat_CombatNetwork.Describe(pWVar39,apSStack_1f0);
				if ((uint)values.Length < 4) goto code_r0x02974f88;
				values[3] = pSVar29;
				func_0x026009b8(values.m_Items + 3,pSVar29);
				if ((uint)values.Length < 5) goto code_r0x02974f88;
				values[4] = "\")";
				func_0x026009b8();
				pSVar29 = System_String.Concat(values);
				if (__this_04 == null) break;
				Wardraft_Dev_GrenadeSelfTest.Check(__this_04,bVar13,pSVar29,in_x3);
				if (this.A == null) break;
				pWVar39 = this.A.combat;
				UStack_e0.z = 0.0;
				UStack_e0.x = 0.0;
				UStack_e0.y = 0.0;
				if (pWVar39 == null) break;
				Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar39,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_FireSystem.Clear();
				pIVar30 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar30,0.2);
				this.__2__current = pIVar30;
				func_0x026009b8(&this.__2__current,pIVar30);
				iVar15 = 0x1e;
				goto code_r0x0297471c;
			}
			goto code_r0x02974f88;
		case 0x1e:
			*piVar43 = -1;
			return false;
		}
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Damage>d__32_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Fire>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1000
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	public ArmsTestKit.World A; // 0x28
	public ArmsTestKit.World B; // 0x30
	private ExplosiveSettings <s>5__2; // 0x38
	private Vector3 <spot>5__3; // 0x40
	private int <patches0>5__4; // 0x4C
	private float <lit>5__5; // 0x50
	private float <t0>5__6; // 0x54
	private int <hp0>5__7; // 0x58
	private float <until>5__8; // 0x5C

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
		bool bVar1;
		int iVar2;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar3;
		Il2CppObject *pIVar4;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *pSVar5;
		Wardraft_Dev_GrenadeSelfTest_c *method_00;
		Wardraft_Effects_FirePatchFx_o *__this_00;
		System_Object_array *args;
		long lVar6;
		Wardraft_Dev_GrenadeSelfTest_o *__this_01;
		Wardraft_Dev_GrenadeSelfTest_o *__this_02;
		Wardraft_Dev_GrenadeSelfTest_o *__this_03;
		UnityEngine_Object_o *x;
		Wardraft_Dev_GrenadeSelfTest_o *__this_04;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Wardraft_Dev_GrenadeSelfTest_o *__this_05;
		System_Collections_IEnumerator_o *pSVar9;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar11;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar12;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		Wardraft_Combat_CombatNetwork_o *pWVar15;
		Wardraft_Dev_GrenadeSelfTest_o *__this_06;
		Wardraft_Weapons_ExplosiveSettings_o **ppWVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o rel_00;
		UnityEngine_Vector3_o rel_01;
		UnityEngine_Vector3_o rel_02;
		UnityEngine_Vector3_o rel_03;
		undefined1 auVar21 [16];
		int iStack_68;
		int iStack_64;
		float fStack_60;
		float fStack_5c;
		Wardraft_Combat_FireSystem_Patch_o *pWStack_58;

		auVar21._8_8_ = method;
		auVar21._0_8_ = this;
		pMVar11 = auVar21._8_8_;
		pWStack_58 = 0x0;
		if (0xc < (uint)this.__1__state) {
			return false;
		}
		__this_06 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_06 == null) || (__this_06.report == null)) break;
			System_Text_StringBuilder.AppendLine(__this_06.report,"Fire");
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Weapons_ExplosiveSettings.Get();
			ppWVar16 = &this._s_5__2;
			*ppWVar16 = pWVar12;
			func_0x026009b8(ppWVar16,pWVar12);
			if (*ppWVar16 == null) break;
			fVar17 = (*ppWVar16).fireBurnSeconds;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar17 = Wardraft_Combat_FireSystem.Flame(fVar17 + -0.1);
			if (fVar17 == 1.0) {
				pWVar12 = *ppWVar16;
				if (pWVar12 == null) break;
				fVar17 = pWVar12.fireBurnSeconds;
				fVar18 = pWVar12.fireDieDownSeconds;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = Wardraft_Combat_FireSystem.Flame(fVar17 + fVar18 * 0.5);
				if (fVar17 <= 0.3) goto code_r0x02975b78;
				pWVar12 = *ppWVar16;
				if (pWVar12 == null) break;
				fVar17 = pWVar12.fireBurnSeconds;
				fVar18 = pWVar12.fireDieDownSeconds;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = Wardraft_Combat_FireSystem.Flame(fVar17 + fVar18 * 0.5);
				if (0.7 <= fVar17) {
					bVar1 = false;
				}
				else {
					pWVar12 = *ppWVar16;
					if (pWVar12 == null) break;
					fVar17 = pWVar12.fireBurnSeconds;
					fVar18 = pWVar12.fireDieDownSeconds;
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar17 = Wardraft_Combat_FireSystem.Flame(fVar17 + fVar18 + 0.05);
					bVar1 = fVar17 == 0.0;
				}
			}
			else {
		code_r0x02975b78:
				bVar1 = false;
			}
			if (*ppWVar16 != null) {
				fStack_5c = (*ppWVar16).fireBurnSeconds;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_5c);
				if (*ppWVar16 != null) {
					fStack_60 = (*ppWVar16).fireDieDownSeconds;
					pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_60);
					pMVar11 = 0x0;
					pSVar8 = System_String.Format("burns {0} s at full, then dies down smoothly over {1} s",pIVar7,pIVar4);
					if (__this_06 != null) {
						Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,pSVar8,pMVar11);
						rel_01.z = -20.0;
						rel_01.x = -20.0;
						rel_01.y = 0.0;
						pSVar9 = Wardraft_Dev_GrenadeSelfTest.Place(__this_02,this.A,rel_01,pSVar8);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_06 == null) break;
			rel.z = -16.0;
			rel.x = 10.0;
			rel.y = 0.0;
			pSVar9 = Wardraft_Dev_GrenadeSelfTest.Place(auVar21._0_8_,this.B,rel,in_x2);
			this.__2__current = pSVar9;
			func_0x026009b8(&this.__2__current,pSVar9);
			iVar2 = 2;
			goto code_r0x02975e70;
		case 2:
			pWVar13 = this.B;
			this.__1__state = -1;
			(this._spot_5__3).x = 0.0;
			(this._spot_5__3).y = 0.2;
			(this._spot_5__3).z = 20.0;
			if (pWVar13 != null) {
				pWVar15 = pWVar13.combat;
				if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1;
				}
				iVar2 = Wardraft_Dev_GrenadeSelfTest.CountPatches(pWVar15,pMVar11);
				this._patches0_5__4 = iVar2;
				fVar17 = UnityEngine_Time.get_time();
				this._lit_5__5 = fVar17;
				if (__this_06 != null) {
					__this_06.clearFires = false;
					pSVar9 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_06,this.A,this._spot_5__3,1,in_x3);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					this.__1__state = 3;
					return true;
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((this.B == null) || (pWVar15 = this.B.combat, pWVar15 == null)) break;
			if (pWVar15._LocalHealth_k__BackingField == 100) {
				if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1_00;
				}
				iVar2 = Wardraft_Dev_GrenadeSelfTest.CountPatches(pWVar15,pMVar11);
				if (iVar2 != this._patches0_5__4 + 1) goto code_r0x02975980;
				if (this.A == null) break;
				pWVar15 = this.A.combat;
				pMVar11 = extraout_x1_01;
				if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1_02;
				}
				iVar2 = Wardraft_Dev_GrenadeSelfTest.CountPatches(pWVar15,pMVar11);
				bVar1 = 0 < iVar2;
			}
			else {
		code_r0x02975980:
				bVar1 = false;
			}
			args = func_0x02600adc(object___TypeInfo,4);
			if ((this.B == null) || (pWVar15 = this.B.combat, pWVar15 == null)) break;
			fStack_5c = (float)pWVar15._LocalHealth_k__BackingField;
			pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_5c);
			if (args == null) break;
			if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		code_r0x02975eac:
				uVar10 = func_0x02600cac();
				FUN_02600b5c(uVar10,0);
			}
			if ((int)args.Length == 0) {
		code_r0x02975ea8:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pIVar7;
			func_0x026009b8(args.m_Items,pIVar7);
			fStack_60 = (float)this._patches0_5__4;
			pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_60);
			if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x02975eac;
			if ((uint)args.Length < 2) goto code_r0x02975ea8;
			args[1] = pIVar7;
			func_0x026009b8(args.m_Items + 1,pIVar7);
			if (this.B == null) break;
			pWVar15 = this.B.combat;
			pMVar11 = extraout_x1_03;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar11 = extraout_x1_04;
			}
			iStack_64 = Wardraft_Dev_GrenadeSelfTest.CountPatches(pWVar15,pMVar11);
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_64);
			if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x02975eac;
			if ((uint)args.Length < 3) goto code_r0x02975ea8;
			args[2] = pIVar7;
			func_0x026009b8(args.m_Items + 2,pIVar7);
			if (this.A == null) break;
			iStack_68 = Wardraft_Dev_GrenadeSelfTest.CountPatches(this.A.combat,method_01);
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_68);
			if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x02975eac;
			if ((uint)args.Length < 4) goto code_r0x02975ea8;
			args[3] = pIVar7;
			func_0x026009b8(args.m_Items + 3,pIVar7);
			pSVar8 = System_String.Format("the blast leaves a fire on the ground (on every machine) (B HP {0}, patches B {1}->{2}, A {3})",args);
			if (__this_06 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,pSVar8,in_x3);
			rel_00.z = (this._spot_5__3).z;
			rel_00.x = (this._spot_5__3).x;
			rel_00.y = 0.0;
			pSVar9 = Wardraft_Dev_GrenadeSelfTest.Place(__this_01,this.B,rel_00,pSVar8);
			this.__2__current = pSVar9;
			func_0x026009b8(&this.__2__current,pSVar9);
			iVar2 = 4;
			goto code_r0x02975e70;
		case 4:
			this.__1__state = -1;
			fVar17 = UnityEngine_Time.get_time();
			this._t0_5__6 = fVar17;
			if ((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) {
				this._hp0_5__7 = pWVar15._LocalHealth_k__BackingField;
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,2.0);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar2 = 5;
				goto code_r0x02975e70;
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) {
				fVar17 = (float)(this._hp0_5__7 - pWVar15._LocalHealth_k__BackingField);
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Combat_FireSystem.IsInFire(pWVar15);
				fStack_5c = fVar17;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_5c);
				if (this._s_5__2 != null) {
					fStack_60 = this._s_5__2.fireDamagePerSecond;
					pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_60);
					pMVar11 = 0x0;
					pSVar8 = System_String.Format("in the fire: {0} damage in 2 s (~{1}/s)",pIVar7,pIVar4);
					if (__this_06 != null) {
						Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1 && (int)fVar17 - 0xfU < 0xb,pSVar8,pMVar11);
						if ((((this.A != null) && (pSVar5 = this.A.players, pSVar5 != null)) && (pIVar7 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5,2,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__), pIVar7 != null)) && (pIVar7[3].monitor != null)) {
							bVar1 = Wardraft_Combat_PlayerCombatState.get_IsBurning(pIVar7[3].monitor);
							if (bVar1) {
								if (((this.B == null) || (pWVar3 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B), pWVar3 == null)) || (pWVar3.state == null)) break;
								bVar1 = Wardraft_Combat_PlayerCombatState.get_IsBurning(pWVar3.state);
							}
							else {
								bVar1 = false;
							}
							Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,"flames on B for everybody (A sees B burning)",pMVar11);
							if (((this.A != null) && (pSVar5 = this.A.players, pSVar5 != null)) && ((pIVar7 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5, 2, Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__), pIVar7 != 0x0 && (pIVar7[2].monitor != null)))) {
								x =  UnityEngine_GameObject.GetComponent<object>(pIVar7[2].monitor,  Method_UnityEngine_GameObject_GetComponent<BurnFlames>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar1 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar1) {
									if (x == null) break;
									bVar1 = *(char *)((long)&x[2].monitor + 1) != '\0';
								}
								else {
									bVar1 = false;
								}
								pSVar8 = "B's flames are showing on A's machine";
								Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,"B's flames are showing on A's machine",pMVar11);
								rel_03.z = -16.0;
								rel_03.x = 10.0;
								rel_03.y = 0.0;
								pSVar9 = Wardraft_Dev_GrenadeSelfTest.Place(__this_04,this.B,rel_03,pSVar8);
								this.__2__current = pSVar9;
								func_0x026009b8(&this.__2__current,pSVar9);
								iVar2 = 6;
								goto code_r0x02975e70;
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) {
				this._hp0_5__7 = pWVar15._LocalHealth_k__BackingField;
				if (this._s_5__2 != null) {
					fVar17 = this._s_5__2.afterburnSeconds;
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,fVar17 + 0.6);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar2 = 7;
					goto code_r0x02975e70;
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) && (pWVar12 = this._s_5__2, pWVar12 != null)) {
				bVar1 = false;
				fVar17 = (float)(this._hp0_5__7 - pWVar15._LocalHealth_k__BackingField);
				fVar19 = pWVar12.afterburnDamagePerSecond * pWVar12.afterburnSeconds;
				fVar18 = (float)(int)fVar17;
				if ((fVar19 + -5.0 <= fVar18) && (fVar18 <= fVar19 + 5.0)) {
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Combat_FireSystem.IsBurning(pWVar15);
					bVar1 = !bVar1;
				}
				fStack_5c = fVar17;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_5c);
				fStack_60 = fVar19;
				pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_60);
				pMVar11 = 0x0;
				pSVar8 = System_String.Format("out of it: afterburn {0} damage (~{1}), then it stops",pIVar7,pIVar4);
				if (__this_06 != null) {
					Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,pSVar8,pMVar11);
					if ((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) {
						this._hp0_5__7 = pWVar15._LocalHealth_k__BackingField;
						pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar7,1.0);
						this.__2__current = pIVar7;
						func_0x026009b8(&this.__2__current,pIVar7);
						iVar2 = 8;
						goto code_r0x02975e70;
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if ((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) {
				if (pWVar15._LocalHealth_k__BackingField == this._hp0_5__7) {
					if ((((this.A == null) || (pSVar5 = this.A.players, pSVar5 == null)) || (pIVar7 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar5,2,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__), pIVar7 == null)) || (pIVar7[3].monitor == null)) break;
					bVar1 = Wardraft_Combat_PlayerCombatState.get_IsBurning(pIVar7[3].monitor);
					bVar1 = !bVar1;
				}
				else {
					bVar1 = false;
				}
				if (__this_06 != null) {
					pSVar8 = "no more damage, flames gone";
					Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,"no more damage, flames gone",in_x3);
					rel_02.z = (this._spot_5__3).z;
					rel_02.x = (this._spot_5__3).x;
					rel_02.y = 0.0;
					pSVar9 = Wardraft_Dev_GrenadeSelfTest.Place(__this_03,this.B,rel_02,pSVar8);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar2 = 9;
					goto code_r0x02975e70;
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			fVar17 = UnityEngine_Time.get_time();
			this._until_5__8 = fVar17 + 9.0;
			goto code_r0x0297580c;
		case 10:
			this.__1__state = -1;
		code_r0x0297580c:
			pWVar13 = this.B;
			if ((pWVar13 == null) || (pWVar13.combat == null)) break;
			if (pWVar13.combat._LocalDead_k__BackingField == false) {
				fVar17 = UnityEngine_Time.get_time();
				if (fVar17 < this._until_5__8) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar2 = 10;
					goto code_r0x02975e70;
				}
				pWVar13 = this.B;
				if (pWVar13 == null) break;
			}
			pWVar15 = pWVar13.combat;
			if (pWVar15 != null) {
				if ((pWVar15._LocalDead_k__BackingField == false) || (pWVar15._LocalDeathCause_k__BackingField != 3)) {
					bVar1 = false;
				}
				else {
					bVar1 = pWVar15._LocalKilledBy_k__BackingField == 1;
				}
				fStack_5c = UnityEngine_Time.get_time();
				fStack_5c = fStack_5c - this._t0_5__6;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_5c);
				pSVar8 = System_String.Format("burned to death: killed by A (fire) after {0:F1} s in the patch",pIVar7);
				if (__this_06 != null) {
					Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,pSVar8,in_x3);
					if ((this.B != null) && (pWVar15 = this.B.combat, pWVar15 != null)) {
						Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar15,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
						UVar20.z = -16.0;
						UVar20.x = 10.0;
						UVar20.y = 0.0;
						pSVar9 = Wardraft_Dev_GrenadeSelfTest.Place(__this_05,this.B,UVar20,pSVar8);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						iVar2 = 0xb;
		code_r0x02975e70:
						this.__1__state = iVar2;
						return true;
					}
				}
			}
			break;
		default:
			this.__1__state = -1;
			fVar17 = UnityEngine_Time.get_time();
			pWVar12 = this._s_5__2;
			if (pWVar12 != null) {
				if (fVar17 - this._lit_5__5 < pWVar12.fireBurnSeconds + pWVar12.fireDieDownSeconds + 0.3)
				{
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar2 = 0xc;
					goto code_r0x02975e70;
				}
				if (this.B != null) {
					UVar20 = Wardraft_Dev_ArmsTestKit_World.W(this.B,this._spot_5__3);
					if (this.B != null) {
						pWVar15 = this.B.combat;
						pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar17 = (pUVar14.upVector).x;
						fVar18 = (pUVar14.upVector).y;
						fVar19 = (pUVar14.upVector).z;
						if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						point.y = UVar20.y + fVar18 * 0.5;
						point.x = UVar20.x + fVar17 * 0.5;
						point.z = UVar20.z + fVar19 * 0.5;
						bVar1 = Wardraft_Combat_FireSystem.InFire(pWVar15,point,&pWStack_58);
						if (__this_06 != null) {
							Wardraft_Dev_GrenadeSelfTest.Check(__this_06,(bool)(~bVar1 & 1),"after burn + die-down: the patch no longer burns anyone",in_x3);
							method_00 = Wardraft_Dev_GrenadeSelfTest_TypeInfo;
							if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							__this_00 = Wardraft_Dev_GrenadeSelfTest.FirstFx(method_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
							if (bVar1) {
								bVar1 = true;
							}
							else {
								if (__this_00 == null) break;
								fVar17 = Wardraft_Effects_FirePatchFx.get_FlameRateNow(__this_00);
								bVar1 = fVar17 < 0.01;
							}
							Wardraft_Dev_GrenadeSelfTest.Check(__this_06,bVar1,"its flames have stopped (smoke / embers still fading)",in_x3);
							return false;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Fire>d__33_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Fuse>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1001
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	public ArmsTestKit.World A; // 0x28
	public ArmsTestKit.World B; // 0x30
	private ArmsTestKit.Rig <me>5__2; // 0x38
	private Grenade <g>5__3; // 0x40
	private float <released>5__4; // 0x48
	private int <e0>5__5; // 0x4C
	private float <bounceAt>5__6; // 0x50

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
		bool bVar1;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar2;
		UnityEngine_Rigidbody_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_Interaction_HandGrabber_o *pWVar4;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *arg2;
		UnityEngine_Transform_o *__this_01;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_o *pWVar10;
		Wardraft_Weapons_GrenadeBelt_o *pWVar11;
		int iVar12;
		Wardraft_Dev_GrenadeSelfTest_o *__this_02;
		Wardraft_Weapons_Grenade_o *pWVar13;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		int iVar14;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o rel_00;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_88;
		float fStack_6c;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_68;

		if (0x14 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_02 != null) && (__this_02.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_02.report,"Fuse");
				if (this.A != null) {
					pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.A);
					this._me_5__2 = pWVar2;
					func_0x026009b8();
					this._g_5__3 = __this_02.armed;
					func_0x026009b8();
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,2.0);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			pWVar13 = this._g_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar1) {
				if (this._g_5__3 == null) break;
				if (this._g_5__3._State_k__BackingField != 1) goto code_r0x02976a50;
				if (__this_02 == null) break;
				bVar1 = __this_02.explosionsA == 0;
			}
			else {
		code_r0x02976a50:
				bVar1 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_02,bVar1,"held 2 s with the pin out: nothing (no cooking, fuse not running)",in_x3);
			if ((this._me_5__2 == null) || (pWVar4 = this._me_5__2.right, pWVar4 == null)) break;
			__this_01 = UnityEngine_Component.get_transform(pWVar4);
			if ((this.A == null) || (rel_00.z = 8.0, rel_00.x = -8.0, rel_00.y = 75.0, UVar20 = Wardraft_Dev_ArmsTestKit_World.W(this.A,rel_00), __this_01 == null)) break;
			UnityEngine_Transform.set_position(__this_01,UVar20);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Dev_ArmsTestKit.Frames(3);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar12 = 2;
			goto code_r0x02976e00;
		case 2:
			this.__1__state = -1;
			fVar17 = UnityEngine_Time.get_time();
			this._released_5__4 = fVar17;
			if (__this_02 != null) {
				this._e0_5__5 = __this_02.explosionsA;
				if (this._me_5__2 != null) {
					pWVar4 = this._me_5__2.right;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar4,false,0.0);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					iVar12 = 3;
					goto code_r0x02976e00;
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if (((this._g_5__3 == null) || (pWVar10 = this._g_5__3._Grabbable_k__BackingField, pWVar10 == null)) || (__this_00 = pWVar10.body, __this_00 == null)) break;
			UnityEngine_Rigidbody.set_useGravity(__this_00,false);
			if ((this._g_5__3 == null) || (__this_02 == null)) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_02,this._g_5__3._State_k__BackingField == 2,"let go: Live, fuse running",in_x3);
			goto code_r0x029761fc;
		case 4:
			this.__1__state = -1;
			if (__this_02 == null) break;
		code_r0x029761fc:
			iVar14 = __this_02.explosionsA;
			iVar12 = this._e0_5__5;
			if (iVar14 == iVar12) {
				fVar16 = UnityEngine_Time.get_time();
				fVar17 = this._released_5__4;
				if (fVar16 - fVar17 < 6.0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 4;
					goto code_r0x02976e00;
				}
				iVar14 = __this_02.explosionsA;
				iVar12 = this._e0_5__5;
			}
			else {
				fVar17 = this._released_5__4;
			}
			fVar17 = __this_02.lastExplosionTime - fVar17;
			if (iVar14 == iVar12 + 1) {
				if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
				if (pWVar5 == null) break;
				bVar1 = ABS(fVar17 - pWVar5.fuseSeconds) < 0.12;
			}
			else {
				bVar1 = false;
			}
			SStack_88._0_4_ = fVar17;
			pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_88);
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo);
			}
			pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
			if (pWVar5 != null) {
				WStack_68.grip = pWVar5.fuseSeconds;
				pIVar6 = func_0x02600b74(float_TypeInfo,&WStack_68);
				method_00 = 0x0;
				pSVar8 = System_String.Format("goes off {0:F2} s after leaving the hand (want {1})",pIVar7,pIVar6);
				Wardraft_Dev_GrenadeSelfTest.Check(__this_02,bVar1,pSVar8,method_00);
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar12 = 5;
		code_r0x02976e00:
				this.__1__state = iVar12;
				return true;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (this.B == null) break;
			__this_03 = this.B.items;
			pWVar13 = this._g_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar1) {
				if (this._g_5__3 == null) break;
				pWVar15 = this._g_5__3._Item_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar15,null);
				if (!bVar1) goto code_r0x02976af8;
				if ((this._g_5__3 == null) || (pWVar15 = this._g_5__3._Item_k__BackingField, pWVar15 == null)) break;
				iVar12 = pWVar15.itemId;
			}
			else {
		code_r0x02976af8:
				iVar12 = 0;
			}
			if (__this_03 == null) break;
			pWVar15 = Wardraft_Network_Items_ItemNetwork.Find(__this_03,iVar12);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar15,null);
			if (bVar1) {
				if ((this.B == null) || (pWVar9 = this.B.combat, pWVar9 == null)) break;
				bVar1 = 0 < pWVar9._ExplosionsSeen_k__BackingField;
			}
			else {
				bVar1 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_02,bVar1,"removed for everybody, B got the explosion",in_x3);
			if ((this.A == null) || (pWVar9 = this.A.combat, pWVar9 == null)) break;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar9,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar12 = 6;
			goto code_r0x02976e00;
		case 6:
			this.__1__state = -1;
			if (((this._me_5__2 != null) && (pWVar11 = this._me_5__2.belt, pWVar11 != null)) && (__this_02 != null)) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_02,pWVar11._Count_k__BackingField == 1,"respawn: 1 grenade again",in_x3);
				if ((this.A != null) && (pWVar9 = this.A.combat, pWVar9 != null)) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar9,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 7;
					goto code_r0x02976e00;
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (((this._me_5__2 != null) && (pWVar11 = this._me_5__2.belt, pWVar11 != null)) && (__this_02 != null)) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_02,pWVar11._Count_k__BackingField == 1,"respawning with an unused grenade: still 1 (never stacks)",in_x3);
				if ((this._me_5__2 != null) && (this.A != null)) {
					pWVar4 = this._me_5__2.right;
					rel.z = 8.0;
					rel.x = -8.0;
					rel.y = 1.2;
					UVar20 = Wardraft_Dev_ArmsTestKit_World.W(this.A,rel);
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar4,UVar20);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					iVar12 = 8;
					goto code_r0x02976e00;
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (this._me_5__2 == null) break;
			pWVar4 = this._me_5__2.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
			}
			pSVar3 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar4);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar12 = 9;
			goto code_r0x02976e00;
		case 9:
			this.__1__state = -1;
			if (this._me_5__2 != null) {
				pWVar4 = this._me_5__2.right;
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
				}
				pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar4,true,0.0);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar12 = 10;
		code_r0x02976810:
				this.__1__state = iVar12;
				return true;
			}
			break;
		case 10:
			this.__1__state = -1;
			if ((this._me_5__2 != null) && (pWVar11 = this._me_5__2.belt, pWVar11 != null)) {
				this._g_5__3 = pWVar11._Current_k__BackingField;
				func_0x026009b8(&this._g_5__3);
				if (this._me_5__2 != null) {
					pWVar4 = this._me_5__2.right;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar4,true,1.0);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					iVar12 = 0xb;
					goto code_r0x02976810;
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (__this_02 != null) {
				this._e0_5__5 = __this_02.explosionsA;
				fVar17 = UnityEngine_Time.get_time();
				this._released_5__4 = fVar17;
				if (this._me_5__2 != null) {
					pWVar4 = this._me_5__2.right;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar4,false,0.0);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					iVar12 = 0xc;
					goto code_r0x02976e00;
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			this._bounceAt_5__6 = -1.0;
			goto code_r0x029765bc;
		case 0xd:
			this.__1__state = -1;
		code_r0x029765bc:
			if (__this_02 == null) break;
			if (__this_02.explosionsA == this._e0_5__5) {
				fVar16 = UnityEngine_Time.get_time();
				fVar17 = this._released_5__4;
				if (fVar16 - fVar17 < 6.0) {
					if (this._bounceAt_5__6 < 0.0) {
						pWVar13 = this._g_5__3;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar13,null);
						if (bVar1) {
							if (this._g_5__3 == null) break;
							if (this._g_5__3._Bounced_k__BackingField != false) {
								fVar17 = UnityEngine_Time.get_time();
								this._bounceAt_5__6 = fVar17 - this._released_5__4;
							}
						}
					}
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 0xd;
					goto code_r0x02976e00;
				}
			}
			else {
				fVar17 = this._released_5__4;
			}
			fVar16 = __this_02.lastExplosionTime;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
			if (pWVar5 == null) break;
			fVar18 = pWVar5.fuseSeconds;
			pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get();
			if (pWVar5 == null) break;
			fVar19 = this._bounceAt_5__6;
			fVar16 = fVar16 - fVar17;
			fVar18 = fVar18 - pWVar5.bounceCut;
			SStack_88._0_4_ = fVar19;
			pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_88);
			WStack_68.grip = fVar16;
			pIVar6 = func_0x02600b74(float_TypeInfo,&WStack_68);
			fStack_6c = fVar18;
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_6c);
			pSVar8 = System_String.Format("bounced at {0:F2} s: went off at {1:F2} s (4 - 2 = {2})",pIVar7,pIVar6,arg2);
			Wardraft_Dev_GrenadeSelfTest.Check(__this_02,0.0 < fVar19 && ABS(fVar16 - fVar18) < 0.15,pSVar8,arg2);
			if ((this.A == null) || (pWVar9 = this.A.combat, pWVar9 == null)) break;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar9,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xe;
			goto code_r0x02976e00;
		case 0xe:
			this.__1__state = -1;
			if ((this._me_5__2 != null) && (this.A != null)) {
				pWVar4 = this._me_5__2.right;
				UVar20.z = 8.0;
				UVar20.x = -8.0;
				UVar20.y = 1.0;
				UVar20 = Wardraft_Dev_ArmsTestKit_World.W(this.A,UVar20);
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar4,UVar20);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar12 = 0xf;
				goto code_r0x02976e00;
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (this._me_5__2 != null) {
				pWVar4 = this._me_5__2.right;
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
				}
				pSVar3 = Wardraft_Dev_ArmsTestKit.PressSecondary(pWVar4);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar12 = 0x10;
				goto code_r0x02976e00;
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (this._me_5__2 != null) {
				pWVar4 = this._me_5__2.right;
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
				}
				pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar4,true,0.0);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar12 = 0x11;
				goto code_r0x02976810;
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if ((this._me_5__2 != null) && (pWVar11 = this._me_5__2.belt, pWVar11 != null)) {
				this._g_5__3 = pWVar11._Current_k__BackingField;
				func_0x026009b8(&this._g_5__3);
				if (this._me_5__2 != null) {
					pWVar4 = this._me_5__2.right;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar4,true,1.0);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					iVar12 = 0x12;
					goto code_r0x02976810;
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if (__this_02 == null) break;
			this._e0_5__5 = __this_02.explosionsA;
			if ((this._me_5__2 == null) || (pWVar4 = this._me_5__2.right, pWVar4 == null)) break;
			Wardraft_Interaction_HandGrabber.DropHeld(pWVar4);
			if (this._me_5__2 == null) break;
			pWVar4 = this._me_5__2.right;
			SStack_88.hasValue = false;
			SStack_88._1_3_ = 0;
			SStack_88.value.grip = 0.0;
			SStack_88.value.trigger = 0.0;
			SStack_88.value.primary = false;
			SStack_88.value.secondary = false;
			SStack_88.value._10_2_ = 0;
			SStack_88.value.stick.x = 0.0;
			SStack_88.value.stick.y = 0.0;
			WStack_68.grip = 0.0;
			WStack_68.trigger = 0.0;
			WStack_68.primary = false;
			WStack_68.secondary = false;
			WStack_68._10_2_ = 0;
			WStack_68.stick.x = 0.0;
			WStack_68.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_88,&WStack_68, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar4 == null) break;
			(pWVar4._Simulated_k__BackingField).value.stick = SStack_88.value.stick;
			(pWVar4._Simulated_k__BackingField).value.trigger = SStack_88.value.trigger;
			(pWVar4._Simulated_k__BackingField).value.primary = SStack_88.value.primary;
			(pWVar4._Simulated_k__BackingField).value.secondary = SStack_88.value.secondary;
			*(undefined2 *)&(pWVar4._Simulated_k__BackingField).value.field_0xa = SStack_88.value._10_2_;
			(pWVar4._Simulated_k__BackingField).hasValue = SStack_88.hasValue;
			*(undefined3 *)&(pWVar4._Simulated_k__BackingField).field_0x1 = SStack_88._1_3_;
			(pWVar4._Simulated_k__BackingField).value.grip = SStack_88.value.grip;
			if (this._g_5__3 == null) break;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_02,this._g_5__3._State_k__BackingField == 2,"dropped with the pin out (death drop): live",in_x3);
			fVar17 = UnityEngine_Time.get_time();
			this._released_5__4 = fVar17;
			goto code_r0x029768d0;
		case 0x13:
			this.__1__state = -1;
			if (__this_02 == null) break;
		code_r0x029768d0:
			iVar12 = __this_02.explosionsA;
			iVar14 = this._e0_5__5;
			if (iVar12 == iVar14) {
				fVar16 = UnityEngine_Time.get_time();
				fVar17 = this._released_5__4;
				if (fVar16 - fVar17 < 6.0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 0x13;
					goto code_r0x02976e00;
				}
				iVar12 = __this_02.explosionsA;
				iVar14 = this._e0_5__5;
			}
			else {
				fVar17 = this._released_5__4;
			}
			SStack_88._0_4_ = __this_02.lastExplosionTime - fVar17;
			pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_88);
			pSVar8 = System_String.Format("...and goes off after its fuse ({0:F2} s)",pIVar7);
			Wardraft_Dev_GrenadeSelfTest.Check(__this_02,iVar12 == iVar14 + 1,pSVar8,in_x3);
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_FireSystem.Clear();
			if ((this.A == null) || (pWVar9 = this.A.combat, pWVar9 == null)) break;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar9,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			if ((this.B == null) || (pWVar9 = this.B.combat, pWVar9 == null)) break;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar9,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.3);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar12 = 0x14;
			goto code_r0x02976e00;
		case 0x14:
			this.__1__state = -1;
			return false;
		}
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Fuse>d__27_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Place>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1002
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmsTestKit.World w; // 0x20
	public Vector3 rel; // 0x28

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
		bool bVar1;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar2;
		System_Collections_IEnumerator_o *pSVar3;
		int iVar4;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o value;

		bVar1 = false;
		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (((this.w != null) && (pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.w), pWVar2 != null)) && (this.w != null)) {
				__this_00 = pWVar2.root;
				value = Wardraft_Dev_ArmsTestKit_World.W(this.w,this.rel);
				if (__this_00 != null) {
					UnityEngine_Transform.set_position(__this_00,value);
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_ArmsTestKit.Frames(4);
					this.__2__current = pSVar3;
					func_0x026009b8();
					iVar4 = 1;
					bVar1 = true;
					goto LAB_02976f48;
				}
			}
			ThrowNullReferenceException();
		}
		iVar4 = -1;
		LAB_02976f48:
		this.__1__state = iVar4;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Place>d__28_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Pools>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1003
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	private int <pool>5__2; // 0x28
	private float <worst>5__3; // 0x2C
	private float <t0>5__4; // 0x30
	private CombatNetwork <core>5__5; // 0x38
	private int <f>5__6; // 0x40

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
		bool bVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Transform_o *__this_00;
		undefined8 *puVar4;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		long *plVar6;
		Wardraft_Effects_ExplosionFx_o *pWVar7;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar8;
		Il2CppObject *arg1;
		System_String_o *pSVar9;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_Dev_GrenadeSelfTest_o *__this_01;
		System_Collections_Generic_List_ExplosionFx__o *pSVar15;
		Wardraft_Combat_CombatNetwork_o **ppWVar16;
		System_Text_StringBuilder_o *__this_02;
		System_Collections_Generic_List_FirePatchFx__o *pSVar17;
		int iVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		int iStack_8c;
		int iStack_88;
		float fStack_84;

		iVar2 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar2 == 2) {
			this.__1__state = -1;
			if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
			}
			pSVar15 = Wardraft_Effects_ExplosivePools.explosions;
			if (pSVar15 != null) {
				lVar12 = *(long *)pSVar15;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_ExplosionFx__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerable<ExplosionFx>_TypeInfo) {
							puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_029773f8;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar4 = (undefined8 *) func_0x025e35b8(pSVar15,System_Collections_Generic_IEnumerable<ExplosionFx>_TypeInfo, 0);
		LAB_029773f8:
				plVar6 = (long *)(*(code *)*puVar4)(pSVar15,puVar4[1]);
				iVar2 = 0;
				do {
					lVar12 = *plVar6;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_02977474;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar4 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02977474:
					uVar13 = (*(code *)*puVar4)(plVar6,puVar4[1]);
					if ((uVar13 & 1) == 0) {
						if (plVar6 == (long *)0x0) goto LAB_029776a4;
						lVar12 = *plVar6;
						uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
						if (uVar13 == 0) goto LAB_02977564;
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						goto LAB_0297754c;
					}
					lVar12 = *plVar6;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_ExplosionFx__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<ExplosionFx>_TypeInfo) {
								puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_029774d0;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar4 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<ExplosionFx>_TypeInfo,0);
		LAB_029774d0:
					pWVar7 = (*(code *)*puVar4)(plVar6,puVar4[1]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
					if (bVar1) {
						bVar1 = Wardraft_Effects_ExplosionFx.get_LightOn(pWVar7);
						iVar2 = iVar2 + (uint)bVar1;
					}
				} while( true );
			}
		}
		else if (iVar2 == 1) {
			this.__1__state = -1;
			iVar2 = this._f_5__6 + 1;
			this._f_5__6 = iVar2;
			if (iVar2 < 0x1e) {
		LAB_02977658:
				fVar20 = this._worst_5__3;
				fVar21 = UnityEngine_Time.get_unscaledDeltaTime();
				if (fVar20 <= fVar21) {
					fVar20 = fVar21;
				}
				this._worst_5__3 = fVar20;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
			}
			pSVar15 = Wardraft_Effects_ExplosivePools.explosions;
			if (pSVar15 != null) {
				lVar12 = *(long *)pSVar15;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_ExplosionFx__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerable<ExplosionFx>_TypeInfo) {
							puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_029777b4;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar4 = (undefined8 *) func_0x025e35b8(pSVar15,System_Collections_Generic_IEnumerable<ExplosionFx>_TypeInfo, 0);
		LAB_029777b4:
				plVar6 = (long *)(*(code *)*puVar4)(pSVar15,puVar4[1]);
				iVar2 = 0;
				iVar18 = 0;
				do {
					lVar12 = *plVar6;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_02977834;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar4 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02977834:
					uVar13 = (*(code *)*puVar4)(plVar6,puVar4[1]);
					if ((uVar13 & 1) == 0) {
						if (plVar6 == (long *)0x0) goto LAB_02977978;
						lVar12 = *plVar6;
						uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
						if (uVar13 == 0) goto LAB_02977950;
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						goto LAB_02977938;
					}
					lVar12 = *plVar6;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_ExplosionFx__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<ExplosionFx>_TypeInfo) {
								puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_02977890;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar4 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<ExplosionFx>_TypeInfo,0);
		LAB_02977890:
					pWVar7 = (*(code *)*puVar4)(plVar6,puVar4[1]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
					if (bVar1) {
						bVar1 = Wardraft_Effects_ExplosionFx.get_Busy(pWVar7);
						if ((bVar1) && (this._t0_5__4 <= pWVar7.startedAt)) {
							iVar2 = iVar2 + 1;
							Wardraft_Effects_ExplosionFx.get_LightOn(pWVar7);
							iVar3 = Wardraft_Effects_ExplosionFx.get_ParticleCount(pWVar7);
							iVar18 = iVar3 + iVar18;
						}
					}
				} while( true );
			}
		}
		else {
			if (iVar2 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.report != null)) {
				pMVar10 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_01.report,"Effects / performance");
				__this_00 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pMVar10);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 == null) goto LAB_02977d68;
					UVar23 = UnityEngine_Transform.get_position(__this_00);
					UVar24 = UnityEngine_Transform.get_forward(__this_00);
					fVar22 = UVar23.x + UVar24.x * 25.0;
					fVar21 = UVar23.y + UVar24.y * 25.0;
					fVar20 = UVar23.z + UVar24.z * 25.0;
				}
				else {
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar22 = (pUVar11.zeroVector).x;
					fVar21 = (pUVar11.zeroVector).y;
					fVar20 = (pUVar11.zeroVector).z;
				}
				if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Effects_ExplosivePools.Prewarm();
				if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar15 = Wardraft_Effects_ExplosivePools.explosions;
				if (pSVar15 != null) {
					lVar12 = *(long *)pSVar15;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IReadOnlyCollection_ExplosionFx__c **)(piVar14 + -2) == System_Collections_Generic_IReadOnlyCollection<ExplosionFx>_TypeInfo) {
								puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_02977580;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar4 = (undefined8 *) func_0x025e35b8(pSVar15, System_Collections_Generic_IReadOnlyCollection<ExplosionFx>_TypeInfo,0);
		LAB_02977580:
					iVar2 = (*(code *)*puVar4)(pSVar15,puVar4[1]);
					this._pool_5__2 = iVar2;
					this._worst_5__3 = 0.0;
					fVar19 = UnityEngine_Time.get_time();
					this._t0_5__4 = fVar19;
					pWVar5 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
					Wardraft_Combat_CombatNetwork.ctor(pWVar5,0x0,"PoolTest");
					ppWVar16 = &this._core_5__5;
					*ppWVar16 = pWVar5;
					func_0x026009b8(ppWVar16,pWVar5);
					pWVar5 = *ppWVar16;
					if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_ExplosionSystem.Attach(pWVar5);
					iVar2 = 0;
					do {
						if (*ppWVar16 == null) goto LAB_02977d68;
						UVar23.x = fVar22 + (float)iVar2 * 3.0;
						UVar23.y = fVar21 + 30.0;
						UVar23.z = fVar20 + 0.0;
						Wardraft_Combat_CombatNetwork.Explode(*ppWVar16,UVar23,999,0);
						iVar2 = iVar2 + 1;
					} while (iVar2 != 4);
					this._f_5__6 = 0;
					goto LAB_02977658;
				}
			}
		}
		goto LAB_02977d68;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_0297754c:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_02977698;
			}
		}
		LAB_02977564:
		puVar4 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_02977698:
		(*(code *)*puVar4)(plVar6,puVar4[1]);
		LAB_029776a4:
		if (__this_01 != null) {
			Wardraft_Dev_GrenadeSelfTest.Check(__this_01,iVar2 == 0,"max one short light each: all lights off after 0.3 s",in_x3);
			__this_02 = __this_01.report;
			fStack_84 = this._worst_5__3 * 1000.0;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_84);
			pSVar9 = System_String.Format("  (info: worst editor frame during 4 explosions {0:F1} ms)",pIVar8);
			if (__this_02 != null) {
				System_Text_StringBuilder.AppendLine(__this_02,pSVar9);
				pWVar5 = this._core_5__5;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_ExplosionSystem.Detach(pWVar5);
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_FireSystem.Clear();
				return false;
			}
		}
		goto LAB_02977d68;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_02977938:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_0297796c;
			}
		}
		LAB_02977950:
		puVar4 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0297796c:
		(*(code *)*puVar4)(plVar6,puVar4[1]);
		LAB_02977978:
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Effects_ExplosivePools.fires;
		if (pSVar17 != null) {
			lVar12 = *(long *)pSVar17;
			uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerable_FirePatchFx__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerable<FirePatchFx>_TypeInfo) {
						puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_02977a2c;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar4 = (undefined8 *) func_0x025e35b8(pSVar17,System_Collections_Generic_IEnumerable<FirePatchFx>_TypeInfo,0);
		LAB_02977a2c:
			plVar6 = (long *)(*(code *)*puVar4)(pSVar17,puVar4[1]);
			do {
				lVar12 = *plVar6;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_02977aa4;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02977aa4:
				uVar13 = (*(code *)*puVar4)(plVar6,puVar4[1]);
				if ((uVar13 & 1) == 0) {
					if (plVar6 == (long *)0x0) goto LAB_02977bb0;
					lVar12 = *plVar6;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 == 0) goto LAB_02977b88;
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					goto LAB_02977b70;
				}
				lVar12 = *plVar6;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_FirePatchFx__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<FirePatchFx>_TypeInfo) {
							puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_02977b00;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				puVar4 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<FirePatchFx>_TypeInfo,0);
		LAB_02977b00:
				x = (*(code *)*puVar4)(plVar6,puVar4[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
			} while( true );
		}
		goto LAB_02977d68;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_02977b70:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_02977ba4;
			}
		}
		LAB_02977b88:
		puVar4 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_02977ba4:
		(*(code *)*puVar4)(plVar6,puVar4[1]);
		LAB_02977bb0:
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Effects_ExplosivePools.explosions;
		if (pSVar15 != null) {
			lVar12 = *(long *)pSVar15;
			uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IReadOnlyCollection_ExplosionFx__c **)(piVar14 + -2) == System_Collections_Generic_IReadOnlyCollection<ExplosionFx>_TypeInfo) {
						puVar4 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_02977c60;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar4 = (undefined8 *) func_0x025e35b8(pSVar15, System_Collections_Generic_IReadOnlyCollection<ExplosionFx>_TypeInfo,0);
		LAB_02977c60:
			fVar21 = (float)(*(code *)*puVar4)(pSVar15,puVar4[1]);
			fVar20 = (float)this._pool_5__2;
			fStack_84 = fVar20;
			pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_84);
			iStack_88 = iVar2;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_88);
			pMVar10 = 0x0;
			pSVar9 = System_String.Format("4 at once: pooled ({0} prebuilt, {1} playing, nothing created)",pIVar8,arg1);
			if (__this_01 != null) {
				Wardraft_Dev_GrenadeSelfTest.Check(__this_01,iVar2 == 4 && fVar21 == fVar20,pSVar9,pMVar10);
				iStack_8c = iVar18;
				pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_8c);
				pSVar9 = System_String.Format("{0} particles for 4 explosions (≤ 90 each)",pIVar8);
				Wardraft_Dev_GrenadeSelfTest.Check(__this_01,iVar18 < 0x169,pSVar9,pMVar10);
				pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar8,0.3);
				this.__2__current = pIVar8;
				func_0x026009b8(&this.__2__current,pIVar8);
				this.__1__state = 2;
				return true;
			}
		}
		LAB_02977d68:
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Pools>d__40_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Push>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1004
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	public ArmsTestKit.World A; // 0x28
	public ArmsTestKit.World C; // 0x30
	private ExplosiveSettings <s>5__2; // 0x38
	private NetworkedGrabbable <mag>5__3; // 0x40
	private int <pushed0>5__4; // 0x48
	private Vector3 <p0>5__5; // 0x4C
	private CorpseView <corpse>5__6; // 0x58
	private int <c0>5__7; // 0x60
	private Vector3 <torso0>5__8; // 0x64
	private Rigidbody <rb>5__9; // 0x70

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
		long lVar1;
		undefined1 auVar2 [12];
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		int iVar8;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar9;
		Wardraft_Dev_ArmsTestKit_World_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar10;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *__this_01;
		Wardraft_Combat_CombatNetwork_o *pWVar11;
		Wardraft_Combat_PlayerCombatState_o *p;
		System_Collections_IEnumerator_o *pSVar12;
		Wardraft_Dev_GrenadeSelfTest_o *__this_02;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Vector3_array *into;
		System_String_o *arg0;
		Il2CppObject *pIVar14;
		Il2CppObject *pIVar15;
		System_String_o *pSVar16;
		System_Collections_Generic_Dictionary_CombatNetwork__ExplosionSystem_Result__o *pSVar17;
		Il2CppObject *arg2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x3;
		System_String_o **ppSVar18;
		UnityEngine_Vector3_StaticFields *pUVar19;
		UnityEngine_Rigidbody_o *pUVar20;
		Wardraft_Dev_GrenadeSelfTest_o *__this_03;
		Wardraft_Network_Items_ItemNetwork_o *__this_04;
		UnityEngine_Object_o *pUVar21;
		Wardraft_Combat_CorpseView_o *pWVar22;
		Wardraft_Combat_CorpseView_o **ppWVar23;
		GorillaLocomotion_Player_o *x;
		uint uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o rel_00;
		UnityEngine_Vector3_o rel_01;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		undefined4 uStack_194;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_190;
		bool abStack_154 [4];
		UnityEngine_RaycastHit_o UStack_150;
		UnityEngine_Vector3_o UStack_120;
		bool abStack_114 [4];
		UnityEngine_RaycastHit_o UStack_110;
		undefined8 uStack_e0;
		undefined4 uStack_d8;
		float fStack_d4;
		float fStack_d0;
		undefined4 uStack_cc;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined4 uStack_b0;
		long lStack_a8;

		lVar1 = tpidr_el0;
		lStack_a8 = *(long *)(lVar1 + 0x28);
		abStack_114[0] = false;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		UStack_150.m_UV.y = 0.0;
		UStack_150.m_Collider = 0;
		UStack_150.m_UV.x = 0.0;
		UStack_150.m_Point.z = 0.0;
		UStack_150.m_Normal.x = 0.0;
		UStack_150.m_Point.x = 0.0;
		UStack_150.m_Point.y = 0.0;
		UStack_150.m_FaceID = 0;
		UStack_150.m_Distance = 0.0;
		UStack_150.m_Normal.y = 0.0;
		UStack_150.m_Normal.z = 0.0;
		abStack_154[0] = false;
		if (8 < (uint)this.__1__state) goto LAB_02978aac;
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_03 == null) || (__this_03.report == null)) goto code_r0x029796dc;
			System_Text_StringBuilder.AppendLine(__this_03.report,"Push");
			__this_03.clearFires = true;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get();
			this._s_5__2 = pWVar9;
			func_0x026009b8(&this._s_5__2,pWVar9);
			__this_00 = this.A;
			if (__this_00 == null) goto code_r0x029796dc;
			__this_04 = __this_00.items;
			rel.z = -5.0;
			rel.x = 5.0;
			rel.y = 0.05;
			UVar34 = Wardraft_Dev_ArmsTestKit_World.W(__this_00,rel);
			uStack_c0 = 0;
			uStack_b8 = 0;
			uStack_b0 = 0;
			uStack_e0 = 0;
			uStack_d8 = 0;
			fStack_d4 = 0.0;
			fStack_d0 = 0.0;
			uStack_cc = (float)((uint)uStack_cc._3_1_ << 0x18);
			if (__this_04 == null) goto code_r0x029796dc;
			WStack_190.grabWith._1_7_ = 0;
			bVar7 = true;
			WStack_190.insertMag = 0x0;
			WStack_190.holdStill = false;
			WStack_190._1_3_ = 0;
			WStack_190.tag = 0;
			WStack_190._25_8_ = 0;
			WStack_190.exactPose = true;
			WStack_190.chambered = false;
			WStack_190._17_3_ = 0;
			WStack_190.rounds = -1;
			WStack_190.reserve._0_1_ = 0;
			WStack_190._41_7_ = 0;
			pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_04,"GlockMag",UVar34, UnityEngine_Quaternion.identityQuaternion, &WStack_190);
			this._mag_5__3 = pWVar10;
			func_0x026009b8();
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.6);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			this.__1__state = 1;
			goto LAB_02978c48;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
			}
			this._pushed0_5__4 = Wardraft_Combat_ExplosionSystem._ItemsPushed_k__BackingField;
			if ((this._mag_5__3 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar13 == null)) goto code_r0x029796dc;
			UVar34 = UnityEngine_Transform.get_position(pUVar13);
			(this._p0_5__5).x = UVar34.x;
			(this._p0_5__5).y = UVar34.y;
			(this._p0_5__5).z = UVar34.z;
			if (__this_03 == null) goto code_r0x029796dc;
			rel_00.z = -5.0;
			rel_00.x = 5.8;
			rel_00.y = 0.15;
			pSVar12 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_03,this.A,rel_00,1,in_x3);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar8 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar8 = 3;
			goto code_r0x02978884;
		case 3:
			this.__1__state = -1;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo,method);
			}
			if (this._pushed0_5__4 < Wardraft_Combat_ExplosionSystem._ItemsPushed_k__BackingField) {
				if ((this._mag_5__3 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar13 == null)) goto code_r0x029796dc;
				UVar34 = UnityEngine_Transform.get_position(pUVar13);
				fVar31 = (this._p0_5__5).x;
				fVar32 = (this._p0_5__5).y;
				fVar33 = (this._p0_5__5).z;
				fVar31 = UVar34.x - fVar31;
				fVar32 = UVar34.y - fVar32;
				fVar33 = UVar34.z - fVar33;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = 0.3 < SQRT(fVar33 * fVar33 + fVar31 * fVar31 + fVar32 * fVar32);
			}
			else {
				bVar7 = false;
			}
			if ((this._mag_5__3 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar13 == null)) goto code_r0x029796dc;
			UVar34 = UnityEngine_Transform.get_position(pUVar13);
			fVar31 = (this._p0_5__5).x;
			fVar32 = (this._p0_5__5).y;
			fVar33 = (this._p0_5__5).z;
			fVar31 = UVar34.x - fVar31;
			fVar32 = UVar34.y - fVar32;
			fVar33 = UVar34.z - fVar33;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uStack_e0 = CONCAT44(uStack_e0._4_4_,SQRT(fVar33 * fVar33 + fVar31 * fVar31 + fVar32 * fVar32));
			pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_e0);
			pSVar16 = System_String.Format("a loose mag is blown away ({0:F2} m)",pIVar14);
			if (__this_03 == null) goto code_r0x029796dc;
			Wardraft_Dev_GrenadeSelfTest.Check(__this_03,bVar7,pSVar16,in_x3);
			rel_01.z = -5.0;
			rel_01.x = -5.0;
			rel_01.y = 0.0;
			pSVar12 = Wardraft_Dev_GrenadeSelfTest.Place(__this_02,this.C,rel_01,pSVar16);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar8 = 4;
			goto code_r0x02978c40;
		case 4:
			this.__1__state = -1;
			if ((this.C == null) || (pWVar11 = this.C.combat, pWVar11 == null)) goto code_r0x029796dc;
			Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar11,500);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,2.5);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar8 = 5;
		code_r0x02978c40:
			this.__1__state = iVar8;
			goto code_r0x02978c44;
		case 5:
			this.__1__state = -1;
			if ((((this.A == null) || (__this_01 = this.A.players, __this_01 == null)) || (pIVar14 = System_Collections_Generic_Dictionary<int,_object>.get_Item(__this_01,3,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__), pIVar14 == null)) || (pIVar14[3].monitor == (void *)0x0)) goto code_r0x029796dc;
			ppWVar23 = &this._corpse_5__6;
			*ppWVar23 = *(Wardraft_Combat_CorpseView_o **)((long)pIVar14[3].monitor + 0xb0);
			func_0x026009b8(ppWVar23);
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._c0_5__7 = Wardraft_Combat_ExplosionSystem._CorpsesPushed_k__BackingField;
			pWVar22 = this._corpse_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar22,null);
			if (bVar7) {
				if (*ppWVar23 == null) goto code_r0x029796dc;
				pUVar21 =  Wardraft_Combat_CorpseView.get_TorsoBody(*ppWVar23);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar21,null);
				if (!bVar7) goto code_r0x02978ab4;
				if ((*ppWVar23 == null) || (pUVar20 = Wardraft_Combat_CorpseView.get_TorsoBody(*ppWVar23), pUVar20 == null)) goto code_r0x029796dc;
				UVar34 = UnityEngine_Rigidbody.get_position(pUVar20);
				fVar31 = UVar34.z;
				fVar32 = UVar34.y;
				fVar33 = UVar34.x;
			}
			else {
		code_r0x02978ab4:
				pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar33 = (pUVar19.zeroVector).x;
				fVar32 = (pUVar19.zeroVector).y;
				fVar31 = (pUVar19.zeroVector).z;
			}
			if (this == null) goto code_r0x029796dc;
			(this._torso0_5__8).x = fVar33;
			(this._torso0_5__8).y = fVar32;
			(this._torso0_5__8).z = fVar31;
			if (__this_03 == null) goto code_r0x029796dc;
			UVar34.z = -5.0;
			UVar34.x = -4.2;
			UVar34.y = 0.15;
			pSVar12 = Wardraft_Dev_GrenadeSelfTest.Blast(__this_03,this.A,UVar34,1,in_x3);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar8 = 6;
			break;
		case 6:
			this.__1__state = -1;
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.4);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar8 = 7;
		code_r0x02978884:
			this.__1__state = iVar8;
		code_r0x02978c44:
			bVar7 = true;
			goto LAB_02978c48;
		case 7:
			this.__1__state = -1;
			pWVar22 = this._corpse_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar22,null);
			if (bVar7) {
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_ExplosionSystem._CorpsesPushed_k__BackingField <= this._c0_5__7) goto code_r0x02978928;
				if ((this._corpse_5__6 == null) || (pUVar20 = Wardraft_Combat_CorpseView.get_TorsoBody(this._corpse_5__6), pUVar20 == null)) goto code_r0x029796dc;
				UVar34 = UnityEngine_Rigidbody.get_position(pUVar20);
				fVar31 = (this._torso0_5__8).x;
				fVar32 = (this._torso0_5__8).y;
				fVar33 = (this._torso0_5__8).z;
				fVar31 = UVar34.x - fVar31;
				fVar32 = UVar34.y - fVar32;
				fVar33 = UVar34.z - fVar33;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = 0.2 < SQRT(fVar33 * fVar33 + fVar31 * fVar31 + fVar32 * fVar32);
			}
			else {
		code_r0x02978928:
				bVar7 = false;
			}
			if (__this_03 == null) {
		code_r0x029796dc:
				ThrowNullReferenceException();
			}
			Wardraft_Dev_GrenadeSelfTest.Check(__this_03,bVar7,"a dead body nearby is thrown",in_x3);
			if (this.C == null) goto code_r0x029796dc;
			pWVar11 = this.C.combat;
			UStack_120.z = 0.0;
			UStack_120.x = 0.0;
			UStack_120.y = 0.0;
			if (pWVar11 == null) goto code_r0x029796dc;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar11,0.0,(UnityEngine_Vector3_o)ZEXT812(0));
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_FireSystem.Clear();
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			x = GorillaLocomotion_Player._instance;
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			p = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			if (pWVar11 == null) {
		code_r0x02978a94:
				ppSVar18 = &"push on the real player: needs the spawned local player";
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(x,null);
				if (bVar7) goto code_r0x02978a94;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Equality(p,null);
				if ((bVar7) || (pWVar11._LocalDead_k__BackingField != false)) goto code_r0x02978a94;
				if (x == null) goto code_r0x029796dc;
				pUVar20 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
				this._rb_5__9 = pUVar20;
				func_0x026009b8();
				if ((x.headCollider == null) || (pUVar13 = UnityEngine_Component.get_transform(x.headCollider), pUVar13 == null)) goto code_r0x029796dc;
				UVar34 = UnityEngine_Transform.get_position(pUVar13);
				into = func_0x02600adc(UnityEngine_Vector3___TypeInfo,5);
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
				}
				Wardraft_Combat_ExplosionSystem.BodySamples(p,into);
				UVar35 = UnityEngine_Vector3.downVector;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar8 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				bVar7 = UnityEngine_Physics.Raycast(UVar34,UVar35,&UStack_110,4.0,iVar8,1);
				UVar35 = UnityEngine_RaycastHit.get_point(&UStack_110);
				if (x.headCollider == null) goto code_r0x029796dc;
				pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar33 = (pUVar19.upVector).x;
				fVar32 = (pUVar19.upVector).y;
				fVar31 = (pUVar19.upVector).z;
				pUVar13 = UnityEngine_Component.get_transform(x.headCollider);
				if (pUVar13 == null) goto code_r0x029796dc;
				UVar36 = UnityEngine_Transform.get_forward(pUVar13);
				fVar27 = UVar35.x + fVar33 * 0.04 + UVar36.x * 0.2;
				fVar32 = UVar35.y + fVar32 * 0.04 + UVar36.y * 0.2;
				fVar31 = UVar35.z + fVar31 * 0.04 + UVar36.z * 0.2;
				UVar35.y = fVar32;
				UVar35.x = fVar27;
				UVar35.z = fVar31;
				fVar33 = Wardraft_Combat_ExplosionSystem.NearestHitbox(p,UVar35,&UStack_120);
				if (this._s_5__2 == null) goto code_r0x029796dc;
				UVar36.y = fVar32;
				UVar36.x = fVar27;
				UVar36.z = fVar31;
				fVar32 = Wardraft_Combat_ExplosionSystem.Exposure(UVar36,into,fVar33 <= this._s_5__2.killRadius,abStack_114);
				if (abStack_114[0] == false && ((bVar7 ^ 0xffU) & 1) == 0) {
					if (this._s_5__2 == null) goto code_r0x029796dc;
					iVar8 = Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,fVar33,fVar32);
					bVar7 = 99 < iVar8;
				}
				else {
					bVar7 = false;
				}
				pUVar21 =  UnityEngine_RaycastHit.get_collider(&UStack_110);
				pSVar16 = "real player: grenade on the ground at its feet ({0}, {1:F2} m) = {2} damage (dead, not cover)";
				if (pUVar21 == null) {
					arg0 = 0x0;
				}
				else {
					arg0 = UnityEngine_Object.get_name(pUVar21);
				}
				uStack_e0 = CONCAT44(uStack_e0._4_4_,fVar33);
				pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_e0);
				if (this._s_5__2 == null) goto code_r0x029796dc;
				iVar8 = Wardraft_Weapons_ExplosiveSettings.DamageAt(this._s_5__2,fVar33,fVar32);
				uStack_c0 = CONCAT44(uStack_c0._4_4_,iVar8);
				pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_c0);
				pSVar16 = System_String.Format(pSVar16,arg0,pIVar14,pIVar15);
				Wardraft_Dev_GrenadeSelfTest.Check(__this_03,bVar7,pSVar16,pIVar15);
				uVar24 = 0xffffffff;
				do {
					auVar2._4_8_ = 0;
					auVar2._0_4_ = (float)(int)(uVar24 + 1) * 5.625 * 0.017453292;
					rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
					UVar35 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
					pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar31 = (pUVar19.upVector).x;
					fVar33 = (pUVar19.upVector).y;
					fVar32 = (pUVar19.upVector).z;
					if (cRam0000000005e09130 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09130 = '\x01';
						pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					UVar36 = pUVar19.downVector;
					if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar8 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					fVar27 = (float)(uVar24 + 1 & 3) * 0.15 + 4.9;
					origin.x = UVar34.x + fVar27 * UVar35.x + fVar31 * 3.0;
					origin.y = UVar34.y + fVar27 * UVar35.y + fVar33 * 3.0;
					in_x3 = 0x0;
					origin.z = UVar34.z + fVar27 * UVar35.z + fVar32 * 3.0;
					bVar7 = UnityEngine_Physics.Raycast(origin,UVar36,&UStack_150,8.0,iVar8,1);
					if (bVar7) {
						UVar35 = UnityEngine_RaycastHit.get_point(&UStack_150);
						pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar31 = (pUVar19.upVector).x;
						fVar32 = (pUVar19.upVector).y;
						fVar33 = (pUVar19.upVector).z;
						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar31 = UVar35.x + fVar31 * 0.04;
						fVar27 = UVar35.y + fVar32 * 0.04;
						fVar32 = UVar35.z + fVar33 * 0.04;
						p_00.y = fVar27;
						p_00.x = fVar31;
						p_00.z = fVar32;
						fVar33 = Wardraft_Combat_ExplosionSystem.NearestHitbox(p,p_00,&UStack_120);
						if ((4.8 <= fVar33) && (fVar33 <= 5.3)) {
							if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							in_x3 = 0x0;
							p_01.y = fVar27;
							p_01.x = fVar31;
							p_01.z = fVar32;
							fVar33 = Wardraft_Combat_ExplosionSystem.Exposure(p_01,into,false,abStack_154);
							if (1.0 <= fVar33) {
								iVar8 = pWVar11._LocalHealth_k__BackingField;
								position.y = fVar27;
								position.x = fVar31;
								position.z = fVar32;
								Wardraft_Combat_CombatNetwork.Explode(pWVar11,position,999,0);
								if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar17 = Wardraft_Combat_ExplosionSystem.LastResult;
								if (pSVar17 ==  0x0) goto code_r0x029796dc;
								FUN_04355ef0(&uStack_e0,pSVar17,pWVar11, Method_System_Collections_Generic_Dictionary<CombatNetwork,_ExplosionSystem_Result>_get_Item__);
								fVar6 = uStack_cc;
								fVar5 = fStack_d0;
								fVar33 = fStack_d4;
								uVar4 = uStack_d8;
								uVar3 = (undefined4)uStack_e0;
								pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar28 = (pUVar19.upVector).x;
								fVar30 = (pUVar19.upVector).y;
								fVar29 = (pUVar19.upVector).z;
								fVar31 = UVar34.x - fVar31;
								fVar27 = UVar34.y - fVar27;
								fVar25 = fVar29 * fVar29 + fVar28 * fVar28 + fVar30 * fVar30;
								fVar32 = UVar34.z - fVar32;
								if (UnityEngine_Mathf.Epsilon <= fVar25) {
									fVar26 = fVar32 * fVar29 + fVar31 * fVar28 + fVar27 * fVar30;
									fVar31 = fVar31 - (fVar28 * fVar26) / fVar25;
									fVar27 = fVar27 - (fVar30 * fVar26) / fVar25;
									fVar32 = fVar32 - (fVar29 * fVar26) / fVar25;
								}
								UStack_120.y = fVar27;
								UStack_120.x = fVar31;
								UStack_120.z = fVar32;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar28 = SQRT(fVar32 * fVar32 + fVar31 * fVar31 + fVar27 * fVar27);
								if (fVar28 <= 1e-05) {
									pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar31 = (pUVar19.zeroVector).x;
									fVar27 = (pUVar19.zeroVector).y;
									fVar32 = (pUVar19.zeroVector).z;
								}
								else {
									fVar31 = fVar31 / fVar28;
									fVar27 = fVar27 / fVar28;
									fVar32 = fVar32 / fVar28;
								}
								if ((iVar8 == 100) && (pWVar11._LocalDead_k__BackingField == false)) {
									bVar7 = pWVar11._LocalHealth_k__BackingField - 1U < 0x28;
								}
								else {
									bVar7 = false;
								}
								uStack_e0 = CONCAT44(uStack_e0._4_4_,uVar3);
								pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_e0);
								uStack_c0 = CONCAT44(uStack_c0._4_4_,pWVar11._LocalHealth_k__BackingField);
								pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_c0);
								uStack_194 = uVar4;
								arg2 = func_0x02600b74(int_TypeInfo,&uStack_194);
								pSVar16 = System_String.Format("real player 5 m away in the open ({0:F2} m): alive with {1} HP ({2} damage)",pIVar14,pIVar15,arg2);
								Wardraft_Dev_GrenadeSelfTest.Check(__this_03,bVar7,pSVar16,arg2);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar28 = SQRT(fVar33 * fVar33 + fVar5 * fVar5 + fVar6 * fVar6);
								if ((fVar28 <= 5.0) || (fVar6 * fVar32 + fVar33 * fVar31 + fVar5 * fVar27 <= 0.0)) {
									bVar7 = false;
								}
								else {
									bVar7 = 0.0 < fVar5;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uStack_e0 = CONCAT44(uStack_e0._4_4_,fVar28);
								pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_e0);
								pSVar16 = System_String.Format("real player thrown away + up: {0:F1} m/s",pIVar14);
								Wardraft_Dev_GrenadeSelfTest.Check(__this_03,bVar7,pSVar16,arg2);
								UStack_120.z = 0.0;
								UStack_120.x = 0.0;
								UStack_120.y = 0.0;
								Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar11,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
								if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_FireSystem.Clear();
								pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar14,0.3);
								this.__2__current = pIVar14;
								func_0x026009b8(&this.__2__current,pIVar14);
								iVar8 = 8;
								goto code_r0x02978c40;
							}
						}
					}
					uVar24 = uVar24 + 1;
				} while (uVar24 < 0x3f);
				ppSVar18 = &"push: no open spot 5 m around the local player";
			}
			Wardraft_Dev_GrenadeSelfTest.Check(__this_03,false,*ppSVar18,in_x3);
			goto LAB_02978aac;
		case 8:
			this.__1__state = -1;
			pUVar21 = this._rb_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar21,null);
			if (bVar7) {
				if (this._rb_5__9 == null) goto code_r0x029796dc;
				bVar7 = UnityEngine_Rigidbody.get_isKinematic(this._rb_5__9);
				if (!bVar7) {
					pUVar20 = this._rb_5__9;
					if (pUVar20 == null) goto code_r0x029796dc;
					UnityEngine_Rigidbody.set_velocity(pUVar20,UnityEngine_Vector3.zeroVector);
				}
			}
		LAB_02978aac:
			bVar7 = false;
			goto LAB_02978c48;
		}
		bVar7 = true;
		this.__1__state = iVar8;
		LAB_02978c48:
		if (*(long *)(lVar1 + 0x28) == lStack_a8) {
			return bVar7;
		}
		FUN_05699c00();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Push>d__36_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrenadeSelfTest.<Test>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1005
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrenadeSelfTest <>4__this; // 0x20
	private ArmsTestKit.World <A>5__2; // 0x28
	private ArmsTestKit.World <B>5__3; // 0x30
	private ArmsTestKit.World <C>5__4; // 0x38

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
		bool bVar1;
		UnityEngine_Object_o *x;
		System_Int32_array *everyone;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar2;
		System_Action_ExplosionEvent__o *__this_00;
		Wardraft_Dev_ArmsTestKit_o *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		Wardraft_Dev_GrenadeSelfTest_c *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		int iVar8;
		Wardraft_Dev_GrenadeSelfTest_StaticFields *pWVar9;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar10;
		System_Text_StringBuilder_o *pSVar11;
		Wardraft_Dev_GrenadeSelfTest_o *__this_01;
		Wardraft_Dev_ArmsTestKit_o **ppWVar12;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o size;
		int iStack_44;

		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo,method);
				method = extraout_x1_02;
			}
			pWVar9 = Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields;
			pWVar9._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				pWVar9 = Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields;
			}
			pWVar10 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar9.keepSanity = pWVar10.HitSanityChecks;
			pWVar10.HitSanityChecks = false;
			if (__this_01 != null) {
				__this_01.failures = 0;
				pSVar11 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar11,"=== Grenade / blast / fire self-test ===\n");
				__this_01.report = pSVar11;
				func_0x026009b8(&__this_01.report,pSVar11);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (x == null) break;
					UnityEngine_Behaviour.set_enabled(x,false);
				}
				pWVar3 = func_0x02600c80(Wardraft_Dev_ArmsTestKit_TypeInfo);
				Wardraft_Dev_ArmsTestKit.ctor(pWVar3);
				ppWVar12 = &__this_01.kit;
				*ppWVar12 = pWVar3;
				func_0x026009b8(ppWVar12,pWVar3);
				everyone = func_0x02600adc(int___TypeInfo,3);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(everyone, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
				if (*ppWVar12 != null) {
					origin.z = 6000.0;
					origin.x = 6000.0;
					origin.y = 300.0;
					pWVar2 = Wardraft_Dev_ArmsTestKit.Make(*ppWVar12,"A",1,origin,everyone);
					this._A_5__2 = pWVar2;
					func_0x026009b8();
					if (*ppWVar12 != null) {
						origin_00.z = 6000.0;
						origin_00.x = 6100.0;
						origin_00.y = 300.0;
						pWVar2 = Wardraft_Dev_ArmsTestKit.Make(*ppWVar12,"B",2,origin_00,everyone);
						this._B_5__3 = pWVar2;
						func_0x026009b8();
						if (*ppWVar12 != null) {
							origin_01.z = 6000.0;
							origin_01.x = 6200.0;
							origin_01.y = 300.0;
							pWVar2 = Wardraft_Dev_ArmsTestKit.Make(*ppWVar12,"C",3,origin_01,everyone);
							this._C_5__4 = pWVar2;
							func_0x026009b8(&this._C_5__4,pWVar2);
							if (this._A_5__2 != null) {
								__this_02 = this._A_5__2.combat;
								__this_00 =  func_0x02600c80(System_Action<ExplosionEvent>_TypeInfo);
								System_Action<ExplosionEvent>.ctor(__this_00,__this_01, (longlong)Method_Wardraft_Dev_GrenadeSelfTest_<Test>b__22_0__, 0x0);
								if (__this_02 != null) {
									Wardraft_Combat_CombatNetwork.add_Exploded(__this_02,__this_00);
									if (*ppWVar12 != null) {
										size.z = 60.0;
										size.x = 60.0;
										size.y = 0.5;
										Wardraft_Dev_ArmsTestKit.Block(*ppWVar12,"Floor", (UnityEngine_Vector3_o)ZEXT812(0xbe80000000000000),size,4);
										if (*ppWVar12 != null) {
											Wardraft_Dev_ArmsTestKit.ConnectAll(*ppWVar12);
											if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar4 = Wardraft_Dev_ArmsTestKit.Frames(3);
											this.__2__current = pSVar4;
											func_0x026009b8(&this.__2__current,pSVar4);
											this.__1__state = 1;
											return true;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.kit != null)) {
				Wardraft_Dev_ArmsTestKit.ArmLocals(__this_01.kit);
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.5);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar8 = 2;
		code_r0x02979d8c:
				this.__1__state = iVar8;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar4 = Wardraft_Dev_GrenadeSelfTest.Belt(__this_01,this._A_5__2,this._B_5__3,in_x3);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar8 = 3;
				goto code_r0x02979d8c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar4 = Wardraft_Dev_GrenadeSelfTest.Fuse(__this_01,this._A_5__2,this._B_5__3,in_x3);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar8 = 4;
				goto code_r0x02979d8c;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar4 = Wardraft_Dev_GrenadeSelfTest.Damage(__this_01,this._A_5__2,this._B_5__3,this._C_5__4,in_x4);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar8 = 5;
				goto code_r0x02979d8c;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar4 = Wardraft_Dev_GrenadeSelfTest.Fire(__this_01,this._A_5__2,this._B_5__3,in_x3);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar8 = 6;
				goto code_r0x02979d8c;
			}
			break;
		case 6:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar4 = Wardraft_Dev_GrenadeSelfTest.Push(__this_01,this._A_5__2,this._C_5__4,in_x3);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar8 = 7;
				goto code_r0x02979d8c;
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
			}
			Wardraft_Combat_FireSystem.Clear();
			if (__this_01 != null) {
				Wardraft_Dev_GrenadeSelfTest.LedgerRules(__this_01,method_00);
				Wardraft_Dev_GrenadeSelfTest.RefillPaths(__this_01,method_01);
				Wardraft_Combat_FireSystem.Clear();
				pWVar3 = __this_01.kit;
				if (pWVar3 != null) {
					Wardraft_Dev_ArmsTestKit.Cleanup(pWVar3);
					__this_01.kit = 0x0;
					func_0x026009b8(&__this_01.kit,0);
					pSVar4 = Wardraft_Dev_GrenadeSelfTest.Pools(__this_01,method_02);
					this.__2__current = pSVar4;
					func_0x026009b8(&this.__2__current,pSVar4);
					iVar8 = 8;
					goto code_r0x02979d8c;
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar11 = __this_01.report;
				pSVar6 = "ALL PASSED";
				if (__this_01.failures != 0) {
					iStack_44 = __this_01.failures;
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
					pSVar6 = System_String.Format("{0} FAILED",pIVar5);
				}
				if (pSVar11 != null) {
					System_Text_StringBuilder.AppendLine(pSVar11,pSVar6);
					pSVar11 = __this_01.report;
					if (pSVar11 != null) {
						pSVar6 =  (*(pSVar11.klass.vtable)._3_ToString.methodPtr) (pSVar11,(pSVar11.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_GrenadeSelfTest._LastReport_k__BackingField = pSVar6;
						func_0x026009b8(Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields,pSVar6);
						iVar8 = __this_01.failures;
						if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar7 = Wardraft_Dev_GrenadeSelfTest_TypeInfo;
						Wardraft_Dev_GrenadeSelfTest._Failures_k__BackingField = iVar8;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Dev_GrenadeSelfTest_TypeInfo;
						}
						pSVar6 = pWVar7.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar6);
						bVar1 = Wardraft_Dev_GrenadeSelfTest.keepSanity;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar1;
						if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo);
						}
						Wardraft_Dev_GrenadeSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		}
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrenadeSelfTest_<Test>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GrenadeSelfTest : MonoBehaviour // TypeDefIndex: 1006
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private ArmsTestKit kit; // 0x30
	private float lastExplosionTime; // 0x38
	private int explosionsA; // 0x3C
	private Grenade armed; // 0x40
	private bool clearFires; // 0x48

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	private static ExplosiveSettings S { get; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrenadeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GrenadeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrenadeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrenadeSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrenadeSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrenadeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrenadeSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GrenadeSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GrenadeSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_GrenadeSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GrenadeSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		Wardraft_Dev_ArmsTestKit_o *pWVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		pWVar2 = this.kit;
		if (pWVar2 == null) {
			return;
		}
		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (pWVar2.itemServer != null) {
			Wardraft_Dev_FakeItemServer.Pump(pWVar2.itemServer);
			if (pWVar2.combatServer != null) {
				Wardraft_Dev_FakeCombatServer.Pump(pWVar2.combatServer);
				if (pWVar2.worlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,pWVar2.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
					while( true ) {
						bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
						if (!bVar1) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
							return;
						}
						if (SStack_38._current == null) break;
						Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[4].klass);
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppClass *__this_02;
		Wardraft_Dev_ArmsTestKit_o *pWVar4;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar6;
		void *pvVar7;
		System_Collections_Generic_List_ArmsTestKit_World__o *__this_04;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Quaternion_o UVar15;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_120;
		Il2CppObject *pIStack_f8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		pWVar4 = this.kit;
		if (pWVar4 == null) {
			return;
		}
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		SStack_f0._getEnumeratorRetType = 0;
		SStack_f0._36_4_ = 0;
		SStack_f0._version = 0;
		SStack_f0._index = 0;
		SStack_f0._dictionary = 0x0;
		SStack_f0._current.value = 0x0;
		SStack_f0._current.key = 0x0;
		pIStack_f8 = 0x0;
		if (pWVar4.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, pWVar4.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
			SStack_c0._index = SStack_120._version;
			SStack_c0._version = SStack_120._index;
			SStack_c0._list = SStack_120._dictionary;
			SStack_c0._current = SStack_120._current.key;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__), bVar2) {
				__this_03 = *(Wardraft_Network_Items_ItemNetwork_o **) &(((Il2CppClass_1 *)&(SStack_c0._current).klass).this_arg).bits;
				fVar8 = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_03,fVar8);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
			if (pWVar4.worlds != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, pWVar4.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
				SStack_c0._index = SStack_120._version;
				SStack_c0._version = SStack_120._index;
				SStack_c0._list = SStack_120._dictionary;
				SStack_c0._current = SStack_120._current.key;
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
					pIVar1 = SStack_c0._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
						return;
					}
					pIVar3 = ((Il2CppClass_1 *)&(SStack_c0._current).klass).castClass;
					System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_120,pIVar3,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_GetEnumerator__);
					SStack_f0._version = SStack_120._version;
					SStack_f0._index = SStack_120._index;
					SStack_f0._dictionary = SStack_120._dictionary;
					SStack_f0._current.value = SStack_120._current.value;
					SStack_f0._current.key = SStack_120._current.key;
					SStack_f0._getEnumeratorRetType = SStack_120._getEnumeratorRetType;
					SStack_f0._36_4_ = SStack_120._36_4_;
					while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ArmsTestKit_Rig>_MoveNext__), bVar2) {
						__this_00 =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<>c__DisplayClass15_0_TypeInfo);
						System_Object.ctor(__this_00);
						__this_00[1].monitor = SStack_f0._current.value;
						__this_00[1].klass = SStack_f0._current.key;
						func_0x026009b8(&__this_00[1].monitor,0);
						__this_04 = pWVar4.worlds;
						__this_01 =  func_0x02600c80(System_Predicate<ArmsTestKit_World>_TypeInfo);
						System_Predicate<object>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass15_0_<Late>b__0__, 0x0);
						pIVar3 =  System_Collections_Generic_List<object>.Find(__this_04, __this_01,  Method_System_Collections_Generic_List<ArmsTestKit_World>_Find__);
						if ((pIVar3 != null) && (pIVar1 != pIVar3)) {
							__this_02 = (pIVar3._1).castClass;
							bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_02, *(int *)&__this_00[1].klass,&pIStack_f8,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_TryGetValue__);
							if (bVar2) {
								pvVar7 = __this_00[1].monitor;
								fVar8 = *(float *)((long)&((Il2CppClass_1 *)&pIVar1.klass).namespaze + 4);
								fVar10 = *(float *)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data;
								fVar11 = *(float *)((long)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data + 4);
								fVar12 = *(float *)((long)&(pIVar3._1).namespaze + 4);
								fVar13 = *(float *)&(pIVar3._1).byval_arg.data;
								fVar9 = *(float *)((long)&(pIVar3._1).byval_arg.data + 4);
								pUVar5 = *(UnityEngine_Transform_o **)((long)pvVar7 + 0x18);
								UVar14 = UnityEngine_Transform.get_position(pIStack_f8[1].monitor);
								UVar15 = UnityEngine_Transform.get_rotation(pIStack_f8[1].monitor);
								fVar10 = fVar10 - fVar13;
								fVar11 = fVar11 - fVar9;
								fVar8 = fVar8 - fVar12;
								position.x = fVar8 + UVar14.x;
								position.y = fVar10 + UVar14.y;
								position.z = fVar11 + UVar14.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar15);
								pUVar5 = *(UnityEngine_Transform_o **)((long)pvVar7 + 0x20);
								UVar14 = UnityEngine_Transform.get_position(pIStack_f8[2].klass);
								UVar15 = UnityEngine_Transform.get_rotation(pIStack_f8[2].klass);
								position_00.x = fVar8 + UVar14.x;
								position_00.y = fVar10 + UVar14.y;
								position_00.z = fVar11 + UVar14.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position_00,UVar15);
								x = pIStack_f8[5].monitor;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar2) {
									pUVar6 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar7 + 0x30) + 0x28);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[5].monitor);
									UVar14 = UnityEngine_Transform.get_position(pUVar5);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[5].monitor);
									UVar15 = UnityEngine_Transform.get_rotation(pUVar5);
									position_01.x = fVar8 + UVar14.x;
									position_01.y = fVar10 + UVar14.y;
									position_01.z = fVar11 + UVar14.z;
									UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_01,UVar15);
								}
								pIVar3 = pIStack_f8[6].klass;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
								if (bVar2) {
									pUVar6 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar7 + 0x30) + 0x30);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[6].klass);
									UVar14 = UnityEngine_Transform.get_position(pUVar5);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[6].klass);
									UVar15 = UnityEngine_Transform.get_rotation(pUVar5);
									position_02.x = fVar8 + UVar14.x;
									position_02.y = fVar10 + UVar14.y;
									position_02.z = fVar11 + UVar14.z;
									UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_02,UVar15);
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ArmsTestKit_Rig>_Dispose__);
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Test>d__22))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Test>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static ExplosiveSettings get_S()
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ExplosiveSettings", Method_UnityEngine_Resources_Load<ExplosiveSettings>__);
			Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<ExplosiveSettings>__);
				Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_ExplosiveSettings.cached;
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Belt>d__25))]
	private IEnumerator Belt(ArmsTestKit.World A, ArmsTestKit.World B)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Belt>d__25_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_ArmsTestKit_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		__this_00[2].klass = B;
		func_0x026009b8(__this_00 + 2,B);
		return __this_00;
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Fuse>d__27))]
	private IEnumerator Fuse(ArmsTestKit.World A, ArmsTestKit.World B)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Fuse>d__27_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_ArmsTestKit_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		__this_00[2].klass = B;
		func_0x026009b8(__this_00 + 2,B);
		return __this_00;
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Place>d__28))]
	private IEnumerator Place(ArmsTestKit.World w, Vector3 rel)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Place>d__28_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(float *)&__this_00[1].field_0x10 = rel.x;
		*(float *)&__this_00[1].field_0x14 = rel.y;
		*(float *)&__this_00[2].klass = rel.z;
		return __this_00;
	}

	private static Vector3 OnGround(ArmsTestKit.World B, float distance)
	{
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar1;
		Wardraft_Combat_PlayerCombatState_o *pl;
		int iVar2;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UStack_80;
		float fVar3;

		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		if (B != null) {
			pWVar1 = Wardraft_Dev_ArmsTestKit_World.get_Me(B);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
			}
			UVar8 = Wardraft_Dev_ArmsTestKit.Part(pWVar1,1);
			p.x = UVar8.x;
			fVar5 = distance + 3.0;
			fVar4 = 0.0;
			iVar2 = 0x28;
			while( true ) {
				fVar7 = (B.origin).y;
				pWVar1 = Wardraft_Dev_ArmsTestKit_World.get_Me(B);
				if (pWVar1 == null) break;
				pl = pWVar1.state;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_ExplosionSystem_TypeInfo);
				}
				fVar6 = (fVar5 + fVar4) * 0.5;
				p.y = fVar7 + 0.04;
				p.z = UVar8.z + fVar6;
				fVar3 = Wardraft_Combat_ExplosionSystem.NearestHitbox(pl,p,&UStack_80);
				fVar7 = fVar6;
				if (distance <= fVar3) {
					fVar7 = fVar4;
					fVar5 = fVar6;
				}
				fVar4 = fVar7;
				iVar2 = iVar2 + -1;
				if (iVar2 == 0) {
					fVar4 = (B.origin).y;
					UVar9.x = p.x - (B.origin).x;
					UVar9.y = (fVar4 + 0.04) - fVar4;
					UVar9.z = (UVar8.z + fVar5) - (B.origin).z;
					return UVar9;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Blast>d__31))]
	private IEnumerator Blast(ArmsTestKit.World from, Vector3 rel, int thrower)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Blast>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		__this_00[1].monitor = from;
		func_0x026009b8(&__this_00[1].monitor,from);
		*(float *)&__this_00[1].field_0x10 = rel.x;
		*(float *)&__this_00[1].field_0x14 = rel.y;
		*(float *)&__this_00[2].klass = rel.z;
		*(int *)((long)&__this_00[2].klass + 4) = thrower;
		return __this_00;
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Damage>d__32))]
	private IEnumerator Damage(ArmsTestKit.World A, ArmsTestKit.World B, ArmsTestKit.World C)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Damage>d__32_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_ArmsTestKit_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		__this_00[2].monitor = B;
		func_0x026009b8(&__this_00[2].monitor,B);
		__this_00[2].klass = C;
		func_0x026009b8(__this_00 + 2,C);
		return __this_00;
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Fire>d__33))]
	private IEnumerator Fire(ArmsTestKit.World A, ArmsTestKit.World B)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Fire>d__33_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_ArmsTestKit_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		__this_00[2].klass = B;
		func_0x026009b8(__this_00 + 2,B);
		return __this_00;
	}

	private static int CountPatches(CombatNetwork core)
	{
		undefined8 *puVar1;
		long *plVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar6;
		int iVar7;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo,method);
		}
		pSVar6 = Wardraft_Combat_FireSystem.patches;
		lVar3 = *(long *)pSVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerable_FireSystem_Patch__c **)(piVar5 + -2) == System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo) {
					puVar1 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
					goto LAB_0296eea4;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar1 = (undefined8 *) func_0x025e35b8(pSVar6,System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo, 0);
		LAB_0296eea4:
		plVar2 = (long *)(*(code *)*puVar1)(pSVar6,puVar1[1]);
		iVar7 = 0;
		do {
			lVar3 = *plVar2;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar5 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar1 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
						goto LAB_0296ef20;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar1 = (undefined8 *)func_0x025e35b8(plVar2,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0296ef20:
			uVar4 = (*(code *)*puVar1)(plVar2,puVar1[1]);
			if ((uVar4 & 1) == 0) {
				if (plVar2 == (long *)0x0) {
					return iVar7;
				}
				lVar3 = *plVar2;
				uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
				if (uVar4 == 0) goto LAB_0296efd4;
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				break;
			}
			lVar3 = *plVar2;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_FireSystem_Patch__c **)(piVar5 + -2) == System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo) {
						puVar1 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
						goto LAB_0296ef7c;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar1 = (undefined8 *) func_0x025e35b8(plVar2, System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo,0);
		LAB_0296ef7c:
			lVar3 = (*(code *)*puVar1)(plVar2,puVar1[1]);
			if (*(Wardraft_Combat_CombatNetwork_o **)(lVar3 + 0x10) == core) {
				iVar7 = iVar7 + 1;
			}
		} while( true );
		while( true ) {
			uVar4 = uVar4 - 1;
			piVar5 = piVar5 + 4;
			if (uVar4 == 0) break;
			if (*(System_IDisposable_c **)(piVar5 + -2) == System_IDisposable_TypeInfo) {
				puVar1 = (undefined8 *)(lVar3 + (long)*piVar5 * 0x10 + 0x138);
				goto LAB_0296eff0;
			}
		}
		LAB_0296efd4:
		puVar1 = (undefined8 *)func_0x025e35b8(plVar2,System_IDisposable_TypeInfo,0);
		LAB_0296eff0:
		(*(code *)*puVar1)(plVar2,puVar1[1]);
		return iVar7;
	}

	private static FirePatchFx FirstFx()
	{
		bool bVar1;
		undefined8 *puVar2;
		long *plVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar7;
		UnityEngine_Object_o *x;
		Wardraft_Effects_FirePatchFx_o *pWVar8;

		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_Combat_FireSystem.patches;
		lVar4 = *(long *)pSVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerable_FireSystem_Patch__c **)(piVar6 + -2) == System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)*piVar6 * 0x10 + 0x138);
					goto LAB_0296f1f0;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *) func_0x025e35b8(pSVar7,System_Collections_Generic_IEnumerable<FireSystem_Patch>_TypeInfo, 0);
		LAB_0296f1f0:
		plVar3 = (long *)(*(code *)*puVar2)(pSVar7,puVar2[1]);
		do {
			lVar4 = *plVar3;
			uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar6 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar2 = (undefined8 *)(lVar4 + (long)*piVar6 * 0x10 + 0x138);
						goto LAB_0296f270;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(plVar3,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0296f270:
			uVar5 = (*(code *)*puVar2)(plVar3,puVar2[1]);
			if ((uVar5 & 1) == 0) {
				pWVar8 = 0x0;
				goto joined_r0x0296f320;
			}
			lVar4 = *plVar3;
			uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_FireSystem_Patch__c **)(piVar6 + -2) == System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo) {
						puVar2 = (undefined8 *)(lVar4 + (long)*piVar6 * 0x10 + 0x138);
						goto LAB_0296f2cc;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			puVar2 = (undefined8 *) func_0x025e35b8(plVar3, System_Collections_Generic_IEnumerator<FireSystem_Patch>_TypeInfo,0);
		LAB_0296f2cc:
			lVar4 = (*(code *)*puVar2)(plVar3,puVar2[1]);
			x = *(UnityEngine_Object_o **)(lVar4 + 0x38);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
		} while (!bVar1);
		pWVar8 = *(Wardraft_Effects_FirePatchFx_o **)(lVar4 + 0x38);
		joined_r0x0296f320:
		if (plVar3 != (long *)0x0) {
			lVar4 = *plVar3;
			uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar6 + -2) == System_IDisposable_TypeInfo) {
						puVar2 = (undefined8 *)(lVar4 + (long)*piVar6 * 0x10 + 0x138);
						goto LAB_0296f370;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(plVar3,System_IDisposable_TypeInfo,0);
		LAB_0296f370:
			(*(code *)*puVar2)(plVar3,puVar2[1]);
		}
		return pWVar8;
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Push>d__36))]
	private IEnumerator Push(ArmsTestKit.World A, ArmsTestKit.World C)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Push>d__36_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_ArmsTestKit_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		__this_00[2].klass = C;
		func_0x026009b8(__this_00 + 2,C);
		return __this_00;
	}

	private static GrenadeLedger.Copy LiveBy(int runner, int authority = 0)
	{
		ulong uVar1;
		Wardraft_Combat_GrenadeLedger_Copy_o WVar2;

		uVar1 = (ulong)(uint)runner << 0x20 | 0x101;
		WVar2.authority = authority;
		WVar2.found = (bool)(char)uVar1;
		WVar2.live = (bool)(char)(uVar1 >> 8);
		WVar2._2_2_ = (short)(uVar1 >> 0x10);
		WVar2.runner = (int)(uVar1 >> 0x20);
		return WVar2;
	}

	private void LedgerRules()
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Combat_GrenadeLedger_o *__this_00;
		System_Func_int__bool__o **ppSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_array *pSVar8;
		Il2CppObject *pIVar9;
		System_Func_int__o **ppSVar10;
		MethodInfo *pMVar11;
		Wardraft_Dev_GrenadeSelfTest___c_o *pWVar12;
		System_Func_int__bool__o *__this_01;
		System_Func_int__bool__o *__this_02;
		System_Func_int__o *__this_03;
		Wardraft_Combat_GrenadeLedger_Copy_o copy;
		Wardraft_Combat_GrenadeLedger_Copy_o copy_00;
		Wardraft_Combat_GrenadeLedger_Copy_o copy_01;
		Wardraft_Combat_GrenadeLedger_Copy_o copy_02;
		int aiStack_68 [2];

		if (this.report == null) {
		LAB_029707dc:
			ThrowNullReferenceException();
		}
		System_Text_StringBuilder.AppendLine(this.report,"Grenade ledger (S4d, receivers)");
		__this_00 =  func_0x02600c80(Wardraft_Combat_GrenadeLedger_TypeInfo);
		Wardraft_Combat_GrenadeLedger.ctor(__this_00);
		if (__this_00 == null) goto LAB_029707dc;
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3e9,5,5,1,false,100.0);
		if ((Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Dev_GrenadeSelfTest_<>c.__9__38_0;
		if (__this_02 == null) {
			if ((Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Dev_GrenadeSelfTest_<>c.__9;
			__this_02 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_02,pWVar12, (longlong)Method_Wardraft_Dev_GrenadeSelfTest_<>c_<LedgerRules>b__38_0__, 0x0);
			ppSVar5 = &Wardraft_Dev_GrenadeSelfTest_<>c.__9__38_0;
			*ppSVar5 = __this_02;
			func_0x026009b8(ppSVar5,__this_02);
		}
		if ((Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Dev_GrenadeSelfTest_<>c.__9__38_1;
		if (__this_01 == null) {
			if ((Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Dev_GrenadeSelfTest_<>c.__9;
			__this_01 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_01,pWVar12, (longlong)Method_Wardraft_Dev_GrenadeSelfTest_<>c_<LedgerRules>b__38_1__, 0x0);
			ppSVar5 = &Wardraft_Dev_GrenadeSelfTest_<>c.__9__38_1;
			*ppSVar5 = __this_01;
			func_0x026009b8(ppSVar5,__this_01);
		}
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3e9,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		Wardraft_Dev_GrenadeSelfTest.Check(this,pSVar6 == 0x0,"G1 X's first belt grenade of its life: applied",pMVar11);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3ea,5,5,1,false,101.0);
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3ea,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		pMVar11 = 0x1;
		pSVar7 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3e9,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		bVar1 = System_String.op_Equality(pSVar6,"over_life");
		bVar2 = false;
		if (bVar1) {
			bVar2 = System_String.op_Equality(pSVar7,"over_life");
		}
		pSVar8 = func_0x02600adc(string___TypeInfo,5);
		if (pSVar8 == null) goto LAB_029707dc;
		if ((int)pSVar8.Length == 0) {
		LAB_029707d8:
			ThrowIndexOutOfRangeException();
		}
		pSVar8[0] = "G2 a 2nd grenade in the same life / the same grenade twice: refused (";
		func_0x026009b8(pSVar8.m_Items);
		if ((uint)pSVar8.Length < 2) goto LAB_029707d8;
		pSVar8[1] = pSVar6;
		func_0x026009b8(pSVar8.m_Items + 1,pSVar6);
		if ((uint)pSVar8.Length < 3) goto LAB_029707d8;
		pSVar8[2] = ", ";
		func_0x026009b8(pSVar8.m_Items + 2);
		if ((uint)pSVar8.Length < 4) goto LAB_029707d8;
		pSVar8[3] = pSVar7;
		func_0x026009b8(pSVar8.m_Items + 3,pSVar7);
		if ((uint)pSVar8.Length < 5) goto LAB_029707d8;
		pSVar8[4] = ")";
		func_0x026009b8();
		pSVar6 = System_String.Concat(pSVar8);
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar2,pSVar6,pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,5,102.0);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,5,107.0,5.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3eb,5,5,1,false,108.0);
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3eb,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		bVar1 = false;
		if (pSVar6 == null) {
			iVar3 = Wardraft_Combat_GrenadeLedger.BudgetOf(__this_00,5);
			bVar1 = iVar3 == 1;
		}
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,"G3 died + respawned after the delay: a new grenade is applied",pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,5,120.0);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,5,120.5,5.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3ec,5,5,1,false,121.0);
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3ec,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		bVar1 = System_String.op_Equality(pSVar6,"fast_respawn");
		aiStack_68[1] = 0x40a00000;
		pIVar9 = func_0x02600b74(float_TypeInfo,aiStack_68 + 1);
		pMVar11 = 0x0;
		pSVar6 = System_String.Format("G4 respawn 0.5 s after the death (delay {0} s): no new allowance ({1})",pIVar9,pSVar6);
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,pSVar6,pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,5,140.0);
		__this_00.LastHitchAt = 140.2;
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,5,140.5,5.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3ed,5,5,1,false,141.0);
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3ed,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		Wardraft_Dev_GrenadeSelfTest.Check(this,pSVar6 == 0x0,"G4b the same, but this machine stalled in between: applied (never refused on our lag)",pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,5,160.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3ee,5,5,1,false,161.0);
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3ee,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,5,166.0,5.0);
		bVar1 = System_String.op_Equality(pSVar6,"dead_spawn");
		pMVar11 = 0x0;
		pSVar6 = System_String.Concat("G5 a grenade spawned while its thrower was dead: refused (",pSVar6,")");
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,pSVar6,pMVar11);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3ef,5,5,1,false,170.0);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,5,171.0);
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3ef,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		Wardraft_Dev_GrenadeSelfTest.Check(this,pSVar6 == 0x0,"G5b thrown, then the thrower died during the fuse: applied",pMVar11);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,5,177.0,5.0);
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101), __this_01,false);
		bVar1 = System_String.op_Equality(pSVar6,"unknown_item");
		bVar2 = false;
		if (bVar1) {
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar11 = 0x1;
			pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0xd903,5,1, (Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
			bVar2 = System_String.op_Equality(pSVar6,"unknown_item");
		}
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar2,"G6 id 0 / an id never spawned: refused (unknown_item)",pMVar11);
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0xd904,5,1, (Wardraft_Combat_GrenadeLedger_Copy_o)(ZEXT412(0) << 0x40),__this_01,true);
		Wardraft_Dev_GrenadeSelfTest.Check(this,pSVar6 == 0x0,"G6b an unknown id inside OUR join window (a grenade from before we came): applied",pMVar11);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3f0,6,5,1,false,180.0);
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f0,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3f1,6,6,1,false,181.0);
		bVar2 = System_String.op_Equality(pSVar6,"unknown_item");
		bVar1 = false;
		if (bVar2) {
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f1,6,1, (Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x600000101),__this_01,false);
			bVar1 = pSVar7 == 0x0;
		}
		pMVar11 = 0x0;
		pSVar6 = System_String.Concat("G7 a record forged into Y's id block: not counted for Y (",pSVar6,"), Y's own grenade still applied");
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,pSVar6,pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,6,182.0);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,6,188.0,5.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3f2,6,6,1,false,190.0);
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f2,6,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x600000001),__this_01,false);
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo);
		}
		pMVar11 = 0x1;
		copy.authority = 6;
		copy.found = true;
		copy.live = true;
		copy._2_2_ = 0;
		copy.runner = 6;
		pSVar7 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f2,5,1,copy,__this_02,false);
		bVar1 = System_String.op_Equality(pSVar6,"not_live");
		bVar2 = false;
		if (bVar1) {
			bVar2 = System_String.op_Equality(pSVar7,"not_runner");
		}
		pSVar8 = func_0x02600adc(string___TypeInfo,5);
		if (pSVar8 == null) goto LAB_029707dc;
		if ((int)pSVar8.Length == 0) goto LAB_029707d8;
		pSVar8[0] = "G8 no fuse seen here (";
		func_0x026009b8(pSVar8.m_Items);
		if ((uint)pSVar8.Length < 2) goto LAB_029707d8;
		pSVar8[1] = pSVar6;
		func_0x026009b8(pSVar8.m_Items + 1,pSVar6);
		if ((uint)pSVar8.Length < 3) goto LAB_029707d8;
		pSVar8[2] = ") / sent by somebody who did not throw or hold it (";
		func_0x026009b8(pSVar8.m_Items + 2);
		if ((uint)pSVar8.Length < 4) goto LAB_029707d8;
		pSVar8[3] = pSVar7;
		func_0x026009b8(pSVar8.m_Items + 3,pSVar7);
		if ((uint)pSVar8.Length < 5) goto LAB_029707d8;
		pSVar8[4] = "): refused";
		func_0x026009b8();
		pSVar6 = System_String.Concat(pSVar8);
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar2,pSVar6,pMVar11);
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x1;
		copy_00.authority = 6;
		copy_00.found = true;
		copy_00.live = true;
		copy_00._2_2_ = 0;
		copy_00.runner = 6;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f2,5,1,copy_00,__this_01,false);
		Wardraft_Dev_GrenadeSelfTest.Check(this,pSVar6 == 0x0,"G8b ...the thrower LEFT mid-fuse (someone else runs it): applied",pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,6,192.0);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,6,198.0,5.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3f3,6,6,1,false,199.0);
		pMVar11 = 0x1;
		copy_01.authority = 5;
		copy_01.found = true;
		copy_01.live = true;
		copy_01._2_2_ = 0;
		copy_01.runner = 6;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f3,5,1,copy_01,__this_02,false);
		Wardraft_Dev_GrenadeSelfTest.Check(this,pSVar6 == 0x0,"G8c picked up and held until it blew (the holder = the item's authority here): applied",pMVar11);
		Wardraft_Combat_GrenadeLedger.Died(__this_00,6,201.0);
		Wardraft_Combat_GrenadeLedger.Respawned(__this_00,6,207.0,5.0);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3f4,6,6,1,false,208.0);
		pMVar11 = 0x1;
		copy_02.authority = 5;
		copy_02.found = true;
		copy_02.live = true;
		copy_02._2_2_ = 0;
		copy_02.runner = 5;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f4,5,1,copy_02,__this_01,false);
		bVar1 = false;
		if (pSVar6 == null) {
			if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar11 = 0x1;
			pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f4,5,1, (Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
			bVar1 = System_String.op_Equality(pSVar6,"over_life");
		}
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,"G8d picked up and thrown back (new fuse sender): applied once, counted to its spawner (Y)",pMVar11);
		Wardraft_Combat_GrenadeLedger.Spawned(__this_00,0x3f5,5,5,0,false,220.0);
		if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar11 = 0x1;
		pSVar6 = Wardraft_Combat_GrenadeLedger.Check(__this_00,0x3f5,5,1,(Wardraft_Combat_GrenadeLedger_Copy_o)ZEXT812(0x500000101),__this_01,false);
		bVar1 = System_String.op_Equality(pSVar6,"over_life");
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,"G8e allowance 0 (KNIFE ONLY / no-grenade map): refused",pMVar11);
		iVar3 = Wardraft_Weapons_GrenadeRules.PerLife();
		if ((Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo);
		}
		__this_03 = Wardraft_Dev_GrenadeSelfTest_<>c.__9__38_2;
		if (__this_03 == null) {
			if ((Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_<>c_TypeInfo);
			}
			pWVar12 = Wardraft_Dev_GrenadeSelfTest_<>c.__9;
			__this_03 = func_0x02600c80(System_Func<int>_TypeInfo);
			pMVar11 = 0x0;
			System_Func<int>.ctor(__this_03,pWVar12, (longlong)Method_Wardraft_Dev_GrenadeSelfTest_<>c_<LedgerRules>b__38_2__, 0x0);
			ppSVar10 = &Wardraft_Dev_GrenadeSelfTest_<>c.__9__38_2;
			*ppSVar10 = __this_03;
			func_0x026009b8(ppSVar10,__this_03);
		}
		Wardraft_Weapons_GrenadeRules.ModePerLife = __this_03;
		func_0x026009b8(Wardraft_Weapons_GrenadeRules_TypeInfo.static_fields,__this_03);
		iVar4 = Wardraft_Weapons_GrenadeRules.PerLife();
		if (iVar4 == 0) {
			iVar4 = Wardraft_Weapons_GrenadeRules.LifeAllowance();
			Wardraft_Weapons_GrenadeRules.ModePerLife = 0x0;
			func_0x026009b8(Wardraft_Weapons_GrenadeRules_TypeInfo.static_fields,0);
			if (iVar4 == 0) {
				iVar4 = Wardraft_Weapons_GrenadeRules.PerLife();
				bVar1 = iVar4 == iVar3;
				goto LAB_029706b4;
			}
		}
		else {
			Wardraft_Weapons_GrenadeRules.ModePerLife = 0x0;
			func_0x026009b8(Wardraft_Weapons_GrenadeRules_TypeInfo.static_fields,0);
		}
		bVar1 = false;
		LAB_029706b4:
		aiStack_68[0] = iVar3;
		pIVar9 = func_0x02600b74(int_TypeInfo,aiStack_68);
		pSVar6 = System_String.Format("G8f GrenadeRules.PerLife(): the mode's 0 on both sides, else the settings' {0}",pIVar9);
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,pSVar6,pMVar11);
		Wardraft_Combat_GrenadeLedger.Reset(__this_00);
		iVar3 = Wardraft_Combat_GrenadeLedger.get_FactCount(__this_00);
		if (iVar3 == 0) {
			iVar3 = Wardraft_Combat_GrenadeLedger.BudgetOf(__this_00,5);
			bVar1 = iVar3 == -1;
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,"G8g a fresh room: the ledger is empty",pMVar11);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = "DM_P1_0";
		pSVar7 = Wardraft_Combat_CombatNetwork.GrenadeDetails("0123456789ABCDEF","over_life",3,"DM_P1_0");
		bVar1 = System_String.op_Equality(pSVar7,"OFFENDER pf=0123456789ABCDEF kind=over_life n=3 match=DM_P1_0");
		Wardraft_Dev_GrenadeSelfTest.Check(this,bVar1,"G8h flag grenade_limit, severity 2, details 'OFFENDER pf= kind= n= match='",pSVar6);
		return;
	}

	private void RefillPaths()
	{
		ulong *puVar1;
		byte bVar2;
		System_String_o **ppSVar3;
		uint uVar4;
		char cVar5;
		MethodInfo *pMVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		int iVar12;
		Wardraft_Dev_GrenadeSelfTest_StaticFields *pWVar13;
		System_String_o *pSVar14;
		System_Collections_Generic_List_object__o *__this_00;
		System_String_array *pSVar15;
		System_String_o *pSVar16;
		System_String_o *__this_01;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar17;
		System_Text_StringBuilder_o *pSVar18;
		System_String_o *pSVar19;
		uint uVar20;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		pSVar14 = UnityEngine_Application.get_dataPath();
		if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_IO_Path_TypeInfo);
		}
		pSVar14 = System_IO_Path.Combine(pSVar14,"Scripts");
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		pSVar15 = System_IO_Directory.GetFiles(pSVar14,"*.cs",1);
		if (pSVar15 != null) {
			uVar4 = (uint)pSVar15.Length;
			if (0 < (int)uVar4) {
				uVar20 = 0;
				do {
					if ((((pSVar14 == null) || (pSVar19 = pSVar15[(int)uVar20], pSVar19 == null)) || (pSVar16 = System_String.Substring(pSVar19,pSVar14._stringLength + 1), pSVar16 == null)) || (pSVar16 = System_String.Replace(pSVar16,0x5c,0x2f), pSVar16 == null)) goto LAB_02970dfc;
					bVar7 = System_String.StartsWith(pSVar16,"Dev/");
					if ((!bVar7) && (bVar7 = System_String.Contains(pSVar16,"/Editor/"), !bVar7)) {
						pSVar19 = System_IO_File.ReadAllText(pSVar19);
						if (pSVar19 == null) goto LAB_02970dfc;
						bVar7 = System_String.Contains(pSVar19,"GrenadeBelt");
						if (bVar7) {
							if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = System_Text_RegularExpressions_Regex.IsMatch(pSVar19,"\\.Refill\\s*\\(");
							if (!bVar7) {
								if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = System_Text_RegularExpressions_Regex.IsMatch(pSVar19,"\\+=\\s*Refill\\b");
								if (!bVar7) goto LAB_02970b80;
							}
							pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
							if (__this_00 == null) goto LAB_02970dfc;
							pSVar17 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar17 == null) goto LAB_02970dfc;
							uVar4 = __this_00._size;
							if (uVar4 < (uint)pSVar17.Length) {
								__this_00._size = uVar4 + 1;
								pWVar13 = (Wardraft_Dev_GrenadeSelfTest_StaticFields *)(pSVar17.m_Items + (int)uVar4);
								pWVar13._LastReport_k__BackingField = pSVar16;
								goto code_r0x026009b8;
							}
							System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar16, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
						}
					}
		LAB_02970b80:
					uVar4 = (uint)pSVar15.Length;
					uVar20 = uVar20 + 1;
				} while ((int)uVar20 < (int)uVar4);
			}
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.Sort(__this_00, Method_System_Collections_Generic_List<string>_Sort__);
				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = System_IO_Path.Combine(pSVar14,"Weapons/Explosives/GrenadeBelt.cs");
				pSVar19 = System_IO_File.ReadAllText(pSVar19);
				pSVar16 = System_IO_Path.Combine(pSVar14,"Combat/CombatNetwork.cs");
				pSVar16 = System_IO_File.ReadAllText(pSVar16);
				pSVar14 = System_IO_Path.Combine(pSVar14,"Plane/PlaneFlow.cs");
				pSVar14 = System_IO_File.ReadAllText(pSVar14);
				if (pSVar16 != null) {
					iVar11 = System_String.IndexOf(pSVar16,"public void LocalRespawn(",4);
					__this_01 = "";
					if (-1 < iVar11) {
						iVar12 = pSVar16._stringLength - iVar11;
						if (0x63f < iVar12) {
							iVar12 = 0x640;
						}
						__this_01 = System_String.Substring(pSVar16,iVar11,iVar12);
					}
					if (__this_01 != null) {
						bVar7 = System_String.Contains(__this_01,"LocalLife++");
						if ((bVar7) && (bVar7 = System_String.Contains(__this_01,"Raise(LocalRespawned)"), bVar7)) {
							iVar11 = System_String.IndexOf(__this_01,"LocalLife++");
							iVar12 = System_String.IndexOf(__this_01,"Raise(LocalRespawned)");
							bVar7 = iVar11 < iVar12;
						}
						else {
							bVar7 = false;
						}
						if ((pSVar19 != null) && (bVar8 = System_String.Contains(pSVar19,"LocalRespawned += Refill"), pSVar14 != null)) {
							bVar9 = System_String.Contains(pSVar14,"StripLocal");
							if (bVar9) {
								bVar9 = System_Collections_Generic_List<object>.Contains(__this_00,"Plane/PlaneFlow.cs",  Method_System_Collections_Generic_List<string>_Contains__);
							}
							else {
								bVar9 = false;
							}
							if (__this_00._size == 2) {
								bVar10 = System_Collections_Generic_List<object>.Contains(__this_00,"Weapons/Explosives/GrenadeBelt.cs",  Method_System_Collections_Generic_List<string>_Contains__);
							}
							else {
								bVar10 = false;
							}
							pSVar14 = System_String.Join(", ",  __this_00);
							pSVar14 = System_String.Concat("G10 every GrenadeBelt.Refill path bumps the life (LocalRespawn) or precedes a session switch (PlaneFlow.StripLocal): ",pSVar14);
							if (this != null) {
								bVar2 = bVar7 & bVar8 & bVar9 & bVar10;
								ppSVar3 = &"  PASS  ";
								if (bVar2 == 0) {
									ppSVar3 = &"  FAIL  ";
								}
								pSVar18 = this.report;
								pSVar14 = System_String.Concat(*ppSVar3,pSVar14);
								if (pSVar18 != null) {
									System_Text_StringBuilder.AppendLine(pSVar18,pSVar14);
									if (bVar2 == 0) {
										this.failures = this.failures + 1;
									}
									pSVar18 = this.report;
									if (pSVar18 != null) {
										pSVar14 =  (*(pSVar18.klass.vtable)._3_ToString.methodPtr) (pSVar18,(pSVar18.klass.vtable)._3_ToString.method);
										if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Dev_GrenadeSelfTest_TypeInfo);
										}
										if ((Wardraft_Dev_GrenadeSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Dev_GrenadeSelfTest._LastReport_k__BackingField = pSVar14;
										pWVar13 = Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields;
		code_r0x026009b8:
										if (iRam0000000006032b30 != 0) {
											puVar1 = (ulong *)(((ulong)pWVar13 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
											do {
												cVar5 = '\x01';
												bVar7 = (bool)ExclusiveMonitorPass(puVar1,0x10);
												if (bVar7) {
													*puVar1 = *puVar1 | 1L << ((ulong)pWVar13 >> 0xc & 0x3f);
													cVar5 = ExclusiveMonitorsStatus();
												}
											} while (cVar5 != '\0');
										}
										return;
									}
								}
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		LAB_02970dfc:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GrenadeSelfTest.<Pools>d__40))]
	private IEnumerator Pools()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrenadeSelfTest_<Pools>d__40_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		this.clearFires = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_GrenadeSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_GrenadeSelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_GrenadeSelfTest.keepSanity = true;
		return;
	}

	[CompilerGenerated]
	private void <Test>b__22_0(ExplosionEvent e)
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		this.lastExplosionTime = fVar1;
		this.explosionsA = this.explosionsA + 1;
		return;
	}
}

