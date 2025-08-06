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
	using System.Reflection;

	/// <summary>
	/// Model for a simple persistent property
	/// </summary>
	[Serializable]
	public class DynamicComponentPropertyModel
	{
		private readonly string propertyName;
		private readonly Type propertyType;
        private readonly PropertyAttribute att;

        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicComponentPropertyModel"/> class.
        /// </summary>
        protected DynamicComponentPropertyModel() {}

        /// <summary>
        /// Initializes a new instance of the <see cref="DynamicComponentPropertyModel"/> class.
        /// </summary>
        /// <param name="propertyName">The property name.</param>
        /// <param name="att">The att.</param>
        public DynamicComponentPropertyModel(string propertyName, Type propertyType, PropertyAttribute att)
		{
			this.propertyName = propertyName;
			this.propertyType = propertyType;
			this.att = att;
		}

		/// <summary>
		/// Gets the dynamic property name
		/// </summary>
		/// <value>The property name.</value>
		public virtual string PropertyName
		{
			get { return propertyName; }
		}

        /// <summary>
        /// Gets the dynamic property type
        /// </summary>
        /// <value>The property type.</value>
        public virtual Type PropertyType
        {
            get { return propertyType; }
        }

        /// <summary>
        /// Gets the property attribute
        /// </summary>
        /// <value>The property att.</value>
        public virtual PropertyAttribute PropertyAtt
		{
			get { return att; }
		}
	}
}
