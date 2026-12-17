// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: TMPro.Examples
public class TMP_TextEventCheck : MonoBehaviour // TypeDefIndex: 65
{
	// Fields
	public TMP_TextEventHandler TextEventHandler; // 0x20
	private TMP_Text m_TextComponent; // 0x28

	// Methods

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		TMPro_TMP_Text_o *pTVar4;
		UnityEngine_Events_UnityAction_char__int__o *pUVar5;
		UnityEngine_Events_UnityAction_T0__T1__T2__o *pUVar6;
		Il2CppObject *item;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Events_InvokableCallList_o *pUVar7;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar8;
		TMPro_TMP_TextEventHandler_o *x;
		TMPro_TMP_TextEventHandler_CharacterSelectionEvent_o *__this_01;
		TMPro_TMP_TextEventHandler_SpriteSelectionEvent_o *__this_02;
		TMPro_TMP_TextEventHandler_WordSelectionEvent_o *__this_03;
		TMPro_TMP_TextEventHandler_LineSelectionEvent_o *__this_04;
		TMPro_TMP_TextEventHandler_LinkSelectionEvent_o *pTVar9;

		x = this.TextEventHandler;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		if (this.TextEventHandler != null) {
			pTVar4 =  UnityEngine_Component.GetComponent<object>(this.TextEventHandler, Method_UnityEngine_Component_GetComponent<TMP_Text>__);
			this.m_TextComponent = pTVar4;
			func_0x026009b8(&this.m_TextComponent,pTVar4);
			if (this.TextEventHandler != null) {
				__this_01 = this.TextEventHandler.m_OnCharacterSelection;
				pUVar5 =  func_0x02600c80(UnityEngine_Events_UnityAction<char,_int>_TypeInfo);
				UnityEngine_Events_UnityAction<char,_int>.ctor(pUVar5,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnCharacterSelection__, 0x0);
				if (__this_01 != null) {
					UnityEngine_Events_UnityEvent<char,_int>.AddListener(__this_01, pUVar5,  Method_UnityEngine_Events_UnityEvent<char,_int>_AddListener__);
					if (this.TextEventHandler != null) {
						__this_02 = this.TextEventHandler.m_OnSpriteSelection;
						pUVar5 =  func_0x02600c80(UnityEngine_Events_UnityAction<char,_int>_TypeInfo);
						UnityEngine_Events_UnityAction<char,_int>.ctor(pUVar5,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnSpriteSelection__, 0x0);
						if (__this_02 != null) {
							UnityEngine_Events_UnityEvent<char,_int>.AddListener(__this_02, pUVar5,  Method_UnityEngine_Events_UnityEvent<char,_int>_AddListener__);
							if (this.TextEventHandler != null) {
								__this_03 = this.TextEventHandler.m_OnWordSelection;
								pUVar6 =  func_0x02600c80(UnityEngine_Events_UnityAction<string,_int,_int>_TypeInfo);
								UnityEngine_Events_UnityAction<object,_int,_int>.ctor(pUVar6,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnWordSelection__, 0x0);
								if (__this_03 != null) {
									UnityEngine_Events_UnityEvent<object,_int,_int>.AddListener(__this_03,pUVar6,  Method_UnityEngine_Events_UnityEvent<string,_int,_int>_AddListener__);
									if (this.TextEventHandler != null) {
										__this_04 = this.TextEventHandler.m_OnLineSelection;
										pUVar6 =  func_0x02600c80(UnityEngine_Events_UnityAction<string,_int,_int>_TypeInfo);
										UnityEngine_Events_UnityAction<object,_int,_int>.ctor(pUVar6,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnLineSelection__, 0x0);
										if (__this_04 != null) {
											UnityEngine_Events_UnityEvent<object,_int,_int>.AddListener(__this_04,pUVar6,  Method_UnityEngine_Events_UnityEvent<string,_int,_int>_AddListener__);
											if (this.TextEventHandler != null) {
												pTVar9 = this.TextEventHandler.m_OnLinkSelection;
												pUVar6 =  func_0x02600c80(UnityEngine_Events_UnityAction<string,_string,_int>_TypeInfo);
												UnityEngine_Events_UnityAction<object,_object,_int>.ctor(pUVar6,this, (longlong) Method_TMPro_Examples_TMP_TextEventCheck_OnLinkSelection__, 0x0);
												if (pTVar9 != null) {
													item =  FUN_03bf0a0c(pUVar6,*(undefined8 *) (*(long *)(*(long *)(Method_UnityEngine_Events_UnityEvent<string,_string,_int>_AddListener__ + 0x20) + 0xc0) + 0x10));
													pUVar7 = pTVar9.m_Calls;
													if (pUVar7 != null) {
														pMVar2 = Method_System_Collections_Generic_List<BaseInvokableCall>_Add__;
														__this_00 =  pUVar7.m_RuntimeCalls;
														if (__this_00 != null) {
															pSVar8 = __this_00._items;
															__this_00._version = __this_00._version + 1;
															if (pSVar8 != null) {
																uVar1 = __this_00._size;
																if (uVar1 < (uint)pSVar8.Length) {
																	__this_00._size = uVar1 + 1;
																	pSVar8[(int)uVar1] = item;
																	func_0x026009b8(pSVar8.m_Items + (int)uVar1,item);
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(__this_00,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																}
																pUVar7.m_NeedsUpdate = true;
																return;
															}
														}
														ThrowNullReferenceException();
													}
													ThrowNullReferenceException(0,item,0);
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

	private void OnDisable()
	{
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		UnityEngine_Events_UnityAction_char__int__o *pUVar5;
		UnityEngine_Events_UnityAction_T0__T1__T2__o *pUVar6;
		undefined8 uVar7;
		System_Collections_Generic_List_object__o *pSVar8;
		Il2CppObject *pIVar9;
		ulong uVar10;
		System_Predicate_object__o *__this_00;
		UnityEngine_Events_InvokableCallList_o *pUVar11;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar12;
		TMPro_TMP_TextEventHandler_o *x;
		TMPro_TMP_TextEventHandler_CharacterSelectionEvent_o *__this_01;
		TMPro_TMP_TextEventHandler_SpriteSelectionEvent_o *__this_02;
		TMPro_TMP_TextEventHandler_WordSelectionEvent_o *__this_03;
		TMPro_TMP_TextEventHandler_LineSelectionEvent_o *__this_04;
		TMPro_TMP_TextEventHandler_LinkSelectionEvent_o *pTVar13;
		undefined8 uVar14;
		int iVar15;
		System_Collections_Generic_List_object__o *__this_05;

		x = this.TextEventHandler;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar4) {
			return;
		}
		if (this.TextEventHandler != null) {
			__this_01 = this.TextEventHandler.m_OnCharacterSelection;
			pUVar5 =  func_0x02600c80(UnityEngine_Events_UnityAction<char,_int>_TypeInfo);
			UnityEngine_Events_UnityAction<char,_int>.ctor(pUVar5,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnCharacterSelection__, 0x0);
			if (__this_01 != null) {
				UnityEngine_Events_UnityEvent<char,_int>.RemoveListener(__this_01, pUVar5,  Method_UnityEngine_Events_UnityEvent<char,_int>_RemoveListener__);
				if (this.TextEventHandler != null) {
					__this_02 = this.TextEventHandler.m_OnSpriteSelection;
					pUVar5 =  func_0x02600c80(UnityEngine_Events_UnityAction<char,_int>_TypeInfo);
					UnityEngine_Events_UnityAction<char,_int>.ctor(pUVar5,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnSpriteSelection__, 0x0);
					if (__this_02 != null) {
						UnityEngine_Events_UnityEvent<char,_int>.RemoveListener(__this_02, pUVar5,  Method_UnityEngine_Events_UnityEvent<char,_int>_RemoveListener__);
						if (this.TextEventHandler != null) {
							__this_03 = this.TextEventHandler.m_OnWordSelection;
							pUVar6 =  func_0x02600c80(UnityEngine_Events_UnityAction<string,_int,_int>_TypeInfo);
							UnityEngine_Events_UnityAction<object,_int,_int>.ctor(pUVar6,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnWordSelection__, 0x0);
							if (__this_03 != null) {
								UnityEngine_Events_UnityEvent<object,_int,_int>.RemoveListener(__this_03,pUVar6,  Method_UnityEngine_Events_UnityEvent<string,_int,_int>_RemoveListener__);
								if (this.TextEventHandler != null) {
									__this_04 = this.TextEventHandler.m_OnLineSelection;
									pUVar6 =  func_0x02600c80(UnityEngine_Events_UnityAction<string,_int,_int>_TypeInfo);
									UnityEngine_Events_UnityAction<object,_int,_int>.ctor(pUVar6,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnLineSelection__, 0x0);
									if (__this_04 != null) {
										UnityEngine_Events_UnityEvent<object,_int,_int>.RemoveListener(__this_04,pUVar6,  Method_UnityEngine_Events_UnityEvent<string,_int,_int>_RemoveListener__);
										if (this.TextEventHandler != null) {
											pTVar13 = this.TextEventHandler.m_OnLinkSelection;
											pUVar6 =  func_0x02600c80(UnityEngine_Events_UnityAction<string,_string,_int>_TypeInfo);
											UnityEngine_Events_UnityAction<object,_object,_int>.ctor(pUVar6,this, (longlong)Method_TMPro_Examples_TMP_TextEventCheck_OnLinkSelection__, 0x0);
											if (pTVar13 != null) {
												if (pUVar6 != null) {
													uVar14 = *(undefined8 *)(pUVar6 + 0x20);
													uVar7 = FUN_04b9a670(pUVar6,0, Method_UnityEngine_Events_UnityEvent<string,_string,_int>_RemoveListener__);
													if (pTVar13 != null) {
														pUVar11 = pTVar13.m_Calls;
														pSVar8 =  func_0x02600c80(System_Collections_Generic_List<BaseInvokableCall>_TypeInfo);
														System_Collections_Generic_List<object>.ctor(pSVar8, Method_System_Collections_Generic_List<BaseInvokableCall>__ctor__);
														__this_05 =  pUVar11.m_RuntimeCalls;
														if (__this_05 != null) {
															iVar15 = 0;
															while (iVar15 < __this_05._size) {
																pIVar9 = System_Collections_Generic_List<object>.get_Item(__this_05,iVar15,  Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__);
																if (pIVar9 == null) goto LAB_054717a0;
																uVar10 = (*pIVar9.klass.vtable[5].methodPtr) (pIVar9,uVar14,uVar7, pIVar9.klass.vtable[5].method);
																if ((uVar10 & 1) != 0) {
																	if (( pUVar11.m_RuntimeCalls == null) || (pIVar9 = System_Collections_Generic_List<object>.get_Item(pUVar11.m_RuntimeCalls,iVar15, 

																										Method_System_Collections_Generic_List<BaseInvokableCall>_get_Item__), pMVar3 = Method_System_Collections_Generic_List<BaseInvokableCall>_Add__, pSVar8 == null)) goto LAB_054717a0;
																	pSVar12 = pSVar8._items;
																	pSVar8._version = pSVar8._version + 1;
																	if (pSVar12 == null) goto LAB_054717a0;
																	uVar2 = pSVar8._size;
																	if (uVar2 < (uint)pSVar12.Length) {
																		pSVar8._size = uVar2 + 1;
																		pSVar12[(int)uVar2] = pIVar9;
																		func_0x026009b8();
																	}
																	else {
																		System_Collections_Generic_List<object>.AddWithResize(pSVar8,pIVar9, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																	}
																}
																__this_05 =  pUVar11.m_RuntimeCalls;
																iVar15 = iVar15 + 1;
																if (__this_05 == null) goto LAB_054717a0;
															}
															__this_00 =  func_0x02600c80(System_Predicate<BaseInvokableCall>_TypeInfo);
															if (pSVar8 != null) {
																System_Predicate<object>.ctor(__this_00,pSVar8, (longlong)(pSVar8.klass.vtable)._13_Contains.method, 0x0);
																System_Collections_Generic_List<object>.RemoveAll(__this_05,__this_00,  Method_System_Collections_Generic_List<BaseInvokableCall>_RemoveAll__);
																if ((pUVar11.m_PersistentCalls != null) && (pUVar11.m_RuntimeCalls != null)) {
																	iVar15 = pUVar11.m_PersistentCalls._size;
																	iVar1 = pUVar11.m_RuntimeCalls._size;
																	pSVar8 =  func_0x02600c80(System_Collections_Generic_List<BaseInvokableCall>_TypeInfo);
																	System_Collections_Generic_List<object>.ctor(pSVar8,iVar1 + iVar15,  Method_System_Collections_Generic_List<BaseInvokableCall>__ctor__);
																	if (pSVar8 != null) {
																		System_Collections_Generic_List<object>.AddRange(pSVar8, pUVar11.m_PersistentCalls,  Method_System_Collections_Generic_List<BaseInvokableCall>_AddRange__);
																		System_Collections_Generic_List<object>.AddRange(pSVar8, pUVar11.m_RuntimeCalls,  Method_System_Collections_Generic_List<BaseInvokableCall>_AddRange__);
																		pUVar11.m_ExecutingCalls =  pSVar8;
																		func_0x026009b8(&pUVar11.m_ExecutingCalls,pSVar8);
																		pUVar11.m_NeedsUpdate = false;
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

	private void OnCharacterSelection(char c, int index)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_18;
		ushort auStack_14 [2];

		iStack_18 = index;
		auStack_14[0] = c;
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "Character [";
				func_0x026009b8();
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = System_Char.ToString((ushort)auStack_14);
				if (1 < (uint)values.Length) {
					values[1] = pSVar1;
					func_0x026009b8(values.m_Items + 1,pSVar1);
					if (2 < (uint)values.Length) {
						values[2] = "] at Index: ";
						func_0x026009b8(values.m_Items + 2);
						pSVar1 = System_Int32.ToString((int)&iStack_18);
						if (3 < (uint)values.Length) {
							values[3] = pSVar1;
							func_0x026009b8(values.m_Items + 3,pSVar1);
							if (4 < (uint)values.Length) {
								values[4] = " has been selected.";
								func_0x026009b8();
								pSVar1 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar1);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void OnSpriteSelection(char c, int index)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_18;
		ushort auStack_14 [2];

		iStack_18 = index;
		auStack_14[0] = c;
		values = func_0x02600adc(string___TypeInfo,5);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "Sprite [";
				func_0x026009b8();
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = System_Char.ToString((ushort)auStack_14);
				if (1 < (uint)values.Length) {
					values[1] = pSVar1;
					func_0x026009b8(values.m_Items + 1,pSVar1);
					if (2 < (uint)values.Length) {
						values[2] = "] at Index: ";
						func_0x026009b8(values.m_Items + 2);
						pSVar1 = System_Int32.ToString((int)&iStack_18);
						if (3 < (uint)values.Length) {
							values[3] = pSVar1;
							func_0x026009b8(values.m_Items + 3,pSVar1);
							if (4 < (uint)values.Length) {
								values[4] = " has been selected.";
								func_0x026009b8();
								pSVar1 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar1);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void OnWordSelection(string word, int firstCharacterIndex, int length)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_28;
		int iStack_24;

		iStack_28 = length;
		iStack_24 = firstCharacterIndex;
		values = func_0x02600adc(string___TypeInfo,7);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "Word [";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = word;
					func_0x026009b8(values.m_Items + 1,word);
					if (2 < (uint)values.Length) {
						values[2] = "] with first character index of ";
						func_0x026009b8(values.m_Items + 2);
						pSVar1 = System_Int32.ToString((int)&iStack_24);
						if (3 < (uint)values.Length) {
							values[3] = pSVar1;
							func_0x026009b8(values.m_Items + 3,pSVar1);
							if (4 < (uint)values.Length) {
								values[4] = " and length of ";
								func_0x026009b8(values.m_Items + 4);
								pSVar1 = System_Int32.ToString((int)&iStack_28);
								if (5 < (uint)values.Length) {
									values[5] = pSVar1;
									func_0x026009b8(values.m_Items + 5,pSVar1);
									if (6 < (uint)values.Length) {
										values[6] = " has been selected.";
										func_0x026009b8();
										pSVar1 = System_String.Concat(values);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar1);
										return;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void OnLineSelection(string lineText, int firstCharacterIndex, int length)
	{
		System_String_array *values;
		System_String_o *pSVar1;
		int iStack_28;
		int iStack_24;

		iStack_28 = length;
		iStack_24 = firstCharacterIndex;
		values = func_0x02600adc(string___TypeInfo,7);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = "Line [";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = lineText;
					func_0x026009b8(values.m_Items + 1,lineText);
					if (2 < (uint)values.Length) {
						values[2] = "] with first character index of ";
						func_0x026009b8(values.m_Items + 2);
						pSVar1 = System_Int32.ToString((int)&iStack_24);
						if (3 < (uint)values.Length) {
							values[3] = pSVar1;
							func_0x026009b8(values.m_Items + 3,pSVar1);
							if (4 < (uint)values.Length) {
								values[4] = " and length of ";
								func_0x026009b8(values.m_Items + 4);
								pSVar1 = System_Int32.ToString((int)&iStack_28);
								if (5 < (uint)values.Length) {
									values[5] = pSVar1;
									func_0x026009b8(values.m_Items + 5,pSVar1);
									if (6 < (uint)values.Length) {
										values[6] = " has been selected.";
										func_0x026009b8();
										pSVar1 = System_String.Concat(values);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar1);
										return;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	private void OnLinkSelection(string linkID, string linkText, int linkIndex)
	{
		bool bVar1;
		System_String_array *values;
		System_String_o *pSVar2;
		long lVar3;
		TMPro_TMP_Text_o *x;
		int iStack_34;

		iStack_34 = linkIndex;
		x = this.m_TextComponent;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (((!bVar1) || (((this.m_TextComponent != 0x0 && (lVar3 = *(long *)&(this.m_TextComponent.m_margin).z, lVar3 != 0)) && (*(long *)(lVar3 + 0x48) != 0)))) && (values = func_0x02600adc(string___TypeInfo,7), values != null)) {
			if ((int)values.Length != 0) {
				values[0] = "Link Index: ";
				func_0x026009b8(values.m_Items);
				pSVar2 = System_Int32.ToString((int)&iStack_34);
				if (1 < (uint)values.Length) {
					values[1] = pSVar2;
					func_0x026009b8(values.m_Items + 1,pSVar2);
					if (2 < (uint)values.Length) {
						values[2] = " with ID [";
						func_0x026009b8(values.m_Items + 2);
						if (3 < (uint)values.Length) {
							values[3] = linkID;
							func_0x026009b8(values.m_Items + 3,linkID);
							if (4 < (uint)values.Length) {
								values[4] = "] and Text \"";
								func_0x026009b8(values.m_Items + 4);
								if (5 < (uint)values.Length) {
									values[5] = linkText;
									func_0x026009b8(values.m_Items + 5,linkText);
									if (6 < (uint)values.Length) {
										values[6] = "\" has been selected.";
										func_0x026009b8();
										pSVar2 = System_String.Concat(values);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar2);
										return;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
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

