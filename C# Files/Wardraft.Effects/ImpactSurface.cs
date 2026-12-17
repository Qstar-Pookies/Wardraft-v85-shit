// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public class ImpactSurface : MonoBehaviour // TypeDefIndex: 726
{
	// Fields
	[SerializeField]
	private SurfaceType type; // 0x20

	// Properties
	public SurfaceType Type { get; }

	// Methods

	public SurfaceType get_Type()
	{
		return this.type;
	}

	public void SetType(SurfaceType value)
	{
		this.type = value;
		return;
	}

	public static SurfaceType Of(Collider collider, SurfaceType fallback = 4)
	{
		bool bVar1;
		UnityEngine_Object_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(collider,null);
		if (!bVar1) {
			if (collider == null) {
		LAB_02891ea0:
				ThrowNullReferenceException();
			}
			x =  UnityEngine_Component.GetComponentInParent<object>(collider,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) goto LAB_02891ea0;
				fallback = *(int *)&x[1].monitor;
			}
		}
		return fallback;
	}

	public virtual SurfaceType TypeAt(Vector3 worldPoint)
	{
		return this.type;
	}

	public static SurfaceType At(Collider collider, Vector3 worldPoint, SurfaceType fallback = 4)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(collider,null);
		if (bVar1) {
			return fallback;
		}
		if (collider != null) {
			x =  UnityEngine_Component.GetComponentInParent<object>(collider,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return fallback;
			}
			if (x != null) {
				iVar2 = (*x.klass[1]._1.image) (worldPoint.x,worldPoint.y,worldPoint.z,x,x.klass[1]._1.gc_desc);
				return iVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.type = 1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

