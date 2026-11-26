using Helpers;
using SqlDataProvider.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using Tank.Data;

namespace GM.Service.Models
{
    public class PetTemplateModelView
    {
        private XmlDocument xmlDocument_0;
        private Dictionary<int, PetTemplateInfo> dictionary_0;
        private Dictionary<int, PetTemplateInfo> dictionary_1;

        public XmlDocument XmlDocument
        {
            set => this.xmlDocument_0 = value;
            get => this.xmlDocument_0;
        }

        public List<PetTemplateInfo> PetTemplate => this.dictionary_0.Values.ToList<PetTemplateInfo>();

        public List<PetTemplateInfo> NewPetTemplate => this.dictionary_1.Values.ToList<PetTemplateInfo>();

        public void ResetPetTemplate(string url)
        {
            XmlManager.CurrentUrl = url;
            this.dictionary_0.Clear();
            this.dictionary_1.Clear();
        }

        public bool LoadPetTemplate(List<PetTemplateInfo> infos)
        {
            bool flag;
            try
            {
                Dictionary<int, PetTemplateInfo> dictionary_2 = new Dictionary<int, PetTemplateInfo>();
                Dictionary<int, PetTemplateInfo> dictionary = this.method_0(infos, ref dictionary_2);
                if (dictionary.Count > 0)
                {
                    Interlocked.Exchange<Dictionary<int, PetTemplateInfo>>(ref this.dictionary_0, dictionary);
                    Interlocked.Exchange<Dictionary<int, PetTemplateInfo>>(ref this.dictionary_1, dictionary_2);
                    flag = true;
                    goto label_5;
                }
            }
            catch (Exception ex)
            {
                Logger.Error("LoaderMgr  reLoad template error:" + ex.ToString());
            }
            flag = false;
        label_5:
            return flag;
        }

        private Dictionary<int, PetTemplateInfo> method_0(
          List<PetTemplateInfo> SCk1fSU3NX3Sy0ccP7,
          ref Dictionary<int, PetTemplateInfo> dictionary_2)
        {
            Dictionary<int, PetTemplateInfo> dictionary = new Dictionary<int, PetTemplateInfo>();
            using (new ProduceBussiness())
            {
                foreach (PetTemplateInfo petTemplateInfo in SCk1fSU3NX3Sy0ccP7)
                {
                    if (!dictionary.ContainsKey(petTemplateInfo.TemplateID))
                    {
                        if (PetTemplateMgr.FindPetTemplate(petTemplateInfo.TemplateID) == null)
                            dictionary_2.Add(petTemplateInfo.TemplateID, petTemplateInfo);
                        dictionary.Add(petTemplateInfo.TemplateID, petTemplateInfo);
                    }
                }
            }
            return dictionary;
        }

        public PetTemplateInfo[] GetPetTemplates(bool newItem) => !newItem ? this.dictionary_0.Values.ToArray<PetTemplateInfo>() : this.dictionary_1.Values.ToArray<PetTemplateInfo>();

        public PetTemplateInfo FindPetTemplate(int id) => !this.dictionary_0.ContainsKey(id) ? (PetTemplateInfo)null : this.dictionary_0[id];

        public void Setup(string url, string xml, ref string msg)
        {
            if ((XmlManager.CurrentUrl != url ? 1 : (this.PetTemplate.Count == 0 ? 1 : 0)) == 0)
                return;
            this.ResetPetTemplate(url);
            url = xml.IndexOf("ashx") <= 0 ? url + xml + ".xml" : url + xml;
            if (Functions.IsUrlAvailable(url))
            {
                try
                {
                    Stream inStream = (Stream)new MemoryStream(XMLHepler.UncompressByUrl(url));
                    this.xmlDocument_0 = new XmlDocument();
                    this.xmlDocument_0.Load(inStream);
                    this.Load();
                }
                catch
                {
                    msg = StaticFunction.GetTranslation("TemplateAllListModelView.LoadFail", (object)url);
                }
            }
            else
                msg = StaticFunction.GetTranslation("TemplateAllListModelView.NotFound", (object)url);
        }

        public void Load()
        {
            if (this.XmlDocument == null)
                return;
            PetTemplateMgr.Init();
            XmlNodeList xmlNodeList = this.xmlDocument_0.SelectNodes("Result/child::node()");
            List<PetTemplateInfo> infos = new List<PetTemplateInfo>();
            foreach (XmlNode xNode in xmlNodeList)
            {
                PetTemplateInfo petTemplateInfo = this.InitPetTemplate(xNode);
                if (petTemplateInfo != null)
                    infos.Add(petTemplateInfo);
            }
            this.LoadPetTemplate(infos);
        }

        public PetTemplateInfo InitPetTemplate(XmlNode xNode) => XmlLinqConversion.Deserialize<PetTemplateInfo>(XmlLinqConversion.XmlNodeToString(xNode));

        public PetTemplateInfo[] Get(bool getNew) => !getNew ? this.PetTemplate.ToArray() : this.NewPetTemplate.ToArray();

        public bool Import(bool isNew, ref StringBuilder sb)
        {
            PetTemplateInfo[] petTemplates = this.GetPetTemplates(isNew);
            foreach (PetTemplateInfo petTemplateInfo in petTemplates)
            {
                using (ProduceBussiness produceBussiness = new ProduceBussiness())
                {
                    PetTemplateInfo petTemplate = PetTemplateMgr.FindPetTemplate(petTemplateInfo.TemplateID);
                    if (petTemplate == null)
                    {
                        produceBussiness.AddPetTemplate(petTemplateInfo);
                    }
                    else
                    {
                        petTemplateInfo.EvolutionID = petTemplate.EvolutionID;
                        produceBussiness.UpdatePetTemplate(petTemplateInfo);
                    }
                }
            }
            if (petTemplates.Length == 0)
                sb.Append(StaticFunction.GetTranslation("XMLController.Import.Empty"));
            else
                sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success1", (object)petTemplates.Length));
            this.Load();
            return true;
        }

        public bool ImportSelected(string ids, ref StringBuilder sb)
        {
            using (ProduceBussiness produceBussiness = new ProduceBussiness())
            {
                string str = ids;
                char[] chArray = new char[1] { ',' };
                foreach (string s in str.Split(chArray))
                {
                    try
                    {
                        PetTemplateInfo petTemplate1 = this.FindPetTemplate(int.Parse(s));
                        if (petTemplate1 != null)
                        {
                            PetTemplateInfo petTemplate2 = PetTemplateMgr.FindPetTemplate(petTemplate1.TemplateID);
                            if (petTemplate2 == null)
                            {
                                produceBussiness.AddPetTemplate(petTemplate1);
                            }
                            else
                            {
                                petTemplate1.EvolutionID = petTemplate2.EvolutionID;
                                produceBussiness.UpdatePetTemplate(petTemplate1);
                            }
                            sb.Append(StaticFunction.GetTranslation("XMLController.Import.Success2", (object)petTemplate1.Name));
                        }
                        else
                            sb.Append(StaticFunction.GetTranslation("XMLController.Import.Fail", (object)petTemplate1.Name));
                    }
                    catch (Exception ex)
                    {
                        sb.Append(ex.ToString());
                    }
                }
                this.Load();
            }
            return true;
        }

        public bool SaveToXml(string name, ref StringBuilder sb)
        {
            bool flag;
            if (this.XmlDocument != null)
            {
                string compressXml1 = Functions.CreateCompressXml(this.XmlDocument, name, true);
                string compressXml2 = Functions.CreateCompressXml(this.XmlDocument, name + "_out", false);
                sb.Append(StaticFunction.GetTranslation("XMLController.SaveToXml.Success", (object)compressXml1, (object)compressXml2, (object)AppSettings.SaveFilePatch));
                flag = true;
            }
            else
            {
                sb.Append(StaticFunction.GetTranslation("XMLController.SaveToXml.Fail", (object)name));
                flag = false;
            }
            return flag;
        }

        public PetTemplateModelView()
        {
            Class3.y8CGEj4zl5aJ5();
            this.dictionary_0 = new Dictionary<int, PetTemplateInfo>();
            this.dictionary_1 = new Dictionary<int, PetTemplateInfo>();
            // ISSUE: explicit constructor call

        }
    }
}
