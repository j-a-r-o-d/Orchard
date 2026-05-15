using System.Collections.Generic;
using Orchard.Core.XmlRpc.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Http;


namespace Orchard.Core.XmlRpc {
    public class XmlRpcContext {
        public ControllerContext ControllerContext { get; set; } 
        public HttpContextBase HttpContext { get; set; }
        public XRpcMethodCall Request { get; set; }
        public XRpcMethodResponse Response { get; set; }
        public ICollection<IXmlRpcDriver> _drivers = new List<IXmlRpcDriver>();
    }
}