using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace JWTIMPAPP.dto
{
    public class Logindto
    {
        public string username { get; set; }
        public string  password { get; set; }
        [ValidateNever]
        public string GetToken { get; set; }
        [ValidateNever]
        public string  errmsg { get; set; } 
    }

}
