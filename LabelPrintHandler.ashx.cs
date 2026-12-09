using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IERP
{
    /// <summary>
    /// Summary description for LabelPrintHandler
    /// </summary>
    public class LabelPrintHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            context.Response.Write("Hello World");
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}