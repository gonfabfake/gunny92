using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace PetSkill
{
    [XmlType(AnonymousType = true)]
    [XmlRoot(IsNullable = false, Namespace = "")]
    [GeneratedCode("xsd", "2.0.50727.3038")]
    [DebuggerStepThrough]
    [DesignerCategory("code")]
    [Serializable]
    public class Result
    {
        [XmlElement("item")]
        public ResultItem[] item { get; set; }

        [XmlAttribute]
        public string value { get; set; }

        [XmlAttribute]
        public string message { get; set; }
    }
}
