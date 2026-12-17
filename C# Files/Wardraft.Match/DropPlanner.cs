// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class DropPlanner.SpotTest : MulticastDelegate // TypeDefIndex: 492
{
	// Methods

	public void .ctor(object object, IntPtr method)
	{
		char cVar1;
		ulong uVar2;
		undefined8 uVar3;
		longlong lVar4;

		lVar4 = *(longlong *)(method + 8);
		this.method = method;
		this.method_ptr = lVar4;
		this.m_target = object;
		func_0x026009b8();
		cVar1 = *(char *)(method + 0x52);
		this.method_code = (longlong)this;
		uVar2 = func_0x02600af4(method);
		if ((uVar2 & 1) == 0) {
			if (object == null) {
				uVar3 = func_0x02600ca4(0,&UNK_0118131d /* constant table: int[] {1701602628, 1702125927, 544175136, 1763733089} */);
				FUN_02600b5c(uVar3,0);
			}
		}
		else if (cVar1 == '\b') {
			this.invoke_impl = (longlong)&UNK_0228f974 /* constant table: int[] {-113244153, -1442774048, -1442708511, -1442642974} */;
			goto LAB_027b140c;
		}
		this.invoke_impl = this.method_ptr;
		this.method_code = (longlong)this.m_target;
		LAB_027b140c:
		this.extra_arg = (longlong)&UNK_0228f8c8 /* constant table: int[] {-65400854, 1828791273, -1459460098, -1459396616} */;
		return;
	}

	public virtual bool Invoke(float x, float z, float yawIn, out float yaw, out Vector3 p, out Vector3 n, out Vector3 cp, out Vector3 cn)
	{
		undefined1 uVar1;

		uVar1 = (*(code *)this.invoke_impl)(this.method_code);
		return (bool)uVar1;
	}

	public virtual IAsyncResult BeginInvoke(float x, float z, float yawIn, out float yaw, out Vector3 p, out Vector3 n, out Vector3 cp, out Vector3 cn, AsyncCallback callback, object object)
	{
		System_IAsyncResult_o *pSVar1;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		float fStack_6c;
		float fStack_68;
		float fStack_64;

		fStack_6c = yawIn;
		fStack_68 = z;
		fStack_64 = x;
		uStack_80 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_c0 = func_0x02600b74(float_TypeInfo,&fStack_64);
		uStack_b8 = func_0x02600b74(float_TypeInfo,&fStack_68);
		uStack_b0 = func_0x02600b74(float_TypeInfo,&fStack_6c);
		uStack_a8 = func_0x02600b74(float_TypeInfo,yaw);
		uStack_a0 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,p);
		uStack_98 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,n);
		uStack_90 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,cp);
		uStack_88 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,cn);
		pSVar1 = func_0x026009c8(this,&uStack_c0,callback,object);
		return pSVar1;
	}

	public virtual bool EndInvoke(out float yaw, out Vector3 p, out Vector3 n, out Vector3 cp, out Vector3 cn, IAsyncResult result)
	{
		long lVar1;
		undefined1 *puVar2;
		float *pfStack_38;
		UnityEngine_Vector3_o *pUStack_30;
		UnityEngine_Vector3_o *pUStack_28;
		UnityEngine_Vector3_o *pUStack_20;
		UnityEngine_Vector3_o *pUStack_18;

		pfStack_38 = yaw;
		pUStack_30 = p;
		pUStack_28 = n;
		pUStack_20 = cp;
		pUStack_18 = cn;
		lVar1 = func_0x026009cc(result,&pfStack_38);
		if (lVar1 != 0) {
			puVar2 = (undefined1 *)func_0x02600b78();
			return (bool)*puVar2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Match
public static class DropPlanner // TypeDefIndex: 493
{
	// Methods

	public static List<DropRecord> PlanWave(int firstId, int count, int nowMs, PlayableArea area, DropPlanner.SpotTest test, IList<Vector3> playerHeads, Random rng)
	{
		uint uVar1;
		int iVar2;
		UnityEngine_Vector2_o dir;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Match_DeathmatchSettings_o *s;
		System_Collections_Generic_List_DropRecord__o *planned;
		System_Collections_Generic_List_int__o *this;
		ulong uVar6;
		MethodInfo *method_00;
		System_Random_o *method_01;
		Wardraft_Maps_PlayableArea_o *method_02;
		Wardraft_Match_DropRecord_array *pWVar7;
		int iVar8;
		Wardraft_Match_DropRecord_o *__this_00;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		double dVar16;
		System_Collections_Generic_List_T__o *pSVar17;
		double dVar18;
		float fVar19;
		UnityEngine_Vector2_o from;
		int iStack_144;
		float fStack_120;
		float fStack_11c;
		System_Collections_Generic_List_Enumerator_T__o SStack_118;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		undefined8 uStack_e0;
		float fStack_d8;
		undefined8 uStack_d0;
		float fStack_c8;
		undefined8 uStack_c0;
		float fStack_b8;
		System_Random_c *pSStack_b0;
		undefined8 uStack_a8;
		float fVar15;

		method_02 = area;
		pSStack_b0 = 0x0;
		uStack_a8 = (void *)0x0;
		fStack_b8 = 0.0;
		uStack_c0 = 0;
		fStack_c8 = 0.0;
		uStack_d0 = 0;
		fStack_d8 = 0.0;
		uStack_e0 = 0;
		SStack_100._list = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._current = 0x0;
		s = Wardraft_Match_DeathmatchSettings.Get();
		planned =  func_0x02600c80(System_Collections_Generic_List<DropRecord>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(planned,count, Method_System_Collections_Generic_List<DropRecord>__ctor__);
		if (s == null) {
		LAB_027b0b08:
			ThrowNullReferenceException();
		}
		iVar8 = s.gunsPerCrate;
		if (iVar8 < 2) {
			iVar8 = 1;
		}
		method_01 = rng;
		this = Wardraft_Match_DropPlanner.GunDeck(s,iVar8 * count,rng,method_02);
		if (0 < count) {
			iStack_144 = 0;
			iVar8 = 0;
			do {
				if (0 < s.dropSpotTries) {
					__this_00 = 0x0;
					iVar5 = 0;
					bVar4 = true;
					do {
						if (!bVar4) goto LAB_027b0708;
						fVar9 = Wardraft_Maps_PlayableArea.get_MinX(area);
						fVar10 = Wardraft_Maps_PlayableArea.get_MaxX(area);
						if (rng == null) goto LAB_027b0b08;
						dVar16 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
						fVar11 = (float)dVar16;
						fVar19 = fVar11;
						if (1.0 < fVar11) {
							fVar19 = 1.0;
						}
						if (fVar11 < 0.0) {
							fVar19 = 0.0;
						}
						fVar12 = Wardraft_Maps_PlayableArea.get_MinZ(area);
						fVar13 = Wardraft_Maps_PlayableArea.get_MaxZ(area);
						dVar16 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
						fVar14 = (float)dVar16;
						fVar11 = fVar14;
						if (1.0 < fVar14) {
							fVar11 = 1.0;
						}
						if (fVar14 < 0.0) {
							fVar11 = 0.0;
						}
						dVar16 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
						if (planned == null) goto LAB_027b0b08;
						fVar9 = fVar9 + 3.0 + ((fVar10 + -3.0) - (fVar9 + 3.0)) * fVar19;
						fVar10 = fVar12 + 3.0 + ((fVar13 + -3.0) - (fVar12 + 3.0)) * fVar11;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_118,planned,  Method_System_Collections_Generic_List<DropRecord>_GetEnumerator__);
						SStack_100._index = SStack_118._index;
						SStack_100._version = SStack_118._version;
						SStack_100._list = SStack_118._list;
						SStack_100._current = SStack_118._current;
						do {
							bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_MoveNext__);
							if (!bVar4) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_Dispose__);
								bVar4 = Wardraft_Match_DropPlanner.NearPlayer(fVar9,fVar10,playerHeads,s.dropPlayerClearance,method_00);
								if (bVar4) goto LAB_027b06a0;
								if (test == null) goto LAB_027b0b08;
								method_01 = &pSStack_b0;
								uVar6 = (*(code *)test.invoke_impl) (fVar9,fVar10,(float)dVar16 * 360.0,test.method_code, (long)&uStack_a8 + 4,method_01,&uStack_c0,&uStack_d0,&uStack_e0, test.method);
								if ((uVar6 & 1) == 0) goto LAB_027b06a0;
								__this_00 =  func_0x02600c80(Wardraft_Match_DropRecord_TypeInfo);
								Wardraft_Match_DropRecord.ctor(__this_00);
								if (__this_00 == null) goto LAB_027b0b08;
								__this_00.id = iVar8 + firstId;
								(__this_00.land).z = (float)uStack_a8;
								*(System_Random_c **)&__this_00.land = pSStack_b0;
								(__this_00.landNormal).z = fStack_b8;
								(__this_00.landNormal).x = (float)(undefined4)uStack_c0;
								(__this_00.landNormal).y = (float)uStack_c0._4_4_;
								(__this_00.chute).z = fStack_c8;
								(__this_00.chute).x = (float)(undefined4)uStack_d0;
								(__this_00.chute).y = (float)uStack_d0._4_4_;
								(__this_00.chuteNormal).z = fStack_d8;
								(__this_00.chuteNormal).x = (float)(undefined4)uStack_e0;
								(__this_00.chuteNormal).y = (float)uStack_e0._4_4_;
								__this_00.yaw = uStack_a8._4_4_;
								goto LAB_027b06a0;
							}
							fVar19 = *(float *)&SStack_100._current[3].monitor;
							fVar11 = *(float *)&SStack_100._current[4].klass;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar19 = fVar19 - fVar9;
							fVar11 = fVar11 - fVar10;
						} while (s.dropMinSeparation <= SQRT(fVar19 * fVar19 + fVar11 * fVar11));
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_Dispose__);
		LAB_027b06a0:
						iVar5 = iVar5 + 1;
						bVar4 = __this_00 == 0x0;
					} while (iVar5 < s.dropSpotTries);
					if (__this_00 != null) {
		LAB_027b0708:
						if (this == null) goto LAB_027b0b08;
						iVar5 = this._size;
						if (iVar5 < 1) {
							iVar5 = 0;
						}
						else {
							iVar2 = 0;
							if (iVar5 != 0) {
								iVar2 = iStack_144 / iVar5;
							}
							iVar5 = iStack_144 - iVar2 * iVar5;
							iStack_144 = iStack_144 + 1;
							method_01 = Method_System_Collections_Generic_List<int>_get_Item__;
							iVar5 = System_Collections_Generic_List<int>.get_Item(this,iVar5,  Method_System_Collections_Generic_List<int>_get_Item__);
						}
						if (__this_00 == null) goto LAB_027b0b08;
						__this_00.gun = iVar5;
						if ((s.gunsPerCrate < 2) || (iVar5 = this._size, iVar5 < 1)) {
							iVar5 = -1;
						}
						else {
							iVar2 = 0;
							if (iVar5 != 0) {
								iVar2 = iStack_144 / iVar5;
							}
							iVar5 = iStack_144 - iVar2 * iVar5;
							iStack_144 = iStack_144 + 1;
							method_01 = Method_System_Collections_Generic_List<int>_get_Item__;
							iVar5 = System_Collections_Generic_List<int>.get_Item(this,iVar5,  Method_System_Collections_Generic_List<int>_get_Item__);
						}
						__this_00.gun2 = iVar5;
						fVar9 = (__this_00.land).x;
						fVar10 = (__this_00.land).z;
						if (rng == null) goto LAB_027b0b08;
						fVar12 = -1.0;
						iVar5 = 0x18;
						fVar11 = (UnityEngine_Vector2.rightVector).x;
						fVar19 = (UnityEngine_Vector2.rightVector).y;
						do {
							dVar16 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
							func_0x05699b70((float)dVar16 * 3.1415927 + (float)dVar16 * 3.1415927,&fStack_11c, &fStack_120);
							fVar14 = fStack_11c;
							fVar13 = fStack_120;
							dir.y = fStack_11c;
							dir.x = fStack_120;
							from.x = fVar9 - s.planePathHalfLength * fStack_120;
							from.y = fVar10 - s.planePathHalfLength * fStack_11c;
							fVar15 = Wardraft_Match_DropPlanner.MinSeparation(planned,from,dir,s,method_01);
							if (fVar15 <= fVar12) {
								fVar13 = fVar11;
								fVar14 = fVar19;
							}
							fVar19 = fVar14;
							fVar11 = fVar13;
							if (s.planeMinSeparation <= fVar15) break;
							if (fVar15 <= fVar12) {
								fVar15 = fVar12;
							}
							fVar12 = fVar15;
							iVar5 = iVar5 + -1;
						} while (iVar5 != 0);
						fVar12 = s.planePathHalfLength;
						(__this_00.planeFrom).x = fVar9 - fVar11 * fVar12;
						(__this_00.planeFrom).y = fVar10 - fVar19 * fVar12;
						fVar12 = s.planePathHalfLength;
						(__this_00.planeTo).x = fVar9 + fVar11 * fVar12;
						(__this_00.planeTo).y = fVar10 + fVar19 * fVar12;
						if (planned == null) goto LAB_027b0b08;
						fVar9 = area.groundY + s.planeAltitude;
						fVar10 = (__this_00.land).y + 30.0;
						if (fVar9 <= fVar10) {
							fVar9 = fVar10;
						}
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_118,planned,  Method_System_Collections_Generic_List<DropRecord>_GetEnumerator__);
						SStack_100._index = SStack_118._index;
						SStack_100._version = SStack_118._version;
						SStack_100._list = SStack_118._list;
						SStack_100._current = SStack_118._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_MoveNext__), bVar4) {
							fVar10 = *(float *)((long)&SStack_100._current[2].monitor + 4) + s.planeLaneStep;
							if (fVar9 <= fVar10) {
								fVar9 = fVar10;
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_Dispose__);
						__this_00.altitude = fVar9;
						__this_00.planeStartMs = nowMs;
						fVar10 = s.planeSpeed;
						fVar9 = s.planePathHalfLength;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar9 = (fVar9 / fVar10) * 1000.0;
						dVar18 = (double)fVar9;
						dVar16 = (double)func_0x05699b50(dVar18,&SStack_118);
						if (0.0 <= fVar9) {
							if (dVar16 == 0.5) {
								dVar16 = 1.0;
								goto LAB_027b09c0;
							}
							pSVar17 = (long)(dVar18 + 0.5);
						}
						else if (dVar16 == -0.5) {
							dVar16 = -1.0;
		LAB_027b09c0:
							pSVar17 = SStack_118._list;
							if (((long)(double)SStack_118._list & 1U) != 0) {
								pSVar17 = ((double)SStack_118._list + dVar16);
							}
						}
						else {
							pSVar17 = (long)(dVar18 + -0.5);
						}
						iVar5 = -0x80000000;
						if ((double)pSVar17 != INFINITY) {
							iVar5 = (int)(double)pSVar17;
						}
						__this_00.releaseMs = iVar5 + nowMs;
						pMVar3 = Method_System_Collections_Generic_List<DropRecord>_Add__;
						pWVar7 = planned._items;
						planned._version = planned._version + 1;
						if (pWVar7 == null) goto LAB_027b0b08;
						uVar1 = planned._size;
						if (uVar1 < (uint)pWVar7.Length) {
							planned._size = uVar1 + 1;
							pWVar7[(int)uVar1] = __this_00;
							func_0x026009b8(pWVar7.m_Items + (int)uVar1,__this_00);
						}
						else {
							method_01 = *(System_Random_o **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(planned, __this_00,method_01);
						}
					}
				}
				iVar8 = iVar8 + 1;
			} while (iVar8 != count);
		}
		return planned;
	}

	private static List<int> GunDeck(DeathmatchSettings s, int needed, Random rng)
	{
		int index;
		MethodInfo *pMVar1;
		bool bVar2;
		uint uVar3;
		int iVar4;
		int value;
		int value_00;
		System_Collections_Generic_List_int__o *this;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_Int32_array *pSVar5;
		System_String_array *pSVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		int iStack_68;
		int iStack_64;

		if ((s != null) && (pSVar6 = s.dropGuns, pSVar6 != null)) {
			this =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(this,(int)pSVar6.Length, Method_System_Collections_Generic_List<int>__ctor__);
			pSVar6 = s.dropGuns;
			if (pSVar6 != null) {
				uVar7 = 0;
				do {
					uVar3 = (uint)pSVar6.Length;
					if ((long)(int)uVar3 <= (long)uVar7) {
						if (this != null) {
							iVar4 = this._size;
							if (iVar4 + -1 < 1) goto LAB_027b0e0c;
							if (rng != null) {
								do {
									index = iVar4 + -1;
									iVar4 = (*(rng.klass.vtable)._7_Next.methodPtr) (rng,iVar4,(rng.klass.vtable)._7_Next.method);
									value = System_Collections_Generic_List<int>.get_Item(this,index,  Method_System_Collections_Generic_List<int>_get_Item__);
									value_00 = System_Collections_Generic_List<int>.get_Item(this,iVar4,  Method_System_Collections_Generic_List<int>_get_Item__);
									System_Collections_Generic_List<int>.set_Item(this,index,value_00,  Method_System_Collections_Generic_List<int>_set_Item__);
									System_Collections_Generic_List<int>.set_Item(this,iVar4,value,  Method_System_Collections_Generic_List<int>_set_Item__);
									iVar4 = index;
								} while (1 < index);
								iVar4 = this._size;
		LAB_027b0e0c:
								if (iVar4 < needed) {
									iStack_64 = needed;
									arg0 = func_0x02600b74(int_TypeInfo,&iStack_64);
									iStack_68 = this._size;
									arg1 = func_0x02600b74(int_TypeInfo,&iStack_68);
									pSVar8 = System_String.Format("[Match] Supply wave needs {0} different guns but the drop pool has only {1}: some repeat.",arg0,arg1);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.LogWarning(pSVar8);
								}
								return this;
							}
						}
						break;
					}
					if (uVar3 <= uVar7) {
		LAB_027b0eb8:
						ThrowIndexOutOfRangeException();
					}
					pSVar8 = pSVar6[uVar7];
					bVar2 = System_String.IsNullOrEmpty(pSVar8);
					if ((!bVar2) && (bVar2 = System_String.op_Equality(pSVar8,s.pistolKey), !bVar2)) {
						if (this == null) break;
						uVar3 = this._size;
						if (0 < (int)uVar3) {
							iVar4 = 0;
							do {
								pSVar6 = s.dropGuns;
								uVar3 = System_Collections_Generic_List<int>.get_Item(this,iVar4,  Method_System_Collections_Generic_List<int>_get_Item__);
								if (pSVar6 == null) goto LAB_027b0eb4;
								if ((uint)pSVar6.Length <= uVar3) goto LAB_027b0eb8;
								bVar2 = System_String.op_Equality(pSVar6[(int)uVar3],pSVar8);
								if (bVar2) goto LAB_027b0d70;
								uVar3 = this._size;
								iVar4 = iVar4 + 1;
							} while (iVar4 < (int)uVar3);
						}
						pMVar1 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar5 = this._items;
						this._version = this._version + 1;
						if (pSVar5 == null) break;
						if (uVar3 < (uint)pSVar5.Length) {
							this._size = uVar3 + 1;
							pSVar5[(int)uVar3] = (int)uVar7;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(this,(int)uVar7, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70));
						}
					}
		LAB_027b0d70:
					pSVar6 = s.dropGuns;
					uVar7 = uVar7 + 1;
				} while (pSVar6 != null);
			}
		}
		LAB_027b0eb4:
		ThrowNullReferenceException();
	}

	private static float MinSeparation(List<DropRecord> planned, Vector2 from, Vector2 dir, DeathmatchSettings s)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		if ((s != null) && (planned != null)) {
			fVar3 = s.planeSpeed;
			if (s.planeSpeed <= 0.1) {
				fVar3 = 0.1;
			}
			fVar3 = (s.planePathHalfLength + s.planePathHalfLength) / fVar3;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,planned,  Method_System_Collections_Generic_List<DropRecord>_GetEnumerator__);
			SStack_b0._index = SStack_c8._index;
			SStack_b0._version = SStack_c8._version;
			SStack_b0._list = SStack_c8._list;
			SStack_b0._current = SStack_c8._current;
			fVar5 = 3.4028235e+38;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_MoveNext__);
				pIVar1 = SStack_b0._current;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_Dispose__);
					return fVar5;
				}
				if (SStack_b0._current == null) break;
				fVar4 = *(float *)((long)&SStack_b0._current[2].klass + 4);
				fVar6 = *(float *)&SStack_b0._current[2].monitor;
				fVar10 = *(float *)((long)&SStack_b0._current[1].monitor + 4);
				fVar8 = *(float *)&SStack_b0._current[2].klass;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar4 = fVar4 - fVar10;
				fVar6 = fVar6 - fVar8;
				fVar8 = SQRT(fVar4 * fVar4 + fVar6 * fVar6);
				if (fVar8 <= 1e-05) {
					fVar4 = (UnityEngine_Vector2.zeroVector).x;
					fVar6 = (UnityEngine_Vector2.zeroVector).y;
				}
				else {
					fVar4 = fVar4 / fVar8;
					fVar6 = fVar6 / fVar8;
				}
				fVar8 = from.x - *(float *)((long)&pIVar1[1].monitor + 4);
				fVar9 = (dir.x - fVar4) * s.planeSpeed;
				fVar7 = (dir.y - fVar6) * s.planeSpeed;
				fVar6 = fVar9 * fVar9 + fVar7 * fVar7;
				fVar10 = from.y - *(float *)&pIVar1[2].klass;
				fVar4 = 0.0;
				if (((1e-06 < fVar6) && (fVar6 = -(fVar8 * fVar9 + fVar10 * fVar7) / fVar6, fVar4 = 0.0, 0.0 <= fVar6)) && (fVar4 = fVar3, fVar6 <= fVar3)) {
					fVar4 = fVar6;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar8 = fVar8 + fVar9 * fVar4;
				fVar10 = fVar10 + fVar7 * fVar4;
				fVar4 = SQRT(fVar8 * fVar8 + fVar10 * fVar10);
				if (fVar4 <= fVar5) {
					fVar5 = fVar4;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private static bool NearPlayer(float x, float z, IList<Vector3> heads, float r)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_Generic_IList_Vector3__c *pSVar6;
		ulong uVar7;
		int *piVar8;
		int iVar9;
		bool bVar10;
		float fVar11;
		float fVar12;

		fVar12 = r;
		if (heads == null) {
		LAB_027b106c:
			bVar10 = false;
		}
		else {
			iVar9 = 0;
			do {
				pSVar6 = heads.klass;
				uVar1._0_1_ = (pSVar6._2).rank;
				uVar1._1_1_ = (pSVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar1;
				if (uVar7 != 0) {
					piVar8 = &((pSVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
							pVVar5 = pSVar6.vtable + *piVar8;
							goto LAB_027b0f74;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(heads,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_027b0f74:
				iVar4 = (*pVVar5.methodPtr)(heads,pVVar5.method);
				bVar10 = iVar9 < iVar4;
				if (iVar4 <= iVar9) goto LAB_027b106c;
				pSVar6 = heads.klass;
				uVar2._0_1_ = (pSVar6._2).rank;
				uVar2._1_1_ = (pSVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar2;
				if (uVar7 != 0) {
					piVar8 = &((pSVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							pVVar5 = pSVar6.vtable + *piVar8;
							goto LAB_027b0fd8;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(heads,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_027b0fd8:
				fVar11 = (float)(*pVVar5.methodPtr)(heads,iVar9,pVVar5.method);
				pSVar6 = heads.klass;
				uVar3._0_1_ = (pSVar6._2).rank;
				uVar3._1_1_ = (pSVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar3;
				if (uVar7 != 0) {
					piVar8 = &((pSVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							pVVar5 = pSVar6.vtable + *piVar8;
							goto LAB_027b1038;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(heads,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_027b1038:
				(*pVVar5.methodPtr)(heads,iVar9,pVVar5.method);
				iVar9 = iVar9 + 1;
			} while (r * r <= (fVar11 - x) * (fVar11 - x) + (fVar12 - z) * (fVar12 - z));
		}
		return bVar10;
	}
}

