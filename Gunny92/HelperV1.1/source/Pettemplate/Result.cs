using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Pettemplate
{
    [GeneratedCode("xsd", "2.0.50727.3038")]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(IsNullable = false, Namespace = "")]
    [DebuggerStepThrough]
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
