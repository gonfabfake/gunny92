using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PetSKillTemplate
{
    [XmlType(AnonymousType = true)]
    [GeneratedCode("xsd", "2.0.50727.3038")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [Serializable]
    public class ResultItem
    {
        private string petTemplateIDField;
        private string kindIDField;
        private string getTypeField;
        private string skillIDField;
        private string skillBookIDField;
        private string minLevelField;
        private string deleteSkillIDsField;

        [XmlAttribute]
        public string PetTemplateID
        {
            get => this.petTemplateIDField;
            set => this.petTemplateIDField = value;
        }

        [XmlAttribute]
        public string KindID
        {
            get => this.kindIDField;
            set => this.kindIDField = value;
        }

        [XmlAttribute]
        public string GetType
        {
            get => this.getTypeField;
            set => this.getTypeField = value;
        }

        [XmlAttribute]
        public string SkillID
        {
            get => this.skillIDField;
            set => this.skillIDField = value;
        }

        [XmlAttribute]
        public string SkillBookID
        {
            get => this.skillBookIDField;
            set => this.skillBookIDField = value;
        }

        [XmlAttribute]
        public string MinLevel
        {
            get => this.minLevelField;
            set => this.minLevelField = value;
        }

        [XmlAttribute]
        public string DeleteSkillIDs
        {
            get => this.deleteSkillIDsField;
            set => this.deleteSkillIDsField = value;
        }
    }
}
