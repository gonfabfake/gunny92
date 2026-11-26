using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PetElement
{
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [GeneratedCode("xsd", "2.0.50727.3038")]
    [Serializable]
    public class ResultItem
    {
        private string idField;
        private string nameField;
        private string effectPicField;
        private string descriptionField;
        private string picField;

        [XmlAttribute]
        public string ID
        {
            get => this.idField;
            set => this.idField = value;
        }

        [XmlAttribute]
        public string Name
        {
            get => this.nameField;
            set => this.nameField = value;
        }

        [XmlAttribute]
        public string EffectPic
        {
            get => this.effectPicField;
            set => this.effectPicField = value;
        }

        [XmlAttribute]
        public string Description
        {
            get => this.descriptionField;
            set => this.descriptionField = value;
        }

        [XmlAttribute]
        public string Pic
        {
            get => this.picField;
            set => this.picField = value;
        }
    }
}
