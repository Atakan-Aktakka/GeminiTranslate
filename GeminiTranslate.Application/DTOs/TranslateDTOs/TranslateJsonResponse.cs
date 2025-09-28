using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeminiTranslate.Application.DTOs.TranslateDTOs
{
    public class TranslateJsonResponse
    {
        public JObject OriginalJson { get; set; }
        public JObject TranslatedJson { get; set; }
    }
}
