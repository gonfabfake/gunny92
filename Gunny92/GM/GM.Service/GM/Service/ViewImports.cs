using GM.Service.Models;
using Helpers;
using SqlDataProvider.Data;
using System;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Tank.Data;

namespace GM.Service
{
    public static class ViewImports
    {
        public static IHtmlString TBuyType(
          this HtmlHelper htmlHelper,
          int unit,
          int buyType)
        {
            string translation = LanguageMgr.GetTranslation("ViewImports.TBuyType.Day1", (object)unit);
            if (unit == 0)
                translation = LanguageMgr.GetTranslation("ViewImports.TBuyType.Day2");
            if (buyType == 1)
                translation = LanguageMgr.GetTranslation("ViewImports.TBuyType.Valid", (object)unit);
            return (IHtmlString)new MvcHtmlString(translation);
        }

        public static IHtmlString TPayment(this HtmlHelper htmlHelper, int type)
        {
            string str = "";
            string name = type.ToString();
            int id = type;
            switch (type)
            {
                case -8:
                    return (IHtmlString)new MvcHtmlString(LanguageMgr.GetTranslation("ViewImports.TPayment8"));
                case -7:
                    return (IHtmlString)new MvcHtmlString(LanguageMgr.GetTranslation("ViewImports.TPayment7"));
                case -6:
                    return (IHtmlString)new MvcHtmlString(LanguageMgr.GetTranslation("ViewImports.TPayment6"));
                case -4:
                    return (IHtmlString)new MvcHtmlString(LanguageMgr.GetTranslation("ViewImports.TPayment4"));
                case -3:
                    id = -100;
                    break;
                case -2:
                    id = -1100;
                    break;
                case -1:
                    id = -200;
                    break;
            }
            ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(id);
            if (itemTemplate != null)
            {
                str = AppSettings.BuildSrc(itemTemplate);
                name = itemTemplate.Name;
            }
            IHtmlString htmlString;
            if (string.IsNullOrEmpty(str))
            {
                htmlString = (IHtmlString)new MvcHtmlString(type.ToString());
            }
            else
            {
                TagBuilder tagBuilder = new TagBuilder("img");
                tagBuilder.MergeAttribute("src", str);
                tagBuilder.MergeAttribute("alt", name);
                tagBuilder.MergeAttribute("data-toggle", "tooltip");
                tagBuilder.MergeAttribute("title", name);
                tagBuilder.MergeAttribute("width", "15px");
                tagBuilder.MergeAttribute("height", "15px");
                htmlString = (IHtmlString)new MvcHtmlString(tagBuilder.ToString(TagRenderMode.SelfClosing));
            }
            return htmlString;
        }

        public static string TimeAgo(this DateTime date)
        {
            TimeSpan timeSpan = DateTime.Now.Subtract(date);
            return timeSpan.TotalMinutes >= 1.0 ? (timeSpan.TotalMinutes >= 2.0 ? (timeSpan.TotalMinutes >= 60.0 ? (timeSpan.TotalMinutes >= 120.0 ? (timeSpan.TotalHours >= 24.0 ? (timeSpan.TotalDays >= 2.0 ? (timeSpan.TotalDays >= 7.0 ? (timeSpan.TotalDays >= 14.0 ? (timeSpan.TotalDays >= 21.0 ? (timeSpan.TotalDays >= 28.0 ? (timeSpan.TotalDays >= 60.0 ? (timeSpan.TotalDays >= 365.0 ? (timeSpan.TotalDays >= 730.0 ? string.Format("Cách đây {0} năm", (object)Math.Round(timeSpan.TotalDays / 365.0)) : "Năm trước") : string.Format("Cách đây {0} tháng", (object)Math.Round(timeSpan.TotalDays / 30.0))) : "Tháng trước") : "Cách đây 3 phút") : "Cách đây 2 tuần") : "Tuần trước") : string.Format("Cách đây {0} ngày", (object)timeSpan.Days)) : "Hôm qua") : string.Format("Cách đây {0} giờ", (object)timeSpan.Hours)) : "Cách đây 1 giờ") : string.Format("Cách đây {0} phút", (object)timeSpan.Minutes)) : "Cách đây 1 phút") : "Mới đây";
        }

        public static IHtmlString TUnset(this HtmlHelper htmlHelper, int price)
        {
            string str = "<em class=\"text-muted\">" + LanguageMgr.GetTranslation("ViewImports.Unset") + "</em>";
            if (price > 0)
                str = price.ToString();
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString smethod_0(this HtmlHelper htmlHelper, int zonerId)
        {
            string areaName = zonerId.ToString();
            AreaConfigInfo areaConfig = AreaConfigMgr.FindAreaConfig(zonerId);
            if (areaConfig != null)
                areaName = areaConfig.AreaName;
            return (IHtmlString)new MvcHtmlString(areaName);
        }

        public static IHtmlString TOnline(this HtmlHelper htmlHelper, DateTime date) => (IHtmlString)new MvcHtmlString("<span class=\"text-muted\">" + date.TimeAgo() + "</span>");

        public static IHtmlString TQuality(this HtmlHelper htmlHelper, ItemTemplateInfo info)
        {
            string str = "<span class=\"text-muted\">Không xác định</span>";
            if (info != null)
            {
                switch (info.Quality)
                {
                    case 1:
                        str = "<span class=\"text-muted\">Thô</span>";
                        break;
                    case 2:
                        str = "<span style=\"color:#006600\">Thường</span>";
                        break;
                    case 3:
                        str = "<span style=\"color:#0000FF\">Ưu</span>";
                        break;
                    case 4:
                        str = "<span style=\"color:#990099\">Tinh anh</span>";
                        break;
                    case 5:
                        str = "<span style=\"color:#FF9900\">Xuất sắc</span>";
                        break;
                }
            }
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString TSex(this HtmlHelper htmlHelper, ItemTemplateInfo info)
        {
            string str = "<span class=\"text-muted\">Không xác định</span>";
            if (info != null)
            {
                switch (info.NeedSex)
                {
                    case 1:
                        str = "<span class=\"text-danger\">Nam</span>";
                        break;
                    case 2:
                        str = "<span class=\"text-Success\">Nữ</span>";
                        break;
                }
            }
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString TEquip(
          this HtmlHelper htmlHelper,
          int number,
          int bagType)
        {
            string str = number.ToString();
            if (number <= 30 && bagType == 0)
                str = "<span class=\"text-danger\">Đang trang bị</span>";
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString TUnEquip(this HtmlHelper htmlHelper, int number)
        {
            string str = number.ToString();
            if (number <= 0)
                str = "<span class=\"text-muted\">Chưa trang bị</span>";
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString PetName(this HtmlHelper htmlHelper, int templateID)
        {
            PetTemplateInfo petTemplate = PetTemplateMgr.FindPetTemplate(templateID);
            string translation;
            if (petTemplate != null)
                translation = LanguageMgr.GetTranslation("ViewImports.PetName", (object)petTemplate.Name, (object)petTemplate.StarLevel);
            else
                translation = LanguageMgr.GetTranslation("LoadData.Null");
            return (IHtmlString)new MvcHtmlString(translation);
        }

        public static IHtmlString TItemName(
          this HtmlHelper htmlHelper,
          int templateID,
          string name = "")
        {
            templateID.ToString();
            ItemTemplateInfo itemTemplate = ItemTemplateMgr.FindItemTemplate(templateID);
            string str;
            if (itemTemplate == null)
                str = !string.IsNullOrEmpty(name) ? name : "<span class=\"text-muted\">" + LanguageMgr.GetTranslation("LoadData.Null") + "</span>";
            else if (itemTemplate.BagType == eBageType.BeadBag)
            {
                RuneTemplateInfo runeTemplate = RuneTemplateMgr.FindRuneTemplate(itemTemplate.TemplateID);
                str = runeTemplate != null ? (!string.IsNullOrEmpty(name) ? runeTemplate.Name + " Lv" + name : runeTemplate.Name + " Lv" + (object)runeTemplate.BaseLevel) : itemTemplate.Name;
            }
            else
                str = string.IsNullOrWhiteSpace(itemTemplate.Name) ? LanguageMgr.GetTranslation("LoadData.Null") : itemTemplate.Name;
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString THighlight(
          this HtmlHelper helper,
          string input,
          object key)
        {
            string str = key == null ? string.Empty : key.ToString();
            return string.IsNullOrWhiteSpace(str) || string.IsNullOrWhiteSpace(input) ? (IHtmlString)new HtmlString(input) : (IHtmlString)new HtmlString(new Regex(str.Replace(" ", "|").Trim(), RegexOptions.IgnoreCase).Replace(input, new MatchEvaluator(ViewImports.MakeHighlightKeyWords)));
        }

        public static string MakeHighlightKeyWords(Match m) => "<span><mark>" + m.Value + "</mark></span>";

        public static IHtmlString TValidateGold(this HtmlHelper htmlHelper, SqlDataProvider.Data.ItemInfo item)
        {
            string str = "<span class=\"text-muted\">Chưa khảm gold</span>";
            if (item.IsGold)
            {
                if (item.goldValidDate == 0)
                {
                    str = "<span class=\"text-success\">Vĩnh viễn</span>";
                }
                else
                {
                    TimeSpan timeSpan = DateTime.Now - item.goldBeginTime.AddDays((double)item.goldValidDate);
                    int num1 = Math.Abs((int)timeSpan.TotalDays);
                    int num2 = Math.Abs((int)timeSpan.TotalHours);
                    int num3 = Math.Abs((int)timeSpan.TotalMinutes);
                    if (num1 > 0)
                        str = "<span class=\"text-warning\">Còn " + (object)num1 + " ngày</span>";
                    else if (num2 > 0)
                        str = "<span class=\"text-warning\">Còn " + (object)num2 + " giờ</span>";
                    else if (num3 > 0)
                        str = "<span class=\"text-warning\">Còn " + (object)num3 + " phút</span>";
                }
            }
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString TValidateFor(this HtmlHelper htmlHelper, SqlDataProvider.Data.ItemInfo item)
        {
            string str = "<span class=\"text-info\">" + item.ValidDate.ToString() + " ngày</span>";
            if (item.ValidDate == 0)
                str = "<span class=\"text-success\">Vĩnh viễn</span>";
            else if (item.IsValidItemAll())
            {
                TimeSpan timeSpan = DateTime.Now - item.BeginDate.AddDays((double)item.ValidDate);
                int num1 = Math.Abs((int)timeSpan.TotalDays);
                int num2 = Math.Abs((int)timeSpan.TotalHours);
                int num3 = Math.Abs((int)timeSpan.TotalMinutes);
                if (num1 > 0)
                    str = "<span class=\"text-warning\">Còn " + (object)num1 + " ngày</span>";
                else if (num2 > 0)
                    str = "<span class=\"text-warning\">Còn " + (object)num2 + " giờ</span>";
                else if (num3 > 0)
                    str = "<span class=\"text-warning\">Còn " + (object)num3 + " phút</span>";
            }
            else if (item.IsUsed)
                str = "<span class=\"text-danger\">Hết hạn</span>";
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString TGetPlayerStatus(this HtmlHelper htmlHelper, int status)
        {
            string empty = string.Empty;
            return (IHtmlString)new MvcHtmlString(status <= 0 ? "<span class=\"text-danger\">Offline</span>" : "<span class=\"text-success\">Online</span>");
        }

        public static IHtmlString TGetPlayerNick(
          this HtmlHelper htmlHelper,
          int zoneId,
          int userId)
        {
            string str = string.Empty;
            AreaConfigInfo areaConfig = AreaConfigMgr.FindAreaConfig(zoneId);
            if (areaConfig == null)
                str = "<span class=\"text-muted\">Player " + (object)userId + "</span>";
            using (PlayerBussiness playerBussiness = new PlayerBussiness(areaConfig))
            {
                PlayerInfo userSingleByUserId = playerBussiness.GetUserSingleByUserID(userId);
                str = userSingleByUserId != null ? userSingleByUserId.NickName : "<span class=\"text-muted\">Player " + (object)userId + "</span>";
            }
            return (IHtmlString)new MvcHtmlString(str);
        }

        public static IHtmlString smethod_3<TModel, TValue>(
          this HtmlHelper<TModel> helper,
          Expression<Func<TModel, TValue>> expression,
          object htmlAttributes = null)
        {
            return ProUIHtml.TDisplayFor<TModel, TValue>(helper, expression, htmlAttributes);
        }

        public static string TUserNameFor(this HtmlHelper helper, string content) => content.Substring(0, content.IndexOf("@"));

        public static IHtmlString smethod_4<TModel, TValue>(
          this HtmlHelper<TModel> helper,
          Expression<Func<TModel, TValue>> expression,
          string displayName = null,
          object htmlAttributes = null)
        {
            return ProUIHtml.TLabelFor<TModel, TValue>(helper, expression, displayName, htmlAttributes);
        }

        public static MvcHtmlString TCheckBoxFor<TModel, TValue>(
          this HtmlHelper<TModel> helper,
          Expression<Func<TModel, TValue>> expression,
          string displayName = null,
          object htmlAttributes = null)
        {
            return ProUIHtml.TCheckBoxFor<TModel, TValue>(helper, expression, displayName, htmlAttributes);
        }

        public static MvcHtmlString TSubmit(this HtmlHelper helper, string buttonText) => ProUIHtml.SubmitButton(helper, buttonText);

        public static MvcHtmlString Image(
          this HtmlHelper helper,
          string src,
          string cssClass = "",
          string altText = "",
          string height = "100")
        {
            return ProUIHtml.TImage(helper, src, altText, cssClass, height);
        }

        public static MvcHtmlString NewItemImage(
          this HtmlHelper helper,
          int id,
          string cssClass = "",
          string altText = "",
          string height = "25")
        {
            string src = AppSettings.BuildSrc(XmlManager.TemplateModel.FindItemTemplate(id));
            return ProUIHtml.TImage(helper, src, altText, cssClass, height);
        }

        public static MvcHtmlString ItemImage(
          this HtmlHelper helper,
          int id,
          string cssClass = "",
          string altText = "",
          string height = "25")
        {
            string src = AppSettings.BuildSrc(id, 0);
            return ProUIHtml.TImage(helper, src, altText, cssClass, height);
        }

        public static MvcHtmlString PetImage(
          this HtmlHelper helper,
          int id,
          string cssClass = "",
          string altText = "",
          string height = "25")
        {
            PetTemplateInfo petTemplate = PetTemplateMgr.FindPetTemplate(id);
            string resource = AppSettings.Resource;
            string src;
            if (petTemplate != null)
            {
                string[] strArray = AppSettings.ResourcePets(petTemplate.Pic, petTemplate.GameAssetUrl).Split('|');
                src = resource + (strArray.Length != 0 ? strArray[0] : "");
            }
            else
                src = AppSettings.EmptySrc;
            return ProUIHtml.TImage(helper, src, altText, cssClass, height);
        }

        public static MvcHtmlString ItemImageBig(this HtmlHelper helper, int id)
        {
            string src = AppSettings.BuildSrc(id, 2);
            return ProUIHtml.TImage(helper, src, "", "image-resize-to", "auto");
        }

        public static MvcHtmlString ImageLink(
          this HtmlHelper helper,
          string src,
          string cssClass = "img-link",
          string altText = "")
        {
            return ProUIHtml.TImageLink(helper, src, altText, cssClass);
        }

        public static string TActive(this UrlHelper urlHelper, string controller)
        {
            string str1 = (string)null;
            string str2 = urlHelper.RequestContext.RouteData.Values[nameof(controller)].ToString();
            string str3 = urlHelper.RequestContext.RouteData.Values["action"].ToString();
            string str4 = controller;
            if (str2.Equals(str4, StringComparison.OrdinalIgnoreCase) && str3.ToLower() == "index")
                str1 = "active";
            return str1;
        }

        public static string smethod_6(this UrlHelper urlHelper, string actionArray)
        {
            string str1 = "active";
            string str2 = urlHelper.RequestContext.RouteData.Values["action"].ToString();
            if (!actionArray.Contains(str2))
                str1 = (string)null;
            return str1;
        }

        public static string TActives(this UrlHelper urlHelper, string controllerArray)
        {
            string str1 = "active";
            string str2 = urlHelper.RequestContext.RouteData.Values["controller"].ToString();
            if (!controllerArray.Contains(str2))
                str1 = (string)null;
            return str1;
        }

        public static string TSubActive(this UrlHelper urlHelper, string action)
        {
            string str = "active";
            if (!urlHelper.RequestContext.RouteData.Values[nameof(action)].ToString().Equals(action, StringComparison.OrdinalIgnoreCase))
                str = (string)null;
            return str;
        }
    }
}
