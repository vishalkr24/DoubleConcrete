using Microsoft.AspNetCore.Localization;

namespace DCP.Resources
{
    public interface ILocalizerHelper
    {
        string Convert(object model, string field);
    }
    public class LocalizerHelper : ILocalizerHelper
    {
        private static IHttpContextAccessor _httpContextAccessor;

        public LocalizerHelper(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        

        public string Convert(object model, string field)
        {

            var requestCulture = _httpContextAccessor.HttpContext.Features.Get<IRequestCultureFeature>();
            string culture = requestCulture.RequestCulture.UICulture.Name;
            if (model == null)
                return "";
            var props = model.GetType().GetProperties().Select(x => x.Name).ToList();

            if (props.Any(x => x == field))
            {
                bool find = false;
                if (culture == "en")
                {
                    find = true;
                    return GetPropValue(model, field)?.ToString();
                }
                if (culture == "zh-TW")
                {
                    if (props.Any(x => x == field + "_TC"))
                    {
                        find = true;
                        return GetPropValue(model, field + "_TC")?.ToString();
                    }
                }
                if (culture == "zh-CN")
                {
                    if (props.Any(x => x == field + "_SC"))
                    {
                        find = true;
                        return GetPropValue(model, field + "_SC")?.ToString();
                    }
                }
                if (!find)
                {
                    return GetPropValue(model, field)?.ToString();
                }
            }
            return "";
        }

        public static object GetPropValue(object src, string propName)
        {
            return src.GetType().GetProperty(propName).GetValue(src, null);

        }
    }
}
