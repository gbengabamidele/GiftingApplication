using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class Response
    {
        public string ResponseCode { get; set; }=string.Empty;
        public string ResponseMessage { get; set; }=string.Empty;

        // 00 - Success 01 - failed 02 - Record not found 
    }
}
