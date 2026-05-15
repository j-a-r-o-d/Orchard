using Microsoft.AspNetCore.Mvc;


namespace Orchard.DynamicForms.Services.Models {
    public class FormValidatedEventContext : FormEventContext {
        public ModelStateDictionary ModelState { get; set; }
    }
}