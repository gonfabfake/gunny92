using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Linq;
using GM.Service.Models;
using GM.Service.Models.GroupModels;
using Helpers;
using MvcPaging;
using SqlDataProvider.Data;
using Tank.Data;

namespace GM.Service.Controllers
{
    // Token: 0x020000F1 RID: 241
    public class XMLController : BaseController
    {
        // Token: 0x06000999 RID: 2457 RVA: 0x0003AC9C File Offset: 0x00038E9C
        [RolesAuthorize(Roles = "Develop, Admin, Moderator")]
        public ActionResult Index()
        {
            List<TableInfo> model = (from tb in TablesMgr.GetAllTableGames()
                                     where tb.Type == 2 && !string.IsNullOrEmpty(tb.XmlName)
                                     select tb).ToList<TableInfo>();
            return base.View(model);
        }

        private uint ComputeStringHash(string s)
        {
            uint numUint = 2166136261U;
            if (s != null)
            {
                numUint = 2166136261U;
                for (int i = 0; i < s.Length; i++)
                {
                    numUint = ((uint)s[i] ^ numUint) * 16777619U;
                }
            }
            return numUint;
        }

        // Token: 0x0600099A RID: 2458 RVA: 0x0003ACE4 File Offset: 0x00038EE4
        [RolesAuthorize(Roles = "Develop, Admin, Moderator")]
        public ActionResult XmlView(string xml, string url, bool isView)
        {
            XmlViewModel xmlViewModel = new XmlViewModel();
            string text = (xml.IndexOf(".", StringComparison.OrdinalIgnoreCase) != -1) ? xml : (xml + ".xml");
            string content = string.Format("Proccess {0}{1} Fail!", url, text);
            string content2 = "Check your url, it do not exit. If it exit maybe your url wrong format. Url match \"http://quest.ddt.tr/\", must have \"http://\" first line and \"/\" end line";
            XDocument xmlDoc = new XDocument(new object[]
            {
                new XElement("Result", new object[]
                {
                    new XAttribute("value", "false"),
                    new XAttribute("message", "XmlView"),
                    new XElement("Error", content),
                    new XElement("Solve", content2)
                })
            });
            string text2 = url + text;
            if (Functions.IsUrlAvailable(text2.ToLower()))
            {
                XmlDocument xmlDocument = new XmlDocument();
                try
                {
                    byte[] buffer = XMLHepler.UncompressByUrl(text2.ToLower());
                    Stream inStream = new MemoryStream(buffer);
                    try
                    {
                        xmlDocument.Load(inStream);
                    }
                    catch (Exception)
                    {
                        xmlViewModel.XmlDoc = xmlDoc;
                    }
                }
                finally
                {
                    try
                    {
                        xmlViewModel.XmlDoc = xmlDocument.ToXDocument();
                    }
                    catch (Exception)
                    {
                        XmlNodeList xmlNodeList = xmlDocument.SelectNodes("Result/child::node()");
                        xmlViewModel.XmlDoc = new XDocument(new object[]
                        {
                            xmlNodeList
                        });
                    }
                }
                XmlManager.CurrentXmlView = xmlDocument;
            }
            else
            {
                xmlViewModel.XmlDoc = xmlDoc;
            }
            xmlViewModel.XmlName = text;
            xmlViewModel.Result = isView;
            return this.PartialView("_XmlView", xmlViewModel);
        }

        // Token: 0x0600099B RID: 2459 RVA: 0x0003AE80 File Offset: 0x00039080
        [RolesAjaxAuthorize(Roles = "Develop, Admin, Moderator")]
        public ActionResult LoadData(string xml, string url, bool getNew, string key, int? cid, int? page)
        {
            int pageIndex = (page != null) ? (page.Value - 1) : 0;
            int pageSize = 7;
            int category = (cid != null) ? cid.Value : 0;
            base.ViewData["xml"] = xml;
            base.ViewData["url"] = url;
            base.ViewData["key"] = key;
            base.ViewData["cid"] = cid;
            base.ViewData["getNew"] = getNew;
            string text = "";
            uint num = ComputeStringHash(xml);
            if (num <= 1888465283U)
            {
                if (num <= 1056703396U)
                {
                    if (num <= 398732791U)
                    {
                        if (num <= 318839242U)
                        {
                            if (num <= 175334726U)
                            {
                                if (num != 145558061U)
                                {
                                    if (num == 175334726U)
                                    {
                                        if (xml == "dicegameawarditem")
                                        {
                                            XmlManager.DiceGameAwardModel.Setup(url, xml, ref text);
                                            if (string.IsNullOrEmpty(text))
                                            {
                                                IEnumerable<DiceGameAwardInfo> source = XmlManager.DiceGameAwardModel.Get(getNew);
                                                if (!string.IsNullOrWhiteSpace(key))
                                                {
                                                    key = key.ToLower();
                                                    source = from p in source
                                                             where p.Rank.ToString().IndexOf(key) >= 0
                                                             select p;
                                                }
                                                return this.PartialView("_LoadDiceGameAwards", source.ToPagedList(pageIndex, pageSize, null));
                                            }
                                            goto IL_2E62;
                                        }
                                    }
                                }
                                else if (xml == "loadallquestions")
                                {
                                    XmlManager.AllQuestionsModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<AllQuestionsInfo> source2 = XmlManager.AllQuestionsModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source2 = from p in source2
                                                      where p.QuestionContent.ToLower().IndexOf(key) >= 0 || p.QuestionID.ToString().IndexOf(key) >= 0
                                                      select p;
                                        }
                                        return this.PartialView("_LoadAllQuestionss", source2.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                            else if (num != 204137086U)
                            {
                                if (num == 318839242U)
                                {
                                    if (xml == "consortiabossconfigload")
                                    {
                                        XmlManager.ConsortiaBossConfigModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(text))
                                        {
                                            IEnumerable<ConsortiaBossConfigInfo> source3 = XmlManager.ConsortiaBossConfigModel.Get(getNew);
                                            if (!string.IsNullOrWhiteSpace(key))
                                            {
                                                key = key.ToLower();
                                                source3 = from p in source3
                                                          where p.NpcID.ToString().IndexOf(key) >= 0
                                                          select p;
                                            }
                                            return this.PartialView("_LoadConsortiaBossConfigs", source3.ToPagedList(pageIndex, pageSize, null));
                                        }
                                        goto IL_2E62;
                                    }
                                }
                            }
                            else if (xml == "loadmapsitems")
                            {
                                XmlManager.MapModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<MapInfo> source4 = XmlManager.MapModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source4 = from p in source4
                                                  where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                  select p;
                                    }
                                    return this.PartialView("_LoadMaps", source4.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                        else if (num <= 349967403U)
                        {
                            if (num != 337832567U)
                            {
                                if (num == 349967403U)
                                {
                                    if (xml == "mountskillgettemplate")
                                    {
                                        XmlManager.MountSkillGetTemplateModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(text))
                                        {
                                            IEnumerable<MountSkillGetTemplateInfo> source5 = XmlManager.MountSkillGetTemplateModel.Get(getNew);
                                            if (!string.IsNullOrWhiteSpace(key))
                                            {
                                                key = key.ToLower();
                                                source5 = from p in source5
                                                          where p.ID.ToString().IndexOf(key) >= 0
                                                          select p;
                                            }
                                            return this.PartialView("_LoadMountSkillGetTemplates", source5.ToPagedList(pageIndex, pageSize, null));
                                        }
                                        goto IL_2E62;
                                    }
                                }
                            }
                            else if (xml == "lovelevelist")
                            {
                                XmlManager.LoveLevelModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<LoveLevelInfo> source6 = XmlManager.LoveLevelModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source6 = from p in source6
                                                  where p.Level.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                  select p;
                                    }
                                    return this.PartialView("_LoadLoveLevels", source6.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                        else if (num != 365918531U)
                        {
                            if (num != 387416980U)
                            {
                                if (num == 398732791U)
                                {
                                    if (xml == "maxleveltemplate")
                                    {
                                        XmlManager.MaxLevelTemplateModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(text))
                                        {
                                            IEnumerable<MaxLevelTemplateInfo> source7 = XmlManager.MaxLevelTemplateModel.Get(getNew);
                                            if (!string.IsNullOrWhiteSpace(key))
                                            {
                                                key = key.ToLower();
                                                source7 = from p in source7
                                                          where p.Level.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                          select p;
                                            }
                                            return this.PartialView("_LoadMaxLevelTemplates", source7.ToPagedList(pageIndex, pageSize, null));
                                        }
                                        goto IL_2E62;
                                    }
                                }
                            }
                            else if (xml == "npcinfolist")
                            {
                                XmlManager.NpcModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<NpcInfo> source8 = XmlManager.NpcModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source8 = from p in source8
                                                  where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                  select p;
                                    }
                                    return this.PartialView("_LoadNpcs", source8.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                        else if (xml == "treetemplatelist")
                        {
                            XmlManager.TreeTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<TreeTemplateInfo> source9 = XmlManager.TreeTemplateModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source9 = from p in source9
                                              where p.Level.ToString().IndexOf(key) >= 0
                                              select p;
                                }
                                return this.PartialView("_LoadTreeTemplates", source9.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num <= 555934521U)
                    {
                        if (num <= 488636131U)
                        {
                            if (num != 401997836U)
                            {
                                if (num == 488636131U)
                                {
                                    if (xml == "dailyawardlist")
                                    {
                                        XmlManager.DailyAwardModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(text))
                                        {
                                            IEnumerable<DailyAwardInfo> source10 = XmlManager.DailyAwardModel.Get(getNew);
                                            if (!string.IsNullOrWhiteSpace(key))
                                            {
                                                key = key.ToLower();
                                                source10 = from p in source10
                                                           where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                           select p;
                                            }
                                            return this.PartialView("_LoadDailyAwards", source10.ToPagedList(pageIndex, pageSize, null));
                                        }
                                        goto IL_2E62;
                                    }
                                }
                            }
                            else if (xml == "balllist")
                            {
                                XmlManager.BallModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<BallInfo> source11 = XmlManager.BallModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source11 = from p in source11
                                                   where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadBalls", source11.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                        else if (num != 511217905U)
                        {
                            if (num == 555934521U)
                            {
                                if (xml == "mountskilltemplate")
                                {
                                    XmlManager.MountSkillTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<MountSkillTemplateInfo> source12 = XmlManager.MountSkillTemplateModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source12 = from p in source12
                                                       where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadMountSkillTemplates", source12.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "fusioninfoload")
                        {
                            XmlManager.FusionModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<FusionInfo> source13 = XmlManager.FusionModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source13 = from p in source13
                                               where p.FusionID.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadFusions", source13.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num <= 713293103U)
                    {
                        if (num != 674057507U)
                        {
                            if (num == 713293103U)
                            {
                                if (xml == "activitysystemitems")
                                {
                                    XmlManager.ActivitySystemItemsModelView.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<ActivitySystemItemInfo> source14 = XmlManager.ActivitySystemItemsModelView.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source14 = from p in source14
                                                       where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadActivitySystemItems", source14.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "mountskillelementtemplate")
                        {
                            XmlManager.MountSkillElementTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<MountSkillElementTemplateInfo> source15 = XmlManager.MountSkillElementTemplateModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source15 = from p in source15
                                               where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadMountSkillElementTemplates", source15.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num != 844426738U)
                    {
                        if (num != 1029338702U)
                        {
                            if (num == 1056703396U)
                            {
                                if (xml == "ranktemplateall")
                                {
                                    XmlManager.RankTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<RankTemplateInfo> source16 = XmlManager.RankTemplateModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source16 = from p in source16
                                                       where p.Rank.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadRankTemplates", source16.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "suittemplateinfolist")
                        {
                            XmlManager.SuitTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<SuitTemplateInfo> source17 = XmlManager.SuitTemplateModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source17 = from p in source17
                                               where p.SuitName.ToLower().IndexOf(key) >= 0 || p.SuitId.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadSuitTemplates", source17.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (xml == "loadpveitems")
                    {
                        XmlManager.PveModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<PveInfo> source18 = XmlManager.PveModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source18 = from p in source18
                                           where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadPves", source18.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num <= 1555954884U)
                {
                    if (num <= 1294402716U)
                    {
                        if (num <= 1233489498U)
                        {
                            if (num != 1168319244U)
                            {
                                if (num == 1233489498U)
                                {
                                    if (xml == "fightspirittemplatelist")
                                    {
                                        XmlManager.FightSpiritTemplateModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(text))
                                        {
                                            IEnumerable<FightSpiritTemplateInfo> source19 = XmlManager.FightSpiritTemplateModel.Get(getNew);
                                            if (!string.IsNullOrWhiteSpace(key))
                                            {
                                                key = key.ToLower();
                                                source19 = from p in source19
                                                           where p.FightSpiritID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                           select p;
                                            }
                                            return this.PartialView("_LoadFightSpiritTemplates", source19.ToPagedList(pageIndex, pageSize, null));
                                        }
                                        goto IL_2E62;
                                    }
                                }
                            }
                            else if (xml == "fairbattlerewardtemp")
                            {
                                XmlManager.FairBattleRewardModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<FairBattleRewardInfo> source20 = XmlManager.FairBattleRewardModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source20 = from p in source20
                                                   where p.Name.ToLower().IndexOf(key) >= 0 || p.Level.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadFairBattleRewards", source20.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                        else if (num != 1269896550U)
                        {
                            if (num == 1294402716U)
                            {
                                if (xml == "mounttemplate")
                                {
                                    XmlManager.MountTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<MountTemplateInfo> source21 = XmlManager.MountTemplateModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source21 = from p in source21
                                                       where p.Grade.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadMountTemplates", source21.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "setsbuildtemp")
                        {
                            XmlManager.SetsBuildTempModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<SetsBuildTempInfo> source22 = XmlManager.SetsBuildTempModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source22 = from p in source22
                                               where p.UseItemTemplate.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.Level.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadSetsBuildTemps", source22.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num <= 1353927264U)
                    {
                        if (num != 1353051132U)
                        {
                            if (num == 1353927264U)
                            {
                                if (xml == "cardgrooveupdatelist")
                                {
                                    XmlManager.CardGrooveUpdateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<CardGrooveUpdateInfo> source23 = XmlManager.CardGrooveUpdateModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source23 = from p in source23
                                                       where p.ID.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadCardGrooveUpdates", source23.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "loadpetmoeproperty")
                        {
                            XmlManager.PetMoePropertyModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<PetMoePropertyInfo> source24 = XmlManager.PetMoePropertyModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source24 = from p in source24
                                               where p.Level.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadPetMoePropertys", source24.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num != 1386191479U)
                    {
                        if (num != 1541034925U)
                        {
                            if (num == 1555954884U)
                            {
                                if (xml == "totemhonortemplate")
                                {
                                    XmlManager.TotemHonorTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<TotemHonorTemplateInfo> source25 = XmlManager.TotemHonorTemplateModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source25 = from p in source25
                                                       where p.ID.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadTotemHonorTemplates", source25.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "newtitleinfo")
                        {
                            XmlManager.NewTitleModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<NewTitleInfo> source26 = XmlManager.NewTitleModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source26 = from p in source26
                                               where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadNewTitles", source26.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (xml == "guardcoretemplate")
                    {
                        XmlManager.GuardCoreTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<GuardCoreTemplateInfo> source27 = XmlManager.GuardCoreTemplateModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source27 = from p in source27
                                           where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadGuardCoreTemplates", source27.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num <= 1723900089U)
                {
                    if (num <= 1710547300U)
                    {
                        if (num != 1589344890U)
                        {
                            if (num == 1710547300U)
                            {
                                if (xml == "everydayactivepointtemplateinfolist")
                                {
                                    XmlManager.EveryDayActivePointTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<EveryDayActivePointTemplateInfo> source28 = XmlManager.EveryDayActivePointTemplateModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source28 = from p in source28
                                                       where p.Description.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadEveryDayActivePointTemplates", source28.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "loginawarditemtemplate")
                        {
                            XmlManager.LoginAwardItemTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<LoginAwardItemTemplateInfo> source29 = XmlManager.LoginAwardItemTemplateModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source29 = from p in source29
                                               where p.ID.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadLoginAwardItemTemplates", source29.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num != 1717354306U)
                    {
                        if (num == 1723900089U)
                        {
                            if (xml == "everydayactiverewardtemplateinfolist")
                            {
                                XmlManager.EveryDayActiveRewardTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<EveryDayActiveRewardTemplateInfo> source30 = XmlManager.EveryDayActiveRewardTemplateModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source30 = from p in source30
                                                   where p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadEveryDayActiveRewardTemplates", source30.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "mapserverlist")
                    {
                        XmlManager.MapServerModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<MapServerInfo> source31 = XmlManager.MapServerModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source31 = from p in source31
                                           where p.ServerID.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadMapServers", source31.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num <= 1806057949U)
                {
                    if (num != 1780786828U)
                    {
                        if (num == 1806057949U)
                        {
                            if (xml == "goodscollect")
                            {
                                XmlManager.GoodsCollectModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<GoodsCollectInfo> source32 = XmlManager.GoodsCollectModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source32 = from p in source32
                                                   where p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadGoodsCollects", source32.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "pettemplateinfo")
                    {
                        XmlManager.PetTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<PetTemplateInfo> source33 = XmlManager.PetTemplateModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source33 = from p in source33
                                           where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadPetTemplates", source33.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num != 1820069102U)
                {
                    if (num != 1887273807U)
                    {
                        if (num == 1888465283U)
                        {
                            if (xml == "loaduserbox")
                            {
                                XmlManager.LoadUserBoxModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<LoadUserBoxInfo> source34 = XmlManager.LoadUserBoxModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source34 = from p in source34
                                                   where p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadLoadUserBoxs", source34.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "updateName")
                    {
                        if (string.IsNullOrEmpty(text) && !string.IsNullOrWhiteSpace(key))
                        {
                            key = key.ToLower();
                            goto IL_2E62;
                        }
                        goto IL_2E62;
                    }
                }
                else if (xml == "consortiabadgeconfig")
                {
                    XmlManager.ConsortiaBadgeConfigModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(text))
                    {
                        IEnumerable<ConsortiaBadgeConfigInfo> source35 = XmlManager.ConsortiaBadgeConfigModel.Get(getNew);
                        if (!string.IsNullOrWhiteSpace(key))
                        {
                            key = key.ToLower();
                            source35 = from p in source35
                                       where p.BadgeName.ToLower().IndexOf(key) >= 0 || p.BadgeID.ToString().IndexOf(key) >= 0
                                       select p;
                        }
                        return this.PartialView("_LoadConsortiaBadgeConfigs", source35.ToPagedList(pageIndex, pageSize, null));
                    }
                    goto IL_2E62;
                }
            }
            else if (num <= 3359811626U)
            {
                if (num <= 2881274631U)
                {
                    if (num <= 2228841883U)
                    {
                        if (num <= 2025452357U)
                        {
                            if (num != 1983525677U)
                            {
                                if (num == 2025452357U)
                                {
                                    if (xml == "loadpetfightproperty")
                                    {
                                        XmlManager.PetFightPropertyModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(text))
                                        {
                                            IEnumerable<PetFightPropertyInfo> source36 = XmlManager.PetFightPropertyModel.Get(getNew);
                                            if (!string.IsNullOrWhiteSpace(key))
                                            {
                                                key = key.ToLower();
                                                source36 = from p in source36
                                                           where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                           select p;
                                            }
                                            return this.PartialView("_LoadPetFightPropertys", source36.ToPagedList(pageIndex, pageSize, null));
                                        }
                                        goto IL_2E62;
                                    }
                                }
                            }
                            else if (xml == "lightriddlequest")
                            {
                                XmlManager.LightriddleQuestModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<LightriddleQuestInfo> source37 = XmlManager.LightriddleQuestModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source37 = from p in source37
                                                   where p.QuestionContent.ToLower().IndexOf(key) >= 0 || p.QuestionID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadLightriddleQuests", source37.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                        else if (num != 2106894487U)
                        {
                            if (num == 2228841883U)
                            {
                                if (xml == "loadstrengthexp")
                                {
                                    XmlManager.StrengThenExpModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<StrengThenExpInfo> source38 = XmlManager.StrengThenExpModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source38 = from p in source38
                                                       where p.Level.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadStrengThenExps", source38.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "everydayactiveprogressinfolist")
                        {
                            XmlManager.EveryDayActiveProgressModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<EveryDayActiveProgressInfo> source39 = XmlManager.EveryDayActiveProgressModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source39 = from p in source39
                                               where p.ActiveName.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadEveryDayActiveProgresss", source39.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num <= 2773940415U)
                    {
                        if (num != 2418375453U)
                        {
                            if (num == 2773940415U)
                            {
                                if (xml == "dailyleaguerewarditem")
                                {
                                    XmlManager.DailyLeagueModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<DailyLeagueGroupModel> source40 = XmlManager.DailyLeagueModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source40 = from p in source40
                                                       where p.League.Class.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadDailyLeague", source40.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "vipstorelist")
                        {
                            XmlManager.VipStoreModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<VipStoreInfo> source41 = XmlManager.VipStoreModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source41 = from p in source41
                                               where p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.GoodsID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadVipStores", source41.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num != 2810849630U)
                    {
                        if (num != 2825083027U)
                        {
                            if (num == 2881274631U)
                            {
                                if (xml == "exerciseinfolist")
                                {
                                    XmlManager.ExerciseModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<ExerciseInfo> source42 = XmlManager.ExerciseModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source42 = from p in source42
                                                       where p.Grage.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadExercises", source42.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "bombconfig")
                        {
                            XmlManager.BallConfigModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<BallConfigInfo> source43 = XmlManager.BallConfigModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source43 = from p in source43
                                               where p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadBallConfigs", source43.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (xml == "shopitemlist")
                    {
                        XmlManager.ShopItemModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<ShopItemInfo> source44 = XmlManager.ShopItemModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source44 = from p in source44
                                           where p.ID.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadShopItems", source44.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num <= 3196268846U)
                {
                    if (num <= 2981462841U)
                    {
                        if (num != 2943070211U)
                        {
                            if (num == 2981462841U)
                            {
                                if (xml == "levellist")
                                {
                                    XmlManager.LevelModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<LevelInfo> source45 = XmlManager.LevelModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source45 = from p in source45
                                                       where p.Grade.ToString().IndexOf(key) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadLevels", source45.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "petskillinfo")
                        {
                            XmlManager.PetSkillModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<PetSkillInfo> source46 = XmlManager.PetSkillModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source46 = from p in source46
                                               where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadPetSkills", source46.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num != 3127316321U)
                    {
                        if (num == 3196268846U)
                        {
                            if (xml == "mountdrawtemplate")
                            {
                                XmlManager.MountDrawTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<MountDrawTemplateInfo> source47 = XmlManager.MountDrawTemplateModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source47 = from p in source47
                                                   where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadMountDrawTemplates", source47.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "hometemppracticelist")
                    {
                        XmlManager.HomeTempPracticeModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<HomeTempPracticeInfo> source48 = XmlManager.HomeTempPracticeModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source48 = from p in source48
                                           where p.Level.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadHomeTempPractices", source48.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num <= 3212672837U)
                {
                    if (num != 3204685483U)
                    {
                        if (num == 3212672837U)
                        {
                            if (xml == "consortiabuffertemp")
                            {
                                XmlManager.ConsortiaBufferTempModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<ConsortiaBufferTempInfo> source49 = XmlManager.ConsortiaBufferTempModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source49 = from p in source49
                                                   where p.name.ToLower().IndexOf(key) >= 0 || p.id.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadConsortiaBufferTemps", source49.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "runetemplatelist")
                    {
                        XmlManager.RuneTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<RuneTemplateInfo> source50 = XmlManager.RuneTemplateModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source50 = from p in source50
                                           where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadRuneTemplates", source50.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num != 3282051192U)
                {
                    if (num != 3357329187U)
                    {
                        if (num == 3359811626U)
                        {
                            if (xml == "itemstrengthengoodsinfo")
                            {
                                XmlManager.StrengthenGoodsModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<StrengthenGoodsInfo> source51 = XmlManager.StrengthenGoodsModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source51 = from p in source51
                                                   where p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadStrengthenGoodss", source51.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "runeadvancetemplatelist")
                    {
                        XmlManager.RuneAdvanceTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<RuneAdvanceTemplateInfo> source52 = XmlManager.RuneAdvanceTemplateModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source52 = from p in source52
                                           where p.RuneName.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.AdvancedTempId.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadRuneAdvanceTemplates", source52.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (xml == "clothgrouptemplateinfo")
                {
                    XmlManager.ClothGroupTemplateModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(text))
                    {
                        IEnumerable<ClothGroupTemplateInfo> source53 = XmlManager.ClothGroupTemplateModel.Get(getNew);
                        if (!string.IsNullOrWhiteSpace(key))
                        {
                            key = key.ToLower();
                            source53 = from p in source53
                                       where p.ID.ToString().IndexOf(key) >= 0
                                       select p;
                        }
                        return this.PartialView("_LoadClothGroupTemplates", source53.ToPagedList(pageIndex, pageSize, null));
                    }
                    goto IL_2E62;
                }
            }
            else if (num <= 3670929488U)
            {
                if (num <= 3492222617U)
                {
                    if (num <= 3437361020U)
                    {
                        if (num != 3433146897U)
                        {
                            if (num == 3437361020U)
                            {
                                if (xml == "serverconfig")
                                {
                                    XmlManager.ServerPropertyModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(text))
                                    {
                                        IEnumerable<ServerProperty> source54 = XmlManager.ServerPropertyModel.Get(getNew);
                                        if (!string.IsNullOrWhiteSpace(key))
                                        {
                                            key = key.ToLower();
                                            source54 = from p in source54
                                                       where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                       select p;
                                        }
                                        return this.PartialView("_LoadServerPropertys", source54.ToPagedList(pageIndex, pageSize, null));
                                    }
                                    goto IL_2E62;
                                }
                            }
                        }
                        else if (xml == "petskillelementinfo")
                        {
                            XmlManager.PetSkillElementModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<PetSkillElementInfo> source55 = XmlManager.PetSkillElementModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source55 = from p in source55
                                               where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadPetSkillElements", source55.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                    else if (num != 3484523263U)
                    {
                        if (num == 3492222617U)
                        {
                            if (xml == "questlist")
                            {
                                XmlManager.QuestModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<QuestGroupModel> source56 = XmlManager.QuestModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source56 = from p in source56
                                                   where p.Quest.Detail.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.Quest.ID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadQuests", source56.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "suitpartequipinfolist")
                    {
                        XmlManager.SuitPartEquipModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<SuitPartEquipInfo> source57 = XmlManager.SuitPartEquipModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source57 = from p in source57
                                           where p.PartName.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadSuitPartEquips", source57.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num <= 3592048294U)
                {
                    if (num != 3568896250U)
                    {
                        if (num == 3592048294U)
                        {
                            if (xml == "chargespendrewardtemplateinfolist")
                            {
                                XmlManager.ChargeSpendRewardTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<ChargeSpendRewardTemplateInfo> source58 = XmlManager.ChargeSpendRewardTemplateModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source58 = from p in source58
                                                   where p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadChargeSpendRewardTemplates", source58.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "cardachievement")
                    {
                        XmlManager.CardAchievementModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<CardAchievementInfo> source59 = XmlManager.CardAchievementModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source59 = from p in source59
                                           where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.AchievementID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadCardAchievements", source59.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num != 3619915230U)
                {
                    if (num != 3648841691U)
                    {
                        if (num == 3670929488U)
                        {
                            if (xml == "magicfusiondata")
                            {
                                XmlManager.MagicFusionDataModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<MagicFusionDataInfo> source60 = XmlManager.MagicFusionDataModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source60 = from p in source60
                                                   where p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadMagicFusionDatas", source60.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "goldequiptemplateload")
                    {
                        XmlManager.GoldEquipTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<GoldEquipTemplateInfo> source61 = XmlManager.GoldEquipTemplateModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source61 = from p in source61
                                           where p.ID.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadGoldEquipTemplates", source61.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (xml == "missionenergyprice")
                {
                    XmlManager.MissionEnergyModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(text))
                    {
                        IEnumerable<MissionEnergyInfo> source62 = XmlManager.MissionEnergyModel.Get(getNew);
                        if (!string.IsNullOrWhiteSpace(key))
                        {
                            key = key.ToLower();
                            source62 = from p in source62
                                       where p.Count.ToString().IndexOf(key) >= 0
                                       select p;
                        }
                        return this.PartialView("_LoadMissionEnergys", source62.ToPagedList(pageIndex, pageSize, null));
                    }
                    goto IL_2E62;
                }
            }
            else if (num <= 3711677050U)
            {
                if (num <= 3693756296U)
                {
                    if (num != 3685633139U)
                    {
                        if (num == 3693756296U)
                        {
                            if (xml == "clothpropertytemplateinfo")
                            {
                                XmlManager.ClothPropertyTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(text))
                                {
                                    IEnumerable<ClothPropertyTemplateInfo> source63 = XmlManager.ClothPropertyTemplateModel.Get(getNew);
                                    if (!string.IsNullOrWhiteSpace(key))
                                    {
                                        key = key.ToLower();
                                        source63 = from p in source63
                                                   where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                                   select p;
                                    }
                                    return this.PartialView("_LoadClothPropertyTemplates", source63.ToPagedList(pageIndex, pageSize, null));
                                }
                                goto IL_2E62;
                            }
                        }
                    }
                    else if (xml == "buttonconfig")
                    {
                        XmlManager.ButtonConfigModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(text))
                        {
                            IEnumerable<ButtonConfigInfo> source64 = XmlManager.ButtonConfigModel.Get(getNew);
                            if (!string.IsNullOrWhiteSpace(key))
                            {
                                key = key.ToLower();
                                source64 = from p in source64
                                           where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                           select p;
                            }
                            return this.PartialView("_LoadButtonConfigs", source64.ToPagedList(pageIndex, pageSize, null));
                        }
                        goto IL_2E62;
                    }
                }
                else if (num != 3707944357U)
                {
                    if (num == 3711677050U)
                    {
                        if (xml == "templatealllist")
                        {
                            XmlManager.TemplateModel.Setup(url, xml, ref text);
                            XmlManager.RuneTemplateModel.Setup(url, "runetemplatelist", ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<ItemTemplateInfo> source65 = XmlManager.TemplateModel.Get(getNew);
                                if (category > 0)
                                {
                                    source65 = from p in source65
                                               where p.CategoryID == category
                                               select p;
                                }
                                else if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source65 = from p in source65
                                               where p.Name.ToLower().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 || p.TemplateID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadTemplates", source65.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                }
                else if (xml == "petskilltemplateinfo")
                {
                    XmlManager.PetSkillTemplateModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(text))
                    {
                        IEnumerable<PetSkillTemplateInfo> source66 = XmlManager.PetSkillTemplateModel.Get(getNew);
                        if (!string.IsNullOrWhiteSpace(key))
                        {
                            key = key.ToLower();
                            source66 = from p in source66
                                       where p.SkillID.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                       select p;
                        }
                        return this.PartialView("_LoadPetSkillTemplates", source66.ToPagedList(pageIndex, pageSize, null));
                    }
                    goto IL_2E62;
                }
            }
            else if (num <= 4010027716U)
            {
                if (num != 3712061991U)
                {
                    if (num == 4010027716U)
                    {
                        if (xml == "loadpetformdata")
                        {
                            XmlManager.PetFormDataModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<PetFormDataInfo> source67 = XmlManager.PetFormDataModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source67 = from p in source67
                                               where p.Name.ToLower().IndexOf(key) >= 0 || p.TemplateID.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadPetFormDatas", source67.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                }
                else if (xml == "loaditemscategory")
                {
                    XmlManager.ShopGoodsCategorysModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(text))
                    {
                        IEnumerable<ShopGoodsCategorysInfo> source68 = XmlManager.ShopGoodsCategorysModel.Get(getNew);
                        if (!string.IsNullOrWhiteSpace(key))
                        {
                            key = key.ToLower();
                            source68 = from p in source68
                                       where p.Name.ToLower().IndexOf(key) >= 0 || p.ID.ToString().IndexOf(key) >= 0
                                       select p;
                        }
                        return this.PartialView("_LoadShopGoodsCategoryss", source68.ToPagedList(pageIndex, pageSize, null));
                    }
                    goto IL_2E62;
                }
            }
            else if (num != 4047468799U)
            {
                if (num != 4255712370U)
                {
                    if (num == 4261916725U)
                    {
                        if (xml == "magicitemtemp")
                        {
                            XmlManager.MagicItemTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(text))
                            {
                                IEnumerable<MagicItemTemplateInfo> source69 = XmlManager.MagicItemTemplateModel.Get(getNew);
                                if (!string.IsNullOrWhiteSpace(key))
                                {
                                    key = key.ToLower();
                                    source69 = from p in source69
                                               where p.Lv.ToString().IndexOf(key) >= 0
                                               select p;
                                }
                                return this.PartialView("_LoadMagicItemTemplates", source69.ToPagedList(pageIndex, pageSize, null));
                            }
                            goto IL_2E62;
                        }
                    }
                }
                else if (xml == "shopgoodsshowlist11")
                {
                    XmlManager.ShopGoodsShowListModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(text))
                    {
                        goto IL_2E62;
                    }
                    goto IL_2E62;
                }
            }
            else if (xml == "guardcoreleveltemplate")
            {
                XmlManager.GuardCoreLevelTemplateModel.Setup(url, xml, ref text);
                if (string.IsNullOrEmpty(text))
                {
                    IEnumerable<GuardCoreLevelTemplateInfo> source70 = XmlManager.GuardCoreLevelTemplateModel.Get(getNew);
                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        key = key.ToLower();
                        source70 = from p in source70
                                   where p.Grade.ToString().IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                                   select p;
                    }
                    return this.PartialView("_LoadGuardCoreLevelTemplates", source70.ToPagedList(pageIndex, pageSize, null));
                }
                goto IL_2E62;
            }
            return this.XmlView(xml, url, false);
        IL_2E62:
            if (string.IsNullOrEmpty(text))
            {
                text = StaticFunction.GetTranslation("XMLController.UnSupport", new object[]
                {
                    text
                });
            }
            return this.PartialView("_ErrorLoadData", text);
        }

        // Token: 0x0600099C RID: 2460 RVA: 0x0003DD1C File Offset: 0x0003BF1C
        [CompressFilter]
        [RolesJsonAuthorize(Roles = "Develop, Admin")]
        public JsonResult Import(string ids, string xml, string url, bool isNew)
        {
            StringBuilder stringBuilder = new StringBuilder();
            string text = "";
            uint num = ComputeStringHash(xml);
            if (num <= 1888465283U)
            {
                if (num <= 1029338702U)
                {
                    if (num <= 387416980U)
                    {
                        if (num <= 318839242U)
                        {
                            if (num <= 175334726U)
                            {
                                if (num != 145558061U)
                                {
                                    if (num == 175334726U)
                                    {
                                        if (xml == "dicegameawarditem")
                                        {
                                            XmlManager.DiceGameAwardModel.Setup(url, xml, ref text);
                                            if (string.IsNullOrEmpty(ids))
                                            {
                                                XmlManager.DiceGameAwardModel.Import(isNew, ref stringBuilder);
                                                goto IL_1963;
                                            }
                                            XmlManager.DiceGameAwardModel.ImportSelected(ids, ref stringBuilder);
                                            goto IL_1963;
                                        }
                                    }
                                }
                                else if (xml == "loadallquestions")
                                {
                                    XmlManager.AllQuestionsModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.AllQuestionsModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.AllQuestionsModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                            else if (num != 204137086U)
                            {
                                if (num == 318839242U)
                                {
                                    if (xml == "consortiabossconfigload")
                                    {
                                        XmlManager.ConsortiaBossConfigModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(ids))
                                        {
                                            XmlManager.ConsortiaBossConfigModel.Import(isNew, ref stringBuilder);
                                            goto IL_1963;
                                        }
                                        XmlManager.ConsortiaBossConfigModel.ImportSelected(ids, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                }
                            }
                            else if (xml == "loadmapsitems")
                            {
                                XmlManager.MapModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.MapModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.MapModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                        else if (num <= 349967403U)
                        {
                            if (num != 337832567U)
                            {
                                if (num == 349967403U)
                                {
                                    if (xml == "mountskillgettemplate")
                                    {
                                        XmlManager.MountSkillGetTemplateModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(ids))
                                        {
                                            XmlManager.MountSkillGetTemplateModel.Import(isNew, ref stringBuilder);
                                            goto IL_1963;
                                        }
                                        XmlManager.MountSkillGetTemplateModel.ImportSelected(ids, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                }
                            }
                            else if (xml == "lovelevelist")
                            {
                                XmlManager.LoveLevelModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.LoveLevelModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.LoveLevelModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                        else if (num != 365918531U)
                        {
                            if (num == 387416980U)
                            {
                                if (xml == "npcinfolist")
                                {
                                    XmlManager.NpcModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.NpcModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.NpcModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "treetemplatelist")
                        {
                            XmlManager.TreeTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.TreeTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.TreeTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num <= 511217905U)
                    {
                        if (num <= 401997836U)
                        {
                            if (num != 398732791U)
                            {
                                if (num == 401997836U)
                                {
                                    if (xml == "balllist")
                                    {
                                        XmlManager.BallModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(ids))
                                        {
                                            XmlManager.BallModel.Import(isNew, ref stringBuilder);
                                            goto IL_1963;
                                        }
                                        XmlManager.BallModel.ImportSelected(ids, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                }
                            }
                            else if (xml == "maxleveltemplate")
                            {
                                XmlManager.MaxLevelTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.MaxLevelTemplateModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.MaxLevelTemplateModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                        else if (num != 488636131U)
                        {
                            if (num == 511217905U)
                            {
                                if (xml == "fusioninfoload")
                                {
                                    XmlManager.FusionModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.FusionModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.FusionModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "dailyawardlist")
                        {
                            XmlManager.DailyAwardModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.DailyAwardModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.DailyAwardModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num <= 674057507U)
                    {
                        if (num != 555934521U)
                        {
                            if (num == 674057507U)
                            {
                                if (xml == "mountskillelementtemplate")
                                {
                                    XmlManager.MountSkillElementTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.MountSkillElementTemplateModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.MountSkillElementTemplateModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "mountskilltemplate")
                        {
                            XmlManager.MountSkillTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.MountSkillTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.MountSkillTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num != 713293103U)
                    {
                        if (num != 844426738U)
                        {
                            if (num == 1029338702U)
                            {
                                if (xml == "suittemplateinfolist")
                                {
                                    XmlManager.SuitTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.SuitTemplateModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.SuitTemplateModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "loadpveitems")
                        {
                            XmlManager.PveModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.PveModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.PveModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (xml == "activitysystemitems")
                    {
                        XmlManager.ActivitySystemItemsModelView.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.ActivitySystemItemsModelView.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.ActivitySystemItemsModelView.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num <= 1541034925U)
                {
                    if (num <= 1269896550U)
                    {
                        if (num <= 1168319244U)
                        {
                            if (num != 1056703396U)
                            {
                                if (num == 1168319244U)
                                {
                                    if (xml == "fairbattlerewardtemp")
                                    {
                                        XmlManager.FairBattleRewardModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(ids))
                                        {
                                            XmlManager.FairBattleRewardModel.Import(isNew, ref stringBuilder);
                                            goto IL_1963;
                                        }
                                        XmlManager.FairBattleRewardModel.ImportSelected(ids, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                }
                            }
                            else if (xml == "ranktemplateall")
                            {
                                XmlManager.RankTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.RankTemplateModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.RankTemplateModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                        else if (num != 1233489498U)
                        {
                            if (num == 1269896550U)
                            {
                                if (xml == "setsbuildtemp")
                                {
                                    XmlManager.SetsBuildTempModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.SetsBuildTempModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.SetsBuildTempModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "fightspirittemplatelist")
                        {
                            XmlManager.FightSpiritTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.FightSpiritTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.FightSpiritTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num <= 1353051132U)
                    {
                        if (num != 1294402716U)
                        {
                            if (num == 1353051132U)
                            {
                                if (xml == "loadpetmoeproperty")
                                {
                                    XmlManager.PetMoePropertyModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.PetMoePropertyModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.PetMoePropertyModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "mounttemplate")
                        {
                            XmlManager.MountTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.MountTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.MountTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num != 1353927264U)
                    {
                        if (num != 1386191479U)
                        {
                            if (num == 1541034925U)
                            {
                                if (xml == "newtitleinfo")
                                {
                                    XmlManager.NewTitleModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.NewTitleModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.NewTitleModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "guardcoretemplate")
                        {
                            XmlManager.GuardCoreTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.GuardCoreTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.GuardCoreTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (xml == "cardgrooveupdatelist")
                    {
                        XmlManager.CardGrooveUpdateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.CardGrooveUpdateModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.CardGrooveUpdateModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num <= 1717354306U)
                {
                    if (num <= 1589344890U)
                    {
                        if (num != 1555954884U)
                        {
                            if (num == 1589344890U)
                            {
                                if (xml == "loginawarditemtemplate")
                                {
                                    XmlManager.LoginAwardItemTemplateModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.LoginAwardItemTemplateModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.LoginAwardItemTemplateModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "totemhonortemplate")
                        {
                            XmlManager.TotemHonorTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.TotemHonorTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.TotemHonorTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num != 1710547300U)
                    {
                        if (num == 1717354306U)
                        {
                            if (xml == "mapserverlist")
                            {
                                XmlManager.MapServerModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.MapServerModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.MapServerModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "everydayactivepointtemplateinfolist")
                    {
                        XmlManager.EveryDayActivePointTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.EveryDayActivePointTemplateModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.EveryDayActivePointTemplateModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num <= 1780786828U)
                {
                    if (num != 1723900089U)
                    {
                        if (num == 1780786828U)
                        {
                            if (xml == "pettemplateinfo")
                            {
                                XmlManager.PetTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.PetTemplateModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.PetTemplateModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "everydayactiverewardtemplateinfolist")
                    {
                        XmlManager.EveryDayActiveRewardTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.EveryDayActiveRewardTemplateModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.EveryDayActiveRewardTemplateModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num != 1806057949U)
                {
                    if (num != 1820069102U)
                    {
                        if (num == 1888465283U)
                        {
                            if (xml == "loaduserbox")
                            {
                                XmlManager.LoadUserBoxModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.LoadUserBoxModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.LoadUserBoxModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "consortiabadgeconfig")
                    {
                        XmlManager.ConsortiaBadgeConfigModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.ConsortiaBadgeConfigModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.ConsortiaBadgeConfigModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (xml == "goodscollect")
                {
                    XmlManager.GoodsCollectModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(ids))
                    {
                        XmlManager.GoodsCollectModel.Import(isNew, ref stringBuilder);
                        goto IL_1963;
                    }
                    XmlManager.GoodsCollectModel.ImportSelected(ids, ref stringBuilder);
                    goto IL_1963;
                }
            }
            else if (num <= 3357329187U)
            {
                if (num <= 2825083027U)
                {
                    if (num <= 2228841883U)
                    {
                        if (num <= 2025452357U)
                        {
                            if (num != 1983525677U)
                            {
                                if (num == 2025452357U)
                                {
                                    if (xml == "loadpetfightproperty")
                                    {
                                        XmlManager.PetFightPropertyModel.Setup(url, xml, ref text);
                                        if (string.IsNullOrEmpty(ids))
                                        {
                                            XmlManager.PetFightPropertyModel.Import(isNew, ref stringBuilder);
                                            goto IL_1963;
                                        }
                                        XmlManager.PetFightPropertyModel.ImportSelected(ids, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                }
                            }
                            else if (xml == "lightriddlequest")
                            {
                                XmlManager.LightriddleQuestModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.LightriddleQuestModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.LightriddleQuestModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                        else if (num != 2106894487U)
                        {
                            if (num == 2228841883U)
                            {
                                if (xml == "loadstrengthexp")
                                {
                                    XmlManager.StrengThenExpModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.StrengThenExpModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.StrengThenExpModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "everydayactiveprogressinfolist")
                        {
                            XmlManager.EveryDayActiveProgressModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.EveryDayActiveProgressModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.EveryDayActiveProgressModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num <= 2773940415U)
                    {
                        if (num != 2418375453U)
                        {
                            if (num == 2773940415U)
                            {
                                if (xml == "dailyleaguerewarditem")
                                {
                                    XmlManager.DailyLeagueModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.DailyLeagueModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.DailyLeagueModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "vipstorelist")
                        {
                            XmlManager.VipStoreModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.VipStoreModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.VipStoreModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num != 2810849630U)
                    {
                        if (num == 2825083027U)
                        {
                            if (xml == "bombconfig")
                            {
                                XmlManager.BallConfigModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.BallConfigModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.BallConfigModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "shopitemlist")
                    {
                        XmlManager.ShopItemModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.ShopItemModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.ShopItemModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num <= 3127316321U)
                {
                    if (num <= 2943070211U)
                    {
                        if (num != 2881274631U)
                        {
                            if (num == 2943070211U)
                            {
                                if (xml == "petskillinfo")
                                {
                                    XmlManager.PetSkillModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.PetSkillModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.PetSkillModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "exerciseinfolist")
                        {
                            XmlManager.ExerciseModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.ExerciseModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.ExerciseModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num != 2981462841U)
                    {
                        if (num == 3127316321U)
                        {
                            if (xml == "hometemppracticelist")
                            {
                                XmlManager.HomeTempPracticeModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.HomeTempPracticeModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.HomeTempPracticeModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "levellist")
                    {
                        XmlManager.LevelModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.LevelModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.LevelModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num <= 3204685483U)
                {
                    if (num != 3196268846U)
                    {
                        if (num == 3204685483U)
                        {
                            if (xml == "runetemplatelist")
                            {
                                XmlManager.RuneTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.RuneTemplateModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.RuneTemplateModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "mountdrawtemplate")
                    {
                        XmlManager.MountDrawTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.MountDrawTemplateModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.MountDrawTemplateModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num != 3212672837U)
                {
                    if (num != 3282051192U)
                    {
                        if (num == 3357329187U)
                        {
                            if (xml == "runeadvancetemplatelist")
                            {
                                XmlManager.RuneAdvanceTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.RuneAdvanceTemplateModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.RuneAdvanceTemplateModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "clothgrouptemplateinfo")
                    {
                        XmlManager.ClothGroupTemplateModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.ClothGroupTemplateModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.ClothGroupTemplateModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (xml == "consortiabuffertemp")
                {
                    XmlManager.ConsortiaBufferTempModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(ids))
                    {
                        XmlManager.ConsortiaBufferTempModel.Import(isNew, ref stringBuilder);
                        goto IL_1963;
                    }
                    XmlManager.ConsortiaBufferTempModel.ImportSelected(ids, ref stringBuilder);
                    goto IL_1963;
                }
            }
            else if (num <= 3648841691U)
            {
                if (num <= 3484523263U)
                {
                    if (num <= 3433146897U)
                    {
                        if (num != 3359811626U)
                        {
                            if (num == 3433146897U)
                            {
                                if (xml == "petskillelementinfo")
                                {
                                    XmlManager.PetSkillElementModel.Setup(url, xml, ref text);
                                    if (string.IsNullOrEmpty(ids))
                                    {
                                        XmlManager.PetSkillElementModel.Import(isNew, ref stringBuilder);
                                        goto IL_1963;
                                    }
                                    XmlManager.PetSkillElementModel.ImportSelected(ids, ref stringBuilder);
                                    goto IL_1963;
                                }
                            }
                        }
                        else if (xml == "itemstrengthengoodsinfo")
                        {
                            XmlManager.StrengthenGoodsModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.StrengthenGoodsModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.StrengthenGoodsModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                    else if (num != 3437361020U)
                    {
                        if (num == 3484523263U)
                        {
                            if (xml == "suitpartequipinfolist")
                            {
                                XmlManager.SuitPartEquipModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.SuitPartEquipModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.SuitPartEquipModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "serverconfig")
                    {
                        XmlManager.ServerPropertyModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.ServerPropertyModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.ServerPropertyModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num <= 3568896250U)
                {
                    if (num != 3492222617U)
                    {
                        if (num == 3568896250U)
                        {
                            if (xml == "cardachievement")
                            {
                                XmlManager.CardAchievementModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.CardAchievementModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.CardAchievementModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "questlist")
                    {
                        XmlManager.QuestModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.QuestModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.QuestModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num != 3592048294U)
                {
                    if (num != 3619915230U)
                    {
                        if (num == 3648841691U)
                        {
                            if (xml == "goldequiptemplateload")
                            {
                                XmlManager.GoldEquipTemplateModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.GoldEquipTemplateModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.GoldEquipTemplateModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "missionenergyprice")
                    {
                        XmlManager.MissionEnergyModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.MissionEnergyModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.MissionEnergyModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (xml == "chargespendrewardtemplateinfolist")
                {
                    XmlManager.ChargeSpendRewardTemplateModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(ids))
                    {
                        XmlManager.ChargeSpendRewardTemplateModel.Import(isNew, ref stringBuilder);
                        goto IL_1963;
                    }
                    XmlManager.ChargeSpendRewardTemplateModel.ImportSelected(ids, ref stringBuilder);
                    goto IL_1963;
                }
            }
            else if (num <= 3707944357U)
            {
                if (num <= 3685633139U)
                {
                    if (num != 3670929488U)
                    {
                        if (num == 3685633139U)
                        {
                            if (xml == "buttonconfig")
                            {
                                XmlManager.ButtonConfigModel.Setup(url, xml, ref text);
                                if (string.IsNullOrEmpty(ids))
                                {
                                    XmlManager.ButtonConfigModel.Import(isNew, ref stringBuilder);
                                    goto IL_1963;
                                }
                                XmlManager.ButtonConfigModel.ImportSelected(ids, ref stringBuilder);
                                goto IL_1963;
                            }
                        }
                    }
                    else if (xml == "magicfusiondata")
                    {
                        XmlManager.MagicFusionDataModel.Setup(url, xml, ref text);
                        if (string.IsNullOrEmpty(ids))
                        {
                            XmlManager.MagicFusionDataModel.Import(isNew, ref stringBuilder);
                            goto IL_1963;
                        }
                        XmlManager.MagicFusionDataModel.ImportSelected(ids, ref stringBuilder);
                        goto IL_1963;
                    }
                }
                else if (num != 3693756296U)
                {
                    if (num == 3707944357U)
                    {
                        if (xml == "petskilltemplateinfo")
                        {
                            XmlManager.PetSkillTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.PetSkillTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.PetSkillTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                }
                else if (xml == "clothpropertytemplateinfo")
                {
                    XmlManager.ClothPropertyTemplateModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(ids))
                    {
                        XmlManager.ClothPropertyTemplateModel.Import(isNew, ref stringBuilder);
                        goto IL_1963;
                    }
                    XmlManager.ClothPropertyTemplateModel.ImportSelected(ids, ref stringBuilder);
                    goto IL_1963;
                }
            }
            else if (num <= 3712061991U)
            {
                if (num != 3711677050U)
                {
                    if (num == 3712061991U)
                    {
                        if (xml == "loaditemscategory")
                        {
                            XmlManager.ShopGoodsCategorysModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.ShopGoodsCategorysModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.ShopGoodsCategorysModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                }
                else if (xml == "templatealllist")
                {
                    XmlManager.TemplateModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(ids))
                    {
                        XmlManager.TemplateModel.Import(isNew, ref stringBuilder);
                        goto IL_1963;
                    }
                    XmlManager.TemplateModel.ImportSelected(ids, ref stringBuilder);
                    goto IL_1963;
                }
            }
            else if (num != 4010027716U)
            {
                if (num != 4047468799U)
                {
                    if (num == 4261916725U)
                    {
                        if (xml == "magicitemtemp")
                        {
                            XmlManager.MagicItemTemplateModel.Setup(url, xml, ref text);
                            if (string.IsNullOrEmpty(ids))
                            {
                                XmlManager.MagicItemTemplateModel.Import(isNew, ref stringBuilder);
                                goto IL_1963;
                            }
                            XmlManager.MagicItemTemplateModel.ImportSelected(ids, ref stringBuilder);
                            goto IL_1963;
                        }
                    }
                }
                else if (xml == "guardcoreleveltemplate")
                {
                    XmlManager.GuardCoreLevelTemplateModel.Setup(url, xml, ref text);
                    if (string.IsNullOrEmpty(ids))
                    {
                        XmlManager.GuardCoreLevelTemplateModel.Import(isNew, ref stringBuilder);
                        goto IL_1963;
                    }
                    XmlManager.GuardCoreLevelTemplateModel.ImportSelected(ids, ref stringBuilder);
                    goto IL_1963;
                }
            }
            else if (xml == "loadpetformdata")
            {
                XmlManager.PetFormDataModel.Setup(url, xml, ref text);
                if (string.IsNullOrEmpty(ids))
                {
                    XmlManager.PetFormDataModel.Import(isNew, ref stringBuilder);
                    goto IL_1963;
                }
                XmlManager.PetFormDataModel.ImportSelected(ids, ref stringBuilder);
                goto IL_1963;
            }
            stringBuilder.Append(StaticFunction.GetTranslation("XMLController.UnSupport", new object[]
            {
                xml
            }));
        IL_1963:
            return base.Json(new
            {
                Result = true,
                Html = stringBuilder.ToString()
            }, JsonRequestBehavior.AllowGet);
        }

        // Token: 0x0600099D RID: 2461 RVA: 0x0003F6A4 File Offset: 0x0003D8A4
        [CompressFilter]
        [RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
        public JsonResult SaveToXml(string xml, string url)
        {
            StringBuilder stringBuilder = new StringBuilder();
            string text = "";
            uint num = ComputeStringHash(xml);
            if (num <= 1888465283U)
            {
                if (num <= 1029338702U)
                {
                    if (num <= 387416980U)
                    {
                        if (num <= 318839242U)
                        {
                            if (num <= 175334726U)
                            {
                                if (num != 145558061U)
                                {
                                    if (num == 175334726U)
                                    {
                                        if (xml == "dicegameawarditem")
                                        {
                                            XmlManager.DiceGameAwardModel.Setup(url, xml, ref text);
                                            XmlManager.DiceGameAwardModel.SaveToXml(xml, ref stringBuilder);
                                            goto IL_1210;
                                        }
                                    }
                                }
                                else if (xml == "loadallquestions")
                                {
                                    XmlManager.AllQuestionsModel.Setup(url, xml, ref text);
                                    XmlManager.AllQuestionsModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                            else if (num != 204137086U)
                            {
                                if (num == 318839242U)
                                {
                                    if (xml == "consortiabossconfigload")
                                    {
                                        XmlManager.ConsortiaBossConfigModel.Setup(url, xml, ref text);
                                        XmlManager.ConsortiaBossConfigModel.SaveToXml(xml, ref stringBuilder);
                                        goto IL_1210;
                                    }
                                }
                            }
                            else if (xml == "loadmapsitems")
                            {
                                XmlManager.MapModel.Setup(url, xml, ref text);
                                XmlManager.MapModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                        else if (num <= 349967403U)
                        {
                            if (num != 337832567U)
                            {
                                if (num == 349967403U)
                                {
                                    if (xml == "mountskillgettemplate")
                                    {
                                        XmlManager.MountSkillGetTemplateModel.Setup(url, xml, ref text);
                                        XmlManager.MountSkillGetTemplateModel.SaveToXml(xml, ref stringBuilder);
                                        goto IL_1210;
                                    }
                                }
                            }
                            else if (xml == "lovelevelist")
                            {
                                XmlManager.LoveLevelModel.Setup(url, xml, ref text);
                                XmlManager.LoveLevelModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                        else if (num != 365918531U)
                        {
                            if (num == 387416980U)
                            {
                                if (xml == "npcinfolist")
                                {
                                    XmlManager.NpcModel.Setup(url, xml, ref text);
                                    XmlManager.NpcModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "treetemplatelist")
                        {
                            XmlManager.TreeTemplateModel.Setup(url, xml, ref text);
                            XmlManager.TreeTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num <= 511217905U)
                    {
                        if (num <= 401997836U)
                        {
                            if (num != 398732791U)
                            {
                                if (num == 401997836U)
                                {
                                    if (xml == "balllist")
                                    {
                                        XmlManager.BallModel.Setup(url, xml, ref text);
                                        XmlManager.BallModel.SaveToXml(xml, ref stringBuilder);
                                        goto IL_1210;
                                    }
                                }
                            }
                            else if (xml == "maxleveltemplate")
                            {
                                XmlManager.MaxLevelTemplateModel.Setup(url, xml, ref text);
                                XmlManager.MaxLevelTemplateModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                        else if (num != 488636131U)
                        {
                            if (num == 511217905U)
                            {
                                if (xml == "fusioninfoload")
                                {
                                    XmlManager.FusionModel.Setup(url, xml, ref text);
                                    XmlManager.FusionModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "dailyawardlist")
                        {
                            XmlManager.DailyAwardModel.Setup(url, xml, ref text);
                            XmlManager.DailyAwardModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num <= 674057507U)
                    {
                        if (num != 555934521U)
                        {
                            if (num == 674057507U)
                            {
                                if (xml == "mountskillelementtemplate")
                                {
                                    XmlManager.MountSkillElementTemplateModel.Setup(url, xml, ref text);
                                    XmlManager.MountSkillElementTemplateModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "mountskilltemplate")
                        {
                            XmlManager.MountSkillTemplateModel.Setup(url, xml, ref text);
                            XmlManager.MountSkillTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num != 713293103U)
                    {
                        if (num != 844426738U)
                        {
                            if (num == 1029338702U)
                            {
                                if (xml == "suittemplateinfolist")
                                {
                                    XmlManager.SuitTemplateModel.Setup(url, xml, ref text);
                                    XmlManager.SuitTemplateModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "loadpveitems")
                        {
                            XmlManager.PveModel.Setup(url, xml, ref text);
                            XmlManager.PveModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (xml == "activitysystemitems")
                    {
                        XmlManager.ActivitySystemItemsModelView.Setup(url, xml, ref text);
                        XmlManager.ActivitySystemItemsModelView.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num <= 1541034925U)
                {
                    if (num <= 1269896550U)
                    {
                        if (num <= 1168319244U)
                        {
                            if (num != 1056703396U)
                            {
                                if (num == 1168319244U)
                                {
                                    if (xml == "fairbattlerewardtemp")
                                    {
                                        XmlManager.FairBattleRewardModel.Setup(url, xml, ref text);
                                        XmlManager.FairBattleRewardModel.SaveToXml(xml, ref stringBuilder);
                                        goto IL_1210;
                                    }
                                }
                            }
                            else if (xml == "ranktemplateall")
                            {
                                XmlManager.RankTemplateModel.Setup(url, xml, ref text);
                                XmlManager.RankTemplateModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                        else if (num != 1233489498U)
                        {
                            if (num == 1269896550U)
                            {
                                if (xml == "setsbuildtemp")
                                {
                                    XmlManager.SetsBuildTempModel.Setup(url, xml, ref text);
                                    XmlManager.SetsBuildTempModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "fightspirittemplatelist")
                        {
                            XmlManager.FightSpiritTemplateModel.Setup(url, xml, ref text);
                            XmlManager.FightSpiritTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num <= 1353051132U)
                    {
                        if (num != 1294402716U)
                        {
                            if (num == 1353051132U)
                            {
                                if (xml == "loadpetmoeproperty")
                                {
                                    XmlManager.PetMoePropertyModel.Setup(url, xml, ref text);
                                    XmlManager.PetMoePropertyModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "mounttemplate")
                        {
                            XmlManager.MountTemplateModel.Setup(url, xml, ref text);
                            XmlManager.MountTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num != 1353927264U)
                    {
                        if (num != 1386191479U)
                        {
                            if (num == 1541034925U)
                            {
                                if (xml == "newtitleinfo")
                                {
                                    XmlManager.NewTitleModel.Setup(url, xml, ref text);
                                    XmlManager.NewTitleModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "guardcoretemplate")
                        {
                            XmlManager.GuardCoreTemplateModel.Setup(url, xml, ref text);
                            XmlManager.GuardCoreTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (xml == "cardgrooveupdatelist")
                    {
                        XmlManager.CardGrooveUpdateModel.Setup(url, xml, ref text);
                        XmlManager.CardGrooveUpdateModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num <= 1717354306U)
                {
                    if (num <= 1589344890U)
                    {
                        if (num != 1555954884U)
                        {
                            if (num == 1589344890U)
                            {
                                if (xml == "loginawarditemtemplate")
                                {
                                    XmlManager.LoginAwardItemTemplateModel.Setup(url, xml, ref text);
                                    XmlManager.LoginAwardItemTemplateModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "totemhonortemplate")
                        {
                            XmlManager.TotemHonorTemplateModel.Setup(url, xml, ref text);
                            XmlManager.TotemHonorTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num != 1710547300U)
                    {
                        if (num == 1717354306U)
                        {
                            if (xml == "mapserverlist")
                            {
                                XmlManager.MapServerModel.Setup(url, xml, ref text);
                                XmlManager.MapServerModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "everydayactivepointtemplateinfolist")
                    {
                        XmlManager.EveryDayActivePointTemplateModel.Setup(url, xml, ref text);
                        XmlManager.EveryDayActivePointTemplateModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num <= 1780786828U)
                {
                    if (num != 1723900089U)
                    {
                        if (num == 1780786828U)
                        {
                            if (xml == "pettemplateinfo")
                            {
                                XmlManager.PetTemplateModel.Setup(url, xml, ref text);
                                XmlManager.PetTemplateModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "everydayactiverewardtemplateinfolist")
                    {
                        XmlManager.EveryDayActiveRewardTemplateModel.Setup(url, xml, ref text);
                        XmlManager.EveryDayActiveRewardTemplateModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num != 1806057949U)
                {
                    if (num != 1820069102U)
                    {
                        if (num == 1888465283U)
                        {
                            if (xml == "loaduserbox")
                            {
                                XmlManager.LoadUserBoxModel.Setup(url, xml, ref text);
                                XmlManager.LoadUserBoxModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "consortiabadgeconfig")
                    {
                        XmlManager.ConsortiaBadgeConfigModel.Setup(url, xml, ref text);
                        XmlManager.ConsortiaBadgeConfigModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (xml == "goodscollect")
                {
                    XmlManager.GoodsCollectModel.Setup(url, xml, ref text);
                    XmlManager.GoodsCollectModel.SaveToXml(xml, ref stringBuilder);
                    goto IL_1210;
                }
            }
            else if (num <= 3357329187U)
            {
                if (num <= 2825083027U)
                {
                    if (num <= 2106894487U)
                    {
                        if (num <= 2025452357U)
                        {
                            if (num != 1983525677U)
                            {
                                if (num == 2025452357U)
                                {
                                    if (xml == "loadpetfightproperty")
                                    {
                                        XmlManager.PetFightPropertyModel.Setup(url, xml, ref text);
                                        XmlManager.PetFightPropertyModel.SaveToXml(xml, ref stringBuilder);
                                        goto IL_1210;
                                    }
                                }
                            }
                            else if (xml == "lightriddlequest")
                            {
                                XmlManager.LightriddleQuestModel.Setup(url, xml, ref text);
                                XmlManager.LightriddleQuestModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                        else if (num != 2051440764U)
                        {
                            if (num == 2106894487U)
                            {
                                if (xml == "everydayactiveprogressinfolist")
                                {
                                    XmlManager.EveryDayActiveProgressModel.Setup(url, xml, ref text);
                                    XmlManager.EveryDayActiveProgressModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "shopgoodsshowlist")
                        {
                            XmlManager.ShopGoodsShowListModel.Setup(url, xml, ref text);
                            XmlManager.ShopGoodsShowListModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num <= 2418375453U)
                    {
                        if (num != 2228841883U)
                        {
                            if (num == 2418375453U)
                            {
                                if (xml == "vipstorelist")
                                {
                                    XmlManager.VipStoreModel.Setup(url, xml, ref text);
                                    XmlManager.VipStoreModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "loadstrengthexp")
                        {
                            XmlManager.StrengThenExpModel.Setup(url, xml, ref text);
                            XmlManager.StrengThenExpModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num != 2773940415U)
                    {
                        if (num != 2810849630U)
                        {
                            if (num == 2825083027U)
                            {
                                if (xml == "bombconfig")
                                {
                                    XmlManager.BallConfigModel.Setup(url, xml, ref text);
                                    XmlManager.BallConfigModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "shopitemlist")
                        {
                            XmlManager.ShopItemModel.Setup(url, xml, ref text);
                            XmlManager.ShopItemModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (xml == "dailyleaguerewarditem")
                    {
                        XmlManager.DailyLeagueModel.Setup(url, xml, ref text);
                        XmlManager.DailyLeagueModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num <= 3127316321U)
                {
                    if (num <= 2943070211U)
                    {
                        if (num != 2881274631U)
                        {
                            if (num == 2943070211U)
                            {
                                if (xml == "petskillinfo")
                                {
                                    XmlManager.PetSkillModel.Setup(url, xml, ref text);
                                    XmlManager.PetSkillModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "exerciseinfolist")
                        {
                            XmlManager.ExerciseModel.Setup(url, xml, ref text);
                            XmlManager.ExerciseModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num != 2981462841U)
                    {
                        if (num == 3127316321U)
                        {
                            if (xml == "hometemppracticelist")
                            {
                                XmlManager.HomeTempPracticeModel.Setup(url, xml, ref text);
                                XmlManager.HomeTempPracticeModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "levellist")
                    {
                        XmlManager.LevelModel.Setup(url, xml, ref text);
                        XmlManager.LevelModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num <= 3204685483U)
                {
                    if (num != 3196268846U)
                    {
                        if (num == 3204685483U)
                        {
                            if (xml == "runetemplatelist")
                            {
                                XmlManager.RuneTemplateModel.Setup(url, xml, ref text);
                                XmlManager.RuneTemplateModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "mountdrawtemplate")
                    {
                        XmlManager.MountDrawTemplateModel.Setup(url, xml, ref text);
                        XmlManager.MountDrawTemplateModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num != 3212672837U)
                {
                    if (num != 3282051192U)
                    {
                        if (num == 3357329187U)
                        {
                            if (xml == "runeadvancetemplatelist")
                            {
                                XmlManager.RuneAdvanceTemplateModel.Setup(url, xml, ref text);
                                XmlManager.RuneAdvanceTemplateModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "clothgrouptemplateinfo")
                    {
                        XmlManager.ClothGroupTemplateModel.Setup(url, xml, ref text);
                        XmlManager.ClothGroupTemplateModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (xml == "consortiabuffertemp")
                {
                    XmlManager.ConsortiaBufferTempModel.Setup(url, xml, ref text);
                    XmlManager.ConsortiaBufferTempModel.SaveToXml(xml, ref stringBuilder);
                    goto IL_1210;
                }
            }
            else if (num <= 3648841691U)
            {
                if (num <= 3484523263U)
                {
                    if (num <= 3433146897U)
                    {
                        if (num != 3359811626U)
                        {
                            if (num == 3433146897U)
                            {
                                if (xml == "petskillelementinfo")
                                {
                                    XmlManager.PetSkillElementModel.Setup(url, xml, ref text);
                                    XmlManager.PetSkillElementModel.SaveToXml(xml, ref stringBuilder);
                                    goto IL_1210;
                                }
                            }
                        }
                        else if (xml == "itemstrengthengoodsinfo")
                        {
                            XmlManager.StrengthenGoodsModel.Setup(url, xml, ref text);
                            XmlManager.StrengthenGoodsModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                    else if (num != 3437361020U)
                    {
                        if (num == 3484523263U)
                        {
                            if (xml == "suitpartequipinfolist")
                            {
                                XmlManager.SuitPartEquipModel.Setup(url, xml, ref text);
                                XmlManager.SuitPartEquipModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "serverconfig")
                    {
                        XmlManager.ServerPropertyModel.Setup(url, xml, ref text);
                        XmlManager.ServerPropertyModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num <= 3568896250U)
                {
                    if (num != 3492222617U)
                    {
                        if (num == 3568896250U)
                        {
                            if (xml == "cardachievement")
                            {
                                XmlManager.CardAchievementModel.Setup(url, xml, ref text);
                                XmlManager.CardAchievementModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "questlist")
                    {
                        XmlManager.QuestModel.Setup(url, xml, ref text);
                        XmlManager.QuestModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num != 3592048294U)
                {
                    if (num != 3619915230U)
                    {
                        if (num == 3648841691U)
                        {
                            if (xml == "goldequiptemplateload")
                            {
                                XmlManager.GoldEquipTemplateModel.Setup(url, xml, ref text);
                                XmlManager.GoldEquipTemplateModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "missionenergyprice")
                    {
                        XmlManager.MissionEnergyModel.Setup(url, xml, ref text);
                        XmlManager.MissionEnergyModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (xml == "chargespendrewardtemplateinfolist")
                {
                    XmlManager.ChargeSpendRewardTemplateModel.Setup(url, xml, ref text);
                    XmlManager.ChargeSpendRewardTemplateModel.SaveToXml(xml, ref stringBuilder);
                    goto IL_1210;
                }
            }
            else if (num <= 3707944357U)
            {
                if (num <= 3685633139U)
                {
                    if (num != 3670929488U)
                    {
                        if (num == 3685633139U)
                        {
                            if (xml == "buttonconfig")
                            {
                                XmlManager.ButtonConfigModel.Setup(url, xml, ref text);
                                XmlManager.ButtonConfigModel.SaveToXml(xml, ref stringBuilder);
                                goto IL_1210;
                            }
                        }
                    }
                    else if (xml == "magicfusiondata")
                    {
                        XmlManager.MagicFusionDataModel.Setup(url, xml, ref text);
                        XmlManager.MagicFusionDataModel.SaveToXml(xml, ref stringBuilder);
                        goto IL_1210;
                    }
                }
                else if (num != 3693756296U)
                {
                    if (num == 3707944357U)
                    {
                        if (xml == "petskilltemplateinfo")
                        {
                            XmlManager.PetSkillTemplateModel.Setup(url, xml, ref text);
                            XmlManager.PetSkillTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                }
                else if (xml == "clothpropertytemplateinfo")
                {
                    XmlManager.ClothPropertyTemplateModel.Setup(url, xml, ref text);
                    XmlManager.ClothPropertyTemplateModel.SaveToXml(xml, ref stringBuilder);
                    goto IL_1210;
                }
            }
            else if (num <= 3712061991U)
            {
                if (num != 3711677050U)
                {
                    if (num == 3712061991U)
                    {
                        if (xml == "loaditemscategory")
                        {
                            XmlManager.ShopGoodsCategorysModel.Setup(url, xml, ref text);
                            XmlManager.ShopGoodsCategorysModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                }
                else if (xml == "templatealllist")
                {
                    XmlManager.TemplateModel.Setup(url, xml, ref text);
                    XmlManager.TemplateModel.SaveToXml(xml, ref stringBuilder);
                    goto IL_1210;
                }
            }
            else if (num != 4010027716U)
            {
                if (num != 4047468799U)
                {
                    if (num == 4261916725U)
                    {
                        if (xml == "magicitemtemp")
                        {
                            XmlManager.MagicItemTemplateModel.Setup(url, xml, ref text);
                            XmlManager.MagicItemTemplateModel.SaveToXml(xml, ref stringBuilder);
                            goto IL_1210;
                        }
                    }
                }
                else if (xml == "guardcoreleveltemplate")
                {
                    XmlManager.GuardCoreLevelTemplateModel.Setup(url, xml, ref text);
                    XmlManager.GuardCoreLevelTemplateModel.SaveToXml(xml, ref stringBuilder);
                    goto IL_1210;
                }
            }
            else if (xml == "loadpetformdata")
            {
                XmlManager.PetFormDataModel.Setup(url, xml, ref text);
                XmlManager.PetFormDataModel.SaveToXml(xml, ref stringBuilder);
                goto IL_1210;
            }
            if (XmlManager.CurrentXmlView != null)
            {
                string text2 = Functions.CreateCompressXml(XmlManager.CurrentXmlView, xml, true);
                string text3 = Functions.CreateCompressXml(XmlManager.CurrentXmlView, xml + "_out", false);
                stringBuilder.Append(StaticFunction.GetTranslation("XMLController.SaveToXml.Success", new object[]
                {
                    text2,
                    text3,
                    AppSettings.SaveFilePatch
                }));
            }
            else
            {
                stringBuilder.Append(StaticFunction.GetTranslation("XMLController.UnSupport", new object[]
                {
                    xml
                }));
            }
        IL_1210:
            return base.Json(new
            {
                Result = true,
                Html = stringBuilder.ToString()
            }, JsonRequestBehavior.AllowGet);
        }

        // Token: 0x0600099E RID: 2462 RVA: 0x0002AFB0 File Offset: 0x000291B0
        [RolesAuthorize(Roles = "Develop, Admin, Moderator")]
        public ActionResult RipResource()
        {
            return base.View();
        }

        // Token: 0x0600099F RID: 2463 RVA: 0x000408D8 File Offset: 0x0003EAD8
        [CompressFilter]
        [RolesJsonAuthorize(Roles = "Develop, Admin, Moderator")]
        public JsonResult RipResourceConfirm(string xml, string url, bool isNew, string ids, FormCollection colect)
        {
            StringBuilder stringBuilder = new StringBuilder();
            string source = colect["Resource"].ToString();
            if (colect["SelectedUrl"] != null)
            {
                url = colect["SelectedUrl"].ToString();
            }
            string text = colect["Status"].ToString();
            string callback = colect["CallBack"].ToString();
            string text2 = colect["Continuos"].ToString();
            string text3 = "";
            bool result = false;
            int num = 0;
            int total = 0;
            if (!(xml == "templatealllist"))
            {
                stringBuilder.Append(StaticFunction.GetTranslation("XMLController.UnSupport", new object[]
                {
                    xml
                }));
            }
            else if (text == "0")
            {
                if (XmlManager.TemplateModel != null)
                {
                    XmlManager.TemplateModel.Reset();
                }
                XmlManager.TemplateModel.Setup(url, xml, ref text3);
                if (string.IsNullOrEmpty(ids))
                {
                    XmlManager.TemplateModel.BuildResource(source, isNew, ref stringBuilder);
                }
                else
                {
                    XmlManager.TemplateModel.BuildResourceSelected(ids, source, ref stringBuilder);
                }
                text = "1";
                result = true;
            }
            else
            {
                if (text2 == "false")
                {
                    XmlManager.TemplateModel.Reset();
                }
                result = XmlManager.TemplateModel.RipResource(source, isNew, ref stringBuilder, ref num, ref total);
                text2 = "true";
            }
            return base.Json(new
            {
                Result = result,
                Html = stringBuilder.ToString(),
                Status = text,
                Callback = callback,
                Continuos = text2,
                Num = num,
                Total = total
            }, JsonRequestBehavior.AllowGet);
        }

        // Token: 0x060009A0 RID: 2464 RVA: 0x0000489A File Offset: 0x00002A9A
        public XMLController()
        {
            Class3.y8CGEj4zl5aJ5();
        }
    }
}
