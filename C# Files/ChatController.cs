// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class ChatController : MonoBehaviour // TypeDefIndex: 19
{
	// Fields
	public TMP_InputField ChatInputField; // 0x20
	public TMP_Text ChatDisplayOutput; // 0x28
	public Scrollbar ChatScrollbar; // 0x30

	// Methods

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_Events_UnityAction_T0__o *__this_00;
		Il2CppObject *item;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_Events_InvokableCallList_o *pUVar3;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar4;
		TMPro_TMP_InputField_SubmitEvent_o *pTVar5;

		if (this.ChatInputField != null) {
			pTVar5 = this.ChatInputField.m_OnSubmit;
			__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction<string>_TypeInfo,method);
			UnityEngine_Events_UnityAction<object>.ctor(__this_00,this,(longlong)Method_ChatController_AddToChatOutput__, 0x0);
			if (pTVar5 != null) {
				item =  FUN_03beaca8(__this_00, *(undefined8 *) (*(long *)(*(long *)(Method_UnityEngine_Events_UnityEvent<string>_AddListener__ + 0x20) + 0xc0) + 0x10));
				pUVar3 = pTVar5.m_Calls;
				if (pUVar3 != null) {
					pMVar2 = Method_System_Collections_Generic_List<BaseInvokableCall>_Add__;
					__this_01 = pUVar3.m_RuntimeCalls;
					if (__this_01 != null) {
						pSVar4 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar4 != null) {
							uVar1 = __this_01._size;
							if (uVar1 < (uint)pSVar4.Length) {
								__this_01._size = uVar1 + 1;
								pSVar4[(int)uVar1] = item;
								func_0x026009b8(pSVar4.m_Items + (int)uVar1,item);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_01,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							pUVar3.m_NeedsUpdate = true;
							return;
						}
					}
					ThrowNullReferenceException();
				}
				ThrowNullReferenceException(0,item,0);
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		UnityEngine_Events_UnityAction_T0__o *__this_00;
		undefined8 uVar4;
		System_Collections_Generic_List_object__o *pSVar5;
		Il2CppObject *pIVar6;
		ulong uVar7;
		System_Predicate_object__o *__this_01;
		UnityEngine_Events_InvokableCallList_o *pUVar8;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar9;
		TMPro_TMP_InputField_SubmitEvent_o *pTVar10;
		undefined8 uVar11;
		int iVar12;
		System_Collections_Generic_List_object__o *__this_02;

		if (this.ChatInputField != null) {
			pTVar10 = this.ChatInputField.m_OnSubmit;
			__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction<string>_TypeInfo,method);
			UnityEngine_Events_UnityAction<object>.ctor(__this_00,this,(longlong)Method_ChatController_AddToChatOutput__, 0x0);
			if (pTVar10 != null) {
				if (__this_00 != null) {
					uVar11 = *(undefined8 *)(__this_00 + 0x20);
					uVar4 = FUN_04b9a670(__this_00,0, Method_UnityEngine_Events_UnityEvent<string>_RemoveListener__);
					if (pTVar10 != null) {
						pUVar8 = pTVar10.m_Calls;
						pSVar5 =  func_0x02600c80(System_Collections_Generic_List<BaseInvokableCall>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(pSVar5, Method_System_Collections_Generic_List<BaseInvokableCall>__ctor__);
						__this_02 = pUVar8.m_RuntimeCalls;
						if (__this_02 != null) {
							iVar12 = 0;
							while (iVar12 < __this_02._size) {
								pIVar6 = System_Collections_Generic_List<object>.get_Item(__this_02,iVar12,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
								if (pIVar6 == null) goto LAB_054717a0;
								uVar7 = (*pIVar6.klass.vtable[5].methodPtr) (pIVar6,uVar11,uVar4,pIVar6.klass.vtable[5].method);
								if ((uVar7 & 1) != 0) {
									if ((pUVar8.m_RuntimeCalls == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item( pUVar8.m_RuntimeCalls,iVar12,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__), pMVar3 = Method_System_Collections_Generic_List<BaseInvokableCall>_Add__, pSVar5 == null)) goto LAB_054717a0;
									pSVar9 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pSVar9 == null) goto LAB_054717a0;
									uVar2 = pSVar5._size;
									if (uVar2 < (uint)pSVar9.Length) {
										pSVar5._size = uVar2 + 1;
										pSVar9[(int)uVar2] = pIVar6;
										func_0x026009b8();
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar5,pIVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
									}
								}
								__this_02 = pUVar8.m_RuntimeCalls;
								iVar12 = iVar12 + 1;
								if (__this_02 == null) goto LAB_054717a0;
							}
							__this_01 =  func_0x02600c80(System_Predicate<BaseInvokableCall>_TypeInfo);
							if (pSVar5 != null) {
								System_Predicate<object>.ctor(__this_01,pSVar5, (longlong)(pSVar5.klass.vtable)._13_Contains.method, 0x0);
								System_Collections_Generic_List<object>.RemoveAll(__this_02,__this_01,  Method_System_Collections_Generic_List<BaseInvokableCall>_RemoveAll__);
								if ((pUVar8.m_PersistentCalls != null) && (pUVar8.m_RuntimeCalls != null)) {
									iVar12 = pUVar8.m_PersistentCalls._size;
									iVar1 = pUVar8.m_RuntimeCalls._size;
									pSVar5 =  func_0x02600c80(System_Collections_Generic_List<BaseInvokableCall>_TypeInfo);
									System_Collections_Generic_List<object>.ctor(pSVar5,iVar1 + iVar12,  Method_System_Collections_Generic_List<BaseInvokableCall>__ctor__);
									if (pSVar5 != null) {
										System_Collections_Generic_List<object>.AddRange(pSVar5, pUVar8.m_PersistentCalls,  Method_System_Collections_Generic_List<BaseInvokableCall>_AddRange__);
										System_Collections_Generic_List<object>.AddRange(pSVar5, pUVar8.m_RuntimeCalls,  Method_System_Collections_Generic_List<BaseInvokableCall>_AddRange__);
										pUVar8.m_ExecutingCalls = pSVar5;
										func_0x026009b8(&pUVar8.m_ExecutingCalls,pSVar5);
										pUVar8.m_NeedsUpdate = false;
										return;
									}
								}
							}
						}
		LAB_054717a0:
						ThrowNullReferenceException();
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void AddToChatOutput(string newText)
	{
		bool bVar1;
		System_String_array *values;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *pMVar4;
		TMPro_TMP_Text_c *pTVar5;
		code *pcVar6;
		TMPro_TMP_Text_o *pTVar7;
		int iStack_4c;
		System_DateTime_o SStack_48;

		SStack_48._dateData = 0;
		iStack_4c = 0;
		if (this.ChatInputField != null) {
			TMPro_TMP_InputField.set_text(this.ChatInputField,string.Empty);
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_48 = System_DateTime.get_Now();
			values = func_0x02600adc(string___TypeInfo,8);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[<#FFFF80>";
					func_0x026009b8(values.m_Items);
					iStack_4c = System_DateTime.get_Hour(&SStack_48);
					pSVar2 = System_Int32.ToString((int)&iStack_4c,"d2");
					if (1 < (uint)values.Length) {
						values[1] = pSVar2;
						func_0x026009b8(values.m_Items + 1,pSVar2);
						if (2 < (uint)values.Length) {
							values[2] = ":";
							func_0x026009b8(values.m_Items + 2);
							iStack_4c = System_DateTime.get_Minute(&SStack_48);
							pSVar2 = System_Int32.ToString((int)&iStack_4c,"d2");
							if (3 < (uint)values.Length) {
								values[3] = pSVar2;
								func_0x026009b8(values.m_Items + 3,pSVar2);
								if (4 < (uint)values.Length) {
									values[4] = ":";
									func_0x026009b8(values.m_Items + 4);
									iStack_4c = System_DateTime.get_Second(&SStack_48);
									pSVar2 = System_Int32.ToString((int)&iStack_4c,"d2");
									if (5 < (uint)values.Length) {
										values[5] = pSVar2;
										func_0x026009b8(values.m_Items + 5,pSVar2);
										if (6 < (uint)values.Length) {
											values[6] = "</color>] ";
											func_0x026009b8(values.m_Items + 6);
											if (7 < (uint)values.Length) {
												values[7] = newText;
												func_0x026009b8(values.m_Items + 7,newText);
												pSVar2 = System_String.Concat(values);
												pTVar7 = this.ChatDisplayOutput;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar1 = UnityEngine_Object.op_Inequality(pTVar7,null);
												if (bVar1) {
													pTVar7 = this.ChatDisplayOutput;
													if (pTVar7 == null) goto LAB_026b2320;
													pSVar3 =  (*(pTVar7.klass.vtable)._65_get_text.methodPtr) (pTVar7,(pTVar7.klass.vtable)._65_get_text.method);
													bVar1 = System_String.op_Equality(pSVar3,string.Empty);
													pTVar7 = this.ChatDisplayOutput;
													if (pTVar7 == null) goto LAB_026b2320;
													pTVar5 = pTVar7.klass;
													if (bVar1) {
														pcVar6 = (pTVar5.vtable)._66_set_text.methodPtr;
														pMVar4 = (pTVar5.vtable)._66_set_text.method;
													}
													else {
														pSVar3 =  (*(pTVar5.vtable)._65_get_text.methodPtr) (pTVar7,(pTVar5.vtable)._65_get_text.method);
														pSVar2 = System_String.Concat(pSVar3,"\n",pSVar2);
														pcVar6 = (pTVar7.klass.vtable)._66_set_text.methodPtr;
														pMVar4 = (pTVar7.klass.vtable)._66_set_text.method;
													}
													(*pcVar6)(pTVar7,pSVar2,pMVar4);
												}
												if (this.ChatInputField != null) {
													TMPro_TMP_InputField.ActivateInputField(this.ChatInputField);
													if (this.ChatScrollbar != null) {
														UnityEngine_UI_Scrollbar.set_value(this.ChatScrollbar,0.0);
														return;
													}
												}
												goto LAB_026b2320;
											}
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_026b2320:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

