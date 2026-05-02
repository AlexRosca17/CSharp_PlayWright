using System.Collections.Generic;

namespace PlaywrightFramework.objectData.objects
{
    public class AlertObject : InputObject
    {
        public string AlertValue { get; private set; }

        public AlertObject(Dictionary<string, string> hash)
        {
            PopulateObjectAsync(hash).Wait();
        }
    }
}
