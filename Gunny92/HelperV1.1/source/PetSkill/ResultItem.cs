using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace PetSkill
{
    [GeneratedCode("xsd", "2.0.50727.3038")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [DebuggerStepThrough]
    [Serializable]
    public class ResultItem
    {
        private string idField;
        private string nameField;
        private string elementIDsField;
        private string descriptionField;
        private string ballTypeField;
        private string newBallIDField;
        private string costMPField;
        private string picField;
        private string actionField;
        private string effectPicField;
        private string delayField;
        private string coldDownField;
        private string gameTypeField;
        private string probabilityField;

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
        public string ElementIDs
        {
            get => this.elementIDsField;
            set => this.elementIDsField = value;
        }

        [XmlAttribute]
        public string Description
        {
            get => this.descriptionField;
            set => this.descriptionField = value;
        }

        [XmlAttribute]
        public string BallType
        {
            get => this.ballTypeField;
            set => this.ballTypeField = value;
        }

        [XmlAttribute]
        public string NewBallID
        {
            get => this.newBallIDField;
            set => this.newBallIDField = value;
        }

        [XmlAttribute]
        public string CostMP
        {
            get => this.costMPField;
            set => this.costMPField = value;
        }

        [XmlAttribute]
        public string Pic
        {
            get => this.picField;
            set => this.picField = value;
        }

        [XmlAttribute]
        public string Action
        {
            get => this.actionField;
            set => this.actionField = value;
        }

        [XmlAttribute]
        public string EffectPic
        {
            get => this.effectPicField;
            set => this.effectPicField = value;
        }

        [XmlAttribute]
        public string Delay
        {
            get => this.delayField;
            set => this.delayField = value;
        }

        [XmlAttribute]
        public string ColdDown
        {
            get => this.coldDownField;
            set => this.coldDownField = value;
        }

        [XmlAttribute]
        public string GameType
        {
            get => this.gameTypeField;
            set => this.gameTypeField = value;
        }

        [XmlAttribute]
        public string Probability
        {
            get => this.probabilityField;
            set => this.probabilityField = value;
        }
    }
}
