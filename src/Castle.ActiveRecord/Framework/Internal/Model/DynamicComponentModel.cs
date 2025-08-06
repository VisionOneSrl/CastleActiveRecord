// Copyright 2004-2011 Castle Project - http://www.castleproject.org/
// 
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.


namespace Castle.ActiveRecord.Framework.Internal
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;

    /// <summary>
    /// Model for a dynamic component
    /// </summary>
    [Serializable]
    public class DynamicComponentModel : IVisitable
    {
        private readonly PropertyInfo prop;
        private readonly DynamicComponentAttribute att;

        public DynamicComponentModel(PropertyInfo prop, DynamicComponentAttribute attribute)
        {
            this.prop = prop;
            this.att = attribute;
        }

        /// <summary>
		/// Gets the property.
		/// </summary>
		/// <value>The property.</value>
        public PropertyInfo Property => prop;

        /// <summary>
        /// Gets the dynamic component attribute
        /// </summary>
        /// <value>The dynamic component att.</value>
        public virtual DynamicComponentAttribute DynamicComponentAtt
        {
            get { return att; }
        }

        /// <summary>
        /// Get the dynamic properties list use <see cref="ActiveRecordStarter.ModelCreated"/> to add properties to this component
        /// </summary>
        public IList<DynamicComponentPropertyModel> Properties { get; } = new List<DynamicComponentPropertyModel>();

        public void Accept(IVisitor visitor)
        {
            visitor.VisitDynamicComponent(this);
        }
    }
}
