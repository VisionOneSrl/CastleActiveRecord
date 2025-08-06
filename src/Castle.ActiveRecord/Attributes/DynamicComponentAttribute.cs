using System;

namespace Castle.ActiveRecord
{
    /// <summary>
    /// Gestisce un componente dinamico.
    /// 
    /// <code>
    ///  <dynamic-component name="CustomFields">
    ///     <property name = "_Ext" type="AnsiString" length="10" />
    ///  </dynamic-component>
    /// </code>
    /// </summary>
    [AttributeUsage(AttributeTargets.Property), Serializable]
    public class DynamicComponentAttribute : WithAccessOptionalTableAttribute
    {
    }
}
