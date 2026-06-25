namespace Cybersecurity_Chatbot_GUI.Properties
{
    using System;

    /// <summary>
    /// Strongly-typed resource class for localized resources.
    /// </summary>
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute(
        "System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    internal class Resources
    {
        private static global::System.Resources.ResourceManager resourceMan;

        private static global::System.Globalization.CultureInfo resourceCulture;

        internal Resources()
        {
        }

        /// <summary>
        /// Returns cached ResourceManager instance.
        /// </summary>
        [global::System.ComponentModel.EditorBrowsableAttribute(
            global::System.ComponentModel.EditorBrowsableState.Advanced)]
        internal static global::System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(resourceMan, null))
                {
                    global::System.Resources.ResourceManager temp =
                        new global::System.Resources.ResourceManager(
                            "Cybersecurity_Chatbot_GUI.Properties.Resources",
                            typeof(Resources).Assembly);

                    resourceMan = temp;
                }

                return resourceMan;
            }
        }

        /// <summary>
        /// Overrides CurrentUICulture property.
        /// </summary>
        [global::System.ComponentModel.EditorBrowsableAttribute(
            global::System.ComponentModel.EditorBrowsableState.Advanced)]
        internal static global::System.Globalization.CultureInfo Culture
        {
            get
            {
                return resourceCulture;
            }
            set
            {
                resourceCulture = value;
            }
        }

        /// <summary>
        /// Audio resource
        /// </summary>
        internal static System.IO.UnmanagedMemoryStream WhatsApp_Audio_2026_06_24_at_05_32_07
        {
            get
            {
                return ResourceManager.GetStream(
                    "WhatsApp Audio 2026-06-24 at 05.32.07",
                    resourceCulture);
            }
        }
    }
}