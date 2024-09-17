using System;
using System.Reflection;

namespace loader
{
	// Token: 0x02000194 RID: 404
	public class ModuleScopeTokenResolver : GInterface2
	{
		// Token: 0x06001EAE RID: 7854 RVA: 0x00223FE4 File Offset: 0x002221E4
		public ModuleScopeTokenResolver(MethodBase method)
		{
			this.m_enclosingMethod = method;
			this.m_module = method.Module;
			this.m_methodContext = ((method is ConstructorInfo) ? null : method.GetGenericArguments());
			this.m_typeContext = ((method.DeclaringType == null) ? null : method.DeclaringType.GetGenericArguments());
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x00224040 File Offset: 0x00222240
		public MethodBase AsMethod(int token)
		{
			return this.m_module.ResolveMethod(token, this.m_typeContext, this.m_methodContext);
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x0022406C File Offset: 0x0022226C
		public FieldInfo AsField(int token)
		{
			return this.m_module.ResolveField(token, this.m_typeContext, this.m_methodContext);
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00224098 File Offset: 0x00222298
		public Type AsType(int token)
		{
			return this.m_module.ResolveType(token, this.m_typeContext, this.m_methodContext);
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x002240C4 File Offset: 0x002222C4
		public MemberInfo AsMember(int token)
		{
			return this.m_module.ResolveMember(token, this.m_typeContext, this.m_methodContext);
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x002240F0 File Offset: 0x002222F0
		public string AsString(int token)
		{
			return this.m_module.ResolveString(token);
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00224110 File Offset: 0x00222310
		public byte[] AsSignature(int token)
		{
			return this.m_module.ResolveSignature(token);
		}

		// Token: 0x04001603 RID: 5635
		private Module m_module;

		// Token: 0x04001604 RID: 5636
		private MethodBase m_enclosingMethod;

		// Token: 0x04001605 RID: 5637
		private Type[] m_methodContext;

		// Token: 0x04001606 RID: 5638
		private Type[] m_typeContext;
	}
}
