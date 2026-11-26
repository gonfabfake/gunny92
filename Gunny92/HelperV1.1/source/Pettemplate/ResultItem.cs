using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Pettemplate
{
    [XmlType(AnonymousType = true)]
    [GeneratedCode("xsd", "2.0.50727.3038")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [Serializable]
    public class ResultItem
    {
        private string templateIDField;
        private string nameField;
        private string kindIDField;
        private string descriptionField;
        private string picField;
        private string rareLevelField;
        private string mpField;
        private string starLevelField;
        private string gameAssetUrlField;
        private string evolutionIDField;

        private string HighAgilityField;
        private string HighAgilityGrowField;
        private string HighAttackField;
        private string HighAttackGrowField;
        private string HighBloodField;
        private string HighBloodGrowField;
        private string HighDamageField;
        private string HighDamageGrowField;
        private string HighDefenceField;
        private string HighDefenceGrowField;
        private string HighGuardField;
        private string HighGuardGrowField;
        private string HighLuckField;
        private string HighLuckGrowField;

        [XmlAttribute]
        public string TemplateID
        {
            get => this.templateIDField;
            set => this.templateIDField = value;
        }

        [XmlAttribute]
        public string Name
        {
            get => this.nameField;
            set => this.nameField = value;
        }

        [XmlAttribute]
        public string KindID
        {
            get => this.kindIDField;
            set => this.kindIDField = value;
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

        [XmlAttribute]
        public string RareLevel
        {
            get => this.rareLevelField;
            set => this.rareLevelField = value;
        }

        [XmlAttribute]
        public string MP
        {
            get => this.mpField;
            set => this.mpField = value;
        }

        [XmlAttribute]
        public string StarLevel
        {
            get => this.starLevelField;
            set => this.starLevelField = value;
        }

        [XmlAttribute]
        public string GameAssetUrl
        {
            get => this.gameAssetUrlField;
            set => this.gameAssetUrlField = value;
        }

        [XmlAttribute]
        public string EvolutionID
        {
            get => this.evolutionIDField;
            set => this.evolutionIDField = value;
        }

        [XmlAttribute]
        public string HighAgility
        {
            get => this.HighAgilityField;
            set => this.HighAgilityField = value;
        }

        [XmlAttribute]
        public string HighAgilityGrow
        {
            get => this.HighAgilityGrowField;
            set => this.HighAgilityGrowField = value;
        }

        [XmlAttribute]
        public string HighAttack
        {
            get => this.HighAttackField;
            set => this.HighAttackField = value;
        }

        [XmlAttribute]
        public string HighAttackGrow
        {
            get => this.HighAttackGrowField;
            set => this.HighAttackGrowField = value;
        }

        [XmlAttribute]
        public string HighBlood
        {
            get => this.HighBloodField;
            set => this.HighBloodField = value;
        }

        [XmlAttribute]
        public string HighBloodGrow
        {
            get => this.HighBloodGrowField;
            set => this.HighBloodGrowField = value;
        }

        [XmlAttribute]
        public string HighDamage
        {
            get => this.HighDamageField;
            set => this.HighDamageField = value;
        }

        [XmlAttribute]
        public string HighDamageGrow
        {
            get => this.HighDamageGrowField;
            set => this.HighDamageGrowField = value;
        }

        [XmlAttribute]
        public string HighDefence
        {
            get => this.HighDefenceField;
            set => this.HighDefenceField = value;
        }

        [XmlAttribute]
        public string HighDefenceGrow
        {
            get => this.HighDefenceGrowField;
            set => this.HighDefenceGrowField = value;
        }

        [XmlAttribute]
        public string HighGuard
        {
            get => this.HighGuardField;
            set => this.HighGuardField = value;
        }

        [XmlAttribute]
        public string HighGuardGrow
        {
            get => this.HighGuardGrowField;
            set => this.HighGuardGrowField = value;
        }

        [XmlAttribute]
        public string HighLuck
        {
            get => this.HighLuckField;
            set => this.HighLuckField = value;
        }

        [XmlAttribute]
        public string HighLuckGrow
        {
            get => this.HighLuckGrowField;
            set => this.HighLuckGrowField = value;
        }

        [XmlAttribute] public string CollectID { get; set; }
        [XmlAttribute] public string WashGetCount { get; set; }
        [XmlAttribute] public string LowBloodGrow { get; set; }
        [XmlAttribute] public string LowAttackGrow { get; set; }
        [XmlAttribute] public string LowDefenceGrow { get; set; }
        [XmlAttribute] public string LowAgilityGrow { get; set; }
        [XmlAttribute] public string LowLuckGrow { get; set; }
        [XmlAttribute] public string NeedStarExp { get; set; }
        [XmlAttribute] public string NextID { get; set; }
        [XmlAttribute] public string PetType { get; set; }
    }
}
