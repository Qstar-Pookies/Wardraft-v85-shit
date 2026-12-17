// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class MatchStats.Line // TypeDefIndex: 1649
{
	// Fields
	public int kills; // 0x10
	public int deaths; // 0x14
	public int suicides; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Combat
public sealed class MatchStats // TypeDefIndex: 1650
{
	// Fields
	private readonly Dictionary<int, MatchStats.Line> lines; // 0x10
	private readonly List<KillInfo> feed; // 0x18
	public const int FeedLength = 8;

	// Properties
	public IReadOnlyList<KillInfo> Feed { get; }

	// Methods

	public IReadOnlyList<KillInfo> get_Feed()
	{
		return this.feed;
	}

	public MatchStats.Line Of(int actor)
	{
		bool bVar1;
		Wardraft_Combat_MatchStats_Line_o *__this_00;
		System_Collections_Generic_Dictionary_int__MatchStats_Line__o *__this_01;
		Wardraft_Combat_MatchStats_Line_o *pWStack_28;

		pWStack_28 = 0x0;
		if (this.lines != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.lines,actor, (Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_MatchStats_Line>_TryGetValue__);
			if (!bVar1) {
				__this_01 = this.lines;
				__this_00 =  func_0x02600c80(Wardraft_Combat_MatchStats_Line_TypeInfo);
				System_Object.ctor(__this_00);
				pWStack_28 = __this_00;
				if (__this_01 == null) goto LAB_02be611c;
				System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_01,actor, __this_00,  Method_System_Collections_Generic_Dictionary<int,_MatchStats_Line>_set_Item__);
			}
			return pWStack_28;
		}
		LAB_02be611c:
		ThrowNullReferenceException();
	}

	public int Score(int actor)
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if (this.lines != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.lines,actor, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_MatchStats_Line>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02be61b0;
				iVar2 = *(int *)&pIStack_28[1].klass - *(int *)&pIStack_28[1].monitor;
			}
			else {
				iVar2 = 0;
			}
			return iVar2;
		}
		LAB_02be61b0:
		ThrowNullReferenceException();
	}

	public void Record(KillInfo k)
	{
		uint uVar1;
		Wardraft_Combat_KillInfo_o *pWVar2;
		MethodInfo *pMVar3;
		Wardraft_Combat_MatchStats_Line_o *pWVar4;
		System_Collections_Generic_List_KillInfo__o *pSVar5;
		int *piVar6;
		Wardraft_Combat_KillInfo_array *pWVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		System_String_o *pSVar10;
		undefined8 uVar11;
		Wardraft_Combat_KillInfo_o WStack_40;

		pWVar4 = Wardraft_Combat_MatchStats.Of(this,k.victim,method);
		if (pWVar4 == null) goto LAB_02be6320;
		pWVar4.deaths = pWVar4.deaths + 1;
		if ((k.self & 1U) == 0) {
			if (k.killer != 0) {
				pWVar4 = Wardraft_Combat_MatchStats.Of(this,k.killer,method);
				if (pWVar4 == null) goto LAB_02be6320;
				piVar6 = &pWVar4.kills;
				goto LAB_02be6254;
			}
		}
		else {
			pWVar4 = Wardraft_Combat_MatchStats.Of(this,k.victim,method);
			if (pWVar4 == null) goto LAB_02be6320;
			piVar6 = &pWVar4.suicides;
		LAB_02be6254:
			*piVar6 = *piVar6 + 1;
		}
		pMVar3 = Method_System_Collections_Generic_List<KillInfo>_Add__;
		uVar9._0_1_ = k.cause;
		uVar9._1_1_ = k.self;
		uVar9._2_1_ = k.headshot;
		uVar9._3_1_ = k.field_0xb;
		uVar9._4_4_ = k.time;
		uVar8._0_4_ = k.victim;
		uVar8._4_4_ = k.killer;
		uVar11._0_1_ = k.thrown;
		uVar11._1_7_ = *(undefined7 *)&k.field_0x19;
		pSVar10 = k.weapon;
		pSVar5 = this.feed;
		if (pSVar5 != null) {
			pWVar7 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pWVar7 != null) {
				uVar1 = pSVar5._size;
				if (uVar1 < (uint)pWVar7.Length) {
					pSVar5._size = uVar1 + 1;
					pWVar2 = pWVar7.m_Items + (int)uVar1;
					pWVar2.cause = (byte)uVar9;
					pWVar2.self = uVar9._1_1_;
					pWVar2.headshot = uVar9._2_1_;
					pWVar2.field_0xb = uVar9._3_1_;
					pWVar2.time = uVar9._4_4_;
					pWVar7[(int)uVar1].victim = (int)uVar8;
					pWVar7[(int)uVar1].killer = uVar8._4_4_;
					pWVar7[(int)uVar1].thrown = uVar11._0_1_;
					*(undefined7 *)&pWVar7[(int)uVar1].field_0x19 = uVar11._1_7_;
					pWVar7[(int)uVar1].weapon = pSVar10;
					func_0x026009b8(&pWVar7[(int)uVar1].weapon,0);
				}
				else {
					WStack_40._0_8_ = uVar8;
					WStack_40._8_8_ = uVar9;
					WStack_40.weapon = pSVar10;
					WStack_40._24_8_ = uVar11;
					System_Collections_Generic_List<KillInfo>.AddWithResize(pSVar5,&WStack_40, *(MethodInfo_3507B04 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pSVar5 = this.feed;
				if (pSVar5 != null) {
					if (8 < pSVar5._size) {
						System_Collections_Generic_List<KillInfo>.RemoveAt(pSVar5,0, Method_System_Collections_Generic_List<KillInfo>_RemoveAt__);
					}
					return;
				}
			}
		}
		LAB_02be6320:
		ThrowNullReferenceException();
	}

	public void Clear()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		Wardraft_Combat_KillInfo_array *__this_00;
		System_IndexOutOfRangeException_o *__this_01;
		System_String_o **ppSVar4;
		System_String_o *message;
		undefined8 uVar5;
		MethodInfo *method_00;
		System_Collections_Generic_List_KillInfo__o *pSVar6;

		if (this.lines != null) {
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.lines,  Method_System_Collections_Generic_Dictionary<int,_MatchStats_Line>_Clear__);
			pSVar6 = this.feed;
			if (pSVar6 != null) {
				iVar1 = pSVar6._size;
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				if (iVar1 < 1) {
					return;
				}
				__this_00 = pSVar6._items;
				if (__this_00 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
					__this_01 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"array");
					FUN_04a9ebd0(__this_01,uVar5,0);
				}
				else {
					if (iVar1 < 0) {
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
						__this_01 = func_0x02600c80();
						ppSVar4 = &"length < 0";
					}
					else {
						iVar2 = func_0x025b41e4(__this_00,0);
						if (iVar2 < 1) {
							iVar3 = System_Array.get_Length(__this_00,method_00);
							if (-iVar2 <= iVar3 - iVar1) {
								iVar3 = func_0x0569a350((__this_00.obj).klass);
								memset((int *)((long)&__this_00[0].victim + (long)iVar3 * (long)-iVar2),0, (long)(iVar3 * iVar1));
								return;
							}
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
							__this_01 = func_0x02600c80();
							ppSVar4 = &"index + length > size";
						}
						else {
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
							__this_01 = func_0x02600c80();
							ppSVar4 = &"index < lower bound";
						}
					}
					message = func_0x02600a20(ppSVar4);
					System_IndexOutOfRangeException.ctor(__this_01,message);
				}
				uVar5 = func_0x02600a20(&Method_System_Array_Clear__);
				FUN_02600b5c(__this_01,uVar5);
			}
		}
		ThrowNullReferenceException();
	}

	public static string Describe(KillInfo k, int localActor, Func<int, string> nameOf)
	{
		Wardraft_Combat_DeathScreenSettings_o *s;
		System_String_o *pSVar1;
		MethodInfo *in_x4;
		Wardraft_Combat_KillInfo_o WStack_70;
		Wardraft_Combat_KillInfo_o WStack_50;

		WStack_50.cause = k.cause;
		WStack_50.self = k.self;
		WStack_50.headshot = k.headshot;
		WStack_50._11_1_ = k.field_0xb;
		WStack_50.time = k.time;
		WStack_50.victim = k.victim;
		WStack_50.killer = k.killer;
		WStack_50.thrown = k.thrown;
		WStack_50._25_7_ = *(undefined7 *)&k.field_0x19;
		WStack_50.weapon = k.weapon;
		s = Wardraft_Combat_DeathScreenSettings.Get();
		if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
		}
		WStack_70.cause = WStack_50.cause;
		WStack_70.self = WStack_50.self;
		WStack_70.headshot = WStack_50.headshot;
		WStack_70._11_1_ = WStack_50._11_1_;
		WStack_70.time = WStack_50.time;
		WStack_70.victim = WStack_50.victim;
		WStack_70.killer = WStack_50.killer;
		WStack_70.thrown = WStack_50.thrown;
		WStack_70._25_7_ = WStack_50._25_7_;
		WStack_70.weapon = WStack_50.weapon;
		pSVar1 = Wardraft_Combat_DeathMessages.Feed(&WStack_70,localActor,nameOf,s,in_x4);
		return pSVar1;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__MatchStats_Line__o *__this_00;
		System_Collections_Generic_List_KillInfo__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_MatchStats_Line>_TypeInfo, method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_MatchStats_Line>__ctor__);
		this.lines = __this_00;
		func_0x026009b8(&this.lines,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<KillInfo>_TypeInfo);
		System_Collections_Generic_List<KillInfo>.ctor(__this_01, Method_System_Collections_Generic_List<KillInfo>__ctor__);
		this.feed = __this_01;
		func_0x026009b8(&this.feed,__this_01);
		return;
	}
}

